using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace GMINMES.Models
{
    public interface IDataRequest
    {
        //서버구분(AUTO:자동선택, REAL:리얼서버, TEST:테스트서버)
        string IsReal { get; set; }

        //서비스 ID
        string ServiceId { get; set; }

        //프로세스 ID
        string ProcId { get; set; } 

        //SQL ID
        string SqlId { get; set; }

        //트랜잭션 여부
        bool IsTransaction { get; set; }

        //파라미터
        DataParam Param { get; set; }

		//파라미터 리스트
		List<object> ParamList { get; set; }

        //요청데이터
        DataStore<List<DataParam>> LData { get; set; }

        //데이터객체(데이터테이블)
        List<DataTable> TData { get; set; }        

        //페이지사이즈(RowCount/Page)
        int PageSize { get; set; }

        //페이지번호
        int PageNo { get; set; }

		//프로시저 파라미터
		DataProcParam ProcParam { get; set; }

        //파라미터 설정 및 가져오기
        object GetParam(string key);
        void SetParam(string key, object value);

        //데이터 추가
        void AddTData(DataTable data);

        //리스트데이터 추가
        void AddLData(List<DataParam> param);

        //리스트데이터 반환
        List<DataParam> GetLData(string listName);
    }
}
