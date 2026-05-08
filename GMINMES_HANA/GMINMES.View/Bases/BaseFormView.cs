using System;
using System.Collections.Generic;
using System.Linq;
using System.ComponentModel;
using System.Windows.Forms;
using System.Reflection;
using DevExpress.XtraEditors;
using GMINMES.View.Interfaces;
using GMINMES.View.Enums;
using GMINMES.View.Helper;
using GMINMES.View.Models;
using GMINMES.Util.Resources;

namespace GMINMES.View.Bases
{
    [ToolboxItem(false)]
    public partial class BaseFormView : XtraUserControl, IBaseFormView
    {
        #region Variables
        protected delegate void SaveCallback(object arg, object data);
        protected delegate void DeleteCallback(object arg, object data);
        #endregion

        #region View Initialize
        public BaseFormView()
        {
            InitializeComponent();
            this.ParentFormLoaded += BaseFormView_ParentFormLoaded;
        }
        #endregion

        #region Override OnLoad
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            InitControls();
            InitGrid();
            InitCombo();
            LoadView();
        }
        #endregion

        #region ParentForm Loaded Event Inherit
        public void ParentFormLoad(object sender, EventArgs e)
        {
            if (ParentFormLoaded != null)
                ParentFormLoaded(sender, e);
        }
        protected event EventHandler ParentFormLoaded;

        void BaseFormView_ParentFormLoaded(object sender, EventArgs e)
        {
            LoadForm(sender, e);
        }
        #endregion

        #region SetEditMode
        public void SetEditMode(EditModeEnum editMode)
        {
            if (this.ParentForm != null)
                ((IBaseForm)this.ParentForm).EditMode = editMode;
        }
        #endregion

        #region GetEditMode
        public EditModeEnum GetEditMode()
        {
            if (this.ParentForm != null)
                return ((IBaseForm)this.ParentForm).EditMode;
            else
                return EditModeEnum.List;
        }
        #endregion

        #region GetNavMenuItem
        public NavMenuItem GetNavMenuItem()
        {
            if (this.ParentForm != null)
                return ((IBaseForm)this.ParentForm).GetNavMenuItem();
            else
                return null;
        }
        #endregion

        #region SetChangedDataCount
        public void SetChangedDataCount()
        {
            if (this.ParentForm != null)
                ((IBaseForm)this.ParentForm).SetChangedDataCount();
        }
        #endregion

        #region ToolbarButtonClick
        public void ToolbarButtonClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            switch (e.Item.Name.Replace("barButton","").ToUpper())
            {
                case "NEW": ActNew(); break;
                case "SAVE": ActSave(); break;
                case "SAVEANDCLOSE": ActSaveAndClose(); break;
                case "SAVEANDNEW": ActSaveAndNew(); break;
                case "CANCEL": ActCancel(); break;
                case "DELETE": ActDelete(); break;
                case "REFRESH": ActRefresh(); break;
                case "PREVIOUS": ActPrevious(); break;
                case "NEXT": ActNext(); break;
                case "DOWNLOAD": ActDownload(); break;
                case "EXPORT": ActExport(); break;
                case "PREVIEW": ActPreview(); break;
                case "PRINT": ActPrint(); break;
                default: break;
            }
        }
        #endregion 

        #region SetToolbarButtons
        public void SetToolbarButtons(ToolbarButtons toolbarButtons)
        {
            if (this.ParentForm != null)
                ((IBaseForm)this.ParentForm).ToolbarButtons = toolbarButtons;
        }
        #endregion

        #region SetPermission
        public void SetPermission(NavMenuItem navMenuItem)
        {
            if (this.ParentForm != null)
                ((IToolbar)this.ParentForm).SetPermission(navMenuItem);
        }
        #endregion

        #region User Defined Virtual Method

        #region Initialize
        /// <summary>
        /// 컨트롤 초기화
        /// </summary>
        protected virtual void InitControls() { }

        /// <summary>
        /// 그리드 초기화
        /// </summary>
        protected virtual void InitGrid() { }

        /// <summary>
        /// 콤보박스 초기화
        /// </summary>
        protected virtual void InitCombo() { }

        //뷰 로드
        protected virtual void LoadView() { }

        //ParentForm 로드
        protected virtual void LoadForm(object sender, EventArgs e) { }

        #endregion

        #region 버튼액션 메서드 정의(상속폼에서는 override해서 사용하면 된다.)
        protected virtual void ActNew()
        {
            if (this.GetEditMode() != EditModeEnum.New)
            {
                if (MsgBox.Show(MessageResource.MSGBOX_NEW, "HELP", MessageBoxButtons.OKCancel) != DialogResult.OK)
                    return;
            }
            DataInit();
        }
        protected virtual void ActSave()
        {
            if (MsgBox.Show(MessageResource.MSGBOX_SAVE, "HELP", MessageBoxButtons.OKCancel) != DialogResult.OK)
                return;

            DataSave(MethodBase.GetCurrentMethod().Name, DataCallback);
        }
        protected virtual void ActSaveAndNew()
        {
            if (MsgBox.Show(MessageResource.MSGBOX_SAVE, "HELP", MessageBoxButtons.OKCancel) != DialogResult.OK)
                return;

            DataSave(MethodBase.GetCurrentMethod().Name, DataCallback);
        }
        protected virtual void ActSaveAndClose()
        {
            if (MsgBox.Show(MessageResource.MSGBOX_SAVE, "HELP", MessageBoxButtons.OKCancel) != DialogResult.OK)
                return;

            DataSave(MethodBase.GetCurrentMethod().Name, DataCallback);
        }
        protected virtual void ActCancel()
        {
            if (this.GetEditMode() == EditModeEnum.Modify)
            {
                if (MsgBox.Show(MessageResource.MSGBOX_CANCEL, "HELP", MessageBoxButtons.OKCancel) != DialogResult.OK)
                    return;
            }

            DataLoad(null);
        }
        protected virtual void ActDelete()
        {
            if (this.GetEditMode() == EditModeEnum.Modify)
            {
                if (MsgBox.Show(MessageResource.MSGBOX_DELETE, "HELP", MessageBoxButtons.OKCancel) != DialogResult.OK)
                    return;

                DataDelete(MethodBase.GetCurrentMethod().Name, DataCallback);
            }
            else
            {
                DataInit();
            }
        }
        protected virtual void ActRefresh()
        {
            DataLoad(null);
        }
        protected virtual void ActPrevious() { }
        protected virtual void ActNext() { }
        protected virtual void ActDownload() { }
        protected virtual void ActExport() { }
        protected virtual void ActPreview() { }
        protected virtual void ActPrint() { }

        #endregion

        #region 폼 프로세스 메서드 정의

        //데이터 초기화
        protected virtual void DataInit() { }

        //데이터 로드
        protected virtual void DataLoad(object param) { }

        //데이터 저장
        protected virtual void DataSave(object arg, SaveCallback callback)
        {
            if (callback != null)
                callback(arg, null);
        }

        //데이터 삭제
        protected virtual void DataDelete(object arg, DeleteCallback callback)
        {
            if (callback != null)
                callback(arg, null);
        }

        //데이터 처리에 대한 기본 콜백
        protected virtual void DataCallback(object arg, object data)
        {
            this.SetChangedDataCount();

            if (arg.ToString().Equals("ActSave"))
                DataLoad(data);
            else if (arg.ToString().Equals("ActSaveAndClose"))
                ParentForm.Close();
            else if (arg.ToString().Equals("ActSaveAndNew"))
                DataInit();
            else if (arg.ToString().Equals("ActDelete"))
                DataInit();
        }
        #endregion

        #endregion
    }
}
