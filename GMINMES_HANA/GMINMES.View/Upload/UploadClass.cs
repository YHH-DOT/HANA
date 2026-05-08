
#region // Using //////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using GMINMES.Models;

#endregion

namespace GMINMES.View.Upload
{
	public class UploadClass
	{
		public string UploadDoc { get; set; }
		public string FilePath { get; set; }
		public string FormTitle { get; set; }
		public string SpName { get; set; }
		public DataParam Param { get; set; }
	}

	public class UploadDataFormat
	{
		public int ColId { get; set; }
		public string ColName { get; set; }
		public Type ColType { get; set; }
		public int ColIndex { get; set; }
		public bool IsValidate { get; set; }
		public bool IsReplace { get; set; }

		public UploadDataFormat() { }
		public UploadDataFormat(int colId, string colName, Type colType, int colIndex, bool isValidate = false, bool isReplace = false)
		{
			this.ColId = colId;
			this.ColName = colName;
			this.ColType = colType;
			this.ColIndex = colIndex;
			this.IsValidate = isValidate;
			this.IsReplace = isReplace;
		}
	}
	public class UploadDataInfo
	{
		//시작 Row Index
		public int StartRowIndex { get; set; }

		//종료 Column Index
		public int EndColIndex { get; set; }

		//컬럼 필드명 정보 Row Index
		public int ColumnInfoIndex { get; set; }

		//컬럼 필드명 존재여부
		public bool IsColumnInfo { get; set; }

		//오류발생시 Skip할 것인지(default false)
		public bool IsErrorSkip { get; set; }

		//업로드 컬럼의 정보
		public List<UploadDataFormat> DataList { get; set; }

		public UploadDataInfo()
		{
			this.StartRowIndex = 0;
			this.EndColIndex = 0;
			this.ColumnInfoIndex = 0;
			this.IsColumnInfo = false;
			this.IsErrorSkip = false;
			this.DataList = new List<UploadDataFormat>();
		}
	}
}
