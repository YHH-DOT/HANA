namespace FactPDA.Models
{
    /// <summary>
    /// 수입검사 상세조회
    /// </summary>
    public class MB200110 : BaseModel
    {
        // 기본영역
        public string CORP_CD { get; set; } // 회사코드

        public string PORD_NO { get; set; } // 발주번호

        public string ITEM_CD { get; set; } // 품목코드
        public string ITEM_NM { get; set; } // 품목명
        public string QTY { get; set; } // 양품수량
        public string BAD_QTY { get; set; } // 불량수량
        public string BAD_CD { get; set; } // 불량코드
        public string BAD_CD_NM { get; set; } // 불량코드명
        public string INS_DT { get; set; } // 검사일자
        public string INS_EMP { get; set; } // 검사자


    }
}

