namespace FactPDA.Models
{
    /// <summary>
    /// 방충방서점검 마스터
    /// </summary>
    public class MB180100 : BaseModel
    {
        // 기본영역
        public string CORP_CD { get; set; } // 회사코드
        public string CHEK_NO { get; set; } // 점검번호
        public string EQUI_CD { get; set; } // 설비코드
        public string EQUI_CLS_NM { get; set; } // 설비분류명

        public string EQUI_NM { get; set; } // 설비명
        public string PROC_SEQ { get; set; } //설치위치
        public string PROC_SEQ_NM { get; set; } // 설치위치명
        public string CHEK_DT { get; set; } // 점검일자
        public string CHEK_EMP_NO { get; set; } // 점검자
        public string CHEK_EMP_NM { get; set; } // 점검자명
        public string CNF_DT { get; set; } // 승인일자
        public string CNF_EMP_NO { get; set; } // 승인자
        public string CNF_EMP_NM { get; set; } // 승인자명
        public string APP_YN { get; set; }  // 승인여부
        public string ACT_DT { get; set; } // 조치일자


    }
}

