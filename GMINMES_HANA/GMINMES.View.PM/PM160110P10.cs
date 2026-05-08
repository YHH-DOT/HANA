#region Document Header
/******************************************************************************
 * Class Name	: 인쇄
 * Description	: 보고서 라이브러리
 * Created		: 2017.11.22
 * Author		: 유병남
******************************************************************************/
#endregion

using GMINMES.Models;
using GMINMES.Util;
using GMINMES.View.Bases;
using GMINMES.View.Helper;
using GMINMES.Win.Reports;
using System;
using System.Collections.Generic;
using System.Data;

namespace GMINMES.View.PM
{
    public partial class PM160110P10 : DevExpress.XtraReports.UI.XtraReport
    {


        public PM160110P10()
        {
            InitializeComponent();
        }
        public PM160110P10(DataTable dtParams)
        {
            InitializeComponent();
            DataLoad(dtParams);
        }

        private void DataLoad(DataTable dtParams)
        {
            List<SendDataV2> list = new List<SendDataV2>();

            try
            {
                list.Add(new SendDataV2("USP_PM160110P10_R10", dtParams
                    .DataTableColumnInputData("R_CRUD", "R10")
                    ));

                ReturnData rtn = ReportLib.ProcCall(list);

                if (rtn.success)
                {
                    if (rtn.data.GetData(0) == null || rtn.data.GetData(0).Rows.Count < 1)
                    {
                        throw new Exception("검색조건에 해당하는 자재출고요청이 없습니다.");
                    }
                    else
                    {
                        DataSet ds = new DataSet();
                        ds.Tables.Add(rtn.data.GetData(0));

                        this.DataSource = ds;
                    }
                }
                this.ShowPreview();
            }
            catch (Exception ex)
            {

                MsgBox.ErrorShow(ex.Message);
            }
        }

    }
}
