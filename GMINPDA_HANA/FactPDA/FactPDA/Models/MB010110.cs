namespace FactPDA.Models
{
    /// <summary>
    /// 작업자선택
    /// </summary>
    public class MB010110 : BaseModel
    {
        // 기본사항
        public bool CHK { get; set; } = false; // 선택여부 (N/Y)
        public string ASSIGN { get; set; } // 배정
        public string EMP_NO { get; set; } // 구성원번호
        public string EMP_NM { get; set; } // 구성원이름
        public string ORG_NO { get; set; } // 소속부서
        public string ORG_NM { get; set; } // 소속부서명
        public string MSECT_CD { get; set; } // 본부코드
        public string MSECT_NM { get; set; } // 본부명
    }
}
