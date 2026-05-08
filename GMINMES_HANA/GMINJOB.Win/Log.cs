using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using System.IO;

namespace GMINJOB.Win
{
    public partial class Log : DevExpress.XtraEditors.XtraForm
    {
        public Log()
        {
            InitializeComponent();

            this.Shown += Log_Shown;
            btnClose.Click += BtnClose_Click;
            cboPath.SelectedIndexChanged += CboPath_SelectedIndexChanged;
            choFile.SelectedIndexChanged += ChoFile_SelectedIndexChanged;
            InitControl();

        }

        private void Log_Shown(object sender, EventArgs e)
        {
            memLog.Focus();
            memLog.SelectionStart = memLog.Text.Length;
            memLog.ScrollToCaret();
        }

        private void CboPath_SelectedIndexChanged(object sender, EventArgs e)
        {
            List<string> file = Directory.GetFiles(Application.StartupPath + "\\Log\\" + cboPath.SelectedItem.GetString()).Select(item => Path.GetFileName(item)).ToList();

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
            if (cboPath.SelectedItem.GetString() != string.Empty && choFile.SelectedItem.GetString() != string.Empty)
            {
                string filePath = Application.StartupPath + "\\Log\\" + cboPath.SelectedItem.GetString() + "//" + choFile.SelectedItem.GetString();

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
            List<string> path = Directory.GetDirectories(Application.StartupPath + "\\Log\\").ToList().Select(item => Path.GetFileName(item)).ToList();

            cboPath.Items.Clear();
            foreach (var item in path)
            {
                cboPath.Items.Add(item);
            }

            cboPath.SelectedItem = DateTime.Now.Year.ToString();
            choFile.SelectedItem = DateTime.Now.ToString("yyyy-MM-dd") + "_log.txt";
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}