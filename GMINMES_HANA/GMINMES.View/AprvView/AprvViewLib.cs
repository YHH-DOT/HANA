using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GMINMES.View
{
	public static class AprvViewLib
	{
		public static void ShowAprvView(object aprvNo)
		{
			AprvViewForm form = new AprvViewForm();
			form.ParamData = aprvNo;
			form.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			form.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
			form.Show();
		}
	}
}
