namespace FactPDA.Models
{
    /// <summary>
    /// 순회검사등록
    /// </summary>
    public class MB020110 : BaseModel
    {
        // 추가영역
        public string DATA_ALL { get; set; } // 전체데이터

        // 기본영역
        public string PDIR_NO { get; set; } // 지시번호
        public int PDIR_SQ { get; set; } // 지시순번
        public int PISP_SQ { get; set; } // 검사순번
        public string PROC_CD { get; set; } // 지시공정
        public string STUS_DT { get; set; } // 상태일자
        public string WORK_DT { get; set; } // 작업일시
        public string SHIF_CLS { get; set; } // 작업조
        public string WORK_EMP_NO { get; set; } // 등록자
        public string WORK_EMP_NM { get; set; } // 등록자명
        public string EQUI_CD { get; set; } // 설비코드
        public string EQUI_NM { get; set; } // 설비코드명
        public string ISPI_CLS { get; set; } // 항목구분
        public string ISPT_CLS { get; set; } // 검사구분
        public decimal PDIR_QTY { get; set; } // 지시수량
        public decimal INPU_QTY { get; set; } // 투입수량
        public decimal WROK_QTY { get; set; } // 작업수량
        public string REMK { get; set; } // 비고
    }

    public class MB020110SUB : BaseModel
    {
        public string CD { get; set; } // 공통코드(B)
        public string CD_NM { get; set; } // 코드명칭(B)
        public string CD_DS { get; set; } // 코드설명(B)
        public string CD_V1 { get; set; } // 코드관련값1(B)
        public string CD_V2 { get; set; } // 코드관련값2(B)
        public string CD_V3 { get; set; } // 코드관련값3(B)
        public string CD_V4 { get; set; } // 코드관련값4(B)
        public string CD_V5 { get; set; } // 코드관련값5(B)
        public string CD_V6 { get; set; } // 코드관련값6(B)
        public string CD_V7 { get; set; } // 코드관련값7(B)
        public string CD_V8 { get; set; } // 데이터로 사용
        public string CD_V9 { get; set; } // 코드관련값9(B)
    }
}