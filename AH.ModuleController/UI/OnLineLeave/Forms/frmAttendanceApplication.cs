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
    public partial class frmAttendanceApplication : AH.Shared.UI.frmSmartFormStandard
    {
        HRSR.HRWSClient hmsSC = new HRSR.HRWSClient();
        private string empType = "";
        List<EmployeeMaster> emp;

        public frmAttendanceApplication()
        {
            InitializeComponent();
        }

        private void frmAttendanceApplication_Load(object sender, EventArgs e)
        {
            FormatdgvEmpList();
            FormatdgvAttnAppList();

            dtpStartDate.Format = DateTimePickerFormat.Custom;
            dtpStartDate.CustomFormat = "dd/MM/yyyy";
            dtpStartDate.MaxDate = DateTime.Today.AddDays(-1);
            dtpStartDate.Value = DateTime.Today.AddDays(-1);

            dtpStartTime.Format = DateTimePickerFormat.Custom;
            dtpStartTime.CustomFormat = "hh:mm tt";
            dtpStartTime.Value = DateTime.Now;
           // dtpStartTime.Format = DateTimePickerFormat.Time;
            dtpStartTime.ShowUpDown = true;

            dtpEndTime.Format = DateTimePickerFormat.Custom;
            dtpEndTime.CustomFormat = "hh:mm tt";
            dtpEndTime.Value = DateTime.Now;
           // dtpEndTime.Format = DateTimePickerFormat.Time;
            dtpEndTime.ShowUpDown = true;

            dtpLStartDate.Format = DateTimePickerFormat.Custom;
            dtpLStartDate.CustomFormat = "dd/MM/yyyy";
            dtpLStartDate.Value = DateTime.Today.AddDays(-30);

            dtpLEndDate.Format = DateTimePickerFormat.Custom;
            dtpLEndDate.CustomFormat = "dd/MM/yyyy";
            dtpLEndDate.Value = DateTime.Today.AddDays(30);


            cboStatus.Enabled = false;
            cboStatus.SelectedIndex = 1;

            empType = hmsSC.GETEmpTypeFrPortal(Utility.UserId);

            if (empType == "1")
            {
                rdoSub.Enabled = false;
                grpSubInfo.Enabled = false;
                rdoEmp.Checked = true;
                cboUnit.Enabled = false;
            }
            else
            {
                LoadUnits(Utility.UserId, empType);
                rdoEmp.Checked = true;
                cboUnit.Enabled = false;
            }
        }
        private void FormatdgvAttnAppList()
        {
            dgvAttnAppList.RowHeadersVisible = false;
            dgvAttnAppList.AutoGenerateColumns = false;
            dgvAttnAppList.AllowUserToAddRows = false;
            dgvAttnAppList.MultiSelect = false;
            dgvAttnAppList.DefaultCellStyle.Font = new Font("Tahoma", 8);
            dgvAttnAppList.ColumnHeadersDefaultCellStyle.Font = new Font("Tahoma", 8, FontStyle.Bold);
            dgvAttnAppList.RowTemplate.Height = 40;
            dgvAttnAppList.ColumnCount = 13;

            dgvAttnAppList.Columns[0].Name = "Serial";
            dgvAttnAppList.Columns[0].Width = 0;
            dgvAttnAppList.Columns[0].Visible = false;

            dgvAttnAppList.Columns[1].Name = "Attn. Date";
            dgvAttnAppList.Columns[1].ReadOnly = true;
            dgvAttnAppList.Columns[1].Width = 65;

            dgvAttnAppList.Columns[2].Name = "InTime";
            dgvAttnAppList.Columns[2].ReadOnly = true;
            dgvAttnAppList.Columns[2].Width = 59;

            dgvAttnAppList.Columns[3].Name = "OutTime";
            dgvAttnAppList.Columns[3].ReadOnly = true;
            dgvAttnAppList.Columns[3].Width = 59;

            dgvAttnAppList.Columns[4].Name = "Working Hours";
            dgvAttnAppList.Columns[4].ReadOnly = true;
            dgvAttnAppList.Columns[4].Width = 59;

            dgvAttnAppList.Columns[5].Name = "App. Reason";
            dgvAttnAppList.Columns[5].ReadOnly = true;
            dgvAttnAppList.Columns[5].Width = 100;

            dgvAttnAppList.Columns[6].Name = "App.Date";
            dgvAttnAppList.Columns[6].ReadOnly = true;
            dgvAttnAppList.Columns[6].Width = 65;

            dgvAttnAppList.Columns[7].Name = "Supv.Approval";
            dgvAttnAppList.Columns[7].ReadOnly = true;
            dgvAttnAppList.Columns[7].Width = 100;

            dgvAttnAppList.Columns[8].Name = "HOD Approval";
            dgvAttnAppList.Columns[8].ReadOnly = true;
            dgvAttnAppList.Columns[8].Width = 105;

            dgvAttnAppList.Columns[9].Name = "HR Approval";
            dgvAttnAppList.Columns[9].ReadOnly = true;
            dgvAttnAppList.Columns[9].Width = 110;

            dgvAttnAppList.Columns[10].Name = "Cancel";
            dgvAttnAppList.Columns[10].ReadOnly = true;
            dgvAttnAppList.Columns[10].Width = 50;

            dgvAttnAppList.Columns[11].Name = "Cancel Reason";
            dgvAttnAppList.Columns[11].ReadOnly = true;
            dgvAttnAppList.Columns[11].Width = 110;

            dgvAttnAppList.Columns[12].Name = "Canceled By";
            dgvAttnAppList.Columns[12].ReadOnly = true;
            dgvAttnAppList.Columns[12].Width = 102;

            dgvAttnAppList.Columns.Add(CreateGridColumnButtonFormat1("Delete", "Delete", "Delete", 50, Color.Crimson));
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
        private void FormatdgvEmpList()
        {
            dgvEmpList.RowHeadersVisible = false;
            dgvEmpList.AutoGenerateColumns = false;
            dgvEmpList.AllowUserToAddRows = false;
            dgvEmpList.MultiSelect = false;
            dgvEmpList.DefaultCellStyle.Font = new Font("Tahoma", 8);
            dgvEmpList.ColumnHeadersDefaultCellStyle.Font = new Font("Tahoma", 9, FontStyle.Bold);
            dgvEmpList.RowTemplate.Height = 30;
            dgvEmpList.ColumnCount = 2;

            dgvEmpList.Columns[0].Name = "ID";
            dgvEmpList.Columns[0].Width = 35;
            dgvEmpList.Columns[0].ReadOnly = true;

            dgvEmpList.Columns[1].Name = "Name";
            dgvEmpList.Columns[1].Width = 155;
            dgvEmpList.Columns[1].ReadOnly = true;

            dgvEmpList.Columns.Add(CreateGridColumnButtonFormat1("Application", "Application", "Application", 85, Color.DarkGreen));
            dgvEmpList.Columns.Add(CreateGridColumnButtonFormat1("App.Status", "App.Status", "App.Status", 85, Color.CornflowerBlue));
          
        }
        private void rdoEmp_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoEmp.Checked == true)
            {
                cboUnit.Enabled = false;
                lbSubNm.Visible = false;
                lbSubName.Visible = false;
                lbSubName.Text = string.Empty;
                string EmpID = Utility.UserId;
                txtEmpID.Text = EmpID;
                txtSearchEmp.Text = string.Empty;
                dgvEmpList.Rows.Clear();
                dtpStartDate.Value = DateTime.Today.AddDays(-1);
                LoadEmpInfo();
                LoadEmpAppList(Utility.UserId);
            }
        }

        private void LoadEmpAppList(string EMPID)
        {
            dgvAttnAppList.Rows.Clear();
            int i = 0;
            List<EmployeeJobInformation> attnApp = hmsSC.GetAttnAppStatus(dtpLStartDate.Value.ToLongDateString(), dtpLEndDate.Value.ToLongDateString(), EMPID).ToList();
            if (attnApp.Count > 0)
            {
                foreach (EmployeeJobInformation ds in attnApp)
                {
                    dgvAttnAppList.Rows.Add(1);
                    dgvAttnAppList.Rows[i].Cells[0].Value = ds.EmpLeaveRegister.Serial;
                    dgvAttnAppList.Rows[i].Cells[1].Value = ds.EmpLeaveRegister.StartDate.Value.ToString("dd/MM/yyyy");
                    dgvAttnAppList.Rows[i].Cells[2].Value = ds.Attendence.InTime;
                    dgvAttnAppList.Rows[i].Cells[3].Value = ds.Attendence.OutTime;
                    dgvAttnAppList.Rows[i].Cells[4].Value = ds.Attendence.TotalWorkingHours;
                    dgvAttnAppList.Rows[i].Cells[5].Value = ds.EmpLeaveRegister.Remarks;
                    dgvAttnAppList.Rows[i].Cells[6].Value = ds.Entryparameter.EntryDate.ToString("dd/MM/yyyy");
                    
                    if (ds.EmpLeaveRegister.IsCancel == "No")
                    {
                        dgvAttnAppList.Rows[i].Cells[7].Value = ds.EmpLeaveRegister.IsSVApproved;
                        dgvAttnAppList.Rows[i].Cells[8].Value = ds.EmpLeaveRegister.IsHODApproved;
                        dgvAttnAppList.Rows[i].Cells[9].Value = ds.EmpLeaveRegister.IsHRApproved;
                    }
                    else
                    {
                        dgvAttnAppList.Rows[i].Cells[7].Value = "N/A";
                        dgvAttnAppList.Rows[i].Cells[8].Value = "N/A";
                        dgvAttnAppList.Rows[i].Cells[9].Value = "N/A";
                    }
                    dgvAttnAppList.Rows[i].Cells[10].Value = ds.EmpLeaveRegister.IsCancel;
                    dgvAttnAppList.Rows[i].Cells[11].Value = ds.EmpLeaveRegister.CancelReason;
                    dgvAttnAppList.Rows[i].Cells[12].Value = ds.EmpLeaveRegister.CancelByName;
                    i = i + 1;
                }
                dgvAttnAppList.ClearSelection();
            }
            else
            {
                return;
            }
        }

        private void LoadEmpInfo()
        {
            txtEmpID.Text = Utility.UserId;

            string year = DateTime.Today.Year.ToString();

            if (txtEmpID.Text != "")
            {
                EmployeeMaster oEmpMas = hmsSC.GetEmployeeInfoForLeave(txtEmpID.Text);

                if (oEmpMas.FirstName != "")
                {
                    txtEmpName.Text = oEmpMas.FirstName;
                    txtEmail.Text = oEmpMas.Email;
                    txtEmpDOC.Text = oEmpMas.DOC.ToString();
                    txtEmail.Text = oEmpMas.Email;
                    txtDptGrp.Text = oEmpMas.Department.DepartmentGroup.DepartmentGroupID;
                    txtDptID.Text = oEmpMas.Department.DepartmentID;
                    txtUnitID.Text = oEmpMas.DepartmentUnit.UnitId;
                    txtEmpDepartment.Text = oEmpMas.Department.DepartmentTitle;
                    txtEmpDeptUnit.Text = oEmpMas.DepartmentUnit.UnitTitle;
                    txtEmpDOJ.Text = oEmpMas.DOJ.ToString();
                    txtHOD1ID.Text = oEmpMas.EmployeeJobInformation.Head1;
                    txtHOD1Name.Text = oEmpMas.EmployeeJobInformation.Head1Name;
                    txtHOD2ID.Text = oEmpMas.EmployeeJobInformation.Head2;
                    txtHOD2Name.Text = oEmpMas.EmployeeJobInformation.Head2Name;
                    txtSuperviosr1ID.Text = oEmpMas.EmployeeJobInformation.Supervisor1;
                    txtSuperviosr1Name.Text = oEmpMas.EmployeeJobInformation.Supervisor1Name;
                    txtSuperviosr2ID.Text = oEmpMas.EmployeeJobInformation.Supervisor2;
                    txtSuperviosr2Name.Text = oEmpMas.EmployeeJobInformation.Supervisor2Name;
                }
            }
        }

        private void rdoSub_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoSub.Checked == true)
            {
                grpSubInfo.Enabled = true;
                string EmpID = Utility.UserId;
                txtEmpID.Text = string.Empty;
                txtEmpName.Text = string.Empty;
                txtEmpDOC.Text = string.Empty;
                txtEmail.Text = string.Empty;
                txtEmpDOC.Text = string.Empty;
                txtDptGrp.Text = string.Empty;
                txtDptID.Text = string.Empty;
                txtUnitID.Text = string.Empty;
                txtEmpDepartment.Text = string.Empty;
                txtEmpDeptUnit.Text = string.Empty;
                txtEmpDOJ.Text = string.Empty;
                txtHOD1ID.Text = string.Empty;
                txtHOD1Name.Text = string.Empty;
                txtHOD2ID.Text = string.Empty;
                txtHOD2Name.Text = string.Empty;
                txtSuperviosr1ID.Text = string.Empty;
                txtSuperviosr1Name.Text = string.Empty;
                txtSuperviosr2ID.Text = string.Empty;
                txtSuperviosr2Name.Text = string.Empty;
                if (dgvAttnAppList.Rows.Count > 0)
                {
                    dgvAttnAppList.Rows.Clear();
                }

                if (empType == "3" || empType == "2")
                {
                    cboUnit.Enabled = true;
                    LoadUnits(EmpID, empType);
                }
            }
        }
        private void LoadUnits(string EmpID, string empType)
        {
            if (EmpID != "" && empType != "")
            {
                cboUnit.DisplayMember = "Value";
                cboUnit.ValueMember = "Key";
                cboUnit.DataSource = new BindingSource(Utility.VerifyDic(hmsSC.GetAssignedUnitListDict(EmpID, empType)), null);
            }
        }

        private void cboUnit_SelectedIndexChanged(object sender, EventArgs e)
        {
            dgvEmpList.Rows.Clear();
            int i = 0;
            emp = hmsSC.GetUnitWiseEmpList(cboUnit.SelectedValue.ToString(), Utility.UserId.ToString()).ToList();
            if (emp.Count > 0)
            {
                foreach (EmployeeMaster ds in emp)
                {
                    if (ds.EmpId != Utility.UserId)
                    {
                        dgvEmpList.Rows.Add(1);
                        dgvEmpList.Rows[i].Cells[0].Value = ds.EmpId;
                        dgvEmpList.Rows[i].Cells[1].Value = ds.FirstName;
                        i = i + 1;
                    }
                }
                dgvEmpList.ClearSelection();
            }
            else
            {
                return;
            }
        }

        private void txtSearchEmp_KeyUp(object sender, KeyEventArgs e)
        {
            if (dgvEmpList.Rows.Count > 0)
            {
                FilterEmployeeList(dgvEmpList, txtSearchEmp.Text);
            }
        }
        private void FilterEmployeeList(DataGridView dgvEmpList, string p)
        {
            string Title = p;
            IEnumerable<EmployeeMaster> empLocal;

            if (!(Title.Length > 0))
            {
                empLocal = emp;
            }
            else
            {
                empLocal = emp.Where(x => x.EmpId.ToLower().Contains(Title.ToLower())
                                      || x.FirstName.ToLower().Contains(Title.ToLower()));
            }

            List<EmployeeMaster> temp = empLocal.ToList();
            int a = temp.Count;
            if (a > 0)
            {
                dgvEmpList.Rows.Clear();
                int i = 0;
                foreach (EmployeeMaster ds in empLocal)
                {
                    dgvEmpList.Rows.Add(1);
                    dgvEmpList.Rows[i].Cells[0].Value = ds.EmpId;
                    dgvEmpList.Rows[i].Cells[1].Value = ds.FirstName;
                    i = i + 1;
                }
                dgvEmpList.ClearSelection();
            }
        }

        private void dgvEmpList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (rdoSub.Checked == true)
            {
                if (dgvEmpList.Rows.Count > 0)
                {
                    if (e.ColumnIndex == 2 && e.RowIndex != -1)
                    {
                        try
                        {
                            tabLv.SelectedIndex = 0;
                            string Emp_ID = dgvEmpList.Rows[e.RowIndex].Cells[0].Value.ToString();
                            txtEmpID.Text = Emp_ID;
                            string year = DateTime.Today.Year.ToString();

                            if (Emp_ID != "")
                            {
                                EmployeeMaster oEmpMas = hmsSC.GetEmployeeInfoForLeave(Emp_ID);

                                txtEmpName.Text = oEmpMas.FirstName;
                                txtEmail.Text = oEmpMas.Email;
                                txtEmpDOC.Text = oEmpMas.DOC.ToString();
                                txtDptGrp.Text = oEmpMas.Department.DepartmentGroup.DepartmentGroupID;
                                txtDptID.Text = oEmpMas.Department.DepartmentID;
                                txtUnitID.Text = oEmpMas.DepartmentUnit.UnitId;
                                txtEmpDepartment.Text = oEmpMas.Department.DepartmentTitle;
                                txtEmpDeptUnit.Text = oEmpMas.DepartmentUnit.UnitTitle;
                                txtEmpDOJ.Text = oEmpMas.DOJ.ToString();
                                txtHOD1ID.Text = oEmpMas.EmployeeJobInformation.Head1;
                                txtHOD1Name.Text = oEmpMas.EmployeeJobInformation.Head1Name;
                                txtHOD2ID.Text = oEmpMas.EmployeeJobInformation.Head2;
                                txtHOD2Name.Text = oEmpMas.EmployeeJobInformation.Head2Name;
                                txtSuperviosr1ID.Text = oEmpMas.EmployeeJobInformation.Supervisor1;
                                txtSuperviosr1Name.Text = oEmpMas.EmployeeJobInformation.Supervisor1Name;
                                txtSuperviosr2ID.Text = oEmpMas.EmployeeJobInformation.Supervisor2;
                                txtSuperviosr2Name.Text = oEmpMas.EmployeeJobInformation.Supervisor2Name;

                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.ToString(), Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                    if (e.ColumnIndex == 3 && e.RowIndex != -1)
                    {
                        tabLv.SelectedIndex = 1;
                        lbSubName.Visible = true;
                        lbSubNm.Visible = true;
                        lbSubName.Text = dgvEmpList.Rows[e.RowIndex].Cells[0].Value.ToString();

                        dtpLStartDate.Value = DateTime.Today.AddDays(-30);
                        dtpLEndDate.Value = DateTime.Today.AddDays(30);
                        btnShowAttnStatus.PerformClick();
                    }
                    
                }
            }
        }

        private void btnSaveAttnApplication_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show("Do you want to Send Application ??", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (dr == DialogResult.Yes)
            {
                List<string> vf = new List<string>() { "txtEmpID", "txtHOD1ID", "txtSuperviosr1ID", "dtpStartDate", "txtReason" };
                Control control = Utility.ReqFieldValidator(this, vf);
                if (control != null)
                {
                    MessageBox.Show(Utility.getFMS(control.Name) + Utility.Req, Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    control.Focus();
                    return;
                }
                try
                {
                    try
                    {
                        string date = dtpStartDate.Value.ToShortDateString();
                        //Convert.ToString(DateTime.ParseExact(dtpStartDate, "dd/MM/yyyy", new System.Globalization.CultureInfo("en-GB")));
                        short j = hmsSC.ChkAttnInLVDate(txtEmpID.Text, date);

                        if (j == 1 || j == 2)
                        {
                            short i = 0;
                            EmployeeJobInformation oAttendence = this.PopulateAttendenceProcess();
                            i = hmsSC.InsertAttnApplication(oAttendence);

                            if (i == 1)
                            {
                                MessageBox.Show(Utility.InsertMsg, Utility.MessageSuccessCaption, MessageBoxButtons.OK, MessageBoxIcon.Information);
                                ClearEmpInfo();
                                txtReason.Text = string.Empty;
                            }
                            else
                            {
                                MessageBox.Show(Utility.MistakeMsg, Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        }
                        else
                        {
                            MessageBox.Show("There is a leave found in this day", Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.ToString(), Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString(), Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }
        private void ClearEmpInfo()
        {
            if(rdoSub.Checked == true)
            {
                txtSearchEmp.Text = string.Empty;
                txtEmpID.Text = string.Empty;
                txtEmpName.Text = string.Empty;
                txtEmail.Text = string.Empty;
                txtEmpDOC.Text = string.Empty;
                txtEmail.Text = string.Empty;
                txtDptGrp.Text = string.Empty;
                txtDptID.Text = string.Empty;
                txtUnitID.Text = string.Empty;
                txtEmpDepartment.Text = string.Empty;
                txtEmpDeptUnit.Text = string.Empty;
                txtEmpDOJ.Text = string.Empty;
                txtHOD1ID.Text = string.Empty;
                txtHOD1Name.Text = string.Empty;
                txtHOD2ID.Text = string.Empty;
                txtHOD2Name.Text = string.Empty;
                txtSuperviosr1ID.Text = string.Empty;
                txtSuperviosr1Name.Text = string.Empty;
                txtSuperviosr2ID.Text = string.Empty;
                txtSuperviosr2Name.Text = string.Empty;
                txtReason.Text = string.Empty;
                cboUnit.SelectedIndex = 0;
            }

            dtpStartDate.Value = DateTime.Today.AddDays(-1);
            dtpStartTime.Value = DateTime.Now;
            dtpEndTime.Value = DateTime.Now;

        }
        private EmployeeJobInformation PopulateAttendenceProcess()
        {
            EmployeeJobInformation inf = new EmployeeJobInformation();

            DepartmentGroup grp = new DepartmentGroup();
            grp.DepartmentGroupID = txtDptGrp.Text;
            inf.DepartmentGroup = grp;

            Department dpt = new Department();
            dpt.DepartmentID = txtDptID.Text;
            inf.Department = dpt;

            DepartmentUnit duni = new DepartmentUnit();
            duni.UnitId = txtUnitID.Text;
            inf.DepartmentUnit = duni;

            inf.Supervisor1 = txtSuperviosr1ID.Text;
            inf.Supervisor2 = txtSuperviosr2ID.Text;
            inf.Head1 = txtHOD1ID.Text;
            inf.Head2 = txtHOD2ID.Text;

            EmpLeaveRegister oEmpLeaveRegis = new EmpLeaveRegister();
            oEmpLeaveRegis.year = DateTime.Today.Year.ToString();
            oEmpLeaveRegis.Remarks = txtReason.Text;
            oEmpLeaveRegis.StartDate = DateTime.ParseExact(dtpStartDate.Text, "dd/MM/yyyy", new System.Globalization.CultureInfo("en-GB"));

            if (rdoEmp.Checked == true)
            {
                oEmpLeaveRegis.ApplicationSendBy = "1";
            }
            else
            {
                oEmpLeaveRegis.ApplicationSendBy = "2";
            }

            oEmpLeaveRegis.AuthorityType = empType;
            inf.EmpLeaveRegister = oEmpLeaveRegis;
            

            Attendence oAttendence = new Attendence();
            oAttendence.WorkingMinutes = 0;
            oAttendence.EmpId = txtEmpID.Text;
           // oAttendence.AttendenceDate = Atndate;
            if (cboStatus.Text == "P")
            {
                if (Convert.ToInt32((dtpStartTime.Value).ToString("HH")) > Convert.ToInt32((dtpEndTime.Value).ToString("HH")))
                {

                   string inTime = dtpStartDate.Value.ToString("dd/MM/yyyy") + " " +(dtpStartTime.Value).ToString("HH:mm:ss");
                   string outTime = dtpStartDate.Value.AddDays(1).ToString("dd/MM/yyyy") + " " + (dtpEndTime.Value).ToString("HH:mm:ss");

                   TimeSpan duration = DateTime.Parse(outTime) - DateTime.Parse(inTime);

                    if (duration != null)
                    {
                        oAttendence.WorkingMinutes = Convert.ToDecimal(duration.TotalMinutes);
                    }
                    oAttendence.InTime = (dtpStartTime.Value).ToString("hh:mm tt");
                    oAttendence.OutTime = (dtpEndTime.Value).ToString("hh:mm tt");
                }
                else
                {
                    oAttendence.InTime = (dtpStartTime.Value).ToString("hh:mm tt");
                    oAttendence.OutTime = (dtpEndTime.Value).ToString("hh:mm tt");

                    if (oAttendence.OutTime != "" && oAttendence.OutTime != null)
                    {
                        TimeSpan duration = DateTime.Parse(oAttendence.OutTime).Subtract(DateTime.Parse(oAttendence.InTime));
                        if (duration != null)
                        {
                            oAttendence.WorkingMinutes = Convert.ToDecimal(duration.TotalMinutes);
                        }
                    }
                }
            }
            else
            {
                oAttendence.InTime = "";
                oAttendence.OutTime = "";
                oAttendence.WorkingMinutes = 0;
            }
            oAttendence.Status = this.cboStatus.GetItemText(this.cboStatus.SelectedItem);
            oAttendence.Remarks = txtReason.Text;

            EntryParameter ep = new EntryParameter();
            ep.EntryBy = Utility.UserId;
            ep.CompanyID = Utility.CompanyID;
            ep.LocationID = Utility.LocationID;
            ep.MachineID = Utility.MachineID;
            inf.Entryparameter = ep;

            inf.Attendence = oAttendence;
            return inf;
        }

        private void btnFormClose_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void dgvEmpList_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            if (dgvEmpList.Rows.Count > 0)
            {
                dgvEmpList.CurrentRow.Selected = true;
            }
        }

        private void rdoEmp_Click(object sender, EventArgs e)
        {
            if (rdoEmp.Checked == true)
            {
                cboUnit.Enabled = false;
                string EmpID = Utility.UserId;
                txtEmpID.Text = EmpID;
                txtSearchEmp.Text = string.Empty;
                dgvEmpList.Rows.Clear();
                dtpStartDate.Value = DateTime.Today.AddDays(-1);
                LoadEmpInfo();
            }
        }

        private void tabLv_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (rdoEmp.Checked == true)
            {
                dtpLStartDate.Value = DateTime.Today.AddDays(-30);
                dtpLEndDate.Value = DateTime.Today.AddDays(30);
                btnShowAttnStatus.PerformClick();
            }
        }

        private void btnShowAttnStatus_Click(object sender, EventArgs e)
        {
            if (rdoEmp.Checked == true)
            {
                LoadEmpAppList(Utility.UserId);
            }
            else
            {
                if (lbSubName.Text != "")
                {
                    LoadEmpAppList(lbSubName.Text);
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
            if (rdoEmp.Checked == true)
            {
                if (dgvAttnAppList.Rows.Count > 0)
                {
                    if (e.ColumnIndex == 13 && e.RowIndex != -1)
                    {
                        if (dgvAttnAppList.CurrentRow.Cells[10].Value.ToString() == "No"
                            && dgvAttnAppList.CurrentRow.Cells[7].Value.ToString() == "Pending"
                            && dgvAttnAppList.CurrentRow.Cells[8].Value.ToString() == "Pending"
                            && dgvAttnAppList.CurrentRow.Cells[9].Value.ToString() == "Pending")
                           {
                            DialogResult dr = MessageBox.Show("Do you want to delete this Application ??", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
                            if (dr == DialogResult.Yes)
                            {
                                string Serial = dgvAttnAppList.CurrentRow.Cells[0].Value.ToString();
                                string Emp_ID = txtEmpID.Text;

                                EmployeeJobInformation Proc = this.PopulateAprovalData(Serial, Emp_ID);
                                short j = hmsSC.UpdateLvNAttnApplication(Proc);
                                if (j > 0)
                                {
                                    MessageBox.Show("Application cancel successful", Utility.MessageSuccessCaption, MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    btnShowAttnStatus.PerformClick();
                                }
                                else
                                {

                                }
                            }
                        }
                    }

                }
            }
        }
        private EmployeeJobInformation PopulateAprovalData(string Serial, string Emp_ID)
        {
            EmployeeJobInformation info = new EmployeeJobInformation();
            EmployeeMaster oEmpMas = new EmployeeMaster();
            oEmpMas.EmpId = Emp_ID;
            info.EmployeeMaster = oEmpMas;

            EmpLeaveRegister oEmpLeaveRegis = new EmpLeaveRegister();
            oEmpLeaveRegis.Serial = Serial;
            info.EmpLeaveRegister = oEmpLeaveRegis;

            DepartmentUnit o = new DepartmentUnit();
            o.UnitId = Utility.UserUnitID;
            info.DepartmentUnit = o;
            info.UpdateType = "A";
            EntryParameter ep = new EntryParameter();
            ep.CompanyID = Utility.CompanyID;
            ep.EntryBy = Utility.UserId;
            ep.UpdateBy = Utility.UserId;
            ep.LocationID = Utility.LocationID;
            ep.MachineID = Utility.MachineID;
            info.Entryparameter = ep;
            return info;
        }
    }
}
