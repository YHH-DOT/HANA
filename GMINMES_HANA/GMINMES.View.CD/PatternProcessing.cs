#region Header
//---------------------------------------------------------------------------
//
// Class Name   : PatternProcessing
// Description  : 패턴등록프로그램
// Create By    : 2020.01.09  박민지
//
//---------------------------------------------------------------------------
#endregion

using DevExpress.Utils;
using GMINMES.Models;
using GMINMES.Util;
using GMINMES.View.Bases;
using GMINMES.View.Handler;
using GMINMES.View.Helper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Threading;
using System.Windows.Forms;

namespace GMINMES.View.CD
{
    public partial class PatternProcessing : BaseForm
    {
        public List<PatternFile> patternList = new List<PatternFile>();
        
        delegate void ShowImageDT(int rowHandle, string fileName);

        #region Constructor
        public PatternProcessing()
        {
            InitializeComponent();
            gridM10.RowClick += GridEx_RowClick;
            btnFoundFolder.Click += BtnFoundFolder_Click;
        }
        #endregion

        #region // 컨트롤셋팅 //
        protected override void InitButtons()
        {
            SetToolbarButtons(new Models.ToolbarButtons()
            {
                Save = true,
                SaveAndClose = false,
                SaveAndNew = false,
                Cancel = false,
                Delete = false,
                Confirm = false,
                Next = false,
                Previous = false,
                Download = false,
                Export = true,
                Print = true,
                Preview = true
            });
        }

        protected override void InitControls()
        {
            SetFieldNames();
        }

        protected override void InitGrid()
        {
            gridM10.Init();
            gridM10.AddColumn("FILE_PATH", "파일주소", HorzAlignment.Center);
            gridM10.AddColumn("FILE_NAME", "파일이름", HorzAlignment.Center);
        }
        #endregion

        #region // 데이터핸들링 //
        protected override void DataLoad(object param)
        {
            if (txtDir.Text == string.Empty)
            {
                txtDir.Text = SelectedFolderName();
            }

            DataBinding();            
        }
        #endregion

        #region DataSave
        protected override void DataSave(object arg, SaveCallback callback)
        {
            int totalCount = 0;
            gridM10.PostEditor();
            gridM10.UpdateCurrentRow();

            if (DataValidate(lc) == false) return;
            
            try
            {
                DataTable dtPattern = new DataTable();
                dtPattern.Columns.Add("NAME");
                dtPattern.Columns.Add("IMG_DAT");
                dtPattern.Columns.Add("IMG_NM");
                dtPattern.SetParaRename();
                for (int i = 0; i < patternList.Count; i++)
                {
                    dtPattern.Clear();
                    string fileName = patternList[i].FILE_PATH + "//" + patternList[i].FILE_NAME;
                    string DBName = patternList[i].FILE_NAME.Replace(".jpg", "").Replace(".JPG","").Replace(".PNG","").Replace(".png","");
                    dtPattern.Rows.Add(DBName, FuncEx.ImageToString(GetImage(fileName)), patternList[i].FILE_NAME);                    
                    ShowImage(i, fileName);
                    gridM10.SetFocus(i, 0);
                    picEdit.Refresh();

                    totalCount = totalCount + DataUpload(dtPattern);              
                }

            }
            catch (Exception ex)
            {
                ShowMsgBox(ex.ToString());
            }

            MsgBox.Show(totalCount + "개 업로드");
        }

        private int DataUpload(DataTable dtPattern)
        {
            ShowWait();

            try
            {
                List<SendDataV2> list = new List<SendDataV2>();
                list.Add(new SendDataV2("USP_PatternInsert", dtPattern));

                ReturnData rtn = ProcCall(list);
                if (rtn.success)
                {
                    return 1;
                }
                else
                {
                    MsgBox.ErrorShow(rtn.errorMessage);
                    return 0;
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
                return 0;
            }
            finally
            {
                Thread.Sleep(300);
                CloseWait();
            }
        }
        #endregion

        #region // 그리드 로우클릭 //
        private void GridEx_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            if (e.RowHandle < 0)
            {
                return;
            }
            string filePath = patternList[e.RowHandle].FILE_PATH;
            string fileName = patternList[e.RowHandle].FILE_NAME;

            ShowImage(e.RowHandle, filePath + "//" + fileName);
        }
        #endregion

        #region
        public string SelectedFolderName()
        {
            FolderBrowserDialog dialog = new FolderBrowserDialog();
            dialog.ShowDialog();
            if (dialog.SelectedPath != null)
            {
                return dialog.SelectedPath;
            }
            return string.Empty;

        }
        #endregion

        #region //이미지 띄우기 //
        private void ShowImage(int rowHandle, string fileName)
        {
            Image img = GetImage(fileName);

            picEdit.Properties.SizeMode = DevExpress.XtraEditors.Controls.PictureSizeMode.Stretch;
            picEdit.Image = img;
            

            if (picEdit.Image != null && picEdit.Image.Height < picEdit.Image.Width)
            {
                picEdit.Image.RotateFlip(RotateFlipType.Rotate270FlipNone);
            }
        }

        private Image GetImage(string fileName)
        {
            return Image.FromFile(fileName);
        }

        //private Delegate ShowImageDT(int i, string fileName)
        //{
        //    Image img = GetImage(fileName);

        //    picEdit.Properties.SizeMode = DevExpress.XtraEditors.Controls.PictureSizeMode.Stretch;
        //    picEdit.Image = img;

        //    if (picEdit.Image != null && picEdit.Image.Height < picEdit.Image.Width)
        //    {
        //        picEdit.Image.RotateFlip(RotateFlipType.Rotate270FlipNone);
        //    }
        //}
        #endregion

        #region // 데이터바인딩 //
        private void DataBinding()
        {
            patternList.Clear();

            string[] codeArrs = { "CA", "CS", "CW", "FA", "FW", "PA", "PS", "PW" };

            for (int i = 0; i < codeArrs.Length; i++)
            {
                DirectoryInfo di = new DirectoryInfo(txtDir.Text + @"\" + string.Format(codeArrs[i]));

                foreach (var item in di.GetFiles())
                {
                    patternList.Add(new PatternFile(item.DirectoryName, item.Name));
                }
            }

            if (gridM10.DataSource == null)
            {
                gridM10.DataSource = patternList;
            }
        }
        #endregion

        #region // 버튼핸들링 //
        protected override void ActNew()
        {
            ShowEdit(null);
        }
        #endregion

        #region
        private void BtnFoundFolder_Click(object sender, EventArgs e)
        {
            txtDir.Text = SelectedFolderName();
        }
        #endregion

        #region
        private DataTable ConvertListToDatatable(List<PatternFile> list)
        {
            DataTable table = new DataTable();

            table.Columns.Add();
            table.Columns[0].Caption = "FileName";
            //table.Rows.Add(list.FILE_NAME);
           

            return table;
        }
        #endregion
    }

    public class PatternFile
    {
        public PatternFile(string path, string file)
        {
            this.FILE_PATH = path;
            this.FILE_NAME = file;
        }

        string file_Path;
        string file_Name;

        public string FILE_PATH
        {
            get { return file_Path; }
            set { file_Path = value; }
        }
        public string FILE_NAME
        {
            get { return file_Name; }
            set { file_Name = value; }
        }

    }
}