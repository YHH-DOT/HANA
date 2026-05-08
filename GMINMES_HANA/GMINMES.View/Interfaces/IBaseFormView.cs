using System;
using System.Collections.Generic;
using System.Linq;
using DevExpress.XtraBars;
using GMINMES.View.Enums;
using GMINMES.View.Models;

namespace GMINMES.View.Interfaces
{
    public interface IBaseFormView
    {
        /// <summary>
        /// 편집모드를 설정하거나 가져옵니다.
        /// </summary>
        void SetEditMode(EditModeEnum editMode);
        EditModeEnum GetEditMode();

        /// <summary>
        /// 메뉴항목정보를 가져옵니다.(부모창에서 가져옴)
        /// </summary>
        /// <returns></returns>
        NavMenuItem GetNavMenuItem();

        /// <summary>
        /// 부모창의 데이터 변경건수를 업데이트합니다.
        /// </summary>
        void SetChangedDataCount();

        /// <summary>
        /// 메뉴, 툴바 버튼 클릭 이벤트를 발생한다.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        void ToolbarButtonClick(object sender, ItemClickEventArgs e);

        /// <summary>
        /// 부모창이 로드되었을 때
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        void ParentFormLoad(object sender, EventArgs e);

        /// <summary>
        /// 툴바버튼 설정
        /// </summary>
        /// <param name="toolbarButtons"></param>
        void SetToolbarButtons(ToolbarButtons toolbarButtons);

        /// <summary>
        /// 권한적용 메서드
        /// </summary>
        /// <param name="navMenuItem"></param>
        void SetPermission(NavMenuItem navMenuItem);
    }
}
