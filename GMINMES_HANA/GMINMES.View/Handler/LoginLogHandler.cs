
using System;
using GMINMES.Models;
using GMINMES.View.Helper;
using GMINMES.Win.Comm.HttpClients;
using GMINMES.Win.Utils;

namespace GMINMES.View.Handler
{
	public static class LoginLogHandler
	{
		public static void SaveLogout()
		{
			DataRequest req = null;
			DataResult res = null;

			try
			{
				req = new DataRequest();
				req.ServiceId = "MainBLL";
				req.ProcId = "UpdateLoginLog";
				req.SqlId = "Update";
				req.SetParam("USER_ID", GlobalVar.UserId);
				req.SetParam("LOGIN_ID", GlobalVar.LoginId);
				req.SetParam("IP_ADDR", GlobalVar.IpAddr);

				res = (new MainClient()).Execute(req);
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
	}
}
