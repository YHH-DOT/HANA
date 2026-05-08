#region DocumentInfomation
/*
 * File			: ES110130L10.cs
 * Created		: 2018.12.24
 * Last Updated : 2018.12.24
 * Author		: Yoo ByoungNam
 * Description  : 품목 통합집계표
 * Version		: 1.0.0.0
 * 
 * 
 * 
 * TAP3,4 (작업자별, 공정별) 코드 주석처리, 디자인에서는 삭제함(커스터마이징으로 고객이 볼 수 없기위함)
 
 * Environment  : MS Visual Studio 2017
 * Revisions    :
 * ----------------------------------------------------------------------
 * Updated by     Date     Release     Description
 * ----------------------------------------------------------------------
 */
#endregion


using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Dynamic;

using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraEditors;
using DevExpress.Utils;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraTreeList.Nodes;
using DevExpress.XtraTreeList;

using GMINMES.View.Bases;
using GMINMES.Util.Handler;
using GMINMES.View.TreeControls;
using GMINMES.Models;
using GMINMES.View.Enums;
using GMINMES.View.Helper;
using GMINMES.Win.Utils;
using GMINMES.View.Functions;
using GMINMES.Util;
using DevExpress.XtraGrid.Columns;
using GMINMES.View.Controls;
using DevExpress.XtraGrid.Views.Grid;
using GMINMES.View.Handler;
using GMINMES.View;
using GMINMES.View.UserControls;  
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraCharts;

namespace GMINMES.View.ES
{
    public partial class ES110130L10 : BaseForm
    {
        Dictionary<string, string> mDomainDetail = new Dictionary<string, string>();
        #region Member
        Control[] controls = null;

        Series totalSeries = null;
        Series selectedSeries = null;

        #endregion

        #region Constructor
        public ES110130L10()
        {
            InitializeComponent();

            controls = lc.GetAllControls(isRecursive: true).Where(con => con.GetType() != typeof(LayoutControlEx)).ToArray();
            lcTab.SelectedTabPageIndex = 0;

            // 전일잔액 색상표시
            gridM10.MainView.CustomDrawCell += (object sender, DevExpress.XtraGrid.Views.Base.RowCellCustomDrawEventArgs e) =>
            {
                if (this.gridM10.GetValue(e.RowHandle, "ITEM_NM").GetNullToEmpty() == "일계")
                {
                    e.Appearance.ForeColor = Color.Red;
                    e.Appearance.BackColor = Color.Yellow;
                }
                if (this.gridM10.GetValue(e.RowHandle, "EIOB_DT").GetNullToEmpty() == "합계")
                {
                    e.Appearance.ForeColor = Color.Red;
                    e.Appearance.BackColor = Color.YellowGreen;
                }
            };
            // 전일잔액 색상표시
            gridM20.MainView.CustomDrawCell += (object sender, DevExpress.XtraGrid.Views.Base.RowCellCustomDrawEventArgs e) =>
            {
                if (this.gridM20.GetValue(e.RowHandle, "EIOB_DT").GetNullToEmpty() == "합계")
                {
                    e.Appearance.ForeColor = Color.Red;
                    e.Appearance.BackColor = Color.Yellow;
                }
            };
            // 전일잔액 색상표시
            //gridM30.MainView.CustomDrawCell += (object sender, DevExpress.XtraGrid.Views.Base.RowCellCustomDrawEventArgs e) =>
            //{
            //    if (this.gridM30.GetValue(e.RowHandle, "ITEM_NM").GetNullToEmpty() == "일계")
            //    {
            //        e.Appearance.ForeColor = Color.Red;
            //        e.Appearance.BackColor = Color.Yellow;
            //    }
            //    if (this.gridM30.GetValue(e.RowHandle, "EIOB_DT").GetNullToEmpty() == "합계")
            //    {
            //        e.Appearance.ForeColor = Color.Red;
            //        e.Appearance.BackColor = Color.YellowGreen;
            //    }
            //};

            gridM10.RowClick += GridM10_RowClick;
        }
        #endregion

        #region InitButtons
        protected override void InitButtons()
        {
            //가용버튼 설정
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
                New = false,
                Export = true,
                Print = true,
                Preview = true
            });
        }
        #endregion

        #region InitControls
        protected override void InitControls()
        {
            try
            {
                //레이블 명칭 설정
                SetFieldNames();

                // Tab10
                //품목구분
                lupItemmClst10.SetDefault();
                lupItemmClst10.SetNullText("ALL");
                lupItemmClst10.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1010", GlobalVar.CorpCd);
                if (lupItemmClst10.RowCount > 0) lupItemmClst10.SelectedIndex = 0;
                //수불업체
                txtEiobVendNot10.SetInit(CodeHelpTypeEnum.GetCd1600mv2, new List<object> { GlobalVar.CorpCd, txtEiobVendNot10.CodeName });

                // Tab20
                //품목구분
                lupItemmClst20.SetDefault();
                lupItemmClst20.SetNullText("ALL");
                lupItemmClst20.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1010", GlobalVar.CorpCd);
                if (lupItemmClst20.RowCount > 0) lupItemmClst20.SelectedIndex = 0;
                //수불업체
                txtEiobVendNot20.SetInit(CodeHelpTypeEnum.GetCd1600mv2, new List<object> { GlobalVar.CorpCd, txtEiobVendNot20.CodeName });

                // Tab30
                // Tab40
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion

        #region InitGrid
        protected override void InitGrid()
        {
            // Tab10
            // 일계표
            gridM10.Init();
            gridM10.ShowFooter = true;

            gridM10.AddColumn("VEND_NO", "수불업체코드", false);
            gridM10.AddColumn("VEND_NM", "고객명");
            gridM10.AddColumn("A01", "01월수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM10.AddColumn("B01", "01월금액", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM10.AddColumn("A02", "02월수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM10.AddColumn("B02", "02월금액", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM10.AddColumn("A03", "03월수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM10.AddColumn("B03", "03월금액", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM10.AddColumn("A04", "04월수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM10.AddColumn("B04", "04월금액", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM10.AddColumn("A05", "05월수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM10.AddColumn("B05", "05월금액", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM10.AddColumn("A06", "06월수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM10.AddColumn("B06", "06월금액", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM10.AddColumn("A07", "07월수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM10.AddColumn("B07", "07월금액", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM10.AddColumn("A08", "08월수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM10.AddColumn("B08", "08월금액", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM10.AddColumn("A09", "09월수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM10.AddColumn("B09", "09월금액", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM10.AddColumn("A10", "10월수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM10.AddColumn("B10", "10월금액", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM10.AddColumn("A11", "11월수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM10.AddColumn("B11", "11월금액", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM10.AddColumn("A12", "12월수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM10.AddColumn("B12", "12월금액", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM10.AddColumn("A13", "합계수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM10.AddColumn("B13", "합계금액", HorzAlignment.Far, FormatType.Numeric, "n0");

            gridM10.Columns["VEND_NM"].Fixed = FixedStyle.Left;

            gridM10.EmptyDataTableBinding();
            gridM10.BestFitColumns();

            gridM10.SetWidth("A01", 80);
            gridM10.SetWidth("B01", 120);
            gridM10.SetWidth("A02", 80);
            gridM10.SetWidth("B02", 120);
            gridM10.SetWidth("A03", 80);
            gridM10.SetWidth("B03", 120);
            gridM10.SetWidth("A04", 80);
            gridM10.SetWidth("B04", 120);
            gridM10.SetWidth("A05", 80);
            gridM10.SetWidth("B05", 120);
            gridM10.SetWidth("A06", 80);
            gridM10.SetWidth("B06", 120);
            gridM10.SetWidth("A07", 80);
            gridM10.SetWidth("B07", 120);
            gridM10.SetWidth("A08", 80);
            gridM10.SetWidth("B08", 120);
            gridM10.SetWidth("A09", 80);
            gridM10.SetWidth("B09", 120);
            gridM10.SetWidth("A10", 80);
            gridM10.SetWidth("B10", 120);
            gridM10.SetWidth("A11", 80);
            gridM10.SetWidth("B11", 120);
            gridM10.SetWidth("A12", 80);
            gridM10.SetWidth("B12", 120);
            gridM10.SetWidth("A13", 100);
            gridM10.SetWidth("B13", 140);

            // Tab20
            // 품목별집계
            gridM20.Init();
            gridM20.ShowFooter = true;
            gridM20.AddColumn("ITEM_CD", "품목코드", false);
            gridM20.AddColumn("ITEM_NM", "품목명");
            //gridM20.AddColumn("ITEM_RV", "리비전",false);
            gridM20.AddColumn("A01", "01월수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM20.AddColumn("B01", "01월금액", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM20.AddColumn("A02", "02월수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM20.AddColumn("B02", "02월금액", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM20.AddColumn("A03", "03월수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM20.AddColumn("B03", "03월금액", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM20.AddColumn("A04", "04월수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM20.AddColumn("B04", "04월금액", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM20.AddColumn("A05", "05월수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM20.AddColumn("B05", "05월금액", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM20.AddColumn("A06", "06월수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM20.AddColumn("B06", "06월금액", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM20.AddColumn("A07", "07월수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM20.AddColumn("B07", "07월금액", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM20.AddColumn("A08", "08월수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM20.AddColumn("B08", "08월금액", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM20.AddColumn("A09", "09월수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM20.AddColumn("B09", "09월금액", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM20.AddColumn("A10", "10월수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM20.AddColumn("B10", "10월금액", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM20.AddColumn("A11", "11월수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM20.AddColumn("B11", "11월금액", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM20.AddColumn("A12", "12월수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM20.AddColumn("B12", "12월금액", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM20.AddColumn("A13", "합계수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM20.AddColumn("B13", "합계금액", HorzAlignment.Far, FormatType.Numeric, "n0");

            gridM20.Columns["ITEM_NM"].Fixed = FixedStyle.Left;
            //gridM20.Columns["ITEM_RV"].Fixed = FixedStyle.Left;

            gridM20.EmptyDataTableBinding();
            gridM20.BestFitColumns();

            gridM20.SetWidth("A01", 80);
            gridM20.SetWidth("B01", 120);
            gridM20.SetWidth("A02", 80);
            gridM20.SetWidth("B02", 120);
            gridM20.SetWidth("A03", 80);
            gridM20.SetWidth("B03", 120);
            gridM20.SetWidth("A04", 80);
            gridM20.SetWidth("B04", 120);
            gridM20.SetWidth("A05", 80);
            gridM20.SetWidth("B05", 120);
            gridM20.SetWidth("A06", 80);
            gridM20.SetWidth("B06", 120);
            gridM20.SetWidth("A07", 80);
            gridM20.SetWidth("B07", 120);
            gridM20.SetWidth("A08", 80);
            gridM20.SetWidth("B08", 120);
            gridM20.SetWidth("A09", 80);
            gridM20.SetWidth("B09", 120);
            gridM20.SetWidth("A10", 80);
            gridM20.SetWidth("B10", 120);
            gridM20.SetWidth("A11", 80);
            gridM20.SetWidth("B11", 120);
            gridM20.SetWidth("A12", 80);
            gridM20.SetWidth("B12", 120);
            gridM20.SetWidth("A13", 100);
            gridM20.SetWidth("B13", 140);

            // Tab30
            // 작업자별집계
            //gridM30.Init();
            //gridM30.ShowFooter = false;
            //gridM30.AddColumn("EMP_NO", "사원번호", false);
            //gridM30.AddColumn("EMP_NM", "성명");
            //gridM30.AddColumn("ITEM_CD", "품목코드", HorzAlignment.Near);
            //gridM30.AddColumn("ITEM_NM", "품명", HorzAlignment.Near);
            //gridM30.AddColumn("ITEM_RV", "리비전", false);
            //gridM30.AddColumn("A01", "01월수량", HorzAlignment.Far, FormatType.Numeric, "n2");
            //gridM30.AddColumn("A02", "02월수량", HorzAlignment.Far, FormatType.Numeric, "n2");
            //gridM30.AddColumn("A03", "03월수량", HorzAlignment.Far, FormatType.Numeric, "n2");
            //gridM30.AddColumn("A04", "04월수량", HorzAlignment.Far, FormatType.Numeric, "n2");
            //gridM30.AddColumn("A05", "05월수량", HorzAlignment.Far, FormatType.Numeric, "n2");
            //gridM30.AddColumn("A06", "06월수량", HorzAlignment.Far, FormatType.Numeric, "n2");
            //gridM30.AddColumn("A07", "07월수량", HorzAlignment.Far, FormatType.Numeric, "n2");
            //gridM30.AddColumn("A08", "08월수량", HorzAlignment.Far, FormatType.Numeric, "n2");
            //gridM30.AddColumn("A09", "09월수량", HorzAlignment.Far, FormatType.Numeric, "n2");
            //gridM30.AddColumn("A10", "10월수량", HorzAlignment.Far, FormatType.Numeric, "n2");
            //gridM30.AddColumn("A11", "11월수량", HorzAlignment.Far, FormatType.Numeric, "n2");
            //gridM30.AddColumn("A12", "12월수량", HorzAlignment.Far, FormatType.Numeric, "n2");
            //gridM30.AddColumn("A13", "합계수량", HorzAlignment.Far, FormatType.Numeric, "n2");

            //gridM30.Columns["EMP_NO"].Fixed = FixedStyle.Left;

            //gridM30.EmptyDataTableBinding();
            //gridM30.BestFitColumns();

            //gridM30.SetWidth("A01", 80);
            //gridM30.SetWidth("A02", 80);
            //gridM30.SetWidth("A03", 80);
            //gridM30.SetWidth("A04", 80);
            //gridM30.SetWidth("A05", 80);
            //gridM30.SetWidth("A06", 80);
            //gridM30.SetWidth("A07", 80);
            //gridM30.SetWidth("A08", 80);
            //gridM30.SetWidth("A09", 80);
            //gridM30.SetWidth("A10", 80);
            //gridM30.SetWidth("A11", 80);
            //gridM30.SetWidth("A12", 80);
            //gridM30.SetWidth("A13", 100);

            // Tab40
            // 작업자별공정별집계
            //gridM40.Init();
            //gridM40.ShowFooter = true;
            //gridM40.AddColumn("EMP_NO", "사원번호", false);
            //gridM40.AddColumn("EMP_NM", "성명");

            //gridM40.AddColumn("PM0000", "공정없음", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridM40.AddColumn("PM1100", "절단Ⅰ  ", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridM40.AddColumn("PM1110", "절단Ⅱ  ", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridM40.AddColumn("PM1120", "중절Ⅰ  ", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridM40.AddColumn("PM1130", "중절Ⅱ  ", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridM40.AddColumn("PM1140", "중절Ⅲ  ", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridM40.AddColumn("PM1150", "프절    ", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridM40.AddColumn("PM1160", "절단명일", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridM40.AddColumn("PM1165", "절단서울", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridM40.AddColumn("PM1210", "홀밀링  ", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridM40.AddColumn("PM1220", "홀선반  ", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridM40.AddColumn("PM1230", "홀프라  ", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridM40.AddColumn("PM1310", "코팅    ", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridM40.AddColumn("PM1320", "방청    ", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridM40.AddColumn("PM1410", "코따기  ", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridM40.AddColumn("PM1510", "세척    ", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridM40.AddColumn("PM2000", "표면가  ", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridM40.AddColumn("PM2110", "사상샌  ", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridM40.AddColumn("PM2120", "사상그  ", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridM40.AddColumn("PM2210", "면취바Ⅰ", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridM40.AddColumn("PM2211", "면취바Ⅱ", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridM40.AddColumn("PM2220", "면취베벨", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridM40.AddColumn("PM2221", "면취베A ", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridM40.AddColumn("PM2222", "면취베B ", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridM40.AddColumn("PM2230", "면취양면", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridM40.AddColumn("PM2240", "면취선반", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridM40.AddColumn("PM2250", "면취밀링", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridM40.AddColumn("PM2260", "면취프레", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridM40.AddColumn("PM3000", "성형가공", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridM40.AddColumn("PM3110", "EB성형  ", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridM40.AddColumn("PM3111", "EB성형1 ", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridM40.AddColumn("PM3112", "EB성형2 ", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridM40.AddColumn("PM3113", "EB성형3 ", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridM40.AddColumn("PM3114", "EB성형4 ", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridM40.AddColumn("PM3115", "EB성형5 ", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridM40.AddColumn("PM3116", "EB성형6 ", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridM40.AddColumn("PM3210", "RD성형  ", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridM40.AddColumn("PM3211", "RD성형1 ", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridM40.AddColumn("PM3212", "RD성형2 ", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridM40.AddColumn("PM3213", "RD성형3 ", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridM40.AddColumn("PM3310", "CAP 성형", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridM40.AddColumn("PM3400", "TEE 성형", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridM40.AddColumn("PM3410", "HT  성형", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridM40.AddColumn("PM3420", "LIKERTEE", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridM40.AddColumn("PM3430", "CROSSTEE", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridM40.AddColumn("PM3440", "CROSS LT", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridM40.AddColumn("PM3450", "CROSS HT", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridM40.AddColumn("PM3500", "홈GV성형", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridM40.AddColumn("PM3550", "재홈GV  ", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridM40.AddColumn("PM3600", "유압밴딩", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridM40.AddColumn("PM4010", "교정    ", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridM40.AddColumn("PM4120", "완가공  ", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridM40.AddColumn("PM5000", "용접    ", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridM40.AddColumn("PM5100", "알곤용접", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridM40.AddColumn("PM5110", "소켓알곤", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridM40.AddColumn("PM5120", "FA알곤용", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridM40.AddColumn("PM5130", "아답타알", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridM40.AddColumn("PM5200", "Co2 용접", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridM40.AddColumn("PM5210", "FA외 Co2", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridM40.AddColumn("PM5300", "아아크용", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridM40.AddColumn("PM5400", "AL  용접", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridM40.AddColumn("PM6010", "샌딩가공", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridM40.AddColumn("PM6020", "빠우플로", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridM40.AddColumn("PM6110", "쇼트사내", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridM40.AddColumn("PM6120", "쇼트외주", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridM40.AddColumn("PM6210", "산세정외", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridM40.AddColumn("PM6310", "열처리사", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridM40.AddColumn("PM6320", "열처리외", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridM40.AddColumn("PM6410", "전도외주", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridM40.AddColumn("PM6420", "용융외주", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridM40.AddColumn("PM6430", "분체사내", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridM40.AddColumn("PM6440", "분체외주", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridM40.AddColumn("PM7000", "수입검사", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridM40.AddColumn("PM7100", "공정검사", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridM40.AddColumn("PM7200", "자주검사", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridM40.AddColumn("PM8000", "포장    ", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridM40.AddColumn("PM8010", "일반포장", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridM40.AddColumn("PM8020", "수출포장", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridM40.AddColumn("PM9000", "최종검사", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridM40.AddColumn("PM9999", "합    계", HorzAlignment.Far, FormatType.Numeric, "n0");

            //gridM40.Columns["EMP_NO"].Fixed = FixedStyle.Left;

            //gridM40.EmptyDataTableBinding();
            //gridM40.BestFitColumns();
        }
        #endregion

        #region DataInit
        protected override void DataInit()
        {
            try
            {
                // Tab10
                datQryYyt10.SetYearCalendar();
                datQryYyt10.EditValue = DateTime.Now.ToString("yyyy-MM-dd");

                // Tab20
                datQryYyt20.SetYearCalendar();
                datQryYyt20.EditValue = DateTime.Now.ToString("yyyy-MM-dd");

                // Tab30
                //datQryYyt30.SetYearCalendar();
                //datQryYyt30.EditValue = DateTime.Now.ToString("yyyy-MM-dd");

                // Tab40
                //datQryYyt40.SetYearCalendar();
                //datQryYyt40.EditValue = DateTime.Now.ToString("yyyy-MM-dd");
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion

        #region InitCombo
        protected override void InitCombo()
        {
            try
            {

            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion

        #region ShowEdit
        protected override void ShowEdit(object data)
        {
            try
            {
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }
        #endregion

        #region DataLoad
        protected override void DataLoad(object param)
        {
            //if (DataValidate(lc) == false) return;
            //if (SearchDataValidate() == false) return;
            ShowWait();
            try
            {
                List<SendDataV2> list = new List<SendDataV2>();
                ReturnData rtn = null;

                // 
                if (lcTab.SelectedTabPageIndex == 0)
                {
                    list.Add(new SendDataV2("USP_ES110130L10_R10", FuncEx.lcGroupToDataTable(lcGroupSearchTab10)
                        .DataTableColumnInputData("R_CRUD", "R10")
                        ));
                    rtn = ProcCallAndBind(gridM10, list);

                    list.Clear();

                    //합계목록 차트 표시
                    list.Add(new SendDataV2("USP_ES110135L10_R10", FuncEx.lcGroupToDataTable(lcGroupSearchTab10)
                            .DataTableColumnInputData("R_CRUD", "R10")
                            ));
                    ReturnData chartrtn = CommonDataLoad.ProcCall(list);

                    if (totalSeries == null)
                    {
                        totalSeries = new Series("", ViewType.Line);
                    }
                    else
                    {
                        totalSeries.DataSource = null;
                    }

                    if (chartrtn.success)
                    {
                        // 다국어 지원을 위해서 도메인 설정 필요
                        totalSeries.Name = "매출금액합계";
                        // 추후 수정 필요
                        totalSeries.DataSource = chartrtn.data.GetData(0);
                        totalSeries.ArgumentScaleType = ScaleType.Auto;
                        totalSeries.ArgumentDataMember = "A00";
                        totalSeries.ValueScaleType = ScaleType.Numerical;
                        totalSeries.CrosshairLabelPattern = "{S}:{V:#,##0}원";
                        totalSeries.ValueDataMembers.AddRange(new string[] { "A01" });
                    }

                    chartCon.Dock = System.Windows.Forms.DockStyle.Fill;

                    //차트 시리즈 데이터 추가
                    chartCon.Series.Clear();
                    chartCon.Series.Add(totalSeries);

                    //차트 Y축 라벨 포맷 변경
                    XYDiagram diagram = chartCon.Diagram as XYDiagram;
                    if (diagram == null) return;

                    diagram.AxisY.Label.TextPattern = "{V:#,##0}원";
                }
                // 사급집계표			
                else if (lcTab.SelectedTabPageIndex == 1)
                {
                    list.Add(new SendDataV2("USP_ES110130L10_R20", FuncEx.lcGroupToDataTable(lcGroupSearchTab20)
                        .DataTableColumnInputData("R_CRUD", "R10")
                        ));
                    rtn = ProcCallAndBind(gridM20, list);
                    list.Clear();

                    //월별, 품목별 차트 표시			
                    list.Add(new SendDataV2("USP_ES110135L10_R20", FuncEx.lcGroupToDataTable(lcGroupSearchTab20)
                        .DataTableColumnInputData("R_CRUD", "R10")));
                    ReturnData chartrtn2 = CommonDataLoad.ProcCall(list);

                    chartCon2.Series.Clear();

                    if (chartrtn2.success)
                    {
                        DataTable dt = chartrtn2.data.GetData(1);

                        DataTable distinctMonth = dt.AsEnumerable().GroupBy(row => row.Field<string>("A00")).Select(group => group.First()).CopyToDataTable();

                        DataTable distinctItemNm = dt.AsEnumerable().GroupBy(row => row.Field<string>("A02")).Select(group => group.First()).CopyToDataTable();

                        foreach (DataRow dr in distinctItemNm.Rows)
                        {
                            //Series series = new Series(dr["A00"].ToString(), ViewType.Bar);			

                            var dtItem_Cd_ByMonth = dt.AsEnumerable()
                                         .Where(i => i.Field<string>("A02") == dr["A02"].ToString())
                                         .CopyToDataTable();

                            if (dtItem_Cd_ByMonth != null)
                            {
                                Series series = new Series(dr["A02"].ToString(), ViewType.Bar);
                                series.ArgumentScaleType = ScaleType.Qualitative;

                                foreach (DataRow item in dtItem_Cd_ByMonth.Rows)
                                {
                                    series.Points.Add(new SeriesPoint(item["A00"], item["A03"]));
                                }

                                chartCon2.Series.Add(series);

                            }
                        }
                    }

                    //합계는 라인차트			
                    Series seriesSum = new Series("월 합계(천단위)", ViewType.Line);
                    seriesSum.ArgumentScaleType = ScaleType.Qualitative;

                    foreach (DataRow item in chartrtn2.data.GetData(0).Rows)
                    {
                        seriesSum.Points.Add(new SeriesPoint(item["A00"], FuncLib.GetIntNullToZero(item["A01"]) / 1000));
                    }
                    chartCon2.Series.Add(seriesSum);

                    //chartCon2.Dock = System.Windows.Forms.DockStyle.Fill;			
                    chartCon2.RuntimeHitTesting = true;
                    XYDiagram diagram = chartCon2.Diagram as XYDiagram;
                    if (diagram != null)
                    {
                        diagram.EnableAxisXScrolling = true;
                        diagram.EnableAxisYScrolling = true;
                        diagram.EnableAxisXZooming = true;
                        diagram.EnableAxisYZooming = true;
                    }

                    //차트 시리즈 데이터 추가			
                    //차트 Y축 라벨 포맷 변경			
                    XYDiagram diagram2 = chartCon2.Diagram as XYDiagram;
                    if (diagram2 == null) return;

                    diagram2.AxisY.Label.TextPattern = "{V:#,##0}";

                    chartCon2.CrosshairOptions.ShowArgumentLabels = true;
                    chartCon2.CrosshairOptions.ShowValueLabels = false;
                }

                // 결과정리
                if (rtn != null && rtn.success)
                {
                    // 데이터조회
                }
                else if (rtn == null)
                {
                    // 해당사항 없으면 SKIP
                }
                else
                {
                    MsgBox.ErrorShow(rtn.errorMessage);
                }
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
            finally
            {
                CloseWait();
            }
        }
        private bool SearchDataValidate()
        {
            try
            {
                return true;
            }
            catch
            {
                return false;
            }

        }
        #endregion

        #region gridEx_PagingChanged
        void gridEx_PagingChanged(object sender, EventArgs e)
        {
            if (this.IsLoaded)
            {
                DataLoad(null);
            }
        }
        #endregion

        #region grid Event
        private void GridM10_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            try
            {
                List<SendDataV2> list = new List<SendDataV2>();
                ReturnData chartrtn = null;

                if (selectedSeries == null)
                {
                    selectedSeries = new Series("", ViewType.Bar);
                }
                else
                {
                    selectedSeries.DataSource = null;
                }

                if (lcTab.SelectedTabPageIndex == 0)
                {
                    //선택목록 차트 표시
                    list.Add(new SendDataV2("USP_ES110135L10_R10", FuncEx.lcGroupToDataTable(lcGroupSearchTab10)
                            .DataTableColumnInputData("R_CRUD", "R10")
                            .DataTableColumnInputData("V_EIOB_VEND_NOT10", gridM10.GetValue(gridM10.FocusedRowHandle, "VEND_NO"))
                            ));
                    chartrtn = CommonDataLoad.ProcCall(list);

                    if (chartrtn.success)
                    {
                        selectedSeries.Name = gridM10.GetValue(gridM10.FocusedRowHandle,"VEND_NM").GetNullToEmpty();
                        selectedSeries.DataSource = chartrtn.data.GetData(0);
                        selectedSeries.ArgumentScaleType = ScaleType.Auto;
                        selectedSeries.ArgumentDataMember = "A00";
                        selectedSeries.ValueScaleType = ScaleType.Numerical;
                        selectedSeries.ValueDataMembers.AddRange(new string[] { "A01" });
                    }

                    //차트 시리즈 데이터 추가
                    if (chartCon.Series.Count == 1)
                    {
                        chartCon.Series.Add(selectedSeries);
                    }
                    
                }
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }

        }
        #endregion
    }
}