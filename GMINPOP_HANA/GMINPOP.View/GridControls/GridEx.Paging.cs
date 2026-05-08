using System;
using System.Collections.Generic;
using System.Linq;
using DevExpress.Utils;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraLayout.Utils;
using GMINPOP.View.Controls;
using GMINPOP.Models.Helper;

namespace GMINPOP.View.GridControls
{
    partial class GridEx
    {
        #region Variables

        bool mIsInit = false;

        //페이징 여부
        bool mShowPaging = false;

        //페이징관련 변수
        int mPageNo = 1;
        int mPageSize = 0;
        int mBlockSize = 10;
        int mTotalPages = 1;
        int mTotalRecords = 0;
        int mCurrentRecords = 0;

        #endregion

        private void InitializePaging()
        {
            ShowPaging = false;

            this.btnPageFirst.Click += btnPageFirst_Click;
            this.btnBlockPrev.Click += btnBlockPrev_Click;
            this.btnPagePrev.Click += btnPagePrev_Click;
            this.btnPageNext.Click += btnPageNext_Click;
            this.btnBlockNext.Click += btnBlockNext_Click;
            this.btnPageLast.Click += btnPageLast_Click;
            this.cboPageNo.SelectedIndexChanged += cboPageNo_SelectedIndexChanged;
            this.cboPageSize.SelectedIndexChanged += cboPageSize_SelectedIndexChanged;
            this.ViewDataSourceChanged += GridEx_ViewDataSourceChanged;

            InitComboPageSize();
            InitComboPageNo();

            this.mIsInit = true;
        }

        void GridEx_ViewDataSourceChanged(object sender, EventArgs e)
        {
            InitComboPageNo();
        }

        #region Extended Delegate Events

        public event EventHandler PagingChanged;

        void cboPageSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            if ((int)cboPageSize.SelectedValue != this.mPageSize)
            {
                if ((int)cboPageNo.SelectedValue == this.mPageNo)
                {
                    if ((int)cboPageSize.SelectedValue > this.mPageSize)
                    {
                        PageNo = 1;
                    }
                }

                this.mPageSize = (int)cboPageSize.SelectedValue;
                if (PagingChanged != null)
                    PagingChanged(sender, e);
            }
        }

        void cboPageNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if ((int)cboPageNo.SelectedValue != this.mPageNo)
            {
                this.mPageNo = (int)cboPageNo.SelectedValue;
                if (PagingChanged != null)
                    PagingChanged(sender, e);
            }
        }

        void btnPageLast_Click(object sender, EventArgs e)
        {
            if (!this.mShowPaging) return;
            if (!this.mIsInit) return;

            if (this.mPageNo < this.mTotalPages)
            {
                this.mPageNo = this.mTotalPages;

                if (PagingChanged != null)
                    PagingChanged(sender, e);
            }
        }

        void btnBlockNext_Click(object sender, EventArgs e)
        {
            if (!this.mShowPaging) return;
            if (!this.mIsInit) return;

            if (((int)((this.mPageNo - 1) / 10) + 1) < ((int)((this.mTotalPages - 1) / 10) + 1))
            {
                if ((this.mPageNo + this.mBlockSize) < this.mTotalPages)
                    this.mPageNo = this.mPageNo + this.mBlockSize;
                else
                    this.mPageNo = this.mTotalPages;

                if (PagingChanged != null)
                    PagingChanged(sender, e);
            }
        }

        void btnPageNext_Click(object sender, EventArgs e)
        {
            if (!this.mShowPaging) return;
            if (!this.mIsInit) return;

            if (this.mPageNo < this.mTotalPages)
            {
                this.mPageNo = this.mPageNo + 1;

                if (PagingChanged != null)
                    PagingChanged(sender, e);
            }
        }

        void btnPagePrev_Click(object sender, EventArgs e)
        {
            if (!this.mShowPaging) return;
            if (!this.mIsInit) return;

            if (this.mPageNo > 1)
            {
                this.mPageNo--;

                if (PagingChanged != null)
                    PagingChanged(sender, e);
            }
        }

        void btnBlockPrev_Click(object sender, EventArgs e)
        {
            if (!this.mShowPaging) return;
            if (!this.mIsInit) return;

            if (this.mPageNo > this.mBlockSize)
            {
                this.mPageNo = this.mPageNo - this.mBlockSize;

                if (PagingChanged != null)
                    PagingChanged(sender, e);
            }
        }

        void btnPageFirst_Click(object sender, EventArgs e)
        {
            if (!this.mShowPaging) return;
            if (!this.mIsInit) return;

            if (this.mPageNo > 1)
            {
                this.mPageNo = 1;

                if (PagingChanged != null)
                    PagingChanged(sender, e);
            }
        }

        #endregion

        #region Extended Properties

        //[Browsable(false)]
        public bool ShowPaging
        {
            get { return this.mShowPaging; }
            set
            {
                this.mShowPaging = value;
                SetShowPaging();
            }
        }
        public int PageNo
        {
            get { return this.mPageNo; }
            set
            {
                //this.mPageNo = value;
                SetPageNo(value);
            }
        }
        public int PageSize
        {
            get { return this.mPageSize; }
            //set { this.mPageSize = value; }
        }
        public int BlockSize
        {
            get { return this.mBlockSize; }
            set { this.mBlockSize = value; }
        }
        public int CurrentRecords
        {
            get { return this.mCurrentRecords; }
            set { this.mCurrentRecords = value; }
        }
        public int TotalRecords
        {
            get { return this.mTotalRecords; }
            set
            {
                this.mTotalRecords = value;
                if (value == 0)
                    TotalPages = 0;
                else
                {
                    if (PageSize == 0)
                    {
                        TotalPages = 1;
                    }
                    else
                    {
                        TotalPages = (int)((value - 1) / PageSize) + 1;
                    }

                }
            }
        }
        public int TotalPages
        {
            get { return this.mTotalPages; }
            set { this.mTotalPages = value; }
        }

        #endregion

        #region Extended Methods

        public void SetPageNo(int pageNo)
        {
            this.mPageNo = pageNo;
            cboPageNo.SelectedValue = pageNo;
            SetPaging();
        }

        public int GetPageNo()
        {
            return this.mPageNo;
        }
        public int GetPageSize()
        {
            return this.mPageSize;
        }
        public void SetPageSize(int pageSize)
        {
            cboPageSize.SelectedValue = pageSize;
        }

        public void SetPanelVisible(bool isVisible)
        {
            pnlPager.Visible = isVisible;
        }

        /// <summary>
        /// 페이지크기설정콤보박스 생성
        /// </summary>
        /// <param name="items">스트링배열의 콤보항목</param>
        public void SetPageSizeCombo(int[] items)
        {
            //파라미터가 NULL이면 리턴
            if (items == null)
                return;

            //파라미터 배열의 크기가 0이면 반환
            if (items.Length == 0)
                return;

            //콤보박스 초기화
            cboPageSize.Items.Clear();

            //Value멤버 설정
            cboPageSize.ValueMember = "Value";

            //Display멤버 설정
            cboPageSize.DisplayMember = "Id";

            //숫자배열로 전달받은 파라미터를 콤보박스 아이템으로 추가한다.

            List<PagingComboItem> comboItems = new List<PagingComboItem>();
            foreach (int item in items)
            {
                comboItems.Add(new PagingComboItem() { Id = (item == 1000000000) ? "All" : item.ToString(), Value = item });
            }
            //생성된 콤보박스 아이템리스트를 DataTable로 변환하여 콤보박스에 넣는다.
            cboPageSize.DataSource = ConvertHelper.ConvertTo<PagingComboItem>(comboItems);

            //콤보박스 아이템이 생성되면 현재의 값을 콤보에 설정한다.
            if (cboPageSize.Items.Count > 0)
                cboPageSize.SelectedValue = this.mPageSize;
        }

        public void SetPaging()
        {
            //페이징 그리드가 아니면 리턴
            if (!this.mShowPaging) return;

            //페이지번호 콤보 생성
            InitComboPageNo();

            //버튼 활성/비활성화
            btnPageFirst.Enabled =
                btnBlockPrev.Enabled =
                btnPagePrev.Enabled =
                btnPageNext.Enabled =
                btnBlockNext.Enabled =
                btnPageLast.Enabled =
                cboPageNo.Enabled = false;

            //총 페이지수가 0보다 크면 페이지번호 콤보 활성화된다.
            if (this.mTotalPages > 0)
            {
                cboPageNo.Enabled = true;

                if (this.mPageNo > 1)
                {
                    btnPageFirst.Enabled = true;
                    btnPagePrev.Enabled = true;
                }

                if (this.mPageNo < this.mTotalPages)
                {
                    btnPageLast.Enabled = true;
                    btnPageNext.Enabled = true;
                }

                if (this.mPageNo > this.mBlockSize)
                {
                    btnBlockPrev.Enabled = true;
                }

                if ((int)((this.mPageNo - 1) / this.mBlockSize) < (int)((this.mTotalPages - 1) / this.mBlockSize))
                {
                    btnBlockNext.Enabled = true;
                }
            }
        }

        //페이지크기 콤보 초기화(기본설정)
        private void InitComboPageSize()
        {
            SetPageSizeCombo(new int[] { 1000000000, 1, 2, 10, 50, 100, 500, 1000, 2000, 5000, 10000 });
        }

        //페이지번호 콤보 생성
        private void InitComboPageNo()
        {
            cboPageNo.Items.Clear();
            cboPageNo.ValueMember = "Value";
            cboPageNo.DisplayMember = "Id";
            List<PagingComboItem> items = new List<PagingComboItem>();
            if (this.mTotalRecords > 0)
            {
                this.mPageSize = (int)this.cboPageSize.SelectedValue;
                if (this.mPageSize == 0)
                    this.mTotalPages = 1;
                else
                    this.mTotalPages = (int)((this.mTotalRecords - 1) / this.mPageSize) + 1;

                for (int i = 0; i < this.mTotalPages; i++)
                {
                    items.Add(new PagingComboItem() { Id = String.Format("{0} of {1}", i + 1, this.mTotalPages), Value = (i + 1) });
                }
            }
            else
            {
                items.Add(new PagingComboItem() { Id = "1 of 1", Value = 1 });
            }
            cboPageNo.DataSource = ConvertHelper.ConvertTo<PagingComboItem>(items);
            if (cboPageNo.Items.Count > 0)
                cboPageNo.SelectedValue = this.mPageNo;
        }

        private void SetShowPaging()
        {
            pnlSeperator.Visible = this.mShowPaging;
            pnlPager.Visible = this.mShowPaging;
            this.mPageNo = 1;
            this.mPageSize = 0;
            this.mTotalPages = 1;
            SetPaging();
        }

        #endregion

        #region 콤보박스에 들어갈 데이터 클래스 정의
        public class PagingComboItem
        {
            public string Id { get; set; }
            public int Value { get; set; }
        }
        #endregion

    }
}
