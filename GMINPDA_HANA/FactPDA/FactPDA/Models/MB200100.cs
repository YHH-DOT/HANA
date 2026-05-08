namespace FactPDA.Models
{
    /// <summary>
    /// 수입검사현황
    /// </summary>
    public class MB200100 : BaseModel
    {
        // 기본영역
        public string CORP_CD { get; set; } // 회사코드
        public string PORD_DT { get; set; } // 발주일자
        public string PORD_NO { get; set; } // 발주번호
        public string PORD_VEND_NO { get; set; } // 발주업체코드
        public string PORD_VEND_NM { get; set; } // 발주업체명
        public string PORD_EMP_NO { get; set; } // 발주담당
        public string PORD_EMP_NM { get; set; } // 발주담당명
        public object PORD_STDT { get; set; } //발주시작
        public object PORD_ENDT { get; set; } //발주종료

    }
}
