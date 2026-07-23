using AH.ModuleController.AccountsMSSR;
using AH.ModuleController.UI.BILLING.Forms;
using AH.ModuleController.UI.BILLING.Reports.Viewer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AH.ModuleController.UI.BILLING.Reports.ParameterForms
{
    public partial class frmBillReport : AH.Shared.UI.frmSmartFormStandard
    {
        AccountsMSSR.ACCMSWSClient accmSc = new AccountsMSSR.ACCMSWSClient();
        public int intType { set; get; }
        public string strStoreType { get; set; }
        public frmBillReport()
        {
            InitializeComponent();
        }

       

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (radAll.Checked==true)
            {
                frmReportViewer objfrm = new frmReportViewer();
                objfrm.selector = ViewerSelector.All;
                objfrm.strFromDate = mskFDate.Text;
                objfrm.strToDate = mskTDate.Text;
                objfrm.ShowDialog();
            }
            else if (rdo_aging_report.Checked == true)
            {
                frmReportViewer objfrm = new frmReportViewer();
                objfrm.selector = ViewerSelector.AgeingReport;
                objfrm.strFromDate = mskFDate.Text;
                objfrm.strToDate = mskTDate.Text;
                objfrm.ShowDialog();
            }
            else if (radBillReceipt.Checked == true)
            {
                frmReportViewer objfrm = new frmReportViewer();
                objfrm.selector = ViewerSelector.vreceipt;
                objfrm.strFromDate = mskFDate.Text;
                objfrm.strToDate = mskTDate.Text;
                objfrm.ShowDialog();
            }
            else if (radBillPharmacy.Checked == true)
            {
                frmReportViewer objfrm = new frmReportViewer();
                objfrm.selector = ViewerSelector.BillPharmacy;
                objfrm.strFromDate = mskFDate.Text;
                objfrm.strToDate = mskTDate.Text;
                objfrm.ShowDialog();
            }

            else if(radReceipt.Checked==true)
            {
                frmReportViewer objfrm = new frmReportViewer();
                objfrm.selector = ViewerSelector.ReceiptAc;
                objfrm.strFromDate = mskFDate.Text;
                objfrm.strToDate = mskTDate.Text;
                objfrm.ShowDialog();
            }

            else if (radForwaded.Checked == true)
            {
                frmReportViewer objfrm = new frmReportViewer();
                objfrm.selector = ViewerSelector.Forwaded;
                objfrm.strFromDate = mskFDate.Text;
                objfrm.strToDate = mskTDate.Text;
                objfrm.ShowDialog();
            }

            else if (rdoPaymentStatus.Checked == true)
            {
                frmReportViewer objfrm = new frmReportViewer();
                objfrm.selector = ViewerSelector.PaymentStatus;
                objfrm.strStore = cboStoreType.SelectedValue.ToString();               
                objfrm.strFromDate = mskFDate.Text;
                objfrm.strToDate = mskTDate.Text;
                objfrm.ShowDialog();
            }
            else if (radForwadedPhar.Checked == true)
            {
                frmReportViewer objfrm = new frmReportViewer();
                objfrm.selector = ViewerSelector.ForwadedPhar;
                objfrm.strFromDate = mskFDate.Text;
                objfrm.strToDate = mskTDate.Text;
                objfrm.ShowDialog();
            }
            else if (radreturn.Checked == true)
            {
                frmReportViewer objfrm = new frmReportViewer();
                objfrm.selector = ViewerSelector.vReturn;
                objfrm.strFromDate = mskFDate.Text;
                objfrm.strToDate = mskTDate.Text;
                objfrm.ShowDialog();
            }
            else if (radreturnPha.Checked == true)
            {
                frmReportViewer objfrm = new frmReportViewer();
                objfrm.selector = ViewerSelector.vReturnPha;
                objfrm.strFromDate = mskFDate.Text;
                objfrm.strToDate = mskTDate.Text;
                objfrm.ShowDialog();
            }
            else if (radSupplierDetails.Checked == true)
            {
                int inttype = 0,intprocess=0;
               
                inttype = Convert.ToInt16(textBox2.Text);
                frmReportViewer objfrm = new frmReportViewer();
                objfrm.selector = ViewerSelector.SupplierDetails;
                objfrm.strFromDate = mskFDate.Text;
                objfrm.strToDate = mskTDate.Text;
                objfrm.strSupplierCode = txtSupplierCode.Text;
                objfrm.intSelection = inttype;
                objfrm.intProcess = intprocess;
                objfrm.ShowDialog();
            }

            else if (radSupplierDueList.Checked == true)
            {
                int inttype = 0;
                if (chkBangleEng.Checked==true )
                {
                    inttype = 1;
                }

                frmReportViewer objfrm = new frmReportViewer();
                objfrm.selector = ViewerSelector.SupplierDueList;
                objfrm.strFromDate = mskFDate.Text;
                objfrm.strToDate = mskTDate.Text;
                objfrm.intBE = inttype;
                objfrm.strBanglaHeding = textBox1.Text;
                objfrm.ShowDialog();
            }

        }

        private void radreturn_CheckedChanged(object sender, EventArgs e)
        {
            chkBangleEng.Visible = false;
            grpSupplierDetails.Visible = false;
            pnl_Payment.Visible = false;
            grpSelDate.Visible = true;
            textBox1.Visible = false;
          
        }

        private void radReceipt_CheckedChanged(object sender, EventArgs e)
        {
            chkBangleEng.Visible = false;
            grpSelDate.Visible = true;
        }

        private void radAll_CheckedChanged(object sender, EventArgs e)
        {
            chkBangleEng.Visible = false;
            grpSupplierDetails.Visible = false;
            pnl_Payment.Visible = false;
            grpSelDate.Visible = true;
            textBox1.Visible = false;
        }

        private void radSupplierDueList_CheckedChanged(object sender, EventArgs e)
        {
            chkBangleEng.Visible = true;
            chkBangleEng.Checked = true;
            grpSupplierDetails.Visible = false;
            pnl_Payment.Visible = false;
            grpSelDate.Visible = true;
            if (chkBangleEng.Checked==true )
            {
                textBox1.Visible = true;
            }
            else
            {
                textBox1.Visible = false;
            }
        }

        private void chkBangleEng_Click(object sender, EventArgs e)
        {
            if (chkBangleEng.Checked == true)
            {
                textBox1.Visible = true;
            }
            else
            {
                textBox1.Visible = false;
            }
        }

        private void radSupplierDetails_CheckedChanged(object sender, EventArgs e)
        {
            chkBangleEng.Visible = false;
            textBox1.Visible = false;
            grpSupplierDetails.Visible = true;
            pnl_Payment.Visible = false;
            grpSelDate.Visible = true;
        }

        private void btnserach_Click(object sender, EventArgs e)
        {

            try
            {
                frmSerach objfrm = new frmSerach();
                objfrm.Status = "O";
                objfrm.onAddAllButtonClicked = new frmSerach.AddAllClick(AddDataToReqList);
                objfrm.Show();
            }
            catch (Exception ex)
            {

            }
        }


        private void AddDataToReqList(List<Billling> tests, object sender, EventArgs e)
        {
            try
            {

                foreach (Billling ts in tests)
                {
                    txtSupplierCode.Text = ts.VendorId;
                    txtSupplierName.Text = ts.VendorName;
                    textBox2.Text =ts.intstatus.ToString();
                }

              

            }
            catch (Exception ex)
            {
                return;
            }
        }

        private void radBillReceipt_CheckedChanged(object sender, EventArgs e)
        {
            chkBangleEng.Visible = false;
            grpSupplierDetails.Visible = false;
            pnl_Payment.Visible = false;
            grpSelDate.Visible = true;
            textBox1.Visible = false;
        }

        private void chkBangleEng_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void frmBillReport_Load(object sender, EventArgs e)
        {
            this.Top = 50;
            this.Left = 0;
            cboStoreType.ValueMember = "stroreType";
            cboStoreType.DisplayMember = "stroreTypeTitle";
            cboStoreType.DataSource = accmSc.GetStrotetYpe();
        }

        private void radBillPharmacy_CheckedChanged(object sender, EventArgs e)
        {
            chkBangleEng.Visible = false;
            grpSupplierDetails.Visible = false;
            pnl_Payment.Visible = false;
            grpSelDate.Visible = true;
            textBox1.Visible = false;
        }

        private void radForwaded_CheckedChanged(object sender, EventArgs e)
        {
            grpSupplierDetails.Visible = false;
            grpSelDate.Visible = true;
            pnl_Payment.Visible = false;
        }

        private void radForwadedPhar_CheckedChanged(object sender, EventArgs e)
        {
            grpSelDate.Visible = true;
            grpSupplierDetails.Visible = false;
            pnl_Payment.Visible = false;
        }

        private void rdoPaymentStatus_CheckedChanged(object sender, EventArgs e)
        {
            grpSelDate.Visible = false;
            grpSupplierDetails.Visible = false;
            pnl_Payment.Visible = true;

        }

        private void cboStoreType_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (cboStoreType.Text != "--Select--")
            {
               
            }

        }

    }
}
