#region Header
//---------------------------------------------------------------------------
//
// Class Name   : CD130110P10
// Description  : 수주, 수불, 매입, 매출 통합
// Create By    : 2017-12-26    강상규
//
//---------------------------------------------------------------------------
#endregion

using DevExpress.XtraReports.UI;
using GMINMES.Models;
using GMINMES.Util;
using GMINMES.View.Bases;
using GMINMES.View.Helper;
using GMINMES.Win.Reports;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace GMINMES.View.CD
{
    public partial class CD130110P10 : DevExpress.XtraReports.UI.XtraReport
    {
        public CD130110P10()
        {
            InitializeComponent();
        }

        public CD130110P10(DataParam param,DataTable dtparams)
        {
            InitializeComponent();
            DataLoad(param,dtparams);
        }

        private void DataLoad(DataParam param,DataTable dtparams)
        {
            try
            {
                List<SendDataV2> list = new List<SendDataV2>();

                list.Add(new SendDataV2("USP_CD130110L10_R20", dtparams
                                    ));

                ReturnData rtn = ReportLib.ProcCall(list);

                if (rtn.success)
                {                    

                    DataSet ds = new DataSet();

                    ds.Tables.Add(rtn.data.GetData(0));                                    

                    this.DataSource = ds;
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
