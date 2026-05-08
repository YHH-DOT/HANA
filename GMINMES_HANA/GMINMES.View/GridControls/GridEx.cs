#region // Using //////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Windows.Forms;
using System.Drawing;
using System.Data;
using System.ComponentModel;

using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.Utils;
using DevExpress.Data;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid.Views.BandedGrid;

using GMINMES.View.Helper;
using GMINMES.Util.Handler;
using GMINMES.View.Handler;
using GMINMES.Win.Utils;

#endregion

namespace GMINMES.View.GridControls
{
    public partial class GridEx : XtraUserControl
    {
        #region // Variables //////////////////////////////////////////////////
        private bool isLoaded = false;
        private GridViewType mViewType = GridViewType.GridView;
        private bool mShowColumnHeaders = true;

        public enum GridViewType
        {
            GridView,
            AdvBandedGridView,
            BandedGridView
        }

        //압축여부
        bool mOperCompress = true;

        //레이아웃 파일명
        string mLayoutFileName = String.Empty;

        //머지기준컬럼명
        private string mMergeBaseColumnName = String.Empty;
        private List<string> mMergeBaseColumnNames = new List<string>();
        private string[] mOrgAddColumn = null;
        private bool misOrgAddColumn = false;
        #endregion

        #region // Initailize /////////////////////////////////////////////////
        public GridEx()
        {
            InitializeComponent();

            GridExInit();
            InitEmptyRepositoryItem();
        }

        public void SetViewType(GridViewType viewType = GridViewType.GridView)
        {
            mViewType = viewType;
            GridExInit();
        }

        private void GridExInit()
        {
            if (!isLoaded)
            {
                Initialize();
                InitializePrinting();
                InitializeGridMenu();
                InitializeEvents();
                InitializePaging();

                MainView.CellMerge += MainView_CellMerge;
            }

            isLoaded = true;
        }

        void MainView_CellMerge(object sender, CellMergeEventArgs e)
        {
            if (!mMergeBaseColumnNames.Contains(e.Column.FieldName)) return;

            bool bMerge = false;
            int index = mMergeBaseColumnNames.IndexOf(e.Column.FieldName);
            if (index > 0)
            {
                for (int i = 0; i < index; i++)
                {
                    string bas1 = this.GetValue(e.RowHandle1, this.mMergeBaseColumnNames[i]) == null ? null : this.GetValue(e.RowHandle1, this.mMergeBaseColumnNames[i]).ToString();
                    string bas2 = this.GetValue(e.RowHandle2, this.mMergeBaseColumnNames[i]) == null ? null : this.GetValue(e.RowHandle2, this.mMergeBaseColumnNames[i]).ToString();
                    bMerge = (bas1 == bas2);
                    if (!bMerge)
                        break;
                }
            }
            else
            {
                bMerge = true;
            }

            string val1 = this.GetValue(e.RowHandle1, e.Column.FieldName) == null ? null : this.GetValue(e.RowHandle1, e.Column.FieldName).ToString();
            string val2 = this.GetValue(e.RowHandle2, e.Column.FieldName) == null ? null : this.GetValue(e.RowHandle2, e.Column.FieldName).ToString();

            e.Merge = (bMerge && (val1 == val2));
            e.Handled = true;

            #region 2014-03-18 주석 처리
            //if (String.IsNullOrEmpty(this.mMergeBaseColumnName))
            //	return;

            //if (!e.Column.FieldName.Equals(this.mMergeBaseColumnName))
            //{
            //	string val1 = this.GetValue(e.RowHandle1, this.mMergeBaseColumnName).ToString();
            //	string val2 = this.GetValue(e.RowHandle2, this.mMergeBaseColumnName).ToString();

            //	e.Merge = (val1 == val2);
            //	e.Handled = true;

            //} 
            #endregion
        }

        #endregion

        #region // User defined Initailize ////////////////////////////////////
        public void Init()
        {
            Initialize();
        }

        private void Initialize()
        {
            EnableAppearanceEvenRow = true;
            EnableAppearanceOddRow = true;
            ShowGroupPanel = false;
            ShowDetailButtons = false;

            EnableAppearanceFocusedRow = true;
            EnableAppearanceFocusedCell = false;
            FocusRectStyle = DrawFocusRectStyle.CellFocus;
            MultiSelect = true;
            MultiSelectMode = GridMultiSelectMode.RowSelect;
            ColumnAutoWidth = false;
            ShowFooter = false;
            ReadOnly = true;
            Editable = false;

            if (GlobalVar.CorpCd == "1000")
            {
                ShowGroupPanel = true;
            }

            if (GlobalVar.CorpCd == "1050")
            {
                view.OptionsFind.AllowFindPanel = true;
                view.OptionsFind.AlwaysVisible = true;
            }

        }
        #endregion

        #region // InitEmptyRepositoryItem ////////////////////////////////////
        private void InitEmptyRepositoryItem(bool visible = false)
        {
            if (MainGrid.RepositoryItems["EmptyRepositoryItem"] == null)
            {
                RepositoryItemButtonEdit emptyRepositoryItem = new RepositoryItemButtonEdit();
                emptyRepositoryItem.Name = "EmptyRepositoryItem";
                emptyRepositoryItem.Buttons.Clear();
                emptyRepositoryItem.TextEditStyle = (visible) ? TextEditStyles.DisableTextEditor : TextEditStyles.HideTextEditor;
                MainGrid.RepositoryItems.Add(emptyRepositoryItem);
            }
            else
            {
                ((RepositoryItemButtonEdit)MainGrid.RepositoryItems["EmptyRepositoryItem"]).TextEditStyle =
                    (visible) ? TextEditStyles.DisableTextEditor : TextEditStyles.HideTextEditor;
            }

            if (MainGrid.RepositoryItems["EmptyTextRepositoryItem"] == null)
            {
                RepositoryItemButtonEdit emptyRepositoryItem = new RepositoryItemButtonEdit();
                emptyRepositoryItem.Name = "EmptyTextRepositoryItem";
                emptyRepositoryItem.Buttons.Clear();
                emptyRepositoryItem.TextEditStyle = (visible) ? TextEditStyles.DisableTextEditor : TextEditStyles.HideTextEditor;
                MainGrid.RepositoryItems.Add(emptyRepositoryItem);
            }
        }
        public RepositoryItem GetEmptyRepositoryItem(bool visible = false)
        {
            ((RepositoryItemButtonEdit)MainGrid.RepositoryItems["EmptyRepositoryItem"]).TextEditStyle =
                    (visible) ? TextEditStyles.DisableTextEditor : TextEditStyles.HideTextEditor;
            return MainGrid.RepositoryItems["EmptyRepositoryItem"];
        }

        public RepositoryItem GetEmptyTextRepositoryItem(bool visible = false)
        {
            ((RepositoryItemButtonEdit)MainGrid.RepositoryItems["EmptyTextRepositoryItem"]).TextEditStyle = TextEditStyles.DisableTextEditor;
            return MainGrid.RepositoryItems["EmptyTextRepositoryItem"];
        }

        #endregion

        #region // User defined Properties ////////////////////////////////////

        [Browsable(false)]
        public bool ShowColumnHeaders { get { return mShowColumnHeaders; } set { mShowColumnHeaders = value; } }

        //[Browsable(false)]
        public GridViewType ViewType
        {
            set
            {
                if (value == GridViewType.AdvBandedGridView)
                {
                    AdvBandedGridView advBandedView = new AdvBandedGridView();

                    this.grid.ViewCollection.Clear();
                    this.view = advBandedView;
                    this.grid.MainView = advBandedView;
                    this.grid.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
                    advBandedView});
                    advBandedView.GridControl = this.grid;
                    advBandedView.Name = "view";

                    this.view.OptionsView.ShowColumnHeaders = mShowColumnHeaders;

                    #region 이벤트
                    advBandedView.CustomDrawBandHeader += new BandHeaderCustomDrawEventHandler(view_CustomDrawBandHeader);
                    //View에 대한 이벤트 상속
                    advBandedView.RowCellClick += new RowCellClickEventHandler(view_RowCellClick);
                    advBandedView.RowClick += new RowClickEventHandler(view_RowClick);
                    advBandedView.RowCellStyle += new RowCellStyleEventHandler(view_RowCellStyle);
                    advBandedView.CellValueChanged += new CellValueChangedEventHandler(view_CellValueChanged);
                    advBandedView.CellValueChanging += new CellValueChangedEventHandler(view_CellValueChanging);
                    advBandedView.Click += new EventHandler(view_Click);
                    advBandedView.CustomDrawCell += new RowCellCustomDrawEventHandler(view_CustomDrawCell);
                    advBandedView.CustomRowCellEdit += new CustomRowCellEditEventHandler(view_CustomRowCellEdit);
                    advBandedView.DataSourceChanged += new EventHandler(view_DataSourceChanged);
                    advBandedView.FocusedColumnChanged += new FocusedColumnChangedEventHandler(view_FocusedColumnChanged);
                    advBandedView.FocusedRowChanged += new FocusedRowChangedEventHandler(view_FocusedRowChanged);
                    advBandedView.GridMenuItemClick += new GridMenuItemClickEventHandler(view_GridMenuItemClick);
                    advBandedView.PrintExportProgress += new ProgressChangedEventHandler(view_PrintExportProgress);
                    advBandedView.PrintInitialize += new PrintInitializeEventHandler(view_PrintInitialize);
                    advBandedView.RowStyle += new RowStyleEventHandler(view_RowStyle);
                    advBandedView.SelectionChanged += new SelectionChangedEventHandler(view_SelectionChanged);
                    advBandedView.ValidateRow += new ValidateRowEventHandler(view_ValidateRow);
                    advBandedView.MouseDown += view_MouseDown;
                    advBandedView.CellMerge += MainView_CellMerge;

                    #endregion
                }
                else if (value == GridViewType.BandedGridView)
                {
                    BandedGridView bandedView = new BandedGridView();

                    this.grid.ViewCollection.Clear();
                    this.view = bandedView;
                    this.grid.MainView = bandedView;
                    this.grid.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
                    bandedView});
                    bandedView.GridControl = this.grid;
                    bandedView.Name = "view";

                    this.view.OptionsView.ShowColumnHeaders = mShowColumnHeaders;

                    #region 이벤트
                    bandedView.CustomDrawBandHeader += new BandHeaderCustomDrawEventHandler(view_CustomDrawBandHeader);
                    //View에 대한 이벤트 상속
                    bandedView.RowCellClick += new RowCellClickEventHandler(view_RowCellClick);
                    bandedView.RowClick += new RowClickEventHandler(view_RowClick);
                    bandedView.RowCellStyle += new RowCellStyleEventHandler(view_RowCellStyle);
                    bandedView.CellValueChanged += new CellValueChangedEventHandler(view_CellValueChanged);
                    bandedView.CellValueChanging += new CellValueChangedEventHandler(view_CellValueChanging);
                    bandedView.Click += new EventHandler(view_Click);
                    bandedView.CustomDrawCell += new RowCellCustomDrawEventHandler(view_CustomDrawCell);
                    bandedView.CustomRowCellEdit += new CustomRowCellEditEventHandler(view_CustomRowCellEdit);
                    bandedView.DataSourceChanged += new EventHandler(view_DataSourceChanged);
                    bandedView.FocusedColumnChanged += new FocusedColumnChangedEventHandler(view_FocusedColumnChanged);
                    bandedView.FocusedRowChanged += new FocusedRowChangedEventHandler(view_FocusedRowChanged);
                    bandedView.GridMenuItemClick += new GridMenuItemClickEventHandler(view_GridMenuItemClick);
                    bandedView.PrintExportProgress += new ProgressChangedEventHandler(view_PrintExportProgress);
                    bandedView.PrintInitialize += new PrintInitializeEventHandler(view_PrintInitialize);
                    bandedView.RowStyle += new RowStyleEventHandler(view_RowStyle);
                    bandedView.SelectionChanged += new SelectionChangedEventHandler(view_SelectionChanged);
                    bandedView.ValidateRow += new ValidateRowEventHandler(view_ValidateRow);
                    bandedView.MouseDown += view_MouseDown;
                    bandedView.CellMerge += MainView_CellMerge;

                    //bandedView.OptionsBehavior.EditorShowMode = EditorShowMode.MouseDown;
                    #endregion
                }
                else
                {
                    //GridView gridView = new GridView();

                    //this.grid.ViewCollection.Clear();
                    //this.view = gridView;
                    //this.grid.MainView = gridView;
                    //this.grid.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
                    //gridView});
                    //gridView.GridControl = this.grid;
                    //gridView.Name = "view";

                    //this.view.OptionsView.ShowColumnHeaders = mShowColumnHeaders;
                }

                mViewType = value;
            }
            get
            {
                return mViewType;
            }
        }

        [Browsable(false)]
        public AdvBandedGridView AdvancdedView
        {
            get
            {
                if (this.MainView is AdvBandedGridView)
                {
                    return this.MainView as AdvBandedGridView;
                }
                else
                {
                    return null;
                }

            }
        }

        [Browsable(false)]
        public BandedGridView BandedView
        {
            get
            {
                if (this.MainView is BandedGridView)
                {
                    return this.MainView as BandedGridView;
                }
                else
                {
                    return null;
                }

            }
        }

        [Browsable(false)]
        public string LayoutFileName
        {
            get { return this.mLayoutFileName; }
            set { this.mLayoutFileName = value; }
        }

        [Browsable(false)]
        public object DataSource
        {
            get { return grid.DataSource; }
            set { grid.DataSource = value; }
        }

        [Browsable(false)]
        public bool OperCompress
        {
            get { return this.mOperCompress; }
            set { this.mOperCompress = value; }
        }

        [Browsable(false)]
        public GridControl MainGrid
        {
            get { return grid; }
            set { grid = value; }
        }

        [Browsable(false)]
        public GridView MainView
        {
            get { return view; }
            set { view = value; }
        }

        //[Browsable(false)]
        public bool EnableAppearanceEvenRow
        {
            get { return view.OptionsView.EnableAppearanceEvenRow; }
            set { view.OptionsView.EnableAppearanceEvenRow = value; }
        }
        //[Browsable(false)]
        public bool EnableAppearanceOddRow
        {
            get { return view.OptionsView.EnableAppearanceOddRow; }
            set { view.OptionsView.EnableAppearanceOddRow = value; }
        }
        //[Browsable(false)]
        public bool ShowGroupPanel
        {
            get { return view.OptionsView.ShowGroupPanel; }
            set { view.OptionsView.ShowGroupPanel = value; }
        }
        //[Browsable(false)]
        public bool ShowDetailButtons
        {
            get { return view.OptionsView.ShowDetailButtons; }
            set { view.OptionsView.ShowDetailButtons = value; }
        }
        //[Browsable(false)]
        public bool MultiSelect
        {
            get { return view.OptionsSelection.MultiSelect; }
            set { view.OptionsSelection.MultiSelect = value; }
        }
        [Browsable(false)]
        public GridMultiSelectMode MultiSelectMode
        {
            get { return view.OptionsSelection.MultiSelectMode; }
            set { view.OptionsSelection.MultiSelectMode = value; }
        }
        //[Browsable(false)]
        public bool ColumnAutoWidth
        {
            get { return view.OptionsView.ColumnAutoWidth; }
            set { view.OptionsView.ColumnAutoWidth = value; }
        }
        //[Browsable(false)]
        public bool EnableAppearanceFocusedRow
        {
            get { return view.OptionsSelection.EnableAppearanceFocusedRow; }
            set { view.OptionsSelection.EnableAppearanceFocusedRow = value; }
        }
        //[Browsable(false)]
        public bool EnableAppearanceFocusedCell
        {
            get { return view.OptionsSelection.EnableAppearanceFocusedCell; }
            set { view.OptionsSelection.EnableAppearanceFocusedCell = value; }
        }
        //[Browsable(false)]
        public bool ShowFooter
        {
            get { return view.OptionsView.ShowFooter; }
            set { view.OptionsView.ShowFooter = value; }
        }
        //[Browsable(false)]
        public DrawFocusRectStyle FocusRectStyle
        {
            get { return view.FocusRectStyle; }
            set { view.FocusRectStyle = value; }
        }
        [Browsable(false)]
        public int RecordCount
        {
            get { return view.DataRowCount; }
        }
        //[Browsable(false)]
        public bool ReadOnly
        {
            get { return view.OptionsBehavior.ReadOnly; }
            set { view.OptionsBehavior.ReadOnly = value; }
        }
        //[Browsable(false)]
        public bool Editable
        {
            get { return view.OptionsBehavior.Editable; }
            set { view.OptionsBehavior.Editable = value; }
        }
        [Browsable(false)]
        public GridColumnCollection Columns
        {
            get { return view.Columns; }
        }
        [Browsable(false)]
        public GridColumn FocusedColumn
        {
            get { return view.FocusedColumn; }
            set { view.FocusedColumn = value; }
        }
        [Browsable(false)]
        public int FocusedRowHandle
        {
            get { return view.FocusedRowHandle; }
            set { view.FocusedRowHandle = value; }
        }
        [Browsable(false)]
        public int SelectedRowCount
        {
            get { return view.SelectedRowsCount; }
        }
        [Browsable(false)]
        public int[] SelectedRows
        {
            get { return view.GetSelectedRows(); }
        }
        [Browsable(false)]
        public GridCell[] SelectedCells
        {
            get { return view.GetSelectedCells(); }
        }
        [Browsable(false)]
        public ToolTipController ToolTipController
        {
            get { return grid.ToolTipController; }
            set { grid.ToolTipController = value; }
        }
        [Browsable(false)]
        public DataTable DataTable
        {
            get { return (grid.DataSource != null && grid.DataSource.GetType() == typeof(DataTable)) ? ((DataTable)grid.DataSource) : new DataTable(); }
            set { grid.DataSource = value; }
        }
        #endregion

        #region // User defined Method ////////////////////////////////////////

        /// <summary>
        /// GridView의 BestFitColumns를 실행한다.
        /// 모든 컬럼의 Width를 내용의 길이 맞게 자동으로 조정한다.
        /// </summary>
        public void BestFitColumns()
        {
            view.BestFitColumns();
        }

        public void PostEditor()
        {
            view.PostEditor();
        }

        public void UpdateCurrentRow()
        {
            view.UpdateCurrentRow();
        }

        #region Get & Set LayoutFile
        /// <summary>
        /// 레이아웃 파일명을 가져온다.
        /// </summary>
        /// <returns>레이아웃 파일명</returns>
        public string GetLayoutFileName()
        {
            if (String.IsNullOrEmpty(this.mLayoutFileName))
                this.mLayoutFileName = GetDefaultLayoutFileName();
            return this.mLayoutFileName;
        }

        /// <summary>
        /// 레이아웃 파일명을 설정한다.
        /// </summary>
        /// <param name="layoutFileName">레이아웃 파일명</param>
        public void SetLayoutFileName(string layoutFileName)
        {
            this.mLayoutFileName = layoutFileName;
        }

        #endregion

        #region Get Value
        public object GetValue(int rowHandle, int colIndex)
        {
            return view.GetRowCellValue(rowHandle, view.Columns[colIndex]);
        }
        public object GetValue(int rowHandle, string fieldName)
        {
            return view.GetRowCellValue(rowHandle, fieldName);
        }
        public int GetValueToInt(int rowHandle, int colIndex)
        {
            return Convert.ToInt32(GetValue(rowHandle, colIndex));
        }
        public int GetValueToInt(int rowHandle, string fieldName)
        {
            return Convert.ToInt32(GetValue(rowHandle, fieldName));
        }
        public decimal GetValueToDecimal(int rowHandle, int colIndex)
        {
            return Convert.ToDecimal(GetValue(rowHandle, colIndex));
        }
        public decimal GetValueToDecimal(int rowHandle, string fieldName)
        {
            return Convert.ToDecimal(GetValue(rowHandle, fieldName));
        }
        public string GetValueToString(int rowHandle, int colIndex)
        {
            return Convert.ToString(GetValue(rowHandle, colIndex));
        }
        public string GetValueToString(int rowHandle, string fieldName)
        {
            return Convert.ToString(GetValue(rowHandle, fieldName));
        }
        public DateTime GetValueToDateTime(int rowHandle, int colIndex)
        {
            return Convert.ToDateTime(GetValue(rowHandle, colIndex));
        }
        public DateTime GetValueToDateTime(int rowHandle, string fieldName)
        {
            return Convert.ToDateTime(GetValue(rowHandle, fieldName));
        }
        #endregion

        #region SetValue
        public void SetValue(int rowHandle, int colIndex, object value)
        {
            view.SetRowCellValue(rowHandle, view.Columns[colIndex], value);
        }
        public void SetValue(int rowHandle, string fieldName, object value)
        {
            view.SetRowCellValue(rowHandle, fieldName, value);
        }
        #endregion

        #region AddColumn
        public GridColumn AddColumn()
        {
            if (view is AdvBandedGridView)
            {
                return view.Columns.Add();
            }
            else
            {
                return view.Columns.Add();
            }

        }
        public GridColumn AddColumn(string fieldName, string caption, HorzAlignment align, int width, FormatType formatType, string formatString, bool visible, bool readOnly, bool summary, SummaryItemType summaryType, bool group)
        {
            try
            {
                //------------------------------------------------------------------
                // 캡션값이 없다면 리소스에서 해당 필드명에 해당되는 캡션값을 읽어온다.
                //------------------------------------------------------------------
                if (String.IsNullOrEmpty(caption))
                    caption = DomainResourceHandler.GetFieldName(fieldName.ToUpper()).Trim().Replace(" ", "");
                //caption = ResourceHandler.GetColumnCaption(fieldName).Trim().Replace(" ","");

                //------------------------------------------------------------------
                // 그리드 컬럼 생성
                //------------------------------------------------------------------


                if (formatType == FormatType.Numeric)
                {
                    ShowGroupPanel = true;

                    this.MainView.OptionsView.GroupFooterShowMode = GroupFooterShowMode.VisibleAlways;

                    summary = true;
                    group = true;

                    if (fieldName.Contains("UPR") || fieldName.Contains("PRI"))
                    {
                        summaryType = SummaryItemType.Average;
                    }
                    else
                    {
                        summaryType = SummaryItemType.Sum;
                    }
                }
                if (view is AdvBandedGridView)
                {
                    BandedGridColumn bandedColumn = (view as AdvBandedGridView).AddColumnEx(fieldName, caption, align, formatType, formatString, visible, readOnly, summary, summaryType, group, width);

                    bandedColumn.OptionsColumn.AllowSize = true;
                    bandedColumn.OptionsColumn.AllowMove = true;
                    bandedColumn.BestFit();

                    GridBand gridBand = (view as AdvBandedGridView).Bands.Add();
                    gridBand.Caption = caption;
                    gridBand.Columns.Add(bandedColumn);
                    bandedColumn.OwnerBand = gridBand;
                    gridBand.Visible = visible;
                    return bandedColumn;
                }
                else if (view is BandedGridView)
                {
                    BandedGridColumn bandedColumn = (view as BandedGridView).AddColumnEx(fieldName, caption, align, formatType, formatString, visible, readOnly, summary, summaryType, group, width);

                    bandedColumn.OptionsColumn.AllowSize = true;
                    bandedColumn.OptionsColumn.AllowMove = true;
                    bandedColumn.BestFit();

                    GridBand gridBand = (view as BandedGridView).Bands.Add();
                    gridBand.Caption = caption;
                    gridBand.Columns.Add(bandedColumn);
                    bandedColumn.OwnerBand = gridBand;
                    gridBand.Visible = visible;
                    return bandedColumn;
                }
                else
                {
                    GridColumn col = AddColumn();
                    col.Name = "COL_" + fieldName.ToUpper();
                    col.AppearanceCell.Options.UseTextOptions = true;
                    col.AppearanceCell.TextOptions.HAlignment = align;
                    col.OptionsColumn.AllowMerge = DefaultBoolean.False;
                    col.Caption = caption;
                    col.CustomizationCaption = caption;
                    col.AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Center;
                    col.FieldName = fieldName;

                    //------------------------------------------------------------------
                    // Display Format 설정
                    //------------------------------------------------------------------
                    col.DisplayFormat.FormatType = formatType;
                    col.GroupFormat.FormatType = formatType;
                    if (!String.IsNullOrEmpty(formatString))
                    {
                        col.DisplayFormat.FormatString = formatString;
                        col.GroupFormat.FormatString = formatString;

                        if (formatType == FormatType.Custom)
                        {
                            RepositoryItemTextEdit editor = new RepositoryItemTextEdit();

                            editor.DisplayFormat.FormatType = FormatType.Custom;
                            editor.DisplayFormat.FormatString = formatString;
                            editor.EditFormat.FormatType = FormatType.Custom;
                            editor.EditFormat.FormatString = formatString;
                            editor.Mask.UseMaskAsDisplayFormat = true;
                            editor.Mask.EditMask = formatString;
                            editor.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Simple;
                            editor.Mask.SaveLiteral = false;
                            editor.Mask.ShowPlaceHolders = false;
                            editor.Mask.PlaceHolder = ' ';
                            col.ColumnEdit = editor;

                        }
                        if (formatType == FormatType.Numeric)
                        {
                            RepositoryItemSpinEdit editor = new RepositoryItemSpinEdit();

                            editor.DisplayFormat.FormatType = FormatType.Numeric;
                            editor.DisplayFormat.FormatString = formatString;
                            editor.EditFormat.FormatType = FormatType.Custom;
                            editor.EditFormat.FormatString = formatString;
                            editor.Mask.UseMaskAsDisplayFormat = true;
                            editor.Mask.EditMask = formatString;
                            col.ColumnEdit = editor;
                        }
                    }
                    else
                    {
                        //Display Format을 설정하지 않았다면 자동으로 설정한다.
                        //필드명 규칙에 따라 생성한다.
                        if (fieldName.EndsWith("_DTM"))
                        {
                            col.DisplayFormat.FormatType = FormatType.DateTime;
                            col.DisplayFormat.FormatString = "yyyy.MM.dd HH:mm";
                            col.GroupFormat.FormatType = FormatType.DateTime;
                            col.GroupFormat.FormatString = "yyyy.MM.dd HH:mm";
                            col.UnboundType = UnboundColumnType.DateTime;
                        }
                        else if (fieldName.EndsWith("_DATE"))
                        {
                            col.DisplayFormat.FormatType = FormatType.DateTime;
                            col.DisplayFormat.FormatString = "yyyy.MM.dd";
                            col.GroupFormat.FormatType = FormatType.DateTime;
                            col.GroupFormat.FormatString = "yyyy.MM.dd";
                            col.UnboundType = UnboundColumnType.DateTime;
                        }
                        else if (fieldName.EndsWith("_AMT"))
                        {
                            col.DisplayFormat.FormatType = FormatType.Numeric;
                            col.DisplayFormat.FormatString = "#,##0";
                            col.GroupFormat.FormatType = FormatType.DateTime;
                            col.GroupFormat.FormatString = "#,##0";
                        }
                        else if (fieldName.EndsWith("_CNT"))
                        {
                            col.DisplayFormat.FormatType = FormatType.Numeric;
                            col.DisplayFormat.FormatString = "#,##0";
                            col.GroupFormat.FormatType = FormatType.DateTime;
                            col.GroupFormat.FormatString = "#,##0";
                        }
                    }
                    if (summary)
                    {
                        col.SummaryItem.SummaryType = summaryType;
                        col.SummaryItem.FieldName = fieldName;
                        if (!String.IsNullOrEmpty(formatString))
                        {
                            switch (summaryType)
                            {
                                case SummaryItemType.Sum:
                                    col.SummaryItem.DisplayFormat = String.Format("합계 {{0:{0}}}", formatString);
                                    break;
                                case SummaryItemType.Min:
                                    col.SummaryItem.DisplayFormat = String.Format("최소 {{0:{0}}}", formatString);
                                    break;
                                case SummaryItemType.Max:
                                    col.SummaryItem.DisplayFormat = String.Format("최대 {{0:{0}}}", formatString);
                                    break;
                                case SummaryItemType.Count:
                                    col.SummaryItem.DisplayFormat = String.Format("개수 {{0:{0}}}", formatString);
                                    break;
                                case SummaryItemType.Average:
                                    col.SummaryItem.DisplayFormat = String.Format("평균 {{0:{0}}}", formatString);
                                    break;
                                case SummaryItemType.Custom:
                                    col.SummaryItem.DisplayFormat = String.Format("{{0:{0}}}", formatString);
                                    break;
                                case SummaryItemType.None:
                                    col.SummaryItem.DisplayFormat = String.Format("{{0:{0}}}", formatString);
                                    break;
                                default:
                                    col.SummaryItem.DisplayFormat = String.Format("{{0:{0}}}", formatString);
                                    break;
                            }
                        }

                        if (ShowGroupPanel && group)
                        {
                            GridGroupSummaryItem item = new GridGroupSummaryItem()
                            {
                                FieldName = fieldName,
                                ShowInGroupColumnFooter = col,
                                ShowInGroupColumnFooterName = fieldName,
                                SummaryType = summaryType
                            };
                            if (!String.IsNullOrEmpty(formatString))
                            {
                                switch (summaryType)
                                {
                                    case SummaryItemType.Sum:
                                        item.DisplayFormat = String.Format("합계 {{0:{0}}}", formatString);
                                        col.SummaryItem.DisplayFormat = String.Format("합계 {{0:{0}}}", formatString);
                                        break;
                                    case SummaryItemType.Min:
                                        item.DisplayFormat = String.Format("최소 {{0:{0}}}", formatString);
                                        col.SummaryItem.DisplayFormat = String.Format("최소 {{0:{0}}}", formatString);
                                        break;
                                    case SummaryItemType.Max:
                                        item.DisplayFormat = String.Format("최대 {{0:{0}}}", formatString);
                                        col.SummaryItem.DisplayFormat = String.Format("최대 {{0:{0}}}", formatString);
                                        break;
                                    case SummaryItemType.Count:
                                        item.DisplayFormat = String.Format("개수 {{0:{0}}}", formatString);
                                        col.SummaryItem.DisplayFormat = String.Format("개수 {{0:{0}}}", formatString);
                                        break;
                                    case SummaryItemType.Average:
                                        item.DisplayFormat = String.Format("평균 {{0:{0}}}", formatString);
                                        col.SummaryItem.DisplayFormat = String.Format("평균 {{0:{0}}}", formatString);
                                        break;
                                    case SummaryItemType.Custom:
                                        item.DisplayFormat = String.Format("{{0:{0}}}", formatString);
                                        col.SummaryItem.DisplayFormat = String.Format("{{0:{0}}}", formatString);
                                        break;
                                    case SummaryItemType.None:
                                        item.DisplayFormat = String.Format("{{0:{0}}}", formatString);
                                        col.SummaryItem.DisplayFormat = String.Format("{{0:{0}}}", formatString);
                                        break;
                                    default:
                                        item.DisplayFormat = String.Format("{{0:{0}}}", formatString);
                                        col.SummaryItem.DisplayFormat = String.Format("{{0:{0}}}", formatString);
                                        break;
                                }
                            }

                            //item.DisplayFormat = String.Format("{{0:{0}}}", formatString);

                            view.GroupSummary.Add(item);
                            col.OptionsColumn.AllowGroup = DefaultBoolean.True;
                        }
                    }
                    if (ReadOnly || Editable == false || readOnly)
                    {
                        col.OptionsColumn.ReadOnly = true;
                        col.OptionsColumn.AllowEdit = false;
                        col.OptionsColumn.AllowFocus = false;
                    }
                    else
                    {
                        col.OptionsColumn.ReadOnly = false;
                        col.OptionsColumn.AllowEdit = true;
                        col.OptionsColumn.AllowFocus = true;
                    }
                    if (width > 0)
                    {
                        col.OptionsColumn.AllowSize = false;
                        col.Width = width;
                    }
                    col.Visible = visible;
                    if (visible)
                        col.VisibleIndex = view.Columns.Count;
                    return col;
                }
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
                return null;
            }
        }
        public GridColumn AddColumn(string fieldName)
        {
            return AddColumn(fieldName, null, HorzAlignment.Near, 0, FormatType.None, null, true, true, false, SummaryItemType.None, false);
        }
        public GridColumn AddColumn(string fieldName, bool visible)
        {
            return AddColumn(fieldName, null, HorzAlignment.Near, 0, FormatType.None, null, visible, true, false, SummaryItemType.None, false);
        }
        public GridColumn AddColumn(string fieldName, string caption)
        {
            return AddColumn(fieldName, caption, HorzAlignment.Near, 0, FormatType.None, null, true, true, false, SummaryItemType.None, false);
        }

        public GridColumn AddColumn(string fieldName, HorzAlignment align)
        {
            return AddColumn(fieldName, null, align, 0, FormatType.None, null, true, true, false, SummaryItemType.None, false);
        }
        public GridColumn AddColumn(string fieldName, HorzAlignment align, FormatType formatType, string formatString)
        {
            return AddColumn(fieldName, null, align, 0, formatType, formatString, true, true, false, SummaryItemType.None, false);
        }
        public GridColumn AddColumn(string fieldName, string caption, bool visible)
        {
            return AddColumn(fieldName, caption, HorzAlignment.Near, 0, FormatType.None, null, visible, true, false, SummaryItemType.None, false);
        }
        public GridColumn AddColumn(string fieldName, string caption, HorzAlignment align)
        {
            return AddColumn(fieldName, caption, align, 0, FormatType.None, null, true, true, false, SummaryItemType.None, false);
        }
        public GridColumn AddColumn(string fieldName, string caption, HorzAlignment align, FormatType formatType, string formatString)
        {
            return AddColumn(fieldName, caption, align, 0, formatType, formatString, true, true, false, SummaryItemType.None, false);
        }
        public GridColumn AddColumn(string fieldName, string caption, HorzAlignment align, FormatType formatType, string formatString, bool visible)
        {
            return AddColumn(fieldName, caption, align, 0, formatType, formatString, true, true, false, SummaryItemType.None, false);
        }
        public GridColumn AddColumn(string fieldName, string caption, HorzAlignment align, FormatType formatType, string formatString, bool readOnly, bool summary, SummaryItemType summaryType)
        {
            return AddColumn(fieldName, caption, align, 0, formatType, formatString, true, readOnly, summary, summaryType, false);
        }
        public GridColumn AddColumn(string fieldName, string caption, HorzAlignment align, FormatType formatType, string formatString, bool readOnly, bool summary, SummaryItemType summaryType, bool group)
        {
            return AddColumn(fieldName, caption, align, 0, formatType, formatString, true, readOnly, summary, summaryType, group);
        }
        #endregion

        #region AddColumns
        public void AddColumns(params string[] columns)
        {
            foreach (string col in columns)
            {
                AddColumn(col);
            }
        }
        #endregion

        #region 서브합계
        public void SummaryItemAdd(int colIndex)
        {
            GridGroupSummaryItem item = new GridGroupSummaryItem();
            item.FieldName = view.Columns[colIndex].FieldName;
            item.ShowInGroupColumnFooter = view.Columns[colIndex];
            item.ShowInGroupColumnFooterName = view.Columns[colIndex].Name;
            item.SummaryType = SummaryItemType.Sum;
            item.DisplayFormat = view.Columns[colIndex].DisplayFormat.FormatString;
            view.GroupSummary.Add(item);
        }
        public void ColumnSummary(int col)
        {
            view.Columns[col].AppearanceCell.TextOptions.HAlignment = HorzAlignment.Far;

            view.Columns[col].DisplayFormat.FormatType = FormatType.Numeric;
            view.Columns[col].DisplayFormat.FormatString = "n0";
            view.Columns[col].GroupFormat.FormatType = FormatType.Numeric;
            view.Columns[col].GroupFormat.FormatString = "n0";
            view.Columns[col].SummaryItem.FieldName = view.Columns[col].FieldName;
            view.Columns[col].SummaryItem.SummaryType = SummaryItemType.Sum;
            view.Columns[col].SummaryItem.DisplayFormat = "n0";

            SummaryItemAdd(col);
        }
        public void ColumnSummary(string col)
        {
            view.Columns[col].AppearanceCell.TextOptions.HAlignment = HorzAlignment.Far;
            view.Columns[col].DisplayFormat.FormatType = FormatType.Numeric;
            view.Columns[col].DisplayFormat.FormatString = "n0";


            view.Columns[col].GroupFormat.FormatType = FormatType.Numeric;
            view.Columns[col].GroupFormat.FormatString = "n0";

            view.Columns[col].SummaryItem.FieldName = view.Columns[col].FieldName;
            view.Columns[col].SummaryItem.SummaryType = SummaryItemType.Sum;
            view.Columns[col].SummaryItem.DisplayFormat = "n0";

            SummaryItemAdd(view.Columns[col].AbsoluteIndex);
        }
        public void ColumnSummary(int col, FormatType formatType, string formatString, SummaryItemType summaryItemType)
        {
            view.Columns[col].AppearanceCell.TextOptions.HAlignment = HorzAlignment.Far;
            view.Columns[col].DisplayFormat.FormatType = formatType;
            view.Columns[col].DisplayFormat.FormatString = formatString;

            view.Columns[col].GroupFormat.FormatType = formatType;
            view.Columns[col].GroupFormat.FormatString = formatString;

            view.Columns[col].SummaryItem.FieldName = view.Columns[col].FieldName;
            view.Columns[col].SummaryItem.SummaryType = summaryItemType;
            view.Columns[col].SummaryItem.DisplayFormat = formatString;

            if (summaryItemType != SummaryItemType.None)
                SummaryItemAdd(col);
        }
        public void ColumnSummary(string col, FormatType formatType, string formatString, SummaryItemType summaryItemType)
        {
            view.Columns[col].AppearanceCell.TextOptions.HAlignment = HorzAlignment.Far;
            view.Columns[col].DisplayFormat.FormatType = formatType;
            view.Columns[col].DisplayFormat.FormatString = formatString;

            view.Columns[col].GroupFormat.FormatType = formatType;
            view.Columns[col].GroupFormat.FormatString = formatString;

            view.Columns[col].SummaryItem.FieldName = view.Columns[col].FieldName;
            view.Columns[col].SummaryItem.SummaryType = summaryItemType;
            view.Columns[col].SummaryItem.DisplayFormat = formatString;

            if (summaryItemType != SummaryItemType.None)
                SummaryItemAdd(view.Columns[col].AbsoluteIndex);
        }
        #endregion

        #region SetColumnWidth
        public void SetColumnWidth(int colIndex, int width)
        {
            view.Columns[colIndex].OptionsColumn.AllowSize = false;
            view.Columns[colIndex].Width = width;
        }
        public void SetColumnWidth(string fieldName, int width)
        {
            view.Columns[fieldName].OptionsColumn.AllowSize = false;
            view.Columns[fieldName].Width = width;
        }
        #endregion

        #region SetColumnMerge
        public void SetColumnMerge(int colIndex, DefaultBoolean merge)
        {
            view.Columns[colIndex].OptionsColumn.AllowMerge = merge;
        }
        public void SetColumnMerge(string fieldName, DefaultBoolean merge)
        {
            view.Columns[fieldName].OptionsColumn.AllowMerge = merge;
        }
        #endregion

        #region SetColumnEditable
        public void SetColumnEditable(int colIndex, bool editable)
        {
            view.Columns[colIndex].OptionsColumn.ReadOnly = !editable;
            view.Columns[colIndex].OptionsColumn.AllowEdit = editable;
            view.Columns[colIndex].OptionsColumn.AllowFocus = editable;
            SetEditStyle();
        }
        public void SetColumnEditable(string fieldName, bool editable)
        {
            view.Columns[fieldName].OptionsColumn.ReadOnly = !editable;
            view.Columns[fieldName].OptionsColumn.AllowEdit = editable;
            view.Columns[fieldName].OptionsColumn.AllowFocus = editable;
            SetEditStyle();
        }
        #endregion

        //컬럼색상
        #region Column & Row Color
        public void SetColumnBackColor(string fieldName, Color color)
        {
            Columns[fieldName].AppearanceCell.Options.UseBackColor = true;
            Columns[fieldName].AppearanceCell.BackColor = color;
        }

        public void SetColumnForeColor(string fieldName, Color color)
        {
            Columns[fieldName].AppearanceCell.Options.UseForeColor = true;
            Columns[fieldName].AppearanceCell.ForeColor = color;
        }

        public void SetFocusedRowBackColor(Color color)
        {
            MainView.Appearance.FocusedRow.Options.UseBackColor = true;
            MainView.Appearance.FocusedRow.BackColor = color;
        }

        public void SetSelectedRowBackColor(Color color)
        {
            MainView.Appearance.SelectedRow.Options.UseBackColor = true;
            MainView.Appearance.SelectedRow.BackColor = color;
        }
        #endregion

        #region AddNewRow
        /// <summary>
        /// 그리드뷰에 새로운 Row를 추가한다.
        /// </summary>
        public int AddNewRow()
        {
            MainView.AddNewRow();
            return MainView.RowCount - 1;
            ////데이터가 없는 경우에는 DataSource에 Rows 및 컬럼정보가 없기 때문에 다시 생성해 준다.
            ////이때 기준은 사전에 정의된 필드명으로 생성한다.
            //if (view.DataRowCount == 0)
            //{
            //    DataTable dt = new DataTable();
            //    for (int i = 0; i < view.Columns.Count; i++)
            //    {
            //        dt.Columns.Add(new DataColumn(view.Columns[i].FieldName, view.Columns[i].ColumnType));
            //    }
            //    DataRow dr = dt.NewRow();
            //    dt.Rows.Add(dr);
            //    DataSource = dt;
            //}
            //else
            //{
            //    view.PostEditor();
            //    view.UpdateCurrentRow();
            //    DataTable dt = (DataTable)DataSource;
            //    DataRow dr = dt.NewRow();
            //    dt.Rows.Add(dr);
            //    DataSource = dt;
            //}
            //grid.RefreshDataSource();
            //return view.RowCount - 1;
        }

        public int AddNewRowEx()
        {
            MainView.PostEditor();
            MainView.AddNewRow();
            MainView.Focus();
            MainView.UpdateCurrentRow();
            MainView.FocusedRowHandle = MainView.RowCount - 1;
            return MainView.FocusedRowHandle;
        }

        #endregion

        #region SetEditable
        public void SetEditable(bool editable)
        {
            Editable = editable;
            ReadOnly = !editable;
            SetEditStyle();
        }
        public void SetEditable(params string[] columns)
        {
            if (columns != null && columns.Length > 0)
            {
                SetEditable(true);
                foreach (string col in columns)
                {
                    if (!String.IsNullOrEmpty(col))
                    {
                        SetColumnEditable(col, true);
                    }
                }
            }
            SetEditStyle();
        }
        public void SetEditable(bool isEdit, params string[] columns)
        {
            if (columns != null && columns.Length > 0)
            {
                SetEditable(true);
                foreach (string col in columns)
                {
                    if (!String.IsNullOrEmpty(col))
                    {
                        SetColumnEditable(col, isEdit);
                    }
                }
            }
            SetEditStyle();
        }
        public void SetEditable(params int[] columns)
        {
            if (columns != null && columns.Length > 0)
            {
                SetEditable(true);
                foreach (int col in columns)
                {
                    SetColumnEditable(col, true);
                }
            }
            SetEditStyle();
        }
        public void SetEditable(List<string> columns)
        {
            if (columns != null && columns.Count > 0)
            {
                SetEditable(true);
                foreach (string col in columns)
                {
                    if (!String.IsNullOrEmpty(col))
                    {
                        SetColumnEditable(col, true);
                    }
                }
            }
            SetEditStyle();
        }
        public void SetEditable(List<int> columns)
        {
            if (columns != null && columns.Count > 0)
            {
                SetEditable(true);
                foreach (int col in columns)
                {
                    SetColumnEditable(col, true);
                }
            }
            SetEditStyle();
        }
        #endregion

        #region SetVisible
        public void SetVisible(bool visible, params string[] columns)
        {
            if (view is BandedGridView)
            {
                BandedGridView bView = view as BandedGridView;

                foreach (string col in columns)
                {
                    if (bView.Columns[col] != null)
                    {
                        bView.Columns[col].Visible = visible;
                        bView.Columns[col].OwnerBand.Visible = visible;
                    }
                }

            }
            else
            {
                foreach (string col in columns)
                {
                    if (view.Columns[col] != null)
                    {
                        view.Columns[col].Visible = visible;
                    }
                }
            }

        }
        public void SetVisible(bool visible, params int[] columns)
        {
            foreach (int col in columns)
            {
                if (view.Columns[col] != null)
                {
                    view.Columns[col].Visible = visible;
                }
            }
        }

        public void SetVisible(GridView view, bool visible, params string[] columns)
        {
            foreach (string col in columns)
            {
                if (view.Columns[col] != null)
                {
                    view.Columns[col].Visible = visible;
                }
            }
        }
        #endregion

        #region SetFocus
        public void SetFocus(int rowHandle, int colIndex)
        {
            view.FocusedColumn = view.Columns[colIndex];
            view.FocusedRowHandle = rowHandle;
            view.ShowEditor();
        }
        public void SetFocus(int rowHandle, string fieldName)
        {
            view.FocusedColumn = view.Columns[fieldName];
            view.FocusedRowHandle = rowHandle;
            view.ShowEditor();
        }
        #endregion

        #region SetWidth
        public void SetWidth(int colIndex, int width, bool isFixed = true)
        {
            view.Columns[colIndex].MinWidth = width;
            view.Columns[colIndex].OptionsColumn.FixedWidth = isFixed;
        }
        public void SetWidth(string fieldName, int width, bool isFixed = true)
        {
            view.Columns[fieldName].MinWidth = width;
            view.Columns[fieldName].OptionsColumn.FixedWidth = isFixed;
        }
        #endregion

        #region SetFormat
        public void SetFormat(int colIndex, FormatType formatType, string formatString)
        {
            view.Columns[colIndex].DisplayFormat.FormatType = formatType;
            view.Columns[colIndex].DisplayFormat.FormatString = formatString;
        }
        public void SetFormat(string fieldName, FormatType formatType, string formatString)
        {
            view.Columns[fieldName].DisplayFormat.FormatType = formatType;
            view.Columns[fieldName].DisplayFormat.FormatString = formatString;
        }
        #endregion

        #region SetHorzAlign
        public void SetHorzAlign(int colIndex, HorzAlignment hAlign)
        {
            view.Columns[colIndex].AppearanceCell.Options.UseTextOptions = true;
            view.Columns[colIndex].AppearanceCell.TextOptions.HAlignment = hAlign;
        }
        public void SetHorzAlign(string fieldName, HorzAlignment hAlign)
        {
            view.Columns[fieldName].AppearanceCell.Options.UseTextOptions = true;
            view.Columns[fieldName].AppearanceCell.TextOptions.HAlignment = hAlign;
        }
        #endregion

        #region SetMerge
        public void SetMerge(bool mergeYn)
        {
            view.OptionsView.AllowCellMerge = mergeYn;
        }
        public void SetMerge(List<string> columns)
        {
            if (columns != null && columns.Count > 0)
            {
                view.OptionsView.AllowCellMerge = true;
                foreach (string col in columns)
                {
                    if (!String.IsNullOrEmpty(col))
                    {
                        mMergeBaseColumnNames.Add(col);
                        if (String.IsNullOrEmpty(this.mMergeBaseColumnName))
                            this.mMergeBaseColumnName = col;
                        SetCellMerge(col, DefaultBoolean.True);
                    }
                }
            }
        }
        public void SetMerge(List<int> columns)
        {
            if (columns != null && columns.Count > 0)
            {
                view.OptionsView.AllowCellMerge = true;
                foreach (int col in columns)
                {
                    if (String.IsNullOrEmpty(this.mMergeBaseColumnName))
                    {
                        this.mMergeBaseColumnName = this.Columns[col].FieldName;
                    }
                    SetCellMerge(col, DefaultBoolean.True);
                }
            }
        }
        #endregion

        #region SetCellMerge

        public void SetCellMerge(int colIndex, DefaultBoolean mergeYn)
        {
            if (view.Columns.Count > colIndex)
                view.Columns[colIndex].OptionsColumn.AllowMerge = mergeYn;
        }
        public void SetCellMerge(string fieldName, DefaultBoolean mergeYn)
        {
            if (IsExitsColumn(fieldName))
                view.Columns[fieldName].OptionsColumn.AllowMerge = mergeYn;
        }

        #endregion

        #region SetColumnEdit
        public void SetColumnEdit(int colIndex, RepositoryItem item)
        {
            view.Columns[colIndex].ColumnEdit = item;
            view.Columns[colIndex].ColumnEdit.EditValueChanged += RepositoryItemEditValueChanged;
        }
        public void SetColumnEdit(string fieldName, RepositoryItem item)
        {
            view.Columns[fieldName].ColumnEdit = item;
            view.Columns[fieldName].ColumnEdit.EditValueChanged += RepositoryItemEditValueChanged;
        }
        void RepositoryItemEditValueChanged(object sender, EventArgs e)
        {
            view.PostEditor();
            //BeginInvoke(new MethodInvoker(delegate
            //{
            //	view.PostEditor();
            //}));
        }
        #endregion

        #region SetRowNumber
        public void SetRowNumber()
        {
            var col = view.Columns.Add();
            col.FieldName = "N#";
            col.Visible = true;
            col.UnboundType = UnboundColumnType.Integer;
            col.AppearanceCell.TextOptions.HAlignment = HorzAlignment.Center;
            col.AppearanceCell.BackColor = Color.LightSeaGreen;
            col.AppearanceCell.ForeColor = Color.White;
            col.OptionsColumn.AllowFocus = false;
            col.OptionsColumn.AllowEdit = false;
            view.CustomUnboundColumnData += view_CustomUnboundColumnData;
        }

        void view_CustomUnboundColumnData(object sender, CustomColumnDataEventArgs e)
        {
            if (e.IsGetData)
                e.Value = e.ListSourceRowIndex + 1;
        }
        #endregion

        #region ShowInCustomizationForm
        /// <summary>
        /// CustomizationForm 사용자정의 보이기/숨김
        /// </summary>
        /// <param name="visible">보이기/숨김</param>
        /// <param name="columns">컬럼 Field</param>
        public void SetShowInCustomizationForm(bool visible, params string[] columns)
        {
            if (view is BandedGridView)
            {
                BandedGridView bView = view as BandedGridView;

                foreach (string col in columns)
                {
                    bView.Columns[col].OptionsColumn.ShowInCustomizationForm = visible;
                    bView.Columns[col].OwnerBand.Visible = visible;
                }

            }
            else
            {
                foreach (string col in columns)
                {
                    view.Columns[col].OptionsColumn.ShowInCustomizationForm = visible;
                }
            }

        } 
        #endregion
        public bool IsExitsColumn(string fieldName)
        {
            return view.Columns.Cast<GridColumn>().Any(x => x.FieldName == fieldName);
        }

        public void Clear()
        {
            if (this.DataSource != null && this.DataTable is DataTable)
            {
                (this.DataTable as DataTable).Rows.Clear();
                this.MainView.RefreshData();
            }
        }

        public void SetEnable(bool bEnable = false)
        {
            this.MainView.OptionsBehavior.ReadOnly = !bEnable;
            this.ReadOnly = !bEnable;
        }

        public void SetOrgAddKey(bool isOrgAddColumn, params string[] orgAddColumn)
        {
            misOrgAddColumn = isOrgAddColumn;
            mOrgAddColumn = orgAddColumn;
        }

        private void SetEditStyle()
        {
            bool bEditable = false;
            foreach (GridColumn col in view.Columns)
            {
                if (col.OptionsColumn.AllowEdit == true)
                {
                    bEditable = true;
                    break;
                }
            }
            view.OptionsSelection.EnableAppearanceFocusedCell = bEditable;
            view.Appearance.FocusedCell.BorderColor = Color.Red;
            view.Appearance.FocusedCell.BackColor = Color.Yellow;
            view.Appearance.FocusedCell.ForeColor = Color.Black;
            view.Appearance.FocusedCell.Options.UseBorderColor = bEditable;
            view.Appearance.FocusedCell.Options.UseBackColor = bEditable;
            view.FocusRectStyle = (bEditable) ? DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.CellFocus : DrawFocusRectStyle.RowFocus;
        }

        #endregion

        #region // GetChangedRows /////////////////////////////////////////////
        public List<DataRow> GetChangedRows()
        {
            List<DataRow> rows = new List<DataRow>();
            if (this.grid.DataSource != null && this.grid.DataSource.GetType() == typeof(DataTable))
            {
                rows = (this.grid.DataSource as DataTable).AsEnumerable().Where(row => row.RowState == DataRowState.Modified).ToList();
            }
            return rows;
        }
        #endregion

        #region // EmptyDataTableBinding //////////////////////////////////////
        public void EmptyDataTableBinding(bool isSetFormatType = false)
        {
            DataTable dt = new DataTable();
            foreach (GridColumn column in view.Columns)
            {
                if (isSetFormatType)
                {
                    if (!dt.Columns.Contains(column.FieldName))
                    {
                        if (column.DisplayFormat.FormatType == FormatType.DateTime)
                        {
                            dt.Columns.Add(column.FieldName, typeof(DateTime));
                        }
                        else if (column.DisplayFormat.FormatType == FormatType.Numeric)
                        {
                            dt.Columns.Add(column.FieldName, typeof(Decimal));
                        }
                        else
                        {
                            dt.Columns.Add(column.FieldName, column.ColumnType);
                        }
                    }
                }
                else
                {
                    dt.Columns.Add(column.FieldName, column.ColumnType);
                }

            }

            grid.DataSource = dt;
        }
        #endregion

        public void CheckSelect(bool IsCheck, string chkColumnName = null, string notColumnName = null, string condition = null)
        {
            if (String.IsNullOrEmpty(chkColumnName))
                chkColumnName = "SEL_YN";

            ((DataView)view.DataSource).Table
                .Select("SEL_YN='" + ((IsCheck) ? "N" : "Y") + "'" + (String.IsNullOrEmpty(condition) ? "" : " AND " + condition)).ToList<DataRow>()
                    .ForEach(r => r[chkColumnName] = (IsCheck) ? "Y" : "N");
        }

        public void RepositoryButtonClear(string columnName)
        {
            if (view.Columns.Cast<GridColumn>().Any(x => x.FieldName.Equals(columnName)))
            {
                if (view.Columns[columnName].ColumnEdit != null)
                {
                    if (view.Columns[columnName].ColumnEdit.GetType() == typeof(RepositoryItemSpinEdit))
                        ((RepositoryItemSpinEdit)view.Columns[columnName].ColumnEdit).Buttons.Clear();
                }
            }
        }

        public DataTable ToTable()
        {
            if (view.DataSource == null)
                return null;
            else
                return ((DataView)view.DataSource).Table;
        }

        public void SetMasterDetailOption()
        {
            SetMasterDetailOptionView(this.MainView);
            AddColumn("D", "D");

            this.MainView.Columns["D"].Width = 20;
            this.MainView.Columns["D"].MaxWidth = 20;
        }

        public void SetMasterDetailOptionView(GridView view)
        {
            view.OptionsDetail.SmartDetailExpand = true;
            view.OptionsDetail.AllowExpandEmptyDetails = true;
            view.OptionsDetail.AllowOnlyOneMasterRowExpanded = false;
            //view.OptionsDetail.AutoZoomDetail = true;
            //view.OptionsDetail.DetailMode = DetailMode.Embedded;
            view.OptionsDetail.EnableDetailToolTip = true;
            //view.OptionsDetail.ShowEmbeddedDetailIndent = DevExpress.Utils.DefaultBoolean.True;
            view.OptionsDetail.SmartDetailExpandButtonMode = DetailExpandButtonMode.AlwaysEnabled;
            view.OptionsDetail.SmartDetailHeight = true;
            view.OptionsDetail.ShowDetailTabs = true;
            view.OptionsDetail.EnableMasterViewMode = true;

            view.OptionsView.ShowDetailButtons = true;
            view.OptionsView.AnimationType = DevExpress.XtraGrid.Views.Base.GridAnimationType.AnimateAllContent;
            view.OptionsView.AutoCalcPreviewLineCount = true;
            //view.OptionsView.ColumnAutoWidth = true;
            view.OptionsView.ColumnHeaderAutoHeight = DevExpress.Utils.DefaultBoolean.True;
            view.OptionsView.RowAutoHeight = true;
            //view.OptionsView.ShowAutoFilterRow = false;
            view.OptionsView.ShowButtonMode = DevExpress.XtraGrid.Views.Base.ShowButtonModeEnum.ShowAlways;
            view.OptionsView.ShowChildrenInGroupPanel = true;
            //view.OptionsView.ShowFilterPanelMode = DevExpress.XtraGrid.Views.Base.ShowFilterPanelMode.ShowAlways;
            //view.OptionsView.ShowFooter = true;
            //view.OptionsView.ShowGroupPanel = true;
            //view.OptionsView.ShowGroupPanelColumnsAsSingleRow = true;
            view.OptionsView.ShowGroupedColumns = true;
            view.OptionsView.ShowHorizontalLines = DevExpress.Utils.DefaultBoolean.True;
            view.OptionsView.ShowViewCaption = false;
            view.OptionsView.ShowPreview = true;
            view.OptionsView.WaitAnimationOptions = WaitAnimationOptions.Indicator;

            view.DetailVerticalIndent = 0;


            //AddColumn("D", "D");

            //view.Columns["D"].Width = 20;
            //view.Columns["D"].MaxWidth = 20;
        }


        public void ExpandAllRows()
        {
            this.MainView.BeginUpdate();
            try
            {
                int dataRowCount = this.MainView.DataRowCount;
                for (int rHandle = 0; rHandle < dataRowCount; rHandle++)
                    this.MainView.SetMasterRowExpanded(rHandle, true);
            }
            finally
            {
                this.MainView.EndUpdate();
            }
        }
    }
}