using System;
using System.ComponentModel;
using DevExpress.XtraEditors;
using GMINPOP.Models;
using GMINPOP.Win.Comm.HttpClients;
using GMINPOP.View.Helper;
using System.Data;
using System.Collections.Generic;

namespace GMINPOP.View.Bases
{
	public partial class BaseFindForm : XtraForm
	{
		#region Variables
		private int mChangeCount = 0;
		private DataParam mParamData = new DataParam();
		private DataParam mReturnData = new DataParam();
		#endregion

		#region Constructor
		public BaseFindForm()
		{
			InitializeComponent();
			Init();
		}
		#endregion

		#region Init
		private void Init()
		{
			this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.mParamData = new DataParam();
			this.mReturnData = new DataParam();
			this.mChangeCount = 0;

			SetMessage("");
			SetRecordCount(0);
		}
		#endregion

		#region Properties
		[Browsable(false)]
		public int ChangeCount
		{
			get { return this.mChangeCount; }
			set { this.mChangeCount = value; }
		}

		[Browsable(false)]
		public DataParam ParamData
		{
			get { return this.mParamData; }
			set { this.mParamData = value; }
		}

		[Browsable(false)]
		public DataParam ReturnData
		{
			get { return this.mReturnData; }
			set { this.mReturnData = value; }
		}

        [Browsable(false)]
        public List<DataParam> ReturnDatas { get; set; }

        [Browsable(false)]
		public DataTable ReturnTable { get; set; }

		public bool ShowStatusBar
		{
			get { return barStatusbar.Visible; }
			set { barStatusbar.Visible = value; }
		}
		#endregion

		#region Events
		protected override void OnFormClosing(System.Windows.Forms.FormClosingEventArgs e)
		{
			if (this.mChangeCount > 0)
				this.DialogResult = System.Windows.Forms.DialogResult.OK;
			else
				this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		}
		#endregion

		#region Methods

		public object GetParamData(string key)
		{
			return this.mParamData.GetValue(key);
		}

		public void SetParamData(string key, object value)
		{
			this.mParamData.SetValue(key, value);
		}

		public object GetReturnData(string key)
		{
			return this.mReturnData.GetValue(key);
		}

		public void SetReturnData(string key, object value)
		{
			this.mReturnData.SetValue(key, value);
		}

		protected virtual void SetMessage(string message)
		{
			barStaticItemMessage.Caption = message;
		}

		protected virtual void SetRecordCount(int recordCount)
		{
			barStaticItemRecordCount.Caption = String.Format("조회건수: {0} 건", recordCount);
		}
		protected virtual void SetRecordCount(int recordCount, int totalRows)
		{
			barStaticItemRecordCount.Caption = String.Format("조회건수: {0}/{1} 건", recordCount, totalRows);
		}
		#endregion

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
		#endregion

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
	}
}