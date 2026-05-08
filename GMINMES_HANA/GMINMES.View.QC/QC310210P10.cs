#region Header
//---------------------------------------------------------------------------
//
// Class Name   : QC310210P10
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
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace GMINMES.View.QC
{
    public partial class QC310210P10 : DevExpress.XtraReports.UI.XtraReport
    {
        public QC310210P10()
        {
            InitializeComponent();
            try
            {
                this.ShowPreview();
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex.Message);
            }
        }
    }
}
