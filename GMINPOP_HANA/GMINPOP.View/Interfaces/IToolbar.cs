using System;
using System.Collections.Generic;
using System.Linq;
using DevExpress.XtraBars;
using GMINPOP.View.Models;

namespace GMINPOP.View.Interfaces
{
    public interface IToolbar
    {
        /// <summary>
        /// 툴바 숨김여부를 설정한다.
        /// </summary>
        /// <param name="visible"></param>
        void ToolbarVisible(bool visible);

        /// <summary>
        ///메뉴, 툴바 버튼의 숨김여부를 설정한다.
        /// </summary>
        /// <param name="visible"></param>
        void ToolbarButtonVisible(BarButtonItem barButtonItem, bool visible);

        /// <summary>
        /// 모든 툴바버튼에 대해서 숨기여부를 설정한다.
        /// </summary>
        /// <param name="visible"></param>
        void ToolbarButtonVisibleAll(bool visible);

        /// <summary>
        /// 메뉴, 툴바 버튼 클릭 이벤트를 발생한다.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        void ToolbarButtonClick(object sender, ItemClickEventArgs e);

        /// <summary>
        /// 메뉴, 툴바 버튼에 권한 적용하는 메서드
        /// 0 None, 1 Read, 2 Write, 4 Create, 8 Delete, 16 Admin
        /// permission >= 1000 : Print Enabled
        /// </summary>
        /// <param name="permission"></param>
        void SetPermission(NavMenuItem nav);
    }
}
