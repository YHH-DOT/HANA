
using System;
using DevExpress.XtraEditors.DXErrorProvider;

namespace GMINPOP.View.Validations
{
	public class CustomValidationRule : ValidationRule
	{
		public override bool Validate(System.Windows.Forms.Control control, object value)
		{
			string str = value as string;
			if (str != null)
				return str.Length <= 5;
			else
				return false;
		}
	}
}
