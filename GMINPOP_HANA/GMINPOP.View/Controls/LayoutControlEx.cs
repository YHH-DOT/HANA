
using System;
using System.Collections.Generic;
using System.ComponentModel;
using DevExpress.XtraLayout;

namespace GMINPOP.View.Controls
{
	[ToolboxItem(true)]
	public partial class LayoutControlEx : LayoutControl
	{
		public LayoutControlEx()
		{
			InitializeComponent();
			Init();
		}

		//public LayoutControlEx(IContainer container)
		//{
		//	container.Add(this);

		//	InitializeComponent();
		//	Init();
		//}

		public void Init()
		{
			this.AllowCustomizationMenu = false;
		}
	}
}
