#region Header
//---------------------------------------------------------------------------
//
// Class Name   : CL_PD310110L10
// Description  : 거래명세표 업체별 커스터마이징
// Create By    : 2020.10.05 박민지
//
//---------------------------------------------------------------------------
#endregion

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GMINMES.CL
{
    public class CL_PD310110L10
    {
        /// <summary>
        /// //업체별 거래명세표 레포트 출력 
        /// </summary>
        /// <param name="corpCD">회사코드</param>
        /// <returns></returns>
        public static string SetEiobReport(string corpCD)
        {
            switch (corpCD)
            {
                case "1220":                    //엔에스텍
                    return "01";
                default:
                    return "00";
            }
        }
    }
}
