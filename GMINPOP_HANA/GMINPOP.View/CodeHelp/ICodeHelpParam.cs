#region DocumentInfomation
/*
 * Type			: Interface
 * File			: ICodeHelpParam.cs
 * Created		: 2013.12.24
 * Last Updated : 2013.12.24
 * Author		: Woo Jong Ho
 * Description  : 코드검색 파라미터 인터페이스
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
using GMINPOP.Models;
using System.Data;

namespace GMINPOP.View
{
    public interface ICodeHelpParam
    {
		CodeHelpTypeEnum CodeHelpType { get; set; }
		int CodeHelpId { get; set; }
		string CodeHelpName { get; set; }
		string SqlId { get; set; }
		string SpName { get; set; }
		string SqlParams { get; set; }
		string FormTitle { get; set; }
		int FormWidth { get; set; }
		int FormHeight { get; set; }
		string DispFields { get; set; }
		bool IsFindText { get; set; }
		bool IsUseYn { get; set; }
		bool IsPaging { get; set; }
		bool IsTree { get; set; }
		string KeyField { get; set; }
		string PidField { get; set; }
		object RootValue { get; set; }
		List<object> Parameters { get; set; }
    }
}
