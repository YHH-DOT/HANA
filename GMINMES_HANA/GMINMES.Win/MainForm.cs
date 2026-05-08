#region DocumentHeader

//-----------------------------------------------------------------------------
// Class Name   : MainForm.cs
// Description  : 메인폼(General)
// Created      : 2013.12.11
// Copyright    : 강상규
//-----------------------------------------------------------------------------

#endregion

#region Using

using DevExpress.LookAndFeel;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Alerter;
using DevExpress.XtraBars.Docking;
using DevExpress.XtraEditors;
using DevExpress.XtraNavBar;
using DevExpress.XtraSplashScreen;
using DevExpress.XtraTabbedMdi;
using DevExpress.XtraTreeList;
using GMINMES.Models;
using GMINMES.Util;
using GMINMES.Util.Handler;
using GMINMES.Util.Resources;
using GMINMES.View;
using GMINMES.View.Bases;
using GMINMES.View.CD;
using GMINMES.View.EM;
using GMINMES.View.Enums;
using GMINMES.View.Handler;
using GMINMES.View.Helper;
using GMINMES.View.Interfaces;
using GMINMES.View.Models;
using GMINMES.View.PD;
using GMINMES.View.TreeControls;
using GMINMES.Win.Comm.HttpClients;
using GMINMES.Win.Utils;
using System;
using System.Collections.Generic;
using System.Data;
using System.Deployment.Application;
using System.Drawing;
using System.Dynamic;
using System.Reflection;
using System.Windows.Forms;
using System.Linq;
using System.Net;
using System.IO;

#endregion

namespace GMINMES.Win
{
    public partial class MainForm : XtraForm, IMainForm, IToolbar
    {
        #region // Variables //////////////////////////////////////////////////

        //현재 선택한 메뉴ID
        private object currentMenuId;

        //폼 사이즈 변수
        private int mLeft = default(int);
        private int mTop = default(int);
        private int mWidth = default(int);
        private int mHeight = default(int);

        public XtraTabbedMdiManager MdiManager { get { return mdiManager; } }

        public List<int> alarmList = new List<int>();
        List<AlertFormCore> activeForms = new List<AlertFormCore>();

        //Thread threadAprvCheck;
        //private bool mIsAprvCheck = true;
        //private bool mIsThread = false;

        #endregion

        #region // Constructor ////////////////////////////////////////////////

        public MainForm()
        {
            InitializeComponent();
            InitSkin();
            LoadFormLayout();

            //툴바 클릭
            this.barButtonClose.ItemClick += ToolbarButtonClick;
            this.barButtonNew.ItemClick += ToolbarButtonClick;
            this.barButtonCopy.ItemClick += ToolbarButtonClick;
            this.barButtonSave.ItemClick += ToolbarButtonClick;
            this.barButtonSaveAndClose.ItemClick += ToolbarButtonClick;
            this.barButtonSaveAndNew.ItemClick += ToolbarButtonClick;
            this.barButtonCancel.ItemClick += ToolbarButtonClick;
            this.barButtonDelete.ItemClick += ToolbarButtonClick;
            this.barButtonValidate.ItemClick += ToolbarButtonClick;
            this.barButtonConfirm.ItemClick += ToolbarButtonClick;
            this.barButtonRefresh.ItemClick += ToolbarButtonClick;
            this.barButtonPrevious.ItemClick += ToolbarButtonClick;
            this.barButtonNext.ItemClick += ToolbarButtonClick;
            this.barButtonExport.ItemClick += ToolbarButtonClick;
            this.barButtonPreview.ItemClick += ToolbarButtonClick;
            this.barButtonPrint.ItemClick += ToolbarButtonClick;
            this.barButtonDomain.ItemClick += ToolbarButtonClick;
            this.barButtonMenuRefresh.ItemClick += ToolbarButtonClick;
            this.barButtonAprvList.ItemClick += ToolbarButtonClick;
            this.barButtonChangeCorp.ItemClick += ToolbarButtonClick;
            this.barButtonChangePassword.ItemClick += ToolbarButtonClick;
            this.barButtonAbout.ItemClick += ToolbarButtonClick;

            //네비게이터 클릭
            this.barButtonNav.ItemClick += ToolbarButtonClick;
            this.barButtonFav.ItemClick += ToolbarButtonClick;
            this.barButtonLog.ItemClick += ToolbarButtonClick;
            this.barButtonHome.ItemClick += ToolbarButtonClick;

            //MDI Manager 이벤트
            this.mdiManager.PageAdded += mdiManager_PageAdded;
            this.mdiManager.BeginDocking += mdiManager_BeginDocking;
            this.mdiManager.BeginFloating += mdiManager_BeginFloating;
            this.mdiManager.EndDocking += mdiManager_EndDocking;
            this.mdiManager.EndFloating += mdiManager_EndFloating;
            this.mdiManager.FloatMDIChildDragging += mdiManager_FloatMDIChildDragging;
            this.mdiManager.PageRemoved += mdiManager_PageRemoved;
            this.mdiManager.SelectedPageChanged += mdiManager_SelectedPageChanged;

            //북마크 And 즐겨찾기 메뉴 클릭 이벤트
            this.navBarBookmarkAndFavorite.LinkClicked += navBarBookmarkAndFavorite_LinkClicked;
            this.navBarBookmarkAndFavorite.MouseClick += navBarBookmarkAndFavorite_MouseClick;

            //타이머이벤트
            timerMainTime.Tick += timerMainTime_Tick;
            timerHomeShow.Tick += timerHomeShow_Tick;

            //알람 타이머
            tempTimer.Tick += tempTimer_Tick; //타이머작동시 알람 호출
            alertAprvCheck.AlertClick += AlertAprvCheck_AlertClick;  // 알람 버튼클릭시 페이지 이동
            alertAprvCheck.FormLoad += AlertAprvCheck_FormLoad;

            //메인메뉴
            mainMenu.GetStateImage += mainMenu_GetStateImage;
            mainMenu.GetSelectImage += mainMenu_GetSelectImage;
            mainMenu.MouseClick += mainMenu_MouseClick;
            txtFindMenu.KeyDown += TxtFindMenu_EditValueChanged;

            //팝업메뉴버튼 이벤트
            barPopupButtonExpandAll.ItemClick += barPopupButtonExpandAll_ItemClick;
            barPopupButtonCollapseAll.ItemClick += barPopupButtonCollapseAll_ItemClick;
            barPopupButtonRefresh.ItemClick += barPopupButtonRefresh_ItemClick;
            barPopupButtonBookmark.ItemClick += barPopupButtonBookmark_ItemClick;
            barPopupButtonDelete.ItemClick += barPopupButtonDelete_ItemClick;

            //            this.Shown += delegate (object sender, EventArgs e)
            //            {
            //#if DEBUG
            //                // TODO : Kang 삭제할것
            //                if (System.Environment.GetEnvironmentVariable("COMPUTERNAME") == "POWERWEB-DEV")
            //                {
            //                    int screenNumber = 2;
            //                    Screen[] screens = Screen.AllScreens;

            //                    if (screenNumber >= 0 && screenNumber < screens.Length)
            //                    {
            //                        bool maximised = false;
            //                        if (WindowState == FormWindowState.Maximized)
            //                        {
            //                            WindowState = FormWindowState.Normal;
            //                            maximised = true;
            //                        }
            //                        Location = screens[screenNumber].WorkingArea.Location;
            //                        if (maximised)
            //                        {
            //                            WindowState = FormWindowState.Maximized;
            //                        }
            //                    }


            //                    //GMINMES.View.PD.PD110250E20 form = new GMINMES.View.PD.PD110250E20();
            //                    //form.Owner = this;
            //                    ////form.SetOpenFormSub(this, false, EditModeEnum.New, "DI9981333");
            //                    //form.EditMode = EditModeEnum.New;
            //                    //form.ParamData = "DI9981333";
            //                    //form.Show();
            //                }
            //#endif
            //            };

        }
        
        #endregion

        #region // Init Skin //////////////////////////////////////////////////
        void InitSkin()
        {
            UserLookAndFeel.Default.SetSkinStyle(GlobalVar.SkinName);
        }
        #endregion

        #region 메인화면 시간표시 타이머 이벤트

        void timerMainTime_Tick(object sender, EventArgs e)
        {
            timerMainTime.Enabled = false;
            barStatusBarDatetime.Caption = DateTime.Now.ToString("F");
            timerMainTime.Enabled = true;
        }

        #endregion

        #region Dashboard화면 오픈 타이머 이벤트
        void timerHomeShow_Tick(object sender, EventArgs e)
        {
            timerHomeShow.Enabled = false;

            //Home 페이지 로드
            ShowHomePage("Home", barButtonHome.Glyph);
        }
        #endregion

        #region mdiManager로 탭페이지 핸들링

        //MDI 매니저에서 페이지가 선택되었을 때
        void mdiManager_SelectedPageChanged(object sender, EventArgs e)
        {
            try
            {
                if (mdiManager.SelectedPage != null && mdiManager.SelectedPage.MdiChild != null)
                {
                    ((IToolbar)mdiManager.SelectedPage.MdiChild).ToolbarVisible(false);
                    if (((IBaseForm)mdiManager.SelectedPage.MdiChild).NavMenuItemData == null)
                        this.SetPermission(null);
                    else
                        this.SetPermission(((IBaseForm)mdiManager.SelectedPage.MdiChild).NavMenuItemData);
                }
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }

        //MDI 매니저에서 페이지가 제거될 때
        void mdiManager_PageRemoved(object sender, MdiTabPageEventArgs e)
        {
            try
            {
                if (mdiManager.Pages.Count == 0)
                    this.ToolbarButtonVisibleAll(false);
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }

        //플로팅 창으로 드래그될 때 포인터의 위치를 조정한다.
        void mdiManager_FloatMDIChildDragging(object sender, FloatMDIChildDraggingEventArgs e)
        {
            try
            {
                var manager = sender as XtraTabbedMdiManager;
                var info = manager.GetType().GetMethod("PointToClient", BindingFlags.Instance | BindingFlags.NonPublic);
                var point = (Point)info.Invoke(manager, new object[] { e.ScreenPoint });
                var rect = manager.Bounds;
                rect.Height = 20;
                if (manager.Pages.Count == 0 && rect.Contains(point))
                {
                    manager.FloatForms.Remove(e.ChildForm);
                    e.ChildForm.MdiParent = manager.MdiParent;
                }
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }

        //플로팅이 완료되었을 때
        //메인폼의 툴바의 버튼을 모두 감춘다.
        //차일드폼의 툴바를 보여주고 허용권한을 적용한다.
        //만일 플로팅 폼을 제외하고 화면에 다른 탭 페이지가 존재한다면 메인폼의 툴바는 그 창을 기준으로 권한을 적용한다.
        void mdiManager_EndFloating(object sender, FloatingEventArgs e)
        {
            try
            {
                if (mdiManager.SelectedPage != null && mdiManager.SelectedPage.MdiChild != null)
                {
                    ((IToolbar)mdiManager.SelectedPage.MdiChild).ToolbarVisible(false);
                    if (((IBaseForm)mdiManager.SelectedPage.MdiChild).NavMenuItemData == null)
                        this.SetPermission(null);
                    else
                        this.SetPermission(((IBaseForm)mdiManager.SelectedPage.MdiChild).NavMenuItemData);
                }
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }

        //도킹이 완료되었을 때
        //메인폼의 툴바에 허용권한을 설정한다.
        //차일드폼의 툴바는 Visible=false로 설정한다.
        void mdiManager_EndDocking(object sender, FloatingEventArgs e)
        {
            try
            {
                if (e.ChildForm != null)
                {
                    ((IToolbar)e.ChildForm).ToolbarVisible(false);
                    if (((IBaseForm)e.ChildForm).NavMenuItemData == null)
                        SetPermission(null);
                    else
                        SetPermission(((IBaseForm)e.ChildForm).NavMenuItemData);
                }
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }

        //Floating Form 이 시작될 때 차일드폼의 폼도킹타입을 플로팅으로 설정
        void mdiManager_BeginFloating(object sender, FloatingCancelEventArgs e)
        {
            try
            {
                this.ToolbarButtonVisibleAll(false);
                if (e.ChildForm != null)
                {
                    ((IBaseForm)e.ChildForm).DockStyle = DockStyleEnum.MDIFloating;
                    ((IToolbar)e.ChildForm).ToolbarVisible(true);
                    ((IToolbar)e.ChildForm).SetPermission(null);
                }
                e.Cancel = false;
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }

        //Docking Form 이 시작될 때 차일드폼의 폼도킹타입을 도킹으로 설정
        void mdiManager_BeginDocking(object sender, FloatingCancelEventArgs e)
        {
            try
            {
                if (e.ChildForm != null)
                {
                    ((IBaseForm)e.ChildForm).DockStyle = DockStyleEnum.MDIDocking;
                }
                e.Cancel = false;
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }

        //MDI 매니터에 페이지를 추가할 때 페이지의 이미지를 탭 페이지 이미지로 설정한다.
        void mdiManager_PageAdded(object sender, MdiTabPageEventArgs e)
        {
            if (e.Page.MdiChild != null)
            {
                e.Page.Image = ((IBaseForm)e.Page.MdiChild).TabImage;
            }
        }

        #endregion

        #region 메인메뉴트리에서 상태이미지 변경

        void mainMenu_GetStateImage(object sender, GetStateImageEventArgs e)
        {
            if (e.Node.HasChildren)
            {
                if (e.Node.Expanded)
                    e.NodeImageIndex = 1;
                else
                    e.NodeImageIndex = 0;
            }
            else
            {
                if (e.Node.GetValue("IS_VIEW").Equals("Y"))
                    e.NodeImageIndex = 2;
                else
                    e.NodeImageIndex = 3;
            }
        }
        void mainMenu_GetSelectImage(object sender, GetSelectImageEventArgs e)
        {
            if (e.Node.HasChildren)
                e.NodeImageIndex = 1;
        }

        #endregion

        #region 메인트리메뉴 마우스 클릭 이벤트 처리

        void mainMenu_MouseClick(object sender, MouseEventArgs e)
        {
            try
            {
                TreeListEx tree = sender as TreeListEx;
                TreeListHitInfo info = tree.CalcHitInfo(tree.PointToClient(MousePosition));

                if (e.Button == System.Windows.Forms.MouseButtons.Left)
                {
                    //셀을 클릭하고 차일드메뉴가 없고 화면이 등록된 경우에만 화면을 열 수 있음
                    if (info.HitInfoType == HitInfoType.Cell && !info.Node.HasChildren && info.Node.GetValue("IS_VIEW").Equals("Y"))
                    {
                        OpenForm(info.Node["MNU_ID"], imageCollection.Images[2]);
                    }
                }
                else if (e.Button == System.Windows.Forms.MouseButtons.Right && ModifierKeys == Keys.None && tree.State == TreeListState.Regular)
                {
                    //셀을 클릭하고 차일드메뉴가 없고 화면이 등록된 경우에만 북마크 등록할 수 있음
                    if (info.HitInfoType == HitInfoType.Cell && info.Node.HasChildren == false && info.Node.GetValue("IS_VIEW").Equals("Y"))
                    {

                        barPopupButtonBookmark.Visibility = BarItemVisibility.Always;
                        currentMenuId = info.Node.GetValue("MNU_ID");
                    }
                    else
                    {
                        barPopupButtonBookmark.Visibility = BarItemVisibility.Never;
                    }
                    popupMenuOfMainMenu.ShowPopup(MousePosition);
                }
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }

        #endregion

        #region 북마크 & 즐겨찾기 네비게이터 클릭 이벤트

        void navBarBookmarkAndFavorite_LinkClicked(object sender, NavBarLinkEventArgs e)
        {
            if (e.Link.Item.Tag != null)
            {
                OpenForm(e.Link.Item.Tag, e.Link.Item.SmallImage);
            }
        }

        void navBarBookmarkAndFavorite_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == System.Windows.Forms.MouseButtons.Right)
            {
                NavBarControl navBar = sender as NavBarControl;
                NavBarHitInfo hitInfo = navBar.CalcHitInfo(navBar.PointToClient(MousePosition));
                if (hitInfo.InLink && hitInfo.Group.Name.Equals("navBarGroupBookMark"))
                {
                    currentMenuId = hitInfo.Link.Item.Tag;
                    popupMenuOfBookmark.ShowPopup(MousePosition);
                }
            }
        }

        void barPopupButtonDelete_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (currentMenuId != null)
            {
                DeleteBookMark(currentMenuId);
                currentMenuId = null;
            }
        }

        #endregion

        #region mainMenu 팝업메뉴 처리

        //북마크 추가
        void barPopupButtonBookmark_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (currentMenuId != null)
            {
                SaveBookMark(currentMenuId);
                currentMenuId = null;
            }
        }

        //메뉴 갱신
        void barPopupButtonRefresh_ItemClick(object sender, ItemClickEventArgs e)
        {
            mainMenu.DataSource = null;
            CreateMainMenu();
        }

        //전체축소
        void barPopupButtonCollapseAll_ItemClick(object sender, ItemClickEventArgs e)
        {
            mainMenu.CollapseAll();
        }

        //전체확장
        void barPopupButtonExpandAll_ItemClick(object sender, ItemClickEventArgs e)
        {
            mainMenu.ExpandAll();
        }

        #endregion

        #region 메인폼 리사이즈 조정

        protected override void OnMove(EventArgs e)
        {
            base.OnMove(e);

            if (this.WindowState == FormWindowState.Normal)
            {
                this.mLeft = this.Left;
                this.mTop = this.Top;
            }
        }

        //메인폼 사이즈 변경 이벤트
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            if (this.WindowState == FormWindowState.Normal)
            {
                SetMinMaxSize();
            }
        }

        //메인폼 사이즈 최소 사이즈 설정
        private void SetMinMaxSize()
        {
            try
            {
                //스크린 사이즈 가져오기
                int screenWidth = Screen.AllScreens[0].WorkingArea.Width;
                int screenHeight = Screen.AllScreens[0].WorkingArea.Height;

                //Width 설정
                if (this.Width > screenWidth)
                {
                    this.Width = screenWidth;
                }

                //Height 설정
                if (this.Height > screenHeight)
                {
                    this.Height = screenHeight;
                }

                this.mWidth = this.Width;
                this.mHeight = this.Height;
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }

        //메인폼 사이즈 조정
        private void LoadFormLayout()
        {
            try
            {
                string sLeft = RegistryHandler.GetValue(Consts.FormSizePath, "Left");
                string sTop = RegistryHandler.GetValue(Consts.FormSizePath, "Top");
                string sWidth = RegistryHandler.GetValue(Consts.FormSizePath, "Width");
                string sHeight = RegistryHandler.GetValue(Consts.FormSizePath, "Height");
                string sWindowState = RegistryHandler.GetValue(Consts.FormSizePath, "WindowState");

                int left = 0;
                int top = 0;
                int width = 0;
                int height = 0;
                int screenWidth = Screen.AllScreens[0].WorkingArea.Width;
                int screenHeight = Screen.AllScreens[0].WorkingArea.Height;

                if (!String.IsNullOrEmpty(sWidth))
                {
                    width = Convert.ToInt32(sWidth);
                }
                else
                {
                    width = this.Width;
                }
                if (!String.IsNullOrEmpty(sHeight))
                {
                    height = Convert.ToInt32(sHeight);
                }
                else
                {
                    height = this.Height;
                }

                if (!String.IsNullOrEmpty(sLeft))
                {
                    left = Convert.ToInt32(sLeft);
                }
                else
                {
                    left = (screenWidth - width) / 2;
                }
                if (!String.IsNullOrEmpty(sTop))
                {
                    top = Convert.ToInt32(sTop);
                }
                else
                {
                    top = (screenHeight - height) / 2;
                }

                this.Left = left;
                this.Top = top;
                this.Width = width;
                this.Height = height;

                if (String.IsNullOrEmpty(sWindowState) || sWindowState.Equals("Maximized"))
                {
                    this.WindowState = FormWindowState.Maximized;
                }
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }

        //폼 레이아웃 저장
        private void SaveFormLayout()
        {
            try
            {
                //메인폼의 사이즈와 위치정보를 레지스트리에 저장한다.
                RegistryHandler.SetValue(Consts.FormSizePath, "Left", this.mLeft.ToString());
                RegistryHandler.SetValue(Consts.FormSizePath, "Top", this.mTop.ToString());
                RegistryHandler.SetValue(Consts.FormSizePath, "Width", this.mWidth.ToString());
                RegistryHandler.SetValue(Consts.FormSizePath, "Height", this.mHeight.ToString());
                RegistryHandler.SetValue(Consts.FormSizePath, "WindowState", this.WindowState.ToString());
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }

        #endregion

        #region 폼 종료 이벤트 처리

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            try
            {
                base.OnFormClosing(e);

                if (MsgBox.Show(MessageResource.MSGBOX_SYSTEM_CLOSE, "HELP", MessageBoxButtons.YesNo) != System.Windows.Forms.DialogResult.Yes)
                {
                    e.Cancel = true;
                }
                else
                {
                    LoggingForSmartFactoryIsStreet("$5$API$BMcQuP6abvPhiAckOIBnTWPG.u0wev96OkGR2st0ib8", "종료");
                }
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }

        public static void LoggingForSmartFactoryIsStreet(string apiKey, string logTypeGubun)
        {
            //로그인 정보 로그기록 남기기 
            string url = "https://log.smart-factory.kr/apisvc/sendLogDataXML.do";
            string prefix = "logData=";


            var data = "<logData>";
            //data += "<crtfcKey>" + System.Web.HttpUtility.UrlEncode("$5$API$Xlumnl/zxK8GRCHpUXOnX74HGQVjP8hIgxb0fsDOmT2") + "</crtfcKey>";
            data += "<crtfcKey>" + System.Web.HttpUtility.UrlEncode(apiKey) + "</crtfcKey>";
            data += "<logDt>" + System.Web.HttpUtility.UrlEncode(DateTime.Now.ToString("yyyy-MM-dd HH:MM:dd.fff")) + "</logDt>";
            data += "<useSe>" + System.Web.HttpUtility.UrlEncode(logTypeGubun) + "</useSe>";
            data += "<sysUser>" + System.Web.HttpUtility.UrlEncode(GlobalVar.UserId) + "</sysUser>";
            data += "<conectIp>" + System.Web.HttpUtility.UrlEncode(GlobalVar.IpAddr) + "</conectIp>";
            data += "<dataUsgqty>" + System.Web.HttpUtility.UrlEncode("22222") + "</dataUsgqty>";
            data += "</logData>";

            //호출
            HttpWebRequest reque = (HttpWebRequest)WebRequest.Create(url);

            //urlencode
            string encodedt = System.Web.HttpUtility.UrlEncode(data);

            //byte로 변경
            byte[] reqInFormOfBytes = System.Text.Encoding.ASCII.GetBytes(prefix + encodedt);

            //속성설정
            reque.Method = "POST";
            reque.ContentType = "application/x-www-form-urlencoded";
            reque.ContentLength = reqInFormOfBytes.Length;

            try
            {
                //stream 호출 및 전송
                System.IO.Stream reqStream = reque.GetRequestStream();
                reqStream.Write(reqInFormOfBytes, 0, reqInFormOfBytes.Length);
                reqStream.Close();

                //응답
                HttpWebResponse resp = (HttpWebResponse)reque.GetResponse();

                //streamReader 호출 및 문자열 처리
                StreamReader respStream = new StreamReader(resp.GetResponseStream(), System.Text.Encoding.Default);

                //확인용
                string receresp = respStream.ReadToEnd();
                //xmlReader 호출
                System.Xml.XmlReader reader = System.Xml.XmlReader.Create(new StringReader(receresp));
                respStream.Close();
                resp.Close();
            }
            catch (Exception ex)
            {
                //throw ex;
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            try
            {
                base.OnFormClosed(e);

                //레이아웃 정보 저장
                SaveFormLayout();

                //로그아웃 정보 저장
                //LoginLogHandler.SaveLogout();
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }

        #endregion

        #region 폼 로드 이벤트 처리

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            try
            {
                //this.Hide();

                //버튼명 설정
                SetButtonName();

                //메인폼 제목 설정                    
                SetFormTitle();

                //회사명, 부서명, 사용자명 상태바에 표시
                barStatusBarCorpName.Caption = GlobalVar.CorpNm;
                barStatusBarDeptName.Caption = GlobalVar.OrgNm;
                barStatusBarUserInfo.Caption = GlobalVar.UserName;

                //컬쳐정보 상태바에 표시
                barStatusBarCulture.Caption = Application.CurrentCulture.ToString();

                //시간표시
                barStatusBarDatetime.Caption = DateTime.Now.ToString("F");
                timerMainTime.Interval = 1000;
                timerMainTime.Enabled = true;
                timerMainTime.Start();

                //메인메뉴 구성
                InitMainMenuTree();
                CreateMainMenu();

                //물류요청그리드
                //SetGridDelvReq();

                timerHomeShow.Interval = 100;
                timerHomeShow.Enabled = true;
                timerHomeShow.Start();

                //this.Show();
                OpenForm("10503", imageCollection.Images[2]); //메인화면 로드 시 일정관리 화면 오픈, 21.02.15 수정

            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
            finally
            {
                if (SplashScreenManager.Default != null)
                    SplashScreenManager.CloseForm();
            }
        }

        #endregion

        #region 메인메뉴트리 설정

        private void InitMainMenuTree()
        {
            try
            {
                mainMenu.OptionsBehavior.PopulateServiceColumns = true;
                mainMenu.OptionsBehavior.AllowExpandOnDblClick = true;
                mainMenu.OptionsView.ShowColumns = false;
                mainMenu.OptionsView.ShowIndicator = false;
                mainMenu.OptionsView.ShowHorzLines = false;
                mainMenu.OptionsView.ShowVertLines = false;
                mainMenu.OptionsView.AutoWidth = true;
                mainMenu.OptionsView.EnableAppearanceEvenRow = false;
                mainMenu.OptionsView.EnableAppearanceOddRow = false;

                mainMenu.AddColumn("MNU_NM");
                mainMenu.AddColumn("MNU_ID", false);
                mainMenu.AddColumn("MNU_SORT_SEQ", false);
                mainMenu.AddColumn("PARENT_MNU_ID", false);
                mainMenu.AddColumn("CHILD_COUNT", false);
                mainMenu.AddColumn("IS_VIEW", false);
                mainMenu.ParentFieldName = "PARENT_MNU_ID";
                mainMenu.KeyFieldName = "MNU_ID";
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }

        #endregion

        #region 메인화면 타이틀 표시 (Set MainFrom Title)
        public void SetFormTitle()
        {
            try
            {
                object[] attributes = this.GetType().Assembly.GetCustomAttributes(typeof(AssemblyTitleAttribute), false);
                Version version = Assembly.GetExecutingAssembly().GetName().Version;    // this.GetType().Assembly.GetName().Version;
                String verionText = GetClickOnceVersion();
                if (String.IsNullOrEmpty(verionText))
                    verionText = String.Format("{0}.{1}.{2}.{3}", version.Major.ToString(), version.Minor.ToString(), version.Build.ToString(), version.Revision.ToString());
#if DEBUG
                this.Text = String.Format("[{2}] {0} : {1} [Debug] : [WEB:{3}] [DB:{4}]", ((AssemblyTitleAttribute)attributes[0]).Title, verionText, GlobalVar.CorpNm, GlobalVar.WebServerMode, GlobalVar.IsReal);
#else
			this.Text = String.Format("[{2}] {0} : {1} [Release] : [WEB:{3}] [DB:{4}]", ((AssemblyTitleAttribute)attributes[0]).Title, verionText, GlobalVar.CorpNm, GlobalVar.WebServerMode, GlobalVar.IsReal);
#endif
                barStatusBarCorpName.Caption = GlobalVar.CorpNm;
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }
        public string GetClickOnceVersion()
        {
            try
            {
                Version version = ApplicationDeployment.CurrentDeployment.CurrentVersion;
                return String.Format("{0}.{1}.{2}.{3}", version.Major.ToString(), version.Minor.ToString(), version.Build.ToString(), version.Revision.ToString());
            }
            catch
            {
                return null;
            }
        }
        #endregion

        #region 네이게이션바 클릭 이벤트 (NavBarLink)
        private void NavBarLinkClick(object sender, NavBarLinkEventArgs e)
        {
            try
            {
                if (e.Link.Item.Tag != null)
                {
                    OpenForm(e.Link.Item.Tag, e.Link.Item.SmallImage);
                }
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }
        #endregion

        #region 메인포탈화면 로딩 (Show Home Page)
        private void ShowHomePage(string caption, Image tabImage)
        {
            try
            {
                //CreateChildForm(new NavMenuItem()
                //{
                //    HierId = "0",
                //    MenuId = "0",
                //    MenuName = "Dashboard",
                //    ParentMenuId = "0",
                //    ParentMenuName = "Root",
                //    ViewId = "0",
                //    ViewName = "Dashboard",
                //    Assembly = "GMINMES.Win.EXE",
                //    Namespace = "GMINMES.Win",
                //    Instance = "DASHBOARD10",
                //    Permission = 1,
                //    IsInq = true,
                //    IsFix = true
                //}, tabImage);


#if DEBUG
                // TODO : Kang 삭제할것
                if (System.Environment.GetEnvironmentVariable("COMPUTERNAME") == "POWERWEB-DEV")
                {


                    //CreateChildForm(new NavMenuItem()
                    //{
                    //    HierId = "0",
                    //    MenuId = "0",
                    //    MenuName = "발주서",
                    //    ParentMenuId = "0",
                    //    ParentMenuName = "Root",
                    //    ViewId = "0",
                    //    ViewName = "Dashboard",
                    //    Assembly = "GMINMES.View.PD.dll",
                    //    Namespace = "GMINMES.View.PD",
                    //    Instance = "PD210210L10",
                    //    Permission = 1,
                    //    IsInq = true,
                    //    IsFix = true
                    //}, tabImage);


                    CreateChildForm(new NavMenuItem()
                    {
                        HierId = "0",
                        MenuId = "0",
                        MenuName = "출고지시서",
                        ParentMenuId = "0",
                        ParentMenuName = "Root",
                        ViewId = "0",
                        ViewName = "출고지시서",
                        Assembly = "GMINMES.View.PD.dll",
                        Namespace = "GMINMES.View.PD",
                        Instance = "PD210110L10",
                        Permission = 1,
                        IsInq = true,
                        IsFix = true
                    }, tabImage);
                }
#endif

            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }
        #endregion


        #region 툴바버튼 클릭 이벤트 (ToolbarButtonClick)
        /// <summary>
        /// 메뉴, 툴바를 클릭했을 때 처리되는 이벤트
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public void ToolbarButtonClick(object sender, ItemClickEventArgs e)
        {
            try
            {
                switch (e.Item.Name.Replace("barButton", "").ToUpper())
                {
                    case "CLOSE":
                        CloseForm();
                        break;
                    case "NAV":
                        if (dockPanelNav.Visibility == DockVisibility.Visible)
                            dockPanelNav.Visibility = DockVisibility.Hidden;
                        else
                            dockPanelNav.Visibility = DockVisibility.Visible;
                        break;
                    case "FAV":
                        if (dockPanelFav.Visibility == DockVisibility.Visible)
                            dockPanelFav.Visibility = DockVisibility.Hidden;
                        else
                            dockPanelFav.Visibility = DockVisibility.Visible;
                        break;
                    case "EIS":
                        //if (dockPanelEis.Visibility == DockVisibility.Visible)
                        //	dockPanelEis.Visibility = DockVisibility.Hidden;
                        //else
                        //	dockPanelEis.Visibility = DockVisibility.Visible;
                        break;
                    case "BIZ":
                        //if (dockPanelSystem.Visibility == DockVisibility.Visible)
                        //	dockPanelSystem.Visibility = DockVisibility.Hidden;
                        //else
                        //	dockPanelSystem.Visibility = DockVisibility.Visible;
                        break;
                    case "LOG":
                        if (dockPanelLog.Visibility == DockVisibility.Visible)
                            dockPanelLog.Visibility = DockVisibility.Hidden;
                        else
                            dockPanelLog.Visibility = DockVisibility.Visible;
                        break;
                    case "SYSTEM":
                        //if (dockPanelSystem.Visibility == DockVisibility.Visible)
                        //	dockPanelSystem.Visibility = DockVisibility.Hidden;
                        //else
                        //	dockPanelSystem.Visibility = DockVisibility.Visible;
                        break;
                    case "CHOOSESKIN":
                        (new SkinSelector()).Show();
                        //BarLocalizer.Active = new MyBarLocalizer();
                        //DevExpress.XtraBars.RibbonGalleryBarItem item = new RibbonGalleryBarItem();
                        //SkinHelper.InitSkinGallery(item, true);
                        break;
                    case "DOMAIN":
                        SetMessage("용어사전을 다운로드하는 중입니다... 잠시만 기다리세요!!!");
                        DomainResourceHandler.SetData(Application.CurrentCulture.ToString().ToUpper());
                        SetMessage("");
                        break;
                    case "MENUREFRESH":
                        SetMessage("메뉴트리 새로고침 중입니다... 잠시만 기다리세요!!!");
                        CreateMainMenu();
                        SetMessage("");
                        break;
                    case "HOME":
                        System.Diagnostics.Process.Start("http://112.161.30.203:20001/Page/Temperature");
#if DEBUG
                        // TODO : Kang 삭제할것
                        if (System.Environment.GetEnvironmentVariable("COMPUTERNAME") == "POWERWEB-DEV")
                        {

                            //PM150110T20 rpt = new PM150110T20(new DataParam() { { "PDIR_NO", "201712100093" }, { "PDIR_SQ", 2 } });

                            //new CM110110P10(new DataParam() { { "V_AIOB_NO", "201712100002" }, { "R_CRUD", "R10" } });  //수주 V_AIOB_NO : 수주번호
                            //new CM110110P10(new DataParam() { { "V_AIOB_NO", "201712100303" }, { "R_CRUD", "R20" } });  //수불 V_AIOB_NO : 수불번호
                            //new CM110110P10(new DataParam() { { "V_AIOB_NO", "201712100001" }, { "R_CRUD", "R30" } });  //매입 V_AIOB_NO : 마감번호
                            //new CM110110P10(new DataParam() { { "V_AIOB_NO", "201712100001" }, { "R_CRUD", "R40" } });  //매출 V_AIOB_NO : 마감번호

                            new PD210110T10(new DataParam() { { "V_AIOB_NO", "201712100009" } }); // 출고지시서 출고요청
                            CreateChildForm(new NavMenuItem()
                            {
                                HierId = "0",
                                MenuId = "0",
                                MenuName = "Dashboard",
                                ParentMenuId = "0",
                                ParentMenuName = "Root",
                                ViewId = "0",
                                ViewName = "Dashboard",
                                Assembly = "GMINMES.View.PD.dll",
                                Namespace = "GMINMES.View.PD",
                                Instance = "PD210210L10",
                                Permission = 1,
                                IsInq = true,
                                IsFix = true
                            }, null);
                        }

#endif
                        ShowHomePage(e.Link.Item.Caption, e.Link.Item.Glyph);
                        break;
                    case "APRVLIST":
                        //ShowAprvList(e.Link.Item.Caption, e.Link.Item.Glyph);
                        break;
                    case "CHANGEPASSWORD":
                        using (ChangePwdForm changePwdForm = new ChangePwdForm())
                        {
                            if (changePwdForm.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                            {
                                GlobalVar.ReStart = true;
                                Close();
                            }
                        }
                        break;
                    case "CHANGECORP":
                        using (ChangeCorpForm changeCorpForm = new ChangeCorpForm())
                        {
                            changeCorpForm.ShowDialog();
                        }
                        break;
                    case "ABOUT":
                        using (SettingForm form = new SettingForm())
                        {
                            form.ShowDialog();
                            SetFormTitle();
                        }
                        break;
                    default:
                        if (mdiManager.SelectedPage != null && mdiManager.SelectedPage.MdiChild != null)
                        {
                            IBaseForm f = (IBaseForm)(mdiManager.SelectedPage.MdiChild);
                            if (String.IsNullOrEmpty(f.MainView))
                            {
                                //메인뷰가 없는 경우
                                ((IToolbar)mdiManager.SelectedPage.MdiChild).GetType().GetMethod("ToolbarButtonClick").Invoke(((IToolbar)mdiManager.SelectedPage.MdiChild), new object[] { sender, e });
                            }
                            else
                            {
                                //메인뷰를 설정한 경우
                                if (mdiManager.SelectedPage.MdiChild.Controls[f.MainView] != null)
                                {
                                    ((IBaseView)(mdiManager.SelectedPage.MdiChild.Controls[f.MainView])).GetType().GetMethod("ToolbarButtonClick").Invoke(((IBaseView)(mdiManager.SelectedPage.MdiChild.Controls[f.MainView])), new object[] { sender, e });
                                }
                                else
                                {
                                    MsgBox.Show(MessageResource.MSGBOX_NOT_FOUND_FORMVIEW);
                                }
                            }
                        }
                        break;
                }
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }
        #endregion

        #region 상태바의 메시지 표시 (SetMessage)
        /// <summary>
        /// 상태바의 메시지를 변경하는 메서드
        /// </summary>
        /// <param name="message"></param>
        public void SetMessage(string message)
        {
            try
            {
                barStatusBarMessage.Caption = message.Trim();
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }
        #endregion

        #region 툴바 숨김설정 (ToolbarVisible)
        /// <summary>
        /// 툴바를 숨김여부를 설정하는 메서드
        /// </summary>
        /// <param name="visible"></param>
        public void ToolbarVisible(bool visible)
        {
            this.barTools.Visible = visible;
        }
        #endregion

        #region 툴바버튼 숨김설정 (ToolbarButtonVisible)
        /// <summary>
        /// 툴바버튼의 숨김여부를 설정하는 메서드
        /// </summary>
        /// <param name="barButtonItem"></param>
        /// <param name="visible"></param>
        public void ToolbarButtonVisible(BarButtonItem barButtonItem, bool visible)
        {
            barButtonItem.Visibility = (visible) ? BarItemVisibility.Always : BarItemVisibility.Never;
        }
        #endregion

        #region 툴바버튼 숨김설정 메서드 (ToolbarButtonVisibleAll)
        public void ToolbarButtonVisibleAll(bool visible)
        {
            try
            {
                ToolbarButtonVisible(barButtonNew, visible);
                ToolbarButtonVisible(barButtonCopy, visible);
                ToolbarButtonVisible(barButtonSave, visible);
                ToolbarButtonVisible(barButtonSaveAndClose, visible);
                ToolbarButtonVisible(barButtonSaveAndNew, visible);
                ToolbarButtonVisible(barButtonCancel, visible);
                ToolbarButtonVisible(barButtonDelete, visible);
                ToolbarButtonVisible(barButtonValidate, visible);
                ToolbarButtonVisible(barButtonConfirm, visible);
                ToolbarButtonVisible(barButtonRefresh, visible);
                ToolbarButtonVisible(barButtonPrevious, visible);
                ToolbarButtonVisible(barButtonNext, visible);
                ToolbarButtonVisible(barButtonDownload, visible);
                ToolbarButtonVisible(barButtonExport, visible);
                ToolbarButtonVisible(barButtonPreview, visible);
                ToolbarButtonVisible(barButtonPrint, visible);

            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }
        #endregion

        #region 권한적용(SetPermission)
        public void SetPermission(NavMenuItem nav)
        {
            try
            {
                ToolbarButtonVisibleAll(false);

                ToolbarButtons toolbarButtons;
                if (mdiManager.SelectedPage != null && mdiManager.SelectedPage.MdiChild != null)
                {
                    toolbarButtons = ((IBaseForm)mdiManager.SelectedPage.MdiChild).ToolbarButtons;
                    if (((IBaseForm)mdiManager.SelectedPage.MdiChild).NavMenuItemData == null)
                        nav = null;
                    else
                        nav = ((IBaseForm)mdiManager.SelectedPage.MdiChild).NavMenuItemData;
                }
                else
                {
                    toolbarButtons = new ToolbarButtons()
                    {
                        New = false,
                        Copy = false,
                        Save = false,
                        SaveAndClose = false,
                        SaveAndNew = false,
                        Cancel = false,
                        Delete = false,
                        Validate = false,
                        Confirm = false,
                        Refresh = false,
                        Previous = false,
                        Next = false,
                        Download = false,
                        Export = false,
                        Preview = false,
                        Print = false
                    };
                }

                if (nav == null)
                    return;

                //인쇄권한이 있는 경우
                if (nav.IsPrt)
                {
                    if (toolbarButtons.Download) ToolbarButtonVisible(barButtonDownload, true);
                    if (toolbarButtons.Export) ToolbarButtonVisible(barButtonExport, true);
                    if (toolbarButtons.Preview) ToolbarButtonVisible(barButtonPreview, true);
                    if (toolbarButtons.Print) ToolbarButtonVisible(barButtonPrint, true);
                }

                if (toolbarButtons.Refresh && nav.IsInq)
                    ToolbarButtonVisible(barButtonRefresh, true);

                if (toolbarButtons.Copy && nav.IsEdt)
                    ToolbarButtonVisible(barButtonCopy, true);

                if (toolbarButtons.Save && nav.IsEdt)
                    ToolbarButtonVisible(barButtonSave, true);

                if (toolbarButtons.SaveAndClose && nav.IsEdt)
                    ToolbarButtonVisible(barButtonSaveAndClose, true);

                if (toolbarButtons.Cancel && nav.IsEdt)
                    ToolbarButtonVisible(barButtonCancel, true);

                if (toolbarButtons.Validate && nav.IsEdt)
                    ToolbarButtonVisible(barButtonValidate, true);

                if (toolbarButtons.New && nav.IsEdt)
                    ToolbarButtonVisible(barButtonNew, true);

                if (toolbarButtons.SaveAndNew && nav.IsEdt)
                    ToolbarButtonVisible(barButtonSaveAndNew, true);

                if (toolbarButtons.Delete && nav.IsDel)
                    ToolbarButtonVisible(barButtonDelete, true);

                if (toolbarButtons.Confirm && nav.IsFix)
                    ToolbarButtonVisible(barButtonConfirm, true);

                if (toolbarButtons.Next && nav.IsEdt)
                    ToolbarButtonVisible(barButtonNext, true);

            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }
        #endregion

        #region 차일드폼 존재여부 반환 메서드 (GetExistsChildForm)
        public int GetExistsChildForm(string childName)
        {
            int index = -1;
            for (int i = 0; i < mdiManager.Pages.Count; i++)
            {
                if (mdiManager.Pages[i].MdiChild.Name == childName)
                {
                    index = i;
                    break;
                }
            }
            return index;
        }
        #endregion

        #region 차일드폼 생성 메서드 (CreateChildForm)
        public void CreateChildForm(NavMenuItem navMenuItem, Image tabImage)
        {
            try
            {
                //폼 정보를 체크함
                if (String.IsNullOrEmpty(navMenuItem.Assembly) || String.IsNullOrEmpty(navMenuItem.Namespace) || String.IsNullOrEmpty(navMenuItem.Instance))
                    return;

                //이미 열린 화면인지 검사함
                int pageIndex = GetExistsChildForm(navMenuItem.Instance);
                if (pageIndex != -1)
                {
                    mdiManager.SelectedPage = mdiManager.Pages[pageIndex];
                    return;
                }

                //폼 어셈블리 생성
                Assembly assembly = null;
                if (Assembly.GetExecutingAssembly().Equals(Assembly.LoadFrom(@"" + navMenuItem.Assembly)))
                {
                    assembly = Assembly.GetExecutingAssembly();
                }
                else
                {
                    assembly = Assembly.LoadFrom(String.Format(@"{0}\\{1}", Application.StartupPath, navMenuItem.Assembly));
                }

                //폼 객체 생성
                BaseForm form = (BaseForm)assembly.CreateInstance(String.Format("{0}.{1}", navMenuItem.Namespace, navMenuItem.Instance));
                if (form == null)
                {
                    form = new BaseForm()
                    {
                        Name = navMenuItem.Instance,
                        Text = navMenuItem.MenuName,
                        NavMenuItemData = navMenuItem,
                        TabImage = tabImage
                    };

                    Control viewObject = FormHelper.CreateControl(navMenuItem.Assembly, navMenuItem.Namespace, navMenuItem.Instance);
                    if (viewObject != null)
                    {
                        viewObject.Name = navMenuItem.Instance;
                        viewObject.Dock = DockStyle.Fill;

                        form.MainView = viewObject.Name;
                        form.MdiParent = this;
                        form.Controls.Add(viewObject);
                    }
                    form.Show();
                }
                else
                {
                    form.Text = navMenuItem.MenuName;
                    form.NavMenuItemData = navMenuItem;
                    form.TabImage = tabImage;
                    form.MainView = String.Empty;
                    form.MdiParent = this;
                    form.Show();
                }
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }
        #endregion

        #region 차일드폼 종료 메서드
        private void CloseForm()
        {
            try
            {
                if (mdiManager.Pages.Count > 0)
                {
                    mdiManager.SelectedPage.MdiChild.Close();
                }
                else
                {
                    Close();
                }
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }
        #endregion

        #region 메인 트리메뉴 생성

        private void CreateMainMenu()
        {
            DataRequest req = null;
            DataResult res = null;
            try
            {
                req = new DataRequest();
                DataTable dtParams = (new DataParam()
                {
                    {"R_CORP_CD",  GlobalVar.CorpCd },
                    {"R_CRUD",  ""},
                    {"R_EMP_NO",  GlobalVar.EmpNo},
                    {"R_DUMMY",  ""},
                    {"V_LOGIN_ID", GlobalVar.LoginId}
                }).GetDictionaryToDataTable();

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_MM000200L10_R10 = dtParams;
                req.ProcParam.sendValue = sendValue;

                res = (new ProcHttpClient()).Execute(req);
                if (!res.IsError)
                {
                    SetMainMenu(res.GetData(0));    // MENUTREE
                    SetBookmark(res.GetData(1));    // BOOKMARK
                    SetFavorite(res.GetData(2));    // FAVORITE
                }
                else
                {
                    MsgBox.ErrorShow(res.Message, res.ErrorObject);
                }

            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
            finally
            {
                if (req != null) { req.Dispose(); req = null; }
                if (res != null) { res.Dispose(); res = null; }
            }
        }
        private void SetMainMenu(DataTable data)
        {
            mainMenu.RootValue = 0;
            mainMenu.DataSource = data;
            //mainMenu.ExpandLevel(1);
            mainMenu.BestFitColumns();
            mainMenu.Sort(new string[] { "MNU_SORT_SEQ", "MNU_ID" }, null);
            mainMenu.Nodes[0].Expanded = true;
        }

        #endregion


        #region 북마크(나만의 메뉴) 조회

        private void LoadBookMark()
        {
            DataRequest req = null;
            DataResult res = null;
            try
            {
                req = new DataRequest();
                DataTable dtParams = (new DataParam()
                {
                    {"R_CORP_CD",  GlobalVar.CorpCd },
                    {"R_CRUD",  "R10"},
                    {"R_EMP_NO",  GlobalVar.EmpNo},
                    {"R_DUMMY",  ""},
                    {"V_USER_ID", GlobalVar.UserId}
                }).GetDictionaryToDataTable();

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_MM000300L10_A10 = dtParams;
                req.ProcParam.sendValue = sendValue;

                res = (new ProcHttpClient()).Execute(req);
                if (!res.IsError)
                {
                    SetBookmark(res.GetData(0));    // BOOKMARK
                }
                else
                {
                    MsgBox.ErrorShow(res.Message, res.ErrorObject);
                }

            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
            finally
            {
                if (req != null) { req.Dispose(); req = null; }
                if (res != null) { res.Dispose(); res = null; }
            }
        }
        private void SetBookmark(DataTable data)
        {
            try
            {
                //-------------------------------------------------------------
                // 네비게이터에서 설정된 내용을 없앤다.
                //-------------------------------------------------------------
                List<string> items = new List<string>();
                foreach (NavBarItemLink link in navBarGroupBookMark.ItemLinks)
                    items.Add(link.Item.Name);

                foreach (string item in items)
                    navBarBookmarkAndFavorite.Items.Remove(navBarBookmarkAndFavorite.Items[item]);

                navBarGroupBookMark.ItemLinks.Clear();
                //-------------------------------------------------------------

                //새롭게 받아온 데이터를 업데이트한다.
                foreach (DataRow dr in data.Rows)
                {
                    NavBarItem item = new NavBarItem()
                    {
                        Name = "BOOKMARK_" + dr["MNU_ID"].ToString(),
                        Caption = String.Format("{0} [{1:yyyy.MM.dd HH:mm}]", dr["MNU_NM"], Convert.ToDateTime(dr["DATA_REGDT"])),
                        SmallImage = imageCollection.Images[2],
                        Visible = true,
                        Enabled = true,
                        Tag = dr["MNU_ID"]
                    };
                    navBarGroupBookMark.ItemLinks.Add(item);
                    navBarBookmarkAndFavorite.Items.Add(item);
                }
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
            finally
            {
                if (data != null) { data.Dispose(); data = null; }
            }
        }

        #endregion

        #region 북마크(나만의 메뉴) 추가, 삭제

        private void SaveBookMark(object menuId)
        {
            DataRequest req = null;
            DataResult res = null;
            try
            {
                req = new DataRequest();
                DataTable dtParams = (new DataParam()
                {
                    {"R_CORP_CD",  GlobalVar.CorpCd },
                    {"R_CRUD",  "I10"},
                    {"R_EMP_NO",  GlobalVar.EmpNo},
                    {"R_DUMMY",  ""},
                    {"V_USER_ID", GlobalVar.UserId},
                    {"V_MNU_ID", menuId}
                }).GetDictionaryToDataTable();

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_MM000300L10_A10 = dtParams;
                req.ProcParam.sendValue = sendValue;

                res = (new ProcHttpClient()).Execute(req);
                if (!res.IsError)
                {
                    MsgBox.Show("추가하였습니다.");
                    currentMenuId = null;
                    LoadBookMark();
                }
                else
                {
                    MsgBox.ErrorShow(res.Message, res.ErrorObject);
                }

            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
            finally
            {
                if (req != null) { req.Dispose(); req = null; }
                if (res != null) { res.Dispose(); res = null; }
            }
        }

        private void DeleteBookMark(object menuId)
        {
            DataRequest req = null;
            DataResult res = null;
            try
            {
                req = new DataRequest();
                DataTable dtParams = (new DataParam()
                {
                    {"R_CORP_CD",  GlobalVar.CorpCd },
                    {"R_CRUD",  "D10"},
                    {"R_EMP_NO",  GlobalVar.EmpNo},
                    {"R_DUMMY",  ""},
                    {"V_USER_ID", GlobalVar.UserId},
                    {"V_MNU_ID", menuId}
                }).GetDictionaryToDataTable();

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_MM000300L10_A10 = dtParams;
                req.ProcParam.sendValue = sendValue;

                res = (new ProcHttpClient()).Execute(req);
                if (!res.IsError)
                {
                    LoadBookMark();
                }
                else
                {
                    MsgBox.ErrorShow(res.Message, res.ErrorObject);
                }

            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
            finally
            {
                if (req != null) { req.Dispose(); req = null; }
                if (res != null) { res.Dispose(); res = null; }
            }
        }

        #endregion

        #region 즐겨찾기 메뉴
        private void SetFavorite(DataTable data)
        {
            try
            {
                //-------------------------------------------------------------
                // 네비게이터에서 설정된 내용을 없앤다.
                //-------------------------------------------------------------
                List<string> items = new List<string>();
                foreach (NavBarItemLink link in navBarGroupFavorite.ItemLinks)
                    items.Add(link.Item.Name);

                foreach (string item in items)
                    navBarBookmarkAndFavorite.Items.Remove(navBarBookmarkAndFavorite.Items[item]);

                navBarGroupFavorite.ItemLinks.Clear();
                //-------------------------------------------------------------

                //새롭게 받아온 데이터를 업데이트한다.
                foreach (DataRow dr in data.Rows)
                {
                    NavBarItem item = new NavBarItem()
                    {
                        Name = "FAVORITE_" + dr["MNU_ID"].ToString(),
                        Caption = String.Format("{0} [{1}]", dr["MNU_NM"], dr["OPEN_CNT"]),
                        SmallImage = imageCollection.Images[2],
                        Visible = true,
                        Enabled = true,
                        Tag = dr["MNU_ID"]
                    };
                    navBarGroupFavorite.ItemLinks.Add(item);
                    navBarBookmarkAndFavorite.Items.Add(item);
                }
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
            finally
            {
                if (data != null) { data.Dispose(); data = null; }
            }
        }

        #endregion

        #region 폼 오픈 메서드 (메뉴ID로 서버에서 정보를 로딩하여 폼을 생성한다.)

        public void OpenForm(object id, Image tabImage)
        {
            try
            {
                //서버에서 폼정보를 받아온다.
                DataTable dt = GetFormInfoData(id);
                if (dt == null || dt.Rows.Count == 0)
                {
                    MsgBox.Show("해당 폼이 존재하지 않습니다." + Environment.NewLine +
                                "관리자에 문의하세요!!!");
                    return;
                }

                DataRow row = dt.Rows[0];

                NavMenuItem menuItem = new NavMenuItem()
                {
                    MenuId = row["MNU_ID"].ToString(),
                    MenuName = row["MNU_NM"].ToString(),
                    ViewId = row["VIEW_ID"].ToString(),
                    ViewName = row["VIEW_NM"].ToString(),
                    Assembly = row["ASSEMBLY"].ToString(),
                    Namespace = row["NM_SPACE"].ToString(),
                    Instance = row["INSTANCE"].ToString(),
                    LargeImage = row["LARGE_ICON"].ToString(),
                    SmallImage = row["SMALL_ICON"].ToString(),
                    Description = row["DESCRIPTION"].GetNullToEmpty(),
                    RefData = row["REF_DATA"].GetNullToEmpty(),
                    IsInq = (row["INQ_YN"].ToString().Equals("Y") ? true : false),
                    IsEdt = (row["EDT_YN"].ToString().Equals("Y") ? true : false),
                    IsDel = (row["DEL_YN"].ToString().Equals("Y") ? true : false),
                    IsFix = (row["FIX_YN"].ToString().Equals("Y") ? true : false),
                    IsPrt = (row["PRT_YN"].ToString().Equals("Y") ? true : false)
                    //Permission = Convert.ToInt32(dt.Rows[0]["PERMISSION"]) 

                };

                //폼이 생성되었는지 검사
                //폼의 Instance명은 동일 폼을 여러 메뉴에서 사용하는 경우에 메뉴ID를 연결하여 사용한다.
                if (FormHelper.IsLoadedForm(menuItem.Instance + "_" + menuItem.MenuId.GetNullToEmpty()))
                {
                    FormHelper.GetParentForm(menuItem.Instance + "_" + menuItem.MenuId.GetNullToEmpty()).Focus();
                    return;
                }

                //폼 생성
                BaseForm form = CreateForm(menuItem.Assembly, menuItem.Namespace, menuItem.Instance);
                if (form == null)
                {
                    throw new Exception("폼이 생성되지 않았습니다." + Environment.NewLine + Environment.NewLine +
                                "어셈블리: " + menuItem.Assembly + Environment.NewLine +
                                "네임스페이스: " + menuItem.Namespace + Environment.NewLine +
                                "인스턴스명: " + menuItem.Instance);
                }
                form.Name = menuItem.Instance + "_" + menuItem.MenuId.GetNullToEmpty();
                form.Text = menuItem.MenuName;
                form.NavMenuItemData = menuItem;
                form.TabImage = tabImage;
                form.MainView = String.Empty;
                form.MdiParent = this;
                form.ReferData = menuItem.RefData;
                form.Show();

            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }

        #endregion

        #region 폼정보를 서버에 요청하여 정보를 받아온다.

        public DataTable GetFormInfoData(object id)
        {
            DataRequest req = null;
            DataResult res = null;
            DataTable dt = null;
            try
            {
                req = new DataRequest();
                DataTable dtParams = (new DataParam()
                {
                    {"R_CORP_CD",  GlobalVar.CorpCd},
                    {"R_CRUD",  ""},
                    {"R_EMP_NO",  GlobalVar.EmpNo},
                    {"R_DUMMY",  ""},
                    {"V_MNU_ID", id}
                }).GetDictionaryToDataTable();

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_MM000200L10_R20 = dtParams;
                req.ProcParam.sendValue = sendValue;

                res = (new ProcHttpClient()).Execute(req);
                if (!res.IsError)
                {
                    if (res.GetErrorNumber() == 0)
                    {
                        dt = res.GetData(0);
                    }
                    else
                    {
                        MsgBox.Show(res.GetErrorMessage());
                    }
                }
                else
                {
                    MsgBox.ErrorShow(res.Message, res.ErrorObject);
                }

            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
            finally
            {
                if (req != null) { req.Dispose(); req = null; }
                if (res != null) { res.Dispose(); res = null; }
            }
            return dt;
        }

        #endregion

        #region 폼을 생성한다.

        public BaseForm CreateForm(string assemblyName, string namespaceName, string instanceName)
        {
            try
            {
                if (String.IsNullOrEmpty(assemblyName) || String.IsNullOrEmpty(namespaceName) || String.IsNullOrEmpty(instanceName))
                    return null;

                Assembly assembly = null;
                if (Assembly.GetExecutingAssembly().Equals(Assembly.LoadFrom(@"" + assemblyName)))
                    assembly = Assembly.GetExecutingAssembly();
                else
                    assembly = Assembly.LoadFrom(String.Format(@"{0}\\{1}", Application.StartupPath, assemblyName));

                return (BaseForm)assembly.CreateInstance(String.Format("{0}.{1}", namespaceName, instanceName));
            }
            catch (Exception ex)
            {
                throw new Exception((new ErrorHandler()).GetMessage(ex));
            }
        }

        #endregion

        #region 버튼명칭설정
        private void SetButtonName()
        {
            try
            {
                barButtonNew.Caption = "신규[F3]";
                barButtonCopy.Caption = "복사[F4]";
                barButtonSave.Caption = "저장[F7]";
                barButtonSaveAndClose.Caption = "저장후 닫기[Ctrl+F7]";
                barButtonSaveAndNew.Caption = "저장후 신규[Alt+F7]";
                barButtonCancel.Caption = "취소[F8]";
                barButtonDelete.Caption = "삭제[F6]";
                barButtonValidate.Caption = "오류검사";
                barButtonConfirm.Caption = "확정";
                barButtonRefresh.Caption = "조회[F2]";
                barButtonPrevious.Caption = "이전";
                barButtonNext.Caption = "다음";
                barButtonDownload.Caption = "다운로드";
                barButtonExport.Caption = "엑셀[F9]";
                barButtonPreview.Caption = "미리보기[F10]";
                barButtonPrint.Caption = "인쇄[F11]";
                barButtonClose.Caption = "종료[F12]";
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }
        #endregion

        #region 메뉴 검색
        //메인메뉴 검색 기능
        private void TxtFindMenu_EditValueChanged(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                try
                {
                    CreateMainMenu();           //전체메뉴에서 검색하기 위해 다시 메뉴를 만든다.

                    DataTable menuDt = mainMenu.DataSource as DataTable;
                    string search_name = txtFindMenu.Text;
                    if (search_name != "")
                    {
                        //텍스트박스에 입력한 메뉴를 찾는다.(하위메뉴만)
                        DataTable Tdt = menuDt.Select(string.Format("MNU_NM LIKE '%{0}%' AND IS_VIEW = 'Y'", search_name)).CopyToDataTable();
                        if (Tdt != null)
                        {
                            SetMainMenu(Tdt);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MsgBox.ErrorShow(ex);
                }
            }
        }
        #endregion

        #region 알람설정
        void tempTimer_Tick(object sender, EventArgs e)
        {
            try
            {
                tempTimer.Enabled = false;
                if (GlobalVar.AlarmState == "ON")
                {
                    DataRequest req = new DataRequest();
                    DataResult res = new DataResult();

                    DataParam data = new DataParam();
                    data.Add("CORP_CD", GlobalVar.CorpCd);
                    data.Add("R_CRUD", "R10");
                    DataTable dtParams = (data as DataParam).GetDictionaryToDataTable().SetParaRename();

                    dynamic sendValue = new ExpandoObject();
                    sendValue.USP_ALERT_TEST = dtParams;
                    req.ProcParam.sendValue = sendValue;
                    res = (new ProcHttpClient()).Execute(req);
                    int count = res.GetData(0).Rows.Count;



                    int coountAlarmMax = 0;
                    if (count != 0)
                    {
                        DataTable Data = res.GetData(0);

                        //string asdf1 = string.Join(Environment.NewLine,
                        //        Data.Rows.OfType<DataRow>().Select(x => string.Join(";", x.ItemArray)));


                        //alertAprvCheck.Show(this, asdf1 + "\n", "\n" + "알람내역");

                        foreach (DataRow row in Data.Rows)
                        {
                            if (!row.Table.Columns.Contains("ALARM_ID"))
                            {
                                break;
                            }

                            if (coountAlarmMax > 9)
                                break;

                            int alarmID = int.Parse(row["ALARM_ID"].ToString());
                            if (!alarmList.Contains(alarmID))
                            {
                                alertAprvCheck.Show(this, row["ALARM_ID"].ToString(), row["ALARM_DETAIL"].ToString());
                                alarmList.Add(alarmID);
                                coountAlarmMax++;

                            }
                        }

                    }
                }
                tempTimer.Enabled = true;
            }
            catch (Exception ex)
            {

            }
        }

        public void ClearAlarmList()
        {
            for (int i = 0; i < activeForms.Count; i++)
                activeForms[i].Close();
        }

        private void AlertAprvCheck_FormLoad(object sender, DevExpress.XtraBars.Alerter.AlertFormLoadEventArgs e)
        {
            (e.AlertForm.Buttons[1] as AlertPinButton).SetDown(true);
            activeForms.Add(e.AlertForm);
            e.AlertForm.Disposed += new EventHandler(AlertForm_Disposed);
        }

        private void AlertForm_Disposed(object sender, EventArgs e)
        {
            AlertFormCore alertForm = (AlertFormCore)sender;
            activeForms.Remove(alertForm);
        }

        private void AlertAprvCheck_AlertClick(object sender, DevExpress.XtraBars.Alerter.AlertClickEventArgs e)
        {
            EM160110L10 form = new EM160110L10();
           
            OpenForm("10517", imageCollection.Images[2]);
        }
        #endregion


    }
}

