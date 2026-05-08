using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Dynamic;
using System.Linq;
using GMINPOP.Models.Helper;
using System.Runtime.Serialization;

namespace GMINPOP.Models
{
	[Serializable]
	public class DataProcParam
	{
		public Dictionary<string, Dictionary<string, object>> Procs = null;
		public ArrayList arrProcs = null;
		public ExpandoObject sendValue = new ExpandoObject();
        public List<SendDataV2> sendValueV2 = new List<SendDataV2>();

        public DataProcParam()
		{
			Procs = new Dictionary<string, Dictionary<string, object>>();
			arrProcs = new ArrayList();
		}

		public void AddProc(string procName)
		{
			Procs.Add(procName, new Dictionary<string, object>());
		}

		public void AddProc(string procName, DataTable dt)
		{
			foreach (DataRow dataRow in dt.Rows)
			{
				Dictionary<string, object> dicParams = new Dictionary<string, object>();

				foreach (DataColumn dataColumn in dt.Columns)
				{
					dicParams.Add(dataColumn.ColumnName, dataRow[dataColumn]);
				}

				Dictionary<string, Dictionary<string, object>> proc = new Dictionary<string, Dictionary<string, object>>();
				proc.Add(procName, dicParams);
				arrProcs.Add(proc);
			}
		}
	}

    [Serializable]
    public class SendDataV2
    {

        /// <summary>
        /// 프로시저 호출 객체 생성
        /// </summary>
        /// <param name="proc">호출할 프로시저명</param>
        /// <param name="data">파라미터 DataTable</param>
        /// <param name="joinData">
        /// 연결한 파라미터 List
        /// Tuple.Item1 : 호출 프로시저의 Return Field
        /// Tuple.Item2 : 전달할 프로시저명
        /// Tuple.Item1 : 전달할 Input 파라미터명
        /// </param>
        public SendDataV2(string proc, DataTable data, List<Tuple<string, string, string>> joinData)
        {
            this.Proc = proc;
            this.Data = data;
            this.JoinData = joinData;
        }
        public SendDataV2(string proc, DataTable data)
        {
            this.Proc = proc;
            this.Data = data;
            this.JoinData = null;
        }
        /// <summary>
        /// 프로시저 호출 객체 생성
        /// </summary>
        /// <param name="proc">호출할 프로시저명</param>
        /// <param name="data">파라미터 DataTable</param>
        /// <param name="joinData">
        /// 한 건당 3쌍이 되어야 한다.(3의 배수)
        /// 첫번째 : 호출 프로시저의 Return Field
        /// 두번째 : 전달할 프로시저명
        /// 세번째 : 전달할 Input 파라미터명
        /// </param>
        public SendDataV2(string proc, DataTable data, params string [] joinData)
        {
            this.Proc = proc;
            this.Data = data;

            List<string> listString = joinData.ToList();
            var group = listString.Select((item, index) => new { Value = item, GroupIndex = index / 3, Index = index });

            for (int i = 0; i <= group.Max(item => item.GroupIndex); i++)
            {
                var sort = group.Where(item => item.GroupIndex == i).OrderBy(item => item.Index);
                JoinData.Add(new Tuple<string, string, string>(sort.Skip(0).First().Value
                        , sort.Skip(1).First().Value
                        , sort.Skip(2).First().Value
                    ));
            }
        }
        [DataMember]
        public string Proc = string.Empty;
        [DataMember]
        public DataTable Data = new DataTable();
        /// <summary>
        /// Tuple.Item1 : 호출 프로시저의 Return Field
        /// Tuple.Item2 : 전달할 프로시저명
        /// Tuple.Item1 : 전달할 Input 파라미터명
        /// </summary>
        [DataMember]
        public List<Tuple<string, string, string>> JoinData = new List<Tuple<string, string, string>>();
    }
}
