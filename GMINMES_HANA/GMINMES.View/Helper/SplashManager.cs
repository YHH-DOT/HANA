
#region // Using //////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using DevExpress.XtraWaitForm;

using GMINMES.View.Helper;

#endregion

namespace GMINMES.View
{
	public static class SplashManager
	{
		#region // Wait Window ////////////////////////////////////////////////
		public static bool IsWaitShow { get; set; }
		public static void WaitShow(string msg = null, string caption = null)
		{
			if (Application.OpenForms["WaitWindow"] == null)
			{
				WaitWindow window = new WaitWindow();
				window.Name = "WaitWindow";
				if (String.IsNullOrEmpty(msg))
					msg = "Loading data...";

				if (String.IsNullOrEmpty(caption))
					caption = "Please wait...";

				window.SetCaption(caption);
				window.SetDescription(msg);
				window.StartPosition = FormStartPosition.CenterScreen;
				window.TopMost = true;
				window.Show();
			}
			else
			{
				if (!String.IsNullOrEmpty(msg))
					((WaitWindow)Application.OpenForms["WaitWindow"]).SetDescription(msg);
				if (!String.IsNullOrEmpty(caption))
					((WaitWindow)Application.OpenForms["WaitWindow"]).SetCaption(caption);
				((WaitWindow)Application.OpenForms["WaitWindow"]).Activate();
			}
			IsWaitShow = true;
			Application.DoEvents();
		}
		public static void WaitClose()
		{
			if (Application.OpenForms["WaitWindow"] != null)
			{
				((WaitWindow)Application.OpenForms["WaitWindow"]).Close();
				IsWaitShow = false;
			}
		}
		#endregion

		#region // Splash Window //////////////////////////////////////////////
		public static bool IsSplashShow { get; set; }
		public static void SplashShow(string msg = null, string caption = null)
		{
			if (Application.OpenForms["SplashForm"] == null)
			{
				WaitWindow window = new WaitWindow();
				window.Name = "SplashForm";
				if (String.IsNullOrEmpty(msg))
					msg = "Loading data...";

				if (String.IsNullOrEmpty(caption))
					caption = "Please wait...";

				window.SetCaption(caption);
				window.SetDescription(msg);
				window.StartPosition = FormStartPosition.CenterScreen;
				window.TopMost = true;
				window.Show();
			}
			else
			{
				if (!String.IsNullOrEmpty(msg))
					((WaitWindow)Application.OpenForms["SplashForm"]).SetDescription(msg);
				if (!String.IsNullOrEmpty(caption))
					((WaitWindow)Application.OpenForms["SplashForm"]).SetCaption(caption);
				((WaitWindow)Application.OpenForms["SplashForm"]).Activate();
			}
			IsWaitShow = true;
		}
		public static void SplashClose()
		{
			if (Application.OpenForms["SplashForm"] != null)
			{
				((WaitWindow)Application.OpenForms["SplashForm"]).Close();
				IsWaitShow = false;
			}
		}
		#endregion

		#region // Progress Window ////////////////////////////////////////////
		public static bool IsProgressShow { get; set; }
		public static void ProgressShow(int? value = null, int? maxValue = null, string msg = null, string caption = null, Image image = null)
		{
			if (Application.OpenForms["ProgressForm"] == null)
			{
				ProgressForm form = new ProgressForm();
				form.Name = "ProgressForm";

				if (String.IsNullOrEmpty(msg))
					msg = "데이터를 처리하는 중입니다...";
				if (String.IsNullOrEmpty(caption))
					caption = "Please wait...";

			    if (image != null)
			    {
			        form.SetImage(image);

                }
                form.SetCaption(caption);
				form.SetMessage(msg);
				form.MaxValue = (maxValue ?? 100);
				form.Value = (value ?? 1);
				form.StartPosition = FormStartPosition.CenterScreen;
				form.TopMost = true;
				form.Show();
			}
			else
			{
				Application.DoEvents();
				if (!String.IsNullOrEmpty(msg))
					((ProgressForm)Application.OpenForms["ProgressForm"]).SetMessage(msg);
				if (!String.IsNullOrEmpty(caption))
					((ProgressForm)Application.OpenForms["ProgressForm"]).SetCaption(caption);
				if (maxValue != null)
					((ProgressForm)Application.OpenForms["ProgressForm"]).MaxValue = (maxValue ?? 100);
				if (value != null)
					((ProgressForm)Application.OpenForms["ProgressForm"]).Value = (value ?? 1);
				((ProgressForm)Application.OpenForms["ProgressForm"]).Activate();
			}
			IsProgressShow = true;
		}
		public static void ProgressClose()
		{
			if (Application.OpenForms["ProgressForm"] != null)
			{
				((ProgressForm)Application.OpenForms["ProgressForm"]).Close();
				IsProgressShow = false;
			}
		}
		#endregion
	}
}
