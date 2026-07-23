using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using AH.ModuleController.UI.ACCMS.Reports.Viewer;
namespace AH.ModuleController.UI.ACCMS.Reports.ParameterForms
{
    public partial class frmACCMSReportaccounts : AH.Shared.UI.frmSmartFormReportStandard
    {
        AccountsMSSR.ACCMSWSClient accmsc=new AccountsMSSR.ACCMSWSClient() ;
        public frmACCMSReportaccounts()
        {
            InitializeComponent();
        }

        #region "Reports"
        private void GetloadCompany()
        {
            cboCompany.ValueMember = "key";
            cboCompany.DisplayMember = "value";
            cboCompany.DataSource = new BindingSource(accmsc.GetBranchConfig("D"), null);
        }
        private void frmACCMSReportaccounts_Load(object sender, EventArgs e)
        {
            
            GetloadCompany();
            cboCompany.SelectedIndex = 1;
        }
        private void btnPrint_Click(object sender, EventArgs e)
        {
            int intType,rptType;
            if (cboCompany.Text == "--Select--")
            {
                MessageBox.Show("Cannot Empty");
                cboCompany.Focus();
                return;
            }

            


            if (radGroup.Checked==true)
            {
                intType=1;
            }
            else
            {
                intType=2;
            }
            if (radPortrait.Checked ==true )
            {
                rptType=1;
            }
            else
            {
                rptType=2;
            }



            if (optTrailBalance.Checked == true)
            {
                if (chkDetails.Checked == false )
                {
                    chkDetails.Visible = true;
                    frmReportViewer frm = new frmReportViewer();
                    frm.selector = ViewerSelector.TrailBalance;
                    frm.WhereCondition = cboCompany.SelectedValue.ToString();
                    frm.Where1 = intType;
                    frm.strFromDate = dtStartDate.Text;
                    frm.strToDate = dtEndDate.Text;
                    frm.intRptType = rptType;
                    frm.ShowDialog();
                }
                else
                {
                    frmReportViewer frm = new frmReportViewer();
                    frm.selector = ViewerSelector.TrailBalanceLedger;
                    frm.WhereCondition = cboCompany.SelectedValue.ToString();
                    frm.Where1 = intType;
                    frm.strFromDate = dtStartDate.Text;
                    frm.strToDate = dtEndDate.Text;
                    frm.intRptType = rptType;
                    frm.ShowDialog();
                }

            }

            else if (optBalanceSheet.Checked == true && chkNewBlncSheet.Checked == false)
            {
                //MessageBox.Show ("Under Contstruction");
                //return;
                chkDetails.Visible = false;
                frmReportViewer frm = new frmReportViewer();
                frm.selector = ViewerSelector.BalanceSheet;
                frm.WhereCondition = cboCompany.SelectedValue.ToString();
                frm.strFromDate = dtStartDate.Text;
                frm.strToDate = dtEndDate.Text;
                frm.ShowDialog();

            }
            else if (optBalanceSheet.Checked == true && chkNewBlncSheet.Checked==true)
            {
                //MessageBox.Show ("Under Contstruction");
                //return;
                chkDetails.Visible = false;
                frmReportViewer frm = new frmReportViewer();
                frm.selector = ViewerSelector.BalanceSheetNew;
                frm.WhereCondition = cboCompany.SelectedValue.ToString();
                frm.strFromDate = dtStartDate.Text;
                frm.strToDate = dtEndDate.Text;
                frm.ShowDialog();

            }
            else if (optProfitLoss.Checked == true)
            {
                //MessageBox.Show("Under Contstruction");
                //return;
                int intDet = 0,intDaily=0;
                if (chkDetails.Checked == true)
                    intDet = 1;

                if (chkDate.Checked == true)
                    intDaily = 1;


                chkDetails.Visible = true;
                if (intDaily == 1)
                {
                    frmReportViewer frm = new frmReportViewer();
                    frm.selector = ViewerSelector.profitLossDaily;
                    frm.WhereCondition = cboCompany.SelectedValue.ToString();
                    frm.strFromDate = dtStartDate.Text;
                    frm.strToDate = dtEndDate.Text;
                    frm.intDetails = intDet;
                    frm.intProftDaily = intDaily;
                    frm.ShowDialog();
                }
                else
                {
                    frmReportViewer frm = new frmReportViewer();
                    frm.selector = ViewerSelector.ProfitLoss;
                    frm.WhereCondition = cboCompany.SelectedValue.ToString();
                    frm.strFromDate = dtStartDate.Text;
                    frm.strToDate = dtEndDate.Text;
                    frm.intDetails = intDet;
                    frm.intProftDaily = 0;
                    frm.ShowDialog();
                }
            }

            else if (radIncome.Checked == true)
            {
                //MessageBox.Show("Under Contstruction");
                //return;
                int intDet = 0;
                if (chkDetails.Checked == true)
                    intDet = 1;
                chkDetails.Visible = false;
                frmReportViewer frm = new frmReportViewer();
                frm.selector = ViewerSelector.comprehensiveIncome;
                frm.WhereCondition = cboCompany.SelectedValue.ToString();
                frm.strFromDate = dtStartDate.Text;
                frm.strToDate = dtEndDate.Text;
                frm.intDetails = intDet;
                frm.ShowDialog();
            }
        }
        private void cboCompany_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Return)
            {
                if (dtStartDate.Visible)
                {
                    dtStartDate.Focus();
                }
                else
                {
                    dtEndDate.Focus();
                }
            }
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }
        private void dtStartDate_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Return)
            {
                dtEndDate.Focus();
            }
        }
        private void dtEndDate_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Return)
            {
                btnPrint.Focus();
            }
        }
        #endregion

        private void optBalanceSheet_CheckedChanged(object sender, EventArgs e)
        {
            grpselectiontype.Visible = false;
            chkDetails.Visible = false;
            grptrailBalance.Visible = false;
            lvlStartDate.Visible = true;
            dtStartDate.Visible = true;
            chkDate.Visible = false;
            lvlEndDate.Text = "End Date:";
        }

        private void optProfitLoss_CheckedChanged(object sender, EventArgs e)
        {
            grpselectiontype.Visible = false;
            chkDetails.Visible = true;
            chkDetails.Checked = true;
            chkDate.Visible = true;
            grptrailBalance.Visible = false;
            lvlStartDate.Visible = true;
            dtStartDate.Visible = true;
            lvlEndDate.Text = "End Date:";
        }

        private void optTrailBalance_CheckedChanged(object sender, EventArgs e)
        {
            //grpselectiontype.Visible = true;
            chkDetails.Visible = false;
            chkDetails.Checked = false;
            chkDate.Visible = false;
            grptrailBalance.Visible = true ;
            lvlStartDate.Visible = true;
            dtStartDate.Visible = true;
            lvlEndDate.Text = "End Date:";
        }

        private void radIncome_CheckedChanged(object sender, EventArgs e)
        {
            grpselectiontype.Visible = false;
            chkDetails.Visible = false ;
            grptrailBalance.Visible = false;
            chkDate.Visible = false;
            lvlStartDate.Visible = false;
            dtStartDate.Visible = false;
            lvlEndDate.Text = "As on Date:";
        }

      
    }
}
