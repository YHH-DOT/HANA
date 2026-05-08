using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GMINMES.CL
{
    public class CL_PM150110E10
    {
        public static string SetDefaultLine(string corpCD)
        {
            switch (corpCD)
            {
                case "1220":                //데경테크
                    return "01";
                case "1230":                //엔에스텍
                    return "01";
                default:
                    return "00";
            }
        }
    }
}
