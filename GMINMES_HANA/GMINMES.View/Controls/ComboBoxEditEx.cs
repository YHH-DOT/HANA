using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DevExpress.XtraEditors;
using System.Data;
using System.Windows.Forms;

namespace GMINMES.View.Controls
{
    [ToolboxItem(true)]
    [ProvideProperty("DisplayMember", typeof(Control))]
    [ProvideProperty("ValueMember", typeof(Control))]
    [ProvideProperty("DataSource", typeof(Control))]
    public partial class ComboBoxEditEx : ComboBoxEdit
    {
        #region User Defined Variables
        private string valueMember;
        private string displayMember;
        #endregion

        public ComboBoxEditEx()
        {
            InitializeComponent();
            this.EnterMoveNextControl = true;
            Initialize();
        }

		//public ComboBoxEditEx(IContainer container)
		//{
		//	container.Add(this);

		//	InitializeComponent();
		//	Initialize();
		//}

        private void Initialize()
        {
            this.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.False;
            this.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
        }

        [Category("Data")]
        [Description("Indicate the property to display for the items in this control.")]
        public string DisplayMember
        {
            get { return this.displayMember; }
            set { this.displayMember = value; }
        }

        [Category("Data")]
        [Description("Indicates the property to use as the actual value for the items in the control.")]
        public string ValueMember
        {
            get { return this.valueMember; }
            set { this.valueMember = value; }
        }

        [Category("Data")]
        [Description("Indicates the list that this control will use to get its items")]
        public DataTable DataSource
        {
            set
            {
                if (value != null)
                {
                    ComboItem item = new ComboItem(this.ValueMember, this.DisplayMember);
                    item.SetDataSource(this, value);
                }
                else
                {
                    this.Items.Clear();
                }
            }
        }

        [Browsable(false)]
        public object SelectedValue
        {
            get
            {
                ComboItem item = new ComboItem(ValueMember, DisplayMember);
                return item.GetItemValue(this);
            }
            set
            {
                ComboItem item = new ComboItem(this.ValueMember, this.DisplayMember);
                item.SelectItem(this, value);
            }
        }

        [Browsable(false)]
        public DevExpress.XtraEditors.Controls.ComboBoxItemCollection Items
        {
            get { return this.Properties.Items; }
        }

        public void Clear()
        {
            this.DataSource = null;
        }

        public void Init()
        {
            this.SelectedIndex = -1;
        }

        public void First()
        {
            if (this.Items.Count > 0)
                this.SelectedIndex = 0;
            else
                this.SelectedIndex = -1;
        }
    }

    internal class ComboItem
    {
        private object value;
        private string displayText;

        internal ComboItem(object valueMember, string displayMember)
        {
            this.value = valueMember;
            this.displayText = displayMember;
        }

        public override string ToString()
        {
            return this.displayText;
        }

        internal object Value
        {
            get { return this.value; }
        }

        internal void SetDataSource(ComboBoxEditEx control, DataTable dt)
        {
            foreach (DataRow row in dt.Rows)
            {
                ComboItem item = new ComboItem(row[control.ValueMember], row[control.DisplayMember].ToString());
                control.Properties.Items.Add(item);
            }
        }

        internal object GetItemValue(ComboBoxEditEx control)
        {
            ComboItem item = (ComboItem)(control.SelectedItem);
            if (item == null)
                return null;
            else
                return item.Value;
        }

        internal void SelectItem(ComboBoxEditEx control, object value)
        {
            int index = 0;

            foreach (object obj in control.Properties.Items)
            {
                ComboItem item = (ComboItem)obj;
                if (item != null && item.Value.Equals(value))
                    break;
                else
                    index += 1;
            }

            if (index < control.Properties.Items.Count)
                control.SelectedIndex = index;
            else
                control.SelectedIndex = -1;
        }
    }
}
