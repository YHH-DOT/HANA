
using System;
using GMINMES.Models;

namespace GMINMES.View.ZipCode
{
	public static class ZipCodeHelper
	{
		public static DataParam Find()
		{
			using (ZipCodeFindForm form = new ZipCodeFindForm())
			{
				if (form.ShowDialog() == System.Windows.Forms.DialogResult.OK)
				{
					return (DataParam)form.ReturnData;
				}
				else
				{
					return null;
				}
			}
		}
	}
}
