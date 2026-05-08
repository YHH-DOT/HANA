using System;

namespace FactPDA.Models
{
    /// <summary>
    /// 모바일 공지사항 상세조회
    /// </summary>
    public class MB170110 : BaseModel
    {
        public string CORP_CD { get; set; } // 회사코드
        public string NOTI_STDT { get; set; } // 게시시작일자
        public string NOTI_ENDT { get; set; } // 게시종료일자
        public string NOTI_TITLE { get; set; } // 공지제목
        public string NOTI_SQ { get; set; } // 공지순번
        public string NOTI_CONTS { get; set; } // 공지내용
    }
}

