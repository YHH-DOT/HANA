using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GMINMES.Models
{
    public class PD6000M_PD6100M : DataTable
    {
        private DataColumn EIOB_DT;
        private DataColumn EIOB_TYP;
        private DataColumn EIOB_CLS;
        private DataColumn EIOB_NM;
        private DataColumn EIOB_ORG_NO;
        private DataColumn EIOB_EMP_NO;
        private DataColumn EIOB_VEND_NO;
        private DataColumn REMK;
        private DataColumn EIOB_SQ;
        private DataColumn WACD;
        private DataColumn ITEM_CD;
        private DataColumn PTY;
        private DataColumn QTY;
        private DataColumn UPR;
        private DataColumn AMT;
        private DataColumn RORD_NO;
        private DataColumn EDIR_NO;
        private DataColumn EDIR_SQ;
        private DataColumn PDIR_NO;
        private DataColumn PSQ;
        private DataColumn PORD_NO;
        private DataColumn PORD_SQ;
        private DataColumn CEIOB_NO;
        private DataColumn CEIOB_SQ;
        private DataColumn PROJ_CD;
        private DataColumn CLO_YN;
        private DataColumn REMKS;
        private DataColumn EIOB_NO;

        public PD6000M_PD6100M()
        {
            InitializeComponent();

            Dictionary<List<Type>, object> defaultValue = new Dictionary<List<Type>, object>();
            defaultValue.Add(new List<Type>() { typeof(System.Data.SqlTypes.SqlString) }, "");
            defaultValue.Add(new List<Type>() { typeof(System.Data.SqlTypes.SqlInt32) }, 0);

            foreach (DataColumn col in this.Columns)
            {
                var find = defaultValue.Where(item => item.Key.Contains(col.DataType));

                if (find.Any())
                {
                    col.DefaultValue = find.First().Value;
                }
            }

        }

        private void InitializeComponent()
        {
            this.EIOB_NO = new System.Data.DataColumn();
            this.EIOB_DT = new System.Data.DataColumn();
            this.EIOB_TYP = new System.Data.DataColumn();
            this.EIOB_CLS = new System.Data.DataColumn();
            this.EIOB_NM = new System.Data.DataColumn();
            this.EIOB_ORG_NO = new System.Data.DataColumn();
            this.EIOB_EMP_NO = new System.Data.DataColumn();
            this.EIOB_VEND_NO = new System.Data.DataColumn();
            this.REMK = new System.Data.DataColumn();
            this.EIOB_SQ = new System.Data.DataColumn();
            this.WACD = new System.Data.DataColumn();
            this.ITEM_CD = new System.Data.DataColumn();
            this.PTY = new System.Data.DataColumn();
            this.QTY = new System.Data.DataColumn();
            this.UPR = new System.Data.DataColumn();
            this.AMT = new System.Data.DataColumn();
            this.RORD_NO = new System.Data.DataColumn();
            this.EDIR_NO = new System.Data.DataColumn();
            this.EDIR_SQ = new System.Data.DataColumn();
            this.PDIR_NO = new System.Data.DataColumn();
            this.PSQ = new System.Data.DataColumn();
            this.PORD_NO = new System.Data.DataColumn();
            this.PORD_SQ = new System.Data.DataColumn();
            this.CEIOB_NO = new System.Data.DataColumn();
            this.CEIOB_SQ = new System.Data.DataColumn();
            this.PROJ_CD = new System.Data.DataColumn();
            this.CLO_YN = new System.Data.DataColumn();
            this.REMKS = new System.Data.DataColumn();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            // 
            // EIOB_NO
            // 
            this.EIOB_NO.Caption = "수불전표번호";
            this.EIOB_NO.ColumnName = "EIOB_NO";
            this.EIOB_NO.DataType = typeof(System.Data.SqlTypes.SqlString);
            this.EIOB_NO.MaxLength = 20;
            // 
            // EIOB_DT
            // 
            this.EIOB_DT.Caption = "수불일자";
            this.EIOB_DT.ColumnName = "EIOB_DT";
            this.EIOB_DT.DataType = typeof(System.Data.SqlTypes.SqlString);
            this.EIOB_DT.MaxLength = 10;
            // 
            // EIOB_TYP
            // 
            this.EIOB_TYP.Caption = "전표종류";
            this.EIOB_TYP.ColumnName = "EIOB_TYP";
            this.EIOB_TYP.DataType = typeof(System.Data.SqlTypes.SqlString);
            this.EIOB_TYP.MaxLength = 20;
            // 
            // EIOB_CLS
            // 
            this.EIOB_CLS.Caption = "수불구분";
            this.EIOB_CLS.ColumnName = "EIOB_CLS";
            this.EIOB_CLS.DataType = typeof(System.Data.SqlTypes.SqlString);
            this.EIOB_CLS.MaxLength = 20;
            // 
            // EIOB_NM
            // 
            this.EIOB_NM.Caption = "수불명칭";
            this.EIOB_NM.ColumnName = "EIOB_NM";
            this.EIOB_NM.DataType = typeof(System.Data.SqlTypes.SqlString);
            this.EIOB_NM.MaxLength = 100;
            // 
            // EIOB_ORG_NO
            // 
            this.EIOB_ORG_NO.Caption = "수불부서코드";
            this.EIOB_ORG_NO.ColumnName = "EIOB_ORG_NO";
            this.EIOB_ORG_NO.DataType = typeof(System.Data.SqlTypes.SqlString);
            this.EIOB_ORG_NO.MaxLength = 20;
            // 
            // EIOB_EMP_NO
            // 
            this.EIOB_EMP_NO.Caption = "수불담당자";
            this.EIOB_EMP_NO.ColumnName = "EIOB_EMP_NO";
            this.EIOB_EMP_NO.DataType = typeof(System.Data.SqlTypes.SqlString);
            this.EIOB_EMP_NO.MaxLength = 20;
            // 
            // EIOB_VEND_NO
            // 
            this.EIOB_VEND_NO.Caption = "수불업체코드";
            this.EIOB_VEND_NO.ColumnName = "EIOB_VEND_NO";
            this.EIOB_VEND_NO.DataType = typeof(System.Data.SqlTypes.SqlString);
            this.EIOB_VEND_NO.MaxLength = 20;
            // 
            // REMK
            // 
            this.REMK.Caption = "수불마스터 비고";
            this.REMK.ColumnName = "REMK";
            this.REMK.DataType = typeof(System.Data.SqlTypes.SqlString);
            this.REMK.MaxLength = 200;
            // 
            // EIOB_SQ
            // 
            this.EIOB_SQ.Caption = "수불전표순번";
            this.EIOB_SQ.ColumnName = "EIOB_SQ";
            this.EIOB_SQ.DataType = typeof(System.Data.SqlTypes.SqlInt32);
            // 
            // WACD
            // 
            this.WACD.Caption = "창고코드";
            this.WACD.ColumnName = "WACD";
            this.WACD.DataType = typeof(System.Data.SqlTypes.SqlString);
            this.WACD.MaxLength = 20;
            // 
            // ITEM_CD
            // 
            this.ITEM_CD.Caption = "제품코드";
            this.ITEM_CD.ColumnName = "ITEM_CD";
            this.ITEM_CD.DataType = typeof(System.Data.SqlTypes.SqlString);
            this.ITEM_CD.MaxLength = 40;
            // 
            // PTY
            // 
            this.PTY.Caption = "발주수량";
            this.PTY.ColumnName = "PTY";
            this.PTY.DataType = typeof(System.Data.SqlTypes.SqlDecimal);
            // 
            // QTY
            // 
            this.QTY.Caption = "수불수량";
            this.QTY.ColumnName = "QTY";
            this.QTY.DataType = typeof(System.Data.SqlTypes.SqlDecimal);
            // 
            // UPR
            // 
            this.UPR.Caption = "수불단가";
            this.UPR.ColumnName = "UPR";
            this.UPR.DataType = typeof(System.Data.SqlTypes.SqlDecimal);
            // 
            // AMT
            // 
            this.AMT.Caption = "수불금액";
            this.AMT.ColumnName = "AMT";
            this.AMT.DataType = typeof(System.Data.SqlTypes.SqlDecimal);
            // 
            // RORD_NO
            // 
            this.RORD_NO.Caption = "이동전표번호";
            this.RORD_NO.ColumnName = "RORD_NO";
            this.RORD_NO.DataType = typeof(System.Data.SqlTypes.SqlString);
            this.RORD_NO.MaxLength = 20;
            // 
            // EDIR_NO
            // 
            this.EDIR_NO.Caption = "출고지시번호";
            this.EDIR_NO.ColumnName = "EDIR_NO";
            this.EDIR_NO.DataType = typeof(System.Data.SqlTypes.SqlString);
            this.EDIR_NO.MaxLength = 20;
            // 
            // EDIR_SQ
            // 
            this.EDIR_SQ.Caption = "출고지시순번";
            this.EDIR_SQ.ColumnName = "EDIR_SQ";
            this.EDIR_SQ.DataType = typeof(System.Data.SqlTypes.SqlInt32);
            // 
            // PDIR_NO
            // 
            this.PDIR_NO.Caption = "생산지시번호";
            this.PDIR_NO.ColumnName = "PDIR_NO";
            this.PDIR_NO.DataType = typeof(System.Data.SqlTypes.SqlString);
            this.PDIR_NO.MaxLength = 20;
            // 
            // PSQ
            // 
            this.PSQ.Caption = "생산실적순번";
            this.PSQ.ColumnName = "PSQ";
            this.PSQ.DataType = typeof(System.Data.SqlTypes.SqlInt32);
            // 
            // PORD_NO
            // 
            this.PORD_NO.Caption = "발주전표번호";
            this.PORD_NO.ColumnName = "PORD_NO";
            this.PORD_NO.DataType = typeof(System.Data.SqlTypes.SqlString);
            this.PORD_NO.MaxLength = 20;
            // 
            // PORD_SQ
            // 
            this.PORD_SQ.Caption = "발주전표순번";
            this.PORD_SQ.ColumnName = "PORD_SQ";
            this.PORD_SQ.DataType = typeof(System.Data.SqlTypes.SqlInt32);
            // 
            // CEIOB_NO
            // 
            this.CEIOB_NO.Caption = "원인전표번호";
            this.CEIOB_NO.ColumnName = "CEIOB_NO";
            this.CEIOB_NO.DataType = typeof(System.Data.SqlTypes.SqlString);
            this.CEIOB_NO.MaxLength = 20;
            // 
            // CEIOB_SQ
            // 
            this.CEIOB_SQ.Caption = "원인전표순번";
            this.CEIOB_SQ.ColumnName = "CEIOB_SQ";
            this.CEIOB_SQ.DataType = typeof(System.Data.SqlTypes.SqlInt32);
            // 
            // PROJ_CD
            // 
            this.PROJ_CD.Caption = "프로젝트코드";
            this.PROJ_CD.ColumnName = "PROJ_CD";
            this.PROJ_CD.DataType = typeof(System.Data.SqlTypes.SqlString);
            this.PROJ_CD.MaxLength = 20;
            // 
            // CLO_YN
            // 
            this.CLO_YN.Caption = "마감여부";
            this.CLO_YN.ColumnName = "CLO_YN";
            this.CLO_YN.DataType = typeof(System.Data.SqlTypes.SqlString);
            this.CLO_YN.MaxLength = 1;
            // 
            // REMKS
            // 
            this.REMKS.Caption = "수불상세 비고";
            this.REMKS.ColumnName = "REMKS";
            this.REMKS.DataType = typeof(System.Data.SqlTypes.SqlString);
            this.REMKS.MaxLength = 200;
            // 
            // PD6000M_PD6100M
            // 
            this.Columns.AddRange(new System.Data.DataColumn[] {
            this.EIOB_NO,
            this.EIOB_DT,
            this.EIOB_TYP,
            this.EIOB_CLS,
            this.EIOB_NM,
            this.EIOB_ORG_NO,
            this.EIOB_EMP_NO,
            this.EIOB_VEND_NO,
            this.REMK,
            this.EIOB_SQ,
            this.WACD,
            this.ITEM_CD,
            this.PTY,
            this.QTY,
            this.UPR,
            this.AMT,
            this.RORD_NO,
            this.EDIR_NO,
            this.EDIR_SQ,
            this.PDIR_NO,
            this.PSQ,
            this.PORD_NO,
            this.PORD_SQ,
            this.CEIOB_NO,
            this.CEIOB_SQ,
            this.PROJ_CD,
            this.CLO_YN,
            this.REMKS});
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();

        }
    }

}
