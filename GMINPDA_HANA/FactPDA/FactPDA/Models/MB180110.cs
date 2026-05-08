namespace FactPDA.Models
{
    /// <summary>
    /// 방충방서점검항목
    /// </summary>
    public class MB180110 : BaseModel
    {
        // 기본영역
        public string CORP_CD { get; set; } // 회사코드
        public string CHEK_NO { get; set; } // 점검번호
        public string CHEK_DT { get; set; } // 점검일자
        public string EQUI_CD { get; set; } // 설비코드
        public string PROC_SEQ { get; set; } // 설비코드
        public string PROC_SEQ_NM{ get; set; } // 설비코드

        public int BUG1 { get; set; }
        public int BUG2 { get; set; }
        public int BUG3 { get; set; }
        public int BUG4 { get; set; }
        public int BUG5 { get; set; }
        public int BUG6 { get; set; }
        public int BUG7 { get; set; }
        public int BUG8 { get; set; }
        public int BUG9 { get; set; }
        public int BUG10 { get; set; }
        public int BUG11 { get; set; }
        public int BUG12 { get; set; }
        public int BUG13 { get; set; }
        public int BUG14 { get; set; }
        public int BUG15 { get; set; }

        //public int TRAP1 { get; set; }
        //public int TRAP2 { get; set; }
        //public int LIGHT { get; set; }

        public string TRAP1 { get; set; }
        public string TRAP2 { get; set; }
        public string TRAP3 { get; set; }
        public string LIGHT { get; set; }

        public bool rdoCHEK_TRAP1_O { get; set; } = false;
        public bool rdoCHEK_TRAP1_X { get; set; } = false;
        public bool rdoCHEK_TRAP2_O { get; set; } = false;
        public bool rdoCHEK_TRAP2_X { get; set; } = false;
        public bool rdoCHEK_TRAP3_O { get; set; } = false;
        public bool rdoCHEK_TRAP3_X { get; set; } = false;
        public bool rdoCHEK_TRAP4_1 { get; set; } = false;
        public bool rdoCHEK_TRAP4_2 { get; set; } = false;
        public bool rdoCHEK_TRAP4_3 { get; set; } = false;
        public bool rdoCHEK_LIGHT_O { get; set; } = false;
        public bool rdoCHEK_LIGHT_X { get; set; } = false;
        public string TRAP4 { get; internal set; }
    }
}

