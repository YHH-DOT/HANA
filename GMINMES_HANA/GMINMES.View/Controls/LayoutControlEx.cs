
using System;
using System.Collections.Generic;
using System.ComponentModel;
using DevExpress.XtraLayout;
using GMINMES.Win.Utils;

namespace GMINMES.View.Controls
{
	[ToolboxItem(true)]
	public partial class LayoutControlEx : LayoutControl
	{
		public LayoutControlEx()
		{
			InitializeComponent();
			Init();
		}

	    protected override void OnCreateControl()
	    {
	        base.OnCreateControl();

            this.RegisterUserCustomizationForm(typeof(CustomizationFormEx));

            if (GlobalVar.LoginId!= null && GlobalVar.LoginId.ToUpper() == "SYSTEM")
            {
                this.AllowCustomization = true;
            }
            else
            {
                this.AllowCustomization = false;
            }

        }

	    //public LayoutControlEx(IContainer container)
	    //{
	    //	container.Add(this);

	    //	InitializeComponent();
	    //	Init();
	    //}

	    public void Init()
	    {
	        //this.AllowCustomizationMenu = true;
	        //this.AllowCustomization = true;
	    }
    }
}
