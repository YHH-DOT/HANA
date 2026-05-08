using DevExpress.Utils;
using GMINPOP.Models;
using GMINPOP.Util;
using GMINPOP.View.Bases;
using GMINPOP.View.Controls;
using GMINPOP.View.Helper;
using GMINPOP.View.Interfaces;
using GMINPOP.Win.Utils;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Dynamic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows.Forms;

namespace GMINPOP.View.POP
{
    public partial class MainForm : BaseUIForm, IBaseForm
    {
        #region Member
        Control[] controls = null;
        //public string sItemCd { get { return txtLineClsNm.Text; } }

        bool isAlertFormOpen = false;       // 중복실행방지


        public string DateEdirDt { get => datEdirDt.EditValue.GetNullToEmpty(); } //2022.09.28 baseform에서 호출시 접근
        public string PdirWeight1 { get => spnSWeight1.EditValue.GetNullToEmpty(); } //엽채류 : BaseUIForm에서 호출시 접근
        public string PdirWeight2 { get => spnSWeight2.EditValue.GetNullToEmpty(); } //구근류 : BaseUIForm에서 호출시 접근
        #endregion

        public MainForm()
        {
            InitializeComponent();

            gridEx.RowClick += GridEx_RowClick;
            controls = lcContent.GetAllControls(isRecursive: true).Where(con => con.GetType() != typeof(LayoutControlEx)).ToArray();
            btnNGAdd.Click += BtnNGAdd_Click;
            btnLOSSAdd.Click += BtnLOSSAdd_Click;
            //작업표준서
            btnOperSheet.Click += BtnOperSheet_Click;
            //BOM정전개 보기
            btnShowBom.Click += BtnShowBom_Click;
            //입고라벨 출력
            btnLabelOut.Click += BtnLabelOut1_Click;
            //생산라벨 출력
            btnLabelPro.Click += BtnLabelPro_Click;

            // 타이머설정
#if DEBUG
            timerAlert.Interval = 1000 * 10;    // 10초마다 발생
#else
            timerAlert.Interval = 1000 * 600;   // 10분마다 발생
#endif
            timerAlert.Tick += new EventHandler(timerAlert_Tick);
            timerAlert.Start();

            SetGrid();
        }


        // 매 1초마다 Tick 이벤트 핸들러 실행
        private void timerAlert_Tick(object sender, EventArgs e)
        {
            if (isAlertFormOpen)
                return;

            try
            {
                string strMessage = "";
                List<SendDataV2> list = new List<SendDataV2>();
                // 알람
                list.Add(new SendDataV2("USP_PPR01110L10_R10", new DataTable().RowAdd()
                                       .DataTableColumnInputData("R_CRUD", "R01")
                                       .DataTableColumnInputData("V_POP_NO", GlobalVar.WaCd)
                                     ));

                ReturnData rtn = ProcCall(list);
                if (rtn.success)
                {
                    DataTable dt = rtn.data.GetData(0);
                    if (rtn.data.GetData(0).Rows.Count.GetIntNullToZero() > 0)
                    {
                        isAlertFormOpen = true;
                        ShowForm(typeof(AlertMessageForm), true, title: "알림메시지표시");
                    }
                    else
                    {
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                ShowErrBox("처리 오류가 발생했습니다.1", true);
            }
            finally
            {
                isAlertFormOpen = false;
            }
        }


        //BOM정전개 보기
        private void BtnShowBom_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            DataRequest req = new DataRequest();
            DataResult res = null;
            GlobalVar.popItemCd = gridEx.GetValue(gridEx.FocusedRowHandle, "ITEM_CD").GetNullToEmpty();
            GlobalVar.popItemRv = gridEx.GetValue(gridEx.FocusedRowHandle, "ITEM_RV").GetNullToEmpty();
            List<ColumnInfo> listColumn = new List<ColumnInfo>();

            if (GlobalVar.popItemCd.GetNullToEmpty() == "")
            {
                ShowErrBox("작업지시서를 선택해주세요.", true);
                return;
            }

            DataParam data = new DataParam();

            if (mBomRv == "99")
            {
                data.Add("R_CRUD", "R11");
                data.Add("ITEM_CD", GlobalVar.popItemCd);
                data.Add("ITEM_RV", GlobalVar.popItemRv);
                data.Add("BOM_CD", mBomCd);
                data.Add("BOM_RV", mBomRv);
            }
            else
            {
                data.Add("CORP_CD", GlobalVar.CorpCd);
                data.Add("R_CRUD", "R10");
                data.Add("ITEM_CD", GlobalVar.popItemCd);
                data.Add("ITEM_RV", GlobalVar.popItemRv);
                data.Add("BOM_CD", mBomCd);
                data.Add("BOM_RV", mBomRv);
            }

            DataTable dtParams = (data as DataParam).GetDictionaryToDataTable().SetParaRename();

            dynamic sendValue = new ExpandoObject();
            sendValue.USP_PD110250E30_A10 = dtParams;
            req.ProcParam.sendValue = sendValue;
            res = ServerProcRequest(req);

            if (!res.IsError)
            {
                dt = res.GetData(0);
                if (dt.Rows.Count.GetIntNullToZero() <= 0)
                {
                    ShowErrBox("등록된 BOM이 없습니다.", true);
                    return;
                }
                if (dt.Rows.Count > 0)
                {
                    foreach (DataColumn col in dt.Columns)
                    {
                        listColumn.Add(new ColumnInfo(col.ColumnName));
                    }

                    dt.Rows[0].lcGroupBind(lcContent);

                    GlobalVar.SelectedWork = dt.Rows[0];
                }
                ShowForm(typeof(BomForm), true, listColumn, dt, "BOM", 90, 90, "BOM");
            }
            else
            {
                Message = LogMessage(FuncEx.LogType.ERROR, res.Message);
            }
        }
        //작업표준서 보기
        private void BtnOperSheet_Click(object sender, EventArgs e)
        {
            GlobalVar.popItemCd = gridEx.GetValue(gridEx.FocusedRowHandle, "ITEM_CD").GetNullToEmpty();
            GlobalVar.popItemRv = gridEx.GetValue(gridEx.FocusedRowHandle, "ITEM_RV").GetNullToEmpty();
            ShowForm(typeof(WorkOperationSheetForm), true, title: "작업표준서 및 도면");
        }


        /// <summary>
        /// 불량 버튼 클릭 이벤트
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnNGAdd_Click(object sender, EventArgs e)
        {
            List<DataRow> EmpNoList = new List<DataRow>();
            EmpNoList = GlobalVar.EmpNoList;

            if (GlobalVar.selectedPdirCls == "20")
            {
                if (mPdirNo == "")
                {
                    ShowErrBox("품목을 선택하여 주십시오.", true);
                    return;
                }

                if (EmpNoList.GetNullToEmpty() == "")
                {
                    ShowErrBox("작업자를 선택해 주세요.", true);
                    return;
                }

                bool IsStarted = false;
                bool IsStopped = false;
                //COM_YN 판별
                IsStopped = GetPdirComState();
                //ST_YN 판별
                IsStarted = GetBtnPdirEndState();

                if (IsStopped == true)
                {
                    ShowErrBox("중단 해제 후 불량수량을 등록할 수 있습니다.");
                    return;
                }

                if (IsStarted == false)
                {
                    ShowErrBox("작업 시작 후 불량수량을 등록할 수 있습니다.");
                    return;
                }
            }
            else if (GlobalVar.selectedPdirCls == "10")
            {
                if (mPdirNo == "")
                {
                    ShowErrBox("품목을 선택하여 주십시오,", true);
                    return;
                }
                if (EmpNoList.GetNullToEmpty() == "")
                {
                    ShowErrBox("작업자를 선택해 주세요", true);
                    return;
                }
            }

            if (ShowForm(typeof(BadRegiForm), true, title: "불량등록") == DialogResult.OK)
            {
                RowClick(gridEx.MainView.FocusedRowHandle);
            }

        }

        /// <summary>
        /// 작업지시, 출고지지서, 발주서(입고) Row선택
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void GridEx_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            //GridRowSelect(e.RowHandle);
            //if (WorkOrOut == "Work")
            //{
            //    //if (gridEx.GetValue(e.RowHandle, "PDIR_NO").GetNullToEmpty() != "")
            //    if (mPdirNo == gridEx.GetValue(e.RowHandle, "PDIR_NO").GetNullToEmpty())
            //    {
            //        BindCount();
            //        return;
            //    }
            //}
            //else if (WorkOrOut == "IN")
            //{
            //    if (mPdirNo == gridEx.GetValue(e.RowHandle, "PORD_NO").GetNullToEmpty())
            //    {
            //        BindCount();
            //        return;
            //    }
            //}
            //else if(WorkOrOut == "Out")
            //{
            //    //if (gridEx.GetValue(e.RowHandle, "EDIR_NO").GetNullToEmpty() != "")
            //    if (mPdirNo == gridEx.GetValue(e.RowHandle, "EDIR_NO").GetNullToEmpty())
            //    {
            //        BindCount();
            //        return;
            //    }
            //}

            RowClick(e.RowHandle);
            //SetUI();
        }

        private void RowClick(int rowHandle)
        {
            GridRowSelect(rowHandle);
            //if (WorkOrOut == "Work")
            //{
            //    //if (gridEx.GetValue(e.RowHandle, "PDIR_NO").GetNullToEmpty() != "")
            //    if (mPdirNo == gridEx.GetValue(rowHandle, "PDIR_NO").GetNullToEmpty())
            //    {
            //        mItemCd = gridEx.GetValue(rowHandle, "ITEM_CD").GetNullToEmpty();
            //        mItemRv = gridEx.GetValue(rowHandle, "ITEM_RV").GetNullToEmpty();
            //        mBomCd = gridEx.GetValue(rowHandle, "BOM_CD").GetNullToEmpty();
            //        mBomRv = gridEx.GetValue(rowHandle, "BOM_RV").GetNullToEmpty();

            //        BindCount();
            //        return;
            //    }
            //}
            //else if (WorkOrOut == "IN")
            //{
            //    if (mPdirNo == gridEx.GetValue(rowHandle, "PORD_NO").GetNullToEmpty())
            //    {
            //        BindCount();
            //        return;
            //    }
            //}
            //else if (WorkOrOut == "Out")
            //{
            //    //if (gridEx.GetValue(e.RowHandle, "EDIR_NO").GetNullToEmpty() != "")
            //    if (mPdirNo == gridEx.GetValue(rowHandle, "EDIR_NO").GetNullToEmpty())
            //    {
            //        BindCount();
            //        return;
            //    }
            //}
        }
        /// <summary>
        /// 작업지시, 출고지지서 선택
        /// </summary>
        /// <param name="rowHandle"></param>
        private void GridRowSelect(int rowHandle)
        {
            if (rowHandle < 0)
            {
                return;
            }

            //SDW 2022.09.27 
            //그리드 선택시 rowHandle이 0으로 넘어오고 데이터 그리드에 값이 없을경우 오류발생
            //그리드 null 체크 및 rowcount 체크하여 없으면 선택코드 하지 못하게 함.
            if (gridEx.MainView.DataSource == null)
                return;

            if (gridEx.MainView.DataRowCount == 0)
                return;

            DataRow dr = (gridEx.MainView.GetRow(rowHandle) as DataRowView).Row;
            GlobalVar.SelectedWork = dr;
            mItemCd = null;
            mItemRv = null;
            object com_yn = null;
            object st_yn = null;

            if (WorkOrOut == "Work")
            {
                mPdirNo = dr["PDIR_NO"].GetNullToEmpty();
                mPdirSq = dr["PDIR_SQ"].GetNullToEmpty();
                mPdirCls = dr["PDIR_CLS"].GetNullToEmpty();
                mEQInfo = dr["EQUI_CD"].GetNullToEmpty();
                mMDCode = dr["MOLD_CD"].GetNullToEmpty();
                //mLineCls = dr["LINE_CLS"].GetNullToEmpty();
                mBomCd = dr["BOM_CD"].GetNullToEmpty();
                mBomRv = dr["BOM_RV"].GetNullToEmpty();
                mProcCd = dr["PROC_CD"].GetNullToEmpty();

                GlobalVar.popItemCd = dr["ITEM_CD"].GetNullToEmpty();
                GlobalVar.popItemRv = dr["ITEM_RV"].GetNullToEmpty();

                DataRow dt = SelectImg(GlobalVar.popItemCd, GlobalVar.popItemRv, 30); //제품이미지(30)

                if (dt != null)
                {
                    //대표이미지가 있다면 dt의 IMG_DAT 가져오기
                    thumbnail.Image = dt["IMG_DAT"] as Image;
                }
                else
                {
                    //가져올 대표이미지가 없다면 null 
                    thumbnail.Image = null;
                }

                dr.lcGroupBindGroup(lcGroupWork);

                //작업지시 중단/진행 상황 가져오기
                com_yn = CodeHelp.FindData(CodeHelpTypeEnum.GetPm3000m_Comyn, new List<object> { GlobalVar.CorpCd, mPdirNo });
                if (((DataParam)com_yn).GetValue("COM_YN").Equals("P"))
                {
                    SetPdirCOM_YN("P");
                }
                else
                {
                    SetPdirCOM_YN("N");
                }

                //TODO: TEMP 테이블 기록 확인하기
                //1. 기록있는지 확인
                List<SendDataV2> list = new List<SendDataV2>();
                // 알람
                list.Add(new SendDataV2("USP_POP_PDIR_ST_BUTTON", new DataTable().RowAdd()
                                       .DataTableColumnInputData("R_CRUD", "R10")
                                       .DataTableColumnInputData("V_PDIR_NO", mPdirNo)
                                       .DataTableColumnInputData("V_PROC_CD", mProcCd)
                                     ));

                ReturnData rtn = ProcCall(list);
                if (rtn.success)
                {
                    DataTable dtState = rtn.data.GetData(0);

                    //2-1. 기록있다면 가장 최신의 STATE 가져오기
                    if (dtState.Rows.Count.GetIntNullToZero() > 0)
                    {
                        DataRow row = dtState.Rows[0];
                        //2-1-1. STARTED (시작버튼이 눌렸었다는 뜻) 중단과 완료처리 버튼이 보이도록 셋팅
                        if (row["WORK_STATE"].GetNullToEmpty() == "S")
                        {
                            SetPdirST_YN("Y");
                        }
                        //2-1-2. STOPPED (중단버튼이 눌렸었다는 뜻) 중단해제 버튼이 보이도록 셋팅
                        if (row["WORK_STATE"].GetNullToEmpty() == "P")
                        {
                            SetPdirCOM_YN("P");
                        }
                        //2-1-3. RESTARTED (중단해제 버튼이 눌렸다는 뜻) 중단과 시작버튼이 보이도록 셋팅
                        if (row["WORK_STATE"].GetNullToEmpty() == "RES")
                        {
                            SetPdirCOM_YN("N");
                            //SetPdirST_YN("Y");
                        }
                    }

                    else
                    {
                        //2-2. 기록이 없다면 시작버튼이 보이도록 세팅
                        SetPdirST_YN("N");
                    }
                }

                //입고일때 이름이 중복되므로 따로 설정을 해주어야 한다.
                //if (GlobalVar.selectedPdirCls == "10")
                //{
                //    txtBoxpCnt.EditValue = dr["BOXP_CNT"].GetNullToEmpty();
                //}

                //금형코드 있는 작업지시일 때만 캐피티로 양품수량 나누기
                if (dr["MOLD_CD"].GetNullToEmpty() != String.Empty)
                {
                    mPbQty = dr["PB_QTY"].GetNullToEmpty();
                    if (dr["PB_QTY"].GetIntNullToZero() != 0)
                    {
                        spnPPOKQty.EditValue = dr["S_GOD_QTY"].GetDecimalNullToZero() / dr["PB_QTY"].GetDecimalNullToZero();
                        spnSBadQty.EditValue = dr["S_BAD_QTY"].GetDecimalNullToZero() / dr["PB_QTY"].GetDecimalNullToZero();
                    }
                }
                else
                {
                    mPbQty = string.Empty;
                    spnPPOKQty.EditValue = dr["S_GOD_QTY"].GetDecimalNullToZero();
                    spnSBadQty.EditValue = dr["S_BAD_QTY"].GetDecimalNullToZero();
                    spnSLossQty.EditValue = dr["S_LOSS_QTY"].GetDecimalNullToZero(); //LOSS
                }

                spnPPQty.EditValue = dr["PDIR_QTY"].GetDecimalNullToZero();
                spnPPPQty.EditValue = dr["S_PRO_QTY"].GetDecimalNullToZero();
                BindCount();
                //BtnWeightSearch();
            }
            else if (WorkOrOut == "IN")
            {
                mPdirNo = dr["PORD_NO"].GetNullToEmpty();
                mPdirSq = dr["PORD_SQ"].GetNullToEmpty();
                //그리드안에  Name명이 중복되어 각각 처리
                txtItemCd1.Text = dr["ITEM_CD"].GetNullToEmpty();
                //txtItemSize1.Text = dr["ITEM_SIZE"].GetNullToEmpty();
                //txtBoxpCnt1.Text = dr["BOXP_CNT"].GetNullToEmpty();
                //txtSubSize1.Text = dr["SUB_SIZE"].GetNullToEmpty();
                txtWgt1.Text = dr["WGT"].GetNullToEmpty();
                //txtBoxNoNm1.Text = dr["BOX_NO_NM"].GetNullToEmpty();
                memoEditEx1.Text = dr["REMK"].GetNullToEmpty();
                txtItemNm1.Text = dr["ITEM_NM"].GetNullToEmpty();
                //txtItemTemp.Text = dr["ITEM_RV"].GetNullToEmpty();
                spnPNQty.EditValue = dr["QTY"].GetDecimalNullToZero();
                spnPNInQty.EditValue = dr["INP_QTY"].GetDecimalNullToZero();
                spnPNJQty.EditValue = dr["J_QTY"].GetDecimalNullToZero();
                spnTemperature.SetFormat("n2");
                spnTemperature.Clear();
                lupTransCd.SetDefault();
                lupTransCd.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD5120", GlobalVar.CorpCd);
                if (lupTransCd.RowCount > 0) lupTransCd.SelectedIndex = 0;

                lupInpWacd.SetDefault();
                lupInpWacd.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1200", GlobalVar.CorpCd);
                if (lupInpWacd.RowCount > 0) lupInpWacd.SelectedIndex = 0;

                lupInpWacd2.SetDefault();
                lupInpWacd2.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD2060", GlobalVar.CorpCd);
                if (lupInpWacd2.RowCount > 0) lupInpWacd2.SelectedIndex = 0;

                dr.lcGroupBindGroup(lcGroupIn);
                BindCount();

                DataRow dt = SelectImg(dr["ITEM_CD"].GetNullToEmpty(), dr["ITEM_RV"].GetNullToEmpty(), 40); //입고이미지(40)
                if (dt != null)
                    thumbReceive.Image = dt["IMG_DAT"] as Image;
                else
                    thumbReceive.Image = null;
            }
            else if (WorkOrOut == "Out")
            {
                mPdirNo = dr["EDIR_NO"].GetNullToEmpty();
                mEdirDt = dr["EDIR_DT"].GetNullToEmpty();  //2022.09.28 레지스트리(\HKEY_CURRENT_USER\SOFTWARE\GMINPOP_HANA)에 값입력됨. 일단놔둠 조회조건에서만 제외
                mPdirSq = dr["EDIR_SQ"].GetNullToEmpty();
                mPdirCls = dr["EDIR_CLS"].GetNullToEmpty();
                txtOItemNm.Text = dr["ITEM_NM"].GetNullToEmpty();
                spnTotQty.EditValue = dr["QTY"].GetDecimalNullToZero();
                memORemk.Text = dr["REMK"].GetNullToEmpty();
                dr.lcGroupBindGroup(lcGroupOut);

                SetPdirST_YN("Y");

                DataRow dt = SelectImg(dr["ITEM_CD"].GetNullToEmpty(), dr["ITEM_RV"].GetNullToEmpty(), 50); //출고이미지(50)
                if (dt != null)
                    thumbShipping.Image = dt["IMG_DAT"] as Image;
                else
                    thumbShipping.Image = null;
            }

            //SetUI(false);
        }
        private void WeightReciverUI(string gubun, string data)
        {
            if (Application.OpenForms.OfType<ConfigForm>().Any())
            {
                return;
            }

            try
            {
                List<Type> listType = new List<Type>();
                listType.Add(typeof(LabelPubForm));

                List<DataRow> EmpNoList = new List<DataRow>();
                EmpNoList = GlobalVar.EmpNoList;

                if (Application.OpenForms.OfType<BaseForm>().Where(item => listType.Contains(item.GetType())).Any())
                {
                    return;
                }

                if (GlobalVar.selectedPdirCls == "20")
                {
                    
                    if (EmpNoList.GetNullToEmpty() == String.Empty)
                    {
                        ShowErrBox("작업자를 선택하여 주십시오.", true);
                        Message = LogMessage(FuncEx.LogType.NORMAL, $"작업자를 선택하여 주십시오.");
                        return;
                    }
                    List<SendDataV2> list2 = new List<SendDataV2>();

                    list2.Add(new SendDataV2("USP_POP_WEIGHT", new DataTable().RowAdd()
                                           .DataTableColumnInputData("R_CRUD", "I10")
                                           .DataTableColumnInputData("V_PDIR_NO", mPdirNo)
                                           .DataTableColumnInputData("V_PDIR_SQ", mPdirSq)
                                           .DataTableColumnInputData("V_EQUI_CD", mEQInfo)
                                           .DataTableColumnInputData("V_PROC_CD", mProcCd)
                                           .DataTableColumnInputData("V_EMP_NO", EmpNoList[0].ItemArray[0])
                                           .DataTableColumnInputData("V_WEIGHT_GUBUN", gubun)     //구근류
                                           .DataTableColumnInputData("V_PDIR_WEIGHT", data)
                                           .DataTableColumnInputData("V_WEIGHT_AUTO", "Y")
                                         ));
                    ReturnData rtn2 = ProcCall(list2);
                    if (rtn2.success)
                    {
                        BtnWeightSearch();
                        Message = LogMessage(FuncEx.LogType.NORMAL, $"무게 {data} 가 등록되었습니다.");  //PDIR 표시 필요
                    }
                    else
                    {
                        return;
                    }
                        
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }

        }
        /// <summary>
        /// 전자저울 버튼 무게 조회 메소드
        /// </summary>
        private void BtnWeightSearch(string data = "")
        {
            List<SendDataV2> list = new List<SendDataV2>();
            list.Add(new SendDataV2("USP_POP_WEIGHT", new DataTable().RowAdd()
                                    .DataTableColumnInputData("R_CRUD", "R11")
                                    ));
            ReturnData rtn3 = ProcCall(list);
            if (rtn3.success)
            {
                if (data != "")
                {
                    this.Invoke(new MethodInvoker(
                                                  delegate ()
                                                  {
                                                      Leafy = rtn3.data.GetData(0).Rows[0]["PDIR_WEIGHT"].GetNullToEmpty();
                                                      Bulbs = rtn3.data.GetData(0).Rows[1]["PDIR_WEIGHT"].GetNullToEmpty();

                                                      if (data != "")
                                                      {
                                                          Message = LogMessage(FuncEx.LogType.NORMAL, $"무게 {data} 가 등록되었습니다.");  //PDIR 표시 필요
                                                      }
                                                  }
                                                 )
                               );
                }

                //컬렉션오류 예방 변경  23.10.10
                //Application.OpenForms.OfType<BaseUIForm>().FirstOrDefault().Leafy = $"엽채류\n" + rtn3.data.GetData(0).Rows[0]["PDIR_WEIGHT"].GetNullToEmpty() + "KG";
                //Application.OpenForms.OfType<BaseUIForm>().FirstOrDefault().Bulbs = $"구근류\n" + rtn3.data.GetData(1).Rows[0]["PDIR_WEIGHT"].GetNullToEmpty() + "KG";

                //무명 INVOKE METHOD 시작 // 23.10.10 한번더 추가
                this.Invoke(new MethodInvoker(
                                                            delegate ()
                                                            {
                                                                //delegate 함수 정의
                                                                Leafy = $"엽채류\n" + rtn3.data.GetData(0).Rows[0]["PDIR_WEIGHT"].GetNullToEmpty() + "KG";
                                                                Bulbs = $"구근류\n" + rtn3.data.GetData(1).Rows[0]["PDIR_WEIGHT"].GetNullToEmpty() + "KG";

                                                            }
                                                        )
                            );//무명 INVOKE METHOD 종료


                PRIRLoad(GlobalVar.selectedPdirOrgNo, mProcCls); //작업지시조회 재조회
            }
        }
        public void Port4Rcv(string data)
        {
            WeightReciverUI("LEAFY",data);
        }
        public void Port5Rcv(string data)
        {
            WeightReciverUI("BULBS",data);
        }
        public void sWorkEnd()
        {
            if (WorkOrOut == "Work")
            {
                DataTable dtEmpty = GlobalVar.SelectedWork.Table;

                dtEmpty.Rows.Clear();
                dtEmpty = dtEmpty.RowAdd();

                GlobalVar.SelectedWork = dtEmpty.Rows[0];
                mPdirNo = dtEmpty.Rows[0]["PDIR_NO"].GetNullToEmpty();
                dtEmpty.Rows[0].lcGroupBind(lcContent);

                //BindCount();
            }
            else if (WorkOrOut == "IN")
            {
                DataTable dtEmpty = GlobalVar.SelectedWork.Table;

                dtEmpty.Rows.Clear();
                dtEmpty = dtEmpty.RowAdd();

                GlobalVar.SelectedWork = dtEmpty.Rows[0];
                mPdirNo = dtEmpty.Rows[0]["PORD_NO"].GetNullToEmpty();
                dtEmpty.Rows[0].lcGroupBind(lcContent);
            }
            else
            {
                DataTable dtEmpty = GlobalVar.SelectedWork.Table;

                dtEmpty.Rows.Clear();
                dtEmpty = dtEmpty.RowAdd();

                GlobalVar.SelectedWork = dtEmpty.Rows[0];
                mPdirNo = dtEmpty.Rows[0]["EDIR_NO"].GetNullToEmpty();
                mPdirSq = dtEmpty.Rows[0]["EDIR_SQ"].GetNullToEmpty();
                dtEmpty.Rows[0].lcGroupBind(lcContent);

                //BindCount();
            }


        }

        /// <summary>
        /// 생산,양품,불량 수량 바인딩
        /// </summary>
        public void BindCount()
        {

            DataTable dt = new DataTable();
            DataRequest req = null;
            DataResult res = null;
            try
            {
                List<SendDataV2> list = new List<SendDataV2>();

                switch (GlobalVar.selectedPdirCls)
                {
                    case "10":

                        list.Add(new SendDataV2("USP_PPN10010L10_R10", new DataTable().RowAdd()
                            .DataTableColumnInputData("R_CRUD", "R10")
                            .DataTableColumnInputData("V_ALL_YN", "Y")
                            .DataTableColumnInputData("V_PORD_NO", mPdirNo)
                            .DataTableColumnInputData("V_PORD_SQ", mPdirSq)
                        ));
                        break;

                    case "20":
                        list.Add(new SendDataV2("USP_PPP10010L10_R10", new DataTable().RowAdd()
                            .DataTableColumnInputData("R_CRUD", "R10")
                            .DataTableColumnInputData("V_ALL_YN", "Y")
                            .DataTableColumnInputData("V_PDIR_NO", mPdirNo)
                            .DataTableColumnInputData("V_PDIR_SQ", mPdirSq)
                        ));
                        break;

                    case "30":
                        list.Add(new SendDataV2("USP_PPU10010L10_R10", new DataTable().RowAdd()
                            .DataTableColumnInputData("R_CRUD", "R10")
                            .DataTableColumnInputData("V_EDIR_DT", datEdirDt.EditValue)

                        ));
                        break;

                    default:
                        break;
                }

                ReturnData rtn = ProcCall(list);
                dynamic sendValue = new ExpandoObject();
                if (rtn.success)
                {
                    dt = rtn.data.GetData(0);

                    switch (GlobalVar.selectedPdirCls)
                    {
                        case "10":
                            if (dt.Rows.Count > 0)
                            {
                                spnOutTotalCnt.EditValue = dt.Rows[0]["INP_QTY"].GetDecimalNullToZero();
                                spnOKTotalCnt.EditValue = dt.Rows[0]["INP_QTY"].GetDecimalNullToZero();
                                spnNGTotalCnt.EditValue = dt.Rows[0]["BAD_QTY"].GetDecimalNullToZero();
                                gridEx.SetValue(gridEx.FocusedRowHandle, "INP_QTY", dt.Rows[0]["INP_QTY"].GetDecimalNullToZero());
                                gridEx.SetValue(gridEx.FocusedRowHandle, "J_QTY", dt.Rows[0]["QTY"].GetDecimalNullToZero() - dt.Rows[0]["INP_QTY"].GetDecimalNullToZero());
                                gridEx.SetValue(gridEx.FocusedRowHandle, "BAD_QTY", dt.Rows[0]["BAD_QTY"].GetDecimalNullToZero());
                                spnTemperature.EditValue = 0.00;

                            }
                            else
                            {
                                spnOutTotalCnt.EditValue = 0.00;
                                spnOKTotalCnt.EditValue = 0.00;
                                spnNGTotalCnt.EditValue = 0.00;
                            }
                            break;

                        case "20":
                            if (dt.Rows.Count > 0)
                            {

                                spnOutTotalCnt.EditValue = dt.Rows[0]["S_GOD_QTY"].GetDecimalNullToZero() + dt.Rows[0]["S_BAD_QTY"].GetDecimalNullToZero();
                                spnOKTotalCnt.EditValue = dt.Rows[0]["S_GOD_QTY"].GetDecimalNullToZero();
                                spnNGTotalCnt.EditValue = dt.Rows[0]["S_BAD_QTY"].GetDecimalNullToZero();
                                spnLOSSTotalCnt.EditValue = dt.Rows[0]["S_LOSS_QTY"].GetDecimalNullToZero(); //LOSS
                                spnJwrkQty.EditValue = dt.Rows[0]["JWRK_QTY"];
                                gridEx.SetValue(gridEx.FocusedRowHandle, "S_PRO_QTY", dt.Rows[0]["S_GOD_QTY"].GetDecimalNullToZero() + dt.Rows[0]["S_BAD_QTY"].GetDecimalNullToZero());
                                gridEx.SetValue(gridEx.FocusedRowHandle, "S_GOD_QTY", dt.Rows[0]["S_GOD_QTY"].GetDecimalNullToZero());
                                gridEx.SetValue(gridEx.FocusedRowHandle, "S_BAD_QTY", dt.Rows[0]["S_BAD_QTY"].GetDecimalNullToZero());
                                gridEx.SetValue(gridEx.FocusedRowHandle, "JWRK_QTY", dt.Rows[0]["JWRK_QTY"].GetDecimalNullToZero());
                                gridEx.SetValue(gridEx.FocusedRowHandle, "S_LOSS_QTY", dt.Rows[0]["S_LOSS_QTY"].GetDecimalNullToZero()); //LOSS

                                layoutControlItem20.Text = "양품수량";
                                layoutControlItem24.Text = "불량수량";
                                layoutControlItem29.Text = "LOSS"; //LOSS

                            }
                            else
                            {
                                spnOutTotalCnt.EditValue = 0.00;
                                spnOKTotalCnt.EditValue = 0.00;
                                spnNGTotalCnt.EditValue = 0.00;
                                spnLOSSTotalCnt.EditValue = 0.00; //LOSS
                            }
                            break;

                        default:
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
            finally
            {
                if (req != null) { req.Dispose(); req = null; }
                if (res != null) { res.Dispose(); res = null; }
                CloseWait();
            }



        }

        #region InitControls
        protected override void InitControls()
        {
            base.InitControls();

            //레이블 명칭 설정
            SetFieldNames();

            //txtPdirQty.SetFormat("n0");

            spnOutTotalCnt.SetFormat("n2");
            spnOKTotalCnt.SetFormat("n2");
            spnOKCnt.SetFormat("n2");
            spnNGTotalCnt.SetFormat("n2");
            spnLOSSTotalCnt.SetFormat("n2"); //LOSS

            controls.CallMethod("SetEnable");
            spnOKCnt.SetEnable(true);
            spnNGTotalCnt.SetEnable(false);
            spnLOSSTotalCnt.SetEnable(true); //LOSS
            spnSWeight1.SetEnable(true);    //엽채류
            spnSWeight2.SetEnable(true);    //구근류

            spnUpr.SetEnable(false);
            //spnNGCnt.SetEnable(true);

        }
        #endregion

        #region InitGrid

        protected override void InitGrid()
        {
            base.InitGrid();

            gridEx.Init();
            gridEx.ShowPaging = false;
            gridEx.SetPageSize(100);
            SetUI();
            SetGrid();
            gridEx.MainView.OptionsSelection.MultiSelect = false;
            gridEx.EmptyDataTableBinding(true);
            gridEx.BestFitColumns();

            IsGridLoad = true;
        }

        private void SetGrid()
        {
            gridEx.Columns.Clear();
            IsGridLoad = false;
            if (WorkOrOut == "Work")
            {
                gridEx.AddColumn("CORP_CD", "회사코드");
                gridEx.AddColumn("PROC_CD", "공정코드", false);
                gridEx.AddColumn("PROC_NM", "공정", HorzAlignment.Center);
                gridEx.AddColumn("PDIR_NO", "지시번호");
                gridEx.AddColumn("RORD_CLS", "수주구분");
                gridEx.AddColumn("VEND_NM", "수주업체");
                gridEx.AddColumn("REQ_DT", "납품일자");
                gridEx.AddColumn("ITEM_CD", "제품코드");
                gridEx.AddColumn("ITEM_NM", "제품명");
                gridEx.AddColumn("ITEM_RV", "리비전", false);
                //gridEx.AddColumn("ITEM_SIZE", "규격"); ;
                gridEx.AddColumn("PART_CD", "자재코드", false);
                gridEx.AddColumn("BOM_CD", "BOM코드");
                gridEx.AddColumn("BOM_RV", "BOM리비전");
                gridEx.AddColumn("PDIR_DT", "생산일시", false);
                gridEx.AddColumn("JWRK_QTY", "가용수량", HorzAlignment.Far, FormatType.Numeric, "N2");
                gridEx.AddColumn("PDIR_QTY", "지시수량", HorzAlignment.Far, FormatType.Numeric, "N2");
                gridEx.AddColumn("S_PRO_QTY", "생산수량", HorzAlignment.Far, FormatType.Numeric, "N2");
                gridEx.AddColumn("S_GOD_QTY", "양품수량", HorzAlignment.Far, FormatType.Numeric, "N2");
                gridEx.AddColumn("S_BAD_QTY", "불량수량", HorzAlignment.Far, FormatType.Numeric, "N2");
                gridEx.AddColumn("S_LOSS_QTY", "LOSS", HorzAlignment.Far, FormatType.Numeric, "N2"); //LOSS
                gridEx.AddColumn("WEIGHT", "저울무게", HorzAlignment.Far, FormatType.Numeric, "N2");
                gridEx.AddColumn("EORD_CLS", "오더");
                //gridEx.AddColumn("LINE_CLS_NM", "지시라인");
                gridEx.AddColumn("PDIR_SQ", "순번", HorzAlignment.Center);
                gridEx.AddColumn("PDIR_CLS", "지시구분");
                gridEx.AddColumn("PDIR_CLS_NM", "지시구분명");
                gridEx.AddColumn("PROC_CLS", "지시공정");
                gridEx.AddColumn("PROC_CLS_NM", "지시공정명");
                gridEx.AddColumn("REMK", "비고");
                gridEx.AddColumn("COM_YN", "완료여부");
                gridEx.AddColumn("COM_YN_NM", "완료여부명");
                gridEx.AddColumn("DEL_YN", "삭제여부");
                gridEx.AddColumn("DEL_YN_NM", "삭제여부명");
                gridEx.AddColumn("DATA_REGDT", "등록수정일시", HorzAlignment.Center, FormatType.DateTime, "d");
                gridEx.AddColumn("DATA_REGNT", "등록수정자");
                gridEx.AddColumn("DATA_REGNT_NM", "등록수정자명");

                //SetRepositoryItem
                gridEx.SetRepositoryItemCheckEdit("COM_YN");
                gridEx.SetRepositoryItemCheckEdit("DEL_YN");

                gridEx.SetVisible(false
                    , "CORP_CD"
                    , "PDIR_CLS"
                    , "PROC_CLS"
                    , "REMK"
                    , "COM_YN"
                    , "COM_YN_NM"
                    , "DEL_YN"
                    , "DEL_YN_NM"
                    //, "PDIR_EMP_NO"
                    , "PDIR_CLS_NM"
                    , "PROC_CLS_NM"
                    , "PART_CD"
                    , "BOM_CD"
                    , "BOM_RV"
                    , "DATA_REGDT"
                    , "DATA_REGNT"
                    , "DATA_REGNT_NM"
                    );
            }
            else if (WorkOrOut == "IN")
            {
                gridEx.AddColumn("CORP_NO", "회사코드", false);
                gridEx.AddColumn("PORD_DT", "발주일자", HorzAlignment.Center);
                gridEx.AddColumn("PORD_NO", "발주번호", HorzAlignment.Center);
                gridEx.AddColumn("PORD_VEND_NM", "발주업체");
                gridEx.AddColumn("ITEM_CD", "품목코드");
                gridEx.AddColumn("ITEM_NM", "품목명");
                //gridEx.AddColumn("ITEM_RV", "리비전");
                gridEx.AddColumn("QTY", "지시수량", HorzAlignment.Far, FormatType.Numeric, "N2");
                gridEx.AddColumn("INP_QTY", "입고수량", HorzAlignment.Far, FormatType.Numeric, "N2");
                gridEx.AddColumn("J_QTY", "잔량", HorzAlignment.Far, FormatType.Numeric, "N2");
                gridEx.AddColumn("BAD_QTY", "불량", HorzAlignment.Far, FormatType.Numeric, "N2");
                gridEx.AddColumn("PORD_SQ", "순번", HorzAlignment.Center);
                //gridEx.AddColumn("ITEM_SIZE", "규격");
                gridEx.AddColumn("PSAG_CLS_NM", "사급구분", HorzAlignment.Center);
                gridEx.AddColumn("REMK", "비고");
            }
            else
            { //출하
                gridEx.AddColumn("EDIR_NO", "출고지시번호");
                gridEx.AddColumn("EDIR_SQ", "순번", HorzAlignment.Center);
                gridEx.AddColumn("EDIR_DT", "출고지시일자", false);
                gridEx.AddColumn("ITEM_CD", "품목코드", false);
                gridEx.AddColumn("REQ_DT", "납품일자");
                gridEx.AddColumn("ITEM_NM", "품목명");
                gridEx.AddColumn("ITEM_RV", "품목리비전", false);
                gridEx.AddColumn("REGN_CLS_NM", "지역구분");
                gridEx.AddColumn("REQ_POSI", "납품장소");
                gridEx.AddColumn("RORD_NO", "수주번호", false);
                gridEx.AddColumn("QTY", "지시수량", HorzAlignment.Far, FormatType.Numeric, "n2");
                gridEx.AddColumn("EDIR_CLS", "지시구분", false);
                gridEx.AddColumn("EDIR_CLS_NM", "지시구분", false);
                gridEx.AddColumn("WACD", "창고코드", false);
                gridEx.AddColumn("WACD_NM", "창고", false);
                gridEx.AddColumn("RWACD", "요청창고코드", false);
                gridEx.AddColumn("RWACD_NM", "요청창고", false);

                gridEx.AddColumn("EDIR_ORG_NO", "지시부서코드", false);
                gridEx.AddColumn("EDIR_ORG_NM", "지시부서", false);
                gridEx.AddColumn("EDIR_EMP_NO", "지시담당자", false);
                gridEx.AddColumn("EDIR_EMP_NM", "지시담당자", false);
                gridEx.AddColumn("REGN_CLS", "지역구분", false);
                gridEx.AddColumn("EMET_CLS", "출고방법구분", false);
                gridEx.AddColumn("EMET_CLS_NM", "출고방법", false);


                gridEx.AddColumn("REMK", "비고");
            }
            //}
            //BOM, 작업지시서는 생산에서만 보이도록
            if (GlobalVar.selectedDepart.GetIntNullToZero() == 10)
            {
                btnOperSheet.Hide();
                btnShowBom.Hide();
            }
            else
            {
                btnOperSheet.Show();
                btnShowBom.Show();
            }
            gridEx.BestFitColumns();

            gridEx.RestoreLayoutToRegistryV2();

            IsGridLoad = true;
        }
        #endregion

        #region DataInit

        protected override void DataInit()
        {
            base.DataInit();

            controls.CallMethod("Clear");

            // 상태 복원
            GlobalVar.selectedPdirCls = mPdirCls;
            var btnWoker = btnWorkers.Where(item => item.Tag.GetNullToEmpty() == GlobalVar.selectedPdirCls);
            if (btnWoker.Any())
            {
                btnWoker.Take(1).First().PerformClick();
            }

            ShowWait();

            DataTable dt = new DataTable();
            DataRequest req = null;
            DataResult res = null;
            try
            {
                req = new DataRequest();

                DataTable dtPara2 = new DataTable().RowAdd()
                  .DataTableColumnInputData("R_CRUD", "R10")
                  .DataTableColumnInputData("V_CLS1", "PRINT")
                  .DataTableColumnInputData("V_CLS2", "LABEL")
                  ;


                dynamic sendValue = new ExpandoObject();

                sendValue.Tool_ETCINFO = dtPara2;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    dt = res.GetData(0);

                    if (dt.Rows.Count > 0)
                    {
                        GlobalVar.LabelCommand = res.GetData(0).Rows[0]["VAR1"].ToString();
                    }
                }
                else
                {
                    Message = LogMessage(FuncEx.LogType.ERROR, res.Message);
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
            finally
            {
                if (req != null) { req.Dispose(); req = null; }
                if (res != null) { res.Dispose(); res = null; }
                CloseWait();
            }


            spnOKCnt.EditValue = DefautOKValue;

            spnOutTotalCnt.Refresh();
            spnOKTotalCnt.Refresh();
            spnNGTotalCnt.Refresh();
            spnLOSSTotalCnt.Refresh(); //LOSS
            spnOKCnt.Refresh();

            IsfirstLoad = true;
        }


        /// <summary>
        /// 진행중인 작업정보 삭제
        /// </summary>
        public void WoringClear()
        {
            controls.CallMethod("Clear");
            mPdirCls = "";
            mPdirNo = "";
            mItemCd = "";
            mItemRv = "";
            mPartCd = "";
        }
        #endregion


        /// <summary>
        /// 작업지시 조회 바인딩
        /// </summary>
        /// <param name="param"></param>
        protected override void WorkDataLoad(DataTable param)
        {
            WorkDataLoadBind(param);
        }

        public void WorkDataLoadBind(DataTable param)
        {
            //#if DEBUG
            //            Debug.Write(string.Join(Environment.NewLine, param.Columns.Cast<DataColumn>().Select(col => col.ColumnName).ToArray()));
            //#endif
            gridEx.DataSource = param;
            gridEx.SetPaging();
            gridEx.BestFitColumns();

            gridEx.MainView.ClearSelection();

            if (selectedIndex > -1)
            {
                GridRowSelect(selectedIndex);
                selectedIndex = -1;
            }
        }

        protected override void WorkPDIR(object param)
        {
            PSetUI();
        }

        public void PSetUI()
        {
            SetUI();
        }

        public void SetImageReset()
        {
            thumbnail.Image = null;
            thumbReceive.Image = null;
            thumbShipping.Image = null;
        }

        private void SetUI(bool pdirClsChange = true)
        {
            PDIRCLSChangeInit();
            if (GlobalVar.selectedPdirCls == "20")
            {
                lcContent.GetItemByControl(btnOKAdd).Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                lcContent.GetItemByControl(btnNGAdd).Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                lcContent.GetItemByControl(spnOKCnt).Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
            }


            lcContent.Visible = false;

            if (pdirClsChange)
            {
                SetGrid();
            }


            //이미지 초기화
            SetImageReset();

            if (WorkOrOut == "Work")
            {
                lcGroupCount.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;

                lcGroupWork.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                lcGroupOut.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                lcGroupIn.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                lcGroupOutSearch.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                lcContent.GetItemByControl(spnLOSSTotalCnt).Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                lcContent.GetItemByControl(btnLOSSAdd).Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;

                lcGroupOutList.Text = "작업지시 조회";
                layoutControlItem1.Text = "생산";
                btnOKAdd.Text = "양품";


                lcGroupWork.Height = Convert.ToInt32(this.Height * 0.4);

            }
            else if (WorkOrOut == "IN")
            {
                lcGroupCount.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;

                lcGroupWork.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                lcGroupOut.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                lcGroupIn.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                lcGroupOutSearch.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;

                lupTransCd.SetEnable(true);
                lupInpWacd.SetEnable(true);
                lupInpWacd2.SetEnable(true);
                spnTemperature.SetEnable(true);
                lcGroupOutList.Text = "발주서 조회";
                layoutControlItem1.Text = "입고";
                btnOKAdd.Text = "입고";

                lcGroupIn.Height = Convert.ToInt32(this.Height * 0.4);
            }
            else
            {
                lcGroupCount.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;

                lcGroupWork.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                lcGroupOut.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                lcGroupIn.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                lcGroupOutSearch.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;


                lcGroupOut.Height = Convert.ToInt32(this.Height * 0.4);

                lcGroupOutList.Text = "출고지시 조회";

                datEdirDt.SetEnable(true);
                datEdirDt.EditValue = DateTime.Today.ToString("yyyy-MM-dd");
            }

            //lcGroupOutList.Text = "작업지시 조회";

            lcGroupIn.BestFit();
            lcGroupOut.BestFit();
            lcGroupWork.BestFit();
            lcGroupOutList.BestFit();

            lcContent.Visible = true;
        }

        /// <summary>
        /// 지시구분변경 초기화
        /// </summary>
        private void PDIRCLSChangeInit()
        {

            lcContent.GetItemByControl(spnOutTotalCnt).Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
            lcContent.GetItemByControl(spnOKTotalCnt).Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
            lcContent.GetItemByControl(spnNGTotalCnt).Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
            lcContent.GetItemByControl(spnLOSSTotalCnt).Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.OnlyInCustomization;

            lcContent.GetItemByControl(spnOKCnt).Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
            lcContent.GetItemByControl(btnOKAdd).Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
            lcContent.GetItemByControl(btnNGAdd).Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
            lcContent.GetItemByControl(btnLOSSAdd).Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.OnlyInCustomization;
        }

        /// <summary>
        /// 생산 LOSS 버튼 클릭 이벤트
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnLOSSAdd_Click(object sender, EventArgs e)
        {
            List<DataRow> EmpNoList = new List<DataRow>();
            EmpNoList = GlobalVar.EmpNoList;
            List<Type> listType = new List<Type>();
            List<SendDataV2> list = new List<SendDataV2>();
            bool IsStopped = false;
            bool IsStarted = false;

            if (spnLOSSTotalCnt.EditValue.GetDecimalNullToZero() == 0)
            {
                string message = string.Empty;
                if (WorkOrOut == "IN")
                {
                    message = "LOSS 수량을 입력하여 주십시오.";
                }
                else
                {
                    message = "LOSS 수량을 입력하여 주십시오.";
                }
                ShowErrBox(message, true);
                Message = LogMessage(FuncEx.LogType.NORMAL, message);
                return;
            }
            if (mPdirNo == "")
            {
                ShowErrBox("작업을 먼저 선택하여 주십시오.", true);
                Message = LogMessage(FuncEx.LogType.NORMAL, $"작업을 먼저 선택하여 주십시오.");
                return;
            }
            if (Application.OpenForms.OfType<BaseForm>().Where(item => listType.Contains(item.GetType())).Any())
            {
                return;
            }
            //생산실적(LOSS)
            if (GlobalVar.selectedPdirCls == "20")
            {
                //COM_YN 판별
                IsStopped = GetPdirComState();
                //ST_YN 판별
                IsStarted = GetBtnPdirEndState();

                if (EmpNoList.GetNullToEmpty() == "")
                {
                    ShowErrBox("작업자를 선택하여 주십시오.", true);
                    Message = LogMessage(FuncEx.LogType.NORMAL, $"작업자를 선택하여 주십시오.");
                    return;
                }
                if (IsStopped == true)
                {
                    ShowErrBox("중단 해제 후 LOSS수량을 등록할 수 있습니다.");
                    return;
                }
                if (IsStarted == false)
                {
                    ShowErrBox("작업 시작 후 LOSS수량을 입력할 수 있습니다.");
                    return;
                }

                decimal outTotalCnt = spnLOSSTotalCnt.EditValue.GetDecimalNullToZero();
                decimal personTotCnt = spnLOSSTotalCnt.EditValue.GetDecimalNullToZero() / EmpNoList.Count;
                decimal bPersonTotCnt = personTotCnt + (spnLOSSTotalCnt.EditValue.GetDecimalNullToZero() % EmpNoList.Count);
                string serialNo = GlobalVar.SerialNo.GetNullToEmpty();
                // POP생산실적-LOSS
                list.Add(new SendDataV2("USP_PPP20130L10_A10", new DataTable().RowAdd()
                        .DataTableColumnInputData("R_CRUD", "I10")
                        .DataTableColumnInputData("V_BOM_RV", mBomRv)
                        .DataTableColumnInputData("R_EMP_NO", mWorker)
                        .DataTableColumnInputData("V_PDIR_NO", mPdirNo)
                        .DataTableColumnInputData("V_PDIR_SQ", mPdirSq)
                        .DataTableColumnInputData("V_PROC_CD", GlobalVar.ProcCdSet)
                        .DataTableColumnInputData("V_MOLD_CD", mMDCode)
                        .DataTableColumnInputData("V_EQUI_CD", mEQInfo)
                        .DataTableColumnInputData("V_LOSS_QTY", spnLOSSTotalCnt.EditValue.GetDecimalNullToZero())
                        .DataTableColumnInputData("V_ESERI_NO", serialNo)
                        .DataTableColumnInputData("V_WORK_EMP_NO", EmpNoList[0].ItemArray[0])//실적등록에 작업자 리더를 넣어준다.
                        , "RTN_AQ", "USP_PPP20130L10_A10", "V_PSQ"
                        , "RTN_AQ", "USP_PPP20310L10_A10", "V_PSQ"
                ));

                //작업자실적등록
                for (int i = 0; i < EmpNoList.Count; i++)
                {
                    if (i == 0)
                    {
                        list.Add(new SendDataV2("USP_PPP20310L10_A10", new DataTable().RowAdd()
                          .DataTableColumnInputData("R_CRUD", "I10")
                          .DataTableColumnInputData("V_PDIR_NO", mPdirNo)
                          .DataTableColumnInputData("V_PDIR_SQ", mPdirSq)
                          .DataTableColumnInputData("V_WORK_EMP_NO", EmpNoList[i].ItemArray[0])
                          .DataTableColumnInputData("V_PRO_QTY", 0)
                          .DataTableColumnInputData("V_GOD_QTY", 0)
                          .DataTableColumnInputData("V_BAD_QTY", 0)
                          .DataTableColumnInputData("V_LOSS_QTY", bPersonTotCnt.GetDecimalNullToZero())
                        ));
                    }
                    else
                    {
                        list.Add(new SendDataV2("USP_PPP20310L10_A10", new DataTable().RowAdd()
                          .DataTableColumnInputData("R_CRUD", "I10")
                          .DataTableColumnInputData("V_PDIR_NO", mPdirNo)
                          .DataTableColumnInputData("V_PDIR_SQ", mPdirSq)
                          .DataTableColumnInputData("V_WORK_EMP_NO", EmpNoList[i].ItemArray[0])
                          .DataTableColumnInputData("V_PRO_QTY", 0)
                          .DataTableColumnInputData("V_GOD_QTY", 0)
                          .DataTableColumnInputData("V_BAD_QTY", 0)
                          .DataTableColumnInputData("V_LOSS_QTY", personTotCnt.GetDecimalNullToZero())
                        ));
                    }
                    
                }
                list.Add(new SendDataV2("USP_PPP20130L10_A10", new DataTable().RowAdd()
                        .DataTableColumnInputData("R_CRUD", "I20")
                        .DataTableColumnInputData("V_PDIR_NO", mPdirNo)
                        .DataTableColumnInputData("V_PDIR_SQ", mPdirSq)
                        .DataTableColumnInputData("V_WORK_EMP_NO", EmpNoList[0].ItemArray[0])
                        .DataTableColumnInputData("V_LOSS_QTY", spnLOSSTotalCnt.EditValue.GetDecimalNullToZero())));
                ReturnData rtn = ProcCall(list);

                if (rtn.success)
                {
                    Message = LogMessage(FuncEx.LogType.NORMAL, $"LOSS {spnLOSSTotalCnt.EditValue.GetDecimalNullToZero()}개 정상적으로 등록 되었습니다." + Environment.NewLine);

                    spnOKCnt.EditValue = outTotalCnt;
                    spnOKCnt.EditValue = 0;
                    BindCount();
                }
            }

            RowClick(gridEx.MainView.FocusedRowHandle);

        }

        /// <summary>
        /// 입고, 양품 버튼 클릭 이벤트
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnOKAdd_Click(object sender, EventArgs e)
        {
            List<DataRow> EmpNoList = new List<DataRow>();
            EmpNoList = GlobalVar.EmpNoList;
            List<Type> listType = new List<Type>();
            List<SendDataV2> list = new List<SendDataV2>();
            bool IsStopped = false;
            bool IsStarted = false;

            if (spnOKCnt.EditValue.GetDecimalNullToZero() == 0)
            {
                string message = string.Empty;
                if (WorkOrOut == "IN")
                {
                    message = "입고 수량을 입력하여 주십시오.";
                }
                else
                {
                    message = "양품 수량을 입력하여 주십시오.";
                }
                ShowErrBox(message, true);
                Message = LogMessage(FuncEx.LogType.NORMAL, message);
                return;
            }
            if (mPdirNo == "")
            {
                ShowErrBox("작업을 먼저 선택하여 주십시오.", true);
                Message = LogMessage(FuncEx.LogType.NORMAL, $"작업을 먼저 선택하여 주십시오.");
                return;
            }
            if (spnTemperature.Text == "")
            {
                string message = string.Empty;
                if (WorkOrOut == "IN")
                {
                    message = "온도를 입력하여 주십시오.";
                    ShowErrBox(message, true);
                    Message = LogMessage(FuncEx.LogType.NORMAL, message);
                    return;
                }
            }
            if (Application.OpenForms.OfType<BaseForm>().Where(item => listType.Contains(item.GetType())).Any())
            {
                return;
            }

            //생산실적(양품)
            if (GlobalVar.selectedPdirCls == "20")
            {
                //COM_YN 판별
                IsStopped = GetPdirComState();
                //ST_YN 판별
                IsStarted = GetBtnPdirEndState();

                if (EmpNoList.GetNullToEmpty() == "")
                {
                    ShowErrBox("작업자를 선택하여 주십시오.", true);
                    Message = LogMessage(FuncEx.LogType.NORMAL, $"작업자를 선택하여 주십시오.");
                    return;
                }
                if (IsStopped == true)
                {
                    ShowErrBox("중단 해제 후 양품수량을 등록할 수 있습니다.");
                    return;
                }
                if (IsStarted == false)
                {
                    ShowErrBox("작업 시작 후 양품수량을 입력할 수 있습니다.");
                    return;
                }

                decimal outTotalCnt = spnOKCnt.EditValue.GetDecimalNullToZero();
                decimal personTotCnt = spnOKCnt.EditValue.GetDecimalNullToZero() / EmpNoList.Count;
                decimal bPersonTotCnt = personTotCnt + (spnOKCnt.EditValue.GetDecimalNullToZero() % EmpNoList.Count);
                string serialNo = GlobalVar.SerialNo.GetNullToEmpty();
                // POP생산실적
                list.Add(new SendDataV2("USP_PPP20110L10_A10", new DataTable().RowAdd()
                        .DataTableColumnInputData("R_CRUD", "I10")
                        .DataTableColumnInputData("V_BOM_RV", mBomRv)
                        .DataTableColumnInputData("R_EMP_NO", mWorker)
                        .DataTableColumnInputData("V_PDIR_NO", mPdirNo)
                        .DataTableColumnInputData("V_PDIR_SQ", mPdirSq)
                        .DataTableColumnInputData("V_PROC_CD", GlobalVar.ProcCdSet)
                        .DataTableColumnInputData("V_MOLD_CD", mMDCode)
                        .DataTableColumnInputData("V_EQUI_CD", mEQInfo)
                        .DataTableColumnInputData("V_GOD_QTY", spnOKCnt.EditValue.GetDecimalNullToZero())
                        .DataTableColumnInputData("V_ESERI_NO", serialNo)
                        .DataTableColumnInputData("V_WORK_EMP_NO", EmpNoList[0].ItemArray[0])//실적등록에 작업자 리더를 넣어준다.
                        , "RTN_AQ", "USP_PPP20310L10_A10", "V_PSQ"

                ));

                //작업자실적등록
                for (int i = 0; i < EmpNoList.Count; i++)
                {
                    if (i == 0)
                    {
                        list.Add(new SendDataV2("USP_PPP20310L10_A10", new DataTable().RowAdd()
                          .DataTableColumnInputData("R_CRUD", "I10")
                          .DataTableColumnInputData("V_PDIR_NO", mPdirNo)
                          .DataTableColumnInputData("V_PDIR_SQ", mPdirSq)
                          .DataTableColumnInputData("V_WORK_EMP_NO", EmpNoList[i].ItemArray[0])
                          .DataTableColumnInputData("V_PRO_QTY", 0)
                          .DataTableColumnInputData("V_GOD_QTY", bPersonTotCnt.GetDecimalNullToZero())
                          .DataTableColumnInputData("V_BAD_QTY", 0)
                        ));
                    }
                    else
                    {
                        list.Add(new SendDataV2("USP_PPP20310L10_A10", new DataTable().RowAdd()
                          .DataTableColumnInputData("R_CRUD", "I10")
                          .DataTableColumnInputData("V_PDIR_NO", mPdirNo)
                          .DataTableColumnInputData("V_PDIR_SQ", mPdirSq)
                          .DataTableColumnInputData("V_WORK_EMP_NO", EmpNoList[i].ItemArray[0])
                          .DataTableColumnInputData("V_PRO_QTY", 0)
                          .DataTableColumnInputData("V_GOD_QTY", personTotCnt.GetDecimalNullToZero())
                          .DataTableColumnInputData("V_BAD_QTY", 0)
                        ));
                    }

                }


                ReturnData rtn = ProcCall(list);

                if (rtn.success)
                {
                    Message = LogMessage(FuncEx.LogType.NORMAL, $"양품 {spnOKCnt.EditValue.GetDecimalNullToZero()}개 정상적으로 등록 되었습니다." + Environment.NewLine);

                    spnOKCnt.EditValue = outTotalCnt;
                    spnOKCnt.EditValue = 0;
                    BindCount();
                }
            }
            //입고등록(양품)
            else if (GlobalVar.selectedPdirCls == "10")
            {
                if (EmpNoList.GetNullToEmpty() == "")
                {
                    ShowErrBox("작업자를 선택하여 주십시오.", true);
                    Message = LogMessage(FuncEx.LogType.NORMAL, $"작업자를 선택하여 주십시오.");
                    return;
                }

                list.Add(new SendDataV2("USP_PPN20110L10_A10", new DataTable().RowAdd()
                    .DataTableColumnInputData("R_CRUD", "I10")
                    .DataTableColumnInputData("V_PORD_NO", mPdirNo)
                    .DataTableColumnInputData("V_PORD_SQ", mPdirSq)
                    .DataTableColumnInputData("V_TEMPERATURE", spnTemperature.Text)
                    .DataTableColumnInputData("V_TRANS_CD", lupTransCd.EditValue.GetNullToEmpty())
                    .DataTableColumnInputData("V_INP_WACD", lupInpWacd.EditValue.GetNullToEmpty())
                    .DataTableColumnInputData("V_QTY", spnOKCnt.EditValue.GetDecimalNullToZero())
                    .DataTableColumnInputData("V_UPR", spnUpr.EditValue.GetIntNullToZero())
                    .DataTableColumnInputData("V_WACD2", lupInpWacd2.EditValue.GetNullToEmpty())
                    .DataTableColumnInputData("V_WORK_EMP_NO", EmpNoList[0].ItemArray[0].GetNullToEmpty())
                ));

                ReturnData rtn = ProcCall(list);

                if (rtn.success)
                {
                    Message = LogMessage(FuncEx.LogType.NORMAL, $"양품 {spnOKCnt.EditValue.GetDecimalNullToZero()}개 정상적으로 등록 되었습니다." + Environment.NewLine);

                    //spnOKCnt.EditValue = outTotalCnt;
                    spnOKCnt.EditValue = 0.00;
                    BindCount();
                    PRIRLoad(GlobalVar.selectedPdirCls, mProcCls);

                }
            }

            RowClick(gridEx.MainView.FocusedRowHandle);

        }

        private bool CheckStartYN(string mPdirNo, string mProcCd)
        {
            object data = null;
            data = CodeHelp.FindData(CodeHelpTypeEnum.GetRm3020m_Styn, new List<object> { GlobalVar.CorpCd, mPdirNo, mProcCd });

            if (data != null)
            {
                if (((DataParam)data).GetValue("ST_YN").Equals("Y")) return true;

                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
        }


        /// <summary>
        /// 생산라벨 출력 버튼 클릭
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnLabelPro_Click(object sender, EventArgs e)
        {
            LabelPrint("PP", mPdirNo, mPdirSq, GlobalVar.PubCount);
        }


        /// <summary>
        /// 입고라벨 출력 버튼 클릭
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnLabelOut1_Click(object sender, EventArgs e)
        {
            LabelPrint("PN", mPdirNo, mPdirSq, GlobalVar.PubCount);
        }

        public string LabelPrint(string printType, string no, string sq, int pubCount)
        {
            string message = string.Empty;
            DataTable dt = new DataTable();
            DataRequest req = null;
            DataResult res = null;
            try
            {
                req = new DataRequest();

                if (printType == "PN")
                {
                    #region 입고
                    DataTable dtSave1 = new DataTable().RowAdd()
                            .DataTableColumnInputData("R_CRUD", "R10")
                            .DataTableColumnInputData("V_PORD_NO", no)
                            .DataTableColumnInputData("V_PORD_SQ", sq)
                            .DataTableColumnInputData("V_ALL_YN", "Y")
                    ;

                    dynamic sendValue = new ExpandoObject();
                    sendValue.USP_PPN10010L10_R10 = dtSave1;
                    req.ProcParam.sendValue = sendValue;
                    res = ServerProcRequest(req);

                    if (!res.IsError)
                    {

                        if (res.GetData(0) != null && res.GetData(0).Rows.Count == 1)
                        {
                            res.GetData(0).Columns.Add("JQTY", typeof(int), "IIF(QTY - INP_QTY < 0, 0, QTY - INP_QTY)");
                            Dictionary<string, object> dic = new Dictionary<string, object>();
                            dic = res.GetData(0).Columns
                                .Cast<DataColumn>()
                                .ToDictionary(c => c.ColumnName, c => res.GetData(0).Rows[0][c]);

                            dic.Add("DATE_LABEL", "납품일자");
                            dic.Add("QTY_LABEL", "발주수량");
                            dic.Add("JQTY_LABEL", "미입고수량");
                            dic.Add("IQTY_LABEL", "입고수량");
                            dic.Add("BQTY_LABEL", "불량수량");
                            dic.Add("DATE", dic["PORD_DT"].GetNullToEmpty());
                            dic.Add("IQTY", dic["INP_QTY"].GetIntNullToZero());
                            dic.Add("BQTY", dic["BAD_QTY"].GetIntNullToZero());
                            dic.Add("ITEM_CD_NM", dic["ITEM_NM"].ToString());

                            string command = GetPrintCommand(dic);

                            for (int i = 0; i < pubCount; i++)
                            {
                                LabelPrint(command);
                            }
                        }
                        else
                        {
                            message = Message = LogMessage(FuncEx.LogType.ERROR, "조회된 구매입고 데이터가 없거나 유일하지(2건 이상) 않습니다.");
                        }
                    }
                    else
                    {
                        message = Message = LogMessage(FuncEx.LogType.ERROR, res.Message);
                    }
                    #endregion
                }
                else if (printType == "PP")
                {
                    #region 생산
                    DataTable dtSave1 = new DataTable().RowAdd()
                            .DataTableColumnInputData("R_CRUD", "R10")
                            .DataTableColumnInputData("V_PDIR_NO", no)
                            .DataTableColumnInputData("V_PDIR_SQ", sq)
                            .DataTableColumnInputData("V_ALL_YN", "Y")
                    ;

                    dynamic sendValue = new ExpandoObject();
                    sendValue.USP_PPP10010L10_R10 = dtSave1;
                    req.ProcParam.sendValue = sendValue;
                    res = ServerProcRequest(req);

                    if (!res.IsError)
                    {
                        if (res.GetData(0) != null && res.GetData(0).Rows.Count == 1)
                        {
                            res.GetData(0).Columns.Add("JQTY", typeof(int), "IIF(PDIR_QTY - S_GOD_QTY < 0, 0, PDIR_QTY - S_GOD_QTY)");
                            Dictionary<string, object> dic = new Dictionary<string, object>();
                            dic = res.GetData(0).Columns
                                .Cast<DataColumn>()
                                .ToDictionary(c => c.ColumnName, c => res.GetData(0).Rows[0][c]);

                            dic.Add("DATE_LABEL", "생산일자");
                            dic.Add("QTY_LABEL", "지시수량");
                            dic.Add("JQTY_LABEL", "미생산수량");
                            dic.Add("IQTY_LABEL", "생산수량");
                            dic.Add("BQTY_LABEL", "불량수량");
                            dic.Add("DATE", DateTime.Now.ToString("yyyy-MM-dd"));
                            dic.Add("QTY", dic["PDIR_QTY"].GetNullToEmpty());
                            dic.Add("IQTY", dic["S_GOD_QTY"].GetIntNullToZero());
                            dic.Add("BQTY", dic["S_BAD_QTY"].GetIntNullToZero());
                            dic.Add("ITEM_CD_NM", dic["ITEM_CD"].ToString() + " " + dic["ITEM_NM"].ToString());
                            string command = GetPrintCommand(dic);

                            for (int i = 0; i < pubCount; i++)
                            {
                                LabelPrint(command);
                            }
                        }
                        else
                        {
                            Message = LogMessage(FuncEx.LogType.ERROR, "조회된 생산지시 데이터가 없거나 유일하지(2건 이상) 않습니다.");
                        }
                    }
                    else
                    {
                        Message = LogMessage(FuncEx.LogType.ERROR, res.Message);
                    }
                    #endregion
                }
                if (printType == "IT")
                {
                    #region 품목
                    DataTable dtSave1 = new DataTable().RowAdd()
                            .DataTableColumnInputData("R_CRUD", "R11")
                            .DataTableColumnInputData("V_ITEM_CD", no)
                            .DataTableColumnInputData("V_ITEM_RV", sq)       //sq 변수 재활용 품목일때만 품목 리비전
                        ;

                    dynamic sendValue = new ExpandoObject();
                    sendValue.USP_PD110110L10_R10 = dtSave1;
                    req.ProcParam.sendValue = sendValue;
                    res = ServerProcRequest(req);

                    if (!res.IsError)
                    {
                        if (res.GetData(0) != null && res.GetData(0).Rows.Count == 1)
                        {
                            Dictionary<string, object> dic = new Dictionary<string, object>();
                            dic = res.GetData(0).Columns
                                .Cast<DataColumn>()
                                .ToDictionary(c => c.ColumnName, c => res.GetData(0).Rows[0][c]);

                            dic.Add("DATE_LABEL", "생산일자");
                            dic.Add("QTY_LABEL", "지시수량");
                            dic.Add("JQTY_LABEL", "미생산수량");
                            dic.Add("IQTY_LABEL", "생산수량");
                            dic.Add("BQTY_LABEL", "불량수량");
                            dic.Add("DATE", "");
                            dic.Add("QTY", "");
                            dic.Add("IQTY", "");
                            dic.Add("BQTY", "");
                            dic.Add("JQTY", "");
                            dic.Add("BAD_CLS_NM", "");
                            dic.Add("BARCODE", "IT" + dic["ITEM_CD"].GetNullToEmpty());
                            string command = GetPrintCommand(dic);

                            for (int i = 0; i < pubCount; i++)
                            {
                                LabelPrint(command);
                            }
                        }
                        else
                        {
                            Message = LogMessage(FuncEx.LogType.ERROR, "조회된 품목 데이터가 없거나 유일하지(2건 이상) 않습니다.");
                        }
                    }
                    else
                    {
                        Message = LogMessage(FuncEx.LogType.ERROR, res.Message);
                    }
                    #endregion
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
                message = ex.Message;
            }
            finally
            {
                if (req != null) { req.Dispose(); req = null; }
                if (res != null) { res.Dispose(); res = null; }
            }
            return message;
        }
        //라벨 발행 전용
        public string LabelPrint2(string printType, string no, string sq, int pubCount, string vend)
        {
            string message = string.Empty;
            DataTable dt = new DataTable();
            DataRequest req = null;
            DataResult res = null;
            try
            {
                req = new DataRequest();

                if (printType == "PN")
                {
                    #region 입고
                    DataTable dtSave1 = new DataTable().RowAdd()
                            .DataTableColumnInputData("R_CRUD", "R11")
                            .DataTableColumnInputData("V_LOT_NO", no)
                            .DataTableColumnInputData("V_ITEM_CD", sq)
                            .DataTableColumnInputData("V_PORD_VEND_NO", vend)
                    ;

                    dynamic sendValue = new ExpandoObject();
                    sendValue.USP_POP_LABEL_PRINT = dtSave1;
                    req.ProcParam.sendValue = sendValue;
                    res = ServerProcRequest(req);

                    if (!res.IsError)
                    {

                        if (res.GetData(0) != null && res.GetData(0).Rows.Count == 1)
                        {
                            Dictionary<string, object> dic = new Dictionary<string, object>();
                            dic = res.GetData(0).Columns
                                .Cast<DataColumn>()
                                .ToDictionary(c => c.ColumnName, c => res.GetData(0).Rows[0][c]);

                            dic.Add("BARCODE", dic["LOT_NO"].ToString());

                            string command = GetPrintCommand(dic);

                            for (int i = 0; i < pubCount; i++)
                            {
                                LabelPrint(command);
                            }
                        }
                        else
                        {
                            message = Message = LogMessage(FuncEx.LogType.ERROR, "조회된 구매입고 데이터가 없거나 유일하지(2건 이상) 않습니다.");
                        }
                    }
                    else
                    {
                        message = Message = LogMessage(FuncEx.LogType.ERROR, res.Message);
                    }
                    #endregion
                }
                else if (printType == "PP")
                {
                    #region 생산
                    DataTable dtSave1 = new DataTable().RowAdd()
                            .DataTableColumnInputData("R_CRUD", "R31")
                            .DataTableColumnInputData("V_LOT_NO", no)
                            .DataTableColumnInputData("V_ITEM_CD", sq)
                            .DataTableColumnInputData("V_PORD_VEND_NO", vend)
                    ;

                    dynamic sendValue = new ExpandoObject();
                    sendValue.USP_POP_LABEL_PRINT = dtSave1;
                    req.ProcParam.sendValue = sendValue;
                    res = ServerProcRequest(req);

                    if (!res.IsError)
                    {
                        if (res.GetData(0) != null && res.GetData(0).Rows.Count == 1)
                        {
                            Dictionary<string, object> dic = new Dictionary<string, object>();
                            dic = res.GetData(0).Columns
                                .Cast<DataColumn>()
                                .ToDictionary(c => c.ColumnName, c => res.GetData(0).Rows[0][c]);

                            dic.Add("BARCODE", dic["LOT_NO"].ToString());

                            string command = GetPrintCommand(dic);

                            for (int i = 0; i < pubCount; i++)
                            {
                                LabelPrint(command);
                            }
                        }
                        else
                        {
                            Message = LogMessage(FuncEx.LogType.ERROR, "조회된 생산로트 데이터가 없거나 유일하지(2건 이상) 않습니다.");
                        }
                    }
                    else
                    {
                        Message = LogMessage(FuncEx.LogType.ERROR, res.Message);
                    }
                    #endregion
                }
                if (printType == "PO")
                {
                    #region 입고
                    DataTable dtSave1 = new DataTable().RowAdd()
                            .DataTableColumnInputData("R_CRUD", "R81")
                            .DataTableColumnInputData("V_LOT_NO", no)
                            .DataTableColumnInputData("V_ITEM_CD", sq)
                            .DataTableColumnInputData("V_PORD_VEND_NO", vend)
                    ;

                    dynamic sendValue = new ExpandoObject();
                    sendValue.USP_POP_LABEL_PRINT = dtSave1;
                    req.ProcParam.sendValue = sendValue;
                    res = ServerProcRequest(req);

                    if (!res.IsError)
                    {

                        if (res.GetData(0) != null && res.GetData(0).Rows.Count == 1)
                        {
                            Dictionary<string, object> dic = new Dictionary<string, object>();
                            dic = res.GetData(0).Columns
                                .Cast<DataColumn>()
                                .ToDictionary(c => c.ColumnName, c => res.GetData(0).Rows[0][c]);

                            dic.Add("BARCODE", dic["LOT_NO"].ToString());

                            string command = GetPrintCommand(dic);

                            for (int i = 0; i < pubCount; i++)
                            {
                                LabelPrint(command);
                            }
                        }
                        else
                        {
                            message = Message = LogMessage(FuncEx.LogType.ERROR, "조회된 구매입고 데이터가 없거나 유일하지(2건 이상) 않습니다.");
                        }
                    }
                    else
                    {
                        message = Message = LogMessage(FuncEx.LogType.ERROR, res.Message);
                    }
                    #endregion
                }
                if (printType == "IT")
                {
                    #region 품목
                    DataTable dtSave1 = new DataTable().RowAdd()
                            .DataTableColumnInputData("R_CRUD", "R11")
                            .DataTableColumnInputData("V_ITEM_CD", no)
                            .DataTableColumnInputData("V_ITEM_RV", sq)       //sq 변수 재활용 품목일때만 품목 리비전
                        ;

                    dynamic sendValue = new ExpandoObject();
                    sendValue.USP_PD110110L10_R10 = dtSave1;
                    req.ProcParam.sendValue = sendValue;
                    res = ServerProcRequest(req);

                    if (!res.IsError)
                    {
                        if (res.GetData(0) != null && res.GetData(0).Rows.Count == 1)
                        {
                            Dictionary<string, object> dic = new Dictionary<string, object>();
                            dic = res.GetData(0).Columns
                                .Cast<DataColumn>()
                                .ToDictionary(c => c.ColumnName, c => res.GetData(0).Rows[0][c]);

                            dic.Add("DATE_LABEL", "생산일자");
                            dic.Add("QTY_LABEL", "지시수량");
                            dic.Add("JQTY_LABEL", "미생산수량");
                            dic.Add("IQTY_LABEL", "생산수량");
                            dic.Add("BQTY_LABEL", "불량수량");
                            dic.Add("DATE", "");
                            dic.Add("QTY", "");
                            dic.Add("IQTY", "");
                            dic.Add("BQTY", "");
                            dic.Add("JQTY", "");
                            dic.Add("BAD_CLS_NM", "");
                            dic.Add("BARCODE", "IT" + dic["ITEM_CD"].GetNullToEmpty());
                            string command = GetPrintCommand(dic);

                            for (int i = 0; i < pubCount; i++)
                            {
                                LabelPrint(command);
                            }
                        }
                        else
                        {
                            Message = LogMessage(FuncEx.LogType.ERROR, "조회된 품목 데이터가 없거나 유일하지(2건 이상) 않습니다.");
                        }
                    }
                    else
                    {
                        Message = LogMessage(FuncEx.LogType.ERROR, res.Message);
                    }
                    #endregion
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
                message = ex.Message;
            }
            finally
            {
                if (req != null) { req.Dispose(); req = null; }
                if (res != null) { res.Dispose(); res = null; }
            }
            return message;
        }

        public string LabelPrint3(string printType, DataParam param, int pubCount)
        {
            string message = string.Empty;
            DataTable dt = new DataTable();
            try
            {
                if (param.Count > 0)
                {
                    param.Add("BARCODE", param["LOT_NO"].ToString());

                    string command = SetPrintCommand(param, printType);

                    for (int i = 0; i < pubCount; i++)
                    {
                        LabelPrint(command);
                    }
                }
                else
                {
                    message = Message = LogMessage(FuncEx.LogType.ERROR, "조회된 구매입고 데이터가 없거나 유일하지(2건 이상) 않습니다.");
                }
            }

            catch (Exception ex)
            {
                message = Message = LogMessage(FuncEx.LogType.ERROR, ex.ToString());
            }
            return message;
        }

        public string SetPrintCommand(Dictionary<string, object> dic, string printType)
        {
            DataTable dt = new DataTable();
            DataRequest req = null;
            DataResult res = null;

            string sendBarcode = string.Empty;

            try
            {
                req = new DataRequest();

                DataTable dtPara2 = new DataTable().RowAdd()
                  .DataTableColumnInputData("R_CRUD", "R10")
                  .DataTableColumnInputData("V_CLS1", "PRINT")
                  .DataTableColumnInputData("V_CLS2", printType);

                dynamic sendValue = new ExpandoObject();

                sendValue.Tool_ETCINFO = dtPara2;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    dt = res.GetData(0);

                    if (dt.Rows.Count > 0)
                    {
                        sendBarcode = res.GetData(0).Rows[0]["VAR1"].ToString();

                        foreach (var item in dic)
                        {
                            if (item.Value.GetType() == typeof(int) || item.Value.GetType() == typeof(Decimal))
                            {
                                sendBarcode = sendBarcode.Replace("[" + item.Key + "]", item.Value.GetDecimalNullToZero().ToString("n2"));
                            }
                            else
                            {
                                sendBarcode = sendBarcode.Replace("[" + item.Key + "]", item.Value.GetNullToEmpty());
                            }

                        }

                        string barcode = string.Empty;
                        if (dic.ContainsKey("BARCODE"))
                        {
                            barcode = dic["BARCODE"].GetNullToEmpty();
                        }
                        Message = LogMessage(FuncEx.LogType.NORMAL, $"{barcode} {Environment.NewLine}바코드 출력.");

                        return sendBarcode;
                    }
                }
                else
                {
                    Message = LogMessage(FuncEx.LogType.ERROR, res.Message);
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
            finally
            {
                if (req != null) { req.Dispose(); req = null; }
                if (res != null) { res.Dispose(); res = null; }
                CloseWait();
            }

            return sendBarcode;
        }
        public string GetPrintCommand(Dictionary<string, object> dic)
        {
            string sendBarcode = GlobalVar.LabelCommand;

            foreach (var item in dic)
            {
                if (item.Value.GetType() == typeof(int) || item.Value.GetType() == typeof(Decimal))
                {
                    sendBarcode = sendBarcode.Replace("[" + item.Key + "]", item.Value.GetIntNullToZero().ToString("n0"));
                }
                else
                {
                    sendBarcode = sendBarcode.Replace("[" + item.Key + "]", item.Value.GetNullToEmpty());
                }

            }

            string barcode = string.Empty;
            if (dic.ContainsKey("BARCODE"))
            {
                barcode = dic["BARCODE"].GetNullToEmpty();
            }
            Message = LogMessage(FuncEx.LogType.NORMAL, $"{barcode} {Environment.NewLine}바코드 출력.");

            return sendBarcode;
        }

        private void LabelPrint(string command)
        {
            Thread.Sleep(500);
            PortWrite(portPrint, command);// 라벨출력
        }

        public void Port1Rcv(string data)
        {
            ScanData(data);
        }

        /// <summary>
        /// 조립 시리얼 스캔시 생산 실적 등록
        /// </summary>
        /// <param name="data"></param>
        private void ScanData(string data)
        {
            if (Application.OpenForms.OfType<ConfigForm>().Any())
            {
                return;
            }

            try
            {
                List<Type> listType = new List<Type>();
                listType.Add(typeof(LabelPubForm));

                if (Application.OpenForms.OfType<BaseForm>().Where(item => listType.Contains(item.GetType())).Any())
                {
                    return;
                }

                if (GlobalVar.selectedPdirCls == "10")
                {
                    BarcodeInfo info = new BarcodeInfo(data);

                    if (info.PreFix == "PN")
                    {
                        var rows = gridEx.DataTable.AsEnumerable()
                            .Select((r, i) => new { Row = r, Index = i })
                            .Where(row => row.Row["PORD_NO"].GetNullToEmpty() == info.AIOB_NO &&
                                          row.Row["PORD_SQ"].GetIntNullToZero() == info.AIOB_SQ);

                        if (rows.Any())
                        {
                            int rowhandle = gridEx.MainView.GetRowHandle(rows.First().Index);

                            Action act = () =>
                            {
                                gridEx.MainView.SelectRow(rowhandle);
                                gridEx.MainView.FocusedRowHandle = rowhandle;
                                RowClick(rowhandle);
                            };
                            this.SafeInvoke(act, true);
                        }
                        else
                        {
                            Message = LogMessage(FuncEx.LogType.ERROR, $"스캔된 구매발주서가 존재 하지 않습니다." + Environment.NewLine + $"스캔바코드 {data}");
                        }

                    }
                    else
                    {
                        Message = LogMessage(FuncEx.LogType.ERROR, $"발주서 바코드가 아닙니다." + Environment.NewLine + $"스캔바코드 {data}");
                    }

                }
                else if (GlobalVar.selectedPdirCls == "20")
                {
                    BarcodeInfo info = new BarcodeInfo(data);

                    if (info.PreFix == "PP")
                    {
                        var rows = gridEx.DataTable.AsEnumerable()
                            .Select((r, i) => new { Row = r, Index = i })
                            .Where(row => row.Row["PDIR_NO"].GetNullToEmpty() == info.AIOB_NO);

                        if (rows.Any())
                        {
                            int rowhandle = gridEx.MainView.GetRowHandle(rows.First().Index);

                            Action act = () =>
                            {
                                gridEx.MainView.SelectRow(rowhandle);
                                gridEx.MainView.FocusedRowHandle = rowhandle;
                                RowClick(rowhandle);
                            };
                            this.SafeInvoke(act, true);
                        }
                        else
                        {
                            Message = LogMessage(FuncEx.LogType.ERROR, $"스캔된 작업지시서가 존재 하지 않습니다." + Environment.NewLine + $"스캔바코드 {data}");
                        }

                    }
                    else if (info.PreFix == "PN")
                    {
                        GlobalVar.SerialNo = data;
                        Title2 = GlobalVar.SerialNo.GetNullToEmpty();
                    }
                    else if (info.PreFix == "PM")
                    {
                        btnNGAdd.PerformClick();
                    }
                    else
                    {
                        Message = LogMessage(FuncEx.LogType.ERROR, $"작업지시서 바코드가 아닙니다." + Environment.NewLine + $"스캔바코드 {data}");
                    }
                }
                else
                {
                    //if (mPdirCls == "10")
                    //{
                    //    #region 

                    //    List<Type> listType = new List<Type>();
                    //    listType.Add(typeof(PrdtTrans1050Form));

                    //    if (Application.OpenForms.OfType<BaseForm>().Where(item => listType.Contains(item.GetType())).Any())
                    //    {
                    //        return;
                    //    }


                    //    if (mPdirNo == "")
                    //    {
                    //        ShowErrBox("작업을 먼저 선택하여 주십시오.", true);
                    //        return;
                    //    }

                    //    List<SendDataV2> list = new List<SendDataV2>();

                    //    #endregion

                    //    ReturnData rtn = ProcCall(list);

                    //    if (rtn.success)
                    //    {
                    //        Message = LogMessage(FuncEx.LogType.NORMAL, $"양품 {1}개 정상적으로 등록 되었습니다." + Environment.NewLine + $"시리얼번호 {data}");

                    //        spnOKCnt.EditValue = DefautOKValue;

                    //        BindCount();
                    //    }
                    //}
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }

        }

        public void Port2Rcv(string data)
        {
            ScanData(data);
        }

        public void Port3Rcv(string data)
        {

        }

        //선택된 작업지시의 대표품목 이미지 가져오기 2020-11-26 NDH
        private DataRow SelectImg(string dt, string dr, int imgTypeCode) //이미지 타입 여러가지임(30 :제품이미지, 40:입고이미지, 50,출고이미지)
        {
            DataRequest req = null;
            DataResult res = null;

            try
            {
                req = new DataRequest();

                DataParam data = new DataParam();
                DataRow dataimg = null;

                data.Add("CORP_CD", GlobalVar.CorpCd);
                data.Add("R_CRUD", "R10");
                data.Add("ITEM_CD", dt);
                data.Add("ITEM_RV", dr);

                DataTable dtParams = (data as DataParam).GetDictionaryToDataTable().SetParaRename();

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PD110110E10_A10 = dtParams;

                req.ProcParam.sendValue = sendValue;

                res = ServerProcRequest(req);
                DataTable dtImage = res.GetData(1);
                dtImage.Columns.Add("IMG_DAT", typeof(Image));

                foreach (DataRow row in dtImage.Rows)
                {
                    //이미지구분이 대표이미지(30)인 것만 IMG_DAT에 StringToImage
                    if (row["IMG_CLS"].GetNullToZero() == imgTypeCode) 
                    {
                        row["IMG_DAT"] = FuncEx.StringToImage(row["IMG_BIN"].GetNullToEmpty());
                        dataimg = row;
                    }
                }
                return dataimg;
            }

            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
            return null;
        }
        

        private void datEdirDt_EditValueChanged(object sender, EventArgs e)
        {
            if (datEdirDt.EditValue != null)
            {
                List<SendDataV2> list = new List<SendDataV2>();

                list.Add(new SendDataV2("USP_PPU10010L10_R10", new DataTable().RowAdd()
                    .DataTableColumnInputData("R_CRUD", "R10")
                    .DataTableColumnInputData("V_EDIR_DT", datEdirDt.EditValueChar10Dash.ToString())
                    ));

                ReturnData rtn = ProcCall(list);

                if (rtn.success)
                {
                    if (rtn.data.GetData(0).Rows.Count == 0)
                    {
                        txtEdirNo.EditValue = "";
                        dteEdirDt.EditValue = "";
                        txtEdirOrgNm.EditValue = "";
                        txtEdirEmpNm.EditValue = "";
                        txtEdirClsNm.EditValue = "";
                        spnTotQty.EditValue = 0;
                        txtRwacdNm.EditValue = "";
                        txtOItemNm.EditValue = "";
                        txtRegnClsNm.EditValue = "";
                        txtEdirVendNm.EditValue = "";
                        txtTrnsEmpNm.EditValue = "";
                        txtReqPosi.EditValue = "";
                        memORemk.EditValue = "";
                    }
                    ReceiveData("WorkDataLoad", rtn.data.GetData(0), DataCallback, null);
                }
            }
        }
    }
}
