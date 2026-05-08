using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace GMINMES.Models
{
    public interface IDataResult
    {
        //서비스 ID
        string ServiceId { get; set; }

        //프로세스 ID
        string ProcId { get; set; }

        //SQL ID
        string SqlId { get; set; }

        //오류여부
        bool IsError { get; set; }

        //오류메시지
        string Message { get; set; }

        //오류객체
        Exception ErrorObject { get; set; }

        //현재 조회, 처리건수
        int RowCount { get; set; }

        //총 조회, 처리건수(페이징이 아닌 경우에는 RowCount와 동일함)
        int TotalRecords { get; set; }

        //총 페이지수 : 페이징이 아닌 경우에는 항상 1이다.
        int TotalPages { get; set; }

        //반환값
        object ReturnValue { get; set; }

        //반환 데이터(데이터테이블)
        DataStore<DataTable> Data { get; set; }

        void AddData(DataTable data);

        DataTable GetData(int index);
        DataTable GetData(string filedName);
    }
}
