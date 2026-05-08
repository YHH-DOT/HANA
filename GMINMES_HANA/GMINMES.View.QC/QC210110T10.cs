using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;
using GMINMES.Models;
using GMINMES.Util;
using System.Collections.Generic;
using GMINMES.View.Bases;
using GMINMES.View.Helper;
using GMINMES.Win.Comm.HttpClients;
using System.Data;
using System.Linq;

namespace GMINMES.View.QC
{
    public partial class QC210110T10 : DevExpress.XtraReports.UI.XtraReport
    {
        public QC210110T10()
        {
            InitializeComponent();
        }

        public QC210110T10(DataParam param)
        {
            InitializeComponent();
            DataLoad(param);
        }

        public void DataLoad(DataParam param)
        {
            try
            {
                DataTable dt = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, param.GetValue("Bad_Code").ToString(), param.GetValue("CORP_CD").ToString());

                if (dt.Rows.Count > 0)
                {
                    DataSet ds = new DataSet();
                    ds.Tables.Add(dt);

                    QC210110T10 rac = new QC210110T10();

                    rac.DataSource = ds;
                    rac.ShowPreview();
                }
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex.Message);
            }
        }
    }
}
