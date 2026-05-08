#region Header
//-----------------------------------------------------------------------------
// Class Name   : FormHelper
// Description  : 폼을 액세스하는 공통 라이브러리
// Created By   : 2013.12.06 Woo Jong Ho
//-----------------------------------------------------------------------------
#endregion

using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using GMINPOP.Models;
using GMINPOP.Win.Comm.HttpClients;
using GMINPOP.Win.Utils;
using GMINPOP.View.Bases;
using GMINPOP.View.Interfaces;
using GMINPOP.View.Models;

namespace GMINPOP.View.Helper
{
    public static class FormHelper
    {
        //---------------------------------------------------------------------
        // 폼정보를 서버에 요청하여 정보를 받아온다.
        //---------------------------------------------------------------------
        public static DataTable GetFormInfoData(object id)
        {
            DataRequest req = null;
            DataResult res = null;

            try
            {
                req = new DataRequest();
                req.ServiceId = "MainBLL";
                req.ProcId = "GetFormInfoData";
                req.SqlId = "Select";
                req.SetParam("USER_ID", GlobalVar.UserId);
                req.SetParam("MNU_ID", id);

                res = (new MainClient()).Execute(req);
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

        //---------------------------------------------------------------------
        // 어셈블리 정보로 컨트롤을 생성한다.
        //---------------------------------------------------------------------
        #region CreateControl
        public static Control CreateControl(string assemblyName, string namespaceName, string instanceName)
        {
            try
            {
                Assembly viewAssembly = Assembly.LoadFile(String.Format("{0}\\{1}", Application.StartupPath, assemblyName));
                Type viewType = viewAssembly.GetType(String.Format("{0}.{1}", namespaceName, instanceName));
                object viewObject = Activator.CreateInstance(viewType);
                return (Control)viewObject;
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
                return null;
            }
        }
        #endregion

        //---------------------------------------------------------------------
        // IsLoadedForm : Application에서 로드된 폼에 대한 정보
        //---------------------------------------------------------------------
        #region IsLoadedForm
        public static bool IsLoadedForm(string formName)
        {
			try
			{
				if (Application.OpenForms.Count > 0)
				{
					foreach (Form form in Application.OpenForms)
					{
						if (form.Name.Equals(formName))
							return true;
					}
				}
				return false;
			}
			catch(Exception ex)
			{
				MsgBox.ErrorShow(ex);
				return false;
			}
        }
        #endregion

        //---------------------------------------------------------------------
        // IsChildForm : 파라미터로 전달된 폼으로 부모폼을 구성하고 있는 차일드 폼이 있는지 검사
        //---------------------------------------------------------------------
   //     #region IsChildForm
   //     public static bool IsChildForm(string formName)
   //     {
			//try
			//{
			//	if (Application.OpenForms.Count > 0)
			//	{
			//		foreach (Form form in Application.OpenForms)
			//		{
			//			if (!String.IsNullOrEmpty(((IBaseForm)form).MainParent) && ((IBaseForm)form).MainParent.Equals(formName))
			//				return true;
			//		}
			//	}
			//	return false;
			//}
			//catch (Exception ex)
			//{
			//	MsgBox.ErrorShow(ex);
			//	return false;
			//}
   //     }
   //     #endregion

        //---------------------------------------------------------------------
        // GetParentForm : 차일드폼에서 부모폼의 이름으로 해당 폼을 반환
        //---------------------------------------------------------------------
        #region GetParentForm
        public static Form GetParentForm(string formName)
        {
			try
			{
				return Application.OpenForms[formName];
			}
			catch
			{
				return null;
			}
        }
        #endregion
    }
}