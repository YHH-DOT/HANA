using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Serialization;

namespace GMINPOP.Models
{
    [DataContract]
    public class DataResult: IDataResult, IDisposable
    {
        [DataMember]
        public string ServiceId { get; set; }

        [DataMember]
        public string ProcId { get; set; }

        [DataMember]
        public string SqlId { get; set; }

        [DataMember]
        public bool IsError { get; set; }

        [DataMember]
        public string Message { get; set; }

        [DataMember]
        public Exception ErrorObject { get; set; }

        [DataMember]
        public int RowCount { get; set; }

        [DataMember]
        public int TotalRecords { get; set; }

        [DataMember]
        public int TotalPages { get; set; }

        [DataMember]
        public object ReturnValue { get; set; }

        [DataMember]
        public DataStore<DataTable> Data { get; set; }

		[DataMember]
		public List<Dictionary<string, Type>> Schema { get; set; }

        public void AddData(string name, DataTable data)
        {
            if (Data == null)
                Data = new DataStore<DataTable>();

            Data.Add(name, data);
        }

        public void AddData(DataTable data)
        {
            string name = "";
            if (Data == null)
                name = "DATA_01";
            else
                name = "DATA_" + (Data.Count + 1).ToString("00");

            AddData(name, data);
        }

        public void Dispose()
        {
            if (Data != null)
            {
                foreach (var pair in Data)
                {
                    if (pair.Value != null) pair.Value.Dispose();
                }
                Data = null;
            }
        }

        //생성자
        public DataResult()
        {
            ServiceId = String.Empty;
            ProcId = String.Empty;
            SqlId = String.Empty;
            IsError = false;
            Message = "OK";
            ErrorObject = null;
            RowCount = 0;
            TotalRecords = 0;
            TotalPages = 1;
            ReturnValue = null;
            Data = null;
        }

        public DataTable GetData(int index)
        {
            if (Data != null)
            {
                return Data.GetData(index);
            }
            return new DataTable();
        }

        public DataTable GetData(string name)
        {
            if (Data != null)
            {
                return Data.GetData(name);
            }
            return new DataTable(name);
        }

		public void SetData(int index, DataTable dt)
		{
			if (Data == null)
				Data = new DataStore<DataTable>();

			Data[Data.ElementAt(index).Key] = dt;
		}
    }
}
