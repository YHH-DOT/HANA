namespace FactPDA.Models
{
    /// <summary>
    /// 관리문서점검등록
    /// </summary>
    public class MB160120 : BaseModel
    {
        // 추가영역
        public string CHEK_ITEM_CD_ALL { get; set; } // 점검항목전체

        // 기본영역
        public string CORP_CD { get; set; } // 회사코드
        public string CHEK_NO { get; set; } // 점검번호
        public string CHEK_CLS { get; set; } // 점검구분
        public string CHEK_CLS_NM { get; set; } //점검구분명
        public string CHEK_DT { get; set; } // 점검일자
        public string CHEK_EMP_NO { get; set; } // 점검자
        public string CHEK_EMP_NM { get; set; } // 점검자명
        public string CNF_DT { get; set; } // 승인일자
        public string CNF_EMP_NO { get; set; } // 승인자
        public string CNF_EMP_NM { get; set; } // 승인자명
        public string APP_YN { get; set; }  // 승인여부
        public string ACT_DT { get; set; } // 조치일자
        public string ACT_EMP_NO { get; set; } // 조치자
        public string ACT_EMP_NM { get; set; } // 조치자명
        public string CON_DT { get; set; } // 확인일자
        public string CON_EMP_NO { get; set; } // 확인자
        public string CON_EMP_NM { get; set; } // 확인자명
        public int CHEK_SQ { get; set; } // 점검순번(B)
        public string CHEK_ITEM_CD { get; set; } // 점검항목코드(B)
        public string CHEK_ITEM_NM { get; set; } // 점검항목코드명
        public string CHEK_ITEM_NM1 { get; set; } // 점검사항 CD_V2
        public string CHEK_ITEM_NM2 { get; set; } // 점검방법 CD_V3
        public string CHEK_ITEM_NM3 { get; set; } // 주기별구분 CD_V5
        public string CSEE_CLS { get; set; } // 점검구분(B)
        public string CSEE_CLS_NM { get; set; } // 확인구분명
        public string CSEE_DT { get; set; } // 점검일시(B)
        public string DEV_DATA { get; set; } // 특이사항
        public string IMP_DATA { get; set; } // 개선조치사항
        public string TEMP_DATA { get; set; } // 온도입력
        public string TIME_DATA { get; set; } // 시간입력

        public bool rdoCHEK_CLS_1 { get; set; } = false;
        public bool rdoCHEK_CLS_2 { get; set; } = false;
        //public bool rdoCHEK_CLS_3 { get; set; } = false;
        //public bool rdoCHEK_CLS_4 { get; set; } = false;

    }
}

