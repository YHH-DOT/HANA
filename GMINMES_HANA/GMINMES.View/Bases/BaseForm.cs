#region DocumentInfomation
/*
 * File			: BaseForm
 * Created		: 2018.12.24
 * Last Updated : 2018.12.24
 * Author		: Yoo byoungnam
 * Description  : 기준 폼 (각 모듈별 상속받아서 화면을 개발한다.)
 * Version		: 1.1.0.1
 
 * Environment  : MS Visual Studio 2017
 * Revisions    :
 * ----------------------------------------------------------------------
 * Updated by     Date     Release     Description
 * ----------------------------------------------------------------------
 */
#endregion

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using System.Drawing;
using System.Reflection;
using System.Data;

using DevExpress.XtraEditors;
using DevExpress.XtraBars;
using DevExpress.Utils;
using DevExpress.XtraSplashScreen;
using DevExpress.XtraLayout;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Columns;

using GMINMES.Models;
using GMINMES.Util;
using GMINMES.Util.Handler;
using GMINMES.Util.Resources;
using GMINMES.View;
using GMINMES.Win.Utils;
using GMINMES.Win.Utils.Enums;
using GMINMES.Win.Comm.HttpClients;
using GMINMES.View.Controls;
using GMINMES.View.UserControls;
using GMINMES.View.GridControls;
using GMINMES.View.Interfaces;
using GMINMES.View.Models;
using GMINMES.View.Helper;
using GMINMES.View.Enums;
using GMINMES.View.Handler;
using System.Drawing.Imaging;
using System.IO;
using System.Threading;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraTreeList.Columns;
using DevExpress.XtraTreeList.Nodes;
using GMINMES.View.TreeControls;
using GMINMES.View.Functions;

namespace GMINMES.View.Bases
{
    [ToolboxItem(false)]
    public partial class BaseForm : XtraForm, IBaseForm, IToolbar
    {
        //---------------------------------------------------------------------
        // 변수선언
        //---------------------------------------------------------------------
        #region Variables

        private bool mIsLoaded = false;

        private string mMainParent;

        //화면정보
        private NavMenuItem mNavMenuItemData;

        //툴바구성정보
        private ToolbarButtons mToolbarButtons = new ToolbarButtons();

        //편집모드(List, New, Modify)
        private EditModeEnum mEditMode = EditModeEnum.List;

        //폼 도킹상태(MDIDocking, MDIFloating)
        private DockStyleEnum mDockStyle = DockStyleEnum.MDIDocking;

        //뷰 컨트롤을 사용하는 경우 메인 뷰의 이름(이벤트 전달을 위함)
        private string mMainView = String.Empty;

        //폼에 전달된 파라미터 데이터
        private object mParamData = null;

        //폼에 전달된 파라미터 데이터
        private DataTable mParamDataTable = null;

        //폼에 전달된 참조 데이터
        private object mReferData = null;

        //폼에서 반환하는 데이터
        private object mReturnData = null;

        //승인처리를 위한 데이터
        private object mAprvData = null;

        //에디터 폼의 경우 변경된 건수를 기록함
        private int mChangedDataCount = 0;

        //탭 이미지
        private Image mTabImage = null;

        //다이얼로그 폼 여부
        private bool mIsDialog = false;

        //시간체크를 위한 변수 선언
        private DateTime mStartTime = DateTime.Now;
        private DateTime mEndTime = DateTime.Now;
        private DateTime mRecvTime = DateTime.Now;
        private DateTime mGridTime = DateTime.Now;
        private int mTotalSec = 0;
        private int mRecvSec = 0;
        private int mGridSec = 0;

        public bool mBarVisible { set { this.barTools.Visible = value; } }
        public bool mBarStatusBarVisible { set { this.barStatusBar.Visible = value; } }

        //자동재조회여부
        private bool mIsAutoRefresh = true;

        public enum ValiType
        {
            Require
            , NotZero
        }

        public List<Control> mAllControls = null;

        #endregion

        //---------------------------------------------------------------------
        // 델리게이트 이벤트
        //---------------------------------------------------------------------
        #region delegate Events

        //저장버튼 처리에 대한 콜백 이벤트
        public delegate void SaveCallback(object arg, object data);

        //삭제버튼 처리에 대한 콜백 이벤트
        public delegate void DeleteCallback(object arg, object data);
        #endregion

        //---------------------------------------------------------------------
        // 폼 생성함수
        //---------------------------------------------------------------------
        #region Constructor
        public BaseForm()
        {
            InitializeComponent();
            InitEvents();

            // TODO : 필요없응 삭제할것
            #region TODO : 필요없응 삭제할것
            barStaticFormId.ItemDoubleClick += delegate (object sender, ItemClickEventArgs e)
               {
                   if (Control.ModifierKeys == Keys.Control)
                   {
                       Clipboard.SetText(barStaticFormId.Caption);
                   }
               };
            #endregion

        }


        #endregion

        //---------------------------------------------------------------------
        // 이벤트 할당
        //---------------------------------------------------------------------
        #region InitEvents
        private void InitEvents()
        {
            //종료버튼 이벤트
            this.FormClosing += BaseForm_FormClosing;
            this.FormClosed += BaseForm_FormClosed;

            //툴바버튼 이벤트
            this.barButtonNew.ItemClick += ToolbarButtonClick;
            this.barButtonCopy.ItemClick += ToolbarButtonClick;
            this.barButtonSave.ItemClick += ToolbarButtonClick;
            this.barButtonSaveAndClose.ItemClick += ToolbarButtonClick;
            this.barButtonSaveAndNew.ItemClick += ToolbarButtonClick;
            this.barButtonCancel.ItemClick += ToolbarButtonClick;
            this.barButtonDelete.ItemClick += ToolbarButtonClick;
            this.barButtonValidate.ItemClick += ToolbarButtonClick;
            this.barButtonConfirm.ItemClick += ToolbarButtonClick;
            this.barButtonRefresh.ItemClick += ToolbarButtonClick;
            this.barButtonPrevious.ItemClick += ToolbarButtonClick;
            this.barButtonNext.ItemClick += ToolbarButtonClick;
            this.barButtonDownload.ItemClick += ToolbarButtonClick;
            this.barButtonExport.ItemClick += ToolbarButtonClick;
            this.barButtonPreview.ItemClick += ToolbarButtonClick;
            this.barButtonPrint.ItemClick += ToolbarButtonClick;
            this.barButtonClose.ItemClick += barButtonClose_ItemClick;
        }


        #endregion

        //---------------------------------------------------------------------
        // 사용자 정의 프로퍼티
        //---------------------------------------------------------------------
        #region User defined Properties

        [Browsable(false)]
        public string MainParent
        {
            get { return this.mMainParent; }
            set { this.mMainParent = value; }
        }

        /// <summary>
        /// 화면정보
        /// </summary>
        [Browsable(false)]
        public NavMenuItem NavMenuItemData
        {
            get { return this.mNavMenuItemData; }
            set
            {
                this.mNavMenuItemData = value;

            }
        }

        /// <summary>
        /// 편집모드(List, New, Modify)
        /// </summary>
        [Browsable(false)]
        public EditModeEnum EditMode
        {
            get { return this.mEditMode; }
            set
            {
                this.mEditMode = value;
                this.barStatusBarEditMode.Caption = this.mEditMode.ToString().ToUpper();
            }
        }

        /// <summary>
        /// 뷰 컨트롤을 사용하는 경우 메인 뷰의 이름
        /// </summary>
        [Browsable(false)]
        public string MainView
        {
            get { return this.mMainView; }
            set { this.mMainView = value; }
        }

        /// <summary>
        /// 폼에 전달된 파라미터 데이터
        /// </summary>
        [Browsable(false)]
        public object ParamData
        {
            get { return this.mParamData; }
            set { this.mParamData = value; }
        }

        /// <summary>
        /// 폼에 전달된 DataTable 데이터
        /// </summary>
        [Browsable(false)]
        public DataTable ParamDataTable
        {
            get { return this.mParamDataTable; }
            set { this.mParamDataTable = value; }
        }

        /// <summary>
        /// 폼에 전달된 참조 데이터
        /// </summary>
        [Browsable(false)]
        public object ReferData
        {
            get { return this.mReferData; }
            set { this.mReferData = value; }
        }

        /// <summary>
        /// 폼에서 반환할 리턴 데이터
        /// </summary>
        [Browsable(false)]
        public object ReturnData
        {
            get { return this.mReturnData; }
            set { this.mReturnData = value; }
        }

        /// <summary>
        /// 승인처리를 위한 정보 데이터
        /// </summary>
        [Browsable(false)]
        public object AprvData
        {
            get { return this.mAprvData; }
            set { this.mAprvData = value; }
        }

        /// <summary>
        /// 폼의 데이터 변경 건수(누적)
        /// </summary>
        [Browsable(false)]
        public int ChangedDataCount
        {
            get { return this.mChangedDataCount; }
            set { this.mChangedDataCount = value; }
        }

        /// <summary>
        /// 화면 툴바구성 정보
        /// </summary>
        [Browsable(false)]
        public ToolbarButtons ToolbarButtons
        {
            get { return this.mToolbarButtons; }
            set
            {
                this.mToolbarButtons = value;
                //SetPermission(null);
            }
        }

        /// <summary>
        /// 폼의 도킹상태에 대한 속성값
        /// </summary>
        [Browsable(false)]
        public DockStyleEnum DockStyle
        {
            get { return this.mDockStyle; }
            set { this.mDockStyle = value; }
        }

        /// <summary>
        /// 탭에 표시되는 이미지
        /// </summary>
        [Browsable(false)]
        public Image TabImage
        {
            get { return this.mTabImage; }
            set { this.mTabImage = value; }
        }

        /// <summary>
        /// 다이얼로드 폼 여부
        /// </summary>
        [Browsable(false)]
        public bool IsDialog
        {
            get { return this.mIsDialog; }
            set { this.mIsDialog = value; }
        }

        [Browsable(false)]
        public bool IsAutoRefresh
        {
            get { return this.mIsAutoRefresh; }
            set { this.mIsAutoRefresh = value; }
        }

        /// <summary>
        /// 로딩완료여부
        /// </summary>
        [Browsable(false)]
        public bool IsLoaded
        {
            get { return this.mIsLoaded; }
            private set { this.mIsLoaded = value; }
        }

        /// <summary>
        /// 툴바숨김여부
        /// </summary>
        [Browsable(false)]
        public bool VisibleToolbar
        {
            get { return barTools.Visible; }
            set { barTools.Visible = value; }
        }

        /// <summary>
        /// 상태바 숨김여부
        /// </summary>
        [Browsable(false)]
        public bool VisibleStatusbar
        {
            get { return barStatusBar.Visible; }
            set { barStatusBar.Visible = value; }
        }

        #endregion

        //---------------------------------------------------------------------
        // 이벤트 : barButtonClose_ItemClick
        // 툴바의 종료버튼을 클릭했을 때의 이벤트 처리
        // 폼을 닫는다.
        //---------------------------------------------------------------------
        #region barButtonClose_ItemClick
        void barButtonClose_ItemClick(object sender, ItemClickEventArgs e)
        {
            //출하등록 Edit Form 종료 시 확정된 Lot리스트 삭제 후 종료
            if ((this.Name == "PD460110E10") && (this.EditMode == EditModeEnum.New))
            {
                MsgBox.Show("취소 버튼을 클릭하여 종료하시기 바랍니다.");
                return;
            }
            else
            { 
                Close();
            }
        }
        #endregion

        #region 폼 종료이벤트(FormClosing, FormClosed)
        /// <summary>
        /// 폼이 종료되기 직전 이벤트
        /// 폼 변경건수가 0보다 큰 경우 DialogResult.OK를 반환한다.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        void BaseForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {          
                if (mChangedDataCount > 0)
                {
                    //DialogResult 반환값을 설정한다.
                    this.DialogResult = DialogResult.OK;

                    //부모폼명이 있고 다이얼로그창이 아닌 경우 폼을 찾아서 콜백 처리
                    if (!this.mIsDialog && !String.IsNullOrEmpty(this.MainParent))
                    {
                        Form form = FormHelper.GetParentForm(this.MainParent);
                        if (form != null)
                            ((IBaseForm)form).CallChildCallback(this.ReturnData);
                    }
                }
            }
            catch { }
        }

        /// <summary>
        /// 폼이 종료된 후 발생하는 이벤트
        /// 레이아웃 컨트롤 초기화
        /// 폼 종료정보 서버 전송
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        void BaseForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            try
            {
                //화면잔상이 남는 것을 방지하기 위해서 먼저 Hide한 후 나머지를 처리한다.
                this.Hide();

                //즐겨찾기정보(폼의 오픈 및 종료정보)의 종료일시를 업데이트한다.
                if (this.mNavMenuItemData != null && !this.mIsDialog && String.IsNullOrEmpty(this.MainParent))
                {
                    FormOpenLogHandler.UpdateFavorite(this.mNavMenuItemData.MenuId);
                }
            }
            catch { }
        }
        #endregion

        //---------------------------------------------------------------------
        // 사용자 정의 메서드
        //---------------------------------------------------------------------
        #region User Define Method		

        /// <summary>
        /// 폼 종료 메소드
        /// </summary>
        public void FormClose()
        {
            Close();
        }

        /// <summary>
        /// 화면정보를 가져오는 메소드
        /// </summary>
        /// <returns>화면정보 클래스</returns>
        public NavMenuItem GetNavMenuItem()
        {
            return this.mNavMenuItemData;
        }

        /// <summary>
        /// 화면정보 설정 메소드
        /// </summary>
        /// <param name="navMenuItem">화면정보 클래스</param>
        public void SetNavMenuItem(NavMenuItem navMenuItem)
        {
            this.mNavMenuItemData = navMenuItem;
        }

        /// <summary>
        /// 상태바의 표시여부 설정 메소드
        /// </summary>
        /// <param name="visible">표시여부</param>
        public void SetStatusBarVisible(bool visible)
        {
            this.barStatusBar.Visible = visible;
        }

        /// <summary>
        /// 메시지 설정 메소드
        /// </summary>
        /// <param name="message">표시할 메시지</param>
        public void SetMessage(string message)
        {
            this.barStatusBarMessage.Caption = message.Trim();
        }

        public void SetRecords(int totalRecords)
        {
            SetRecords(totalRecords, totalRecords);
        }

        public void SetRecords(int totalRecords, int currentRecords)
        {
            this.barStatusBarRecords.Caption = (totalRecords == currentRecords) ? totalRecords.ToString() + " records." : String.Format("{0} / {1} records.", currentRecords, totalRecords);
        }

        /// <summary>
        /// 폼 데이터 변경건수를 (1) 증가시키는 메소드
        /// </summary>
        public void SetChangedDataCount()
        {
            this.mChangedDataCount++;
        }

        /// <summary>
        /// 툴바의 표시여부를 설정하는 메소드
        /// </summary>
        /// <param name="visible">표시여부(True/False)</param>
        public void ToolbarVisible(bool visible)
        {
            this.barTools.Visible = visible;
        }

        /// <summary>
        /// 툴바 버튼 표시여부를 설정하는 메소드
        /// </summary>
        /// <param name="barButtonItem">툴바버튼</param>
        /// <param name="visible">표시여부(True/False)</param>
        public void ToolbarButtonVisible(BarButtonItem barButtonItem, bool visible)
        {
            barButtonItem.Visibility = (visible) ? BarItemVisibility.Always : BarItemVisibility.Never;
        }

        /// <summary>
        /// 툴바 버튼 클릭에 대한 처리 메소드(이벤트 할당)
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public void ToolbarButtonClick(object sender, ItemClickEventArgs e)
        {
            if (!String.IsNullOrEmpty(this.MainView) && this.Controls[this.MainView] != null)
            {
                //메인뷰가 있는 경우 -> 메인뷰의 메서드 호출

            }
            else
            {
                //this.GetType().GetMethod(e.Item.Name.Replace("barButton", "Act")).Invoke(this, );

                //메인뷰가 없는 경우 -> 폼메서드 호출
                switch (e.Item.Name)
                {
                    case "barButtonNew": ActNew(); break;
                    case "barButtonCopy": ActCopy(); break;
                    case "barButtonSave": ActSave(); break;
                    case "barButtonSaveAndClose": ActSaveAndClose(); break;
                    case "barButtonSaveAndNew": ActSaveAndNew(); break;
                    case "barButtonCancel": ActCancel(); break;
                    case "barButtonDelete": ActDelete(); break;
                    case "barButtonValidate": ActValidate(); break;
                    case "barButtonConfirm": ActConfirm(); break;
                    case "barButtonRefresh": ActRefresh(); break;
                    case "barButtonPrevious": ActPrevious(); break;
                    case "barButtonNext": ActNext(); break;
                    case "barButtonDownload": ActDownload(); break;
                    case "barButtonExport": ActExport(); break;
                    case "barButtonExportSelected": ActExportSelected(); break;
                    case "barButtonExportPdf": ActExport(); break;
                    case "barButtonExportXls": ActExport(); break;
                    case "barButtonExportXlsx": ActExport(); break;
                    case "barButtonPreview": ActPreview(); break;
                    case "barButtonPrint": ActPrint(); break;
                    default: break;
                }
            }
        }

        //차일드 폼에서 호출하는 콜백함수
        public void CallChildCallback(object returnData = null)
        {
            ChildCallback(returnData);
        }

        /// <summary>
        /// 툴바버튼을 설정한다.
        /// 권한적용 로직이 적용된다.
        /// </summary>
        /// <param name="toolbarButtons">툴바버튼 클래스</param>
        public void SetToolbarButtons(ToolbarButtons toolbarButtons)
        {
            ToolbarButtons = toolbarButtons;
            SetPermission(null);
        }
        public void SetToolbarButtons(
            bool isNew = false,
            bool isCopy = false,
            bool isSave = false,
            bool isSaveAndClose = false,
            bool isSaveAndNew = false,
            bool isCancel = false,
            bool isDelete = false,
            bool isRefresh = false,
            bool isConfirm = false,
            bool isPrevious = false,
            bool isNext = false,
            bool isDownload = false,
            bool isExport = false,
            bool isPreview = false,
            bool isPrint = false)
        {
            SetToolbarButtons(new ToolbarButtons()
            {
                New = isNew,
                Copy = isCopy,
                Save = isSave,
                SaveAndClose = isSaveAndClose,
                SaveAndNew = isSaveAndNew,
                Cancel = isCancel,
                Delete = isDelete,
                Refresh = isRefresh,
                Confirm = isConfirm,
                Previous = isPrevious,
                Next = isNext,
                Download = isDownload,
                Export = isExport,
                Preview = isPreview,
                Print = isPrint
            });
        }

        public void SetToolbarButtonsEach(
            bool? isNew = null,
            bool? isCopy = null,
            bool? isSave = null,
            bool? isSaveAndClose = null,
            bool? isSaveAndNew = null,
            bool? isCancel = null,
            bool? isDelete = null,
            bool? isRefresh = null,
            bool? isConfirm = null,
            bool? isPrevious = null,
            bool? isNext = null,
            bool? isDownload = null,
            bool? isExport = null,
            bool? isPreview = null,
            bool? isPrint = null)
        {
            ToolbarButtons.New = isNew == null ? ToolbarButtons.New : (bool)isNew;
            ToolbarButtons.Copy = isCopy == null ? ToolbarButtons.Copy : (bool)isCopy;
            ToolbarButtons.Save = isSave == null ? ToolbarButtons.Save : (bool)isSave;
            ToolbarButtons.SaveAndClose = isSaveAndClose == null ? ToolbarButtons.SaveAndClose : (bool)isSaveAndClose;
            ToolbarButtons.SaveAndNew = isSaveAndNew == null ? ToolbarButtons.SaveAndNew : (bool)isSaveAndNew;
            ToolbarButtons.Cancel = isCancel == null ? ToolbarButtons.Cancel : (bool)isCancel;
            ToolbarButtons.Delete = isDelete == null ? ToolbarButtons.Delete : (bool)isDelete;
            ToolbarButtons.Refresh = isRefresh == null ? ToolbarButtons.Refresh : (bool)isRefresh;
            ToolbarButtons.Confirm = isConfirm == null ? ToolbarButtons.Confirm : (bool)isConfirm;
            ToolbarButtons.Previous = isPrevious == null ? ToolbarButtons.Previous : (bool)isPrevious;
            ToolbarButtons.Confirm = isConfirm == null ? ToolbarButtons.Confirm : (bool)isConfirm;
            ToolbarButtons.Previous = isPrevious == null ? ToolbarButtons.Previous : (bool)isPrevious;
            ToolbarButtons.Next = isNext == null ? ToolbarButtons.Next : (bool)isNext;
            ToolbarButtons.Download = isDownload == null ? ToolbarButtons.Download : (bool)isDownload;
            ToolbarButtons.Export = isExport == null ? ToolbarButtons.Export : (bool)isExport;
            ToolbarButtons.Preview = isPreview == null ? ToolbarButtons.Preview : (bool)isPreview;
            ToolbarButtons.Print = isPrint == null ? ToolbarButtons.Print : (bool)isPrint;

            SetPermission(null);
        }

        /// <summary>
        /// 툴바버튼을 가져온다.
        /// </summary>
        /// <returns>툴바버튼 클래스</returns>
        public ToolbarButtons GetToolbarButtons()
        {
            return ToolbarButtons;
        }

        #endregion

        #region 시간체크를 위한 메소드

        //조회시작시간설정
        public void SetStartTime()
        {
            this.mStartTime = DateTime.Now;
        }
        //조회종료시간설정
        public void SetEndTime()
        {
            this.mEndTime = DateTime.Now;
            this.mTotalSec = Math.Abs(this.mStartTime.Subtract(this.mEndTime).Seconds);
            this.mRecvSec = Math.Abs(this.mStartTime.Subtract(this.mRecvTime).Seconds);
            this.mGridSec = Math.Abs(this.mGridTime.Subtract(this.mEndTime).Seconds);
        }
        //서버수신완료시간설정
        public void SetRecvTime()
        {
            this.mRecvTime = DateTime.Now;
        }
        //그리드 데이터 반영 시작시간 설정
        public void SetGridTime()
        {
            this.mGridTime = DateTime.Now;
        }
        //총소요시간(초) 반환
        public int GetTotalSec()
        {
            return this.mTotalSec;
        }
        //서버수신시간(초) 반환
        public int GetRecvSec()
        {
            return this.mRecvSec;
        }
        //그리드 생성 시작시간(초) 반환
        public int GetGridSec()
        {
            return this.mGridSec;
        }

        //소요시간정보를 화면에 보여준다.
        public void ShowElapseTime()
        {
            SetMessage(String.Format("총소요시간: {0} sec, 서버통신시간: {1} sec, 그리드생성시간: {2} sec", GetTotalSec(), GetRecvSec(), GetGridSec()));
        }
        #endregion

        #region WaitWindow Show & Hide
        public void ShowWait()
        {
            ShowWait(null);
        }
        public void ShowWait(string msg)
        {
            try
            {
                if (SplashScreenManager.Default == null)
                {
                    SplashScreenManager.ShowForm(typeof(WaitWindow), true, false);
                }
                else
                {
                    if (!SplashScreenManager.Default.IsSplashFormVisible)
                        SplashScreenManager.Default.ShowWaitForm();
                }
                SetWaitMessage(msg);
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        public void SetWaitMessage(string msg)
        {
            try
            {
                if (msg != null && SplashScreenManager.Default != null)
                    SplashScreenManager.Default.SetWaitFormDescription(msg);
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        public void CloseWait()
        {
            try
            {
                if (SplashScreenManager.Default != null)
                {
                    SplashScreenManager.CloseForm(false);
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion

        //---------------------------------------------------------------------
        // 툴바버튼 권한적용
        //---------------------------------------------------------------------
        #region SetPermission
        /// <summary>
        /// 툴바버튼 권한을 설정하는 메소드
        /// </summary>
        /// <param name="navMenuItem">화면정보</param>
        public void SetPermission(NavMenuItem nav)
        {
            try
            {
                if (nav == null)
                    nav = this.NavMenuItemData;

                ToolbarButtonVisibleAll(false);

                if (nav == null)
                    return;

                //인쇄버튼 권한설정
                if (nav.IsPrt)
                {
                    if (this.ToolbarButtons.Download) ToolbarButtonVisible(barButtonDownload, true);
                    if (this.ToolbarButtons.Export) ToolbarButtonVisible(barButtonExport, true);
                    if (this.ToolbarButtons.Preview) ToolbarButtonVisible(barButtonPreview, true);
                    if (this.ToolbarButtons.Print) ToolbarButtonVisible(barButtonPrint, true);
                }

                //명령버튼 권한설정
                if (this.ToolbarButtons.Refresh && nav.IsInq)
                    ToolbarButtonVisible(barButtonRefresh, true);

                if (this.ToolbarButtons.Copy && nav.IsEdt)
                    ToolbarButtonVisible(barButtonCopy, true);

                if (this.ToolbarButtons.Save && nav.IsEdt)
                    ToolbarButtonVisible(barButtonSave, true);

                if (this.ToolbarButtons.SaveAndClose && nav.IsEdt)
                    ToolbarButtonVisible(barButtonSaveAndClose, true);

                if (this.ToolbarButtons.SaveAndNew && nav.IsEdt)
                    ToolbarButtonVisible(barButtonSaveAndNew, true);

                if (this.ToolbarButtons.Cancel && nav.IsEdt)
                    ToolbarButtonVisible(barButtonCancel, true);

                if (this.ToolbarButtons.Validate && nav.IsEdt)
                    ToolbarButtonVisible(barButtonValidate, true);

                if (this.ToolbarButtons.New && nav.IsEdt)
                    ToolbarButtonVisible(barButtonNew, true);

                if (this.ToolbarButtons.Delete && nav.IsDel)
                    ToolbarButtonVisible(barButtonDelete, true);

                if (this.ToolbarButtons.Confirm && nav.IsFix)
                    ToolbarButtonVisible(barButtonConfirm, true);

                if (this.ToolbarButtons.Next && nav.IsEdt)
                    ToolbarButtonVisible(barButtonNext, true);

            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }
        #endregion

        //---------------------------------------------------------------------
        // 툴바의 모든 버튼에 대한 표시여부를 설정하는 메소드
        //---------------------------------------------------------------------
        #region ToolbarButtonVisibleAll
        /// <summary>
        /// 툴바버튼을 모두 숨기거나 보여준다.
        /// </summary>
        /// <param name="visible"></param>
        public void ToolbarButtonVisibleAll(bool visible)
        {
            try
            {
                ToolbarButtonVisible(barButtonNew, visible);
                ToolbarButtonVisible(barButtonCopy, visible);
                ToolbarButtonVisible(barButtonSave, visible);
                ToolbarButtonVisible(barButtonSaveAndClose, visible);
                ToolbarButtonVisible(barButtonSaveAndNew, visible);
                ToolbarButtonVisible(barButtonCancel, visible);
                ToolbarButtonVisible(barButtonDelete, visible);
                ToolbarButtonVisible(barButtonValidate, visible);
                ToolbarButtonVisible(barButtonConfirm, visible);
                ToolbarButtonVisible(barButtonRefresh, visible);
                ToolbarButtonVisible(barButtonPrevious, visible);
                ToolbarButtonVisible(barButtonNext, visible);
                ToolbarButtonVisible(barButtonDownload, visible);
                ToolbarButtonVisible(barButtonExport, visible);
                ToolbarButtonVisible(barButtonPreview, visible);
                ToolbarButtonVisible(barButtonPrint, visible);
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }
        #endregion

        //---------------------------------------------------------------------
        // 폼 로드 이벤트에 대해 사전 처리
        // 상태바 메시지 초기화
        // 상태바 편집모드 표시
        // 컨트롤 초기화 메소드 호출 --> 상속폼에서 오버라이드해서 사용
        // 그리드 초기화 메소드 호출 --> 상속폼에서 오버라이드해서 사용
        // 콤보박스 초기화 메소드 호출 --> 상속폼에서 오버라이드해서 사용
        // LoadForm 메소드 호출 --> 상속폼에서 오버라이드해서 사용
        //---------------------------------------------------------------------
        #region OnLoad Delegate
        protected override void OnLoad(EventArgs e)
        {
            try
            {
                //베이스 로드이벤트 수행
                base.OnLoad(e);

                //즐겨찾기 정보 저장
                if (!this.DesignMode && this.mNavMenuItemData != null && this.mNavMenuItemData.MenuId != "0")
                {
                    FormOpenLogHandler.InsertFavorite(this.mNavMenuItemData.MenuId);
                }

                //버튼명 설정
                SetButtonName();

                //레이아웃 컨트롤의 패딩값을 일괄설정
                SetLayoutControlPadding();

                //상태바 초기값 설정
                barStatusBarMessage.Caption = String.Empty;
                barStatusBarRecords.Caption = String.Empty;
                barStatusBarEditMode.Caption = this.EditMode.ToString().ToUpper();

                //버튼설정 메소드 실행
                InitButtons();

                //컨트롤설정 메소드 실행
                InitControls();

                //그리드설정 메소드 실행
                InitGrid();

                //저장된 그리드 레이아웃 설정
                LoadGridLayout();

                //콤보박스설정 메소드 실행
                InitCombo();

                //폼 로드 이벤트 실행
                LoadForm(this, e);

                //메인뷰 ParentFormLoad 메서드 호출 --> 안씀
                //if (this.Controls[this.MainView] != null)
                //	((IBaseView)this.Controls[this.MainView]).ParentFormLoad(this, e);

                if (this.mNavMenuItemData != null && this.mNavMenuItemData.Instance.GetNullToEmpty() != "")
                    this.barStaticFormId.Caption = this.Name;

                SetTextBoxKeydownEvent();

                mAllControls = this.GetAllControls(isRecursive: true).ToList();

                var gridControls = mAllControls.OfType<GridEx>().ToList();
                foreach (var item in gridControls)
                {
                    item.RowClick += (object sender2, RowClickEventArgs e2) =>
                    {
                        if (e2.RowHandle < 0)
                            return;

                        int rowIndex = e2.RowHandle;
                        if (e2.Button == System.Windows.Forms.MouseButtons.Left && e2.Clicks == 1)
                        {
                            DataParam param = new DataParam();

                            foreach (GridColumn col in item.MainView.Columns)
                            {
                                if (!string.IsNullOrEmpty(col.FieldName))
                                {
                                    param.SetValue(col.FieldName, item.GetValue(rowIndex, col.FieldName));
                                }
                            }

                            ActSelectedRow(param, item);

                        }
                    };

                    if (GlobalVar.CorpCd == "1000")
                    {
                        item.ShowGroupPanel = true;
                    }

                    item.SaveLayoutToRegistry(false);
                    item.MainView.ColumnWidthChanged += (object sender, ColumnEventArgs e2) =>
                    {

                        item.SaveLayoutToRegistry(false);
                    };
                    item.MainView.ColumnPositionChanged += (object sender, EventArgs e2) =>
                    {

                        item.SaveLayoutToRegistry(false);
                    };
                }

                var layoutControls = mAllControls.OfType<LayoutControlEx>().ToList();
                foreach (var item in layoutControls)
                {
                    LayoutControlEx thisLayoutControl = item as LayoutControlEx;

                    string controlUid = $"{thisLayoutControl.ParentForm.GetType().FullName}/{thisLayoutControl.Name}";

                    DataParam param = new DataParam();
                    param.SetValue("CLS1", "UI");
                    param.SetValue("CLS2", "LayoutControl");
                    param.SetValue("CD", controlUid);
                    param.SetValue("LOGIN_ID", GlobalVar.LoginId);

                    List<SendDataV2> list = new List<SendDataV2>();

                    list.Add(new SendDataV2("USP_MM510000000_A10", param.GetDictionaryToDataTable().SetParaRename()
                        .DataTableColumnInputData("R_CRUD", "R11")
                    ));

                    ReturnData rtn = CommonDataLoad.ProcCall(list);
                    if (rtn.success)
                    {
                        if (rtn.data.GetData(0) != null && rtn.data.GetData(0).Rows.Count > 0)
                        {
                            string xml = rtn.data.GetData(0).Rows[0]["VAR1"].GetNullToEmpty();
                            item.RestoreLayoutFromStream(FuncEx.GetStreamFromString(xml));
                        }
                    }
                }
                
                var listViews = mAllControls.OfType<EditListView>().ToList();

                if (listViews.Count() > 1)
                {
                    foreach (EditListView con in listViews)
                    {
                        con.barButtonAdd.ItemShortcut = BarShortcut.Empty;
                        con.barButtonDelete.ItemShortcut = BarShortcut.Empty;

                        con.Enter += (sender, args) =>
                        {
                            con.barButtonAdd.ItemShortcut = new DevExpress.XtraBars.BarShortcut((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Insert));
                            con.barButtonDelete.ItemShortcut = new DevExpress.XtraBars.BarShortcut((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Delete));
                        };

                        con.Leave += (sender, args) =>
                        {
                            con.barButtonAdd.ItemShortcut = BarShortcut.Empty;
                            con.barButtonDelete.ItemShortcut = BarShortcut.Empty;
                        };
                    }
                }


                IsLoaded = true;
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }

        #endregion

        #region 버튼명칭설정
        private void SetButtonName()
        {
            try
            {
                barButtonNew.Caption = "신규[F3]";
                barButtonCopy.Caption = "복사[F4]";
                barButtonSave.Caption = "저장[F7]";
                barButtonSaveAndClose.Caption = "저장후 닫기[Ctrl+F7]";
                barButtonSaveAndNew.Caption = "저장후 신규[Alt+F7]";
                barButtonCancel.Caption = "취소[F8]";
                barButtonDelete.Caption = "삭제[F6]";
                barButtonValidate.Caption = "오류검사";
                barButtonConfirm.Caption = "확정";
                barButtonRefresh.Caption = "조회[F2]";
                barButtonPrevious.Caption = "이전";
                barButtonNext.Caption = "다음";
                barButtonDownload.Caption = "다운로드";
                barButtonExport.Caption = "엑셀[F9]";
                barButtonPreview.Caption = "미리보기[F10]";
                barButtonPrint.Caption = "인쇄[F11]";
                barButtonClose.Caption = "종료[F12]";
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        /// <summary>
        /// 버튼명 변경 메서드
        /// </summary>
        /// <param name="buttonType">버튼종류 열거자</param>
        /// <param name="text">버튼명</param>
        public void SetButtonName(ButtonTypeEnum buttonType, string caption)
        {
            try
            {
                if (buttonType == ButtonTypeEnum.New)
                    barButtonNew.Caption = caption;
                else if (buttonType == ButtonTypeEnum.Copy)
                    barButtonCopy.Caption = caption;
                else if (buttonType == ButtonTypeEnum.Save)
                    barButtonSave.Caption = caption;
                else if (buttonType == ButtonTypeEnum.SaveAndClose)
                    barButtonSaveAndClose.Caption = caption;
                else if (buttonType == ButtonTypeEnum.SaveAndNew)
                    barButtonSaveAndNew.Caption = caption;
                else if (buttonType == ButtonTypeEnum.Cancel)
                    barButtonCancel.Caption = caption;
                else if (buttonType == ButtonTypeEnum.Delete)
                    barButtonDelete.Caption = caption;
                else if (buttonType == ButtonTypeEnum.Refresh)
                    barButtonRefresh.Caption = caption;
                else if (buttonType == ButtonTypeEnum.Confirm)
                    barButtonConfirm.Caption = caption;
                else if (buttonType == ButtonTypeEnum.Validate)
                    barButtonValidate.Caption = caption;
                else if (buttonType == ButtonTypeEnum.Previous)
                    barButtonPrevious.Caption = caption;
                else if (buttonType == ButtonTypeEnum.Next)
                    barButtonNew.Caption = caption;
                else if (buttonType == ButtonTypeEnum.Download)
                    barButtonDownload.Caption = caption;
                else if (buttonType == ButtonTypeEnum.Preview)
                    barButtonPreview.Caption = caption;
                else if (buttonType == ButtonTypeEnum.Print)
                    barButtonPrint.Caption = caption;
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion

        #region 레이아웃 컨트롤의 Padding을 2로 맞춘다.
        private void SetLayoutControlPadding()
        {
            try
            {
                if (this.Controls.Count > 0)
                {
                    foreach (Control control in this.Controls)
                    {
                        if (control.GetType() == typeof(LayoutControl))
                        {
                            ((LayoutControl)control).Root.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 8, 2);
                            break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion

        //---------------------------------------------------------------------
        // Initialize Virtual Method
        //---------------------------------------------------------------------
        #region InitButtons, InitControls, InitGrid, InitCombo Virtual Method

        /// <summary>
        /// 버튼초기화
        /// </summary>
        protected virtual void InitButtons()
        {
            if (!this.DesignMode)
            {
                SetToolbarButtons(isRefresh: true, isExport: true, isPreview: true, isPrint: true);
            }
        }

        /// <summary>
        /// 컨트롤 초기화
        /// </summary>
        protected virtual void InitControls() { }

        /// <summary>
        /// 그리드 초기화
        /// </summary>
        protected virtual void InitGrid() { }

        /// <summary>
        /// 콤보박스 초기화
        /// </summary>
        protected virtual void InitCombo() { }

        #endregion

        #region LoadForm Virtual Method
        /// <summary>
        /// 폼이 로드되었을 때의 이벤트 (상속폼에서 이벤트 델리게이트 하지 않고 사용하는 경우)
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected virtual void LoadForm(object sender, EventArgs e)
        {
            if (this.ParamDataTable != null && this.ParamData != null)
            {
                DataLoad(this.ParamDataTable,this.ParamData);
#if DEV
                this.Shown += delegate (object sender2, EventArgs e2)
                {
                    //var frm = Form.ActiveForm;
                    using (var bmp = new Bitmap(this.Width, this.Height))
                    {
                        this.DrawToBitmap(bmp, new Rectangle(0, 0, bmp.Width, bmp.Height));

                        if (!Directory.Exists(@"C:\FACTMES_CAP\"))
                        {
                            Directory.CreateDirectory(@"C:\FACTMES_CAP\");
                        }
                        string file = @"C:\FACTMES_CAP\" + (this.Text + "_" + this.Name).Replace("/", "") + ".png";
                        if (File.Exists(file))
                        {
                            File.Delete(file);
                        }
                        bmp.Save(file);
                    }
                };

#endif


            }
            else if (this.ParamData != null)
            {
                DataLoad(this.ParamData);
#if DEV
                this.Shown += delegate (object sender2, EventArgs e2)
                {
                    //var frm = Form.ActiveForm;
                    using (var bmp = new Bitmap(this.Width, this.Height))
                    {
                        this.DrawToBitmap(bmp, new Rectangle(0, 0, bmp.Width, bmp.Height));

                        if (!Directory.Exists(@"C:\FACTMES_CAP\"))
                        {
                            Directory.CreateDirectory(@"C:\FACTMES_CAP\");
                        }
                        string file = @"C:\FACTMES_CAP\" + (this.Text + "_" + this.Name).Replace("/", "") + ".png";
                        if (File.Exists(file))
                        {
                            File.Delete(file);
                        }
                        bmp.Save(file);
                    }
                };

#endif


            }
            else
                DataInit();


        }

        /// <summary>
        /// 편집화면 로딩 메소드
        /// </summary>
        /// <param name="data"></param>
        protected virtual void ShowEdit(object data) { }

        /// <summary>
        /// Child폼 처리 후 호출되는 콜백함수
        /// </summary>
		protected virtual void ChildCallback(object ReturnData = null)
        {
            if (this.mIsAutoRefresh)
            {
                DataLoad(ReturnData);
            }
        }
        #endregion

        //---------------------------------------------------------------------
        // 툴바버튼 이벤트 상속 메소드 정의
        //---------------------------------------------------------------------
        #region Toolbar Button Event Delegate Method
        /// <summary>
        /// 툴바버튼 New 클릭 이벤트 상속 메소드
        /// </summary>
        protected virtual void ActNew()
        {
            if (this.EditMode != EditModeEnum.New)
            {
                if (MsgBox.Show("신규로 등록하겠습니까?", "New", MessageBoxButtons.OKCancel) != DialogResult.OK)
                    return;

                else
                {
                    DataInit();
                }
            }


#if DEV

            using (var bmp = new Bitmap(this.Width, this.Height))
            {
                this.DrawToBitmap(bmp, new Rectangle(0, 0, bmp.Width, bmp.Height));

                if (!Directory.Exists(@"C:\FACTMES_CAP\"))
                {
                    Directory.CreateDirectory(@"C:\FACTMES_CAP\");
                }

                string file = @"C:\FACTMES_CAP\" + (this.Text + "_" + this.Name).Replace("/", "") + ".png";
                if (File.Exists(file))
                {
                    File.Delete(file);
                }
                bmp.Save(file);
            }
#endif
        }

        protected virtual void ActCopy() { }

        /// <summary>
        /// 툴바버튼 Save 클릭 이벤트 상속 메소드
        /// DataSave 메소드를 호출하고 DataCallback 메소드를 콜백메소드로 설정한다.
        /// </summary>
        protected virtual void ActSave()
        {
            DataSave(MethodBase.GetCurrentMethod().Name, DataCallback);
        }

        /// <summary>
        /// 툴바버튼 SaveAndNew 클릭 이벤트 상속 메소드
        /// DataSave 메소드를 호출하고 DataCallback 메소드를 콜백메소드로 설정한다.
        /// </summary>
        protected virtual void ActSaveAndNew()
        {
            DataSave(MethodBase.GetCurrentMethod().Name, DataCallback);
        }

        /// <summary>
        /// 툴바버튼 SaveAndClose 클릭 이벤트 상속 메소드
        /// DataSave 메소드를 호출하고 DataCallback 메소드를 콜백메소드로 설정한다.
        /// </summary>
        protected virtual void ActSaveAndClose()
        {
            DataSave(MethodBase.GetCurrentMethod().Name, DataCallback);
        }

        /// <summary>
        /// 툴바버튼 Cancel 클릭 이벤트 상속 메소드
        /// 편집모드가 Modify이면 DataLoad 호출, New이면 DataInit 호출함
        /// </summary>
        protected virtual void ActCancel()
        {
            if (this.EditMode == EditModeEnum.Modify)
                DataLoad(this.ParamData);
            else if (this.EditMode == EditModeEnum.New)
                DataInit();
        }

        /// <summary>
        /// 툴바버튼 Delete 클릭 이벤트 상속 메소드
        /// 삭제확인 메시지박스를 보여주고 OK인 경우
        /// DataDelete를 실행하고 DataCallback으로 콜백메소드를 설정한다.
        /// </summary>
        protected virtual void ActDelete()
        {
            //TODO : Young EditMode가 Modify 일 때만, 삭제버튼이 가능했으나 List도 삭제가 가능하도록 수정
            if (this.EditMode == EditModeEnum.Modify || this.EditMode == EditModeEnum.List)
            {
                if (MsgBox.Show("삭제하겠습니까?", "삭제", MessageBoxButtons.OKCancel) != DialogResult.OK)
                    return;

                DataDelete(MethodBase.GetCurrentMethod().Name, DataCallback);
            }
            else
            {
                DataInit();
            }
        }

        /// <summary>
        /// 툴바버튼 Validate 클릭 이벤트 상속 메소드
        /// </summary>
        protected virtual void ActValidate() { }

        /// <summary>
        /// 툴바버튼 Confirm 클릭 이벤트 상속 메소드
        /// </summary>
        protected virtual void ActConfirm() { }

        /// <summary>
        /// 툴바버튼 Refresh 클릭 이벤트 상속 메소드
        /// DataLoad를 호출한다.
        /// </summary>
        protected virtual void ActRefresh()
        {
            DataLoad(null);

#if DEV

            using (var bmp = new Bitmap(this.Width, this.Height))
            {
                this.DrawToBitmap(bmp, new Rectangle(0, 0, bmp.Width, bmp.Height));

                if (!Directory.Exists(@"C:\FACTMES_CAP\"))
                {
                    Directory.CreateDirectory(@"C:\FACTMES_CAP\");
                }

                string file = @"C:\FACTMES_CAP\" + (this.Text + "_" + this.Name).Replace("/", "") + ".png";
                if (File.Exists(file))
                {
                    File.Delete(file);
                }
                bmp.Save(file);
            }
#endif
        }

        /// <summary>
        /// 툴바버튼 Previous 클릭 이벤트 상속 메소드
        /// </summary>
        protected virtual void ActPrevious() { }

        /// <summary>
        /// 툴바버튼 Next 클릭 이벤트 상속 메소드
        /// </summary>
        protected virtual void ActNext() { }

        /// <summary>
        /// 툴바버튼 Download 클릭 이벤트 상속 메소드
        /// </summary>
        protected virtual void ActDownload() { }

        /// <summary>
        /// 툴바버튼 Export 클릭 이벤트 상속 메소드
        /// </summary>
        protected virtual void ActExport()
        {
            AllExport("ActExport");

        }

        private void AllExport(string cls)
        {
            var tempList = mAllControls.Where(con => con.GetType() == typeof(GridEx) || con.GetType() == typeof(EditListView) || con.GetType() == typeof(TreeListEx));
            List<Control> controls = new List<Control>();

            foreach (var control in tempList)
            {
                if (control.GetType() == typeof(EditListView))
                {
                    controls.Add((control as EditListView).MainGrid);
                }
                else if (control.GetType() == typeof(GridEx))
                {
                    controls.Add((control as GridEx));
                }
                else if (control.GetType() == typeof(TreeListEx))
                {
                    controls.Add((control as TreeListEx));
                }
            }

            if (controls.Count == 0)
            {
                ShowMsgBox(DomainResourceHandler.GetMessageName("NoExistGrid"));
            }
            else if (controls.Count == 1)
            {
                if (controls.First().GetType() ==  typeof(GridEx))
                {
                    GridEx control = controls.First() as GridEx;
                    if (control.DataTable.DataSet == null)
                    {
                        switch (cls)
                        {
                            case "ActExport":
                                control.ExportToXlsx();
                                break;
                            case "ActExportSelected":
                                control.ExportToXlsx(false, true);
                                break;
                            case "ActPreview":
                                control.PrintPreview();
                                break;
                            case "ActPrint":
                                control.MainView.Print();
                                break;



                        }

                    }
                    else
                    {
                        switch (cls)
                        {
                            case "ActExport":
                                control.ExportToXlsx(true);
                                break;
                            case "ActExportSelected":
                                control.ExportToXlsx(true, true);
                                break;
                            case "ActPreview":
                                control.PrintPreview();
                                break;
                            case "ActPrint":
                                control.MainView.Print();
                                break;
                        }
                    }
                }
                else if (controls.First().GetType() == typeof(TreeListEx))
                {
                    TreeListEx control = controls.First() as TreeListEx;
                    
                    switch (cls)
                    {
                        case "ActExport":
                            control.Export(null);
                            break;
                        case "ActExportSelected":
                            ShowMsgBox("Tree 리스트는 선택 내보기를 지원하지 않습니다. 전체 내보내기 합니다.");
                            control.Export(null);
                            break;
                        case "ActPreview":
                            control.ShowPrintPreview();
                            break;
                        case "ActPrint":
                            control.Print();
                            break;
                    }
                }
               

            }
            else
            {

                if (controls.OfType<GridEx>().Any(grid => grid.Tag.GetBoolNullToFalse() || grid.ActiveControl != null))
                {
                    GridEx control = controls.OfType<GridEx>().First(grid => grid.Tag.GetBoolNullToFalse() || grid.ActiveControl != null) as GridEx;

                    if (control.DataTable.DataSet == null)
                    {
                        switch (cls)
                        {
                            case "ActExport":
                                control.ExportToXlsx();
                                break;
                            case "ActExportSelected":
                                control.ExportToXlsx(false, true);
                                break;
                            case "ActPreview":
                                control.PrintPreview();
                                break;
                            case "ActPrint":
                                control.MainView.Print();
                                break;
                        }
                    }
                    else
                    {
                        switch (cls)
                        {
                            case "ActExport":
                                control.ExportToXlsx(true);
                                break;
                            case "ActExportSelected":
                                control.ExportToXlsx(true, true);
                                break;
                            case "ActPreview":
                                control.PrintPreview();
                                break;
                            case "ActPrint":
                                control.MainView.Print();
                                break;
                        }
                    }
                }
                //if (controls.OfType<TreeListEx>().Any(tree => tree. != null))
                //{
                    
                //}
                else
                {
                    ShowMsgBox(DomainResourceHandler.GetMessageName("NoSelectGrid"));
                }
            }
        }

        protected virtual void ActExportSelected()
        {
            AllExport("ActExportSelected");
        }

        protected virtual void ActExportPdf() { ActExport(); }
        protected virtual void ActExportXls() { ActExport(); }
        protected virtual void ActExportXlsx() { ActExport(); }

        /// <summary>
        /// 툴바버튼 Preview 클릭 이벤트 상속 메소드
        /// </summary>
        protected virtual void ActPreview() { AllExport("ActPreview"); }

        /// <summary>
        /// 툴바버튼 Print 클릭 이벤트 상속 메소드
        /// </summary>
        protected virtual void ActPrint() { AllExport("ActPrint"); }

        #endregion

        //---------------------------------------------------------------------
        // 데이터 처리에 대한 메소드 정의
        //---------------------------------------------------------------------
        #region Data Handling Virtual Method Define
        /// <summary>
        /// 데이터 초기화 메소드
        /// </summary>
        protected virtual void DataInit() { }

        /// <summary>
        /// 데이터 로드 메소드
        /// </summary>
        /// <param name="param"></param>
        protected virtual void DataLoad(object param) { }

        /// <summary>
        /// 데이터 로드 메소드
        /// </summary>
        /// <param name="param"></param>
        protected virtual void DataLoad(DataTable paramTable, object param) { }

        /// <summary>
        /// 그리드 Row 선택시
        /// </summary>
        /// <param name="param"></param>
        protected virtual void ActSelectedRow(DataParam param, GridEx grid) { }

        /// <summary>
        /// 데이터 저장 메소드
        /// 파라미터로 처리된 콜백 메소드를 호출한다.
        /// </summary>
        /// <param name="arg"></param>
        /// <param name="callback"></param>
        protected virtual void DataSave(object arg, SaveCallback callback)
        {
            if (callback != null)
                callback(arg, null);
        }

        /// <summary>
        /// 데이터 삭제 메소드
        /// 파라미터로 처리된 콜백 메소드를 호출한다.
        /// </summary>
        /// <param name="arg"></param>
        /// <param name="callback"></param>
        protected virtual void DataDelete(object arg, DeleteCallback callback)
        {
            if (callback != null)
                callback(arg, null);
        }

        /// <summary>
        /// 데이터 처리 이후의 콜백 메소드
        /// 저장, 삭제에 대한 사전 정의된 콜백 메소드
        /// </summary>
        /// <param name="arg"></param>
        /// <param name="data"></param>
        protected virtual void DataCallback(object arg, object data)
        {
            this.SetChangedDataCount();

            if (arg.ToString().Equals("ActSave"))
            {
                DataLoad(data);
            }
            else if (arg.ToString().Equals("ActSaveAndClose"))
                Close();
            else if (arg.ToString().Equals("ActSaveAndNew"))
                DataInit();
            else if (arg.ToString().Equals("ActDelete"))
                DataInit();
        }

        /// <summary>
        /// 데이터를 검사하는 메소드
        /// </summary>
        /// <returns></returns>
        protected virtual bool DataValidate()
        {
            return true;
        }
        /// <summary>
        /// 데이터를 검사하는 메소드
        /// </summary>
        /// <returns></returns>
        protected virtual bool DataValidate(LayoutControlEx lc, List<FindTextEdit> nameCheckEdit = null)
        {
            try
            {
                string validationMessage = string.Empty;
                List<string> messages = new List<string>();

                foreach (LayoutControlItem item in lc.Items.OfType<LayoutControlItem>().Where(con => con.Visible == true && con.Tag != null && (bool)con.Tag == true).Reverse().ToList())
                {
                    if (item.GetType() != typeof(EmptySpaceItem))
                    {
                        if (item.Control.GetType() == typeof(TextEditEx)
                                        && (((TextEditEx)item.Control).EditValue == null
                                        || ((TextEditEx)item.Control).EditValue.ToString() == "")
                                        )
                        {
                            item.Control.Focus();
                            messages.Add(string.Format("{0}을(를) 입력해야 합니다.", item.Text.Replace(":", "")));
                        }
                        else if (item.Control.GetType() == typeof(MemoEditEx)
                         && (((MemoEditEx)item.Control).EditValue == null
                         || ((MemoEditEx)item.Control).EditValue.ToString() == "")
                         )
                        {
                            item.Control.Focus();
                            messages.Add(string.Format("{0}을(를) 입력해야 합니다.", item.Text.Replace(":", "")));
                        }
                        else if (item.Control.GetType() == typeof(LookUpEditEx)
                            && (((LookUpEditEx)item.Control).EditValue == null
                            || ((LookUpEditEx)item.Control).EditValue.ToString() == "")
                            )
                        {
                            item.Control.Focus();
                            messages.Add(string.Format("{0}을(를) 선택해야 합니다.", item.Text.Replace(":", "")));
                        }
                        else if (item.Control.GetType() == typeof(SpinEditEx)
                            && (((SpinEditEx)item.Control).EditValue == null
                            || ((SpinEditEx)item.Control).EditValue.ToString() == ""
                            || ((SpinEditEx)item.Control).EditValue.ToString() == "0")
                            )
                        {
                            item.Control.Focus();
                            messages.Add(string.Format("{0}을(를) 입력해야 합니다.", item.Text.Replace(":", "")));
                        }
                        else if (item.Control.GetType() == typeof(FindTextEdit))
                        {
                            if (nameCheckEdit != null && nameCheckEdit.Contains(item.Control))
                            {
                                if ((((FindTextEdit)item.Control).CodeName == null || ((FindTextEdit)item.Control).CodeName.ToString() == ""))
                                {
                                    item.Control.Focus();
                                    messages.Add(string.Format("{0}을(를) 입력해야 합니다.", item.Text.Replace(":", "")));
                                }
                            }
                            else
                            {
                                if ((((FindTextEdit)item.Control).CodeId == null || ((FindTextEdit)item.Control).CodeId.ToString() == ""))
                                {
                                    item.Control.Focus();
                                    messages.Add(string.Format("{0}을(를) 입력해야 합니다.", item.Text.Replace(":", "")));
                                }
                            }

                        }
                        else if (item.Control.GetType() == typeof(DateEditEx)
                            && (((DateEditEx)item.Control).EditValue == null
                            || ((DateEditEx)item.Control).EditValue.ToString() == ""
                            || ((DateEditEx)item.Control).EditValue.ToString() == "0")
                            )
                        {
                            item.Control.Focus();
                            messages.Add(string.Format("{0}을(를) 입력해야 합니다.", item.Text.Replace(":", "")));
                        }
                        else if (item.Control.GetType() == typeof(ButtonEditEx)
                             && (((ButtonEditEx)item.Control).EditValue == null
                             || ((ButtonEditEx)item.Control).EditValue.ToString() == "")
                             )
                        {
                            item.Control.Focus();
                            messages.Add(string.Format("{0}을(를) 입력해야 합니다.", item.Text.Replace(":", "")));
                        }
                    }
                }

                messages.Reverse();
                validationMessage = string.Join(Environment.NewLine, messages);

                if (string.IsNullOrEmpty(validationMessage))
                {
                    return true;
                }
                else
                {
                    ShowMsgBox(validationMessage);
                    return false;
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
                return false;
            }
        }
        protected virtual bool DataValidate(LayoutControlGroup lcGroup)
        {
            try
            {
                string validationMessage = string.Empty;
                List<string> messages = new List<string>();

                foreach (LayoutControlItem item in lcGroup.Items.OfType<LayoutControlItem>().Where(con => con.Tag != null && con.Tag.GetBoolNullToFalse() == true).Reverse().ToList())
                {
                    if (item.GetType() != typeof(EmptySpaceItem))
                    {
                        if (item.Control.GetType() == typeof(TextEditEx)
                                        && (((TextEditEx)item.Control).EditValue == null
                                        || ((TextEditEx)item.Control).EditValue.ToString() == "")
                                        )
                        {
                            item.Control.Focus();
                            messages.Add(string.Format("{0}을(를) 입력해야 합니다.", item.Text.Replace(":", "")));
                        }
                        else if (item.Control.GetType() == typeof(MemoEditEx)
                         && (((MemoEditEx)item.Control).EditValue == null
                         || ((MemoEditEx)item.Control).EditValue.ToString() == "")
                         )
                        {
                            item.Control.Focus();
                            messages.Add(string.Format("{0}을(를) 입력해야 합니다.", item.Text.Replace(":", "")));
                        }
                        else if (item.Control.GetType() == typeof(LookUpEditEx)
                            && (((LookUpEditEx)item.Control).EditValue == null
                            || ((LookUpEditEx)item.Control).EditValue.ToString() == "")
                            )
                        {
                            item.Control.Focus();
                            messages.Add(string.Format("{0}을(를) 선택해야 합니다.", item.Text.Replace(":", "")));
                        }
                        else if (item.Control.GetType() == typeof(SpinEditEx)
                            && (((SpinEditEx)item.Control).EditValue == null
                            || ((SpinEditEx)item.Control).EditValue.ToString() == ""
                            || ((SpinEditEx)item.Control).EditValue.ToString() == "0")
                            )
                        {
                            item.Control.Focus();
                            messages.Add(string.Format("{0}을(를) 입력해야 합니다.", item.Text.Replace(":", "")));
                        }
                        else if (item.Control.GetType() == typeof(FindTextEdit)
                            && (((FindTextEdit)item.Control).CodeId == null
                            || ((FindTextEdit)item.Control).CodeId.ToString() == "")
                            )
                        {
                            item.Control.Focus();
                            messages.Add(string.Format("{0}을(를) 입력해야 합니다.", item.Text.Replace(":", "")));
                        }
                        else if (item.Control.GetType() == typeof(DateEditEx)
                            && (((DateEditEx)item.Control).EditValue == null
                            || ((DateEditEx)item.Control).EditValue.ToString() == ""
                            || ((DateEditEx)item.Control).EditValue.ToString() == "0")
                            )
                        {
                            item.Control.Focus();
                            messages.Add(string.Format("{0}을(를) 입력해야 합니다.", item.Text.Replace(":", "")));
                        }
                        else if (item.Control.GetType() == typeof(ButtonEditEx)
                             && (((ButtonEditEx)item.Control).EditValue == null
                             || ((ButtonEditEx)item.Control).EditValue.ToString() == "")
                             )
                        {
                            item.Control.Focus();
                            messages.Add(string.Format("{0}을(를) 입력해야 합니다.", item.Text.Replace(":", "")));
                        }
                    }
                }

                messages.Reverse();
                validationMessage = string.Join(Environment.NewLine, messages);

                if (string.IsNullOrEmpty(validationMessage))
                {
                    return true;
                }
                else
                {
                    ShowMsgBox(validationMessage);
                    return false;
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
                return false;
            }
        }



        /// <summary>
        /// LayoutControlGroup 전체 필수 유효성 검사
        /// </summary>
        /// <param name="lcGroup"></param>
        /// <returns></returns>
        protected virtual bool DataValidateAllItem(LayoutControlGroup lcGroup)
        {
            try
            {
                string validationMessage = string.Empty;
                List<string> messages = new List<string>();

                foreach (LayoutControlItem item in lcGroup.Items.OfType<LayoutControlItem>().Reverse().ToList())
                {
                    if (item.GetType() != typeof(EmptySpaceItem) && item.Control != null)
                    {
                        if (item.Control.GetType() == typeof(TextEditEx)
                            && (((TextEditEx)item.Control).EditValue == null
                                || ((TextEditEx)item.Control).EditValue.ToString() == "")
                        )
                        {
                            item.Control.Focus();
                            messages.Add(string.Format("{0}을(를) 입력해야 합니다.", item.Text.Replace(":", "")));
                        }
                        else if (item.Control.GetType() == typeof(MemoEditEx)
                                 && (((MemoEditEx)item.Control).EditValue == null
                                     || ((MemoEditEx)item.Control).EditValue.ToString() == "")
                        )
                        {
                            item.Control.Focus();
                            messages.Add(string.Format("{0}을(를) 입력해야 합니다.", item.Text.Replace(":", "")));
                        }
                        else if (item.Control.GetType() == typeof(LookUpEditEx)
                                 && (((LookUpEditEx)item.Control).EditValue == null
                                     || ((LookUpEditEx)item.Control).EditValue.ToString() == "")
                        )
                        {
                            item.Control.Focus();
                            messages.Add(string.Format("{0}을(를) 선택해야 합니다.", item.Text.Replace(":", "")));
                        }
                        else if (item.Control.GetType() == typeof(SpinEditEx)
                                 && (((SpinEditEx)item.Control).EditValue == null
                                     || ((SpinEditEx)item.Control).EditValue.ToString() == ""
                                     || ((SpinEditEx)item.Control).EditValue.ToString() == "0")
                        )
                        {
                            item.Control.Focus();
                            messages.Add(string.Format("{0}을(를) 입력해야 합니다.", item.Text.Replace(":", "")));
                        }
                        else if (item.Control.GetType() == typeof(FindTextEdit)
                                 && (((FindTextEdit)item.Control).CodeId == null
                                     || ((FindTextEdit)item.Control).CodeId.ToString() == "")
                        )
                        {
                            item.Control.Focus();
                            messages.Add(string.Format("{0}을(를) 입력해야 합니다.", item.Text.Replace(":", "")));
                        }
                        else if (item.Control.GetType() == typeof(DateEditEx)
                                 && (((DateEditEx)item.Control).EditValue == null
                                     || ((DateEditEx)item.Control).EditValue.ToString() == ""
                                     || ((DateEditEx)item.Control).EditValue.ToString() == "0")
                        )
                        {
                            item.Control.Focus();
                            messages.Add(string.Format("{0}을(를) 입력해야 합니다.", item.Text.Replace(":", "")));
                        }
                        else if (item.Control.GetType() == typeof(ButtonEditEx)
                                 && (((ButtonEditEx)item.Control).EditValue == null
                                     || ((ButtonEditEx)item.Control).EditValue.ToString() == "")
                        )
                        {
                            item.Control.Focus();
                            messages.Add(string.Format("{0}을(를) 입력해야 합니다.", item.Text.Replace(":", "")));
                        }
                    }
                }

                messages.Reverse();
                validationMessage = string.Join(Environment.NewLine, messages);

                if (string.IsNullOrEmpty(validationMessage))
                {
                    return true;
                }
                else
                {
                    ShowMsgBox(validationMessage);
                    return false;
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
                return false;
            }
        }
        protected virtual bool DataValidate(LayoutControl lc)
        {
            try
            {
                string validationMessage = string.Empty;
                List<string> messages = new List<string>();

                foreach (LayoutControlItem item in lc.Items.OfType<LayoutControlItem>().Where(con => con.Tag != null && (bool)con.Tag == true).Reverse().ToList())
                {
                    if (item.Control.GetType() == typeof(TextEditEx)
                        && (((TextEditEx)item.Control).EditValue == null
                        || ((TextEditEx)item.Control).EditValue.ToString() == "")
                        )
                    {
                        item.Control.Focus();
                        messages.Add(string.Format("{0}을(를) 입력해야 합니다.", item.Text.Replace(":", "")));
                    }
                    else if (item.Control.GetType() == typeof(MemoEditEx)
                         && (((MemoEditEx)item.Control).EditValue == null
                         || ((MemoEditEx)item.Control).EditValue.ToString() == "")
                         )
                    {
                        item.Control.Focus();
                        messages.Add(string.Format("{0}을(를) 입력해야 합니다.", item.Text.Replace(":", "")));
                    }
                    else if (item.Control.GetType() == typeof(LookUpEditEx)
                        && (((LookUpEditEx)item.Control).EditValue == null
                        || ((LookUpEditEx)item.Control).EditValue.ToString() == "")
                        )
                    {
                        item.Control.Focus();
                        messages.Add(string.Format("{0}을(를) 선택해야 합니다.", item.Text.Replace(":", "")));
                    }
                    else if (item.Control.GetType() == typeof(TreeListLookUpEditEx)
                    && (((TreeListLookUpEditEx)item.Control).EditValue == null
                    || ((TreeListLookUpEditEx)item.Control).EditValue.ToString() == "")
                    )
                    {
                        item.Control.Focus();
                        messages.Add(string.Format("{0}을(를) 선택해야 합니다.", item.Text.Replace(":", "")));
                    }
                    else if (item.Control.GetType() == typeof(SpinEditEx)
                        && (((SpinEditEx)item.Control).EditValue == null
                        || ((SpinEditEx)item.Control).EditValue.ToString() == ""
                        || ((SpinEditEx)item.Control).EditValue.ToString() == "0")
                        )
                    {
                        item.Control.Focus();
                        messages.Add(string.Format("{0}을(를) 입력해야 합니다.", item.Text.Replace(":", "")));
                    }
                    else if (item.Control.GetType() == typeof(DateEditEx)
                        && (((DateEditEx)item.Control).EditValue == null
                        || ((DateEditEx)item.Control).EditValue.ToString() == ""
                        || ((DateEditEx)item.Control).EditValue.ToString() == "0")
                        )
                    {
                        item.Control.Focus();
                        messages.Add(string.Format("{0}을(를) 입력해야 합니다.", item.Text.Replace(":", "")));
                    }
                    else if (item.Control.GetType() == typeof(FindTextEdit)
                        && (((FindTextEdit)item.Control).CodeId == null
                        || ((FindTextEdit)item.Control).CodeId.ToString() == "")
                        )
                    {
                        item.Control.Focus();
                        messages.Add(string.Format("{0}을(를) 입력해야 합니다.", item.Text.Replace(":", "")));
                    }
                    else if (item.Control.GetType() == typeof(ButtonEditEx)
                             && (((ButtonEditEx)item.Control).EditValue == null
                             || ((ButtonEditEx)item.Control).EditValue.ToString() == "")
                             )
                    {
                        item.Control.Focus();
                        messages.Add(string.Format("{0}을(를) 입력해야 합니다.", item.Text.Replace(":", "")));
                    }
                }

                messages.Reverse();
                validationMessage = string.Join(Environment.NewLine, messages);

                if (string.IsNullOrEmpty(validationMessage))
                {
                    return true;
                }
                else
                {
                    ShowMsgBox(validationMessage);
                    return false;
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
                return false;
            }
        }

        /// <summary>
        /// DataValidate 내에서 메세지를 띄우지 않고 메시지 List<string> 반환. 
        /// 호출 폼에서 메세지를 받아서 추가 Validate 를 확인하기 위한 용도
        /// </summary>
        /// <param name="grid">GridEx</param>
        /// <param name="masterView">MasterView</param>
        /// <param name="noValidationCondition">미체크 조건</param>
        /// <param name="activeFilterString">ActiveFilterString 사용하였을 경우</param>
        /// <param name="rowState">체크할 DataRowState</param>
        /// <returns>메세지</returns>
        protected virtual List<string> DataValidateGetMessage(GridEx grid, GridView masterView = null, Dictionary<string, string> noValidationCondition = null, string activeFilterString = null, DataRowState? rowState = null)
        {
            List<string> messages = new List<string>();

            try
            {
                List<GridView> views = new List<GridView>();

                if (masterView == null)
                {
                    //view = grid.MainView;
                    views.Add(grid.MainView);
                }
                else
                {
                    views = new List<GridView>();
                    for (int i = 0; i < masterView.RowCount; i++)
                    {
                        views.Add(masterView.GetDetailView(i, 0) as GridView);
                    }
                }
                List<string> expressions = new List<string>();
                List<GridColumn> valiColumns = new List<GridColumn>();
                if (views.Count > 0)
                {
                    if (views[0].Tag != null && views[0].Tag.GetType() == typeof(List<string>))
                    {
                        expressions = views[0].Tag as List<string>;
                    }

                    valiColumns = views[0].Columns.Cast<GridColumn>().Where(col => col.Tag != null && col.Tag.GetType() == typeof(ValiType)).ToList();
                }
                string validationMessage = string.Empty;

                foreach (GridView view in views)
                {
                    if (activeFilterString != null)
                    {
                        view.BeginUpdate();
                        view.ActiveFilterString = "";
                    }
                    List<GridViewRow> allRows = view.AsRowEnumerable().ToList();

                    foreach (GridViewRow row in allRows)
                    {
                        bool valitionCheck = true;
                        if (noValidationCondition != null)
                        {
                            foreach (var item in noValidationCondition)
                            {
                                if (row.Field<Object>(item.Key).ToString() == item.Value)
                                {
                                    valitionCheck = false;
                                    break;
                                }
                            }
                        }

                        if (valitionCheck && rowState != null)
                        {
                            if (row.RowHandle >= 0)
                            {
                                DataRow dataRow = (view.GetRow(row.RowHandle) as DataRowView).Row;
                                if (dataRow.RowState == rowState)
                                {
                                    valitionCheck = true;
                                }
                                else
                                {
                                    valitionCheck = false;
                                }
                            }
                            else
                            {
                                valitionCheck = false;
                            }
                        }


                        if (valitionCheck)
                        {
                            #region Column Tag Check
                            foreach (GridColumn col in valiColumns)
                            {
                                if (((ValiType)col.Tag) == ValiType.Require)
                                {
                                    object value = row.Field<object>(col);

                                    if (string.IsNullOrEmpty(value.GetNullToEmpty()))
                                    {
                                        messages.Add(string.Format(MessageResource.XX이가등록되지않았습니다, col.Caption));
                                    }
                                }

                                if (((ValiType)col.Tag) == ValiType.NotZero)
                                {
                                    object value = row.Field<object>(col);

                                    if (value.GetNullToZero() == 0)
                                    {
                                        messages.Add(string.Format(MessageResource.XX이가0이상등록되어야합니다, col.Caption));
                                    }
                                }
                            }
                            #endregion

                            #region Expression Check
                            DataTable dtView = (view.DataSource as DataView).ToTable();

                            if (dtView != null)
                            {
                                foreach (string expression in expressions)
                                {
                                    if (dtView.Select(expression).Length != view.RowCount)
                                    {
                                        messages.Add(string.Format(MessageResource.NOTEXPRESSION1));
                                    }
                                }
                            }
                            #endregion
                        }

                    } // GridViewRow
                } // GridView

                messages = messages.Distinct().ToList();

                if (activeFilterString != null)
                {
                    foreach (GridView view in views)
                    {
                        view.ActiveFilterString = activeFilterString;
                        view.EndUpdate();
                    }
                }
            }
            catch (Exception ex)
            {
                messages.Add(ex.Message);
            }

            return messages;
        }

        protected virtual bool DataValidate(GridEx grid, GridView masterView = null, Dictionary<string, string> noValidationCondition = null, string activeFilterString = null, DataRowState? rowState = null)
        {
            try
            {

                //GridView view = null;
                List<GridView> views = new List<GridView>();

                if (masterView == null)
                {
                    //view = grid.MainView;
                    views.Add(grid.MainView);
                }
                else
                {
                    views = new List<GridView>();
                    for (int i = 0; i < masterView.RowCount; i++)
                    {
                        views.Add(masterView.GetDetailView(i, 0) as GridView);
                    }
                }
                List<string> expressions = new List<string>();
                List<GridColumn> valiColumns = new List<GridColumn>();
                if (views.Count > 0)
                {
                    if (views[0].Tag != null && views[0].Tag.GetType() == typeof(List<string>))
                    {
                        expressions = views[0].Tag as List<string>;
                    }

                    valiColumns = views[0].Columns.Cast<GridColumn>().Where(col => col.Tag != null && col.Tag.GetType() == typeof(ValiType)).ToList();
                }
                string validationMessage = string.Empty;

                List<string> messages = new List<string>();

                foreach (GridView view in views)
                {
                    if (activeFilterString != null)
                    {
                        view.BeginUpdate();
                        view.ActiveFilterString = "";
                    }
                    List<GridViewRow> allRows = view.AsRowEnumerable().ToList();

                    foreach (GridViewRow row in allRows)
                    {
                        bool valitionCheck = true;
                        if (noValidationCondition != null)
                        {
                            foreach (var item in noValidationCondition)
                            {
                                if (row.Field<Object>(item.Key).ToString() == item.Value)
                                {
                                    valitionCheck = false;
                                    break;
                                }
                            }
                        }

                        if (valitionCheck && rowState != null)
                        {
                            if (row.RowHandle >= 0)
                            {
                                DataRow dataRow = (view.GetRow(row.RowHandle) as DataRowView).Row;
                                if (dataRow.RowState == rowState)
                                {
                                    valitionCheck = true;
                                }
                                else
                                {
                                    valitionCheck = false;
                                }
                            }
                            else
                            {
                                valitionCheck = false;
                            }
                        }


                        if (valitionCheck)
                        {
                            #region Column Tag Check
                            foreach (GridColumn col in valiColumns)
                            {
                                if (((ValiType)col.Tag) == ValiType.Require)
                                {
                                    object value = row.Field<object>(col);

                                    if (string.IsNullOrEmpty(value.GetNullToEmpty()))
                                    {
                                        messages.Add(string.Format(MessageResource.XX이가등록되지않았습니다, col.Caption));
                                    }
                                }

                                if (((ValiType)col.Tag) == ValiType.NotZero)
                                {
                                    object value = row.Field<object>(col);

                                    if (value.GetNullToZero() == 0)
                                    {
                                        messages.Add(string.Format(MessageResource.XX이가0이상등록되어야합니다, col.Caption));
                                    }
                                }
                            }
                            #endregion

                            #region Expression Check
                            DataTable dtView = (view.DataSource as DataView).ToTable();

                            if (dtView != null)
                            {
                                foreach (string expression in expressions)
                                {
                                    if (dtView.Select(expression).Length != view.RowCount)
                                    {
                                        messages.Add(string.Format(MessageResource.NOTEXPRESSION1));
                                    }
                                }
                            }
                            #endregion
                        }

                    } // GridViewRow
                } // GridView

                messages = messages.Distinct().ToList();
                validationMessage = string.Join(Environment.NewLine, messages);

                if (activeFilterString != null)
                {
                    foreach (GridView view in views)
                    {
                        view.ActiveFilterString = activeFilterString;
                        view.EndUpdate();
                    }
                }

                if (string.IsNullOrEmpty(validationMessage))
                {
                    return true;
                }
                else
                {
                    ShowMsgBox(validationMessage);
                    return false;
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
                return false;
            }
        }

        protected virtual bool DataValidate(TreeListEx grid, DataRowState? rowState = null)
        {
            try
            {
                //GridView view = null;
                List<TreeListEx> grids = new List<TreeListEx>();
                grids.Add(grid);
                List<string> expressions = new List<string>();
                List<TreeListColumn> valiColumns = new List<TreeListColumn>();
                if (grids.Count > 0)
                {
                    if (grids[0].Tag != null && grids[0].Tag.GetType() == typeof(List<string>))
                    {
                        expressions = grids[0].Tag as List<string>;
                    }

                    valiColumns = grids[0].Columns.Cast<TreeListColumn>().Where(col => col.Tag != null && col.Tag.GetType() == typeof(ValiType)).ToList();
                }
                string validationMessage = string.Empty;

                List<string> messages = new List<string>();

                foreach (TreeListEx view in grids)
                {
                    List<TreeListNode> allRows = view.GetNodeList();

                    foreach (TreeListNode row in allRows)
                    {
                        bool valitionCheck = true;

                        if (valitionCheck)
                        {
                            #region Column Tag Check
                            foreach (TreeListColumn col in valiColumns)
                            {
                                if (((ValiType)col.Tag) == ValiType.Require)
                                {
                                    object value = row.GetValue(col);

                                    if (string.IsNullOrEmpty(value.GetNullToEmpty()))
                                    {
                                        messages.Add(string.Format(MessageResource.XX이가등록되지않았습니다, col.Caption));
                                    }
                                }

                                if (((ValiType)col.Tag) == ValiType.NotZero)
                                {
                                    object value = row.GetValue(col);

                                    if (value.GetNullToZero() == 0)
                                    {
                                        messages.Add(string.Format(MessageResource.XX이가0이상등록되어야합니다, col.Caption));
                                    }
                                }
                            }
                            #endregion

                            #region Expression Check
                            DataTable dtView = view.DataSource as DataTable;

                            if (dtView != null)
                            {
                                foreach (string expression in expressions)
                                {
                                    if (dtView.Select(expression).Length != view.GetNodeList().Count)
                                    {
                                        messages.Add(string.Format(MessageResource.NOTEXPRESSION1));
                                    }
                                }
                            }
                            #endregion
                        }

                    } // GridViewRow
                } // GridView

                messages = messages.Distinct().ToList();
                validationMessage = string.Join(Environment.NewLine, messages);

                if (string.IsNullOrEmpty(validationMessage))
                {
                    return true;
                }
                else
                {
                    ShowMsgBox(validationMessage);
                    return false;
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
                return false;
            }
        }
        #endregion

        //---------------------------------------------------------------------
        // 서브폼 생성
        //---------------------------------------------------------------------
        #region SetOpenFormSub
        public void SetOpenFormSub(Form parentForm, bool isDialog, EditModeEnum editMode, object data)
        {
            SetOpenFormSub(parentForm, isDialog, editMode, data, null);
        }
        public void SetOpenFormSub(Form parentForm, bool isDialog, bool isMdiParent, EditModeEnum editMode, object data)
        {
            SetOpenFormSub(parentForm, isDialog, isMdiParent, editMode, data, null);
        }
        public void SetOpenFormSub(Form parentForm, bool isDialog, bool isMdiParent, EditModeEnum editMode, DataTable dtTemp, object data)
        {
            SetOpenFormSub(parentForm, isDialog, isMdiParent, editMode, dtTemp, data, null);
        }
        public void SetOpenFormSub(Form parentForm, bool isDialog, EditModeEnum editMode, object data, object refData)
        {
            NavMenuItemData = ((IBaseForm)parentForm).NavMenuItemData;
            ToolbarButtons = ((IBaseForm)parentForm).ToolbarButtons;
            DockStyle = (GlobalVar.OpenFormStyle == OpenFormStyle.Docking) ? DockStyleEnum.MDIDocking : DockStyleEnum.MDIFloating;
            EditMode = editMode;           
            ParamData = data;
            ReferData = refData;
            TabImage = ((IBaseForm)parentForm).TabImage;
            MainParent = parentForm.Name;
            MdiParent = (GlobalVar.OpenFormStyle == OpenFormStyle.Docking) ? parentForm.MdiParent : null;
            IsDialog = isDialog;
            Text = parentForm.Text + " Edit";
            Owner = parentForm;
            if (GlobalVar.OpenFormStyle == OpenFormStyle.Floating)
            {
                if (parentForm.MdiParent == null)
                {
                    this.StartPosition = FormStartPosition.CenterParent;
                    this.CenterToParent();
                }
                else
                {
                    this.StartPosition = FormStartPosition.CenterScreen;
                    this.CenterToScreen();
                }
            }
        }
        public void SetOpenFormSub(Form parentForm, bool isDialog, bool isMdiParent, EditModeEnum editMode, object data, object refData)
        {
            NavMenuItemData = ((IBaseForm)parentForm).NavMenuItemData;
            ToolbarButtons = ((IBaseForm)parentForm).ToolbarButtons;
            DockStyle = (GlobalVar.OpenFormStyle == OpenFormStyle.Docking) ? DockStyleEnum.MDIDocking : DockStyleEnum.MDIFloating;
            EditMode = editMode;
            ParamData = data;
            ReferData = refData;
            TabImage = ((IBaseForm)parentForm).TabImage;
            MainParent = parentForm.Name;
            if (isMdiParent == true)
            {
                MdiParent = parentForm.MdiParent;
            }
            else
            {
                MdiParent = null;
            }
            //MdiParent = (GlobalVar.OpenFormStyle == OpenFormStyle.Docking) ? parentForm.MdiParent : null;
            //IsDialog = isDialog;
            //Text = parentForm.Text + " Edit";
            //Owner = parentForm;
            //if (GlobalVar.OpenFormStyle == OpenFormStyle.Floating)
            //{
            //    if (parentForm.MdiParent == null)
            //    {
            //        this.StartPosition = FormStartPosition.CenterParent;
            //        this.CenterToParent();
            //    }
            //    else
            //    {
            //        this.StartPosition = FormStartPosition.CenterScreen;
            //        this.CenterToScreen();
            //    }
            //}
        }
        public void SetOpenFormSub(Form parentForm, bool isDialog, bool isMdiParent, EditModeEnum editMode, DataTable dtTemp, object data, object refData)
        {
            NavMenuItemData = ((IBaseForm)parentForm).NavMenuItemData;
            ToolbarButtons = ((IBaseForm)parentForm).ToolbarButtons;
            DockStyle = (GlobalVar.OpenFormStyle == OpenFormStyle.Docking) ? DockStyleEnum.MDIDocking : DockStyleEnum.MDIFloating;
            EditMode = editMode;
            ParamDataTable = dtTemp;
            ParamData = data;
            ReferData = refData;
            TabImage = ((IBaseForm)parentForm).TabImage;
            MainParent = parentForm.Name;
            if (isMdiParent == true)
            {
                MdiParent = parentForm.MdiParent;
            }
            else
            {
                MdiParent = null;
            }

            // MdiParent = (GlobalVar.OpenFormStyle == OpenFormStyle.Docking) ? parentForm.MdiParent : null;
            //IsDialog = isDialog;
            //Text = parentForm.Text + " Edit";
            ////Owner = parentForm;
            //if (GlobalVar.OpenFormStyle == OpenFormStyle.Floating)
            //{
            //    if (parentForm.MdiParent == null)
            //    {
            //        this.StartPosition = FormStartPosition.CenterParent;
            //        this.CenterToParent();
            //    }
            //    else
            //    {
            //        this.StartPosition = FormStartPosition.CenterScreen;
            //        this.CenterToScreen();
            //    }
            //}
        }
        #endregion

        //---------------------------------------------------------------------
        // 연결폼 생성
        //---------------------------------------------------------------------
        #region SetOpenFormLink
        public void SetOpenFormLink()
        {
            return;
        }
        #endregion

        #region 화면내장메시지박스 연결함수

        /// <summary>
        /// 메시지박스 보이기
        /// </summary>
        /// <param name="msg"></param>
        public void ShowMsgBox(string msg, string caption = "확인")
        {
            MsgBox.Show(msg, caption);
        }

        /// <summary>
        /// 에러 메시지박스 보이기(오류객체)
        /// </summary>
        /// <param name="ex"></param>
        public void ShowErrBox(Exception ex)
        {
            MsgBox.ErrorShow(ex);
        }

        /// <summary>
        /// 에러 메시지박스 보이기(문자열)
        /// </summary>
        /// <param name="msg"></param>
        public void ShowErrBox(string msg)
        {
            MsgBox.ErrorShow(msg);
        }

        public void ShowErrBox(string msg, Exception ex)
        {
            MsgBox.ErrorShow(msg, ex);
        }
        #endregion

        #region 필드명설정 (Overloading 구현)
        protected virtual void SetFieldName(LayoutControlItem item)
        {
            string itemName = ((LayoutControlItem)item).Name.Replace("lcItem", "").Replace("lcField", "");
            itemName = StringHandler.UpperToUnderBarByPattern(itemName);
            SetFieldName(item, itemName, HorzAlignment.Far, VertAlignment.Center);
        }
        protected virtual void SetFieldName(LayoutControlItem item, string fieldName)
        {
            SetFieldName(item, fieldName, HorzAlignment.Far, VertAlignment.Center);
        }
        protected virtual void SetFieldName(LayoutControlItem item, string fieldName, VertAlignment vertAlign)
        {
            SetFieldName(item, fieldName, HorzAlignment.Far, vertAlign);
        }
        protected virtual void SetFieldName(LayoutControlItem item, string fieldName, HorzAlignment horzAlign)
        {
            SetFieldName(item, fieldName, horzAlign, VertAlignment.Center);
        }
        protected virtual void SetFieldName(LayoutControlItem item, string fieldName, HorzAlignment horzAlign, VertAlignment vertAlign)
        {
            //item.AppearanceItemCaption.TextOptions.HAlignment = horzAlign;
            //item.AppearanceItemCaption.TextOptions.VAlignment = vertAlign;
            //item.Text = ResourceHandler.GetColumnCaption(fieldName) + ":";
            item.Text = DomainResourceHandler.GetFieldName(fieldName) + ":";
        }
        #endregion

        #region 필드명을 자동으로 설정하는 메소드
        /// <summary>
        /// 자동 필드명 붙이기
        /// </summary>
        protected virtual void SetFieldNames(bool isGroupNames = false)
        {
            try
            {
                this.SuspendLayout();
                if (this.Controls.Count > 0)
                {
                    foreach (Control control in this.Controls)
                    {
                        if (control.GetType() == typeof(LayoutControl) || control.GetType() == typeof(GMINMES.View.Controls.LayoutControlEx))
                        {
                            LayoutControl lc = (LayoutControl)control;
                            lc.BeginUpdate();
                            SetFieldNames(lc, isGroupNames);
                            lc.EndUpdate();
                        }
                    }
                }
                this.ResumeLayout(true);
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        /// <summary>
        /// 자동 필드명 붙이기
        /// </summary>
        /// <param name="layoutGroups">제외할 그룹</param>
        //protected virtual void SetFieldNames(params LayoutControlGroup[] layoutGroups)
        //{
        //    try
        //    {
        //        this.SuspendLayout();
        //        if (this.Controls.Count > 0)
        //        {
        //            foreach (Control control in this.Controls)
        //            {
        //                if (control.GetType() == typeof(LayoutControl) || control.GetType() == typeof(GMINMES.View.Controls.LayoutControlEx))
        //                {
        //                    LayoutControl lc = (LayoutControl)control;
        //                    lc.BeginUpdate();
        //                    SetFieldNames(lc);
        //                    lc.EndUpdate();
        //                }
        //            }
        //        }
        //        this.ResumeLayout(true);
        //    }
        //    catch (Exception ex)
        //    {
        //        ShowErrBox(ex);
        //    }
        //}
        private void SetFieldNames(LayoutControl control, bool isGroupNames = false)
        {
            try
            {
                if (control.Items.Count > 0)
                {
                    foreach (var item in control.Items)
                    {
                        if (item.GetType() == typeof(LayoutControlItem) && (((LayoutControlItem)item).Name.ToLower().Contains("lcitem") || ((LayoutControlItem)item).Name.ToLower().Contains("lcfield")))
                        {
                            ((LayoutControlItem)item).AppearanceItemCaption.TextOptions.HAlignment = HorzAlignment.Far;
                            ((LayoutControlItem)item).AppearanceItemCaption.TextOptions.VAlignment = VertAlignment.Center;

                            string itemName = ((LayoutControlItem)item).Name.Replace("lcItem", "").Replace("lcField", "");
                            itemName = StringHandler.UpperToUnderBarByPattern(itemName);
                            //string itemText = ResourceHandler.GetColumnCaption(itemName);
                            string itemText = DomainResourceHandler.GetFieldName(itemName);
                            if (String.IsNullOrEmpty(itemText))
                                itemText = itemName;

                            if (((LayoutControlItem)item).Tag != null && ((LayoutControlItem)item).Tag.GetType() == typeof(bool) && (bool)((LayoutControlItem)item).Tag == true)
                            {
                                ((LayoutControlItem)item).Text = "*" + itemText.Trim() + ":";
                                ((LayoutControlItem)item).AppearanceItemCaption.ForeColor = Color.Red;
                                ((LayoutControlItem)item).AppearanceItemCaption.Options.UseForeColor = true;
                            }
                            else
                            {
                                ((LayoutControlItem)item).Text = itemText + ":";
                                ((LayoutControlItem)item).AppearanceItemCaption.Options.UseForeColor = false;
                            }
                        }
                        else if (item.GetType() == typeof(SimpleLabelItem) && (((SimpleLabelItem)item).Name.ToLower().Contains("lcitem") || ((SimpleLabelItem)item).Name.ToLower().Contains("lcfield")))
                        {
                            ((SimpleLabelItem)item).AppearanceItemCaption.TextOptions.HAlignment = HorzAlignment.Far;
                            ((SimpleLabelItem)item).AppearanceItemCaption.TextOptions.VAlignment = VertAlignment.Center;

                            string itemName = ((SimpleLabelItem)item).Name.Replace("lcItem", "").Replace("lcField", "");
                            itemName = StringHandler.UpperToUnderBarByPattern(itemName);
                            //string itemText = ResourceHandler.GetColumnCaption(itemName);
                            string itemText = DomainResourceHandler.GetFieldName(itemName);
                            if (String.IsNullOrEmpty(itemText))
                                itemText = itemName;

                            if (((SimpleLabelItem)item).Tag != null && ((SimpleLabelItem)item).Tag.GetType() == typeof(bool) && (bool)((SimpleLabelItem)item).Tag == true)
                            {
                                ((SimpleLabelItem)item).Text = "*" + itemText.Trim();
                                ((SimpleLabelItem)item).AppearanceItemCaption.ForeColor = Color.Red;
                                ((SimpleLabelItem)item).AppearanceItemCaption.Options.UseForeColor = true;
                            }
                            else
                            {
                                ((SimpleLabelItem)item).Text = itemText;
                                ((SimpleLabelItem)item).AppearanceItemCaption.Options.UseForeColor = false;
                            }
                        }
                        else if (item.GetType() == typeof(LayoutControlGroup) && (((LayoutControlGroup)item).Name.ToLower().Contains("lcgroup")))
                        {
                            if (isGroupNames)
                            {
                                ((LayoutControlGroup)item).AppearanceItemCaption.TextOptions.HAlignment = HorzAlignment.Far;
                                ((LayoutControlGroup)item).AppearanceItemCaption.TextOptions.VAlignment = VertAlignment.Center;

                                string itemName = ((LayoutControlGroup)item).Name.Replace("lcItem", "").Replace("lcField", "").Replace("lcGroup", "");
                                itemName = StringHandler.UpperToUnderBarByPattern(itemName);
                                //string itemText = ResourceHandler.GetColumnCaption(itemName);
                                string itemText = DomainResourceHandler.GetFieldName(itemName);
                                if (String.IsNullOrEmpty(itemText))
                                    itemText = itemName;

                                ((LayoutControlGroup)item).Text = itemText;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion

        #region ServerRequest : HttpClient를 통한 서버요청 공통 메서드
        protected virtual DataResult ServerRequest(DataRequest request)
        {
            try
            {
                return (new HttpClientMain()).Execute(request);
            }
            catch (Exception ex)
            {
                throw (ex);
            }
        }
        protected virtual DataResult ServerRequest(string serviceId, string procId, string sqlId, DataParam param)
        {
            DataRequest req = null;
            try
            {
                req = new DataRequest()
                {
                    ServiceId = serviceId,
                    ProcId = procId,
                    SqlId = sqlId,
                    Param = param
                };
                return ServerRequest(req);
            }
            catch (Exception ex)
            {
                throw (ex);
            }
            finally
            {
                if (req != null) { req.Dispose(); req = null; }
            }
        }
        protected virtual DataResult ServerProcRequest(DataRequest request)
        {
            try
            {
                return (new ProcHttpClient()).Execute(request);
            }
            catch (Exception ex)
            {
                throw (ex);
            }
        }
        protected virtual DataResult ServerProcRequest(string spName, DataParam param)
        {
            DataRequest req = null;
            try
            {
                req = new DataRequest();
                req.ServiceId = "ProcBDL";
                req.ProcId = spName;
                req.SqlId = "Select";
                req.Param = param;

                return (new ProcHttpClient()).Execute(req);
            }
            catch (Exception ex)
            {
                throw (ex);
            }
            finally
            {
                if (req != null) { req.Dispose(); req = null; }
            }
        }
        protected virtual DataTable ServerProcRequestToDataTable(string spName, DataParam param, int tableIndex = 0)
        {
            DataRequest req = null;
            try
            {
                req = new DataRequest();
                req.ServiceId = "ProcBDL";
                req.ProcId = spName;
                req.SqlId = "Select";
                req.Param = param;

                DataResult result = (new ProcHttpClient()).Execute(req);

                return result.GetData(tableIndex);
            }
            catch (Exception ex)
            {
                throw (ex);
            }
            finally
            {
                if (req != null) { req.Dispose(); req = null; }
            }
        }

        public ReturnData ProcCall(List<SendDataV2> para)
        {
            using (ReturnData returnData = new ReturnData())
            {
                ShowWait();

                DataRequest req = null;
                DataResult res = null;
                try
                {
                    req = new DataRequest();

                    req.ProcParam.sendValueV2 = para;
                    res = ServerProcRequest(req);

                    if (!res.IsError)
                    {
                        if (res.Data == null || res.Data.GetData(0) == null && res.Data.GetData(0).Rows.Count < 1)
                        {
                            returnData.success = false;
                        }
                        else
                        {
                            returnData.errorMessages = res.Data.GetDataErrorMessage(null, true);
                            returnData.data = res.Data;
                            if (returnData.errorMessages.Count == 0)
                            {
                                returnData.success = true;
                            }
                            else
                            {
                                returnData.success = false;
                            }
                        }
                    }
                    else
                    {
                        returnData.success = false;
                    }
                }
                catch (Exception ex)
                {
                    returnData.success = false;
                }
                finally
                {
                    if (req != null) { req.Dispose(); req = null; }
                    if (res != null) { res.Dispose(); res = null; }
                    CloseWait();
                }

                if (!returnData.success && returnData.errorMessages != null && returnData.errorMessages.Count > 0)
                {
                    returnData.errorMessage = string.Join(Environment.NewLine, returnData.errorMessages);
                }

                return returnData;
            }
        }

        protected ReturnData ProcCallAndBind(GridEx gridEx, List<SendDataV2> para)
        {
            ReturnData rtn = ProcCall(para);

            if (rtn.success)
            {
                BindPaging(gridEx, rtn);
            }
            else
            {
                MsgBox.ErrorShow(rtn.errorMessage);
            }

            return rtn;
        }

        protected virtual DataTable ServerProcRequestToDataTable(string spName, DataParam param, ref DataResult res, int tableIndex = 0)
        {
            DataRequest req = null;
            try
            {
                req = new DataRequest();
                req.ServiceId = "ProcBDL";
                req.ProcId = spName;
                req.SqlId = "Select";
                req.Param = param;

                DataResult result = (new ProcHttpClient()).Execute(req);
                res = result;
                return result.GetData(tableIndex);
            }
            catch (Exception ex)
            {
                throw (ex);
            }
            finally
            {
                if (req != null) { req.Dispose(); req = null; }
            }
        }

        protected virtual DataSet ServerProcRequestToDataSet(string spName, DataParam param)
        {
            DataRequest req = null;
            DataSet ds = new DataSet();

            try
            {
                req = new DataRequest();
                req.ServiceId = "ProcBDL";
                req.ProcId = spName;
                req.SqlId = "Select";
                req.Param = param;

                DataResult result = (new ProcHttpClient()).Execute(req);

                foreach (var item in result.Data)
                {
                    ds.Tables.Add(result.Data[item.Key]);
                }

                return ds;
            }
            catch (Exception ex)
            {
                throw (ex);
            }
            finally
            {
                if (req != null) { req.Dispose(); req = null; }
            }
        }

        protected virtual DataResult ServerProcRequest(string spName, DataParam param, int pageNo, int pageSize)
        {
            DataRequest req = null;
            try
            {
                req = new DataRequest();
                req.ServiceId = "ProcBDL";
                req.ProcId = spName;
                req.SqlId = "Select";
                req.PageNo = pageNo;
                req.PageSize = pageSize;
                req.Param = param;
                req.Param.SetValue("PAGE_NO", pageNo);
                req.Param.SetValue("PAGE_SIZE", pageSize);

                return (new ProcHttpClient()).Execute(req);
            }
            catch (Exception ex)
            {
                throw (ex);
            }
            finally
            {
                if (req != null) { req.Dispose(); req = null; }
            }
        }
        protected virtual DataTable ServerRequestAprvReqToDataTable(string docNo, string notes = "")
        {
            DataRequest req = null;
            try
            {
                req = new DataRequest();
                req.ProcId = "USP_APPROVAL_REQUEST";
                req.SetParam("DOC_CD", docNo.Substring(0, 2));
                req.SetParam("DOC_NO", docNo);
                req.SetParam("REQ_NOTES", notes);
                DataResult result = (new ProcHttpClient()).Execute(req);

                return result.GetData(0);

            }
            catch (Exception ex)
            {
                throw (ex);
            }
        }
        #endregion

        #region 프로시저 결과 수신 후 결과데이터테이블로 SpResult 클래스로 변환하여 반환한다.
        public SpResult GetSpResult(DataTable dt)
        {
            try
            {
                if (dt == null || dt.Rows.Count == 1)
                {
                    return null;
                }

                SpResult spResult = new SpResult()
                {
                    ErrorNumber = Convert.ToInt32(dt.Rows[0]["ERROR_NUMBER"]),
                    ErrorMessage = dt.Rows[0]["ERROR_MESSAGE"].ToString(),
                    ReturnValue = dt.Rows[0]["RETURN_VALUE"]
                };
                return spResult;
            }
            catch (Exception ex)
            {
                throw (ex);
            }
        }
        #endregion

        private void LoadGridLayout()
        {
            try
            {
                foreach (GridEx grid in this.GetAllControls(isRecursive: true).Where(x => x.GetType() == typeof(GridEx)).ToList())
                {
                    grid.RestoreLayoutToRegistry();
                }
                foreach (EditListView grid in this.GetAllControls(isRecursive: true).Where(x => x.GetType() == typeof(EditListView)).ToList())
                {
                    grid.MainGrid.RestoreLayoutToRegistry();
                }
            }
            catch { }
        }
        protected void BindPaging(GridEx gridEx, ReturnData rtn)
        {
            if (rtn.data.GetData(0).Columns.Contains("TOTAL_CNT"))
            {
                gridEx.DataSource = rtn.data.GetData(0);
                gridEx.CurrentRecords = (rtn.data.GetData(0) == null) ? 0 : rtn.data.GetData(0).Rows.Count;
                gridEx.TotalRecords = Convert.ToInt32(rtn.data.GetData(0).Rows.Count == 0 ? 0 : rtn.data.GetData(0).Rows[0]["TOTAL_CNT"]);
                gridEx.SetPaging();
                gridEx.BestFitColumns();
                SetRecords(gridEx.TotalRecords, gridEx.CurrentRecords);
            }
            else
            {
                gridEx.DataSource = rtn.data.GetData(0);
                gridEx.CurrentRecords = (rtn.data.GetData(0) == null) ? 0 : rtn.data.GetData(0).Rows.Count;
                gridEx.BestFitColumns();
            }
         
        }

        #region 파일업로드, 삭제
        protected string FileUploadToWebServer(string fileName, ref string newFileName, Dictionary<string, string> sendValue = null)
        {
            return FuncEx.FileUploadToWebServer(fileName, this.Text, ref newFileName, sendValue);
        }

        protected string FileDeleteToWebServer(string fileName, string middlePath, Dictionary<string, string> sendValue = null)
        {
            return FuncEx.FileDeleteToWebServer(fileName, middlePath, sendValue);
        }

        public static void FileDownloadFromWebServer(string webFilePath, string orgFileName)
        {
            FuncEx.FileDownloadFromWebServer(webFilePath, orgFileName);
        }
        #endregion

        #region 조회화면에서 검색조건에 TextBox가 있는 경우 Keydown 이벤트를 발생시킨다.
        private void SetTextBoxKeydownEvent()
        {
            try
            {
                //foreach (LayoutControlEx lc in this.GetAllControls().OfType<LayoutControlEx>().ToList())
                //{
                //	foreach (LayoutControlGroup lcg in lc.Items.OfType<LayoutControlGroup>().Where(x => x.Name.ToLower().Equals("lcgroupsearch")))
                //	{
                //		foreach (LayoutControlItem lci in lcg.Items.OfType<LayoutControlItem>().Where(x => (x.Control != null && x.Control.GetType() == typeof(TextEditEx))))
                //		{
                //			((TextEditEx)lci.Control).KeyDown += LayoutGroupTextEdit_KeyDown;
                //		}
                //	}
                //}

                foreach (LayoutControl lc in this.GetAllControls().OfType<LayoutControl>().ToList())
                {
                    foreach (LayoutControlGroup lcg in lc.Items.OfType<LayoutControlGroup>().Where(x => x.Name.ToLower().Equals("lcgroupsearch")))
                    {
                        foreach (LayoutControlItem lci in lcg.Items.OfType<LayoutControlItem>().Where(x => (x.Control != null && x.Control.GetType() == typeof(TextEditEx))))
                        {
                            ((TextEditEx)lci.Control).KeyDown += LayoutGroupTextEdit_KeyDown;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }

        void LayoutGroupTextEdit_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                DataLoad(null);
        }
        #endregion
    }

    public class ReturnData : IDisposable
    {
        public List<string> errorMessages;
        //public string errorMessage { get { return string.Join(Environment.NewLine, errorMessages);  }  }
        public string errorMessage;
        public DataStore<DataTable> data;
        public bool success;

        void IDisposable.Dispose() { }
        public void Dispose() { }
    }
}