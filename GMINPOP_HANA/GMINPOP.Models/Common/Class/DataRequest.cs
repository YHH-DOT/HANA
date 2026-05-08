using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Serialization;

namespace GMINPOP.Models
{
    [DataContract]
    public class DataRequest : IDataRequest, IDisposable
    {
        [DataMember]
        public string IsReal { get; set; }

        [DataMember]
        public string ServiceId { get; set; }

        [DataMember]
        public string ProcId { get; set; }

        [DataMember]
        public string SqlId { get; set; }

        [DataMember]
        public bool IsTransaction { get; set; }

        [DataMember]
        public DataParam Param { get; set; }

		[DataMember]
		public List<object> ParamList { get; set; }

        [DataMember]
        public DataStore<List<DataParam>> LData { get; set; }

        [DataMember]
        public List<DataTable> TData { get; set; }

        [DataMember]
        public int PageSize { get; set; }

        [DataMember]
        public int PageNo { get; set; }

		[DataMember]
		public DataProcParam ProcParam { get; set; }
        
        [DataMember]
		public Dictionary<string, object> OtherValue { get; set; }

		[DataMember]
		public bool NullToZero { get; set; }


        public object GetParam(string key)
        {
            if (Param != null)
                return Param.GetValue(key);
            else
                return null;
        }

        public void SetParam(string key, object value)
        {
            if (Param == null)
                Param = new DataParam();

            if (Param.ContainsKey(key))
                Param[key] = value;
            else
                Param.Add(key, value);
        }

        public void AddTData(DataTable data)
        {
            if (TData == null)
                TData = new List<DataTable>();

            TData.Add(data);
        }

        //리스트데이터 추가
        public void AddLData(List<DataParam> ldata)
        {
            string listName = "";
            if(LData==null)
                listName = "LIST_01";
            else
                listName = "LIST_" + (LData.Count + 1).ToString("00");
            AddLData(listName, ldata);
        }
        public void AddLData(string listName, List<DataParam> ldata)
        {
            if (LData == null)
                LData = new DataStore<List<DataParam>>();

            LData.Add(listName, ldata);
        }
        public List<DataParam> GetLData(string listName)
        {
            return LData.GetData(listName);
        }

        public void Dispose()
        {
            if (Param != null)
                Param = null;

            if (TData != null)
            {
                foreach (DataTable dt in TData)
                {
                    if (dt != null)
                        dt.Dispose();
                }
                TData = null;
            }

            if (LData != null)
                LData = null;
        }

        //초기화
        public DataRequest()
        {
            IsReal = "AUTO";
            ServiceId = String.Empty;
            ProcId = String.Empty;
            SqlId = String.Empty;
            IsTransaction = true;
            Param = new DataParam();
            TData = null;
            LData = null;
            PageSize = 0;
            PageNo = 1;
			ProcParam = new DataProcParam();
			OtherValue = new Dictionary<string, object>();
			NullToZero = true;
        }        
    }
}