using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DevExpress.XtraEditors;

namespace GMINPOP.View.Controls
{
	[ToolboxItem(true)]
    public partial class CheckedComboBoxEditEx : CheckedComboBoxEdit
    {
        public CheckedComboBoxEditEx()
        {
            InitializeComponent();
        }

		//public CheckedComboBoxEditEx(IContainer container)
		//{
		//	container.Add(this);

		//	InitializeComponent();
		//}

		public void SetDisable()
		{
			Properties.AllowFocused = false;
			Properties.ReadOnly = true;
		}
    }
}
