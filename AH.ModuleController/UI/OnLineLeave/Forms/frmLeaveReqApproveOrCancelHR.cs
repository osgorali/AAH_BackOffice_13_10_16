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
    public partial class frmLeaveReqApproveOrCancelHR : AH.Shared.UI.frmSmartFormStandard
    {
        HRSR.HRWSClient hmsSC = new HRSR.HRWSClient();
        List<EmployeeJobInformation> LvAppList;
        List<EmployeeJobInformation> AttnAppList;
        private string type = "";
        public frmLeaveReqApproveOrCancelHR(string typeGot)
        {
            InitializeComponent();
            this.type = typeGot;
        }
        private void frmLeaveReqApproveOrCancelHR_Load(object sender, EventArgs e)
        {
            //lblType.Text = string.Empty;
            FormatdgvLeaveList();
            FormatdgvAttnAppList();

            dtpStartDate.Format = DateTimePickerFormat.Custom;
            dtpStartDate.CustomFormat = "dd/MM/yyyy";
            dtpStartDate.Value = DateTime.Today.AddDays(-30);

            dtpEndDate.Format = DateTimePickerFormat.Custom;
            dtpEndDate.CustomFormat = "dd/MM/yyyy";
            dtpEndDate.Value = DateTime.Today.AddDays(30);

            cboDeptType.DisplayMember = "Value";
            cboDeptType.ValueMember = "Key";
            cboDeptType.DataSource = new BindingSource(Utility.GetDeptTypes(), null);
            if (type == "A")
            {
                tabLvNAttn.SelectedIndex = 1;
            }
            if (type == "L")
            {
                tabLvNAttn.SelectedIndex = 0;
            }
            rdoAll.Checked = true;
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
            dgvAttnAppList.ColumnCount = 14;

            dgvAttnAppList.Columns[0].Name = "Serial";
            dgvAttnAppList.Columns[0].Width = 0;
            dgvAttnAppList.Columns[0].Visible = false;

            dgvAttnAppList.Columns[1].Name = "Department";
            dgvAttnAppList.Columns[1].Width = 100;
            dgvAttnAppList.Columns[1].ReadOnly = true;

            dgvAttnAppList.Columns[2].Name = "Unit";
            dgvAttnAppList.Columns[2].Width = 120;
            dgvAttnAppList.Columns[2].ReadOnly = true;

            dgvAttnAppList.Columns[3].Name = "Emp ID";
            dgvAttnAppList.Columns[3].Width = 70;
            dgvAttnAppList.Columns[3].ReadOnly = true;

            dgvAttnAppList.Columns[4].Name = "Name";
            dgvAttnAppList.Columns[4].Width = 150;
            dgvAttnAppList.Columns[4].ReadOnly = true;

            dgvAttnAppList.Columns[5].Name = "Year";
            dgvAttnAppList.Columns[5].ReadOnly = true;
            dgvAttnAppList.Columns[5].Width = 38;

            dgvAttnAppList.Columns[6].Name = "Attendance Date";
            dgvAttnAppList.Columns[6].ReadOnly = true;
            dgvAttnAppList.Columns[6].Width = 120;

            dgvAttnAppList.Columns[7].Name = "Attendance InTime";
            dgvAttnAppList.Columns[7].ReadOnly = true;
            dgvAttnAppList.Columns[7].Width = 100;

            dgvAttnAppList.Columns[8].Name = "Attendance OutTime";
            dgvAttnAppList.Columns[8].ReadOnly = true;
            dgvAttnAppList.Columns[8].Width = 100;

            dgvAttnAppList.Columns[9].Name = "Working Hours";
            dgvAttnAppList.Columns[9].ReadOnly = true;
            dgvAttnAppList.Columns[9].Width = 80;

            dgvAttnAppList.Columns[10].Name = "Reason of Attendance Application";
            dgvAttnAppList.Columns[10].ReadOnly = true;
            dgvAttnAppList.Columns[10].Width = 270;

            dgvAttnAppList.Columns[11].Name = "Application Date";
            dgvAttnAppList.Columns[11].ReadOnly = true;
            dgvAttnAppList.Columns[11].Width = 120;

            dgvAttnAppList.Columns[12].Name = "Supervisor Approval";
            dgvAttnAppList.Columns[12].ReadOnly = true;
            dgvAttnAppList.Columns[12].Width = 190;

            dgvAttnAppList.Columns[13].Name = "HOD Approval";
            dgvAttnAppList.Columns[13].ReadOnly = true;
            dgvAttnAppList.Columns[13].Width = 190;

            dgvAttnAppList.Columns.Add(CreateGridColumnButtonFormat1("Approve", "Approve", "Approve", 65));
            dgvAttnAppList.Columns.Add(CreateGridColumnButtonFormat2("Reject", "Reject", "Reject", 65));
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
            dgvLeaveList.ColumnCount = 22;

            dgvLeaveList.Columns[0].Name = "Serial";
            dgvLeaveList.Columns[0].Width = 0;
            dgvLeaveList.Columns[0].Visible = false;

            dgvLeaveList.Columns[1].Name = "Department";
            dgvLeaveList.Columns[1].Width = 85;
            dgvLeaveList.Columns[1].ReadOnly = true;

            dgvLeaveList.Columns[2].Name = "Unit";
            dgvLeaveList.Columns[2].Width = 117;
            dgvLeaveList.Columns[2].ReadOnly = true;

            dgvLeaveList.Columns[3].Name = "Emp ID";
            dgvLeaveList.Columns[3].Width = 45;
            dgvLeaveList.Columns[3].ReadOnly = true;

            dgvLeaveList.Columns[4].Name = "Name";
            dgvLeaveList.Columns[4].Width = 120;
            dgvLeaveList.Columns[4].ReadOnly = true;

            dgvLeaveList.Columns[5].Name = "Year";
            dgvLeaveList.Columns[5].ReadOnly = true;
            dgvLeaveList.Columns[5].Width = 40;

            dgvLeaveList.Columns[6].Name = "Leave Type";
            dgvLeaveList.Columns[6].Visible = false;

            dgvLeaveList.Columns[7].Name = "Leave Type";
            dgvLeaveList.Columns[7].ReadOnly = true;
            dgvLeaveList.Columns[7].Width = 80;

            dgvLeaveList.Columns[8].Name = "Leave Start";
            dgvLeaveList.Columns[8].ReadOnly = true;
            dgvLeaveList.Columns[8].Width = 80;

            dgvLeaveList.Columns[9].Name = "Leave End";
            dgvLeaveList.Columns[9].ReadOnly = true;
            dgvLeaveList.Columns[9].Width = 80;

            dgvLeaveList.Columns[10].Name = "Days";
            dgvLeaveList.Columns[10].ReadOnly = true;
            dgvLeaveList.Columns[10].Width = 40;

            dgvLeaveList.Columns[11].Name = "Leave Cause";
            dgvLeaveList.Columns[11].ReadOnly = true;
            dgvLeaveList.Columns[11].Width = 130;

            dgvLeaveList.Columns[12].Name = "Leave With Pay";
            dgvLeaveList.Columns[12].ReadOnly = false;
            dgvLeaveList.Columns[12].Width = 55;

            dgvLeaveList.Columns[13].Name = "Leave Without Pay";
            dgvLeaveList.Columns[13].ReadOnly = false;
            dgvLeaveList.Columns[13].Width = 60;

            dgvLeaveList.Columns[14].Name = "Address";
            dgvLeaveList.Columns[14].ReadOnly = true;
            dgvLeaveList.Columns[14].Width = 130;

            dgvLeaveList.Columns[15].Name = "Contact Number";
            dgvLeaveList.Columns[15].ReadOnly = true;
            dgvLeaveList.Columns[15].Width = 85;

            dgvLeaveList.Columns[16].Name = "Responsibility Holder ID";
            dgvLeaveList.Columns[16].Visible = false;

            dgvLeaveList.Columns[17].Name = "Responsibility Holder";
            dgvLeaveList.Columns[17].ReadOnly = true;
            dgvLeaveList.Columns[17].Width = 100;

            dgvLeaveList.Columns[18].Name = "HOD1";
            dgvLeaveList.Columns[18].Visible = false;

            dgvLeaveList.Columns[19].Name = "Application Date";
            dgvLeaveList.Columns[19].ReadOnly = true;
            dgvLeaveList.Columns[19].Width = 85;

            dgvLeaveList.Columns[20].Name = "Supervisor Approval";
            dgvLeaveList.Columns[20].ReadOnly = true;
            dgvLeaveList.Columns[20].Width = 165;

            dgvLeaveList.Columns[21].Name = "HOD Approval";
            dgvLeaveList.Columns[21].ReadOnly = true;
            dgvLeaveList.Columns[21].Width = 165;

            dgvLeaveList.Columns.Add(CreateGridColumnButtonFormat1("Approve", "Approve", "Approve", 65));
            dgvLeaveList.Columns.Add(CreateGridColumnButtonFormat2("Reject", "Reject", "Reject", 55));

        }

        public DataGridViewButtonColumn CreateGridColumnButtonFormat1(string name, string buttonText, string headerTest, int width)
        {
            DataGridViewButtonColumn oButton = new DataGridViewButtonColumn();
            oButton.HeaderText = headerTest;
            oButton.Name = name;
            oButton.Text = buttonText;
            oButton.DefaultCellStyle.BackColor = Color.Green;
            oButton.DefaultCellStyle.ForeColor = Color.White;
            oButton.DefaultCellStyle.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            oButton.Width = width;
            oButton.UseColumnTextForButtonValue = true;
            return oButton;
        }
        public DataGridViewButtonColumn CreateGridColumnButtonFormat2(string name, string buttonText, string headerTest, int width)
        {
            DataGridViewButtonColumn oButton = new DataGridViewButtonColumn();
            oButton.HeaderText = headerTest;
            oButton.Name = name;
            oButton.Text = buttonText;
            oButton.DefaultCellStyle.BackColor = Color.Crimson;
            oButton.DefaultCellStyle.ForeColor = Color.White;
            oButton.DefaultCellStyle.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            oButton.Width = width;
            oButton.UseColumnTextForButtonValue = true;
            return oButton;
        }

        private void rdoAll_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoAll.Checked == true)
            {
                cboDeptType.Enabled = false;
                cboDeptGrp.Enabled = false;
                cboDepartment.Enabled = false;
                cboUnit.Enabled = false;
                txtSearchEmp.Enabled = false;

                if (tabLvNAttn.SelectedIndex == 0)
                {
                    loadLeaveListData("", "", "");
                }
                if (tabLvNAttn.SelectedIndex == 1)
                {
                    loadAttnListData("", "", "");
                }
            }

            //string startTime = "7:00 PM";
            //string endTime = "8:00 AM";
            //string a  = startTime.ToString("HH:mm");
           

            //TimeSpan duration = DateTime.Parse(endTime).Subtract(DateTime.Parse(startTime));

            //Console.WriteLine(duration);
            //Console.ReadKey();
        }
        private void loadAttnListData(string dpt, string dptUnit, string Emp_ID)
        {
            dgvAttnAppList.Rows.Clear();
            int i = 0;
            AttnAppList = hmsSC.GetAttnAppListForHR(dpt, dptUnit, Emp_ID).ToList();
            if (AttnAppList.Count > 0)
            {
                foreach (EmployeeJobInformation ds in AttnAppList)
                {
                    dgvAttnAppList.Rows.Add(1);
                    dgvAttnAppList.Rows[i].Cells[0].Value = ds.EmpLeaveRegister.Serial;
                    dgvAttnAppList.Rows[i].Cells[1].Value = ds.Department.DepartmentTitle;
                    dgvAttnAppList.Rows[i].Cells[2].Value = ds.DepartmentUnit.UnitTitle;
                    dgvAttnAppList.Rows[i].Cells[3].Value = ds.EmployeeMaster.EmpId;
                    dgvAttnAppList.Rows[i].Cells[4].Value = ds.EmployeeMaster.Name;
                    dgvAttnAppList.Rows[i].Cells[5].Value = ds.EmpLeaveRegister.year;

                    dgvAttnAppList.Rows[i].Cells[6].Value = ds.EmpLeaveRegister.StartDate.Value.ToString("dd/MM/yyyy");
                    dgvAttnAppList.Rows[i].Cells[7].Value = ds.Attendence.InTime;
                    dgvAttnAppList.Rows[i].Cells[8].Value = ds.Attendence.OutTime;
                    dgvAttnAppList.Rows[i].Cells[9].Value = ds.Attendence.WorkingHours.ToString();
                    dgvAttnAppList.Rows[i].Cells[10].Value = ds.EmpLeaveRegister.Remarks;

                    dgvAttnAppList.Rows[i].Cells[11].Value = ds.Entryparameter.EntryDate.ToString("dd/MM/yyyy");
                    dgvAttnAppList.Rows[i].Cells[12].Value = ds.EmpLeaveRegister.IsSVApproved;
                    dgvAttnAppList.Rows[i].Cells[13].Value = ds.EmpLeaveRegister.IsHODApproved;

                    i = i + 1;
                }
                dgvAttnAppList.ClearSelection();
            }
            else
            {
                return;
            }
        }

        private void rdoByDept_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoByDept.Checked == true)
            {
                cboUnit.Enabled = false;
                txtSearchEmp.Enabled = false;

                cboDeptType.Enabled = true;
                cboDeptGrp.Enabled = true;
                cboDepartment.Enabled = true;

                cboDeptType.Select();
            }
        }

        private void rdoByUnit_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoByUnit.Checked == true)
            {
                txtSearchEmp.Enabled = false;

                cboDeptType.Enabled = true;
                cboDeptGrp.Enabled = true;
                cboDepartment.Enabled = true;
                cboUnit.Enabled = true;

                cboDeptType.Select();
            }
        }

        private void rdoByEmpID_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoByEmpID.Checked == true)
            {
                cboDeptType.Enabled = false;
                cboDeptGrp.Enabled = false;
                cboDepartment.Enabled = false;
                cboUnit.Enabled = false;

                txtSearchEmp.Enabled = true;
            }
        }

        private void loadLeaveListData( string dpt, string dptUnit, string Emp_ID)
        {
            dgvLeaveList.Rows.Clear();
            int i = 0;
            LvAppList = hmsSC.GetLeaveAppListForHR(dpt, dptUnit, Emp_ID).ToList();
            if (LvAppList.Count > 0)
            {
                foreach (EmployeeJobInformation ds in LvAppList)
                {
                    dgvLeaveList.Rows.Add(1);
                    dgvLeaveList.Rows[i].Cells[0].Value = ds.EmpLeaveRegister.Serial;
                    dgvLeaveList.Rows[i].Cells[1].Value = ds.Department.DepartmentTitle;
                    dgvLeaveList.Rows[i].Cells[2].Value = ds.DepartmentUnit.UnitTitle;
                    dgvLeaveList.Rows[i].Cells[3].Value = ds.EmployeeMaster.EmpId;
                    dgvLeaveList.Rows[i].Cells[4].Value = ds.EmployeeMaster.Name;
                    dgvLeaveList.Rows[i].Cells[5].Value = ds.EmpLeaveRegister.year;

                    dgvLeaveList.Rows[i].Cells[6].Value = ds.EmpLeaveRegister.LeaveType.TypeID;
                    dgvLeaveList.Rows[i].Cells[7].Value = ds.EmpLeaveRegister.LeaveType.TypeTitle;
                    dgvLeaveList.Rows[i].Cells[8].Value = ds.EmpLeaveRegister.StartDate.Value.ToString("dd/MM/yyyy");
                    dgvLeaveList.Rows[i].Cells[9].Value = ds.EmpLeaveRegister.EndDate.Value.ToString("dd/MM/yyyy");
                    dgvLeaveList.Rows[i].Cells[10].Value = ds.EmpLeaveRegister.LeaveDays;
                    dgvLeaveList.Rows[i].Cells[11].Value = ds.EmpLeaveRegister.LeaveCauseFlag;

                    dgvLeaveList.Rows[i].Cells[12].Value = Convert.ToInt32(ds.EmpLeaveRegister.LeaveDays);
                    dgvLeaveList.Rows[i].Cells[13].Value = "0";

                    dgvLeaveList.Rows[i].Cells[14].Value = ds.EmpLeaveRegister.AddrtessWhileOnLeave;
                    dgvLeaveList.Rows[i].Cells[15].Value = ds.EmpLeaveRegister.ContractNumberWhileOnLeave;
                    dgvLeaveList.Rows[i].Cells[16].Value = ds.EmpLeaveRegister.ResponsibilityHolderID ;
                    dgvLeaveList.Rows[i].Cells[17].Value = ds.EmpLeaveRegister.ResponsibilityHolderName;
                    dgvLeaveList.Rows[i].Cells[18].Value = ds.Head1;
                    dgvLeaveList.Rows[i].Cells[19].Value = ds.Entryparameter.EntryDate.ToString("dd/MM/yyyy");
                    dgvLeaveList.Rows[i].Cells[20].Value = ds.EmpLeaveRegister.IsSVApproved;
                    dgvLeaveList.Rows[i].Cells[21].Value = ds.EmpLeaveRegister.IsHODApproved;
                    i = i + 1;
                }
                dgvLeaveList.ClearSelection();
            }
            else
            {
                return;
            }
        }
        private void cboDeptType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboDeptType.SelectedValue != null)
            {
                cboDeptGrp.DisplayMember = "Value";
                cboDeptGrp.ValueMember = "Key";
                cboDeptGrp.DataSource = new BindingSource(hmsSC.GetDeptGroupDicByType(cboDeptType.SelectedValue.ToString()), null);
            }
        }

        private void cboDeptGrp_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboDeptGrp.SelectedValue != null)
            {
                cboDepartment.DisplayMember = "Value";
                cboDepartment.ValueMember = "Key";
                cboDepartment.DataSource = new BindingSource(hmsSC.GetDepartmentsetupDic(null, cboDeptGrp.SelectedValue.ToString()), null);
            }
        }

        private void cboDepartment_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboDepartment.SelectedValue != "")
            {
                cboUnit.DisplayMember = "Value";
                cboUnit.ValueMember = "Key";
                cboUnit.DataSource = new BindingSource(Utility.VerifyDic(hmsSC.GetDeptUnitDic(cboDeptGrp.SelectedValue.ToString(), cboDepartment.SelectedValue.ToString())), null);

                if (rdoByDept.Checked == true)
                {
                    if (cboDepartment.SelectedValue != "")
                    {
                        if (tabLvNAttn.SelectedIndex == 0)
                        {
                            loadLeaveListData(cboDepartment.SelectedValue.ToString(), "", "");
                        }
                        if (tabLvNAttn.SelectedIndex == 1)
                        {
                            loadAttnListData(cboDepartment.SelectedValue.ToString(), "", "");
                        }
                    }
                }
            }
        }

        private void cboUnit_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (rdoByUnit.Checked == true)
            {
                if (cboUnit.SelectedValue != "")
                {
                    if (tabLvNAttn.SelectedIndex == 0)
                    {
                        loadLeaveListData(cboDepartment.SelectedValue.ToString(), cboUnit.SelectedValue.ToString(), "");
                    }
                    if (tabLvNAttn.SelectedIndex == 1)
                    {
                        loadAttnListData(cboDepartment.SelectedValue.ToString(), cboUnit.SelectedValue.ToString(), "");
                    }
                }                
            }
        }

        private void txtSearchEmp_KeyUp(object sender, KeyEventArgs e)
        {
            if (txtSearchEmp.Text.ToUpper().Length == 4)
            {
                EmployeeMaster oEmpMas = new EmployeeMaster();

                oEmpMas = hmsSC.GetEmployeeInfoForLeave(txtSearchEmp.Text);
                if (oEmpMas.IsSentToDropList == "0")
                {
                    if (oEmpMas.EmpId != "")
                    {
                        if (tabLvNAttn.SelectedIndex == 0)
                        {
                            loadLeaveListData("", "", oEmpMas.EmpId);
                        }
                        if (tabLvNAttn.SelectedIndex == 1)
                        {
                            loadAttnListData("", "", oEmpMas.EmpId);
                        }
                    }
                }
                else if (oEmpMas.IsSentToDropList == "1")
                {
                    MessageBox.Show("Drop Listed Employee ID !!!", "HRM", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("Employee ID Not Found!!!", "HRM", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }
        
        private void dgvLeaveList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvLeaveList.Rows.Count > 0)
            {
                if (e.ColumnIndex == 22 && e.RowIndex != -1)
                {
                    try
                    {
                        EmpLeaveRegister oEmpLvRegis = this.PopulateLeaveRegister();
                        string i = hmsSC.SaveLeaveRequisitionHR(oEmpLvRegis);
                        if (i != "0")
                        {
                            MessageBox.Show(i, Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                        else if (i == "0")
                        {
                            string Serial = dgvLeaveList.CurrentRow.Cells[0].Value.ToString();
                            string Emp_ID = dgvLeaveList.CurrentRow.Cells[3].Value.ToString();

                            EmployeeJobInformation Proc = this.PopulateAprovalData(Serial, Emp_ID, "4", 1, "");
                            short j = hmsSC.AcceptORRejectLVApp(Proc);
                            if(j > 0)
                            {
                                MessageBox.Show("Application Approved", Utility.MessageSuccessCaption, MessageBoxButtons.OK, MessageBoxIcon.Information);
                                ReloadDataAfterSave();
                            }
                            else
                            {

                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.ToString(), Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                if (e.ColumnIndex == 23 && e.RowIndex != -1)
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

        private EmpLeaveRegister PopulateLeaveRegister()
        {
            EmpLeaveRegister oEmpLeaveRegis = new EmpLeaveRegister();

            EmployeeMaster oEmpMas = new EmployeeMaster();
            oEmpMas.EmpId = dgvLeaveList.CurrentRow.Cells[3].Value.ToString();
            oEmpLeaveRegis.EmployeeMaster = oEmpMas;

            oEmpLeaveRegis.year = dgvLeaveList.CurrentRow.Cells[5].Value.ToString();
            oEmpLeaveRegis.SalCycleId = "";

            LeaveType oLvTp = new LeaveType();
            oLvTp.TypeID = dgvLeaveList.CurrentRow.Cells[6].Value.ToString();
            oEmpLeaveRegis.LeaveType = oLvTp;

            oEmpLeaveRegis.StartDate = DateTime.ParseExact(dgvLeaveList.CurrentRow.Cells[8].Value.ToString(), "dd/MM/yyyy", new System.Globalization.CultureInfo("en-GB"));
            oEmpLeaveRegis.EndDate = DateTime.ParseExact(dgvLeaveList.CurrentRow.Cells[9].Value.ToString(), "dd/MM/yyyy", new System.Globalization.CultureInfo("en-GB"));
            oEmpLeaveRegis.LeaveCauseFlag = dgvLeaveList.CurrentRow.Cells[11].Value.ToString();
            oEmpLeaveRegis.AddrtessWhileOnLeave = dgvLeaveList.CurrentRow.Cells[14].Value.ToString();
            oEmpLeaveRegis.ResponsibilityHolderID = dgvLeaveList.CurrentRow.Cells[16].Value.ToString();
            oEmpLeaveRegis.ApprovedByID = dgvLeaveList.CurrentRow.Cells[18].Value.ToString();
            oEmpLeaveRegis.ApprovedByHR = Utility.UserId;
            oEmpLeaveRegis.RemarksHR = "";
            oEmpLeaveRegis.WithPayDays = Convert.ToDouble(dgvLeaveList.CurrentRow.Cells[12].Value.ToString());
            oEmpLeaveRegis.WithoutPayDays = Convert.ToDouble(dgvLeaveList.CurrentRow.Cells[13].Value.ToString());

            EntryParameter ep = new EntryParameter();
            ep.CompanyID = Utility.CompanyID;
            ep.EntryBy = Utility.UserId;
            ep.UpdateBy = Utility.UserId;
            ep.LocationID = Utility.LocationID;
            ep.MachineID = Utility.MachineID;
            oEmpLeaveRegis.EntryParameter = ep;

            return oEmpLeaveRegis;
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
                    string Emp_ID = dgvLeaveList.CurrentRow.Cells[3].Value.ToString();
                    EmployeeJobInformation Proc = this.PopulateAprovalData(Serial, Emp_ID, "4", 2, txtLvCnclRsn.Text);
                    short i = hmsSC.AcceptORRejectLVApp(Proc);
                    if (i == 0)
                    {

                    }
                    else
                    {
                        ReloadDataAfterSave();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString(), Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void ReloadDataAfterSave()
        {
            grpLeaveCancelInfo.SendToBack();
            txtLvCnclRsn.Text = string.Empty;
            if (rdoAll.Checked == true)
            {
                if (tabLvNAttn.SelectedIndex == 0)
                {
                    loadLeaveListData("", "", "");
                }
                if (tabLvNAttn.SelectedIndex == 1)
                {
                    loadAttnListData("", "", "");
                }
            }
            else if (rdoByDept.Checked == true)
            {
                if (cboDepartment.SelectedValue != "")
                {
                    if (tabLvNAttn.SelectedIndex == 0)
                    {
                        loadLeaveListData(cboDepartment.SelectedValue.ToString(), "", "");
                    }
                    if (tabLvNAttn.SelectedIndex == 1)
                    {
                        loadAttnListData(cboDepartment.SelectedValue.ToString(), "", "");
                    }
                }
            }
            else if (rdoByUnit.Checked == true)
            {
                if (cboUnit.SelectedValue != "")
                {
                    if (tabLvNAttn.SelectedIndex == 0)
                    {
                        loadLeaveListData(cboDepartment.SelectedValue.ToString(), cboUnit.SelectedValue.ToString(), "");
                    }
                    if (tabLvNAttn.SelectedIndex == 1)
                    {
                        loadAttnListData(cboDepartment.SelectedValue.ToString(), cboUnit.SelectedValue.ToString(), "");
                    }
                } 
            }
            else
            {
                if (txtSearchEmp.Text  != "")
                {
                    if (tabLvNAttn.SelectedIndex == 0)
                    {
                        loadLeaveListData("", "", txtSearchEmp.Text);
                    }
                    if (tabLvNAttn.SelectedIndex == 1)
                    {
                        loadAttnListData("", "", txtSearchEmp.Text);
                    }
                }
            }
        }

        private void dgvLeaveList_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            if (e.ColumnIndex == 12  ||e.ColumnIndex == 13)
            {
                double i;
                if ((Convert.ToString(e.FormattedValue) != ""))
                {
                    if (!double.TryParse(Convert.ToString(e.FormattedValue), out i))
                    {
                        e.Cancel = true;
                        MessageBox.Show("Please enter Numeric Value", Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                    else
                    {
                        string searchWithinThis = Convert.ToString(e.FormattedValue);
                        if (searchWithinThis.StartsWith("00") || searchWithinThis.StartsWith(" ") || searchWithinThis.StartsWith("-"))
                        {
                            e.Cancel = true;
                            MessageBox.Show("Not a valid input", Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }
                }
            }
        }

        private void btnDoNotAccptAttn_Click(object sender, EventArgs e)
        {
            grpAttnCancelInfo.SendToBack();
            txtAttnCnclRsn.Text = string.Empty;
        }

        private void btnAttnCancel_Click(object sender, EventArgs e)
        {
            if (txtAttnCnclRsn.Text != "")
            {
                try
                {
                    string Serial = dgvAttnAppList.CurrentRow.Cells[0].Value.ToString();
                    string Emp_ID = dgvAttnAppList.CurrentRow.Cells[3].Value.ToString();
                    EmployeeJobInformation Proc = this.PopulateAprovalData(Serial, Emp_ID, "4", 2, txtAttnCnclRsn.Text);
                    short i = hmsSC.AcceptORRejectAttnApp(Proc);
                    if (i == 0)
                    {

                    }
                    else
                    {
                        grpAttnCancelInfo.SendToBack();
                        txtAttnCnclRsn.Text = string.Empty;
                        ReloadDataAfterSave();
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
                lblType.Text = "( Leave Application )";
                grpLeaveCancelInfo.SendToBack();
                txtLvCnclRsn.Text = string.Empty;
                if (rdoAll.Checked == true)
                {
                    loadLeaveListData("", "", "");
                }
                else if (rdoByDept.Checked == true)
                {
                    if (cboDepartment.SelectedValue != "")
                    {
                        loadLeaveListData(cboDepartment.SelectedValue.ToString(), "", "");
                    }
                }
                else if (rdoByUnit.Checked == true)
                {
                    if (cboUnit.SelectedValue != "")
                    {
                        loadLeaveListData(cboDepartment.SelectedValue.ToString(), cboUnit.SelectedValue.ToString(), "");
                    }
                }
                else
                {
                    if (txtSearchEmp.Text != "")
                    {
                        loadLeaveListData("", "", txtSearchEmp.Text);
                    }
                }
            }

            if (tabLvNAttn.SelectedIndex == 1)
            {
                lblType.Text = "( Attendance Application )";
                grpAttnCancelInfo.SendToBack();
                txtAttnCnclRsn.Text = string.Empty;
                if (rdoAll.Checked == true)
                {
                    loadAttnListData("", "", "");
                }
                else if (rdoByDept.Checked == true)
                {
                    if (cboDepartment.SelectedValue != "")
                    {
                       loadAttnListData(cboDepartment.SelectedValue.ToString(), "", "");
                    }
                }
                else if (rdoByUnit.Checked == true)
                {
                    if (cboUnit.SelectedValue != "")
                    {
                        loadAttnListData(cboDepartment.SelectedValue.ToString(), cboUnit.SelectedValue.ToString(), "");
                    }
                }
                else
                {
                    if (txtSearchEmp.Text != "")
                    {
                        loadAttnListData("", "", txtSearchEmp.Text);
                    }
                }
            }
        }

        private void dgvAttnAppList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvAttnAppList.Rows.Count > 0)
            {
                if (e.ColumnIndex == 14 && e.RowIndex != -1)
                {
                    try
                    {
                        string Serial = dgvAttnAppList.CurrentRow.Cells[0].Value.ToString();
                        string Emp_ID = dgvAttnAppList.CurrentRow.Cells[3].Value.ToString();
                        string date =   dgvAttnAppList.CurrentRow.Cells[6].Value.ToString();
                        string InTime = dgvAttnAppList.CurrentRow.Cells[7].Value.ToString();
                        string OutTime= dgvAttnAppList.CurrentRow.Cells[8].Value.ToString();
                        string WorkingMinutes = dgvAttnAppList.CurrentRow.Cells[9].Value.ToString();
                        string remarks = dgvAttnAppList.CurrentRow.Cells[10].Value.ToString();

                        Attendence oAttendence = this.PopulateAttendenceProcess(Emp_ID, date, InTime, OutTime, WorkingMinutes, remarks);
                        short i = hmsSC.ProcessManualAttendance(oAttendence);
                        if(i > 0)
                        {
                            EmployeeJobInformation Proc = this.PopulateAprovalData(Serial, Emp_ID, "4", 1, "");
                            short j = hmsSC.AcceptORRejectAttnApp(Proc);
                            if (j == 0)
                            {

                            }
                            else
                            {
                                MessageBox.Show("Application Approved", Utility.MessageSuccessCaption, MessageBoxButtons.OK, MessageBoxIcon.Information);
                                grpAttnCancelInfo.SendToBack();
                                txtAttnCnclRsn.Text = string.Empty;
                                ReloadDataAfterSave();
                            }
                        }
                        else
                        {

                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.ToString(), Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                if (e.ColumnIndex == 15 && e.RowIndex != -1)
                {
                    grpAttnCancelInfo.BringToFront();
                }
            }
        }
        private Attendence PopulateAttendenceProcess(string Emp_ID, string date, string InTime, string OutTime, string WorkingMinutes, string remarks)
        {

            Attendence oAttendence = new Attendence();
            oAttendence.WorkingMinutes = 0;
            oAttendence.EmpId = Emp_ID;
            oAttendence.AttendenceDate = date;   
            oAttendence.InTime = InTime;
            oAttendence.OutTime = OutTime;
            if (oAttendence.OutTime != "" && oAttendence.OutTime != null)
            {
                TimeSpan duration = DateTime.Parse(oAttendence.OutTime).Subtract(DateTime.Parse(oAttendence.InTime));
                if (duration != null)
                {
                    oAttendence.WorkingMinutes = Convert.ToDecimal(duration.TotalMinutes);
                }
            }
           
            oAttendence.Status = "P";
            oAttendence.Remarks = remarks;

            EntryParameter ep = new EntryParameter();
            ep.EntryBy = Utility.UserId;
            ep.CompanyID = Utility.CompanyID;
            ep.LocationID = Utility.LocationID;
            ep.MachineID = Utility.MachineID;
            oAttendence.EntryParameter = ep;
            return oAttendence;
        }

        private void dgvLeaveList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvLeaveList.Rows.Count > 0)
            {
                dgvLeaveList.CurrentRow.Selected = true;
            }
        }

        private void dgvAttnAppList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvAttnAppList.Rows.Count > 0)
            {
                dgvAttnAppList.CurrentRow.Selected = true;
            }
        }

        private void btnShowReport_Click(object sender, EventArgs e)
        {
            if (tabLvNAttn.SelectedIndex == 0)
            {
                AH.ModuleController.UI.HR.Reports.Viewer.frmReportViewer ofrmReportViewerHR = new AH.ModuleController.UI.HR.Reports.Viewer.frmReportViewer();
                ofrmReportViewerHR.selector = AH.ModuleController.UI.HR.Reports.Viewer.ViewerSelector.LvAppListHR;
                ofrmReportViewerHR.StartDate =Convert.ToDateTime(dtpStartDate.Value.ToShortDateString());
                ofrmReportViewerHR.EndDate = Convert.ToDateTime(dtpEndDate.Value.ToShortDateString());
                ofrmReportViewerHR.ReportSecondParameter = ofrmReportViewerHR.GetDateRange();
                ofrmReportViewerHR.strDeptGrp = "";
                ofrmReportViewerHR.strDept = "";
                ofrmReportViewerHR.strUnit = "";
                ofrmReportViewerHR.strEmpID = "";
                ofrmReportViewerHR.Sdate = dtpStartDate.Value.ToShortDateString();
                ofrmReportViewerHR.Edate = dtpEndDate.Value.ToShortDateString();
                ofrmReportViewerHR.ViewReport();
            }
            else
            {
                AH.ModuleController.UI.HR.Reports.Viewer.frmReportViewer ofrmReportViewerHR = new AH.ModuleController.UI.HR.Reports.Viewer.frmReportViewer();
                ofrmReportViewerHR.selector = AH.ModuleController.UI.HR.Reports.Viewer.ViewerSelector.AttnAppListHR;
                ofrmReportViewerHR.StartDate = Convert.ToDateTime(dtpStartDate.Value.ToShortDateString());
                ofrmReportViewerHR.EndDate = Convert.ToDateTime(dtpEndDate.Value.ToShortDateString());
                ofrmReportViewerHR.ReportSecondParameter = ofrmReportViewerHR.GetDateRange();
                ofrmReportViewerHR.strDeptGrp = "";
                ofrmReportViewerHR.strDept = "";
                ofrmReportViewerHR.strUnit = "";
                ofrmReportViewerHR.strEmpID = "";
                ofrmReportViewerHR.Sdate = dtpStartDate.Value.ToShortDateString();
                ofrmReportViewerHR.Edate = dtpEndDate.Value.ToShortDateString();
                ofrmReportViewerHR.ViewReport();
            }
        }
    }
}
