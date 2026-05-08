

using System;

namespace FactPDA.Models
{
    /// <summary>
    /// 순회검사등록
    /// </summary>
    public class MB030110 : BaseModel
    {
        // 추가영역
        public CODEHELP_CODE Selected_SISP_EMP_NO { get; set; } // 책임자
        public bool IsSISP_YN { get; set; }
        public bool IsSISP_YN_ON { get; set; }
        public bool IsSISP_YN_OFF { get; set; }
        public string DATA_ALL { get; set; } // 전체데이터


        // 기본영역
        public string PDIR_NO { get; set; } // 지시번호
        public int PDIR_SQ { get; set; } // 지시순번
        public int SISP_SQ { get; set; } // 검사순번
        public int SISP_AQ { get; set; } // 검사항번
        public string STUS_DT { get; set; } // 상태일자
        public string WORK_DT { get; set; } // 작업일시
        public string WORK_EMP_NO { get; set; } // 등록자
        public string WORK_EMP_NM { get; set; } // 등록자명
        public string SISP_CLS { get; set; } // 검사항목
        public string SISP_CLS_NM { get; set; } // 검사항목명
        public string SISP_YN { get; set; } // 검사상태
        public string ACTI_CONT { get; set; } // 조치사항
        public string SISP_EMP_NO { get; set; } // 책임자
        public string SISP_EMP_NM { get; set; } // 책임자명
        public string DEAD_DT { get; set; } // 기한    
        public DateTime DEAD_DT_CONV { get; set; } // 기한    

    }
}

