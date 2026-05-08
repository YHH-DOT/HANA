using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GMINMES.CL
{
    public class CL_CD110210E10
    {
        public static bool SetchkAutoGen(string corpCD)
        {
            switch (corpCD)
            {
                case "1220":                    //엔에스텍
                    return true;
                case "1230":                    //대경테크
                    return true;
                default:
                    return false;
            }
        }
    }
}
