namespace FactPDA.Models
{
    /// <summary>
    /// 사용자변경
    /// </summary>
    public class UserChange : BaseModel
    {
        public string EMP_NO { get; set; } // 구성원번호
        public string EMP_NM { get; set; } // 구성원이름
        public string ORG_NO { get; set; } // 소속부서
        public string ORG_NM { get; set; } // 소속부서명
        public string MSECT_CD { get; set; } // 본부코드
        public string MSECT_NM { get; set; } // 본부명
    }
}
