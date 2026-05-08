using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using System.Drawing;
using System.Reflection;
using System.Data;

using DevExpress.XtraEditors;
using DevExpress.XtraBars;
using DevExpress.Utils;
using DevExpress.XtraSplashScreen;
using DevExpress.XtraLayout;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;

using GMINMES.View.Interfaces;
using GMINMES.View.Models;
using GMINMES.View.Helper;
using GMINMES.View.Enums;
using GMINMES.Win.Utils;
using GMINMES.Win.Utils.Enums;
using GMINMES.Util.Handler;
using GMINMES.View.Handler;
using GMINMES.Models;
using GMINMES.Win.Comm.HttpClients;
using GMINMES.View.Controls;
using GMINMES.View.UserControls;
using GMINMES.View.GridControls;
using GMINMES.Util.Resources;
using GMINMES.Util;

namespace GMINMES.View.Bases
{
    [ToolboxItem(false)]
	public partial class BaseUserControl : UserControl
	{
		#region Member
		//편집모드(List, New, Modify)
		private EditModeEnum mEditMode = EditModeEnum.List;
		/// <summary>
		/// 편집모드(List, New, Modify)
		/// </summary>
		public EditModeEnum EditMode
		{
			get { return this.mEditMode; }
			set
			{
				this.mEditMode = value;
			}
		}
		private object mParamData = null;
		public object ParamData
		{
			get { return this.mParamData; }
			set { this.mParamData = value; }
		}
		public enum ValiType
		{
			Require
			, NotZero
		}
		//에디터 폼의 경우 변경된 건수를 기록함
		private int mChangedDataCount = 0;
		/// <summary>
		/// 폼의 데이터 변경 건수(누적)
		/// </summary>
		public int ChangedDataCount
		{
			get { return this.mChangedDataCount; }
			set { this.mChangedDataCount = value; }
		}

		//자동재조회여부
		private bool mIsAutoRefresh = true;
		private bool mIsLoaded = false;
		/// <summary>
		/// 로딩완료여부
		/// </summary>
		public bool IsLoaded
		{
			get { return this.mIsLoaded; }
			private set { this.mIsLoaded = value; }
		}
		#endregion

		public BaseUserControl()
		{
			InitializeComponent();
		}

		#region 화면내장메시지박스 연결함수

		/// <summary>
		/// 메시지박스 보이기
		/// </summary>
		/// <param name="msg"></param>
		public void ShowMsgBox(string msg)
		{
			MsgBox.Show(msg);
		}

		/// <summary>
		/// 에러 메시지박스 보이기(오류객체)
		/// </summary>
		/// <param name="ex"></param>
		public void ShowErrBox(Exception ex)
		{
			MsgBox.ErrorShow(ex);
		}

		/// <summary>
		/// 에러 메시지박스 보이기(문자열)
		/// </summary>
		/// <param name="msg"></param>
		public void ShowErrBox(string msg)
		{
			MsgBox.ErrorShow(msg);
		}

		public void ShowErrBox(string msg, Exception ex)
		{
			MsgBox.ErrorShow(msg, ex);
		}
		#endregion

		protected virtual void SetFieldNames()
		{
			try
			{
				this.SuspendLayout();
				if (this.Controls.Count > 0)
				{
					foreach (Control control in this.Controls)
					{
						if (control.GetType() == typeof(LayoutControl) || control.GetType() == typeof(GMINMES.View.Controls.LayoutControlEx))
						{
							LayoutControl lc = (LayoutControl)control;
							lc.BeginUpdate();
							SetFieldNames(lc);
							lc.EndUpdate();
						}
					}
				}
				this.ResumeLayout(true);
			}
			catch (Exception ex)
			{
				ShowErrBox(ex);
			}
		}

		private void SetFieldNames(LayoutControl control)
		{
			try
			{
				if (control.Items.Count > 0)
				{
					foreach (var item in control.Items)
					{
						if (item.GetType() == typeof(LayoutControlItem) && (((LayoutControlItem)item).Name.ToLower().Contains("lcitem") || ((LayoutControlItem)item).Name.ToLower().Contains("lcfield")))
						{
							((LayoutControlItem)item).AppearanceItemCaption.TextOptions.HAlignment = HorzAlignment.Far;
							((LayoutControlItem)item).AppearanceItemCaption.TextOptions.VAlignment = VertAlignment.Center;

							string itemName = ((LayoutControlItem)item).Name.Replace("lcItem", "").Replace("lcField", "");
							itemName = StringHandler.UpperToUnderBarByPattern(itemName);
							//string itemText = ResourceHandler.GetColumnCaption(itemName);
							string itemText = DomainResourceHandler.GetFieldName(itemName);
							if (String.IsNullOrEmpty(itemText))
								itemText = itemName;

							if (((LayoutControlItem)item).Tag != null && ((LayoutControlItem)item).Tag.GetType() == typeof(bool) && (bool)((LayoutControlItem)item).Tag == true)
							{
								((LayoutControlItem)item).Text = "*" + itemText + ":";
							}
							else
							{
								((LayoutControlItem)item).Text = itemText + ":";
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				ShowErrBox(ex);
			}
		}

		#region ServerRequest : HttpClient를 통한 서버요청 공통 메서드
		protected virtual DataResult ServerRequest(DataRequest request)
		{
			try
			{
				return (new HttpClientMain()).Execute(request);
			}
			catch (Exception ex)
			{
				throw (ex);
			}
		}
		protected virtual DataResult ServerRequest(string serviceId, string procId, string sqlId, DataParam param)
		{
			DataRequest req = null;
			try
			{
				req = new DataRequest()
				{
					ServiceId = serviceId,
					ProcId = procId,
					SqlId = sqlId,
					Param = param
				};
				return ServerRequest(req);
			}
			catch (Exception ex)
			{
				throw (ex);
			}
			finally
			{
				if (req != null) { req.Dispose(); req = null; }
			}
		}
		protected virtual DataResult ServerProcRequest(DataRequest request)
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
		protected virtual DataResult ServerProcRequest(string spName, DataParam param)
		{
			DataRequest req = null;
			try
			{
				req = new DataRequest();
				req.ServiceId = "ProcBDL";
				req.ProcId = spName;
				req.SqlId = "Select";
				req.Param = param;

				return (new ProcHttpClient()).Execute(req);
			}
			catch (Exception ex)
			{
				throw (ex);
			}
			finally
			{
				if (req != null) { req.Dispose(); req = null; }
			}
		}
		protected virtual DataTable ServerProcRequestToDataTable(string spName, DataParam param, int tableIndex = 0)
		{
			DataRequest req = null;
			try
			{
				req = new DataRequest();
				req.ServiceId = "ProcBDL";
				req.ProcId = spName;
				req.SqlId = "Select";
				req.Param = param;

				DataResult result = (new ProcHttpClient()).Execute(req);

				return result.GetData(tableIndex);
			}
			catch (Exception ex)
			{
				throw (ex);
			}
			finally
			{
				if (req != null) { req.Dispose(); req = null; }
			}
		}

		protected virtual DataTable ServerProcRequestToDataTable(string spName, DataParam param, ref DataResult res, int tableIndex = 0)
		{
			DataRequest req = null;
			try
			{
				req = new DataRequest();
				req.ServiceId = "ProcBDL";
				req.ProcId = spName;
				req.SqlId = "Select";
				req.Param = param;

				DataResult result = (new ProcHttpClient()).Execute(req);
				res = result;
				return result.GetData(tableIndex);
			}
			catch (Exception ex)
			{
				throw (ex);
			}
			finally
			{
				if (req != null) { req.Dispose(); req = null; }
			}
		}

		protected virtual DataSet ServerProcRequestToDataSet(string spName, DataParam param)
		{
			DataRequest req = null;
			DataSet ds = new DataSet();

			try
			{
				req = new DataRequest();
				req.ServiceId = "ProcBDL";
				req.ProcId = spName;
				req.SqlId = "Select";
				req.Param = param;

				DataResult result = (new ProcHttpClient()).Execute(req);

				foreach (var item in result.Data)
				{
					ds.Tables.Add(result.Data[item.Key]);
				}

				return ds;
			}
			catch (Exception ex)
			{
				throw (ex);
			}
			finally
			{
				if (req != null) { req.Dispose(); req = null; }
			}
		}

		protected virtual DataResult ServerProcRequest(string spName, DataParam param, int pageNo, int pageSize)
		{
			DataRequest req = null;
			try
			{
				req = new DataRequest();
				req.ServiceId = "ProcBDL";
				req.ProcId = spName;
				req.SqlId = "Select";
				req.PageNo = pageNo;
				req.PageSize = pageSize;
				req.Param = param;
				req.Param.SetValue("PAGE_NO", pageNo);
				req.Param.SetValue("PAGE_SIZE", pageSize);

				return (new ProcHttpClient()).Execute(req);
			}
			catch (Exception ex)
			{
				throw (ex);
			}
			finally
			{
				if (req != null) { req.Dispose(); req = null; }
			}
		}
		protected virtual DataTable ServerRequestAprvReqToDataTable(string docNo, string notes = "")
		{
			DataRequest req = null;
			try
			{
				req = new DataRequest();
				req.ProcId = "USP_APPROVAL_REQUEST";
				req.SetParam("DOC_CD", docNo.Substring(0, 2));
				req.SetParam("DOC_NO", docNo);
				req.SetParam("REQ_NOTES", notes);
				DataResult result = (new ProcHttpClient()).Execute(req);

				return result.GetData(0);

			}
			catch (Exception ex)
			{
				throw (ex);
			}
		}
		#endregion

		//---------------------------------------------------------------------
		// 델리게이트 이벤트
		//---------------------------------------------------------------------
		#region delegate Events

		//저장버튼 처리에 대한 콜백 이벤트
		//public delegate void SaveCallback(object arg, object data);

		////삭제버튼 처리에 대한 콜백 이벤트
		//protected delegate void DeleteCallback(object arg, object data);
		#endregion

		//---------------------------------------------------------------------
		// 데이터 처리에 대한 메소드 정의
		//---------------------------------------------------------------------
		#region Data Handling Virtual Method Define
		/// <summary>
		/// 데이터 초기화 메소드
		/// </summary>
		protected virtual void DataInit() { }

		/// <summary>
		/// 데이터 로드 메소드
		/// </summary>
		/// <param name="param"></param>
		protected virtual void DataLoad(object param) { }

		/// <summary>
		/// 데이터 저장 메소드
		/// 파라미터로 처리된 콜백 메소드를 호출한다.
		/// </summary>
		/// <param name="arg"></param>
		/// <param name="callback"></param>
		protected virtual void DataSave(object arg, GMINMES.View.Bases.BaseForm.SaveCallback callback)
		{
			if (callback != null)
				callback(arg, null);
		}

		/// <summary>
		/// 데이터 삭제 메소드
		/// 파라미터로 처리된 콜백 메소드를 호출한다.
		/// </summary>
		/// <param name="arg"></param>
		/// <param name="callback"></param>
		protected virtual void DataDelete(object arg, GMINMES.View.Bases.BaseForm.DeleteCallback callback)
		{
			if (callback != null)
				callback(arg, null);
		}

		/// <summary>
		/// 폼 데이터 변경건수를 (1) 증가시키는 메소드
		/// </summary>
		public void SetChangedDataCount()
		{
			this.mChangedDataCount++;
		}

		/// <summary>
		/// 데이터 처리 이후의 콜백 메소드
		/// 저장, 삭제에 대한 사전 정의된 콜백 메소드
		/// </summary>
		/// <param name="arg"></param>
		/// <param name="data"></param>
		protected virtual void DataCallback(object arg, object data)
		{
			this.SetChangedDataCount();

			if (arg.ToString().Equals("ActSave"))
				DataLoad(data);
			else if (arg.ToString().Equals("ActSaveAndClose"))
			{ }
			else if (arg.ToString().Equals("ActSaveAndNew"))
				DataInit();
			else if (arg.ToString().Equals("ActDelete"))
				DataInit();
		}

		/// <summary>
		/// 데이터를 검사하는 메소드
		/// </summary>
		/// <returns></returns>
		protected virtual bool DataValidate()
		{
			return true;
		}
		/// <summary>
		/// 데이터를 검사하는 메소드
		/// </summary>
		/// <returns></returns>
		protected virtual bool DataValidate(LayoutControlEx lc)
		{
			try
			{
				string validationMessage = string.Empty;
				List<string> messages = new List<string>();

				foreach (LayoutControlItem item in lc.Items.OfType<LayoutControlItem>().Where(con => con.Tag != null && (bool)con.Tag == true).Reverse().ToList())
				{
					if (item.GetType() != typeof(EmptySpaceItem))
					{
						if (item.Control.GetType() == typeof(TextEditEx)
										&& (((TextEditEx)item.Control).EditValue == null
										|| ((TextEditEx)item.Control).EditValue.ToString() == "")
										)
						{
							item.Control.Focus();
							messages.Add(string.Format("{0}을(를) 입력해야 합니다.", item.Text.Replace(":", "")));
						}
						else if (item.Control.GetType() == typeof(MemoEditEx)
						 && (((MemoEditEx)item.Control).EditValue == null
						 || ((MemoEditEx)item.Control).EditValue.ToString() == "")
						 )
						{
							item.Control.Focus();
							messages.Add(string.Format("{0}을(를) 입력해야 합니다.", item.Text.Replace(":", "")));
						}
						else if (item.Control.GetType() == typeof(LookUpEditEx)
							&& (((LookUpEditEx)item.Control).EditValue == null
							|| ((LookUpEditEx)item.Control).EditValue.ToString() == "")
							)
						{
							item.Control.Focus();
							messages.Add(string.Format("{0}을(를) 선택해야 합니다.", item.Text.Replace(":", "")));
						}
						else if (item.Control.GetType() == typeof(SpinEditEx)
							&& (((SpinEditEx)item.Control).EditValue == null
							|| ((SpinEditEx)item.Control).EditValue.ToString() == ""
							|| ((SpinEditEx)item.Control).EditValue.ToString() == "0")
							)
						{
							item.Control.Focus();
							messages.Add(string.Format("{0}을(를) 입력해야 합니다.", item.Text.Replace(":", "")));
						}
						else if (item.Control.GetType() == typeof(FindTextEdit)
							&& (((FindTextEdit)item.Control).CodeId == null
							|| ((FindTextEdit)item.Control).CodeId.ToString() == "")
							)
						{
							item.Control.Focus();
							messages.Add(string.Format("{0}을(를) 입력해야 합니다.", item.Text.Replace(":", "")));
						}
						else if (item.Control.GetType() == typeof(DateEditEx)
							&& (((DateEditEx)item.Control).EditValue == null
							|| ((DateEditEx)item.Control).EditValue.ToString() == ""
							|| ((DateEditEx)item.Control).EditValue.ToString() == "0")
							)
						{
							item.Control.Focus();
							messages.Add(string.Format("{0}을(를) 입력해야 합니다.", item.Text.Replace(":", "")));
						}
					}
				}

				messages.Reverse();
				validationMessage = string.Join(Environment.NewLine, messages);

				if (string.IsNullOrEmpty(validationMessage))
				{
					return true;
				}
				else
				{
					ShowMsgBox(validationMessage);
					return false;
				}
			}
			catch (Exception ex)
			{
				ShowErrBox(ex);
				return false;
			}
		}
		protected virtual bool DataValidate(LayoutControl lc)
		{
			try
			{
				string validationMessage = string.Empty;
				List<string> messages = new List<string>();

				foreach (LayoutControlItem item in lc.Items.OfType<LayoutControlItem>().Where(con => con.Tag != null && (bool)con.Tag == true).Reverse().ToList())
				{
					if (item.Control.GetType() == typeof(TextEditEx)
						&& (((TextEditEx)item.Control).EditValue == null
						|| ((TextEditEx)item.Control).EditValue.ToString() == "")
						)
					{
						item.Control.Focus();
						messages.Add(string.Format("{0}을(를) 입력해야 합니다.", item.Text.Replace(":", "")));
					}
					else if (item.Control.GetType() == typeof(MemoEditEx)
						 && (((MemoEditEx)item.Control).EditValue == null
						 || ((MemoEditEx)item.Control).EditValue.ToString() == "")
						 )
					{
						item.Control.Focus();
						messages.Add(string.Format("{0}을(를) 입력해야 합니다.", item.Text.Replace(":", "")));
					}
					else if (item.Control.GetType() == typeof(LookUpEditEx)
						&& (((LookUpEditEx)item.Control).EditValue == null
						|| ((LookUpEditEx)item.Control).EditValue.ToString() == "")
						)
					{
						item.Control.Focus();
						messages.Add(string.Format("{0}을(를) 선택해야 합니다.", item.Text.Replace(":", "")));
					}
					else if (item.Control.GetType() == typeof(TreeListLookUpEditEx)
					&& (((TreeListLookUpEditEx)item.Control).EditValue == null
					|| ((TreeListLookUpEditEx)item.Control).EditValue.ToString() == "")
					)
					{
						item.Control.Focus();
						messages.Add(string.Format("{0}을(를) 선택해야 합니다.", item.Text.Replace(":", "")));
					}
					else if (item.Control.GetType() == typeof(SpinEditEx)
						&& (((SpinEditEx)item.Control).EditValue == null
						|| ((SpinEditEx)item.Control).EditValue.ToString() == ""
						|| ((SpinEditEx)item.Control).EditValue.ToString() == "0")
						)
					{
						item.Control.Focus();
						messages.Add(string.Format("{0}을(를) 입력해야 합니다.", item.Text.Replace(":", "")));
					}
					else if (item.Control.GetType() == typeof(DateEditEx)
						&& (((DateEditEx)item.Control).EditValue == null
						|| ((DateEditEx)item.Control).EditValue.ToString() == ""
						|| ((DateEditEx)item.Control).EditValue.ToString() == "0")
						)
					{
						item.Control.Focus();
						messages.Add(string.Format("{0}을(를) 입력해야 합니다.", item.Text.Replace(":", "")));
					}
					else if (item.Control.GetType() == typeof(FindTextEdit)
						&& (((FindTextEdit)item.Control).CodeId == null
						|| ((FindTextEdit)item.Control).CodeId.ToString() == "")
						)
					{
						item.Control.Focus();
						messages.Add(string.Format("{0}을(를) 입력해야 합니다.", item.Text.Replace(":", "")));
					}
				}

				messages.Reverse();
				validationMessage = string.Join(Environment.NewLine, messages);

				if (string.IsNullOrEmpty(validationMessage))
				{
					return true;
				}
				else
				{
					ShowMsgBox(validationMessage);
					return false;
				}
			}
			catch (Exception ex)
			{
				ShowErrBox(ex);
				return false;
			}
		}

		protected virtual bool DataValidate(GridEx grid, GridView masterView = null, Dictionary<string, string> noValidationCondition = null)
		{
			try
			{

				//GridView view = null;
				List<GridView> views = new List<GridView>();

				if (masterView == null)
				{
					//view = grid.MainView;
					views.Add(grid.MainView);
				}
				else
				{
					views = new List<GridView>();
					for (int i = 0; i < masterView.RowCount; i++)
					{
						views.Add(masterView.GetDetailView(i, 0) as GridView);
					}
				}
				List<string> expressions = new List<string>();
				List<GridColumn> valiColumns = new List<GridColumn>();
				if (views.Count > 0)
				{
					if (views[0].Tag != null && views[0].Tag.GetType() == typeof(List<string>))
					{
						expressions = views[0].Tag as List<string>;
					}

					valiColumns = views[0].Columns.Cast<GridColumn>().Where(col => col.Tag != null && col.Tag.GetType() == typeof(ValiType)).ToList();
				}
				string validationMessage = string.Empty;

				List<string> messages = new List<string>();


				foreach (GridView view in views)
				{
					List<GridViewRow> allRows = view.AsRowEnumerable().ToList();

					foreach (GridViewRow row in allRows)
					{
						bool valitionCheck = true;
						if (noValidationCondition != null)
						{
							foreach (var item in noValidationCondition)
							{
								if (row.Field<Object>(item.Key).ToString() == item.Value)
								{
									valitionCheck = false;
									break;
								}
							}
						}

						if (valitionCheck)
						{
							#region Column Tag Check
							foreach (GridColumn col in valiColumns)
							{
								if (((ValiType)col.Tag) == ValiType.Require)
								{
									object value = row.Field<object>(col);

									if (string.IsNullOrEmpty(value.GetNullToEmpty()))
									{
										messages.Add(string.Format(MessageResource.XX이가등록되지않았습니다, col.Caption));
									}
								}

								if (((ValiType)col.Tag) == ValiType.NotZero)
								{
									object value = row.Field<object>(col);

									if (value.GetNullToZero() == 0)
									{
										messages.Add(string.Format(MessageResource.XX이가0이상등록되어야합니다, col.Caption));
									}
								}
							}
							#endregion

							#region Expression Check
							DataTable dtView = (view.DataSource as DataView).ToTable();

							if (dtView != null)
							{
								foreach (string expression in expressions)
								{
									if (dtView.Select(expression).Length != view.RowCount)
									{
										messages.Add(string.Format(MessageResource.NOTEXPRESSION1));
									}
								}
							}
							#endregion
						}

					}
				}

				messages = messages.Distinct().ToList();
				validationMessage = string.Join(Environment.NewLine, messages);

				if (string.IsNullOrEmpty(validationMessage))
				{
					return true;
				}
				else
				{
					ShowMsgBox(validationMessage);
					return false;
				}
			}
			catch (Exception ex)
			{
				ShowErrBox(ex);
				return false;
			}
		}
		#endregion

		//---------------------------------------------------------------------
		// Initialize Virtual Method
		//---------------------------------------------------------------------
		#region InitControls, InitGrid, InitCombo Virtual Method

		/// <summary>
		/// 컨트롤 초기화
		/// </summary>
		protected virtual void InitControls() { }

		/// <summary>
		/// 그리드 초기화
		/// </summary>
		protected virtual void InitGrid() { }

		/// <summary>
		/// 콤보박스 초기화
		/// </summary>
		protected virtual void InitCombo() { }

		#endregion

		#region LoadForm Virtual Method
		/// <summary>
		/// 폼이 로드되었을 때의 이벤트 (상속폼에서 이벤트 델리게이트 하지 않고 사용하는 경우)
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		protected virtual void LoadForm(object sender, EventArgs e)
		{
			if (this.ParamData != null)
				DataLoad(this.ParamData);
			else
				DataInit();
		}

		/// <summary>
		/// 편집화면 로딩 메소드
		/// </summary>
		/// <param name="data"></param>
		protected virtual void ShowEdit(object data) { }

		/// <summary>
		/// Child폼 처리 후 호출되는 콜백함수
		/// </summary>
		protected virtual void ChildCallback(object ReturnData = null)
		{
			if (this.mIsAutoRefresh)
			{
				DataLoad(ReturnData);
			}
		}
		#endregion

		#region OnLoad Delegate
		protected override void OnLoad(EventArgs e)
		{
			try
			{
				//베이스 로드이벤트 수행
				base.OnLoad(e);

				//레이아웃 컨트롤의 패딩값을 일괄설정
				SetLayoutControlPadding();
				
				IsLoaded = true;
			}
			catch (Exception ex)
			{
				ShowErrBox(ex);
			}
		}
		#endregion

		#region 레이아웃 컨트롤의 Padding을 2로 맞춘다.
		private void SetLayoutControlPadding()
		{
			try
			{
				if (this.Controls.Count > 0)
				{
					foreach (Control control in this.Controls)
					{
						if (control.GetType() == typeof(LayoutControl))
						{
							((LayoutControl)control).Root.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 8, 2);
							break;
						}
					}
				}
			}
			catch (Exception ex)
			{
				ShowErrBox(ex);
			}
		}
		#endregion

	}
}
