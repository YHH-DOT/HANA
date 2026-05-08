using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.Utils;
using GMINMES.Models;
using GMINMES.Util;
using GMINMES.Win.Utils;
using GMINMES.View.Bases;
using GMINMES.Win.Comm.HttpClients;
using GMINMES.View.Helper;

namespace GMINMES.View.UserControls
{
    public partial class BomMakeControl : XtraUserControl
    {
        public BomMakeControl()
        {
            InitializeComponent();
        }

        public void Init()
        {
            #region InitControl
            //제품구분
            lupItemmCls.SetDefault();
            lupItemmCls.SetNullText("선택");
            lupItemmCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1010", GlobalVar.CorpCd);
            if (lupItemmCls.RowCount > 0) lupItemmCls.SelectedIndex = 0;
            #endregion

            #region InitGrid

            #region 자재리스트
            this.mList.Init();
            mList.MainView.OptionsFind.AllowFindPanel = true;
            mList.MainView.OptionsFind.AlwaysVisible = true;

            mList.AddColumn("ITEM_CD", "품목코드", HorzAlignment.Center);
            mList.AddColumn("ITEM_NM", "품목명");
            mList.AddColumn("ITEM_RV", "리비전");
            mList.AddColumn("ITEM_SIZE", "규격",false);
            mList.AddColumn("ITEMM_CLS", "품목구분", false);
            mList.AddColumn("ITEMM_CLS_NM", "품목구분명");

            mList.BestFitColumns();
            #endregion

            #region BOM리스트
            bomList.MainGrid.Initialize();

            bomList.ButtonDeselectAllEnabled = false;
            bomList.ButtonDeselectAllVisible = false;
            bomList.ButtonSaveVisible = false;
            bomList.ButtonSelectAllVisible = false;
            bomList.ButtonExportVisible = false;
            bomList.ButtonNewVisible = false;
            #endregion

            #endregion
        }

        public bool DataLoad(object param)
        {
            if (param == null) return false;

            try
            {
                return true;
            }
            catch (Exception)
            {

                return false;
            }
        }

        public void btnPartSearh_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dtParams = FuncEx.lcGroupToDataTable(lcGroupSearch)
                                    .DataTableColumnInputData("R_CRUD", "R01")
                                    .DataTableColumnInputData("R_CORP_CD", GlobalVar.CorpCd)
                                    .DataTableColumnInputData("V_THIS_ITEM_CD", txtItemCd.Text)
                                    .DataTableColumnInputData("V_ITEMM_CLS", lupItemmCls.EditValue);

                List<SendDataV2> list = new List<SendDataV2>();

                list.Add(new SendDataV2("USP_BOM_MAKE", dtParams));

                ReturnData rtn = ProcCall(list);

                if (rtn.success)
                {
                    mList.DataSource = rtn.data.GetData(0);

                    mList.BestFitColumns();
                }
                else
                {
                    MsgBox.ErrorShow(rtn.errorMessage);
                }
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }

        public ReturnData ProcCall(List<SendDataV2> para)
        {
            using (ReturnData returnData = new ReturnData())
            {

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
                }

                if (!returnData.success && returnData.errorMessages != null && returnData.errorMessages.Count > 0)
                {
                    returnData.errorMessage = string.Join(Environment.NewLine, returnData.errorMessages);
                }

                return returnData;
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

        public void PerformClick()
        {
            this.btnPartSearh.PerformClick();
        }
    }
}
