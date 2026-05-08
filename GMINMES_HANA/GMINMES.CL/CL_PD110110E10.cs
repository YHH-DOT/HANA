using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GMINMES.CL
{
    public class CL_PD110110E10
    {
        //업체별 에디터 필드 활성화/비활성화 설정
        public static bool SetControlVisible(string corpCD)
        {
            switch (corpCD)
            {
                case "1220":                //엔에스텍
                    return true;
                case "1230":                //대경테크
                    return true;
                default:
                    return false;
            }
        }

        //업체별 품목코드 자동채번 체크박스 설정
        public static bool SetDefaultChkAuto(string corpCD)
        {
            switch (corpCD)
            {
                case "1220":                //엔에스텍
                    return false;
                case "1230":                //대경테크
                    return false;
                default:
                    return true;
            }
        }
    }
}
