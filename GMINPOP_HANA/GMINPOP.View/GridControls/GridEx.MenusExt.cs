#region // Using //////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using System.Diagnostics;

using DevExpress.Utils.Menu;
using DevExpress.XtraGrid.Localization;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.BandedGrid;
using DevExpress.XtraGrid.Menu;
using DevExpress.XtraGrid.Views.BandedGrid.ViewInfo;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraPrinting;

using GMINPOP.Util.Handler;
using GMINPOP.View.Helper;
using GMINPOP.Util;
using GMINPOP.View.Interfaces;
using Microsoft.Win32;
using GMINPOP.Win.Utils;

#endregion

namespace GMINPOP.View.GridControls
{
    public partial class GridEx
	{
		#region // Variables //////////////////////////////////////////////////

		private DXMenuItem mMenuColumnFrameLeftFix;
        private DXMenuItem mMenuColumnFrameRightFix;
        private DXMenuItem mMenuColumnLeftFix;
        private DXMenuItem mMenuColumnRightFix;
        private DXMenuItem mMenuColumnUnFix;
        private DXMenuItem mMenuColumnsUnFix;

        //private DXMenuItem mMenuExportExcel;
        private DXMenuItem mMenuCopyCell;

        private DXMenuItem mMenuBandFrameLeftFix;
        private DXMenuItem mMenuBandFrameRightFix;
        private DXMenuItem mMenuBandLeftFix;
        private DXMenuItem mMenuBandRightFix;
        private DXMenuItem mMenuBandUnFix;
        private DXMenuItem mMenuBandsUnFix;

		//레이아웃 저장
		private DXMenuItem mMenuSaveLayout;
		private DXMenuItem mMenuDeleteLayout;

		#endregion

		#region // Popup Menu Item Event Handler //////////////////////////////

		private void InitializeGridMenu()
        {
			mMenuColumnFrameLeftFix = new DXMenuItem(ResourceHandler.GetGridMenuValue("MenuColumnFrameLeftFix"), new EventHandler(FixColumnEventHandler));
			mMenuColumnFrameRightFix = new DXMenuItem(ResourceHandler.GetGridMenuValue("MenuColumnFrameRightFix"), new EventHandler(FixColumnEventHandler));
			mMenuColumnLeftFix = new DXMenuItem(ResourceHandler.GetGridMenuValue("MenuColumnLeftFix"), new EventHandler(FixColumnEventHandler));
			mMenuColumnRightFix = new DXMenuItem(ResourceHandler.GetGridMenuValue("MenuColumnRightFix"), new EventHandler(FixColumnEventHandler));
			mMenuColumnUnFix = new DXMenuItem(ResourceHandler.GetGridMenuValue("MenuColumnUnFix"), new EventHandler(FixColumnEventHandler));
			mMenuColumnsUnFix = new DXMenuItem(ResourceHandler.GetGridMenuValue("MenuColumnsUnFix"), new EventHandler(FixColumnEventHandler));

            //mMenuExportExcel = new DXMenuItem(ResourceHandler.GetGridMenuValue("MenuExportExcel"), handler);
			mMenuCopyCell = new DXMenuItem(ResourceHandler.GetGridMenuValue("MenuCopyCell"), new EventHandler(CopyToClip));

			mMenuBandFrameLeftFix = new DXMenuItem(ResourceHandler.GetGridMenuValue("MenuBandFrameLeftFix"), new EventHandler(FixBandEventHandler));
			mMenuBandFrameRightFix = new DXMenuItem(ResourceHandler.GetGridMenuValue("MenuBandFrameRightFix"), new EventHandler(FixBandEventHandler));
			mMenuBandLeftFix = new DXMenuItem(ResourceHandler.GetGridMenuValue("MenuBandLeftFix"), new EventHandler(FixBandEventHandler));
			mMenuBandRightFix = new DXMenuItem(ResourceHandler.GetGridMenuValue("MenuBandRightFix"), new EventHandler(FixBandEventHandler));
			mMenuBandUnFix = new DXMenuItem(ResourceHandler.GetGridMenuValue("MenuBandUnFix"), new EventHandler(FixBandEventHandler));
			mMenuBandsUnFix = new DXMenuItem(ResourceHandler.GetGridMenuValue("MenuBandsUnFix"), new EventHandler(FixBandEventHandler));

			mMenuSaveLayout = new DXMenuItem(ResourceHandler.GetGridMenuValue("MenuSaveLayout"), new EventHandler(SaveLayoutEventHandler));
			mMenuDeleteLayout = new DXMenuItem(ResourceHandler.GetGridMenuValue("MenuDeleteLayout"), new EventHandler(DeleteLayoutEventHandler));

            GridLocalizer.Active = new KoreanGridLocalizer();
            Localizer.Active = new KoreanEditorsLocalizer();

            grid.Load += grid_Load;
			
        }

		#endregion

		void grid_Load(object sender, EventArgs e)
        {
            if (grid.DefaultView != null)
            {
                GridView xgv = grid.DefaultView as GridView;
                if (xgv != null)
                {
                    xgv.PopupMenuShowing += xgv_PopupMenuShowing;
                }

                BandedGridView bgv = grid.DefaultView as BandedGridView;
                if (bgv != null)
                {
                    bgv.PopupMenuShowing += bgv_PopupMenuShowing;
                }
            }
        }

        /// <summary>
        /// Bandded GridView인 경우에 팝업메뉴를 추가한다.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        void bgv_PopupMenuShowing(object sender, PopupMenuShowingEventArgs e)
        {
			GridViewMenu menu = e.Menu as GridViewMenu;
			if (menu == null)
				return;

			if (e.MenuType == GridMenuType.Column)
			{
				BandedGridHitInfo hit = e.HitInfo as BandedGridHitInfo;
				if (hit != null)
				{
					this.mMenuBandFrameLeftFix.BeginGroup = true;

					this.mMenuBandFrameLeftFix.Tag = (hit.Band != null) ? hit.Band : hit.Column.OwnerBand;
					menu.Items.Add(this.mMenuBandFrameLeftFix);

					this.mMenuBandFrameRightFix.Tag = (hit.Band != null) ? hit.Band : hit.Column.OwnerBand;
					menu.Items.Add(this.mMenuBandFrameRightFix);

					this.mMenuBandLeftFix.Tag = (hit.Band != null) ? hit.Band : hit.Column.OwnerBand;
					menu.Items.Add(this.mMenuBandLeftFix);

					this.mMenuBandRightFix.Tag = (hit.Band != null) ? hit.Band : hit.Column.OwnerBand;
					menu.Items.Add(this.mMenuBandRightFix);

					this.mMenuBandUnFix.Tag = (hit.Band != null) ? hit.Band : hit.Column.OwnerBand;
					menu.Items.Add(this.mMenuBandUnFix);

					this.mMenuBandsUnFix.Tag = (hit.Band != null) ? hit.Band : hit.Column.OwnerBand;
					menu.Items.Add(this.mMenuBandsUnFix);
				}
			}

			//메뉴형태가 컬럼인 경우
			//엑셀 다운로드 메뉴를 추가한다.
			//if (e.MenuType == GridMenuType.Column)
			//{
			//	this.mMenuExportExcel.BeginGroup = true;
			//	this.mMenuExportExcel.Tag = e.HitInfo.Column;
			//	menu.Items.Add(this.mMenuExportExcel);
			//}

			//메뉴형태가 유저이고 포인터가 셀 내에 있는 경우
			//셀복사 메뉴를 추가한다.
			if (e.MenuType == GridMenuType.Row && e.HitInfo.InRowCell)
			{
				//this.mMenuCopyCell.BeginGroup = true;
				this.mMenuCopyCell.Tag = e.HitInfo;
				menu.Items.Add(this.mMenuCopyCell);
			}

        }

        /// <summary>
        /// 일반 GridView에서의 팝업메뉴를 추가한다.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        void xgv_PopupMenuShowing(object sender, PopupMenuShowingEventArgs e)
        {
            GridViewMenu menu = e.Menu as GridViewMenu;
            if (menu == null)
                return;

            //메뉴형태가 컬럼이고 컬럼헤더인 경우
            //틀고정메뉴를 추가한다.
            if (e.MenuType == GridMenuType.Column && e.HitInfo.InColumn)
            {
                this.mMenuColumnFrameLeftFix.BeginGroup = true;

                //틀 좌측 고정
                this.mMenuColumnFrameLeftFix.Tag = e.HitInfo.Column;
                menu.Items.Add(this.mMenuColumnFrameLeftFix);

                //틀 우측 고정
                this.mMenuColumnFrameRightFix.Tag = e.HitInfo.Column;
                menu.Items.Add(this.mMenuColumnFrameRightFix);

                //열 좌측 고정
                this.mMenuColumnLeftFix.Tag = e.HitInfo.Column;
                menu.Items.Add(this.mMenuColumnLeftFix);

                //열 우측 고정
                this.mMenuColumnRightFix.Tag = e.HitInfo.Column;
                menu.Items.Add(this.mMenuColumnRightFix);

                //선택 열 고정 해제
                this.mMenuColumnUnFix.Tag = e.HitInfo.Column;
                menu.Items.Add(this.mMenuColumnUnFix);

                //모든 열 고정 해제
                this.mMenuColumnsUnFix.Tag = e.HitInfo.Column;
                menu.Items.Add(this.mMenuColumnsUnFix);

				this.mMenuSaveLayout.BeginGroup = true;
				this.mMenuSaveLayout.Tag = e.HitInfo.Column;
				menu.Items.Add(this.mMenuSaveLayout);

				this.mMenuDeleteLayout.Tag = e.HitInfo.Column;
				menu.Items.Add(this.mMenuDeleteLayout);
            }

            //메뉴형태가 컬럼인 경우
            //엑셀 다운로드 메뉴를 추가한다.
			//if (e.MenuType == GridMenuType.Column)
			//{
			//	this.mMenuExportExcel.BeginGroup = true;
			//	this.mMenuExportExcel.Tag = e.HitInfo.Column;
			//	menu.Items.Add(this.mMenuExportExcel);
			//}

            //메뉴형태가 유저이고 포인터가 셀 내에 있는 경우
            //셀복사 메뉴를 추가한다.
			if (e.MenuType == GridMenuType.Row && e.HitInfo.InRowCell)		//if (e.MenuType == GridMenuType.User && e.HitInfo.InRowCell)
            {
				//this.mMenuCopyCell.BeginGroup = true;
                this.mMenuCopyCell.Tag = e.HitInfo;
                menu.Items.Add(this.mMenuCopyCell);
            }
        }


        #region // Fix Column Event Handler ///////////////////////////////////
        private void FixColumnEventHandler(object sender, EventArgs e)
        {
            DXMenuItem item = sender as DXMenuItem;
            GridColumn col = item.Tag as GridColumn;

            int colIndex = col.VisibleIndex;

            if (item.Equals(this.mMenuColumnFrameLeftFix))
            {
                for (int i = col.View.VisibleColumns.Count - 1; i > colIndex; i--)
                {
                    if (col.View.VisibleColumns[i].Fixed == FixedStyle.Left)
                        col.View.VisibleColumns[i].Fixed = FixedStyle.None;
                }
                for (int i = 0; i <= colIndex; i++)
                {
                    col.View.VisibleColumns[i].Fixed = FixedStyle.Left;
                }
            }
            else if (item.Equals(this.mMenuColumnLeftFix))
            {
                col.Fixed = FixedStyle.Left;
            }
            else if (item.Equals(this.mMenuColumnFrameRightFix))
            {
                for (int i = 0; i < colIndex; i++)
                {
                    if (col.View.VisibleColumns[i].Fixed == FixedStyle.Right)
                        col.View.VisibleColumns[i].Fixed = FixedStyle.None;
                }

                for (int i = col.View.VisibleColumns.Count - 1; i >= colIndex; i--)
                {
                    col.View.VisibleColumns[i].Fixed = FixedStyle.Right;
                }
            }
            else if (item.Equals(this.mMenuColumnRightFix))
            {
                col.Fixed = FixedStyle.Right;
            }
            else if (item.Equals(this.mMenuColumnUnFix))
            {
                col.Fixed = FixedStyle.None;
            }
            else if (item.Equals(this.mMenuColumnsUnFix))
            {
                for (int i = col.View.VisibleColumns.Count - 1; i >= 0; i--)
                {
                    if (col.View.VisibleColumns[i].Fixed == FixedStyle.Left)
                        col.View.VisibleColumns[i].Fixed = FixedStyle.None;
                }

                for (int i = 0; i <= col.View.VisibleColumns.Count - 1; i++)
                {
                    if (col.View.VisibleColumns[i].Fixed == FixedStyle.Right)
                        col.View.VisibleColumns[i].Fixed = FixedStyle.None;
                }
            }
        }
        #endregion

		#region // Fix Band Event Handler /////////////////////////////////////
		private void FixBandEventHandler(object sender, EventArgs e)
        {
            DXMenuItem item = sender as DXMenuItem;
            GridBand band = item.Tag as GridBand;

            int bandidx = band.VisibleIndex;
            if (item.Equals(this.mMenuBandFrameLeftFix))
            {
                for (int i = band.View.Bands.VisibleBandCount - 1; i > bandidx; i--)
                {
                    if (band.View.Bands[i].Fixed == FixedStyle.Left)
                        band.View.Bands[i].Fixed = FixedStyle.None;
                }
                for (int i = 0; i <= bandidx; i++)
                {
                    band.View.Bands[i].Fixed = FixedStyle.Left;
                }
            }
            else if (item.Equals(this.mMenuBandLeftFix))
            {
                band.Fixed = FixedStyle.Left;
            }
            else if (item.Equals(this.mMenuBandFrameRightFix))
            {
                for (int i = 0; i < bandidx; i++)
                {
                    if (band.View.Bands[i].Fixed == FixedStyle.Right)
                        band.View.Bands[i].Fixed = FixedStyle.None;
                }
                for (int i = band.View.Bands.VisibleBandCount - 1; i >= bandidx; i--)
                {
                    band.View.Bands[i].Fixed = FixedStyle.Right;
                }
            }
            else if (item.Equals(this.mMenuBandRightFix))
            {
                band.Fixed = FixedStyle.Right;
            }
            else if (item.Equals(this.mMenuBandUnFix))
            {
                band.Fixed = FixedStyle.None;
            }
            else if (item.Equals(this.mMenuBandsUnFix))
            {
                for (int i = band.View.Bands.VisibleBandCount - 1; i >= 0; i--)
                {
                    if (band.View.Bands[i].Fixed == FixedStyle.Left)
                        band.View.Bands[i].Fixed = FixedStyle.None;
                }

                for (int i = 0; i <= band.View.Bands.VisibleBandCount - 1; i++)
                {
                    if (band.View.Bands[i].Fixed == FixedStyle.Right)
                        band.View.Bands[i].Fixed = FixedStyle.None;
                }
            }
        }
        #endregion

		#region // SaveLayout Event Handler ///////////////////////////////////
		private void SaveLayoutEventHandler(object sender, EventArgs e)
		{
			SaveLayoutToRegistry();
		}
		private void DeleteLayoutEventHandler(object sender, EventArgs e)
		{
			DeleteLayoutToRegistry();
		}		
		public void SaveLayoutToRegistry(bool isMessage = true)
		{
			try
			{
				view.SaveLayoutToRegistry(GetDefaultLayoutPathName());
                if (isMessage)
                {
                    MsgBox.Show("그리드 레이아웃 정보를 저장하였습니다.");
                }
            }
			catch { }
		}

        public void SaveLayoutToRegistryV2(bool isMessage = true)
        {
            try
            {
                view.SaveLayoutToRegistry(GetDefaultLayoutPathNameV2());
                if (isMessage)
                {
                    MsgBox.Show("그리드 레이아웃 정보를 저장하였습니다.");
                }
            }
            catch { }
        }

        public void SaveLayoutToRegistryV2(string sub, bool isMessage = true)
        {
            try
            {
                view.SaveLayoutToRegistry(GetDefaultLayoutPathNameV2(sub));
                if (isMessage)
                {
                    MsgBox.Show("그리드 레이아웃 정보를 저장하였습니다.");
                }
            }
            catch { }
        }

        public void DeleteLayoutToRegistry()
		{
			try
			{
				RegistryKey registryKeyHKCU = Registry.CurrentUser;
				registryKeyHKCU.DeleteSubKeyTree(GetDefaultLayoutPathName());
				MsgBox.Show("저장된 그리드 레이아웃 정보를 삭제하였습니다.\r\n재조회시 반영됩니다.");				
			}
			catch { }
		}
		public void RestoreLayoutToRegistry()
		{
			view.RestoreLayoutFromRegistry(GetDefaultLayoutPathName());
		}
        public void RestoreLayoutToRegistryV2()
        {
            view.RestoreLayoutFromRegistry(GetDefaultLayoutPathNameV2());
        }
        public void SaveLayoutToXml()
		{
			grid.MainView.SaveLayoutToXml(GetLayoutFileName());
		}
		public void RestoreLayoutToXml()
		{
			if (File.Exists(GetLayoutFileName()))
			{
				grid.MainView.RestoreLayoutFromXml(GetLayoutFileName());
			}
		}
		public string GetDefaultLayoutFileName()
		{
			return String.Format("{0}\\Layout_{1}.xml", Application.StartupPath + @"\" + Consts.GridLayoutPath + @"\" + ParentForm.Name, this.Name);
		}
		public string GetDefaultLayoutPathName()
		{
			return Consts.MainPath + @"\" + Consts.GridLayoutPath + @"\" + ParentForm.Name + @"\" + this.Name + @"\" + GlobalVar.selectedPdirCls;
        }

        public string GetDefaultLayoutPathNameV2()
        {
            return Consts.MainPath + @"\" + Consts.GridLayoutPath + @"\" + ParentForm.Name + @"\" + this.Name + @"\" + GlobalVar.selectedPdirCls;
        }
        public string GetDefaultLayoutPathNameV2(string sub)
        {
            return Consts.MainPath + @"\" + Consts.GridLayoutPath + @"\" + ParentForm.Name + @"\" + this.Name + @"\" + GlobalVar.selectedPdirCls + @"\" + sub;
        }
        #endregion

        #region // Copy To Clipboard //////////////////////////////////////////
        private void CopyToClip(object sender, EventArgs e)
        {
            DXMenuItem item = sender as DXMenuItem;
            DevExpress.XtraGrid.Views.Grid.ViewInfo.GridHitInfo hitInfo = item.Tag as DevExpress.XtraGrid.Views.Grid.ViewInfo.GridHitInfo;

            if (item.Equals(this.mMenuCopyCell))
            {
                try
                {
                    object objVal = hitInfo.Column.View.GetRowCellValue(hitInfo.RowHandle, hitInfo.Column);

                    if (objVal.GetType().Equals(Type.GetType("System.Byte[]")))
                    {
                        byte[] bArrayImg = (byte[])objVal;

                        Image img = Image.FromStream(new System.IO.MemoryStream(bArrayImg));
                        System.Windows.Forms.Clipboard.SetImage(img);
                    }
                    else
                        System.Windows.Forms.Clipboard.SetText(hitInfo.Column.View.GetRowCellValue(hitInfo.RowHandle, hitInfo.Column).ToString());
                }
                catch (Exception ex)
                {
                    MsgBox.ErrorShow(ex);
                }
            }
        }
        #endregion

        #region // Excel Export ///////////////////////////////////////////////
        private void ExportExcel(object sender, EventArgs e)
        {
			//DXMenuItem item = sender as DXMenuItem;
			////GridColumn col = item.Tag as GridColumn

			//if (item.Equals(this.mMenuExportExcel))
			//{
			//	try
			//	{
			//		if (this.MainView.DataRowCount == 0)
			//			return;

			//		//string fileName = FileHandler.GetUniqueFileName(FileHandler.GetExportFilePath(), String.Format("{0}.xlsx", grid.FindForm().Text));
			//		//fileName = fileName.Replace("/", "-");
			//		this.ExportToXlsx();
			//	}
			//	catch (Exception ex)
			//	{
			//		throw new Exception((new ErrorHandler()).GetMessage(ex));
			//	}
			//}
        }
        /// <summary>
        /// 엑셀 내보내기
        /// </summary>
        public void ExportToXlsx()
        {
			try
			{
				if (view.RowCount == 0)
				{
					MsgBox.Show("엑셀 내보내기할 데이터가 없습니다.");
					return;
				}

				string fileName = this.ParentForm.Text + "_" + String.Format("{0:yyyyMMdd}", DateTime.Now);

				fileName = fileName
					.Replace(@"\", "")
					.Replace(@"/", "")
					.Replace(@":", "")
					.Replace(@"*", "")
					.Replace(@"?", "")
					.Replace("\"", "")
					.Replace(@"<", "")
					.Replace(@">", "")
					.Replace(@"|", "")
				;

				using (SaveFileDialog savefile = new SaveFileDialog())
				{
					savefile.InitialDirectory = @"C:\";
					savefile.Title = "Save Grid Excel File";
					savefile.DefaultExt = "xlsx";
					savefile.Filter = "xlsx files (*.xlsx)|*.xlsx|xls files (*.xls)|*.xls|All files (*.*)|*.*";
					savefile.FileName = fileName;
					if (savefile.ShowDialog() != DialogResult.OK)
						return;
					fileName = savefile.FileName;
					savefile.Dispose();
				}

				ExportToXlsx(fileName);
			}
			catch (Exception ex)
			{
				MsgBox.ErrorShow(ex);
			}
        }

        public void ExportToXlsx(string fileName)
        {
            if (view.RowCount == 0)
            {
                MsgBox.Show("엑셀 내보내기할 데이터가 없습니다.");
                return;
            }

            try
            {
                string extName = Path.GetExtension(fileName);
                string sheetName = grid.FindForm().Text;

                if (String.IsNullOrEmpty(fileName))
                {
                    using (SaveFileDialog savefile = new SaveFileDialog())
                    {
                        savefile.InitialDirectory = @"C:\";
                        savefile.Title = "Save Grid Excel File";
                        savefile.DefaultExt = "xlsx";
                        savefile.Filter = "xlsx files (*.xlsx)|*.xlsx|xls files (*.xls)|*.xls|All files (*.*)|*.*";
                        if (savefile.ShowDialog() != DialogResult.OK)
                            return;
                        fileName = savefile.FileName;
                        extName = Path.GetExtension(fileName);
                        savefile.Dispose();
                    }
                }

                GridView viewObj = grid.DefaultView as GridView;			

                if (viewObj != null)
                {
					bool allowCellMerge = viewObj.OptionsView.AllowCellMerge;
					if (allowCellMerge)
						viewObj.OptionsView.AllowCellMerge = false;
                    viewObj.OptionsPrint.AutoWidth = false;
                    Dictionary<int, int> list = new Dictionary<int, int>();

                    for (int i = 0; i < viewObj.VisibleColumns.Count; i++)
                    {
                        if (viewObj.VisibleColumns[i].ColumnType == Type.GetType("System.Byte[]"))
                        {
                            list.Add(i, viewObj.VisibleColumns[i].ColumnEdit.BestFitWidth);
                            viewObj.VisibleColumns[i].ColumnEdit.BestFitWidth = 100;
                        }
                    }
                    viewObj.BestFitColumns();

                    if (extName == "xls")
                    {
                        XlsExportOptions xls = new XlsExportOptions()
                        {
                            ExportMode = XlsExportMode.SingleFile,
                            SheetName = sheetName
                        };
                        viewObj.ExportToXls(fileName, xls);
                    }
                    else
                    {
                        XlsxExportOptions xlsx = new XlsxExportOptions()
                        {
                            ExportMode = XlsxExportMode.SingleFile,
                            SheetName = sheetName
                        };
                        viewObj.ExportToXlsx(fileName, xlsx);
                    }

                    for (int i = 0; i < viewObj.VisibleColumns.Count; i++)
                    {
                        if (viewObj.VisibleColumns[i].ColumnType == Type.GetType("System.Byte[]"))
                        {
                            viewObj.VisibleColumns[i].ColumnEdit.BestFitWidth = list[i];
                        }
                    }
					if (allowCellMerge)
						viewObj.OptionsView.AllowCellMerge = true;
                    viewObj.BestFitColumns();

                    if (File.Exists(fileName))
						StartProcess(fileName);

                }
            }
            catch (Exception ex)
            {
				throw (ex);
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
			catch { }
		}
        #endregion
    }
}
