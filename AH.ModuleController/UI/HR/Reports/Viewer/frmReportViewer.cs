using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AH.ModuleController.UI.HR.Reports.ReportUI;
using CrystalDecisions.CrystalReports.Engine;
using AH.ModuleController.HRSR;
using AH.DUtility;


namespace AH.ModuleController.UI.HR.Reports.Viewer
{
    public partial class frmReportViewer : Form
    {
        private Boolean isPrintDirect = false;
        private String reportTitle = "";
        private String secondParameter = "";
        public ViewerSelector selector;
        public string strDrop;
        public String ReportTitle { set { reportTitle = value; } get { return reportTitle; } }
        public String ReportSecondParameter { set { secondParameter = value; } get { return secondParameter; } }
        public DateTime StartDate { set; get; }
        public DateTime EndDate { set; get; }
        private DateTime tmpSdt;
        private DateTime tmpEdt;
        public string Sdate { set; get; }
        public string Edate { set; get; }
        public string PatientNo { set; get; }
        public string WhereCondition { set; get; }
        public string strParam { set; get; }
        public string strParam1 { set; get; }
        public string strParam2 { set; get; }
        public string strParam3 { set; get; }
        public string strParam4 { set; get; }
        public string strImage { set; get; }
        public string strDeptType { set; get; }
        public string strDept { set; get; }
        public string strDesignation { set; get; }
        public string strDeptGrp { set; get; }
        public string strUnit { set; get; }
        public string strMonth { set; get; }
        public string strEmpID { set; get; }
        public string strAttendanceDate { set; get; }
        public string Mode { set; get; }
        public string strYear { set; get; }
        public string strHeading { set; get; }
        public string strDropType { set; get; }
        public string Status { get; set; }
        public string DateNumber { get; set; }
        public string strEmpType;

#region Date
        public string StartMonth { get; set; }
        public string EndMonth { get; set; }
        public string D1 { get; set; }
        public string D2 { get; set; }
        public string D3 { get; set; }
        public string D4 { get; set; }
        public string D5 { get; set; }
        public string D6 { get; set; }
        public string D7 { get; set; }
        public string D8 { get; set; }
        public string D9 { get; set; }
        public string D10 { get; set; }

        public string D11 { get; set; }
        public string D12 { get; set; }
        public string D13 { get; set; }
        public string D14 { get; set; }
        public string D15 { get; set; }
        public string D16 { get; set; }
        public string D17 { get; set; }
        public string D18 { get; set; }
        public string D19 { get; set; }
        public string D20 { get; set; }

        public string D21 { get; set; }
        public string D22 { get; set; }
        public string D23 { get; set; }
        public string D24 { get; set; }
        public string D25 { get; set; }
        public string D26 { get; set; }
        public string D27 { get; set; }
        public string D28 { get; set; }
        public string D29 { get; set; }
        public string D30 { get; set; }
        public string D31 { get; set; }

#endregion Date
        public string strSignature { set; get; }
        ReportDocument rpt1;
        HRSR.HRWSClient hmcSC = new HRSR.HRWSClient();

        public frmReportViewer()
        {
            InitializeComponent();
        }
        public frmReportViewer(Boolean isPrintDirect)
            : this()
        {
            this.isPrintDirect = isPrintDirect;
        }

        public string GetDateRange()
        {
            return StartDate.ToString("dd-MM-yyyy") + "    To    " + EndDate.ToString("dd-MM-yyyy");
        }

        private void InitialiseLabels(ReportDocument rpt)
        {

            ((TextObject)rpt.ReportDefinition.ReportObjects["txtCompanyName"]).Text = Utility.GetCompanyName;
            ((TextObject)rpt.ReportDefinition.ReportObjects["txtCompanyAddress"]).Text = Utility.GetCompanyAddress;
            ((TextObject)rpt.ReportDefinition.ReportObjects["txtCompanyEmail"]).Text = Utility.GetCompanyEmail;
            ((TextObject)rpt.ReportDefinition.ReportObjects["txtCompanyPhone"]).Text = Utility.GetCompanyPhone;
            ((TextObject)rpt.ReportDefinition.ReportObjects["txtIT"]).Text = Utility.GetITDvnMsg;
            ((TextObject)rpt.ReportDefinition.ReportObjects["txtCompanyWeb"]).Text = Utility.GetCompanyWeb;
            if (ReportTitle != "")
            {
                ((TextObject)rpt.ReportDefinition.ReportObjects["txtReportTitle"]).Text = this.ReportTitle;
            }
            if (ReportSecondParameter != "")
            {
                ((TextObject)rpt.ReportDefinition.ReportObjects["txtSecondParameter"]).Text = this.secondParameter;
            }
            else
            {
                rpt.ReportDefinition.ReportObjects["txtSecondParameter"].ObjectFormat.EnableSuppress = true;
            }
            //rpt.SetParameterValue("test", "ff");
        }

        private void ShowReport(CrystalDecisions.CrystalReports.Engine.ReportDocument rpt, Boolean isDirectPrint, string strimage = "", string strSignature = "")
        {
            if (isDirectPrint == true)
            {
                rpt.PrintOptions.PaperSize = CrystalDecisions.Shared.PaperSize.PaperA4;
                rpt.PrintToPrinter(1, false, 0, 0);
            }
            else
            {
                this.Show();
                if (strimage != "")
                {
                    if (strimage == null)
                    {
                        return;
                    }
                    else
                    {
                        rpt.SetParameterValue("x", strimage);
                    }
                }
                if (strSignature != "")
                {
                    if (strSignature == null)
                    {
                        return;
                    }
                    else
                    {
                        rpt.SetParameterValue("y", strSignature);
                    }
                }
            }
        }

        public void ViewReport()
        {
            try
            {
                this.crystalReportViewer1.Cursor = Cursors.WaitCursor;
                this.crystalReportViewer1.RefreshReport();
                switch (selector)
                {

                  

                        ///////////////////////////////////// Attendance Report New////////////////////////////

                    case ViewerSelector.Punch:
                        rptPunchReport oPunchReport = new rptPunchReport();
                        rpt1 = (ReportDocument)oPunchReport;
                        InitialiseLabels(rpt1);
                        rpt1.SetDataSource(hmcSC.GetPunchdata(Sdate, Edate, strDeptGrp, strDept, strUnit, strEmpID));
                        rpt1.SetParameterValue("txtSecond", "Daily Attendance " + Sdate + " to " + Edate);
                        crystalReportViewer1.ReportSource = rpt1;
                        ShowReport(rpt1, this.isPrintDirect, "", "");
                        break;
                        ///////////////////////////////////// drop list Report New////////////////////////////

                    case ViewerSelector.DropListPunch:
                        rptPunchReport oDropPunchReport = new rptPunchReport();
                        rpt1 = (ReportDocument)oDropPunchReport;
                        InitialiseLabels(rpt1);
                        rpt1.SetDataSource(hmcSC.GetDropListAttn(Sdate, Edate, strDeptGrp, strDept, strUnit, strEmpID));
                        rpt1.SetParameterValue("txtSecond", "Daily Attendance " + Sdate + " to " + Edate);
                        crystalReportViewer1.ReportSource = rpt1;
                        ShowReport(rpt1, this.isPrintDirect, "", "");
                        break;

                    case ViewerSelector.MonthlyAttendanceNew:
                        //rptMonthlyAttendance oMonthlyAttdance = new rptMonthlyAttendance();
                        rptMonthlyAttendanceNew oMonthlyAttdance = new rptMonthlyAttendanceNew();
                        rpt1 = (ReportDocument)oMonthlyAttdance;
                        InitialiseLabels(rpt1);
                        DateTextValueAssign(rpt1);
                        rpt1.SetDataSource(hmcSC.GetMonthlyAttendaceNew(Sdate, Edate, strDeptGrp, strDept, strUnit, strEmpID, strDrop));
                        rpt1.SetParameterValue("txtSecond", "Monthly Attendance " + Sdate + " to " + Edate);
                        crystalReportViewer1.ReportSource = rpt1;
                        ShowReport(rpt1, this.isPrintDirect, "", "");
                        break;

 		

                    case ViewerSelector.RosterDutyReport:
                            rptRosterDuty oRosterDuty = new rptRosterDuty();
                            rpt1 = (ReportDocument)oRosterDuty;
                            InitialiseLabels(rpt1);
                            rpt1.SetDataSource(hmcSC.GetRosterDutyForReport(Mode, strYear, strMonth, strDeptGrp, strDept, strUnit));
                            crystalReportViewer1.ReportSource = rpt1;
                            ShowReport(rpt1, this.isPrintDirect, "", "");
                            break;

                    case ViewerSelector.DutyRosterUnitWiseReport:
                            rptDutyRosterUnitWise oDutyRosterUnitWise = new rptDutyRosterUnitWise();
                            rpt1 = (ReportDocument)oDutyRosterUnitWise;
                            InitialiseLabels(rpt1);
                            rpt1.SetDataSource(hmcSC.GetDutyRosterUnitWiseReport(strYear, strMonth, strUnit));
                            crystalReportViewer1.ReportSource = rpt1;
                            ShowReport(rpt1, this.isPrintDirect, "", "");
                            break;

                    case ViewerSelector.leaveReport:
                            rptEmpLv olvs = new rptEmpLv();
                            rpt1 = (ReportDocument)olvs;
                            InitialiseLabels(rpt1);
                            rpt1.SetDataSource(hmcSC.GetEmployeeLeaveDetails(strYear, strEmpID));
                            crystalReportViewer1.ReportSource = rpt1;
                            ShowReport(rpt1, this.isPrintDirect, "", "");
                            break;

                    case ViewerSelector.LvAppListSVHOD:
                            rptLeaveAppListforSVHOD LvAppListHR2 = new rptLeaveAppListforSVHOD();
                            List<LeaveRO> app2 = hmcSC.GETLeaveAppListForRpt(strEmpType, strEmpID, strUnit, 1, Sdate, Edate).ToList();
                            if (app2.Count > 0)
                            {
                                rpt1 = (ReportDocument)LvAppListHR2;
                                InitialiseLabels(rpt1);
                                rpt1.SetDataSource(app2);
                                crystalReportViewer1.ReportSource = rpt1;
                                ShowReport(rpt1, this.isPrintDirect, "", "");
                            }
                            else
                                MessageBox.Show("No Record Found!!!", Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Information);
                            break;

                    case ViewerSelector.AttnAppListSVHOD:
                            rptAttnAppListforSVHOD AttnAppListHR2 = new rptAttnAppListforSVHOD();
                            List<Attendence> apps2 = hmcSC.GetAttnAppListForRpt(strEmpType, strEmpID, strUnit, 1, Sdate, Edate).ToList();
                            if (apps2.Count > 0)
                            {
                                rpt1 = (ReportDocument)AttnAppListHR2;
                                InitialiseLabels(rpt1);
                                rpt1.SetDataSource(apps2);
                                crystalReportViewer1.ReportSource = rpt1;
                                ShowReport(rpt1, this.isPrintDirect, "", "");
                            }
                            else
                                MessageBox.Show("No Record Found!!!", Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Information);
                            break;


                  
                }

                this.crystalReportViewer1.Cursor = Cursors.Arrow;
                crystalReportViewer1.MaximumSize.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }

        public void DateTextValueAssign(ReportDocument rpt)
        {
            tmpSdt = StartDate;
            tmpEdt = EndDate;
            #region assign

            ((TextObject)rpt.ReportDefinition.ReportObjects["TextStartMonth"]).Text = mnthDetect(tmpSdt);
            ((TextObject)rpt.ReportDefinition.ReportObjects["TextEndMonth"]).Text = mnthDetect(tmpEdt);

            ((TextObject)rpt.ReportDefinition.ReportObjects["TextD1"]).Text = dtsplit(tmpSdt);
            ((TextObject)rpt.ReportDefinition.ReportObjects["TextD2"]).Text = dtsplit(tmpSdt);
            ((TextObject)rpt.ReportDefinition.ReportObjects["TextD3"]).Text = dtsplit(tmpSdt);
            ((TextObject)rpt.ReportDefinition.ReportObjects["TextD4"]).Text = dtsplit(tmpSdt);
            ((TextObject)rpt.ReportDefinition.ReportObjects["TextD5"]).Text = dtsplit(tmpSdt);
            ((TextObject)rpt.ReportDefinition.ReportObjects["TextD6"]).Text = dtsplit(tmpSdt);
            ((TextObject)rpt.ReportDefinition.ReportObjects["TextD7"]).Text = dtsplit(tmpSdt);
            ((TextObject)rpt.ReportDefinition.ReportObjects["TextD8"]).Text = dtsplit(tmpSdt);
            ((TextObject)rpt.ReportDefinition.ReportObjects["TextD9"]).Text = dtsplit(tmpSdt);
            ((TextObject)rpt.ReportDefinition.ReportObjects["TextD10"]).Text = dtsplit(tmpSdt);

            ((TextObject)rpt.ReportDefinition.ReportObjects["TextD11"]).Text = dtsplit(tmpSdt);
            ((TextObject)rpt.ReportDefinition.ReportObjects["TextD12"]).Text = dtsplit(tmpSdt);
            ((TextObject)rpt.ReportDefinition.ReportObjects["TextD13"]).Text = dtsplit(tmpSdt);
            ((TextObject)rpt.ReportDefinition.ReportObjects["TextD14"]).Text = dtsplit(tmpSdt);
            ((TextObject)rpt.ReportDefinition.ReportObjects["TextD15"]).Text = dtsplit(tmpSdt);
            ((TextObject)rpt.ReportDefinition.ReportObjects["TextD16"]).Text = dtsplit(tmpSdt);
            ((TextObject)rpt.ReportDefinition.ReportObjects["TextD17"]).Text = dtsplit(tmpSdt);
            ((TextObject)rpt.ReportDefinition.ReportObjects["TextD18"]).Text = dtsplit(tmpSdt);
            ((TextObject)rpt.ReportDefinition.ReportObjects["TextD19"]).Text = dtsplit(tmpSdt);
            ((TextObject)rpt.ReportDefinition.ReportObjects["TextD20"]).Text = dtsplit(tmpSdt);

            ((TextObject)rpt.ReportDefinition.ReportObjects["TextD21"]).Text = dtsplit(tmpSdt);
            ((TextObject)rpt.ReportDefinition.ReportObjects["TextD22"]).Text = dtsplit(tmpSdt);
            ((TextObject)rpt.ReportDefinition.ReportObjects["TextD23"]).Text = dtsplit(tmpSdt);
            ((TextObject)rpt.ReportDefinition.ReportObjects["TextD24"]).Text = dtsplit(tmpSdt);
            ((TextObject)rpt.ReportDefinition.ReportObjects["TextD25"]).Text = dtsplit(tmpSdt);
            ((TextObject)rpt.ReportDefinition.ReportObjects["TextD26"]).Text = dtsplit(tmpSdt);
            ((TextObject)rpt.ReportDefinition.ReportObjects["TextD27"]).Text = dtsplit(tmpSdt);
            ((TextObject)rpt.ReportDefinition.ReportObjects["TextD28"]).Text = dtsplit(tmpSdt);
            ((TextObject)rpt.ReportDefinition.ReportObjects["TextD29"]).Text = dtsplit(tmpSdt);
            ((TextObject)rpt.ReportDefinition.ReportObjects["TextD30"]).Text = dtsplit(tmpSdt);
            ((TextObject)rpt.ReportDefinition.ReportObjects["TextD31"]).Text = dtsplit(tmpSdt);
            #endregion Assign
        }
        public string mnthDetect(DateTime dt)
        {
            string Month = "";

            string dateStr = dt.ToString("MMMM dd, yyyy");
            string tmpSmnt = dateStr.Substring(0, 3);
            Month = tmpSmnt;

            return Month;
        }

        public string dtsplit(DateTime tmp)
        {
            string dt = "00";

            string dateStr = tmp.ToString("dd/MM/yyyy");
            string tempDate = dateStr.Substring(0, 2);
            dt = tempDate;

            tmpSdt = tmp.AddDays(+1);

            return dt;
        }

    }
}
