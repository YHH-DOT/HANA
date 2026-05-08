#region Header
//---------------------------------------------------------------------------
//
// Class Name   : EM110110P10
// Description  : 수주, 수불, 매입, 매출 통합
// Create By    : 2020-10-05 PMJ
//
//---------------------------------------------------------------------------
#endregion

using DevExpress.XtraReports.UI;
using GMINMES.Models;
using GMINMES.Util;
using GMINMES.View.Bases;
using GMINMES.View.Helper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace GMINMES.Win.Reports
{
    public partial class EM110110P10 : DevExpress.XtraReports.UI.XtraReport
    {
        public EM110110P10()
        {
            
            InitializeComponent();
        }

        public EM110110P10(DataParam param)
        {
            InitializeComponent();
            DataLoad(param);
        }

        private void DataLoad(DataParam param)
        {
            try
            {

                List<SendDataV2> list = new List<SendDataV2>();

                list.Add(new SendDataV2("USP_EM110110P10_R10", param.GetDictionaryToDataTable())); // L10에서 입력한 키,값들을 삽입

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
