namespace FactPDA.Models
{
    /// <summary>
    /// 공지사항
    /// </summary>
    public class Notice : BaseModel
    {
        public int NOTI_SQ { get; set; } // 공지순번
        public string NOTI_TITLE { get; set; } // 공지제목
        public string NOTI_CONTS { get; set; } // 공지내용
        public string NOTI_STDT { get; set; } // 게시시작일자
        public string NOTI_ENDT { get; set; } // 게시종료일자
        public string NOTI_EMP_NO { get; set; } // 공지등록자
        public string NOTI_EMP_NM { get; set; } // 공지등록자명
    }
}
