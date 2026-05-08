
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data;

using GMINMES.View.Bases;
using GMINMES.View.Helper;
using GMINMES.Models;

namespace GMINMES.View.Upload
{
    public static class UploadManager
    {
        public static bool ExcelUpload(BaseForm parentForm, string documentType)
        {
            return ExcelUpload(parentForm, documentType, null);
        }
        public static bool ExcelUpload(BaseForm parentForm, string documentType, DataParam param)
        {
            try
            {
                string fileName = FileLib.OpenFile();
                if (!String.IsNullOrEmpty(fileName))
                {
                    UploadClass data = new UploadClass()
                    {
                        UploadDoc = documentType,
                        FilePath = fileName,
                        FormTitle = "업로드관리자",
                        Param = param
                    };

                    using (UploadExcelForm form = new UploadExcelForm())
                    {
                        form.SetOpenFormSub(parentForm, true, Enums.EditModeEnum.List, data);
                        form.WindowState = FormWindowState.Maximized;
                        if (form.ShowDialog() == DialogResult.OK)
                            return true;
                    }
                }
                return false;
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
                return false;
            }
        }


        public static DataTable GetDataTable(string documentType)
        {
            try
            {
                DataTable dt = new DataTable();

                UploadDataInfo data = UploadManager.GetUploadDataFormats(documentType);
                if (data == null)
                {
                    return null;
                }

                //데이터컬럼 생성
                foreach (UploadDataFormat df in data.DataList)
                {
                    dt.Columns.Add(new DataColumn(df.ColName, df.ColType));
                }
                return dt;
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
                return null;
            }
        }

        // 문서양식정의
        #region GetUploadDataFormats
        public static UploadDataInfo GetUploadDataFormats(string doctype)
        {
            try
            {
                UploadDataInfo data = null;

                if (doctype.Equals("FL"))
                {
                    data = new UploadDataInfo();
                    data.StartRowIndex = 2;
                    data.EndColIndex = 26;
                    data.DataList.AddRange(new UploadDataFormat[]{
						new UploadDataFormat(00, "DEPT_CD", typeof(string), 0, true),
						new UploadDataFormat(01, "CUST_CD", typeof(string), 2, true),
						new UploadDataFormat(02, "CRDT_TP", typeof(string), 4, true),
						new UploadDataFormat(03, "CRLM_CD", typeof(string), 6),
						new UploadDataFormat(04, "CRDT_LVL_TP", typeof(string), 14),
						new UploadDataFormat(05, "CRDT_END_DT", typeof(string), 16, false, true),
						new UploadDataFormat(06, "NEW_LIMIT_AMT", typeof(decimal), 17, true),
						new UploadDataFormat(07, "COL_LIMIT_AMT", typeof(decimal), 18, true),
						new UploadDataFormat(08, "CVC_LIMIT_AMT", typeof(decimal), 19, true),
						new UploadDataFormat(09, "TMP_LIMIT_AMT", typeof(decimal), 20, true),
						new UploadDataFormat(10, "SPC_LIMIT_AMT", typeof(decimal), 21, true),
						new UploadDataFormat(11, "NOTES", typeof(string), 22),
						new UploadDataFormat(12, "TMP_EXPR_DT", typeof(string), 23, false, true),
						new UploadDataFormat(13, "TMP_ELEC_NO", typeof(string), 24),
						new UploadDataFormat(14, "SPC_EXPR_DT", typeof(string), 25, false, true),
						new UploadDataFormat(15, "SPC_ELEC_NO", typeof(string), 26)
					});
                }
                else if (doctype.Equals("FC"))
                {
                    data = new UploadDataInfo();
                    data.StartRowIndex = 2;
                    data.ColumnInfoIndex = 0;
                    data.IsColumnInfo = true;
                    data.IsErrorSkip = true;
                    data.DataList.AddRange(new UploadDataFormat[]
                    {				
						new UploadDataFormat(00, "DC_APRV_NO", typeof(string), 0, true),
						new UploadDataFormat(01, "DEPT_CD", typeof(string), 0, true),
						new UploadDataFormat(02, "CUST_CD", typeof(string), 0, true),
						new UploadDataFormat(03, "APRV_NO", typeof(string), 0),
						new UploadDataFormat(04, "APRV_DT", typeof(string), 0, false, true),
						new UploadDataFormat(05, "APRV_AMT", typeof(decimal), 0),
						new UploadDataFormat(06, "APRV_FEE", typeof(decimal), 0),
						new UploadDataFormat(07, "FEE_RATE", typeof(decimal), 0)
					});
                }
                else if (doctype.Equals("FR"))
                {
                    data = new UploadDataInfo();
                    data.StartRowIndex = 2;
                    data.ColumnInfoIndex = 0;
                    data.IsColumnInfo = true;
                    data.IsErrorSkip = true;
                    data.DataList.AddRange(new UploadDataFormat[]{
						new UploadDataFormat(0, "DEPT_CD", typeof(string), 0, true),
						new UploadDataFormat(1, "CUST_CD", typeof(string), 2, true),
						new UploadDataFormat(2, "CRDT_TP", typeof(string), 4, true),
						new UploadDataFormat(3, "DPST_AMT", typeof(decimal), 6, true),
						new UploadDataFormat(4, "DPST_FEE", typeof(decimal), 7),
						new UploadDataFormat(5, "NOTES", typeof(string), 8)
					});
                }
                else if (doctype.Equals("FO"))
                {
                    data = new UploadDataInfo();
                    data.StartRowIndex = 2;
                    data.EndColIndex = 7;
                    data.DataList.AddRange(new UploadDataFormat[]{
						new UploadDataFormat(0, "DEPT_CD", typeof(string), 0, true),
						new UploadDataFormat(1, "CUST_CD", typeof(string), 2, true),
						new UploadDataFormat(2, "CARD_NO", typeof(string), 4, true),
						new UploadDataFormat(3, "OVERDUE_DT", typeof(string), 5, true),
						new UploadDataFormat(4, "OVERDUE_AMT", typeof(decimal), 6, true),
						new UploadDataFormat(5, "NOTES", typeof(string), 7)
					});
                }
                else if (doctype.Equals("EO"))
                {
                    data = new UploadDataInfo();
                    data.StartRowIndex = 2;
                    data.ColumnInfoIndex = 0;
                    data.IsColumnInfo = true;
                    data.IsErrorSkip = true;
                    data.DataList.AddRange(new UploadDataFormat[]{						
						new UploadDataFormat(0, "ROW_NO", typeof(string), 0, true),
						new UploadDataFormat(1, "DEPT_CD", typeof(string), 0, true),
						new UploadDataFormat(2, "CUST_CD", typeof(string), 0, true),
						new UploadDataFormat(3, "EMP_NO", typeof(string), 0, true),
						new UploadDataFormat(4, "WH_CD", typeof(string), 0),
						new UploadDataFormat(5, "PRDT_CD", typeof(string), 0, true),
						new UploadDataFormat(6, "PRDT_OPT_01", typeof(string), 0),
						new UploadDataFormat(7, "PRDT_OPT_02", typeof(string), 0),
						new UploadDataFormat(8, "SALE_QTY", typeof(int), 0, true),
						new UploadDataFormat(9, "SUPP_PRICE", typeof(decimal), 0),
						new UploadDataFormat(10, "SETT_AMT", typeof(decimal), 0),
						new UploadDataFormat(11, "ORDER_NO", typeof(string), 0),
						new UploadDataFormat(12, "DELIV_NO", typeof(string), 0),
						new UploadDataFormat(13, "ORDERER_NM", typeof(string), 0),
						new UploadDataFormat(14, "ORDERER_TEL", typeof(string), 0),
						new UploadDataFormat(15, "RECEIVER_NM", typeof(string), 0),
						new UploadDataFormat(16, "RECEIVER_TEL", typeof(string), 0),
						new UploadDataFormat(17, "RECEIVER_TEL2", typeof(string), 0),
						new UploadDataFormat(18, "DELIV_MD", typeof(string), 0, true),
						new UploadDataFormat(19, "DELIV_PSTL", typeof(string), 0, false, true),
						new UploadDataFormat(20, "DELIV_ADDR", typeof(string), 0),
						new UploadDataFormat(21, "DELIV_ADDR_DTL", typeof(string), 0),
						new UploadDataFormat(22, "DELIV_MEMO", typeof(string), 0),
						new UploadDataFormat(23, "NOTES", typeof(string), 0)
					});
                }
                else if (doctype.Equals("DO"))
                {
                    data = new UploadDataInfo();
                    data.StartRowIndex = 2;
                    data.ColumnInfoIndex = 0;
                    data.IsColumnInfo = true;
                    data.IsErrorSkip = true;
                    data.DataList.AddRange(new UploadDataFormat[]
					{						
						new UploadDataFormat(0, "DO_NO", typeof(string), 0, true),
						new UploadDataFormat(1, "LOGI_INVC_NO", typeof(string), 0, true),
						new UploadDataFormat(2, "LOGI_FEE", typeof(string), 0),
						new UploadDataFormat(3, "LOGI_FEE2", typeof(string), 0)
					});
                }
                else if (doctype.Equals("PP"))
                {
                    data = new UploadDataInfo();
                    data.StartRowIndex = 3;
                    data.EndColIndex = 7;
                    data.ColumnInfoIndex = 0;
                    data.IsColumnInfo = true;
                    data.IsErrorSkip = true;
                    data.DataList.AddRange(new UploadDataFormat[]{
                        new UploadDataFormat(0, "ROW_NO", typeof(string), 0, true),
						new UploadDataFormat(1, "PURC_DT", typeof(string), 0, false, true),
						new UploadDataFormat(2, "PURC_NO", typeof(string), 1,true),
						new UploadDataFormat(3, "PRDT_CD", typeof(string), 3,true),
						new UploadDataFormat(4, "STORAGE", typeof(decimal), 8),
						new UploadDataFormat(5, "INSURANCE", typeof(int), 9),
						new UploadDataFormat(6, "THC", typeof(int), 10),
						new UploadDataFormat(7, "CLEARANCE", typeof(int), 11),
						new UploadDataFormat(8, "FREIGHT", typeof(int), 12),
						new UploadDataFormat(9, "HC", typeof(decimal), 13),
						new UploadDataFormat(10, "NET_PRICE", typeof(decimal), 15),
						new UploadDataFormat(11, "FEE_PRICE", typeof(decimal), 16),
						new UploadDataFormat(12, "PASS_DT", typeof(string), 17, false, true),
						new UploadDataFormat(13, "EX_RATE", typeof(decimal), 18),
						new UploadDataFormat(14, "PURC_PRICE", typeof(decimal), 19)
					});
                }
                else if (doctype.Equals("PN"))
                {
                    //장려금 CAM 분배

                    data = new UploadDataInfo();
                    data.StartRowIndex = 2;
                    data.ColumnInfoIndex = 0;
                    data.IsColumnInfo = true;
                    data.IsErrorSkip = true;
                    data.DataList.AddRange(new UploadDataFormat[]{						
						new UploadDataFormat(0, "ROW_NO", typeof(string), 0, true),
						new UploadDataFormat(1, "CAM_EMP_NO", typeof(string), 0, true),
						new UploadDataFormat(2, "DSTR_DT", typeof(string), 0, true),
						new UploadDataFormat(3, "DSTR_AMT", typeof(decimal), 0, true),
						new UploadDataFormat(4, "NOTES", typeof(string), 0)
					});
                }
                else if (doctype.Equals("RQ") || doctype.Equals("RP"))
                {
                    data = new UploadDataInfo();
                    data.StartRowIndex = 2;
                    data.ColumnInfoIndex = 0;
                    data.IsColumnInfo = true;
                    data.IsErrorSkip = true;
                    data.DataList.AddRange(new UploadDataFormat[]
                    {
						new UploadDataFormat(00, "DEPT_CD", typeof(string), 0, true),
						new UploadDataFormat(01, "EMP_NO", typeof(string), 0, true),
						new UploadDataFormat(02, "EMP_TEL", typeof(string), 0),
						new UploadDataFormat(03, "CUST_CD", typeof(string), 0, true),
						new UploadDataFormat(04, "CUST_EMP_NM", typeof(string), 0),
						new UploadDataFormat(05, "CUST_EMP_TEL", typeof(string), 0),
						new UploadDataFormat(06, "RENT_DT", typeof(string), 0,false, true),
						new UploadDataFormat(07, "EXPR_DT", typeof(string), 0,false,true),
						new UploadDataFormat(08, "RENT_TP", typeof(string), 0),
						new UploadDataFormat(09, "CRDT_TP", typeof(string), 0,true),
						new UploadDataFormat(10, "CURRENCY_TP", typeof(string), 0),
						new UploadDataFormat(11, "EXCH_RATE", typeof(decimal), 0),
						new UploadDataFormat(12, "WH_CD", typeof(string), 0,true),
						new UploadDataFormat(13, "DELIV_MD", typeof(string), 0, true),
						new UploadDataFormat(14, "DELIV_PSTL", typeof(string), 0, true, true),
						new UploadDataFormat(15, "DELIV_ADDR", typeof(string), 0,true),
						new UploadDataFormat(16, "DELIV_ADDR_DTL", typeof(string), 0,true),
						new UploadDataFormat(17, "DELIV_MEMO", typeof(string), 0,true),
						new UploadDataFormat(18, "RECEIVER_NM", typeof(string), 0,true),
						new UploadDataFormat(19, "RECEIVER_TEL", typeof(string), 0,true),
						new UploadDataFormat(20, "NOTES", typeof(string), 0,true),
						new UploadDataFormat(21, "PRDT_CD", typeof(string), 0, true),
						new UploadDataFormat(22, "RENT_QTY", typeof(int), 0, true),
						new UploadDataFormat(23, "KRW_PRICE", typeof(decimal), 0,true),
						new UploadDataFormat(24, "SUP_AMT", typeof(decimal), 0,true),
						new UploadDataFormat(25, "TAX_AMT", typeof(decimal), 0,true),
						new UploadDataFormat(26, "SUM_AMT", typeof(decimal), 0,true),
						new UploadDataFormat(27, "USD_PRICE", typeof(decimal), 0),
						new UploadDataFormat(28, "USD_AMT", typeof(decimal), 0),
						new UploadDataFormat(29, "SALEBOOK_YN", typeof(string), 0,true),
    					new UploadDataFormat(30, "PO_NO", typeof(string), 0),
                        new UploadDataFormat(31, "RCV_DT", typeof(string), 0 ,false, true),
                        new UploadDataFormat(32, "PUR_TP", typeof(string), 0),
                        new UploadDataFormat(33, "INV_TP", typeof(string), 0,true),
						new UploadDataFormat(34, "CON_TP", typeof(string), 0,true)
					});
                }
                else if (doctype.Equals("AS"))
                {
                    data = new UploadDataInfo();
                    data.StartRowIndex = 2;
                    data.ColumnInfoIndex = 0;
                    data.IsColumnInfo = true;
                    data.IsErrorSkip = true;
                    data.DataList.AddRange(new UploadDataFormat[]
                    {
                        new UploadDataFormat(00, "DZ_ASRC_NO", typeof(string), 0, true),
                        new UploadDataFormat(01, "COMPANY_NM", typeof(string), 0, true),
                        new UploadDataFormat(02, "REQU_NM", typeof(string), 0, true),
                        new UploadDataFormat(03, "REQU_HNO", typeof(string), 0, true),
                        new UploadDataFormat(04, "REQU_INO", typeof(string), 0, true),
                        new UploadDataFormat(05, "REQU_TNO", typeof(string), 0, true),
                        new UploadDataFormat(06, "MODEL", typeof(string), 0, true),
                        new UploadDataFormat(07, "ITEM_NM", typeof(string), 0, true),
                        new UploadDataFormat(08, "ITEM_CD", typeof(string), 0, true),
                        new UploadDataFormat(09, "REQU_NOTE", typeof(string), 0, true),
                        new UploadDataFormat(10, "REQU_EMAIL", typeof(string), 0, true),
                        new UploadDataFormat(11, "REQU_ADDR", typeof(string), 0, true),
                        new UploadDataFormat(12, "REGN_CLS_NM", typeof(string), 0, true),
                        new UploadDataFormat(13, "RECV_EMP_NM", typeof(string), 0, true),
                        new UploadDataFormat(14, "RECV_TM", typeof(string), 0, true),
                        new UploadDataFormat(15, "APPO_DT", typeof(string), 0, true),

                    });
                }
                return data;
            }
            catch
            {
                throw;
            }
        }
        #endregion
    }
}
