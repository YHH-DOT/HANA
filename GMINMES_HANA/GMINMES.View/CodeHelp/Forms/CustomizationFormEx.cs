using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraLayout.Customization;
using GMINMES.Models;
using GMINMES.Util;
using GMINMES.View.Bases;
using GMINMES.View.Functions;
using GMINMES.View.Handler;
using GMINMES.View.Helper;
using GMINMES.Win.Utils;

namespace GMINMES.View.Controls
{
    public partial class CustomizationFormEx : CustomizationForm
    {
        public CustomizationFormEx()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;

            this.Shown += CustomizationFormEx_Shown;
        }

        private void CustomizationFormEx_Shown(object sender, EventArgs e)
        {
            this.Size = new Size(500, 600);
        }

        private void btnAllDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (MsgBox.Show("전체삭제 하시겠습니까?", "Delete", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    LayoutControlEx thisLayoutControl = this.OwnerControl as LayoutControlEx;

                    string controlUid = $"{thisLayoutControl.ParentForm.GetType().FullName}/{thisLayoutControl.Name}";

                    DataParam param = new DataParam();
                    param.SetValue("CLS1", "UI");
                    param.SetValue("CLS2", "LayoutControl");
                    param.SetValue("CD", controlUid);
                    param.SetValue("LOGIN_ID", "");

                    List<SendDataV2> list = new List<SendDataV2>();

                    list.Add(new SendDataV2("USP_MM510000000_A10", param.GetDictionaryToDataTable().SetParaRename()
                        .DataTableColumnInputData("R_CRUD", "D10")
                    ));

                    ReturnData rtn = CommonDataLoad.ProcCall(list);

                    if (rtn.success)
                    {
                        MsgBox.Show(DomainResourceHandler.GetMessageName("DataProcSuccess"));
                    }
                    else
                    {
                        MsgBox.ErrorShow(rtn.errorMessage);
                    }
                }
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }

        private void btnPrivateDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (MsgBox.Show("삭제 하시겠습니까?", "Delete", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    LayoutControlEx thisLayoutControl = this.OwnerControl as LayoutControlEx;

                    string controlUid = $"{thisLayoutControl.ParentForm.GetType().FullName}/{thisLayoutControl.Name}";

                    DataParam param = new DataParam();
                    param.SetValue("CLS1", "UI");
                    param.SetValue("CLS2", "LayoutControl");
                    param.SetValue("CD", controlUid);
                    param.SetValue("LOGIN_ID", GlobalVar.LoginId);

                    List<SendDataV2> list = new List<SendDataV2>();

                    list.Add(new SendDataV2("USP_MM510000000_A10", param.GetDictionaryToDataTable().SetParaRename()
                        .DataTableColumnInputData("R_CRUD", "D10")
                    ));

                    ReturnData rtn = CommonDataLoad.ProcCall(list);

                    if (rtn.success)
                    {
                        MsgBox.Show(DomainResourceHandler.GetMessageName("DataProcSuccess"));
                    }
                    else
                    {
                        MsgBox.ErrorShow(rtn.errorMessage);
                    }
                }
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }

        private void btnPrivateSave_Click(object sender, EventArgs e)
        {
            try
            {
                LayoutControlEx thisLayoutControl = this.OwnerControl as LayoutControlEx;

                string controlUid = $"{thisLayoutControl.ParentForm.GetType().FullName}/{thisLayoutControl.Name}";

                string xml = thisLayoutControl.GetLayoutControlXML();
                xml = xml.Substring(1, xml.Length - 1);

                DataParam param = new DataParam();
                param.SetValue("CLS1", "UI");
                param.SetValue("CLS2", "LayoutControl");
                param.SetValue("CD", controlUid);
                param.SetValue("LOGIN_ID", GlobalVar.LoginId);
                param.SetValue("VAR1", xml);
                param.SetValue("VAR2", "");

                List<SendDataV2> list = new List<SendDataV2>();

                list.Add(new SendDataV2("USP_MM510000000_A10", param.GetDictionaryToDataTable().SetParaRename()
                    .DataTableColumnInputData("R_CRUD", "I10")
                ));

                ReturnData rtn = CommonDataLoad.ProcCall(list);

                if (rtn.success)
                {
                    MsgBox.Show(DomainResourceHandler.GetMessageName("DataProcSuccess"));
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
        }

        private void btnAllSave_Click(object sender, EventArgs e)
        {
            try
            {
                LayoutControlEx thisLayoutControl = this.OwnerControl as LayoutControlEx;

                string controlUid = $"{thisLayoutControl.ParentForm.GetType().FullName}/{thisLayoutControl.Name}";

                string xml = thisLayoutControl.GetLayoutControlXML();
                xml = xml.Substring(1, xml.Length - 1);

                DataParam param = new DataParam();
                param.SetValue("CLS1", "UI");
                param.SetValue("CLS2", "LayoutControl");
                param.SetValue("CD", controlUid);
                param.SetValue("LOGIN_ID", "");
                param.SetValue("VAR1", xml);
                param.SetValue("VAR2", "");

                List<SendDataV2> list = new List<SendDataV2>();

                list.Add(new SendDataV2("USP_MM510000000_A10", param.GetDictionaryToDataTable().SetParaRename()
                    .DataTableColumnInputData("R_CRUD", "I10")
                ));

                ReturnData rtn = CommonDataLoad.ProcCall(list);

                if (rtn.success)
                {
                    MsgBox.Show(DomainResourceHandler.GetMessageName("DataProcSuccess"));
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

        }
    }


}
