#region Header
//---------------------------------------------------------------------------
//
// Class Name   : QD210130L10
// Description  : 문서조회
// Create By    : 2018.08.16  김영회
//
//---------------------------------------------------------------------------
#endregion

using DevExpress.XtraTreeList;
using GMINMES.Models;
using GMINMES.Util;
using GMINMES.View.Bases;
using GMINMES.View.Controls;
using GMINMES.View.Helper;
using GMINMES.View.TreeControls;
using GMINMES.Win.Comm.HttpClients;
using GMINMES.Win.Utils;
using System;
using System.Data;
using System.Diagnostics;
using System.Dynamic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace GMINMES.View.QD
{
    public partial class QD210130L10 : BaseForm
    {
        byte[] array;
        Control[] controls = null;

        #region Constructor
        public QD210130L10()
        {
            InitializeComponent();
            controls = lc.GetAllControls().Where(con => con.GetType() != typeof(LayoutControlEx)).ToArray();

            //그리드 상태이미지
            gridM00.GetStateImage += GridM00_GetStateImage;
            //그리드 아이콘이미지
            gridM00.GetSelectImage += GridM00_GetSelectImage;
            //그리드 클릭이벤트
            gridM00.MouseClick += GridM00_MouseClick;
            //다운로드 이벤트
            btnQdcDown.Click += BtnQdcDown_Click;
            //미리보기 이벤트
            btnPreview.Click += BtnPreview_Click;
        }

        private void BtnPreview_Click(object sender, EventArgs e)
        {
            //파일스트림으로 파일 껍데기 만듬 Path는 local temp
            FileStream stream = File.Create($"{Path.GetTempPath()}{btnQdcDat.EditValue.ToString()}", array.Length);
            //BinaryWriter에 파일 생성
            BinaryWriter bw = new BinaryWriter(stream);
            //Binary에 byte파일 넣음
            bw.Write(array);
            bw.Close();
            stream.Close();
            //Temp에 저장된 파일을 Process Start
            Process.Start($"{Path.GetTempPath()}{btnQdcDat.EditValue.ToString()}");
        }

        private void BtnQdcDown_Click(object sender, EventArgs e)
        {
            if (btnQdcDat.EditValue.GetNullToEmpty() != "")
            {
                //Save Dialog
                SaveFileDialog saveFileDialog1 = new SaveFileDialog();
                //다운로드 Filter
                saveFileDialog1.Filter = "All files (*.*)|*.*";
                saveFileDialog1.FileName = btnQdcDat.EditValue.ToString();
                //엑셀 확장자 일 경우 다운로드 시 파일서버로 저장
                if(Path.GetExtension(saveFileDialog1.FileName) == ".xls" || Path.GetExtension(saveFileDialog1.FileName) == ".xlsx")
                {
                    //나중에 경창벤드 Nas 주소로 수정할것
                    //saveFileDialog1.InitialDirectory = @"\\192.168.200.216\AIDFile";
                }
                //다운로드 위치 복구
                saveFileDialog1.RestoreDirectory = true;

                if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    //DataLoad시 전역변수에 저장되있는 Array가져오기
                    var pdfBinaryBuffer = array;
                    //File Data로 만듬
                    var file = File.Create(saveFileDialog1.FileName.ToString(), pdfBinaryBuffer.Length);
                    file.Write(pdfBinaryBuffer, 0, pdfBinaryBuffer.Length);
                    file.Close();
                }
            }
            else
            {
                ShowMsgBox("등록된 파일이 없습니다.");
            }
        }

        #endregion

        #region // 컨트롤셋팅 //
        protected override void InitButtons()
        {
            SetToolbarButtons(new Models.ToolbarButtons()
            {
                Save = false,
                SaveAndClose = false,
                SaveAndNew = false,
                Cancel = false,
                Delete = false,
                Confirm = false,
                Next = false,
                Previous = false,
                Download = false,
                Export = true,
                Print = true,
                Preview = true
            });
        }

        protected override void InitControls()
        {
            if (this.ReferData.GetType() == typeof(string) && this.ReferData.GetNullToEmpty() == "POP")
            {

            }
            else
            {
                SetFieldNames();
            }

            //컨트롤러 전체 Enable
            controls.CallMethod("SetEnable");
            txtOFindText.SetEnable(true);

            // 문서뷰어 초기자료표시
            pdfViewer1.LoadDocument(Path.GetFullPath($@"{Application.StartupPath}\Files\QCD.pdf"));
        }

        protected override void InitGrid()
        {

        }
        #endregion

        #region // 데이터핸들링 //
        protected override void DataLoad(object param)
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
                    {"V_LOGIN_ID", GlobalVar.LoginId},
                    {"V_FIND_TEXT", txtOFindText.EditValue.GetNullToEmpty() } //검색어
                }).GetDictionaryToDataTable();

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_QD210130L10_R10 = dtParams;
                req.ProcParam.sendValue = sendValue;

                res = (new ProcHttpClient()).Execute(req);
                if (!res.IsError)
                {
                    SetGridM00(res.GetData(0));    // Grid Setting
                    gridM00.ExpandLevel(1);        // 검색 후에는 메뉴 확장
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

        public void DataSubLoad(object param)
        {
            ShowWait();

            DataParam data = new DataParam();
            data.Add("QDC_NO", param);
            data.Add("R_CRUD", "R10");

            DataRequest req = null;
            DataResult res = null;
            try
            {

                req = new DataRequest();
                dynamic sendValue = new ExpandoObject();
                DataTable dtParams = (data as DataParam).GetDictionaryToDataTable().SetParaRename();
                sendValue.USP_QD210110L10_A11 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);
                if (!res.IsError)
                {
                    if (res.Data != null && res.GetData(0) != null && res.GetData(0).Rows.Count > 0)
                    {
                        DataRow dr = res.GetData(0).Rows[0];
                        dr.lcGroupBind(lc);
                        btnQdcDat.Text = dr["QDC_DAT_NM"].GetNullToEmpty();

                        //전역변수에 파일 데이터 할당
                        array = Convert.FromBase64String(dr["QDC_DAT"].GetNullToEmpty());

                        //만약 파일이 PDF라면 뷰어에 출력
                        if (Path.GetExtension(btnQdcDat.EditValue.ToString()) == ".pdf")
                        {
                            //스트림형식으로 변환
                            MemoryStream ms = new MemoryStream(array);
                            //PDF뷰어로 출력
                            pdfViewer1.LoadDocument(ms);
                        }
                        else
                        {
                            //PDF가 아니라면 문서뷰어 초기자료 표시
                            pdfViewer1.LoadDocument(Path.GetFullPath($@"{Application.StartupPath}\Files\QCD.pdf"));
                            //폴더가 아니고, 잘못된 파일이 아니라면 프로세스 스타트 실행
                            if (Path.GetExtension(btnQdcDat.EditValue.ToString()) != "")
                            {
                                //Process.Start 실행 메서드
                                BtnPreview_Click(null, null);
                            }
                        }
                    }
                    else
                    {
                        return;
                    }
                }
                else
                {
                    ShowErrBox(res.Message, res.ErrorObject);
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
            finally
            {
                if (res != null) { res.Dispose(); res = null; }
                CloseWait();
            }
        }
        #region 그리드 트리메뉴 생성
        //최초 시작시 작동하는 그리드
        private void CreateGridM00()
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
                    {"V_LOGIN_ID", GlobalVar.LoginId}
                }).GetDictionaryToDataTable();

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_QD210130L10_R10 = dtParams;
                req.ProcParam.sendValue = sendValue;

                res = (new ProcHttpClient()).Execute(req);
                if (!res.IsError)
                {
                    SetGridM00(res.GetData(0));    // Grid TREE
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

        private void SetGridM00(DataTable data)
        {
            //sort 등 Grid Setting
            gridM00.RootValue = 0;
            gridM00.DataSource = data;
            //확장이 필요할경우 주석해제
            //gridM00.ExpandLevel(1);
            gridM00.BestFitColumns();
            gridM00.Sort(new string[] { "DSP_SEQ", "QDC_NO" }, null);
            gridM00.Nodes[0].Expanded = true;
        }

        private void InitGridM00()
        {
            try
            {
                //Grid 옵션 셋팅
                gridM00.OptionsBehavior.PopulateServiceColumns = true;
                gridM00.OptionsBehavior.AllowExpandOnDblClick = true;
                gridM00.OptionsView.ShowColumns = false;
                gridM00.OptionsView.ShowIndicator = false;
                gridM00.OptionsView.ShowHorzLines = false;
                gridM00.OptionsView.ShowVertLines = false;
                gridM00.OptionsView.AutoWidth = true;
                gridM00.OptionsView.EnableAppearanceEvenRow = false;
                gridM00.OptionsView.EnableAppearanceOddRow = false;

                //Column Add
                gridM00.AddColumn("QDC_NM");
                gridM00.AddColumn("QDC_NO", false);
                gridM00.AddColumn("DSP_SEQ", false);
                gridM00.AddColumn("QDC_NO_UP", false);
                gridM00.AddColumn("CHILD_COUNT", false);
                gridM00.AddColumn("IS_VIEW", false);
                gridM00.AddColumn("QDC_DAT", false);
                gridM00.AddColumn("QDC_DAT_NM", false);
                gridM00.ParentFieldName = "QDC_NO_UP";
                gridM00.KeyFieldName = "QDC_NO";
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }
        #endregion

        #region 그리드에서 상태이미지 변경

        void GridM00_GetStateImage(object sender, GetStateImageEventArgs e)
        {
            //QDC_NO_UP 값이 * 이면 폴더
            if (e.Node.GetValue("QDC_TYP").GetNullToEmpty() == "00")
            {
                if (e.Node.Expanded)
                    e.NodeImageIndex = imageCollection1.Images.IndexOf(imageCollection1.Images["fopen.png"]);
                else
                    e.NodeImageIndex = imageCollection1.Images.IndexOf(imageCollection1.Images["fclose.png"]);
            }
            else //아니라면 문서
            {
                //데이터가 없으면 none Image
                if (e.Node.GetValue("QDC_DAT_NM").GetNullToEmpty() == "")
                {
                    e.NodeImageIndex = imageCollection1.Images.IndexOf(imageCollection1.Images["fnone.png"]);
                }
                else //있으면 설정된 이미지로 적용
                {
                    string ext = Path.GetExtension(e.Node.GetValue("QDC_DAT_NM").GetNullToEmpty());

                    e.NodeImageIndex = imageCollection1.Images.IndexOf(imageCollection1.Images["fnoext.png"]);

                    if (!string.IsNullOrEmpty(ext))
                    {
                        if (imageCollection1.Images[$"f{ext.Replace(".", "")}.png"] != null)
                        {
                            e.NodeImageIndex = imageCollection1.Images.IndexOf(imageCollection1.Images[$"f{ext.Replace(".", "")}.png"]);
                        }
                        else if (imageCollection1.Images[$"f{ext.Replace(".", "")}.txt"] != null)
                        {
                            e.NodeImageIndex = imageCollection1.Images.IndexOf(imageCollection1.Images[$"f{ext.Replace(".", "")}.pptx"]);
                        }
                    }
                }

            }
        }
        void GridM00_GetSelectImage(object sender, GetSelectImageEventArgs e)
        {
            if (e.Node.HasChildren)
                e.NodeImageIndex = 1;
        }

        void GridM00_MouseClick(object sender, MouseEventArgs e)
        {
            try
            {
                TreeListEx tree = sender as TreeListEx;
                TreeListHitInfo info = tree.CalcHitInfo(tree.PointToClient(MousePosition));

                if (e.Button == System.Windows.Forms.MouseButtons.Left)
                {
                    //셀을 클릭하고 차일드파일이 없고 파일이 등록된 경우에만 파일을 열 수 있음
                    if (info.HitInfoType == HitInfoType.Cell && !info.Node.HasChildren)
                    {
                        txtQdcNo.EditValue = info.Node.GetValue("QDC_NO");
                        //sub영역 Dataload
                        DataSubLoad(txtQdcNo.EditValue.GetNullToEmpty());
                    }
                }
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }

        #endregion

        #region Grid 팝업메뉴 처리
        #endregion

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            try
            {
                //그리드 구성
                InitGridM00();
                CreateGridM00();
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
            finally
            {

            }
        }
    }
}