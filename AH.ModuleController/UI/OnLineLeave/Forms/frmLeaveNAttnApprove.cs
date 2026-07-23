using AH.DUtility;
using AH.ModuleController.HRSR;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AH.ModuleController.UI.OnLineLeave.Forms
{
    public partial class frmLeaveNAttnApprove : AH.Shared.UI.frmSmartFormStandard
    {
        HRSR.HRWSClient hmsSC = new HRSR.HRWSClient();
        private string empType = "";
        private string type = "";
        public frmLeaveNAttnApprove(string typeGot)
        {
            InitializeComponent();
            this.type = typeGot;
        }

        private void frmLeaveNAttnApprove_Load(object sender, EventArgs e)
        {
            FormatdgvLeaveList();
            FormatdgvAttnAppList();

            empType = hmsSC.GETEmpTypeFrPortal(Utility.UserId);

            if (empType == "2" || empType == "3")
            {
                dgvLeaveList.ClearSelection();
                loadLeaveListData();
                loadAttnListData();
                if(type =="A")
                {
                    tabLvNAttn.SelectedIndex = 1;
                }
                if(type =="L")
                {
                    tabLvNAttn.SelectedIndex = 0;
                }
            }
            else
            {
                tabLvNAttn.Visible = false;
                btnShowReport.Visible = false;
            }
        }

        private void FormatdgvAttnAppList()
        {
            dgvAttnAppList.RowHeadersVisible = false;
            dgvAttnAppList.AutoGenerateColumns = false;
            dgvAttnAppList.AllowUserToAddRows = false;
            dgvAttnAppList.MultiSelect = false;
            dgvAttnAppList.DefaultCellStyle.Font = new Font("Tahoma", 9);
            dgvAttnAppList.ColumnHeadersDefaultCellStyle.Font = new Font("Tahoma", 9, FontStyle.Bold);
            dgvAttnAppList.RowTemplate.Height = 35;
            dgvAttnAppList.ColumnCount = 11;

            dgvAttnAppList.Columns[0].Name = "Serial";
            dgvAttnAppList.Columns[0].Width = 0;
            dgvAttnAppList.Columns[0].Visible = false;

            dgvAttnAppList.Columns[1].Name = "Emp ID";
            dgvAttnAppList.Columns[1].Width = 45;
            dgvAttnAppList.Columns[1].ReadOnly = true;

            dgvAttnAppList.Columns[2].Name = "Name";
            dgvAttnAppList.Columns[2].Width = 230;
            dgvAttnAppList.Columns[2].ReadOnly = true;

            dgvAttnAppList.Columns[3].Name = "Year";
            dgvAttnAppList.Columns[3].ReadOnly = true;
            dgvAttnAppList.Columns[3].Width = 40;

            dgvAttnAppList.Columns[4].Name = "Attendance Date";
            dgvAttnAppList.Columns[4].ReadOnly = true;
            dgvAttnAppList.Columns[4].Width = 100;

            dgvAttnAppList.Columns[5].Name = "Attendance InTime";
            dgvAttnAppList.Columns[5].ReadOnly = true;
            dgvAttnAppList.Columns[5].Width = 90;

            dgvAttnAppList.Columns[6].Name = "Attendance OutTime";
            dgvAttnAppList.Columns[6].ReadOnly = true;
            dgvAttnAppList.Columns[6].Width = 90;

            dgvAttnAppList.Columns[7].Name = "Working Hours";
            dgvAttnAppList.Columns[7].ReadOnly = true;
            dgvAttnAppList.Columns[7].Width = 90;

            dgvAttnAppList.Columns[8].Name = "Reason of Attendance Application";
            dgvAttnAppList.Columns[8].ReadOnly = true;
            dgvAttnAppList.Columns[8].Width = 210;

            dgvAttnAppList.Columns[9].Name = "Application Date";
            dgvAttnAppList.Columns[9].ReadOnly = true;
            dgvAttnAppList.Columns[9].Width = 98;

            dgvAttnAppList.Columns[10].Name = "Supervisor Approval";
            dgvAttnAppList.Columns[10].ReadOnly = true;
            dgvAttnAppList.Columns[10].Width = 185;

            dgvAttnAppList.Columns.Add(CreateGridColumnButtonFormat1("Attendance Report", "Attendance Report", "Attendance Report", 150, Color.Purple));
            dgvAttnAppList.Columns.Add(CreateGridColumnButtonFormat1("Approve", "Approve", "Approve", 80, Color.DarkGreen));
            dgvAttnAppList.Columns.Add(CreateGridColumnButtonFormat1("Reject", "Reject", "Reject", 70, Color.Crimson));
        }

        private void FormatdgvLeaveList()
        { 
            dgvLeaveList.RowHeadersVisible = false;
            dgvLeaveList.AutoGenerateColumns = false;
            dgvLeaveList.AllowUserToAddRows = false;
            dgvLeaveList.MultiSelect = false;
            dgvLeaveList.DefaultCellStyle.Font = new Font("Tahoma", 9);
            dgvLeaveList.ColumnHeadersDefaultCellStyle.Font = new Font("Tahoma", 9, FontStyle.Bold);
            dgvLeaveList.RowTemplate.Height = 35;
            dgvLeaveList.ColumnCount = 14;

            dgvLeaveList.Columns[0].Name = "Serial";
            dgvLeaveList.Columns[0].Width = 0;
            dgvLeaveList.Columns[0].Visible = false;

            dgvLeaveList.Columns[1].Name = "Emp ID";
            dgvLeaveList.Columns[1].Width = 45;
            dgvLeaveList.Columns[1].ReadOnly = true;

            dgvLeaveList.Columns[2].Name = "Name";
            dgvLeaveList.Columns[2].Width = 200;
            dgvLeaveList.Columns[2].ReadOnly = true;

            dgvLeaveList.Columns[3].Name = "Year";
            dgvLeaveList.Columns[3].ReadOnly = true;
            dgvLeaveList.Columns[3].Width = 37;

            dgvLeaveList.Columns[4].Name = "Leave Type";
            dgvLeaveList.Columns[4].Visible = false;

            dgvLeaveList.Columns[5].Name = "Leave Type";
            dgvLeaveList.Columns[5].ReadOnly = true;
            dgvLeaveList.Columns[5].Width = 95;

            dgvLeaveList.Columns[6].Name = "Leave Start";
            dgvLeaveList.Columns[6].ReadOnly = true;
            dgvLeaveList.Columns[6].Width = 85;

            dgvLeaveList.Columns[7].Name = "Leave End";
            dgvLeaveList.Columns[7].ReadOnly = true;
            dgvLeaveList.Columns[7].Width = 85;

            dgvLeaveList.Columns[8].Name = "Days";
            dgvLeaveList.Columns[8].ReadOnly = true;
            dgvLeaveList.Columns[8].Width = 40;

            dgvLeaveList.Columns[9].Name = "Leave Cause";
            dgvLeaveList.Columns[9].ReadOnly = true;
            dgvLeaveList.Columns[9].Width = 150;

            dgvLeaveList.Columns[10].Name = "Address";
            dgvLeaveList.Columns[10].ReadOnly = true;
            dgvLeaveList.Columns[10].Width = 150;

            dgvLeaveList.Columns[11].Name = "Contact Number";
            dgvLeaveList.Columns[11].ReadOnly = true;
            dgvLeaveList.Columns[11].Width = 90;

            dgvLeaveList.Columns[12].Name = "Application Date";
            dgvLeaveList.Columns[12].ReadOnly = true;
            dgvLeaveList.Columns[12].Width = 85;

            dgvLeaveList.Columns[13].Name = "Supervisor Approval";
            dgvLeaveList.Columns[13].ReadOnly = true;
            dgvLeaveList.Columns[13].Width = 185;

            dgvLeaveList.Columns.Add(CreateGridColumnButtonFormat1("Leave Report", "Leave Report", "Leave Report", 100, Color.Purple));
            dgvLeaveList.Columns.Add(CreateGridColumnButtonFormat1("Approve", "Approve", "Approve", 70, Color.DarkGreen));
            dgvLeaveList.Columns.Add(CreateGridColumnButtonFormat1("Reject", "Reject", "Reject", 60, Color.Crimson));

        }

        public DataGridViewButtonColumn CreateGridColumnButtonFormat1(string name, string buttonText, string headerTest, int width, Color color)
        {
            DataGridViewButtonColumn oButton = new DataGridViewButtonColumn();
            oButton.HeaderText = headerTest;
            oButton.Name = name;
            oButton.Text = buttonText;
            oButton.DefaultCellStyle.BackColor = color;
            oButton.DefaultCellStyle.ForeColor = Color.White;
            oButton.DefaultCellStyle.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            oButton.Width = width;
            oButton.UseColumnTextForButtonValue = true;
            return oButton;
        }
      
        private void loadLeaveListData()
        {
            dgvLeaveList.Rows.Clear();
            int i = 0;
            List<EmployeeJobInformation> LeaveApp = hmsSC.GETLeaveAppList(empType, Utility.UserId, Utility.UserUnitID).ToList();
            if (LeaveApp.Count > 0)
            {
                foreach (EmployeeJobInformation ds in LeaveApp)
                {
                    dgvLeaveList.Rows.Add(1);
                    dgvLeaveList.Rows[i].Cells[0].Value = ds.EmpLeaveRegister.Serial;
                    dgvLeaveList.Rows[i].Cells[1].Value = ds.EmployeeMaster.EmpId;
                    dgvLeaveList.Rows[i].Cells[2].Value = ds.EmployeeMaster.Name;
                    dgvLeaveList.Rows[i].Cells[3].Value = ds.EmpLeaveRegister.year;
                    dgvLeaveList.Rows[i].Cells[4].Value = ds.EmpLeaveRegister.LeaveType.TypeID;
                    dgvLeaveList.Rows[i].Cells[5].Value = ds.EmpLeaveRegister.LeaveType.TypeTitle;
                    dgvLeaveList.Rows[i].Cells[6].Value = ds.EmpLeaveRegister.StartDate.Value.ToString("dd/MM/yyyy");
                    dgvLeaveList.Rows[i].Cells[7].Value = ds.EmpLeaveRegister.EndDate.Value.ToString("dd/MM/yyyy");
                    dgvLeaveList.Rows[i].Cells[8].Value = ds.EmpLeaveRegister.LeaveDays;
                    dgvLeaveList.Rows[i].Cells[9].Value = ds.EmpLeaveRegister.LeaveCauseFlag;
                    dgvLeaveList.Rows[i].Cells[10].Value = ds.EmpLeaveRegister.AddrtessWhileOnLeave;
                    dgvLeaveList.Rows[i].Cells[11].Value = ds.EmpLeaveRegister.ContractNumberWhileOnLeave;
                    dgvLeaveList.Rows[i].Cells[12].Value = ds.Entryparameter.EntryDate.ToString("dd/MM/yyyy");
                    dgvLeaveList.Rows[i].Cells[13].Value = ds.EmpLeaveRegister.IsSVApproved;
                    i = i + 1;
                }
                dgvLeaveList.ClearSelection();
            }
            else
            {
                return;
            }
        }

        private void dgvLeaveList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvLeaveList.Rows.Count > 0)
            {
                dgvLeaveList.CurrentRow.Selected = true;
            }
        }

        private void dgvLeaveList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvLeaveList.Rows.Count > 0)
            {
                if (e.ColumnIndex == 14 && e.RowIndex != -1)
                {
                    try
                    {
                        string Emp_ID = dgvLeaveList.Rows[e.RowIndex].Cells[1].Value.ToString();
                        string Year = dgvLeaveList.Rows[e.RowIndex].Cells[3].Value.ToString();
                        AH.ModuleController.UI.HR.Reports.Viewer.frmReportViewer ofrmReportViewerHR = new AH.ModuleController.UI.HR.Reports.Viewer.frmReportViewer();
                        ofrmReportViewerHR.selector = AH.ModuleController.UI.HR.Reports.Viewer.ViewerSelector.leaveReport;
                        ofrmReportViewerHR.strEmpID = Emp_ID;
                        ofrmReportViewerHR.strYear = Year;
                        ofrmReportViewerHR.ViewReport();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.ToString(), Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                if (e.ColumnIndex == 15 && e.RowIndex != -1)
                {
                    try
                    {
                        string Serial = dgvLeaveList.Rows[e.RowIndex].Cells[0].Value.ToString();
                        string Emp_ID = dgvLeaveList.Rows[e.RowIndex].Cells[1].Value.ToString();
                        EmployeeJobInformation Proc = this.PopulateAprovalData(Serial, Emp_ID, empType, 1, "");
                        short i = hmsSC.AcceptORRejectLVApp(Proc);
                        if (i == 0)
                        {

                        }
                        else
                        {
                            loadLeaveListData();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.ToString(), Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }

                if (e.ColumnIndex == 16 && e.RowIndex != -1)
                {
                    grpLeaveCancelInfo.BringToFront();

                }
            }
        }
        private EmployeeJobInformation PopulateAprovalData(string Serial, string Emp_ID, string empType, int p1, string p2)
        {
            EmployeeJobInformation info = new EmployeeJobInformation();
            EmployeeMaster oEmpMas = new EmployeeMaster();
            oEmpMas.EmpId = Emp_ID;
            info.EmployeeMaster = oEmpMas;

            EmpLeaveRegister oEmpLeaveRegis = new EmpLeaveRegister();
            oEmpLeaveRegis.Serial = Serial;
            oEmpLeaveRegis.AuthorityType = empType;
            oEmpLeaveRegis.NotificationFlag = p1.ToString();
            oEmpLeaveRegis.CancelReason = p2;
            info.EmpLeaveRegister = oEmpLeaveRegis;

            DepartmentUnit o = new DepartmentUnit();
            o.UnitId = Utility.UserUnitID;
            info.DepartmentUnit = o;

            EntryParameter ep = new EntryParameter();
            ep.CompanyID = Utility.CompanyID;
            ep.EntryBy = Utility.UserId;
            ep.UpdateBy = Utility.UserId;
            ep.LocationID = Utility.LocationID;
            ep.MachineID = Utility.MachineID;
            info.Entryparameter = ep;
            return info;
        }

        private void btnDontCancel_Click(object sender, EventArgs e)
        {
            grpLeaveCancelInfo.SendToBack();
            txtLvCnclRsn.Text = string.Empty;
        }

        private void btnLeaveCancel_Click(object sender, EventArgs e)
        {
            if (txtLvCnclRsn.Text != "")
            {
                try
                {
                    string Serial = dgvLeaveList.CurrentRow.Cells[0].Value.ToString();
                    string Emp_ID = dgvLeaveList.CurrentRow.Cells[1].Value.ToString();
                    EmployeeJobInformation Proc = this.PopulateAprovalData(Serial, Emp_ID, empType, 2, txtLvCnclRsn.Text);
                    short i = hmsSC.AcceptORRejectLVApp(Proc);
                    if (i == 0)
                    {
                    }
                    else
                    {
                        grpLeaveCancelInfo.SendToBack();
                        txtLvCnclRsn.Text = string.Empty;
                        loadLeaveListData();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString(), Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void dgvAttnAppList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvAttnAppList.Rows.Count > 0)
            {
                dgvAttnAppList.CurrentRow.Selected = true;
            }
        }

        private void dgvAttnAppList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvAttnAppList.Rows.Count > 0)
            {
                if (e.ColumnIndex == 11 && e.RowIndex != -1)
                {
                    try
                    {
                        string Emp_ID = dgvAttnAppList.Rows[e.RowIndex].Cells[1].Value.ToString();
                        string Date = dgvAttnAppList.Rows[e.RowIndex].Cells[4].Value.ToString();
                        AH.ModuleController.UI.HR.Reports.Viewer.frmReportViewer ofrmReportViewerHR = new AH.ModuleController.UI.HR.Reports.Viewer.frmReportViewer();
                        ofrmReportViewerHR.selector = AH.ModuleController.UI.HR.Reports.Viewer.ViewerSelector.Punch;
                        ofrmReportViewerHR.StartDate = Convert.ToDateTime(Date);
                        ofrmReportViewerHR.EndDate = Convert.ToDateTime(Date);
                        ofrmReportViewerHR.ReportSecondParameter = ofrmReportViewerHR.GetDateRange();
                        ofrmReportViewerHR.strDeptGrp = "";
                        ofrmReportViewerHR.strDept = "";
                        ofrmReportViewerHR.strUnit ="";
                        ofrmReportViewerHR.strEmpID = Emp_ID;
                        ofrmReportViewerHR.Sdate = Date;
                        ofrmReportViewerHR.Edate = Date;
                        ofrmReportViewerHR.ViewReport();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.ToString(), Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                if (e.ColumnIndex == 12 && e.RowIndex != -1)
                {
                    try
                    {
                        string Serial = dgvAttnAppList.Rows[e.RowIndex].Cells[0].Value.ToString();
                        string Emp_ID = dgvAttnAppList.Rows[e.RowIndex].Cells[1].Value.ToString();
                        EmployeeJobInformation Proc = this.PopulateAprovalData(Serial, Emp_ID, empType, 1, "");
                        short i = hmsSC.AcceptORRejectAttnApp(Proc);
                        if (i == 0)
                        {

                        }
                        else
                        {
                            loadAttnListData();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.ToString(), Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }

                if (e.ColumnIndex == 13 && e.RowIndex != -1)
                {
                  grpAttnCancelInfo.BringToFront();

                }
            }
        }

        private void btnDoNotRejectAttn_Click(object sender, EventArgs e)
        {
            grpAttnCancelInfo.SendToBack();
            txtAttnCnclRsn.Text = string.Empty;

        }

        private void btnCanclAttn_Click(object sender, EventArgs e)
        {
            if (txtAttnCnclRsn.Text != "")
            {
                try
                {
                    string Serial = dgvAttnAppList.CurrentRow.Cells[0].Value.ToString();
                    string Emp_ID = dgvAttnAppList.CurrentRow.Cells[1].Value.ToString();
                    EmployeeJobInformation Proc = this.PopulateAprovalData(Serial, Emp_ID, empType, 2, txtAttnCnclRsn.Text);
                    short i = hmsSC.AcceptORRejectAttnApp(Proc);
                    if (i == 0)
                    {
                    }
                    else
                    {
                        grpAttnCancelInfo.SendToBack();
                        txtAttnCnclRsn.Text = string.Empty;
                        loadAttnListData();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString(), Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void tabLvNAttn_MouseClick(object sender, MouseEventArgs e)
        {
            if (tabLvNAttn.SelectedIndex == 0)
            {
                loadLeaveListData();
            }
            else
            {
                loadAttnListData();
            }
        }
        private void loadAttnListData()
        {
            dgvAttnAppList.Rows.Clear();
            int i = 0;
            List<EmployeeJobInformation> LeaveApp = hmsSC.GetAttnAppList(empType, Utility.UserId, Utility.UserUnitID).ToList();
            if (LeaveApp.Count > 0)
            {
                foreach (EmployeeJobInformation ds in LeaveApp)
                {
                    dgvAttnAppList.Rows.Add(1);
                    dgvAttnAppList.Rows[i].Cells[0].Value = ds.EmpLeaveRegister.Serial;
                    dgvAttnAppList.Rows[i].Cells[1].Value = ds.EmployeeMaster.EmpId;
                    dgvAttnAppList.Rows[i].Cells[2].Value = ds.EmployeeMaster.Name;
                    dgvAttnAppList.Rows[i].Cells[3].Value = ds.EmpLeaveRegister.year;
                    dgvAttnAppList.Rows[i].Cells[4].Value = ds.EmpLeaveRegister.StartDate.Value.ToString("dd/MM/yyyy");
                    dgvAttnAppList.Rows[i].Cells[5].Value = ds.Attendence.InTime;
                    dgvAttnAppList.Rows[i].Cells[6].Value = ds.Attendence.OutTime;
                    dgvAttnAppList.Rows[i].Cells[7].Value = ds.Attendence.TotalWorkingHours;
                    dgvAttnAppList.Rows[i].Cells[8].Value = ds.EmpLeaveRegister.Remarks;
                    dgvAttnAppList.Rows[i].Cells[9].Value = ds.Entryparameter.EntryDate.ToString("dd/MM/yyyy");
                    dgvAttnAppList.Rows[i].Cells[10].Value = ds.EmpLeaveRegister.IsSVApproved;
                    i = i + 1;
                }
                dgvAttnAppList.ClearSelection();
            }
            else
            {
                return;
            }
        }

        private void btnShowReport_Click(object sender, EventArgs e)
        {
            if (tabLvNAttn.SelectedIndex == 0)
            {
                AH.ModuleController.UI.HR.Reports.Viewer.frmReportViewer ofrmReportViewerHR = new AH.ModuleController.UI.HR.Reports.Viewer.frmReportViewer();
                ofrmReportViewerHR.selector = AH.ModuleController.UI.HR.Reports.Viewer.ViewerSelector.LvAppListSVHOD;
                //ofrmReportViewerHR.StartDate = Convert.ToDateTime(dtpStartDate.Value.ToShortDateString());
                //ofrmReportViewerHR.EndDate = Convert.ToDateTime(dtpEndDate.Value.ToShortDateString());
                //ofrmReportViewerHR.ReportSecondParameter = ofrmReportViewerHR.GetDateRange();
                //ofrmReportViewerHR.strDeptGrp = "";
                //ofrmReportViewerHR.strDept = "";
                ofrmReportViewerHR.strUnit = Utility.UserUnitID;
                ofrmReportViewerHR.strEmpID = Utility.UserId;
                //ofrmReportViewerHR.Sdate = dtpStartDate.Value.ToShortDateString();
                //ofrmReportViewerHR.Edate = dtpEndDate.Value.ToShortDateString();
                ofrmReportViewerHR.strEmpType = empType;
                ofrmReportViewerHR.ViewReport();
            }
            else
            {
                AH.ModuleController.UI.HR.Reports.Viewer.frmReportViewer ofrmReportViewerHR = new AH.ModuleController.UI.HR.Reports.Viewer.frmReportViewer();
                ofrmReportViewerHR.selector = AH.ModuleController.UI.HR.Reports.Viewer.ViewerSelector.AttnAppListSVHOD;
                //ofrmReportViewerHR.StartDate = Convert.ToDateTime(dtpStartDate.Value.ToShortDateString());
                //ofrmReportViewerHR.EndDate = Convert.ToDateTime(dtpEndDate.Value.ToShortDateString());
                //ofrmReportViewerHR.ReportSecondParameter = ofrmReportViewerHR.GetDateRange();
                //ofrmReportViewerHR.strDeptGrp = "";
                //ofrmReportViewerHR.strDept = "";
                ofrmReportViewerHR.strUnit = Utility.UserUnitID;
                ofrmReportViewerHR.strEmpID = Utility.UserId;
                ofrmReportViewerHR.strEmpType = empType;
                //ofrmReportViewerHR.Sdate = dtpStartDate.Value.ToShortDateString();
                //ofrmReportViewerHR.Edate = dtpEndDate.Value.ToShortDateString();
                ofrmReportViewerHR.ViewReport();
            }
        }

    }
}
