using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GMINJOB.Win
{
    static class Program
    {
        /// <summary>
        /// 해당 응용 프로그램의 주 진입점입니다.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            //Application.Run(new Main());
            Application.ApplicationExit += new EventHandler(Application_ApplicationExit);
            Application.Run(new Main());
        }

        private static void Application_ApplicationExit(object sender, EventArgs e)
        {
            Environment.Exit(Environment.ExitCode);
        }
    }
}
