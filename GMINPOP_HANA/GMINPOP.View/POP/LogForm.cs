using GMINPOP.Util;
using GMINPOP.View.Bases;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GMINPOP.View.POP
{
    public partial class LogForm : BasePOPForm
    {
        public LogForm()
        {
            InitializeComponent();
            this.Shown += LogForm_Shown;
            btnClose.Click += BtnClose_Click;
            cboPath.SelectedIndexChanged += CboPath_SelectedIndexChanged;
            choFile.SelectedIndexChanged += ChoFile_SelectedIndexChanged;
            InitControl();
        }

        private void LogForm_Shown(object sender, EventArgs e)
        {
            memLog.Focus();
            memLog.SelectionStart = memLog.Text.Length;
            memLog.ScrollToCaret();
        }

        private void CboPath_SelectedIndexChanged(object sender, EventArgs e)
        {
            List<string> file = Directory.GetFiles(Consts.LogRootPath + cboPath.SelectedItem.GetNullToEmpty()).Select(item => Path.GetFileName(item)).ToList();

            choFile.Items.Clear();
            foreach (var item in file)
            {
                choFile.Items.Add(item);
            }

            if (choFile.Items.Count > 0)
            {
                choFile.SelectedIndex = 0;
            }
            else
            {
                choFile.SelectedItem = null;
            }
        }

        private void ChoFile_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboPath.SelectedItem.GetNullToEmpty() != string.Empty && choFile.SelectedItem.GetNullToEmpty() != string.Empty)
            {
                string filePath = Consts.LogRootPath + cboPath.SelectedItem.GetNullToEmpty() + "//" + choFile.SelectedItem.GetNullToEmpty();

                if (File.Exists(filePath))
                {
                    memLog.Text = File.ReadAllText(filePath);
                    memLog.Focus();
                    memLog.SelectionStart = memLog.Text.Length;
                    memLog.ScrollToCaret();
                }
                else
                {
                    memLog.Text = "";
                }
            }
        }

        private void InitControl()
        {
            List<string> path = Directory.GetDirectories(Consts.LogRootPath).ToList().Select(item => Path.GetFileName(item)).ToList();

            cboPath.Items.Clear();
            foreach (var item in path)
            {
                cboPath.Items.Add(item);
            }

            cboPath.SelectedItem = DateTime.Now.Year.ToString();
            choFile.SelectedItem = DateTime.Now.ToString("yyyy-MM-dd")+"_log.txt";
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
