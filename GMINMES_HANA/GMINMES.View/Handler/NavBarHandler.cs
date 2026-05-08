
using System;
using System.Data;
using DevExpress.XtraNavBar;
using DevExpress.Utils;

namespace GMINMES.View.Handler
{
	public static class NavBarHandler
	{
		public static void CreateNavBarItem(NavBarControl bar, DataTable dt, ImageCollection images)
		{
			try
			{
				if (dt == null || dt.Rows.Count == 0)
					return;

				NavBarItem navItem = null;
				NavBarGroup navGroup = null;
				string groupName = String.Empty;

				bar.BeginUpdate();

				bar.Items.Clear();
				bar.Groups.Clear();

				foreach (DataRow dr in dt.Rows)
				{
					if (Convert.ToInt32(dr["CHILD_COUNT"]) > 0)
					{
						groupName = String.Format("navGroup_{0}", dr["MNU_ID"]);
						navGroup = GetNavBarGroup(bar, groupName, dr["MNU_NM"].ToString());
						if(images!=null)
						{
							navGroup.SmallImage = images.Images[0];
						}
						navGroup.Visible = true;						
						//navGroup.Tag = dr["MNU_ID"];
					}
					else
					{
						groupName = String.Format("navGroup_{0}", dr["PARENT_MNU_ID"]);
						navGroup = GetNavBarGroup(bar, groupName, dr["PARENT_MNU_NM"].ToString());
						navItem = new NavBarItem(dr["MNU_NM"].ToString());
						navItem.Name = String.Format("navItem_{0}", dr["MNU_ID"]);
						if (images != null)
						{
							navItem.SmallImage = images.Images[2];
						}
						navItem.Visible = true;
						navItem.Enabled = true;
						navItem.Tag = dr["MNU_ID"];
						navGroup.ItemLinks.Add(navItem);
						bar.Items.Add(navItem);
					}
				}				
				bar.EndUpdate();

			}
			catch (Exception ex)
			{
				throw new Exception(ex.Message);
			}
		}

		private static NavBarGroup GetNavBarGroup(NavBarControl bar, string groupName, string caption)
		{
			try
			{
				NavBarGroup navGroup = bar.Groups[groupName];
				if (navGroup == null)
				{
					navGroup = new NavBarGroup(caption);
					navGroup.Name = groupName;
					bar.Groups.Add(navGroup);
				}
				return navGroup;
			}
			catch (Exception ex)
			{
				throw new Exception(ex.Message);
			}
		}
	}
}
