namespace FactPDA.Models
{
    /// <summary>
    /// 입고처리
    /// </summary>
    public class MB110110 : BaseModel
    {
        public string FIND_TEXT { get; set; } // 검색어
        public string CORP_CD { get; set; } // 회사코드
        public string QDC_NO { get; set; } // 문서번호
        public string QDC_NM { get; set; } // 문서명
        public string QDC_CLS { get; set; } // 문서종류
        public string QDC_CLS_NM { get; set; } // 문서종류명
        public string QDC_VER { get; set; } // 문서버전
        public string WRT_DT { get; set; } // 작성일자
        public string WRT_EMP_NO { get; set; } // 작성자
        public string WRT_EMP_NM { get; set; } // 작성자명
        public string CNF_DT { get; set; } // 승인일자
        public string CNF_EMP_NO { get; set; } // 승인자
        public string CNF_EMP_NM { get; set; } // 승인자명
        public string QDC_TYP { get; set; } // 문서형식
        public string QDC_TYP_NM { get; set; } // 문서형식명
        public byte[] QDC_DAT { get; set; } // 문서데이터
        public string QDC_DAT_NM { get; set; } // 문서데이터명
        public string EFF_STDT { get; set; } // 유효시작일
        public string EFF_ENDT { get; set; } // 유효종료일
        public int DSP_SEQ { get; set; } // 표시순서
        public string REMK { get; set; } // 비고
    }
}
