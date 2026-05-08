namespace FactPDA.Models
{
    /// <summary>
    /// 자재출고확정
    /// </summary>
    public class MB190110 : BaseModel
    {
        // 추가영역
        public string EDIR_STDT { get; set; } // 납기일자-시작
        public string EDIR_ENDT { get; set; } // 납기일자-종료
        public string EDIR_NO_SQ { get; set; } // 발주번호 + 순번 (조회용)
        public string FIND_VEND_NM { get; set; } // 발주번호 + 순번 (조회용)
        public decimal JAN { get; set; } // 미출고수량


        // 기본영역
        //public bool CHK { get; set; } // 선택

        public string CHK { get; set; } // 선택

        public string MTRQ_NO { get; set; } // 요청번호
        public string MTRQ_SQ { get; set; } // 요청순번
        public string MTRQ_NM { get; set; } // 요청명
        public string PDIR_NO { get; set; } // 작업지시번호
        public string MTRQ_DT { get; set; } // 요청일
        public string MTRQ_STDT { get; set; } // 요청일자(시작)
        public string MTRQ_ENDT { get; set; } // 요청일자(종료)
        public string ITEM_CD { get; set; } // 품목코드
        public string ITEM_NM { get; set; } // 품목명
        public string ITEM_RV { get; set; } // 리비전 
        public string OUT_PROC_CD { get; set; } // 공정코드
        public string OUT_PROC_CD_NM { get; set; } // 공정코드명
        public string PART_CD { get; set; } // 자재코드
        public string PART_NM { get; set; } // 자재명
        public string PART_RV { get; set; } // 자재리비전
        public string PART_SIZE { get; set; } // 자재규격
        public decimal QTY { get; set; } // 요청수량
        public string MCONF_YN { get; set; } // 확정여부
        public string FROM_WACD { get; set; } // 기존창고코드
        public string FROM_WACD_NM { get; set; } // 기존창고명
        public string TO_WACD { get; set; } // 투입창고코드
        public string TO_WACD_NM { get; set; } // 투입창고명
        public string LOT_NO { get; set; } // LOT번호
        public string LOT_INFO { get; set; } // LOT정보
        public string LOT_INFO_1 { get; set; } // LOT정보
        public string SERIAL_INFO { get; set; } // 시리얼정보
        public string MTRQ_REMK { get; set; } // 비고
        public decimal TOTAL_CNT { get; set; } // 레코드수량
        public decimal PUT_QTY { get; set; } // 투입수량
        public decimal LOT_QTY { get; set; } // 현재수량
        public string LOT_STDT { get; set; } // 로트생성일
        public string REQ_DT { get; set; } // 납품요구일자(수주)





    }
}

