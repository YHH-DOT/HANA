#region Header
//---------------------------------------------------------------------------
//
// Class Name   : PD710410T10
// Description  : 출고증
// Create By    : 
//
//---------------------------------------------------------------------------
#endregion


using GMINMES.Models;
using GMINMES.Util;
using GMINMES.View.Bases;
using GMINMES.View.Helper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using GMINMES.View;
using DevExpress.XtraReports.UI;
using System.IO;
using DevExpress.XtraPrinting;
using GMINMES.Win.Utils;

namespace GMINMES.View.PD
{
    public partial class PD710410T10 : DevExpress.XtraReports.UI.XtraReport
    {
        public PD710410T10()
        {
            InitializeComponent();
        }

        public PD710410T10(DataTable parameters)
        {
            InitializeComponent();
            DataLoad(parameters);

            this.AfterPrint += PD710410T10_AfterPrint;
            
        }

        private void PD710410T10_AfterPrint(object sender, EventArgs e)
        {
            //Copy
            int orgPageCount = this.Pages.Count;
            for (int i = 0; i < 2; i++)
            {
                using (MemoryStream stream = new MemoryStream())
                {
                    this.PrintingSystem.SaveDocument(stream);
                    stream.Position = 0;

                    PrintingSystemBase ps = new PrintingSystemBase();
                    ps.LoadDocument(stream);

                    this.Pages.AddRange(ps.Pages.Take(orgPageCount));
                }
            }
        }

        /// <summary>
        /// 페이지 A4 및 여백 설정
        /// </summary>
        /// <param name="xRpt"></param>
        public static void PageSetting(DevExpress.XtraReports.UI.XtraReport xRpt)
        {
            xRpt.PaperKind = System.Drawing.Printing.PaperKind.A4;
            xRpt.ReportUnit = DevExpress.XtraReports.UI.ReportUnit.TenthsOfAMillimeter;
            xRpt.Margins.Left = 100;
            xRpt.Margins.Right = 100;
            xRpt.Margins.Top = 150;
            xRpt.Margins.Bottom = 100;
        }

        public void DataLoad(DataTable parameters)
        {
            try
            {
                try
                {
                    List<SendDataV2> list = new List<SendDataV2>();
                    list.Add(new SendDataV2("USP_PD710410L10_T10", parameters));

                    ReturnData rtn = FuncEx.ProcCall(list);

                    if (rtn.success)
                    {
                        DataSet ds = new DataSet();

                        DataTable dtSub1 = rtn.data.GetData(0);
                        DataTable dtMst = dtSub1.DefaultView.ToTable(true, "A1010", "K1010");

                        dtMst.TableName = "MST";
                        dtMst.PrimaryKey = new DataColumn[] { dtMst.Columns["K1010"] };

                        dtSub1.TableName = "SUB1";
                        dtSub1.PrimaryKey = new DataColumn[] { dtSub1.Columns["K1010"], dtSub1.Columns["B1010"] };

                        ds.Tables.Add(dtMst);
                        ds.Tables.Add(dtSub1);

                        ds.Relations.Add("MST_SUB1", ds.Tables["MST"].Columns["K1010"], ds.Tables["SUB1"].Columns["K1010"]);
                        

                        PD710410T10 rac = new PD710410T10();
                        rac.DataSource = ds;
                        rac.xrTableCell4.Text = "▶조회기간 : " + parameters.Rows[0]["V_INVN_DT_ST"].GetNullToEmpty() + " ~ " + parameters.Rows[0]["V_INVN_DT_ED"].GetNullToEmpty();
                        //결재 담당자 서명 추가
                        rac.xrLabel6.Text = GlobalVar.UserName;
                        rac.xrLabel6.TextAlignment = TextAlignment.MiddleCenter;
                        PageSetting(rac);
                        rac.Margins.Left = 50;
                        rac.ShowPreview();
                    }
                }
                catch (Exception ex)
                {
                    MsgBox.ErrorShow(ex);
                }
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex.Message);
            }
        }
    }
}
