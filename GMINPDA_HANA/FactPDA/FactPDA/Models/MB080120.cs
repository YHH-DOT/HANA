namespace FactPDA.Models
{
    /// <summary>
    /// 설비점검
    /// </summary>
    public class MB080120 : BaseModel
    {
        // 추가영역
        public string CHEK_ITEM_CD_ALL { get; set; } // 점검항목전체

        // 기본영역
        public string CORP_CD { get; set; } // 회사코드
        public string CHEK_NO { get; set; } // 점검번호
        public string CHEK_DT { get; set; } // 점검일자
        public string EQUI_CD { get; set; } // 점검설비
        public string EQUI_NM { get; set; } // 점검설비명
        public string CHEK_EMP_NO { get; set; } // 점검자
        public string CHEK_EMP_NM { get; set; } // 점검자명
        public string REMK { get; set; } // 비고
        public int CHEK_SQ { get; set; } // 확인순번(B)
        public int CHEK_AQ { get; set; } // 확인항번(B)
        public string CHEK_ITEM_CD { get; set; } // 확인항목코드(B)
        public string CHEK_ITEM_NM { get; set; } // 확인항목코드명

        public string CHEK_ITEM_NM1 { get; set; } // 점검주기 CD_V2
        public string CHEK_ITEM_NM2 { get; set; } // 점검방법 CD_V5
        public string CHEK_ITEM_NM3 { get; set; } // 점검기준 CD_V6

        public string CSEE_DT { get; set; } // 확인일시(B)
        public string CSEE_CLS { get; set; } // 확인구분(B)
        public string CSEE_CLS_NM { get; set; } // 확인구분명
        public string REMK_SUB { get; set; } // 비고(B)

        public bool rdoCHEK_CLS_1 { get; set; } = false;
        public bool rdoCHEK_CLS_2 { get; set; } = false;
        public bool rdoCHEK_CLS_3 { get; set; } = false;
        public bool rdoCHEK_CLS_4 { get; set; } = false;

    }
}

