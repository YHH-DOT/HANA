using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GMINPOP.Models
{
	public class SpResult
	{
		public int ErrorNumber { get; set; }
		public string ErrorMessage { get; set; }
		public object ReturnValue { get; set; }

		public SpResult()
		{
			ErrorNumber = 0;
			ErrorMessage = "";
			ReturnValue = null;
		}
	}
}
