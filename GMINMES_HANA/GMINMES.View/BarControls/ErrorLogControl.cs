using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Threading;
using System.Windows.Forms;
using System.ComponentModel;
using DevExpress.XtraEditors;
using GMINMES.Util.Handler;

namespace GMINMES.View.BarControls
{
	[ToolboxItem(false)]
    public partial class ErrorLogControl : XtraUserControl
    {
        //System.Threading.Timer threadTimer;

        public ErrorLogControl()
        {
            InitializeComponent();

            btnRefresh.Click += btnRefresh_Click;
            btnSend.Click += btnSend_Click;
            chkTimer.CheckedChanged += chkTimer_CheckedChanged;
        }

        void chkTimer_CheckedChanged(object sender, EventArgs e)
        {
            //if (chkTimer.Checked == true)
            //    threadTimer.Dispose();
            //else
            //    TimerStart();
        }

        void btnSend_Click(object sender, EventArgs e)
        {
            DataSend();
        }

        void btnRefresh_Click(object sender, EventArgs e)
        {
            DataLoad(null);
        }

        protected override void OnLoad(EventArgs e)
        {
            datFindDate.EditValue = DateTime.Now;
            InitGrid();
            TimerStart();
        }

        private void TimerStart()
        {
            //TimerCallback callback = new TimerCallback(DataLoad);            
            //threadTimer = new System.Threading.Timer(callback, false, 0, 10000);            
        }

        private void InitGrid()
        {
            gridEx.AddColumn("NO", "No");
            gridEx.AddColumn("DESCRIPTION", "Description");
        }

        void DataLoad(object state)
        {
            const string path = @"C:\GMINMES\log\";
            string fileName = String.Empty;

            if (DateHandler.DateTimeToString10(Convert.ToDateTime(datFindDate.EditValue), null) == DateHandler.DateTimeToString10(DateTime.Now, null))
                fileName = path + "logfile.log";
            else
                fileName = String.Format("{0}logfile_{1}", path, DateHandler.DateTimeToString8(Convert.ToDateTime(datFindDate.EditValue)));

            this.Invoke(new MethodInvoker(delegate()
            {
                DataTable dt = FileHandler.ReadFile(fileName);
                if (dt != null)
                {
                    gridEx.DataSource = null;
                    gridEx.DataSource = dt;
                    gridEx.BestFitColumns();
                }
            }));
        }

        void DataSend()
        {

        }
    }
}
