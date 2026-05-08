using GMINMES.Models;
using GMINMES.View.Helper;
using GMINMES.Win.Comm.HttpClients;
using GMINMES.Win.Utils;
using System;

using System.Dynamic;
using System.Data;
using GMINMES.Util;



namespace GMINMES.View.Handler
{
    public static class FormOpenLogHandler
    {
        /// <summary>
        /// 즐겨찾기추가
        /// 메뉴의 오픈정보를 저장한다.
        /// </summary>
        public static void InsertFavorite(string menuId)
        {
            if (menuId == "")
                return;

            DataRequest req = null;
            DataResult res = null;

            try
            {
                req = new DataRequest();

                DataParam data = new DataParam();
                data.Add("USER_ID", GlobalVar.UserId);
                data.Add("MNU_ID", menuId);
                data.Add("R_CRUD", "I10");

                DataTable dtParams = (data as DataParam).GetDictionaryToDataTable().SetParaRename();

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_MM000500L10_A10 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = (new ProcHttpClient()).Execute(req);


                //req = new DataRequest();
                //req.ServiceId = "MainBLL";
                //req.ProcId = "InsertFavorite";
                //req.SqlId = "Insert";
                //req.SetParam("USER_ID", GlobalVar.UserId);
                //req.SetParam("MNU_ID", menuId);

                //res = (new MainClient()).Execute(req);
                if (res.IsError)
                {
                    MsgBox.ErrorShow(res.Message, res.ErrorObject);
                }
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
            finally
            {
                if (req != null) { req.Dispose(); req = null; }
                if (res != null) { res.Dispose(); res = null; }
            }
        }

        /// <summary>
        /// 폼오픈정보에 종료일시에 대한 정보를 업데이트한다.
        /// 폼오픈정보에서 상태값이 0인 데이터는 모두 업데이트한다.
        /// </summary>
		public static void UpdateFavorite(string menuId)
        {
            if (menuId == "")
                return;

            DataRequest req = null;
            DataResult res = null;

            try
            {
                //req = new DataRequest();
                //req.ServiceId = "MainBLL";
                //req.ProcId = "UpdateFavorite";
                //req.SqlId = "Update";
                //req.SetParam("USER_ID", GlobalVar.UserId);
                //req.SetParam("MNU_ID", menuId);

                //res = (new MainClient()).Execute(req);
                //if (res.IsError)
                //{
                //    MsgBox.ErrorShow(res.Message, res.ErrorObject);
                //}






            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
            finally
            {
                if (req != null) { req.Dispose(); req = null; }
                if (res != null) { res.Dispose(); res = null; }
            }
        }
    }
}
