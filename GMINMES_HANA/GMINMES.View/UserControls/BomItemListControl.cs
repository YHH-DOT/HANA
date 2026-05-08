using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using GMINMES.Models;
using GMINMES.Util;
using GMINMES.View.Bases;
using GMINMES.Win.Comm.HttpClients;
using DevExpress.Utils.Controls;

namespace GMINMES.View.UserControls
{
    public partial class BomItemListControl : UserControl
    {
        public Action<DataParam> RowClicked;
        public GridControls.GridEx mainGrid;

        public int mFocusedRow = -1;

        public BomItemListControl()
        {
            InitializeComponent();

            this.mainGrid = this.gridItem;

            gridItem.RowClick += GridItem_RowClick;
        }

        public void GridItem_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            if (e.RowHandle < 0)
                return;

            this.mFocusedRow = e.RowHandle;

            if (RowClicked != null)
            {
                DataParam data = new DataParam();
                data.Add("ITEM_CD", gridItem.GetValue(mFocusedRow, "ITEM_CD"));
                data.Add("ITEM_RV", gridItem.GetValue(mFocusedRow, "ITEM_RV"));
                data.Add("BOM_RV", gridItem.GetValue(mFocusedRow, "BOM_RV"));
                RowClicked(data);
            }
        }
                
        public void Init()
        {
            #region InitGrid
            gridItem.AddColumn("BOM", "BOM",false);
            gridItem.AddColumn("ITEM_CD", "제품코드");
            gridItem.AddColumn("ITEM_NM", "제품명");
            gridItem.AddColumn("ITEM_RV", "제품리비전", false);
            gridItem.AddColumn("ITEM_SIZE", "제품규격", false);
            gridItem.AddColumn("BOM_CD", "BOM코드",false);
            gridItem.AddColumn("BOM_RV", "BOM리비전", false);

            this.gridItem.EmptyDataTableBinding(true);
            this.gridItem.BestFitColumns();
            #endregion
        }

        public bool DataLoad(object param)
        {
            if (param == null) return false;

            try
            {
                DataParam data = new DataParam();
                data.Add("ITEM_CD", (param as DataParam)["ITEM_CD"]);

                DataTable dtParams = (param as DataParam).GetDictionaryToDataTable()
                                    .DataTableColumnInputData("R_CRUD", "R10").SetParaRename();

                List<SendDataV2> list = new List<SendDataV2>();

                list.Add(new SendDataV2("USP_BOM_ITEM_LIST", dtParams));

                ReturnData rtn = ProcCall(list);

                if (!rtn.success) return false;

                gridItem.DataSource = rtn.data.GetData(0);

                gridItem.FocusedRowHandle = mFocusedRow;

                return true;
            }
            catch
            {
                return false;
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
    }
}
