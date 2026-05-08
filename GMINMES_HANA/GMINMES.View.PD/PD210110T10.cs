#region Header
//---------------------------------------------------------------------------
//
// Class Name   : PD210110T10
// Description  : 출고요청 출력물
// Create By    : 
//
//---------------------------------------------------------------------------
#endregion


using GMINMES.Models;
using GMINMES.Util;
using GMINMES.View.Bases;
using GMINMES.View.Helper;
using GMINMES.Win.Reports;
using System;
using System.Collections.Generic;
using System.Data;

namespace GMINMES.View.PD
{
    public partial class PD210110T10 : DevExpress.XtraReports.UI.XtraReport
    {
        public PD210110T10()
        {
            InitializeComponent();
        }

        public PD210110T10(DataParam parameters)
        {
            InitializeComponent();
            DataLoad(parameters);
        }
        public void DataLoad(DataParam parameters)
        {
            try
            {
                List<SendDataV2> list = new List<SendDataV2>();

                list.Add(new SendDataV2("USP_CM110110P10_R10", parameters.GetDictionaryToDataTable()
                    .DataTableColumnInputData("R_CRUD", "R50")
                ));
                ReturnData rtn = ReportLib.ProcCall(list);

                if (rtn.success)
                {
                    if (rtn.data.GetData(0) == null || rtn.data.GetData(0).Rows.Count < 1)
                    {
                        throw new Exception("완료처리된 출고지시입니다.");
                        //sp 에서 완료처리가 안된 데이터만 넘어오기 때문에 완료처리가 된 출고지시는 넘어오지 않기 때문
                    }
                    else
                    {
                        DataTable dt = rtn.data.GetData(0);

                        DataSet ds = new DataSet();

                        ds.Tables.Add(dt);

                        ds.Tables[0].TableName = "MST";

                        this.DataSource = ds;

                        ReportLib.PageSetting(this);

                        this.ShowPreview(dt.Rows[0]["A1080"].GetNullToEmpty(), dt.Rows[0]["A1070"].GetNullToEmpty(), dt.Rows[0]["A1090"].GetNullToEmpty(), FuncEx.FileMiddlePath.OutRequest, "20", dt.Rows[0]["K1010"].GetNullToEmpty());
                    }
                }
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex.Message);
            }
        }
    }
}
