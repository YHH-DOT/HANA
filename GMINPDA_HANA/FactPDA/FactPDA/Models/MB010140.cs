
namespace FactPDA.Models
{
    /// <summary>
    /// 작업사진등록
    /// </summary>
    public class MB010140 : BaseModel
    {
        public string PDIR_NO { get; set; } // 지시번호
        public int PDIR_SQ { get; set; } // 지시순번
        public int IMAG_SQ { get; set; } // 이미지순번
        public string WORK_DT { get; set; } // 작업일자
        public string WORK_EMP_NO { get; set; } // 등록자
        public string WORK_EMP_NM { get; set; } // 등록자명
        public string IMG_DAT { get; set; } // 이미지데이터
        public string FILE_NM { get; set; } // 파일명
        public string REMK { get; set; } // 비고
    }
}
