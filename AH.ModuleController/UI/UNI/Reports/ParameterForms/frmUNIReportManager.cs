using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Linq;
using System.Windows.Forms;
using AH.DUtility;
using AH.ModuleController.UI.UNI.Reports.Viewer;

using System.Globalization;
using AH.ModuleController.UNISR;


namespace AH.ModuleController.UI.UNI.Reports.ParameterForms
{

    public partial class frmUNIReportManager : AH.Shared.UI.frmSmartFormReportStandard
    {

        WUNIClient invSr = new WUNIClient();
        public frmUNIReportManager()
        {
            InitializeComponent();
        }
        private void rdoInvestigationReport_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {


                if (rdoTrnfrIssueOld.Checked == true)
                {
                    frmReportViewer ofrmreportviewer = new frmReportViewer();
                    ofrmreportviewer.selector = ViewerSelector.TRIssueReportOld;
                    ofrmreportviewer.TRRID = txtTRRNo.Text;
                    ofrmreportviewer.ReportTitle = "Transfer Issue Report Uniform";
                    ofrmreportviewer.ViewReport();
                }

                if (rdoTrnfrIssue.Checked == true)
                {
                    frmReportViewer ofrmreportviewer = new frmReportViewer();
                    ofrmreportviewer.selector = ViewerSelector.TRIssueReport;
                    ofrmreportviewer.TRRID = txtTRRNo.Text;
                    ofrmreportviewer.ReportTitle = "Transfer Issue Report Uniform";
                    ofrmreportviewer.ViewReport();
                }
                if (rdoSubstoreWiseConsumtion.Checked == true)
                {
                    frmReportViewer ofrmreportviewer = new frmReportViewer();
                    ofrmreportviewer.selector = ViewerSelector.ConsumpUniform;
                    ofrmreportviewer.Store = cboSubstore.SelectedValue.ToString();
                    ofrmreportviewer.ReportTitle = " Issue Report (Uniform)";
                    ofrmreportviewer.SDate = dtStartDay.Text;
                    ofrmreportviewer.EDate = dtEndDay.Text;
                    ofrmreportviewer.ViewReport();
                }
                if (rdoSubstrWiseConsumNew.Checked == true)
                {
                    frmReportViewer ofrmreportviewer = new frmReportViewer();
                    ofrmreportviewer.selector = ViewerSelector.ConsumpUniformNew;
                    ofrmreportviewer.Store = cboSubstore.SelectedValue.ToString();
                    ofrmreportviewer.ReportTitle = " Issue Report (Uniform)";
                    ofrmreportviewer.SDate = dtStartDay.Text;
                    ofrmreportviewer.EDate = dtEndDay.Text;
                    ofrmreportviewer.ViewReport();
                }
                if (rdoUniItemWiseEmp.Checked == true)
                {
                    frmReportViewer ofrmreportviewer = new frmReportViewer();
                    ofrmreportviewer.selector = ViewerSelector.UniEmpWiseITem;
                   // ofrmreportviewer.Store = cboSubstore.SelectedValue.ToString();
                   // ofrmreportviewer.Month = txtMonth.Text.ToString();
                    ofrmreportviewer.ReportTitle = "Uniform Items Report";
                    ofrmreportviewer.SDate = dtStartDay.Text;
                    ofrmreportviewer.EDate = dtEndDay.Text;
                    ofrmreportviewer.ViewReport();
                }
                if (rdo_emp_wise_req_stock.Checked == true)
                {
                    frmReportViewer ofrmreportviewer = new frmReportViewer();
                    ofrmreportviewer.selector = ViewerSelector.UniEmpWiseITemReqStock;
                    // ofrmreportviewer.Store = cboSubstore.SelectedValue.ToString();
                    // ofrmreportviewer.Month = txtMonth.Text.ToString();
                    ofrmreportviewer.ReportTitle = "Uniform Items Wise Stock Require Report";
                    ofrmreportviewer.SDate = dtStartDay.Text;
                    ofrmreportviewer.EDate = dtEndDay.Text;
                    ofrmreportviewer.ViewReport();
                }
                if (rdoUniReREquested.Checked == true)
                {
                    frmReportViewer ofrmreportviewer = new frmReportViewer();
                    ofrmreportviewer.selector = ViewerSelector.UniformReRequest;
                    ofrmreportviewer.Store = cboSubstore.SelectedValue.ToString();
                    ofrmreportviewer.Month = txtMonth.Text.ToString();
                    ofrmreportviewer.ReportTitle = " Issue Report (Uniform Reorder)";
                    ofrmreportviewer.SDate = dtStartDay.Text;
                    ofrmreportviewer.EDate = dtEndDay.Text;
                    ofrmreportviewer.ViewReport();
                }

                //    else if (rdoYearMonthRpt.Checked == true)
                //    {

                //        frmReportViewer ofrmReportViewer = new frmReportViewer();
                //        ofrmReportViewer.selector = ViewerSelector.CertPrint;
                //        ofrmReportViewer.ReportTitle = "Year Month Wise Certificate Print Details";
                //        ofrmReportViewer.strFromDate = dtpStartTime.Text;
                //        ofrmReportViewer.strToDate = dtpEndTime.Text;
                //        ofrmReportViewer.ReportSecondParameter = ofrmReportViewer.GetDateRange();
                //        ofrmReportViewer.ShowDialog();
                //    }

                //    else if (rdoCertReprint.Checked == true)
                //    {
                //        frmReportViewer ofrmReportViewer = new frmReportViewer();
                //        ofrmReportViewer.selector = ViewerSelector.BirthCertificate;
                //        ofrmReportViewer.strHCN = txtChildHcn.Text.ToUpper();//dgvBirthSearch.CurrentRow.Cells["HCN"].Value.ToString();
                //        ofrmReportViewer.ShowDialog();
                //    }

            }

            catch (Exception ex)
            {

                MessageBox.Show(ex.ToString(), Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);

            }
        }

        private void frmUNIReportManager_Load(object sender, EventArgs e)
        {
            cboSubstore.DisplayMember = "WhName";
            cboSubstore.ValueMember = "Whid";
            cboSubstore.DataSource = new BindingSource(invSr.GetWarehouseTypewise("0", "1"), null);
        }

        private void rdoTrnfrIssue_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoTrnfrIssue.Checked == true)
            {
                txtTRRNo.Visible = true;
                lblTrnsIsu.Visible = true;
            }
            else
            {
                txtTRRNo.Visible = false;
                lblTrnsIsu.Visible = false;
            }

        }

        private void rdoSubstoreWiseConsumtion_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoSubstoreWiseConsumtion.Checked == true)
            {
                gbDateRange.Visible = true;
                lblSubstore.Visible = true;
                cboSubstore.Visible = true;

                lvlDate.Visible = true;
                lvlEndDate.Visible = true;
                lvlStartDate.Visible = true;
                cboDateType.Visible = true;
                dtStartDay.Visible = true;
                dtEndDay.Visible = true;
                dtEndDay.Enabled = true;
            }
            else
            {
                gbDateRange.Visible = false;
                lblSubstore.Visible = false;
                cboSubstore.Visible = false;

                lvlDate.Visible = false;
                lvlEndDate.Visible = false;
                lvlStartDate.Visible = false;
                cboDateType.Visible = false;
                dtStartDay.Visible = false;
                dtEndDay.Visible = false;
            }
        }

        private void cboDateTypefrom_SelectedIndexChanged(object sender, EventArgs e)
        {
            DateTime _dateTo = DateTime.Parse(DateTime.Now.ToString());
            string sTo = _dateTo.ToString("dd-MM-yyyy");
            dtEndDay.Text = sTo;


            if (cboDateType.Text == "Select Date")
            {
                DateTime _dFrom = DateTime.Parse(DateTime.Now.ToString());
                string sdFrom = _dFrom.ToString("dd-MM-yyyy");
                dtStartDay.Text = sdFrom;
                dtStartDay.Text = sdFrom;
            }

            else if (cboDateType.Text == "Last One Month")
            {
                DateTime _dFrom = _dateTo.AddMonths(-1);
                string sdFrom = _dFrom.ToString("dd-MM-yyyy");
                dtStartDay.Text = sdFrom;

            }

            else if (cboDateType.Text == "Last Three Month")
            {
                DateTime _dFrom = _dateTo.AddMonths(-3); ;
                string sdFrom = _dFrom.ToString("dd-MM-yyyy");
                dtStartDay.Text = sdFrom;

            }

            else if (cboDateType.Text == "Last Six Month")
            {
                DateTime _dFrom = _dateTo.AddMonths(-6);
                string sdFrom = _dFrom.ToString("dd-MM-yyyy");
                dtStartDay.Text = sdFrom;

            }
            else if (cboDateType.Text == "Last One Year")
            {
                DateTime _dFrom = _dateTo.AddYears(-1);
                string sdFrom = _dFrom.ToString("dd-MM-yyyy");
                dtStartDay.Text = sdFrom;

            }
        }

        private void rdoTrnfrIssueOld_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoTrnfrIssueOld.Checked == true)
            {
                txtTRRNo.Visible = true;
                lblTrnsIsu.Visible = true;
            }
            else
            {
                txtTRRNo.Visible = false;
                lblTrnsIsu.Visible = false;
            }
        }

        private void rdoSubstrWiseConsumNew_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoSubstrWiseConsumNew.Checked == true)
            {
                gbDateRange.Visible = true;
                lblSubstore.Visible = true;
                cboSubstore.Visible = true;

                lvlDate.Visible = true;
                lvlEndDate.Visible = true;
                lvlStartDate.Visible = true;
                cboDateType.Visible = true;
                dtStartDay.Visible = true;
                dtEndDay.Visible = true;
                dtEndDay.Enabled = true;
            }
            else
            {
                gbDateRange.Visible = false;
                lblSubstore.Visible = false;
                cboSubstore.Visible = false;

                lvlDate.Visible = false;
                lvlEndDate.Visible = false;
                lvlStartDate.Visible = false;
                cboDateType.Visible = false;
                dtStartDay.Visible = false;
                dtEndDay.Visible = false;
            }
        }

        private void rdoUniReREquested_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoUniReREquested.Checked == true)
            {
                gbDateRange.Visible = true;
              //  lblSubstore.Visible = true;
               // cboSubstore.Visible = true;
                txtMonth.Visible = true;
                lblMonth.Visible = true;
                lvlDate.Visible = true;
                lvlEndDate.Visible = true;
                lvlStartDate.Visible = true;
                cboDateType.Visible = true;
                dtStartDay.Visible = true;
                dtEndDay.Visible = true;
                dtEndDay.Enabled = true;
            }
            else
            {
                txtMonth.Visible = false;
                lblMonth.Visible = false;
                gbDateRange.Visible = false;
                lblSubstore.Visible = false;
                cboSubstore.Visible = false;

                lvlDate.Visible = false;
                lvlEndDate.Visible = false;
                lvlStartDate.Visible = false;
                cboDateType.Visible = false;
                dtStartDay.Visible = false;
                dtEndDay.Visible = false;
            }
        }

        private void rdoUniItemWiseEmp_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoUniItemWiseEmp.Checked == true)
            {
                gbDateRange.Visible = true;
                //  lblSubstore.Visible = true;
                // cboSubstore.Visible = true;
                txtMonth.Visible = false;
                lblMonth.Visible = false;
                lvlDate.Visible = true;
                lvlEndDate.Visible = true;
                lvlStartDate.Visible = true;
                cboDateType.Visible = true;
                dtStartDay.Visible = true;
                dtEndDay.Visible = true;
                dtEndDay.Enabled = true;
            }
            else
            {
                txtMonth.Visible = false;
                lblMonth.Visible = false;
                gbDateRange.Visible = false;
                lblSubstore.Visible = false;
                cboSubstore.Visible = false;

                lvlDate.Visible = false;
                lvlEndDate.Visible = false;
                lvlStartDate.Visible = false;
                cboDateType.Visible = false;
                dtStartDay.Visible = false;
                dtEndDay.Visible = false;
            }
        }

        private void rdo_emp_wise_req_stock_CheckedChanged(object sender, EventArgs e)
        {
            if (rdo_emp_wise_req_stock.Checked == true)
            {
                gbDateRange.Visible = true;
                //  lblSubstore.Visible = true;
                // cboSubstore.Visible = true;
                txtMonth.Visible = false;
                lblMonth.Visible = false;
                lvlDate.Visible = true;
                lvlEndDate.Visible = true;
                lvlStartDate.Visible = true;
                cboDateType.Visible = true;
                dtStartDay.Visible = true;
                dtEndDay.Visible = true;
                dtEndDay.Enabled = true;

            }
            else
            {
                txtMonth.Visible = false;
                lblMonth.Visible = false;
                gbDateRange.Visible = false;
                lblSubstore.Visible = false;
                cboSubstore.Visible = false;

                lvlDate.Visible = false;
                lvlEndDate.Visible = false;
                lvlStartDate.Visible = false;
                cboDateType.Visible = false;
                dtStartDay.Visible = false;
                dtEndDay.Visible = false;
                dtEndDay.Enabled = true;
            }
        }











    }

}
