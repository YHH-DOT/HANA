using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraEditors;

namespace GMINPOP.View.Controls
{
	[ToolboxItem(true)]
    public partial class PanelControlEx : PanelControl
    {
        public PanelControlEx()
        {
            InitializeComponent();

             Margin = new Padding(0,0,0,0);
            Padding = new Padding(0,0,0,0);
        }

		//public ButtonEx(IContainer container)
		//{
		//	container.Add(this);

		//	InitializeComponent();
		//}
    }
}
