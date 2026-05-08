using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Drawing;

using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;

namespace GMINMES.View.Controls
{
	[ToolboxItem(true)]
    public partial class TreeListLookUpEditEx : TreeListLookUpEdit
    {
		public bool mIsEnable = true;
        #region Constructor
        public TreeListLookUpEditEx()
        {
            InitializeComponent();
            this.EnterMoveNextControl = true;
            Initialize();

				
        }
		
		//public TreeListLookUpEditEx(IContainer container)
		//{
		//	container.Add(this);

		//	InitializeComponent();
		//	Initialize();
		//}
        #endregion

		public void Clear()
		{
			//this.DataSource = null;
		    this.EditValue = null;
		}

		protected override void OnLoaded()
		{
			base.OnLoaded();
			AddDeleteButton();
		}

		private void AddDeleteButton()
		{
			foreach (var item in this.Properties.Buttons.OfType<EditorButton>().ToList().Where(button => button.Kind == ButtonPredefines.Delete))
			{
				this.Properties.Buttons.RemoveAt(item.Index);
			}

			this.Properties.Buttons.Add(new EditorButton() { Kind = ButtonPredefines.Delete });
			this.ButtonClick += LookUpEditEx_ButtonClick;
		}

		void LookUpEditEx_ButtonClick(object sender, ButtonPressedEventArgs e)
		{
			if (e.Button.Kind == ButtonPredefines.Delete)
			{
				this.EditValue = null;
			}
		}

		public void SetEnable(bool bEnable = false, Color? backColor = null)
		{
			mIsEnable = bEnable;
			Properties.AllowFocused = bEnable;
			Properties.ReadOnly = !bEnable;

			if (backColor != null)
			{
				Properties.Appearance.Options.UseBackColor = true;
				Properties.Appearance.BackColor = (Color)backColor;
			}

			if (bEnable == false)
			{
				Properties.Appearance.Options.UseBackColor = false;
				Properties.Appearance.Options.UseForeColor = false;
			}

			if (Properties.Buttons.Count > 0)
			{
				foreach (EditorButton btn in Properties.Buttons)
				{
					btn.Visible = bEnable;
				}
			}
		}
    }
}
