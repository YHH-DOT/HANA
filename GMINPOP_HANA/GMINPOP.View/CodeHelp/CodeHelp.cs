#region DocumentInfomation
/*
 * Type			: Class
 * File			: CodeHelp.cs
 * Created		: 2013.12.24
 * Last Updated : 2013.12.24
 * Author		: Woo Jong Ho
 * Description  : 코드검색을 위한 클래스
 *				  GetXXX	: 콤보박스를 위한 메소드 prefix
 *				  FindXXX	: 검색폼을 위한 메소드 prefix
 * Version		: 1.1.0.1
 
 * Environment  : MS Visual Studio 2012
 * Revisions    :
 * ----------------------------------------------------------------------
 * Updated by     Date     Release     Description
 * ----------------------------------------------------------------------
 */
#endregion

using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using GMINPOP.Models;
using GMINPOP.Win.Comm.HttpClients;
using GMINPOP.View.Helper;
using GMINPOP.Util.Handler;
using GMINPOP.Win.Utils;

namespace GMINPOP.View
{
    public class CodeHelp
    {
        #region // Variables //////////////////////////////////////////////////
        /// <summary>
        /// 데이터가 없을 경우 등록창 열기
        /// </summary>
        public static bool isRegFormShow = false;
        /// <summary>
        /// 검색 팝업창 검색어 필수 여부
        /// </summary>
        public static bool isSearchTextRequire = false;
        #endregion

        #region FindList (드롭다운콤보용 검색)

        public static DataTable FindList(CodeHelpTypeEnum codeHelpType)
        {
            string sqlId = StringHandler.UpperToUnderBarByPattern(codeHelpType.ToString().Replace("Get", ""));
            return FindList(sqlId);
        }
        public static DataTable FindList(CodeHelpTypeEnum codeHelpType, object parameter)
        {
            string sqlId = StringHandler.UpperToUnderBarByPattern(codeHelpType.ToString().Replace("Get", ""));
            return FindList(sqlId, parameter);
        }
        public static DataTable FindList(CodeHelpTypeEnum codeHelpType, List<object> parameters)
        {
            string sqlId = StringHandler.UpperToUnderBarByPattern(codeHelpType.ToString().Replace("Get", ""));
            return FindList(sqlId, parameters);
        }

        public static DataTable FindList(CodeHelpTypeEnum codeHelpType, params string[] param)
        {
            List<object> list = new List<object>();
            foreach (var item in param)
            {
                list.Add(item);
            }
            string sqlId = StringHandler.UpperToUnderBarByPattern(codeHelpType.ToString().Replace("Get", ""));
            return FindList(sqlId, list);
        }

        public static DataTable FindList(string sqlId)
        {
            return FindList(sqlId, null);
        }
        public static DataTable FindList(string sqlId, object parameter)
        {
            if (parameter == null)
                return FindList(sqlId, null);
            else
                return FindList(sqlId, new List<object> { parameter });
        }
        public static DataTable FindList(string sqlId, List<object> parameters)
        {
            return GetData(sqlId, parameters);
        }

        #endregion

        #region FindData (텍스트박스 코드검색용)

        public static object FindData(CodeHelpTypeEnum codeHelpType)
        {
            return FindData(codeHelpType, null);
        }
        public static object FindData(CodeHelpTypeEnum codeHelpType, List<object> parameters, bool isParaRegFormShow = false, bool isParaSearchTextRequire = false)
        {
            isRegFormShow = isParaRegFormShow;
            isSearchTextRequire = isParaSearchTextRequire;
            string sqlId = StringHandler.UpperToUnderBarByPattern(codeHelpType.ToString().Replace("Get", ""));
            return FindData(sqlId, parameters);
        }

        public static object FindDataMultiSelect(CodeHelpTypeEnum codeHelpType, List<object> parameters, bool isParaRegFormShow = false, bool isParaSearchTextRequire = false)
        {
            isRegFormShow = isParaRegFormShow;
            isSearchTextRequire = isParaSearchTextRequire;
            string sqlId = StringHandler.UpperToUnderBarByPattern(codeHelpType.ToString().Replace("Get", ""));
            return FindData(sqlId, parameters, true);
        }

        public static object FindData(string sqlId)
        {
            return FindData(sqlId, null);
        }
        public static object FindData(string sqlId, object param1)
        {
            List<object> parameters = new List<object>();
            parameters.Add(param1);
            return FindData(sqlId, parameters);
        }
        public static object FindData(string sqlId, object param1, object param2)
        {
            List<object> parameters = new List<object>();
            parameters.Add(param1);
            parameters.Add(param2);
            return FindData(sqlId, parameters);
        }
        public static object FindData(string sqlId, object param1, object param2, object param3)
        {
            List<object> parameters = new List<object>();
            parameters.Add(param1);
            parameters.Add(param2);
            parameters.Add(param3);
            return FindData(sqlId, parameters);
        }
        public static object FindData(string sqlId, object param1, object param2, object param3, object param4)
        {
            List<object> parameters = new List<object>();
            parameters.Add(param1);
            parameters.Add(param2);
            parameters.Add(param3);
            parameters.Add(param4);
            return FindData(sqlId, parameters);
        }
        public static object FindData(string sqlId, object param1, object param2, object param3, object param4, object param5)
        {
            List<object> parameters = new List<object>();
            parameters.Add(param1);
            parameters.Add(param2);
            parameters.Add(param3);
            parameters.Add(param4);
            parameters.Add(param5);
            return FindData(sqlId, parameters);
        }
        public static object FindData(string sqlId, List<object> parameters, bool isMultiSelect = false)
        {

            int totalRows = 0;
            DataTable dtData = null;
            try
            {
                if (sqlId.Contains("PRDT_ITEM") && sqlId != "PRDT_ITEM_BY_MD")
                {
                    object paramFindType = null;
                    object paramDwgpCd = null;
                    object paramWhCd = null;
                    object paramCustCd = null;
                    object paramFindText = null;
                    object paramEopurYn = null;
                    object paramStockYn = null;

                    if (parameters.Count == 1)
                    {
                        paramFindType = null;
                        paramFindText = parameters[0];
                    }
                    else if (parameters.Count == 2)
                    {
                        paramFindType = null;
                        paramDwgpCd = parameters[0];
                        paramFindText = parameters[1];
                    }
                    else if (parameters.Count == 3)
                    {
                        paramFindType = "S";
                        paramDwgpCd = parameters[0];
                        paramWhCd = parameters[1];
                        paramFindText = parameters[2];
                    }
                    else if (parameters.Count == 4)
                    {
                        paramFindType = "S";
                        paramDwgpCd = parameters[0];
                        paramWhCd = parameters[1];
                        paramCustCd = parameters[2];
                        paramFindText = parameters[3];
                    }

                    return FindProducts(paramFindType, paramDwgpCd, paramWhCd, paramCustCd, paramFindText, paramEopurYn, paramStockYn);
                }
                else
                {
                    if (IsParameterCheck(parameters))
                    {
                        //서버에서 자료를 요청한다.
                        dtData = GetData(sqlId, parameters, out totalRows);

                        if (sqlId != "CD6010M_FAX" && sqlId != "CD6010M_EMAIL") // 조회성 팝업창일 경우 무조건 열기
                        {
                            //수신한 자료의 건수가 1이면 데이터를 리턴하고 종료
                            if ((dtData != null) && (dtData.Rows.Count == 1))
                            {
                                DataParam p = new DataParam();
                                foreach (DataColumn col in dtData.Columns)
                                {
                                    p.SetValue(col.ColumnName, dtData.Rows[0][col.ColumnName]);
                                }
                                return p;
                            }
                        }
                    }

                    bool isReturnRegFormShow = false;
                    //수신한 자료가 없거나 1이 아니면 검색창을 띄운다.
                    object dataParam = ShowForm(sqlId, parameters, dtData, totalRows, ref isReturnRegFormShow, isMultiSelect);
                    if (isReturnRegFormShow)
                    {
                        return true;
                    }
                    else
                    {
                        return dataParam;
                    }
                }
            }
            catch (Exception ex)
            {
                throw (ex);
            }
        }

        #endregion

        #region FindProducts

        /// <summary>
        /// 상품코드검색
        /// </summary>
        /// <param name="findType">검색구분(null:전체(default), S: 매출상품, N: 비매출상품, A: A/S상품)</param>
        /// <param name="dwgpCd">회사코드</param>
        /// <param name="whCd">창고코드</param>
        /// <param name="custCd">거래처코드</param>
        /// <param name="findText">검색어</param>
        /// <param name="eopurYn">단종여부(Y, N(default))</param>
        /// <param name="stockYn">재고여부(Y, N(default))</param>
        /// <param name="purTp">구매유형(V:벤더, M:시장, default(null))</param>
        /// <param name="invTp">재고유형(0:유통, 1:빅딜, 2:A/S, 3:판촉(비매출), default(0+1))</param>
        /// <param name="conTp">재고상태(0:양품(default), 1:불량, 2:리퍼, 3:DOA)</param>
        /// <returns>DataParam 객체</returns>
        public static object FindProducts(object findType, object dwgpCd, object whCd, object custCd = null, object findText = null, object eopurYn = null, object stockYn = null, object purTp = null, object invTp = null, object conTp = null)
        {
            return null;
        }
        #endregion

        #region ShowForm
        private static object ShowForm(string sqlId, List<object> parameters, DataTable dt, int totalRows, ref bool isReturnRegFormShow, bool isMultiSelect = false)
        {
            try
            {
                CodeHelpParam param = new CodeHelpParam();
                using (DataTable dtInfo = GetData("CODE_HELP_INFO", new List<object> { GlobalVar.CorpCd, sqlId }))
                {
                    if (dtInfo == null)
                    {
                        MsgBox.Show("코드검색정보가 없으므로 계속 진행할 수 없습니다.");
                        return null;
                    }

                    DataRow row = dtInfo.Rows[0];
                    param.CodeHelpId = Convert.ToInt32(row["CODE_HELP_ID"]);
                    param.CodeHelpName = row["CODE_HELP_NM"].ToString();
                    param.SqlId = row["SQL_ID"].ToString();
                    param.SpName = row["SP_NAME"].ToString();
                    param.SqlParams = row["SQL_PARAMS"].ToString();
                    param.FormTitle = row["FORM_TITLE"].ToString();
                    param.FormWidth = Convert.ToInt32(row["FORM_WIDTH"]);
                    param.FormHeight = Convert.ToInt32(row["FORM_HEIGHT"]);
                    param.DispFields = row["DISP_FIELDS"].ToString();
                    param.IsFindText = (row["IS_FIND_TEXT"].ToString().Equals("Y")) ? true : false;
                    param.IsUseYn = (row["IS_USE_YN"].ToString().Equals("Y")) ? true : false;
                    param.IsPaging = (row["IS_PAGING"].ToString().Equals("Y")) ? true : false;
                    param.IsTree = (row["IS_TREE"].ToString().Equals("Y")) ? true : false;
                    param.KeyField = row["KEY_FIELD"].ToString();
                    param.PidField = row["PID_FIELD"].ToString();
                    param.RootValue = row["ROOT_VALUE"].ToString();
                }

                //파라미터체크(건수조정 및 파라미터 전달)
                param.Parameters = new List<object>();
                List<object> paramList = GetParameters(param.SqlParams);
                if (paramList != null)
                {
                    for (int i = 0; i < paramList.Count; i++)
                    {
                        if (parameters == null || i >= parameters.Count)
                            param.Parameters.Add(null);
                        else
                        {
                            param.Parameters.Add(parameters[i]);
                        }
                    }
                }
                //param.Parameters = parameters;


                DataParam returnValue = null;
                List<DataParam> returnValues = null;
                if (param.IsTree)
                {
                    using (CodeHelpTreeForm form = new CodeHelpTreeForm())
                    {
                        form.Text = param.FormTitle;
                        form.Width = param.FormWidth;
                        form.Height = param.FormHeight;
                        form.KeyFieldName = param.KeyField;
                        form.ParentFieldName = param.PidField;
                        form.RootValue = param.RootValue;
                        form.CodeHelpParamData = param;

                        form.SetData(dt);

                        if (form.ShowDialog() == DialogResult.OK)
                        {
                            returnValue = form.ReturnData;
                        }
                    }
                }
                else
                {
                    using (CodeHelpGridForm form = new CodeHelpGridForm())
                    {
                        form.isMultiSelect = isMultiSelect;
                        form.Text = param.FormTitle;
                        form.isSearchTextRequire = isSearchTextRequire;
                        form.Width = param.FormWidth;
                        form.Height = param.FormHeight;
                        form.CodeHelpParamData = param;
                        form.SetData(dt, totalRows);

                        if (isRegFormShow && (dt == null || dt.Rows.Count == 0))
                        {
                            isReturnRegFormShow = true;
                        }
                        else
                        {
                            if (form.ShowDialog() == DialogResult.OK)
                            {
                                if (form.ReturnDatas != null && form.ReturnDatas.Count > 0)
                                {
                                    returnValues = form.ReturnDatas;
                                }
                                else
                                {
                                    returnValue = form.ReturnData;
                                }

                            }
                        }

                    }
                }

                if (returnValues != null)
                {
                    return returnValues;
                }
                else
                {
                    return returnValue;
                }
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
                return null;
            }
        }
        #endregion

        #region DataTable GetData(string sqlId, List<object> paramList, out int totalRows)
        public static DataTable GetData(string sqlId, List<object> paramList)
        {
            int totalRows = 0;
            return GetData(sqlId, paramList, out totalRows);
        }
        public static DataTable GetData(string sqlId, List<object> paramList, out int totalRows)
        {
            return GetData(sqlId, null, paramList, out totalRows);
        }
        public static DataTable GetData(string sqlId, DataParam param, List<object> paramList, out int totalRows)
        {
            DataResult res = null;
            totalRows = 0;
            try
            {
                res = (new CodeHelpClient()).GetData(sqlId, param, paramList);
                if (!res.IsError)
                {
                    if (res.Data != null)
                    {
                        //총건수 구하기
                        if (res.GetData(0) != null && res.GetData(0).Rows.Count > 0 && res.GetData(0).Columns.Contains("TOTAL_CNT"))
                        {
                            //totalRows = Convert.ToInt32(res.GetData(1).Rows[0][0]);
                            totalRows = Convert.ToInt32(res.GetData(0).Rows[0]["TOTAL_CNT"]);

                        }
                        return res.GetData(0);
                    }
                    else
                    {
                        return null;
                    }
                }
                else
                {
                    MsgBox.ErrorShow(res.Message, res.ErrorObject);
                    return null;
                }
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
                return null;
            }
            finally
            {
                if (res != null) { res.Dispose(); res = null; }
            }
        }
        #endregion

        #region Create Parameters
        private static List<object> GetParameters(string sqlParams)
        {
            if (String.IsNullOrEmpty(sqlParams.Trim()))
                return null;

            List<object> parameters = new List<object>();
            string[] ps = sqlParams.Split(',');
            if (ps != null)
            {
                foreach (string psItem in ps)
                {
                    if (!String.IsNullOrEmpty(psItem))
                        parameters.Add(psItem.Trim());
                }
                return parameters;
            }
            else
            {
                return null;
            }
        }

        #endregion

        #region IsParameterCheck
        private static bool IsParameterCheck(List<object> parameters)
        {
            if (parameters == null)
                return false;

            bool isReturn = false;
            foreach (object val in parameters)
            {
                if (val != null && !String.IsNullOrEmpty(val.ToString()))
                {
                    isReturn = true;
                    break;
                }
            }
            return isReturn;
        }
        #endregion
    }
}
