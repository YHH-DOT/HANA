#region DocumentInfomation
/*
 * File			: 
 * Created		: 2021.03.11
 * Last Updated : 2021.03.11
 * Author		: GHR
 * Description  : 금속검출기현황
 * Version		: 1.1.0.1
 
 * Environment  : MS Visual Studio 2017
 * Revisions    :
 * ----------------------------------------------------------------------
 * Updated by     Date     Release     Description
 * ----------------------------------------------------------------------
 */
#endregion

using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.Dynamic;

using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;

using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Repository;

using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using DevExpress.Data;

using GMINMES.View.Bases;
using GMINMES.View.Helper;
using GMINMES.View.Handler;
using GMINMES.View.Enums;
using GMINMES.Models;
using GMINMES.Win.Comm.HttpClients;

using GMINMES.Util;
using GMINMES.Util.Resources;
using GMINMES.Win.Utils;



namespace GMINMES.View.EM
{
    public partial class EM310510L10 : BaseForm
    {
        /// <summary>
        /// 생성자
        /// </summary>
		public EM310510L10()
        {
            InitializeComponent();
            //webBrowser1.Navigate("http://www.naver.com");
            webBrowser1.Navigate("http://device01.local");
        }
    }
}