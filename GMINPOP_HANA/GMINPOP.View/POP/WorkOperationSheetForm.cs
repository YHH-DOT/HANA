using DevExpress.XtraLayout;
using GMINPOP.View.Bases;
using GMINPOP.View.Controls;
using GMINPOP.Win.Utils;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using GMINPOP.Util;
using System.Dynamic;
using GMINPOP.Models;
using GMINPOP.View.Interfaces;
using DevExpress.Utils;
using GMINPOP.View.GridControls;
using DevExpress.XtraEditors;
using GMINPOP.View.Helper;

namespace GMINPOP.View.POP
{
    public partial class WorkOperationSheetForm : BasePOPForm, IBaseForm
    {
        DataTable dtScan = new DataTable();
        public string PopupMessage
        {
            set
            {
                //lblScan.Text = value;
            }
        }
        public WorkOperationSheetForm()
        {
            InitializeComponent();
           

        }
        
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        protected override void InitGrid()
        {
            base.InitGrid();

           

            IsGridLoad = true;
        }
        protected override void InitControls()
        {
            base.InitControls();
        }


        protected override void DataInit()
        {
            base.DataInit();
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
                data.Add("ITEM_CD", GlobalVar.popItemCd);
                data.Add("ITEM_RV", GlobalVar.popItemRv);
                if(GlobalVar.popItemCd.GetNullToEmpty() == "")
                {
                    MsgBox.Show("작업지시서를 선택하세요.");
                    this.Close();
                }
                else
                {
                    DataTable dtParams = (data as DataParam).GetDictionaryToDataTable().SetParaRename();

                    dynamic sendValue = new ExpandoObject();
                    sendValue.USP_PD110110E10_A10 = dtParams;
                    sendValue.USP_PD110110E20_A10 = dtParams;

                    req.ProcParam.sendValue = sendValue;


                    res = ServerProcRequest(req);

                    DataTable dtImage = res.GetData(1);
                    DataTable dtImageDrw = res.GetData(3);
                    if ((dtImage.Rows.Count.GetNullToZero() == 0) && (dtImageDrw.Rows.Count.GetNullToZero() == 0))
                    {
                        MsgBox.Show("등록된 데이터가 없습니다.");
                        this.Close();
                        return;
                    }
                    else
                    {
                        dtImage.Columns.Add("IMG_DAT", typeof(Image));
                        dtImageDrw.Columns.Add("IMG_DAT", typeof(Image));

                        foreach (DataRow row in dtImage.Rows)
                        {
                            row["IMG_DAT"] = FuncEx.StringToImage(row["IMG_BIN"].GetNullToEmpty());
                            TileItem item = new TileItem() { BackgroundImage = FuncEx.StringToImage(row["IMG_BIN"].GetNullToEmpty()), BackgroundImageScaleMode = TileItemImageScaleMode.Squeeze, BackgroundImageAlignment = TileItemContentAlignment.MiddleCenter };
                            if (row["IMG_CLS"].GetNullToZero() == 20)
                            {
                                SetImage(dtImage.Rows[0]["IMG_DAT"] as Image);
                                g.Items.Add(item);
                            }
                            //else if (row["IMG_CLS"].GetNullToZero() == 20)
                            //{
                            //    g1.Items.Add(item);
                            //}

                        }

                        foreach (DataRow row in dtImageDrw.Rows)
                        {
                            row["IMG_DAT"] = FuncEx.StringToImage(row["IMG_BIN"].GetNullToEmpty());
                            TileItem item = new TileItem() { BackgroundImage = FuncEx.StringToImage(row["IMG_BIN"].GetNullToEmpty()), BackgroundImageScaleMode = TileItemImageScaleMode.Squeeze, BackgroundImageAlignment = TileItemContentAlignment.MiddleCenter };
                            if (row["ASS_CLS"].GetNullToZero() != 30)
                            {
                                g1.Items.Add(item);
                            }
                            //else if (row["ASS_CLS"].GetNullToZero() == 20)
                            //{
                            //    g1.Items.Add(item);
                            //}

                        }

                        //도면
                        tcImgDatList.Groups.Add(g1);
                        //작업표준서
                        tcImgDatList1.Groups.Add(g);

                        if (dtImage.Rows.Count <= 0 && dtImageDrw.Rows.Count > 0)
                        {
                            SetImage(dtImageDrw.Rows[0]["IMG_DAT"] as Image);
                        }
                        //{
                        //    SetImage(dtImage.Rows[0]["IMG_DAT"] as Image);
                        //}
                        //else
                        //{
                        //    SetImage(dtImageDrw.Rows[0]["IMG_DAT"] as Image);
                        //}
                    }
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
                GlobalVar.popItemCd = "";
                GlobalVar.popItemRv = "";
                CloseWait();
            }
        }

        protected void SetImage(Image img)
        {
            if (img.Width > img.Height)
                img.RotateFlip(RotateFlipType.Rotate270FlipNone);
            //pteImgDat.Image.RotateFlip(RotateFlipType.Rotate270FlipNone);
            pteImgDat.Image = img;
            
            pteImgDat.Refresh();
        }

        private void OnTileControlItemClick(object sender, TileItemEventArgs e)
        {
            SetImage(e.Item.BackgroundImage);
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            
          
        }

        public void Port1Rcv(string data)
        {
            Scan(data);
        }

        private void Scan(string data)
        {

            

        }

        public void Port2Rcv(string data)
        {
            Scan(data);
        }

        public void Port3Rcv(string data)
        {

        }

        private void tcImgDatList_Click(object sender, EventArgs e)
        {

        }
    }
}
