using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GMINMES.CL
{
    public class CL_PM150110P10
    {
        public static string SetDirPrint(string corpCD)
        {
            switch (corpCD)
            {
                case "1250":                //대원하이드로릭
                    return "01";                
                default:
                    return "00";
            }
        }
    }
}
