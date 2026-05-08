namespace FactPDA.Models
{
    /// <summary>
    /// 입고사진등록
    /// </summary>
    public class MB140120 : BaseModel
    {
        public string CORP_CD { get; set; } // 회사코드
        public string EPHO_NO { get; set; } // 수불사진번호
        public string EPHO_CLS { get; set; } // 수불사진구분
        public string EPHO_CLS_NM { get; set; } // 수불사진구분명
        public string WORK_DT { get; set; } // 작업일자
        public string WORK_EMP_NO { get; set; } // 등록자
        public string WORK_EMP_NM { get; set; } // 등록자명
        public string IMG_DAT { get; set; } // 이미지데이터
        public string FILE_NM { get; set; } // 파일명
        public string PORD_NO { get; set; } // 발주전표번호 (조인금지) 
        public int PORD_SQ { get; set; } // 발주전표순번 (조인금지) 
        public string EDIR_NO { get; set; } // 출고지시번호 (조인금지) 
        public int EDIR_SQ { get; set; } // 출고지시순번 (조인금지) 
        public string EIOB_NO { get; set; } // 수불전표번호 (조인금지) 
        public int EIOB_SQ { get; set; } // 수불전표순번 (조인금지) 
        public string REMK { get; set; } // 비고
    }
}