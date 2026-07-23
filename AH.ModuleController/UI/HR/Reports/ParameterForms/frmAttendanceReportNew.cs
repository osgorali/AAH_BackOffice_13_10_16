using AH.DUtility;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AH.ModuleController.UI.HR.Reports.Viewer;

namespace AH.ModuleController.UI.HR.Reports.ParameterForms
{
    public partial class frmAttendanceReportNew : AH.Shared.UI.frmSmartFormReportStandard
    {
        HRSR.HRWSClient hmsSC = new HRSR.HRWSClient();
        public frmAttendanceReportNew()
        {
            InitializeComponent();
        }

        public void PunchReport()
        {
            frmReportViewer ofrmReportViewerHR = new frmReportViewer();
            ofrmReportViewerHR.selector = ViewerSelector.Punch;
            ofrmReportViewerHR.StartDate = Convert.ToDateTime(dtStartDate.Text);
            ofrmReportViewerHR.EndDate = Convert.ToDateTime(dtEndDate.Text);
            ofrmReportViewerHR.ReportSecondParameter = ofrmReportViewerHR.GetDateRange();
            ofrmReportViewerHR.strDeptGrp = cboDepartmentGroup.SelectedValue.ToString();
            ofrmReportViewerHR.strDept = cboDepartment.SelectedValue.ToString();
            ofrmReportViewerHR.strUnit = cboUnit.SelectedValue.ToString();
            ofrmReportViewerHR.strEmpID = txtEmpID.Text;
            ofrmReportViewerHR.Sdate = dtStartDate.Text.ToString();
            ofrmReportViewerHR.Edate = dtEndDate.Text.ToString();
            ofrmReportViewerHR.ViewReport();
        }
        public void MonthlyAttendanceSheet()
        {
            string strDrop = "";
            //if (raoDropListed.Checked==true)
            //{
            //    strDrop = "D";
            //}
            if (radQreport.Checked==true)
            {
                strDrop = "Q";
            }
            else
            {
                strDrop="N";
            }

            frmReportViewer ofrmReportViewerHR = new frmReportViewer();
            ofrmReportViewerHR.selector = ViewerSelector.MonthlyAttendanceNew;
            ofrmReportViewerHR.StartDate = Convert.ToDateTime(dtStartDate.Text);
            ofrmReportViewerHR.EndDate = Convert.ToDateTime(dtEndDate.Text);
            ofrmReportViewerHR.ReportSecondParameter = ofrmReportViewerHR.GetDateRange();
            ofrmReportViewerHR.strDeptGrp = cboDepartmentGroup.SelectedValue.ToString();
            ofrmReportViewerHR.strDept = cboDepartment.SelectedValue.ToString();
            ofrmReportViewerHR.strUnit = cboUnit.SelectedValue.ToString();
            ofrmReportViewerHR.strEmpID = txtEmpID.Text;
            ofrmReportViewerHR.Sdate = dtStartDate.Text.ToString();
            ofrmReportViewerHR.Edate = dtEndDate.Text.ToString();
            ofrmReportViewerHR.strDrop = strDrop;
            ofrmReportViewerHR.ViewReport();

            //frmReportViewer ofrmReportViewerHR = new frmReportViewer();
            //ofrmReportViewerHR.selector = ViewerSelector.MonthlyAttendanceNew;
            //ofrmReportViewerHR.StartDate = Convert.ToDateTime(dtStartDate.Text);
            //ofrmReportViewerHR.EndDate = Convert.ToDateTime(dtEndDate.Text);
            //ofrmReportViewerHR.ReportSecondParameter = ofrmReportViewerHR.GetDateRange();

            //ofrmReportViewerHR.strDeptGrp = cboDepartmentGroup.SelectedValue.ToString();
            //ofrmReportViewerHR.strDept = cboDepartment.SelectedValue.ToString();
            //ofrmReportViewerHR.strUnit = cboUnit.SelectedValue.ToString();
            //ofrmReportViewerHR.Sdate = dtStartDate.Text.ToString();
            //ofrmReportViewerHR.Edate = dtEndDate.Text.ToString();
            //ofrmReportViewerHR.ViewReport();
        }
        //public void MonthlyAttendanceReport()
        //{
        //    frmReportViewer ofrmReportViewerHR = new frmReportViewer();
        //    ofrmReportViewerHR.selector = ViewerSelector.MonthlyAttendance;
        //    ofrmReportViewerHR.StartDate = Convert.ToDateTime(dtStartDate.Text);
        //    ofrmReportViewerHR.EndDate = Convert.ToDateTime(dtEndDate.Text);
        //    ofrmReportViewerHR.ReportSecondParameter = ofrmReportViewerHR.GetDateRange();
        //    ofrmReportViewerHR.strEmpID = txtEmpID.Text.ToString();
        //    ofrmReportViewerHR.Sdate = dtStartDate.Text.ToString();
        //    ofrmReportViewerHR.Edate = dtEndDate.Text.ToString();
        //    ofrmReportViewerHR.ViewReport();
        //}
        public void DailyAbsentReport()
        {
            frmReportViewer ofrmReportViewerHR = new frmReportViewer();
            ofrmReportViewerHR.selector = ViewerSelector.DailyAttendanceStatus;
            ofrmReportViewerHR.StartDate = Convert.ToDateTime(dtStartDate.Text);
            ofrmReportViewerHR.EndDate = Convert.ToDateTime(dtEndDate.Text);
            ofrmReportViewerHR.ReportSecondParameter = ofrmReportViewerHR.GetDateRange();

            ofrmReportViewerHR.strDeptGrp = cboDepartmentGroup.SelectedValue.ToString();
            ofrmReportViewerHR.strDept = cboDepartment.SelectedValue.ToString();
            ofrmReportViewerHR.strUnit = cboUnit.SelectedValue.ToString();
            ofrmReportViewerHR.Sdate = dtStartDate.Text.ToString();
            ofrmReportViewerHR.Edate = dtEndDate.Text.ToString();
            ofrmReportViewerHR.Status = "Absent";
            ofrmReportViewerHR.strEmpID = txtEmpID.Text;
            ofrmReportViewerHR.ViewReport();
        }
        public void DailyLateReport()
        {
            frmReportViewer ofrmReportViewerHR = new frmReportViewer();
            ofrmReportViewerHR.selector = ViewerSelector.DailyAttendanceStatus;
            ofrmReportViewerHR.StartDate = Convert.ToDateTime(dtStartDate.Text);
            ofrmReportViewerHR.EndDate = Convert.ToDateTime(dtEndDate.Text);
            ofrmReportViewerHR.ReportSecondParameter = ofrmReportViewerHR.GetDateRange();

            ofrmReportViewerHR.strDeptGrp = cboDepartmentGroup.SelectedValue.ToString();
            ofrmReportViewerHR.strDept = cboDepartment.SelectedValue.ToString();
            ofrmReportViewerHR.strUnit = cboUnit.SelectedValue.ToString();
            ofrmReportViewerHR.Sdate = dtStartDate.Text.ToString();
            ofrmReportViewerHR.Edate = dtEndDate.Text.ToString();
            ofrmReportViewerHR.Status = "Late";
            ofrmReportViewerHR.strEmpID = txtEmpID.Text;
            ofrmReportViewerHR.ViewReport();
        }
        public void DailyLeaveReport()
        {
            frmReportViewer ofrmReportViewerHR = new frmReportViewer();
            ofrmReportViewerHR.selector = ViewerSelector.DailyAttendanceStatus;
            ofrmReportViewerHR.StartDate = Convert.ToDateTime(dtStartDate.Text);
            ofrmReportViewerHR.EndDate = Convert.ToDateTime(dtEndDate.Text);
            ofrmReportViewerHR.ReportSecondParameter = ofrmReportViewerHR.GetDateRange();

            ofrmReportViewerHR.strDeptGrp = cboDepartmentGroup.SelectedValue.ToString();
            ofrmReportViewerHR.strDept = cboDepartment.SelectedValue.ToString();
            ofrmReportViewerHR.strUnit = cboUnit.SelectedValue.ToString();
            ofrmReportViewerHR.Sdate = dtStartDate.Text.ToString();
            ofrmReportViewerHR.Edate = dtEndDate.Text.ToString();
            ofrmReportViewerHR.Status = "Leave";
            ofrmReportViewerHR.strEmpID = txtEmpID.Text;
            ofrmReportViewerHR.ViewReport();
        }

        public void DailyAbsentDetailReport()
        {
            frmReportViewer ofrmReportViewerHR = new frmReportViewer();
            ofrmReportViewerHR.selector = ViewerSelector.AttendanceStatusWithNumber;
            ofrmReportViewerHR.StartDate = Convert.ToDateTime(dtStartDate.Text);
            ofrmReportViewerHR.EndDate = Convert.ToDateTime(dtEndDate.Text);
            ofrmReportViewerHR.ReportSecondParameter = ofrmReportViewerHR.GetDateRange();

            ofrmReportViewerHR.strDeptGrp = cboDepartmentGroup.SelectedValue.ToString();
            ofrmReportViewerHR.strDept = cboDepartment.SelectedValue.ToString();
            ofrmReportViewerHR.strUnit = cboUnit.SelectedValue.ToString();
            ofrmReportViewerHR.Sdate = dtStartDate.Text.ToString();
            ofrmReportViewerHR.Edate = dtEndDate.Text.ToString();
            ofrmReportViewerHR.Status = "Absent";
            ofrmReportViewerHR.DateNumber = txtNumber.Text;
            ofrmReportViewerHR.strEmpID = txtEmpID.Text;
            ofrmReportViewerHR.ViewReport();
        }
        public void DailyLateDetailReport()
        {
            frmReportViewer ofrmReportViewerHR = new frmReportViewer();
            ofrmReportViewerHR.selector = ViewerSelector.AttendanceStatusWithNumber;
            ofrmReportViewerHR.StartDate = Convert.ToDateTime(dtStartDate.Text);
            ofrmReportViewerHR.EndDate = Convert.ToDateTime(dtEndDate.Text);
            ofrmReportViewerHR.ReportSecondParameter = ofrmReportViewerHR.GetDateRange();

            ofrmReportViewerHR.strDeptGrp = cboDepartmentGroup.SelectedValue.ToString();
            ofrmReportViewerHR.strDept = cboDepartment.SelectedValue.ToString();
            ofrmReportViewerHR.strUnit = cboUnit.SelectedValue.ToString();
            ofrmReportViewerHR.Sdate = dtStartDate.Text.ToString();
            ofrmReportViewerHR.Edate = dtEndDate.Text.ToString();
            ofrmReportViewerHR.Status = "Late";
            ofrmReportViewerHR.DateNumber = txtNumber.Text;
            ofrmReportViewerHR.strEmpID = txtEmpID.Text;
            ofrmReportViewerHR.ViewReport();
        }
        public void DailyLeaveDetailReport()
        {
            frmReportViewer ofrmReportViewerHR = new frmReportViewer();
            ofrmReportViewerHR.selector = ViewerSelector.AttendanceStatusWithNumber;
            ofrmReportViewerHR.StartDate = Convert.ToDateTime(dtStartDate.Text);
            ofrmReportViewerHR.EndDate = Convert.ToDateTime(dtEndDate.Text);
            ofrmReportViewerHR.ReportSecondParameter = ofrmReportViewerHR.GetDateRange();

            ofrmReportViewerHR.strDeptGrp = cboDepartmentGroup.SelectedValue.ToString();
            ofrmReportViewerHR.strDept = cboDepartment.SelectedValue.ToString();
            ofrmReportViewerHR.strUnit = cboUnit.SelectedValue.ToString();
            ofrmReportViewerHR.Sdate = dtStartDate.Text.ToString();
            ofrmReportViewerHR.Edate = dtEndDate.Text.ToString();
            ofrmReportViewerHR.Status = "Leave";
            ofrmReportViewerHR.DateNumber = txtNumber.Text;
            ofrmReportViewerHR.strEmpID = txtEmpID.Text;
            ofrmReportViewerHR.ViewReport();
        }
        public void RosterDutyReport()
        {
            frmReportViewer ofrmReportViewerHR = new frmReportViewer();
            ofrmReportViewerHR.selector = ViewerSelector.RosterDutyReport;
            ofrmReportViewerHR.StartDate = Convert.ToDateTime(dtStartDate.Text);
            ofrmReportViewerHR.EndDate = Convert.ToDateTime(dtEndDate.Text);
            ofrmReportViewerHR.ReportSecondParameter = ofrmReportViewerHR.GetDateRange();

            ofrmReportViewerHR.strDeptGrp = cboDepartmentGroup.SelectedValue.ToString();
            ofrmReportViewerHR.strDept = cboDepartment.SelectedValue.ToString();
            ofrmReportViewerHR.strUnit = cboUnit.SelectedValue.ToString();
            ofrmReportViewerHR.ViewReport();
        }

        private void frmAttendanceReportNew_Load(object sender, EventArgs e)
        {

            cboDepartmentType.DisplayMember = "Value";
            cboDepartmentType.ValueMember = "Key";
            cboDepartmentType.DataSource = new BindingSource(Utility.GetDeptTypes(), null);
            rdoPunchReport.Checked = true;
            cboDateType.SelectedIndex = 0;
            dtStartDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
            dtEndDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
        }

        private void cboDepartmentType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboDepartmentType.SelectedValue != null)
            {
                cboDepartmentGroup.DisplayMember = "Value";
                cboDepartmentGroup.ValueMember = "Key";
                cboDepartmentGroup.DataSource = new BindingSource(hmsSC.GetDeptGroupDicByType(cboDepartmentType.SelectedValue.ToString()), null);
            }
        }

        private void cboDepartmentGroup_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboDepartmentGroup.SelectedValue != null)
            {
                cboDepartment.DisplayMember = "Value";
                cboDepartment.ValueMember = "Key";
                cboDepartment.DataSource = new BindingSource(hmsSC.GetDepartmentsetupDic(null, cboDepartmentGroup.SelectedValue.ToString()), null);
            }
        }

        private void cboDepartment_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboDepartment.SelectedValue != null)
            {
                cboUnit.DisplayMember = "Value";
                cboUnit.ValueMember = "Key";
                cboUnit.DataSource = new BindingSource(Utility.VerifyDic(hmsSC.GetDeptUnitDic(cboDepartmentGroup.SelectedValue.ToString(), cboDepartment.SelectedValue.ToString())), null);
            }
        }

        private void cboDateType_SelectedIndexChanged(object sender, EventArgs e)
        {
            #region DateLogic
            DateTime _dateTo = DateTime.Parse(DateTime.Now.ToString());
            string sTo = _dateTo.ToString("dd-MM-yyyy");
            dtEndDate.Text = sTo;
            if (cboDateType.Text == "Date Range")
            {
                dtStartDate.Text = "";
                dtEndDate.Text = "";
            }
            else if (cboDateType.Text == "Today")
            {
                DateTime _dFrom = _dateTo.AddDays(0);
                string sdFrom = _dFrom.ToString("dd-MM-yyyy");
                dtStartDate.Text = sdFrom;
            }
            else if (cboDateType.Text == "Last One Week")
            {
                DateTime _dFrom = _dateTo.AddDays(-7);
                string sdFrom = _dFrom.ToString("dd-MM-yyyy");
                dtStartDate.Text = sdFrom;
            }

            else if (cboDateType.Text == "Last One Month")
            {
                DateTime _dFrom = _dateTo.AddDays(-30);
                string sdFrom = _dFrom.ToString("dd-MM-yyyy");
                dtStartDate.Text = sdFrom;
            }

            else if (cboDateType.Text == "Last Three Month")
            {
                DateTime _dFrom = _dateTo.AddMonths(-3);
                string sdFrom = _dFrom.ToString("dd-MM-yyyy");
                dtStartDate.Text = sdFrom;
            }

            else if (cboDateType.Text == "Last Six Month")
            {
                DateTime _dFrom = _dateTo.AddMonths(-6);
                string sdFrom = _dFrom.ToString("dd-MM-yyyy");
                dtStartDate.Text = sdFrom;
            }
            else if (cboDateType.Text == "Last One Year")
            {
                DateTime _dFrom = _dateTo.AddYears(-1);
                string sdFrom = _dFrom.ToString("dd-MM-yyyy");
                dtStartDate.Text = sdFrom;
            }
            #endregion
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            //////////////Daily Attendance//////////////////////////////
            if (rdoPunchReport.Checked == true)
            {
                if (cboDateType.Text != "" && dtStartDate.Text != "  /  /" && dtEndDate.Text != "  /  /")
                {
                    PunchReport();
                }
                else
                    MessageBox.Show("You must have to give date range");
            }
            //////////////////////////////////////////////////////////

            ////////////////Monthly Attendance Sheet//////////////////////////////
            else if (rdoMonthlyAttendanceSheet.Checked == true)
            {
                if (cboDateType.Text != "" && dtStartDate.Text != "  /  /" && dtEndDate.Text != "  /  /")
                {
                    DateTime startdate = DateTime.Parse(dtStartDate.Text);
                    DateTime enddate = startdate.AddDays(+30);

                    if (DateTime.Parse(dtEndDate.Text) > enddate )
                    {
                        MessageBox.Show("end date exits one month date range");
                        string sdEndDate = enddate.ToString("dd/MM/yyyy");
                        dtEndDate.Text = sdEndDate;
                        MonthlyAttendanceSheet();
                    }
                    else
                    {
                        MonthlyAttendanceSheet();
                    }
                }
                else
                    MessageBox.Show("You must have to give date range");
            }

            else if (radQreport.Checked == true)
            {
                if (cboDateType.Text != "" && dtStartDate.Text != "  /  /" && dtEndDate.Text != "  /  /")
                {
                    DateTime startdate = DateTime.Parse(dtStartDate.Text);
                    DateTime enddate = startdate.AddDays(+30);

                    if (DateTime.Parse(dtEndDate.Text) > enddate)
                    {
                        MessageBox.Show("end date exits one month date range");
                        string sdEndDate = enddate.ToString("dd/MM/yyyy");
                        dtEndDate.Text = sdEndDate;
                        MonthlyAttendanceSheet();
                    }
                    else
                    {
                        MonthlyAttendanceSheet();
                    }
                }
                else
                    MessageBox.Show("You must have to give date range");
            }

            else if (raoDropListed.Checked == true)
            {
                if (cboDateType.Text != "" && dtStartDate.Text != "  /  /" && dtEndDate.Text != "  /  /")
                {
                    DropListPunchReport();
                }
                else
                    MessageBox.Show("You must have to give date range");
            }
            ////////////////////////////////////////////////////////////

           ////////////////Leave Report//////////////////////////////
            else if (rdoAbsent.Checked == true)
            {
                if (cboDateType.Text != "" && dtStartDate.Text != "  /  /" && dtEndDate.Text != "  /  /")
                {
                    DailyAbsentReport();
                }
                else
                    MessageBox.Show("You must have to give date range");
            }

            ////////////////////////////////////////////////////////////

            ////////////////Leave Report//////////////////////////////
            else if (rdoLeave.Checked == true)
            {
                if (cboDateType.Text != "" && dtStartDate.Text != "  /  /" && dtEndDate.Text != "  /  /")
                {
                    DailyLeaveReport();
                }
                else
                    MessageBox.Show("You must have to give date range");
            }

            ////////////////////////////////////////////////////////////

           
                
            ////////////////Late Report//////////////////////////////
            else if (rdoLate.Checked == true)
            {
                if (cboDateType.Text != "" && dtStartDate.Text != "  /  /" && dtEndDate.Text != "  /  /")
                {
                    DailyLateReport();
                }
                else
                    MessageBox.Show("You must have to give date range");
            }

             ////////////////Absent Report//////////////////////////////
            else if (rdoAbsentDetail.Checked == true)
            {
                if (cboDateType.Text != "" && dtStartDate.Text != "  /  /" && dtEndDate.Text != "  /  /")
                {
                    DailyAbsentDetailReport();
                }
                else
                    MessageBox.Show("You must have to give date range");
            }
            ////////////////////////////////////////////////////////////

             ////////////////Absent Report//////////////////////////////
            else if (rdoLeaveDetail.Checked == true)
            {
                if (cboDateType.Text != "" && dtStartDate.Text != "  /  /" && dtEndDate.Text != "  /  /")
                {
                    DailyLeaveDetailReport();
                }
                else
                    MessageBox.Show("You must have to give date range");
            }
            ////////////////////////////////////////////////////////////
            ////////////////Absent Report//////////////////////////////
            else if (rdoLateDetail.Checked == true)
            {
                if (cboDateType.Text != "" && dtStartDate.Text != "  /  /" && dtEndDate.Text != "  /  /")
                {
                    DailyLateDetailReport();
                }
                else
                    MessageBox.Show("You must have to give date range");
            }
            ////////////////////////////////////////////////////////////
            ////////////////////////////////////////////////////////////

            ///////////////Monthly Attendance///////////////////////////
            //if (rdoMonthAttn.Checked == true)
            //{
            //    if (txtEmpID.Text == "")
            //    {
            //        MessageBox.Show("Please Povide a Valid Employee ID");
            //        txtEmpID.Focus();
            //        return;
            //    }
            //    if (txtEmpID.Text != "")
            //    {
            //        if (cboDateType.Text != "")
            //        {
            //            MonthlyAttendanceReport();
            //        }
            //        else
            //            MessageBox.Show("You must Have to Give Date Range");
            //    }
            //}
            ////////////////////////////////////////////////////////////

            ////////////////////Daily Absent////////////////////////////

            //if (rdoDailyAbsent.Checked == true)
            //{
            //    if (cboDateType.Text != "")
            //    {
            //        if (rdoAll.Checked == false && rdoDeptGrp.Checked == false && rdoDept.Checked == false && rdoGrpDeptUnit.Checked == false)
            //        {
            //            MessageBox.Show("Please Select a Type From Select Options");
            //            return;
            //        }
            //        DailyAbsentReport();
            //    }
            //    else
            //        MessageBox.Show("You must Have to Give Date Range");
            //}
            /////////////////////////////////////////////////////////////

            ////////////////Daily Late//////////////////////////////////

            //if (rdoDailyLate.Checked == true)
            //{
            //    if (cboDateType.Text != "")
            //    {
            //        if (rdoAll.Checked == false && rdoDeptGrp.Checked == false && rdoDept.Checked == false && rdoGrpDeptUnit.Checked == false)
            //        {
            //            MessageBox.Show("Please Select a Type From Select Options");
            //            return;
            //        }
            //        DailyLateReport();
            //    }
            //    else
            //        MessageBox.Show("You must Have to Give Date Range");
            //}
            ///////////////////////////////////////////////////////////

            ///////////////////////Daily Leave////////////////////////
            //if (rdoDailyLeave.Checked == true)
            //{
            //    if (cboDateType.Text != "")
            //    {
            //        if (rdoAll.Checked == false && rdoDeptGrp.Checked == false && rdoDept.Checked == false && rdoGrpDeptUnit.Checked == false)
            //        {
            //            MessageBox.Show("Please Select a Type From Select Options");
            //            return;
            //        }
            //        DailyLeaveReport();
            //    }
            //    else
            //        MessageBox.Show("You must Have to Give Date Range");
            //}

            //////////////////////////////////////////////////////////

            ////////////////////Roster Duty////////////////////////////

            //if (rdoRosterDuty.Checked == true)
            //{
            //    if (cboDateType.Text != "")
            //    {
            //        if (rdoAll.Checked == false && rdoDeptGrp.Checked == false && rdoDept.Checked == false && rdoGrpDeptUnit.Checked == false)
            //        {
            //            MessageBox.Show("Please Select a Type From Select Options");
            //            return;
            //        }
            //        RosterDutyReport();
            //    }
            //    else
            //        MessageBox.Show("You must Have to Give Date Range");
            //}

            /////////////////////////////////////////////////////////////
        }

        private void DropListPunchReport()
        {
            frmReportViewer ofrmReportViewerHR = new frmReportViewer();
            ofrmReportViewerHR.selector = ViewerSelector.DropListPunch;
            ofrmReportViewerHR.StartDate = Convert.ToDateTime(dtStartDate.Text);
            ofrmReportViewerHR.EndDate = Convert.ToDateTime(dtEndDate.Text);
            ofrmReportViewerHR.ReportSecondParameter = ofrmReportViewerHR.GetDateRange();
            ofrmReportViewerHR.strDeptGrp = cboDepartmentGroup.SelectedValue.ToString();
            ofrmReportViewerHR.strDept = cboDepartment.SelectedValue.ToString();
            ofrmReportViewerHR.strUnit = cboUnit.SelectedValue.ToString();
            ofrmReportViewerHR.strEmpID = txtEmpID.Text;
            ofrmReportViewerHR.Sdate = dtStartDate.Text.ToString();
            ofrmReportViewerHR.Edate = dtEndDate.Text.ToString();
            ofrmReportViewerHR.ViewReport();
        }

     

      

        private void smartRadioButton4_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Wait ... Under Construction...");

        }

        private void radQreport_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void rdoPunchReport_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void gbDept_Enter(object sender, EventArgs e)
        {

        }

    }
}
