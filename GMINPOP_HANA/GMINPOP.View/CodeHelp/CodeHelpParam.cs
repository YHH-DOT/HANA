#region DocumentInfomation
/*
 * Type			: Classs
 * File			: CodeHelpParam.cs
 * Created		: 2013.12.24
 * Last Updated : 2013.12.24
 * Author		: Woo Jong Ho
 * Description  : 코드검색 파라미터 클래스
 * Version		: 1.1.0.1
 
 * Environment  : MS Visual Studio 2012
 * Revisions    :
 * ----------------------------------------------------------------------
 * Updated by     Date     Release     Description
 * ----------------------------------------------------------------------
 */
#endregion

using System;
using System.Collections.Generic;
using System.Linq;
using GMINPOP.Models;
using System.Data;

namespace GMINPOP.View
{
    public class CodeHelpParam: ICodeHelpParam
    {
		public CodeHelpTypeEnum CodeHelpType { get; set; }
		public int CodeHelpId { get; set; }
		public string CodeHelpName { get; set; }
		public string SqlId { get; set; }
		public string SpName { get; set; }
		public string SqlParams { get; set; }
		public string FormTitle { get; set; }
		public int FormWidth { get; set; }
		public int FormHeight { get; set; }
		public string DispFields { get; set; }
		public bool IsFindText { get; set; }
		public bool IsUseYn { get; set; }
		public bool IsPaging { get; set; }
		public bool IsTree { get; set; }
		public string KeyField { get; set; }
		public string PidField { get; set; }
		public object RootValue { get; set; }
		public List<object> Parameters { get; set; }
	}
}
