using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using DevExpress.XtraLayout;
using GMINMES.View.Handler;
using GMINMES.Util.Handler;

namespace GMINMES.View
{
	public static class LayoutLabelEx
	{
		public static void SetFieldName(this LayoutControl control)
		{
			if (control == null)
				return;

			control.Items.OfType<LayoutControlItem>().ToList().ForEach(delegate(LayoutControlItem item)
			{
				item.SetFieldName();
			});

			control.Items.OfType<LayoutControlGroup>().ToList().ForEach(delegate(LayoutControlGroup group)
			{
				group.SetFieldName();
			});
		}
		public static void SetFieldName(this LayoutControlGroup group)
		{
			if (group == null)
				return;

			group.Items.OfType<LayoutControlItem>().ToList().ForEach(delegate(LayoutControlItem item)
			{
				item.SetFieldName();
			});

			group.Items.OfType<LayoutControlGroup>().ToList().ForEach(delegate(LayoutControlGroup groupItem)
			{
				groupItem.SetFieldName();
			});
		}
		public static void SetFieldName(this LayoutControlItem item, string fieldName = null)
		{
			if (String.IsNullOrEmpty(fieldName))
			{
				fieldName = item.Name.Replace("lcItem", "").Replace("lcField", "");
				fieldName = StringHandler.UpperToUnderBarByPattern(fieldName);
			}
			string caption = DomainResourceHandler.GetFieldName(fieldName);
			item.SetFieldCaption(caption);
		}
		public static void SetFieldCaption(this LayoutControlItem item, string caption = null)
		{			
			item.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
			item.Text = caption + ":";
		}
	}
}
