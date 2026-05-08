#region DocumentInfomation
/*
 * File			: FormHelper
 * Created		: 2018.12.24
 * Last Updated : 2018.12.24
 * Author		: Yoo byoungnam
 * Description  : 폼을 액세스하는 공통 라이브러리
 * Version		: 1.1.0.1
 
 * Environment  : MS Visual Studio 2017
 * Revisions    :
 * ----------------------------------------------------------------------
 * Updated by     Date     Release     Description
 * ----------------------------------------------------------------------
 */
#endregion

using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using GMINMES.Models;
using GMINMES.Win.Comm.HttpClients;
using GMINMES.Win.Utils;
using GMINMES.View.Bases;
using GMINMES.View.Interfaces;
using GMINMES.View.Models;

namespace GMINMES.View.Helper
{
    public static class FormHelper
    {
        //---------------------------------------------------------------------
        // 폼을 오픈한다.
        // 메뉴ID로 서버에서 정보를 로딩하여 폼을 생성한다.
        //---------------------------------------------------------------------
        public static void OpenForm(object id, Image tabImage)
        {
            try
            {
                //서버에서 폼정보를 받아온다.
                DataTable dt = GetFormInfoData(id);
                if (dt == null)
                {
                    throw new Exception("서버에서 폼정보를 받아올 수 없습니다.");
                }                                

                NavMenuItem menuItem = new NavMenuItem() 
                { 
                    //MenuId = Convert.ToInt32(dt.Rows[0]["MNU_ID"]),
                    MenuId = dt.Rows[0]["MNU_ID"].ToString(),
                    MenuName = dt.Rows[0]["MNU_NM"].ToString(),
                    //ViewId = Convert.ToInt32(dt.Rows[0]["VIEW_ID"]), 
                    ViewId = dt.Rows[0]["VIEW_ID"].ToString(),
                    ViewName = dt.Rows[0]["VIEW_NM"].ToString(), 
                    Assembly = dt.Rows[0]["ASSEMBLY"].ToString(), 
                    Namespace = dt.Rows[0]["NM_SPACE"].ToString(), 
                    Instance = dt.Rows[0]["INSTANCE"].ToString(), 
                    LargeImage = dt.Rows[0]["LARGE_ICON"].ToString(), 
                    SmallImage = dt.Rows[0]["SMALL_ICON"].ToString(),
                    Permission = Convert.ToInt32(dt.Rows[0]["PERMISSION"])
                };

                int permission = menuItem.Permission;

                //권한체크
                if (permission < -400)
                {
                    throw new Exception(String.Format("사용자 권한이 설정되지 않았습니다.{0}메뉴를 사용할 수 없습니다.", Environment.NewLine));
                }
                else if (permission < -300)
                {
                    throw new Exception(String.Format("사용자 권한그룹이 미설정되었으며 상속받을 사용자그룹에 등록되지 않았습니다.{0}메뉴를 사용할 수 없습니다.", Environment.NewLine));
                }
                else if (permission < -200)
                {
                    throw new Exception(String.Format("화면에 대한 권한이 부여되지 않았습니다.{0}메뉴를 사용할 수 없습니다.", Environment.NewLine));
                }
                else if (permission < -100)
                {
                    throw new Exception(String.Format("모듈에 대한 사용권한이 없습니다.{0}메뉴를 사용할 수 없습니다.", Environment.NewLine));
                }
                else if (permission < 0)
                {
                    throw new Exception(String.Format("메뉴정보에 화면정보가 연결되지 않았습니다.{0}메뉴를 사용할 수 없습니다.", Environment.NewLine));
                }

                //폼이 생성되었는지 검사
                if (IsLoadedForm(menuItem.Instance))
                {
                    GetParentForm(menuItem.Instance).Show();
                    return;
                }

                //폼생성
                BaseForm form = (BaseForm)CreateForm(menuItem.Assembly, menuItem.Namespace, menuItem.Instance);
                if (form == null)
                {
                    throw new Exception("폼이 생성되지 않았습니다." + Environment.NewLine + Environment.NewLine +
                                "어셈블리: " + menuItem.Assembly +
                                "네임스페이스: " + menuItem.Namespace +
                                "인스턴스명: " + menuItem.Instance);
                }

                form.Text = menuItem.MenuName;
                form.NavMenuItemData = menuItem;
                form.TabImage = tabImage;
                form.MainView = String.Empty;
                form.MdiParent = GetParentForm("MainForm");
                form.Show();

            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }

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
        // 폼을 생성한다.
        //---------------------------------------------------------------------
        #region CreateForm
        public static Form CreateForm(string assemblyName, string namespaceName, string instanceName)
        {
            try
            {
                if (String.IsNullOrEmpty(assemblyName) || String.IsNullOrEmpty(namespaceName) || String.IsNullOrEmpty(instanceName))
                    return null;

                Assembly assembly = null;
                //if (Assembly.GetExecutingAssembly().Equals(Assembly.LoadFrom(@"" + assemblyName)))
                //    assembly = Assembly.GetExecutingAssembly();
                //else
                    assembly = Assembly.LoadFrom(String.Format(@"{0}\{1}", Application.StartupPath, assemblyName));

                return (BaseForm)assembly.CreateInstance(String.Format("{0}.{1}", namespaceName, instanceName));
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
                return null;
            }
        }
        #endregion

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
        #region IsChildForm
        public static bool IsChildForm(string formName)
        {
			try
			{
				if (Application.OpenForms.Count > 0)
				{
					foreach (Form form in Application.OpenForms)
					{
						if (!String.IsNullOrEmpty(((IBaseForm)form).MainParent) && ((IBaseForm)form).MainParent.Equals(formName))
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
        #endregion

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