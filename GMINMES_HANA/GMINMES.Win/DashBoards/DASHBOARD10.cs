#region // Header /////////////////////////////////////////////////////////////
///////////////////////////////////////////////////////////////////////////////
//
// Class Name   : DASHBOARD10
// Description  : 대쉬보드 타입1
//                  패치노트 추가
// Created		: 2017-11-13
// Author		: Kang Sang Kyu
//
///////////////////////////////////////////////////////////////////////////////
#endregion

#region // Using //////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Dynamic;
using System.Reflection;

using DevExpress.XtraEditors;
using DevExpress.Utils;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraTreeList.Nodes;
using DevExpress.XtraTreeList;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraCharts;
using DevExpress.XtraLayout;

using GMINMES.View.Interfaces;
using GMINMES.View.Models;
using GMINMES.View.Helper;
using GMINMES.View.Enums;
using GMINMES.Win.Utils;
using GMINMES.Win.Utils.Enums;
using GMINMES.Util.Handler;
using GMINMES.View.Handler;
using GMINMES.Models;
using GMINMES.Win.Comm.HttpClients;
using GMINMES.View.Controls;
using GMINMES.View.UserControls;
using GMINMES.View.GridControls;
using GMINMES.Util.Resources;
using GMINMES.Util;
using GMINMES.View.Upload;
using GMINMES.View.Bases;
using System.IO;
using GMINMES.View;
using System.Diagnostics;
using DevExpress.XtraEditors.Controls;

#endregion

namespace GMINMES.Win
{
    public partial class DASHBOARD10 : BaseForm
    {
        public DASHBOARD10()
        {
            InitializeComponent();

            cboPatchNoteFile.SelectedValueChanged += (sender, args) =>
            {
                try
                {
                    ShowWait();
                    if (File.Exists(cboPatchNoteFile.SelectedValue.GetNullToEmpty()))
                    {

                        txtNoteView.LoadDocument(cboPatchNoteFile.SelectedValue.GetNullToEmpty());
                    }
                    else
                    {
                        ShowMsgBox("파일이 존재하지 않습니다.");
                    }
                }
                catch (Exception ex)
                {
                    ShowErrBox(ex);
                }
                finally
                {
                    CloseWait();
                }
            };

            this.Shown += (sender, args) =>
            {
                this.txtNoteView.Text = "패치노트를 확인 하시려면 상단 노트이력을 선택하여 주십시오.";

                if (cboPatchNoteFile.Items.Count > 0)
                {
                    cboPatchNoteFile.SelectedIndex = 0;
                }
            };
        }

        protected override void LoadForm(object sender, EventArgs e)
        {
            base.LoadForm(sender, e);

        }
        protected override void InitButtons()
        {

        }
        protected override void InitControls()
        {

            try
            {
                List<string> patchFileFromRootPath = Directory.GetFiles(Application.StartupPath)
                    .Where(item => item.Contains("패치노트")).ToList();

                string path = $"{Application.StartupPath}/PatchNote";

                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }

                foreach (var moveFile in patchFileFromRootPath)
                {
                    try
                    {
                        if (File.Exists($"{path}/{Path.GetFileName(moveFile)}"))
                        {
                            File.Copy(moveFile, $"{path}/{Path.GetFileName(moveFile)}", true);
                            File.Delete(moveFile);
                        }
                        else
                        {
                            File.Move(moveFile, $"{path}/{Path.GetFileName(moveFile)}");
                        }
                    }
                    catch (Exception ex)
                    {
                        ShowErrBox(ex);
                    }
                }
              
                if (Directory.Exists(path))
                {
                    cboPatchNoteFile.ValueMember = "FileName";
                    cboPatchNoteFile.DisplayMember = "FileNameView";

                    List<FileComboItem> items = new List<FileComboItem>();

                    foreach (var file in Directory.GetFiles(path).OrderByDescending(item => item).ToList())
                    {
                        items.Add(new FileComboItem() { FileNameView = Path.GetFileNameWithoutExtension(file), FileName = file });
                    }

                    cboPatchNoteFile.DataSource = GMINMES.Models.Helper.ConvertHelper.ConvertTo<FileComboItem>(items);
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        protected override void InitGrid()
        {

        }
        protected override void InitCombo()
        {
        }
        protected override void DataInit()
        {
        }


        protected override void DataLoad(object param)
        {

        }

        #region 콤보박스에 들어갈 데이터 클래스 정의
        public class FileComboItem
        {
            public string FileNameView { get; set; }
            public string FileName { get; set; }
        }
        #endregion
    }

}