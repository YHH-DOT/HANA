using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using System.Data;
using GMINMES.Models;
using System.Collections.Generic;
using GMINMES.Util;
using GMINMES.View.Bases;
using GMINMES.Win.Reports;
using GMINMES.View.Helper;
using System.Linq;

namespace GMINMES.View.PD
{
    public partial class PD210110T20 : DevExpress.XtraReports.UI.XtraReport
    {
        public PD210110T20()
        {
            InitializeComponent();
        }

        public PD210110T20(DataTable dt)
        {
            InitializeComponent();
            DataLoad(dt);
        }

        private void DataLoad(DataTable dt)
        {
            List<SendDataV2> list = new List<SendDataV2>();

            try
            {
                list.Add(new SendDataV2("USP_PD210110T20_R10", dt
                    .DataTableColumnInputData("R_CRUD", "R10")
                    ));

                ReturnData rtn = ReportLib.ProcCall(list);

                if(rtn.success)
                {
                    if (rtn.data.GetData(0) == null || rtn.data.GetData(0).Rows.Count < 1)
                    {
                        throw new Exception("검색조건에 해당하는 출고지시서가 없습니다.");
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
