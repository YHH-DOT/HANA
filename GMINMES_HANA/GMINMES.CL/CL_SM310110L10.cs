using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GMINMES.CL
{
    public class CL_SM310110L10
    {
        public static string SetDefaultVisible(string corpCD)
        {
            switch (corpCD)
            {
                case "1230":                //대경테크
                    return "01";
                default:
                    return "00";
            }
        }
    }
}
