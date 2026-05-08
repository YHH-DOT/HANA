using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GMINMES.CL
{
    public class CL_MaterialRequest
    {
        /// <summary>
        /// LOT 사용 회사 여부 판단 메서드
        /// 
        /// true : lot 사용 회사
        /// false : lot 미사용 회사
        /// </summary>
        /// <param name="corpCD"></param>
        /// <returns></returns>
        public static bool UseLotYn(string corpCD)
        {
            switch (corpCD)
            {
                case "1220":                //대경테크
                    return false;
                case "1230":                //엔에스텍
                    return false;
                case "1240":                //에코제로
                    return false;
                case "1250":                //대원하이드로릭
                    return true;
                case "1270":                //진일인더스
                    return true;
                default:
                    return false;
            }
        }
    }
}
