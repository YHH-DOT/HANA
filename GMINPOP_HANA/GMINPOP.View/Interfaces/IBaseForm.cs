#region Header
//-----------------------------------------------------------------------------
//
// Interface Name   : IBaseForm
// Description      : 베이스폼 인터페이스
// Created By       : 2013.11 Woo Jong Ho
//
//-----------------------------------------------------------------------------
#endregion

using System;
using System.Collections.Generic;
using System.Linq;
using System.Drawing;
using GMINPOP.View.Models;
using GMINPOP.View.Enums;

namespace GMINPOP.View.Interfaces
{
    public interface IBaseForm
    {
        ///// <summary>
        ///// 부모폼
        ///// </summary>
        //string MainParent { get; set; }

        ///// <summary>
        ///// 메뉴에 대한 정보를 보관한다.
        ///// </summary>
        //NavMenuItem NavMenuItemData { get; set; }

        ///// <summary>
        ///// 툴바버튼의 폼 설정
        ///// </summary>
        //ToolbarButtons ToolbarButtons { get; set; }

        ///// <summary>
        ///// 폼 도킹상태
        ///// </summary>
        //DockStyleEnum DockStyle { get; set; }

        ///// <summary>
        ///// 편집모드를 설정하거나 가져옵니다.
        ///// </summary>
        //EditModeEnum EditMode { get; set; }

        ///// <summary>
        ///// 차일드 폼이 User Object로 화면을 구성한 경우 그 이름을 기록한다.
        ///// </summary>
        //string MainView { get; set; }

        ///// <summary>
        ///// 폼으로 전달된 파라미터 데이터를 보관한다.
        ///// </summary>
        //object ParamData { get; set; }

        ///// <summary>
        ///// 참조 데이터
        ///// </summary>
        //object ReferData { get; set; }

        ///// <summary>
        ///// 폼에서 처리한 후 부모창으로 데이터를 보내는 경우의 데이터를 관리한다.
        ///// </summary>
        //object ReturnData { get; set; }

        ///// <summary>
        ///// 승인처리를 위한 정보 데이터
        ///// </summary>
        //object AprvData { get; set; }

        ///// <summary>
        ///// 데이터 변경 건수를 기록한다.
        ///// </summary>
        //int ChangedDataCount { get; set; }

        ///// <summary>
        ///// 다이얼로그 폼 여부
        ///// </summary>
        //bool IsDialog { get; set; }

        ///// <summary>
        ///// 탭 이미지
        ///// </summary>
        //Image TabImage { get; set; }

        ///// <summary>
        ///// 뷰에서 화면을 종료하는 경우 사용하는 메서드
        ///// </summary>
        //void FormClose();

        ///// <summary>
        ///// 메뉴정보에 대한 데이터를 가져오거나 설정한다.
        ///// </summary>
        ///// <returns></returns>
        //NavMenuItem GetNavMenuItem();
        //void SetNavMenuItem(NavMenuItem navMenuItem);

        ///// <summary>
        ///// 상태바에 대하여 숨김여부를 설정한다.
        ///// </summary>
        ///// <param name="visible"></param>
        //void SetStatusBarVisible(bool visible);

        ///// <summary>
        ///// 상태바 메시지를 설정한다.
        ///// </summary>
        ///// <param name="message"></param>
        //void SetMessage(string message);

        ///// <summary>
        ///// 데이터 변경 건수를 업데이트한다.
        ///// </summary>
        //void SetChangedDataCount();

        ///// <summary>
        ///// 부모폼의 ChildCallback 메소드를 호출한다.
        ///// </summary>
        //void CallChildCallback(object ReturnData = null);

        ///// <summary>
        ///// 사용가능한 툴바버튼을 설정한다.
        ///// </summary>
        ///// <param name="toolbarButtons"></param>
        //void SetToolbarButtons(ToolbarButtons toolbarButtons);

        ///// <summary>
        ///// 설정된 툴바버튼을 가져온다.
        ///// </summary>
        ///// <returns></returns>
        //ToolbarButtons GetToolbarButtons();

        //void Port1Rcv(string data);
        //void Port2Rcv(string data);
        //void Port3Rcv(string data);
    }



}
