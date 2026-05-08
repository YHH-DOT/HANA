
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Dynamic;
using System.Data;

using GMINMES.Util;
using GMINMES.Models;
using GMINMES.Models.Helper;
using GMINMES.View.Bases;
using GMINMES.Win.Utils;
using GMINMES.Win.Comm.HttpClients;
using GMINMES.View.Helper;
using GMINMES.View.Enums;

namespace GMINMES.View.Functions
{
	public static class CommonDataLoad
	{
		public static DataParam GetCurrentCrdtLimit(object deptCd, object custCd, object crdtTp)
		{
			DataRequest req = null;
			DataResult res = null;

			DataParam returnParam = (new DataParam()
						{
							{"NEW_LIMIT_AMT", 0},
							{"COL_LIMIT_AMT", 0},
							{"CVC_LIMIT_AMT", 0},
							{"SPC_LIMIT_AMT", 0},
							{"TMP_LIMIT_AMT", 0},
							{"TOT_LIMIT_AMT", 0},
							{"REM_LIMIT_AMT", 0},
							{"EXT_LIMIT_AMT", 0},
							{"CAN_LIMIT_AMT", 0}
						});

			try
			{
				req = new DataRequest();

				DataTable dtParams = (new DataParam() { 
					{ "DEPT_CD", deptCd },
					{ "CUST_CD", custCd },
					{ "CRDT_TP", crdtTp }
				}).GetDictionaryToDataTable()
				  .DataTableColumnInputData("REG_DWGP_CD", GlobalVar.CorpCd)
				  .DataTableColumnInputData("REG_EMP_NO", GlobalVar.EmpNo);

				dynamic sendValue = new ExpandoObject();
				sendValue.USP_SELECT_CRDT_LIMIT_DATA_CURRENT = dtParams;
				req.ProcParam.sendValue = sendValue;
				res = ServerProcRequest(req);
				if (!res.IsError)
				{
					if (res.Data != null && res.GetData(0) != null && res.GetData(0).Rows.Count > 0)
					{
						DataRow row = res.GetData(0).Rows[0];

						returnParam.SetValue("NEW_LIMIT_AMT", row["NEW_LIMIT_AMT"]);
						returnParam.SetValue("COL_LIMIT_AMT", row["COL_LIMIT_AMT"]);
						returnParam.SetValue("CVC_LIMIT_AMT", row["CVC_LIMIT_AMT"]);
						returnParam.SetValue("SPC_LIMIT_AMT", row["SPC_LIMIT_AMT"]);
						returnParam.SetValue("TMP_LIMIT_AMT", row["TMP_LIMIT_AMT"]);
						returnParam.SetValue("TOT_LIMIT_AMT", row["TOT_LIMIT_AMT"]);
						returnParam.SetValue("REM_LIMIT_AMT", row["REM_LIMIT_AMT"]);
						returnParam.SetValue("EXT_LIMIT_AMT", row["EXT_LIMIT_AMT"]);
						returnParam.SetValue("CAN_LIMIT_AMT", row["CAN_LIMIT_AMT"]);
					}
				}
				else
				{
					MsgBox.ErrorShow(res.Message, res.ErrorObject);
				}
				return returnParam;
			}
			catch(Exception ex)
			{
				MsgBox.ErrorShow(ex);
				return returnParam;
			}
			finally
			{
				if (res != null) { res.Dispose(); res = null; }
				if (req != null) { req.Dispose(); req = null; }
			}
		}

		public static DataResult ServerProcRequest(DataRequest request)
		{
			try
			{
				return (new ProcHttpClient()).Execute(request);
			}
			catch (Exception ex)
			{
				throw (ex);
			}
		}

	    public static ReturnData ProcCall(List<SendDataV2> para)
	    {
	        using (ReturnData returnData = new ReturnData())
	        {
	            DataRequest req = null;
	            DataResult res = null;
	            try
	            {
	                req = new DataRequest();

	                req.ProcParam.sendValueV2 = para;
	                res = ServerProcRequest(req);

	                if (!res.IsError)
	                {
	                    if (res.Data == null || res.Data.GetData(0) == null && res.Data.GetData(0).Rows.Count < 1)
	                    {
	                        returnData.success = false;
	                    }
	                    else
	                    {
	                        returnData.errorMessages = res.Data.GetDataErrorMessage(null, true);
	                        returnData.data = res.Data;
	                        if (returnData.errorMessages.Count == 0)
	                        {
	                            returnData.success = true;
	                        }
	                        else
	                        {
	                            returnData.success = false;
	                        }
	                    }
	                }
	                else
	                {
	                    returnData.success = false;
	                }
	            }
	            catch (Exception ex)
	            {
	                returnData.success = false;
	            }
	            finally
	            {
	                if (req != null) { req.Dispose(); req = null; }
	                if (res != null) { res.Dispose(); res = null; }
	            }

	            if (!returnData.success && returnData.errorMessages != null && returnData.errorMessages.Count > 0)
	            {
	                returnData.errorMessage = string.Join(Environment.NewLine, returnData.errorMessages);
	            }

	            return returnData;
	        }
	    }
    }
}
