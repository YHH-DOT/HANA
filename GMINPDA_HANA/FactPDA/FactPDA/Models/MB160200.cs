namespace FactPDA.Models
{
    /// <summary>
    /// 설비점검
    /// </summary>
    public class MB160200 : BaseModel
    {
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

    }
}

