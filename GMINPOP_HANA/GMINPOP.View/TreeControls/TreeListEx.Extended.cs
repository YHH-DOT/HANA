using DevExpress.Utils;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraPrinting;
using DevExpress.XtraTreeList;
using GMINPOP.View.Helper;
using GMINPOP.Win.Utils;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace GMINPOP.View.TreeControls
{
    partial class TreeListEx
    {
        //---------------------------------------------------------------------
        // RepositoryItem Extended
        //---------------------------------------------------------------------
        public void SetRepositoryItem(string fieldName, RepositoryItem item)
        {
            RepositoryItems.Add(item);
            Columns[fieldName].ColumnEdit = item;
            Columns[fieldName].ShowButtonMode = ShowButtonModeEnum.ShowAlways;
        }

        public void SetRespositoryItemTextEdit(string fieldName)
        {
            RepositoryItemTextEdit text = new RepositoryItemTextEdit();
            SetRepositoryItem(fieldName, text);
        }

        public void SetRepositoryItemSpinEdit(string fieldName, int precision)
        {
            RepositoryItemSpinEdit spin = new RepositoryItemSpinEdit()
            {
                EditMask = (precision == 0) ? "D" : String.Format("F{0}", precision)
            };
            spin.DisplayFormat.FormatType = FormatType.Numeric;
            spin.DisplayFormat.FormatString = (precision == 0) ? "D" : String.Format("F{0}", precision);
            spin.AllowFocused = true;
            spin.EditValueChanged += new EventHandler(spin_EditValueChanged);
            SetRepositoryItem(fieldName, spin);
        }

        void spin_EditValueChanged(object sender, EventArgs e)
        {
            BeginInvoke(new MethodInvoker(delegate
            {
                PostEditor();
                EndCurrentEdit();
            }));
        }

        public void SetRepositoryItemLookUpEdit(string fieldName, string valueMember, string displayMember, LookUpColumnInfo[] columns)
        {
            RepositoryItemLookUpEdit lookup = new RepositoryItemLookUpEdit()
            {
                ValueMember = valueMember,
                DisplayMember = displayMember
            };
            lookup.Columns.AddRange(columns);
            lookup.EditValueChanged += lookup_EditValueChanged;
            Columns[fieldName].ColumnEdit = lookup;
            Columns[fieldName].ShowButtonMode = ShowButtonModeEnum.ShowAlways;
        }

        void lookup_EditValueChanged(object sender, EventArgs e)
        {
            BeginInvoke(new MethodInvoker(delegate
            {
                PostEditor();
                EndCurrentEdit();
            }));
        }

		#region Export
		public void Export()
		{
			Export(null);
		}
		public void Export(string fileName)
		{
			if (AllNodesCount == 0)
			{
				MsgBox.Show("내보내기할 데이터가 없습니다.");
				return;
			}

			try
			{
				string extName = String.Empty;
				string sheetName = this.FindForm().Text;
				bool isAutoWidth = true;
				bool isExpandAllNodes = false;
				bool isShowTreeButtons = false;
				
				if (String.IsNullOrEmpty(fileName))
				{
					using (TreeListExExportForm form = new TreeListExExportForm())
					{
						if (form.ShowDialog() != DialogResult.OK)
						{
							return;
						}

						fileName = form.ExportFileName;
						extName = form.ExportExtName;
						isAutoWidth = form.IsAutoWidth;
						isExpandAllNodes = form.IsExpandAllNodes;
						isShowTreeButtons = form.IsShowTreeButtons;
					}

					//using (SaveFileDialog savefile = new SaveFileDialog())
					//{
					//	savefile.InitialDirectory = @"C:\";
					//	savefile.Title = "Save Grid Excel File";
					//	savefile.DefaultExt = "xlsx";
					//	savefile.Filter = "xlsx files (*.xlsx)|*.xlsx|xls files (*.xls)|*.xls|pdf files (*.pdf)|*.pdf|All files (*.*)|*.*";
					//	if (savefile.ShowDialog() != DialogResult.OK)
					//		return;
					//	fileName = savefile.FileName;
					//	extName = Path.GetExtension(fileName).Replace(".","");
					//	savefile.Dispose();
					//}
				}
				else
				{
					extName = Path.GetExtension(fileName);
				}

				this.OptionsPrint.AutoWidth = isAutoWidth;
				this.OptionsPrint.PrintAllNodes = isExpandAllNodes;
				this.OptionsPrint.PrintTreeButtons = isShowTreeButtons;				

				if (extName.Equals("xls"))
				{
					
					this.ExportToXls(fileName, new XlsExportOptions()
					{
						ExportMode = XlsExportMode.SingleFile,
						SheetName = sheetName						
					});
				}
				else if (extName.Equals("xlsx"))
				{
					this.ExportToXlsx(fileName, new XlsxExportOptions()
					{
						ExportMode = XlsxExportMode.SingleFile,
						SheetName = sheetName
					});
				}
				else if (extName.Equals("pdf"))
				{
					PdfExportOptions pdfOptions = new PdfExportOptions();
					pdfOptions.Compressed = true;
					pdfOptions.ImageQuality = PdfJpegImageQuality.Highest;
					pdfOptions.DocumentOptions.Application = Application.ProductName;
					pdfOptions.DocumentOptions.Author = GlobalVar.UserName;
					pdfOptions.DocumentOptions.Keywords = this.FindForm().Text;
					pdfOptions.DocumentOptions.Subject = this.FindForm().Text;
					pdfOptions.DocumentOptions.Title = this.FindForm().Text;

					this.ExportToPdf(fileName, pdfOptions);

				}
				else
				{
					MsgBox.Show("파일변환할 파일 확장자가 정확하지 않습니다.");
				}

				if (File.Exists(fileName))
					StartProcess(fileName);

			}
			catch (Exception ex)
			{
				throw new Exception(ex.Message);
			}
		}

		private void StartProcess(string path)
		{
			Process process = new Process();
			try
			{
				process.StartInfo.FileName = path;
				process.Start();
				process.WaitForInputIdle();
			}
			catch (Exception ex)
			{
				throw new Exception(ex.Message);
			}
		}
		#endregion
	}
}
