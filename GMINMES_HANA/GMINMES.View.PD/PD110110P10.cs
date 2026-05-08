#region Header
//---------------------------------------------------------------------------
//
// Class Name   : PD110110P10
// Description  : QPoint, 작업표준서 이미지 팝업
// Create By    : 2017.08.10 정동식
//
//---------------------------------------------------------------------------
#endregion

using System;
using System.Collections.Generic;
using System.Linq;
using DevExpress.Utils;
using DevExpress.XtraEditors.Repository;

using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;

using GMINMES.Models;
using GMINMES.Win.Comm.HttpClients;
using GMINMES.View.Enums;
using GMINMES.View.Bases;
using GMINMES.View.Helper;
using GMINMES.Util;
using GMINMES.Win.Utils;
using System.Dynamic;
using DevExpress.XtraEditors.Controls;
using DevExpress.Data;
using GMINMES.View.Handler;
using GMINMES.Util.Resources;
using DevExpress.XtraCharts.Designer.Native;
using System.IO;
using System.Drawing.Imaging;
using DevExpress.XtraBars.Ribbon;

namespace GMINMES.View.PD
{
    public partial class PD110110P10 : BaseForm
    {

        #region Constructor
        public PD110110P10()
        {
            InitializeComponent();

            this.Shown += PD110110P10_Shown;
            
        }

        private void PD110110P10_Shown(object sender, EventArgs e)
        {
            this.Text = "작업표준서/Qpoint 이미지 보기";
        }
        #endregion

        #region // 컨트롤셋팅 //
        protected override void InitButtons()
        {
            SetToolbarButtons(new Models.ToolbarButtons()
            {
                Save = false,
                SaveAndClose = false,
                SaveAndNew = false,
                Cancel = false,
                Delete = false,
                Confirm = false,
                Next = false,
                Previous = false,
                Download = false,
                Export = false,
                Print = false,
                Preview = false,
                New = false,
                Copy = false,
                Validate = false,
                Refresh = false
        });
        }

        protected override void InitCombo()
        {
            try
            {
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }

        protected override void InitControls()
        {
            try
            {
                
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
            
        }
        protected override void DataInit()
        {
            
        }
        protected override void InitGrid()
        {
            try
            {

            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion

     
        #region // 폼로딩핸들링 //
        protected override void ShowEdit(object data)
        {
          
        }
        #endregion

        #region // 데이터핸들링 //
        protected override void DataLoad(object param)
        {
            ShowWait();

            DataRequest req = null;
            DataResult res = null;

            try
            {
                req = new DataRequest();
                TileGroup g = new TileGroup();
                TileGroup g1 = new TileGroup();

                DataParam data = new DataParam();
                data.Add("CORP_CD", GlobalVar.CorpCd);
                data.Add("R_CRUD", "R10");
                data.Add("ITEM_CD", (ParamData as DataParam)["ITEM_CD"]);
                data.Add("ITEM_RV", (ParamData as DataParam)["ITEM_RV"]);

                DataTable dtParams = (data as DataParam).GetDictionaryToDataTable().SetParaRename();

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PD110110E10_A10 = dtParams;

                req.ProcParam.sendValue = sendValue;


                res = ServerProcRequest(req);

                DataTable dtImage = res.GetData(1);
                if(dtImage.Rows.Count.GetNullToZero() == 0)
                {
                    MsgBox.Show("등록된 데이터가 없습니다.");
                    this.Close();
                    return;
                }
                else
                {
                    dtImage.Columns.Add("IMG_DAT", typeof(Image));

                    foreach (DataRow row in dtImage.Rows)
                    {
                        row["IMG_DAT"] = FuncEx.StringToImage(row["IMG_BIN"].GetNullToEmpty());
                        TileItem item = new TileItem() { BackgroundImage = FuncEx.StringToImage(row["IMG_BIN"].GetNullToEmpty()), BackgroundImageScaleMode = TileItemImageScaleMode.Squeeze, BackgroundImageAlignment = TileItemContentAlignment.MiddleCenter };
                        if (row["IMG_CLS"].GetNullToZero() == 30)
                        {
                            g.Items.Add(item);
                        }
                        else if (row["IMG_CLS"].GetNullToZero() == 20)
                        {
                            g1.Items.Add(item);
                        }

                    }

                    tcImgDatList.Groups.Add(g);
                    tcImgDatList2.Groups.Add(g1);
                    SetImage(dtImage.Rows[0]["IMG_DAT"] as Image);
                }
                

            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
            finally
            {
                if (req != null) { req.Dispose(); req = null; }
                if (res != null) { res.Dispose(); res = null; }
                CloseWait();
            }
        }

        #endregion

        protected void SetImage(Image img)
        {
            pteImgDat.Image = img;
        }

        private void OnTileControlItemClick(object sender, TileItemEventArgs e)
        {
            SetImage(e.Item.BackgroundImage);
        }
    }
}