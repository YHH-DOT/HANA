namespace FactPDA.Models
{
    /// <summary>
    /// 생산실적등록
    /// </summary>
    public class MB010120 : BaseModel
    {
        // 추가영역
        public string WORK_EMP_NO_ALL { get; set; } // 전체작업자 (콤마로 분리)
        public string WORK_EMP_NO { get; set; } // 작업자

        // 기본영역
        public string PDIR_NO { get; set; } // 작지번호   
        public int PDIR_SQ { get; set; } // 작지순번
        public string WORK_DT { get; set; } // 작업일자
        public string SHIF_CLS { get; set; } // 작업조
        public decimal GOD_QTY { get; set; } // 양품수량
        public string REMK { get; set; } // 비고

        public string OUT_PROC_CD { get; set; } // 공정코드


    }
}
