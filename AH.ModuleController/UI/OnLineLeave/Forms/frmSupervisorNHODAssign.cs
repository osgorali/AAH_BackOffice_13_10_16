using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using AH.DUtility;
using AH.ModuleController.HRSR;

namespace AH.ModuleController.UI.OnLineLeave.Forms
{
    public partial class frmSupervisorNHODAssign : AH.Shared.UI.frmSmartFormStandard
    {
        HRSR.HRWSClient hmsSC = new HRSR.HRWSClient();
        private List<DeptUnitAss> oDepts;
        private List<EmployeeJobInformation> oDeptUnits;

        public frmSupervisorNHODAssign()
        {
            InitializeComponent();
        }

        private void frmSupervisorNHODAssign_Load(object sender, EventArgs e)
        {
            dgvDeptFormat();
            dgvUnitFormat();
            dgvSupNHODListFormat();

            cboDeptType.DisplayMember = "Value";
            cboDeptType.ValueMember = "Key";
            cboDeptType.DataSource = new BindingSource(Utility.GetDeptTypes(), null);

            cboDepartmentType.DisplayMember = "Value";
            cboDepartmentType.ValueMember = "Key";
            cboDepartmentType.DataSource = new BindingSource(Utility.GetDeptTypes(), null);
        }

        private void dgvDeptFormat()
        {
            dgvDept.RowHeadersVisible = false;
            dgvDept.MultiSelect = false;
            dgvDept.AutoGenerateColumns = false;
            dgvDept.AllowUserToAddRows = false;
            dgvDept.DefaultCellStyle.Font = new Font("Tahoma", 10);
            dgvDept.ColumnHeadersDefaultCellStyle.Font = new Font("Tahoma", 10);
            dgvDept.RowTemplate.Height = 25;

            DataGridViewCheckBoxColumn chk = new DataGridViewCheckBoxColumn();
            dgvDept.Columns.Add(chk);
            chk.HeaderText = "Select";
            chk.Name = "chk";
            chk.Visible = true;
            chk.Width = 53;
            dgvDept.AutoGenerateColumns = false;

            DataGridViewTextBoxColumn DeptID = new DataGridViewTextBoxColumn();
            DeptID.Name = "DeptID";
            DeptID.DataPropertyName = "DeptID";
            DeptID.Width = 0;
            DeptID.Visible = false;
            dgvDept.Columns.Add(DeptID);

            DataGridViewTextBoxColumn Department = new DataGridViewTextBoxColumn();
            Department.Name = "Department";
            Department.DataPropertyName = "Department";
            Department.Width = 240;
            Department.ReadOnly = true;
            dgvDept.Columns.Add(Department);
        }
        private void dgvUnitFormat()
        {
            dgvUnit.RowHeadersVisible = false;
            dgvUnit.AutoGenerateColumns = false;
            dgvUnit.AllowUserToAddRows = false;
            dgvUnit.DefaultCellStyle.Font = new Font("Tahoma", 10);
            dgvUnit.ColumnHeadersDefaultCellStyle.Font = new Font("Tahoma", 10);
            dgvUnit.RowTemplate.Height = 25;
            //1098

            DataGridViewCheckBoxColumn chk = new DataGridViewCheckBoxColumn();
            dgvUnit.Columns.Add(chk);
            chk.HeaderText = "Select";
            chk.Name = "chk";
            chk.Visible = true;
            chk.Width = 50;
            dgvUnit.AutoGenerateColumns = false;
            #region hide
            DataGridViewTextBoxColumn DeptGrpID = new DataGridViewTextBoxColumn();
            DeptGrpID.Name = "DeptGrpID";
            DeptGrpID.DataPropertyName = "DeptGrpID";
            DeptGrpID.Width = 0;
            DeptGrpID.Visible = false;
            dgvUnit.Columns.Add(DeptGrpID);

            DataGridViewTextBoxColumn DeptID = new DataGridViewTextBoxColumn();
            DeptID.Name = "DeptID";
            DeptID.DataPropertyName = "DeptID";
            DeptID.Width = 0;
            DeptID.Visible = false;
            dgvUnit.Columns.Add(DeptID);


            DataGridViewTextBoxColumn UnitID = new DataGridViewTextBoxColumn();
            UnitID.Name = "UnitID";
            UnitID.DataPropertyName = "UnitID";
            UnitID.Width = 0;
            UnitID.Visible = false;
            dgvUnit.Columns.Add(UnitID);
            #endregion
            DataGridViewTextBoxColumn UnitTitle = new DataGridViewTextBoxColumn();
            UnitTitle.Name = "UnitTitle";
            UnitTitle.DataPropertyName = "UnitTitle";
            UnitTitle.Width = 200;
            UnitTitle.Visible = true;
            dgvUnit.Columns.Add(UnitTitle);
            #region hide
            DataGridViewTextBoxColumn Sup1ID = new DataGridViewTextBoxColumn();
            Sup1ID.Name = "Sup1ID";
            Sup1ID.DataPropertyName = "Sup1ID";
            Sup1ID.Width = 0;
            Sup1ID.Visible = false;
            dgvUnit.Columns.Add(Sup1ID);
            #endregion hide
            DataGridViewTextBoxColumn Sup1Name = new DataGridViewTextBoxColumn();
            Sup1Name.Name = "Supervisor1";
            Sup1Name.DataPropertyName = "Supervisor1";
            Sup1Name.Width = 200;
            Sup1Name.ReadOnly = true;
            dgvUnit.Columns.Add(Sup1Name);
            #region hide

            DataGridViewTextBoxColumn Sup2ID = new DataGridViewTextBoxColumn();
            Sup2ID.Name = "Sup2ID";
            Sup2ID.DataPropertyName = "Sup2ID";
            Sup2ID.Width = 0;
            Sup2ID.Visible = false;
            dgvUnit.Columns.Add(Sup2ID);
            #endregion hide
            DataGridViewTextBoxColumn Sup2Name = new DataGridViewTextBoxColumn();
            Sup2Name.Name = "Supervisor2";
            Sup2Name.DataPropertyName = "Supervisor2";
            Sup2Name.Width = 200;
            Sup2Name.ReadOnly = true;
            dgvUnit.Columns.Add(Sup2Name);
            #region hide

            DataGridViewTextBoxColumn HOD1ID = new DataGridViewTextBoxColumn();
            HOD1ID.Name = "HOD1ID";
            HOD1ID.DataPropertyName = "HOD1ID";
            HOD1ID.Width = 0;
            HOD1ID.Visible = false;
            dgvUnit.Columns.Add(HOD1ID);
            #endregion hide
            DataGridViewTextBoxColumn HOD1Name = new DataGridViewTextBoxColumn();
            HOD1Name.Name = "HOD1";
            HOD1Name.DataPropertyName = "HOD1";
            HOD1Name.Width = 200;
            HOD1Name.ReadOnly = true;
            dgvUnit.Columns.Add(HOD1Name);
            #region hide

            DataGridViewTextBoxColumn HOD2ID = new DataGridViewTextBoxColumn();
            HOD2ID.Name = "HOD2ID";
            HOD2ID.DataPropertyName = "HOD2ID";
            HOD2ID.Width = 0;
            HOD2ID.Visible = false;
            dgvUnit.Columns.Add(HOD2ID);
            #endregion hide
            DataGridViewTextBoxColumn HOD2Name = new DataGridViewTextBoxColumn();
            HOD2Name.Name = "HOD2";
            HOD2Name.DataPropertyName = "HOD2";
            HOD2Name.Width = 200;
            HOD2Name.ReadOnly = true;
            dgvUnit.Columns.Add(HOD2Name);

            dgvUnit.Columns.Add(CreateGridColumnButtonFormat1("Update", "Update", "Update", 100));
        }


        public DataGridViewButtonColumn CreateGridColumnButtonFormat1(string name, string buttonText, string headerTest, int width)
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
        private void dgvSupNHODListFormat()
        {
            dgvSupNHODList.RowHeadersVisible = false;
            dgvSupNHODList.MultiSelect = false;
            dgvSupNHODList.AutoGenerateColumns = false;
            dgvSupNHODList.AllowUserToAddRows = false;
            dgvSupNHODList.DefaultCellStyle.Font = new Font("Tahoma", 10);
            dgvSupNHODList.ColumnHeadersDefaultCellStyle.Font = new Font("Tahoma", 10);

            DataGridViewTextBoxColumn Authortype = new DataGridViewTextBoxColumn();
            Authortype.Name = "Authority type";
            Authortype.DataPropertyName = "Authority type";
            Authortype.Width = 290;
            Authortype.ReadOnly = true;
            dgvSupNHODList.Columns.Add(Authortype);

            DataGridViewTextBoxColumn EmpID = new DataGridViewTextBoxColumn();
            EmpID.Name = "ID";
            EmpID.DataPropertyName = "ID";
            EmpID.Width = 0;
            EmpID.Visible = false;
            dgvSupNHODList.Columns.Add(EmpID);

            DataGridViewTextBoxColumn EmpName = new DataGridViewTextBoxColumn();
            EmpName.Name = "Name";
            EmpName.DataPropertyName = "Name";
            EmpName.Width = 290;
            EmpName.ReadOnly = true;
            dgvSupNHODList.Columns.Add(EmpName);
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
            if (cboDepartment.SelectedValue != "")
            {
                cboUnit.DisplayMember = "Value";
                cboUnit.ValueMember = "Key";
                cboUnit.DataSource = new BindingSource(Utility.VerifyDic(hmsSC.GetDeptUnitDic(cboDepartmentGroup.SelectedValue.ToString(), cboDepartment.SelectedValue.ToString())), null);
            }
        }

        private void cboUnit_SelectedIndexChanged(object sender, EventArgs e)
        {
            // load grid data
        }

        private void btnShowDeptList_Click(object sender, EventArgs e)
        {
            try
            {
                dgvUnit.Rows.Clear();
                dgvDept.Rows.Clear();
                int i = 0;
                oDepts = hmsSC.GetDeptSetup(cboDeptGrp.SelectedValue.ToString()).ToList();
                if (oDepts.Count > 0)
                {
                    foreach (DeptUnitAss ds in oDepts)
                    {
                        dgvDept.Rows.Add(1);
                        dgvDept.Rows[i].Cells[1].Value = ds.Department.DepartmentID;
                        dgvDept.Rows[i].Cells[2].Value = ds.Department.DepartmentTitle; 
                        i = i + 1;
                    }
                    dgvDept.ClearSelection();
                }
                else
                {
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void dgvDept_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvDept.Rows.Count > 0)
            {
                dgvDept.CurrentRow.Selected = true;
                txtSupervisor1.Text = string.Empty;
                txtSupervisor2.Text = string.Empty;
                txtHOD1.Text = string.Empty;
                txtHOD2.Text = string.Empty;
                txtSupervisor1Name.Text = string.Empty;
                txtSupervisor2Name.Text = string.Empty;
                txtHOD1Name.Text = string.Empty;
                txtHOD2Name.Text = string.Empty;

                for (int i = 0; i < dgvDept.Rows.Count; i++)
                {
                    dgvDept.Rows[i].Cells["chk"].Value = false;
                }
                dgvDept.CurrentRow.Selected = true;
                dgvDept.CurrentRow.Cells["chk"].Value = true;
                string DptID = dgvDept.CurrentRow.Cells[1].Value.ToString();

                if (dgvDept.Rows.Count > 0)
                {
                    try
                    {
                        List<string> vf = new List<string>() { "cboDeptGrp", "cboDept" };
                        Control control = Utility.ReqFieldValidator(this, vf);
                        if (control != null)
                        {
                            MessageBox.Show(Utility.getFMS(control.Name) + Utility.Req, Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            control.Focus();
                            return;
                        }
                        try
                        {
                            dgvUnit.Rows.Clear();
                            int i = 0;
                            oDeptUnits = hmsSC.GetAssignedUnitForHNS(cboDeptGrp.SelectedValue.ToString(), DptID).ToList();
                            if (oDeptUnits.Count > 0)
                            {
                                foreach (EmployeeJobInformation ds in oDeptUnits)
                                {
                                    dgvUnit.Rows.Add(1);
                                    dgvUnit.Rows[i].Cells[1].Value = ds.DepartmentGroup.DepartmentGroupID;
                                    dgvUnit.Rows[i].Cells[2].Value = ds.Department.DepartmentID ;
                                    dgvUnit.Rows[i].Cells[3].Value = ds.DepartmentUnit.UnitId;
                                    dgvUnit.Rows[i].Cells[4].Value = ds.DepartmentUnit.UnitTitle;
                                    dgvUnit.Rows[i].Cells[5].Value = ds.Supervisor1;
                                    dgvUnit.Rows[i].Cells[6].Value = ds.Supervisor1Name;
                                    dgvUnit.Rows[i].Cells[7].Value = ds.Supervisor2;
                                    dgvUnit.Rows[i].Cells[8].Value = ds.Supervisor2Name;
                                    dgvUnit.Rows[i].Cells[9].Value = ds.Head1;
                                    dgvUnit.Rows[i].Cells[10].Value = ds.Head1Name;
                                    dgvUnit.Rows[i].Cells[11].Value = ds.Head2;
                                    dgvUnit.Rows[i].Cells[12].Value = ds.Head2Name;

                                    i = i + 1;
                                }
                                dgvUnit.ClearSelection();
                            }
                            else
                            {
                                return;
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
        }

        private void txtSupervisor1_KeyUp(object sender, KeyEventArgs e)
        {
            if (txtSupervisor1.Text.ToUpper().Length == 4)
            {
                txtSupervisor1Name.Text = "";
                EmployeeMaster oEmpMas = new EmployeeMaster();

                oEmpMas = hmsSC.GetEmpMaster(txtSupervisor1.Text);
                if (txtSupervisor1.Text != "")
                {
                    if (txtSupervisor1.Text == oEmpMas.EmpId)
                    {
                        txtSupervisor1Name.Text = oEmpMas.FirstName ;
                    }
                    else
                    {
                        txtSupervisor1.Text = string.Empty;
                        MessageBox.Show("Invalid EmployeeID!!!Please Enter Correct ID", "HRM", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            else
            {
                txtSupervisor1Name.Text = string.Empty;
            }
        }

        private void txtSupervisor2_KeyUp(object sender, KeyEventArgs e)
        {
            if (txtSupervisor2.Text.ToUpper().Length == 4)
            {
                txtSupervisor2Name.Text = "";
                EmployeeMaster oEmpMas = new EmployeeMaster();

                oEmpMas = hmsSC.GetEmpMaster(txtSupervisor2.Text);
                if (txtSupervisor2.Text != "")
                {
                    if (txtSupervisor2.Text == oEmpMas.EmpId)
                    {
                        txtSupervisor2Name.Text = oEmpMas.FirstName;
                    }
                    else
                    {
                        txtSupervisor2.Text = string.Empty;
                        MessageBox.Show("Invalid EmployeeID!!!Please Enter Correct ID", "HRM", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            else
            {
                txtSupervisor2Name.Text = string.Empty;
            }
        }

        private void txtHOD1_KeyUp(object sender, KeyEventArgs e)
        {
            if (txtHOD1.Text.ToUpper().Length == 4)
            {
                txtHOD1Name.Text = "";
                EmployeeMaster oEmpMas = new EmployeeMaster();

                oEmpMas = hmsSC.GetEmpMaster(txtHOD1.Text);
                if (txtHOD1.Text != "")
                {
                    if (txtHOD1.Text == oEmpMas.EmpId)
                    {
                        txtHOD1Name.Text = oEmpMas.FirstName;
                    }
                    else
                    {
                        txtHOD1.Text = string.Empty;
                        MessageBox.Show("Invalid EmployeeID!!!Please Enter Correct ID", "HRM", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            else
            {
                txtHOD1Name.Text = string.Empty;
            }
        }

        private void txtHOD2_KeyUp(object sender, KeyEventArgs e)
        {
            if (txtHOD2.Text.ToUpper().Length == 4)
            {
                txtHOD2Name.Text = "";
                EmployeeMaster oEmpMas = new EmployeeMaster();

                oEmpMas = hmsSC.GetEmpMaster(txtHOD2.Text);
                if (txtHOD2.Text != "")
                {
                    if (txtHOD2.Text == oEmpMas.EmpId)
                    {
                        txtHOD2Name.Text = oEmpMas.FirstName;
                    }
                    else
                    {
                        txtHOD2.Text = string.Empty;
                        MessageBox.Show("Invalid EmployeeID!!!Please Enter Correct ID", "HRM", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            else
            {
                txtHOD2Name.Text = string.Empty;
            }
        }

        private void btnAssignHODNSupervisor_Click(object sender, EventArgs e)
        {
            if (dgvUnit.Rows.Count > 0)
            {
                List<string> vf = new List<string>() { "txtSupervisor1", "txtHOD1ID"};
                Control control = Utility.ReqFieldValidator(this, vf);
                if (control != null)
                {
                    MessageBox.Show(Utility.getFMS(control.Name) + Utility.Req, Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    control.Focus();
                    return;
                }
                try
                {
                    EmployeeJobInformation oEmpJobInfo = this.PopulateHeadNSUPInfo();
                    short i = hmsSC.AssignDepartmentHeadNSupervisor(oEmpJobInfo);
                    if (i == 0)
                    {
                        MessageBox.Show(Utility.MistakeMsg, Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    else if (i > 0)
                    {
                        MessageBox.Show(Utility.InsertMsg, Utility.MessageSuccessCaption, MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Clear();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString(), Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void Clear()
        {
            btnShowDeptList.PerformClick();
            txtSupervisor1.Text = string.Empty;
            txtSupervisor2.Text = string.Empty;
            txtHOD1.Text = string.Empty;
            txtHOD2.Text = string.Empty;
            txtSupervisor1Name.Text = string.Empty;
            txtSupervisor2Name.Text = string.Empty;
            txtHOD1Name.Text = string.Empty;
            txtHOD2Name.Text = string.Empty;
        }

        private EmployeeJobInformation PopulateHeadNSUPInfo()
        {
            EmployeeJobInformation oEmpJobInfo = new EmployeeJobInformation();

            string UString = "";
            for (int i = 0; i < dgvUnit.Rows.Count; i++)
            {
                if (Convert.ToBoolean(dgvUnit.Rows[i].Cells["chk"].Value) == true)
                {
                    UString += dgvUnit.Rows[i].Cells[1].Value.ToString() + "¥"   //Dptgrp
                            +  dgvUnit.Rows[i].Cells[2].Value.ToString() + "¥"   //Dpt
                            +  dgvUnit.Rows[i].Cells[3].Value.ToString() + "¥";  //Unit
                    UString += "£";
                }
            }

            if (txtSupervisor2.Text != "" && txtHOD2.Text != "")
            {
                if ((txtSupervisor1.Text == txtHOD1.Text) || (txtSupervisor1.Text == txtHOD2.Text) || (txtSupervisor2.Text == txtHOD1.Text) || (txtSupervisor2.Text == txtHOD2.Text))
                {
                    oEmpJobInfo.ReportingPerson = "1";
                }
                else
                {
                    oEmpJobInfo.ReportingPerson = "0";
                }
            }
            else
            {
                if ((txtSupervisor1.Text == txtHOD1.Text) || (txtSupervisor1.Text == txtHOD2.Text) || (txtSupervisor2.Text == txtHOD1.Text))
                {
                    oEmpJobInfo.ReportingPerson = "1";
                }

                else
                {
                    oEmpJobInfo.ReportingPerson = "0";
                }
            }

            oEmpJobInfo.UnitString = UString;
            oEmpJobInfo.Supervisor1 = txtSupervisor1.Text;
            oEmpJobInfo.Supervisor2 = txtSupervisor2.Text;
            oEmpJobInfo.Head1 = txtHOD1.Text;
            oEmpJobInfo.Head2 = txtHOD2.Text;
                 
            EntryParameter ep = new EntryParameter();
            ep.EntryBy = Utility.UserId;
            ep.CompanyID = Utility.CompanyID;
            ep.LocationID = Utility.LocationID;
            ep.MachineID = Utility.MachineID;
            oEmpJobInfo.Entryparameter = ep;

            return oEmpJobInfo;
        }

        private void dgvUnit_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvUnit.Rows.Count > 0)
            {
                dgvUnit.CurrentRow.Selected = true;
                dgvUnit.CurrentRow.Cells["chk"].Value = true;

                txtSupervisor1.Text = string.Empty;
                txtSupervisor2.Text = string.Empty;
                txtHOD1.Text = string.Empty;
                txtHOD2.Text = string.Empty;
                txtSupervisor1Name.Text = string.Empty;
                txtSupervisor2Name.Text = string.Empty;
                txtHOD1Name.Text = string.Empty;
                txtHOD2Name.Text = string.Empty;
            }
        }

        private void dgvUnit_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvUnit.Rows.Count > 0)
            {
                if (e.ColumnIndex == 13 && e.RowIndex != -1)
                {
                    string Unit_ID = dgvUnit.Rows[e.RowIndex].Cells[3].Value.ToString();

                    if (Unit_ID != "")
                    {
                        txtSupervisor1.Text = dgvUnit.Rows[e.RowIndex].Cells[5].Value.ToString();
                        txtSupervisor2.Text = dgvUnit.Rows[e.RowIndex].Cells[7].Value.ToString();
                        txtHOD1.Text = dgvUnit.Rows[e.RowIndex].Cells[9].Value.ToString();
                        txtHOD2.Text = dgvUnit.Rows[e.RowIndex].Cells[11].Value.ToString();
                        txtSupervisor1Name.Text = dgvUnit.Rows[e.RowIndex].Cells[6].Value.ToString();
                        txtSupervisor2Name.Text = dgvUnit.Rows[e.RowIndex].Cells[8].Value.ToString();
                        txtHOD1Name.Text = dgvUnit.Rows[e.RowIndex].Cells[10].Value.ToString();
                        txtHOD2Name.Text = dgvUnit.Rows[e.RowIndex].Cells[12].Value.ToString();
                    }
                }
                else
                {
                    txtSupervisor1.Text = string.Empty;
                    txtSupervisor2.Text = string.Empty;
                    txtHOD1.Text = string.Empty;
                    txtHOD2.Text = string.Empty;
                    txtSupervisor1Name.Text = string.Empty;
                    txtSupervisor2Name.Text = string.Empty;
                    txtHOD1Name.Text = string.Empty;
                    txtHOD2Name.Text = string.Empty;
                }
            }
        }
        
    }
}
