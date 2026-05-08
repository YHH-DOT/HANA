
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Dynamic;

using DevExpress.XtraLayout;

using GMINMES.Models;
using GMINMES.View.Helper;
using GMINMES.Win.Utils;
using GMINMES.Win.Comm.HttpClients;
using GMINMES.Util;
using GMINMES.Util.Variables;
using GMINMES.Util.Handler;


namespace GMINMES.View.Handler
{
    public static class DomainResourceHandler
    {
        private static DataTable GetData(string domainType, string cultureId)
        {
            DataRequest req = null;
            DataResult res = null;

            try
            {
                DataTable dtParams = (new DataParam()
                {
                    {"R_CORP_CD", GlobalVar.CorpCd},
                    {"V_DOMAIN_TYPE", domainType},
                    {"V_CULTURE_ID", cultureId},
                    {"V_FIND_TEXT", ""}
                }).GetDictionaryToDataTable();

                req = new DataRequest();
                dynamic sendValue = new ExpandoObject();
                sendValue.USP_MM000030L10_R10 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = (new ProcHttpClient()).Execute(req);
                if (!res.IsError)
                {
                    return res.GetData(0);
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
                if (req != null) { req.Dispose(); req = null; }
                if (res != null) { res.Dispose(); res = null; }
            }


        }

        public static void SetData(string cultureId)
        {
            try
            {
                //필드명 읽어오기
                using (DataTable dt1 = GetData("0", cultureId))
                {
                    if (dt1 != null && dt1.Rows.Count > 0)
                    {
                        foreach (DataRow dr in dt1.Rows)
                        {
                            DomainResource.SetFieldName(dr["DOMAIN_FIELD"].ToString(), dr["DOMAIN_VALUE"].ToString());
                        }
                    }
                }

                //메시지명 읽어오기
                using (DataTable dt2 = GetData("1", cultureId))
                {
                    if (dt2 != null && dt2.Rows.Count > 0)
                    {
                        foreach (DataRow dr in dt2.Rows)
                        {
                            DomainResource.SetMessageName(dr["DOMAIN_FIELD"].ToString(), dr["DOMAIN_VALUE"].ToString());
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }

        public static string GetFieldName(string key)
        {
            string ret = DomainResource.GetFieldName(key);
            if (String.IsNullOrEmpty(ret))
                ret = key;
            return ret;
        }

        public static string GetFieldNamePascal(string pascalkey)
        {
            pascalkey = StringHandler.UpperToUnderBarByPattern(pascalkey);

            string ret = DomainResource.GetFieldName(pascalkey);
            if (String.IsNullOrEmpty(ret))
                ret = pascalkey;
            return ret;
        }

        public static void SetFieldName(string key, string value)
        {
            DomainResource.SetFieldName(key, value);
        }

        public static string GetMessageName(string key)
        {
            key = StringHandler.UpperToUnderBarByPattern(key);

            string ret = DomainResource.GetMessageName(key);
            if (string.IsNullOrEmpty(ret))
                ret = key;
            return ret;
        }

        public static void SetMessageName(string key, string value)
        {
            DomainResource.SetMessageName(key, value);
        }

        public static void SetItemName(LayoutControlItem item)
        {
            string itemName = ((LayoutControlItem)item).Name.Replace("lcItem", "").Replace("lcField", "");
            itemName = StringHandler.UpperToUnderBarByPattern(itemName);
            itemName = GetFieldName(itemName);
            item.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            item.Text = itemName + ":";
        }
    }
}
