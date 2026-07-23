using AH.DUtility;
using AH.ModuleController.HRSR;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Windows.Forms;
using System.Linq;
using AH.ModuleController.UI.HR.Reports.Viewer;
namespace AH.ModuleController.UI.HR.Forms
{
    public partial class fmrDutyRoasterNew : AH.Shared.UI.frmSmartFormStandard
    {
        HRSR.HRWSClient hmsSC = new HRSR.HRWSClient();

        private List<EmployeeMaster> employeeMasterList;
        private int i = 0;
        List<Shift> shiftList;
        public fmrDutyRoasterNew()
        {
            InitializeComponent();
        }

        public DataGridViewTextBoxColumn Create_Grid_Column(string pname, string htext, int cwidth, Boolean true_false, DataGridViewContentAlignment Align, Boolean read_only)
        {
            DataGridViewTextBoxColumn DutyDatecolumn = new DataGridViewTextBoxColumn();
            DutyDatecolumn.DataPropertyName = pname;
            DutyDatecolumn.HeaderText = htext;
            DutyDatecolumn.DefaultCellStyle.ForeColor = Color.Black;
            DutyDatecolumn.DefaultCellStyle.BackColor = Color.White;
            //DutyDatecolumn.DefaultCellStyle.ForeColor = Color.DimGray;
            //DutyDatecolumn.DefaultCellStyle.BackColor = Color.Wheat;
            DutyDatecolumn.Visible = true_false;
            DutyDatecolumn.DefaultCellStyle.Alignment = Align;
            DutyDatecolumn.Width = cwidth;
            DutyDatecolumn.ReadOnly = read_only;
            DutyDatecolumn.DefaultCellStyle.Font = new Font("Courier New", 12.4f, FontStyle.Regular);
            DutyDatecolumn.HeaderCell.Style.BackColor = Color.LightGreen; ;
            DutyDatecolumn.HeaderCell.Style.ForeColor = Color.Navy;
            DutyDatecolumn.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            return DutyDatecolumn;
        }

        private void grid_column()
        {
            dgvDutyRoster.Columns.Clear();
            string month = Convert.ToDateTime(cboMonth.Text.ToString()).ToString("MMM");
            string year = cboYear.Text.ToString();
            DateTime firstDay = Convert.ToDateTime(DateTime.Parse(month + ", 1 " + year, CultureInfo.InvariantCulture).ToString("dd/MM/yyyy"));
            DateTime lastDay = Convert.ToDateTime(firstDay.AddMonths(1).AddDays(-1).ToString("dd/MM/yyyy"));
            int LastDay = lastDay.Day;
            //DateTime fromDate = dtpStart.Value.Date;
            //DateTime toDate = dtpEnd.Value.Date;
            //var lngTotaldays = (toDate - fromDate).TotalDays + 1;
            dgvDutyRoster.Columns.Add(Create_Grid_Column("Name", "Name", 225, true, DataGridViewContentAlignment.TopLeft, true));
            dgvDutyRoster.Columns.Add((Create_Grid_Column("CardNo", "Card No", 50, true, DataGridViewContentAlignment.TopLeft, true)));
            dgvDutyRoster.Columns.Add(Create_Grid_Column("Designation", "Designation", 155, true, DataGridViewContentAlignment.TopLeft, true));
            for (int i = 1; i <= LastDay; i++)
            {
                DateTime dt = new DateTime(firstDay.Year, firstDay.Month, i);
                dgvDutyRoster.Columns.Add(Create_Grid_Column(dt.DayOfWeek.ToString().ToUpper().Substring(0, 3), dt.DayOfWeek.ToString().ToUpper().Substring(0, 3) + Environment.NewLine + i.ToString("00"), 50, true, DataGridViewContentAlignment.TopLeft, false));
            }
        }

        private void MakeSumGridColumn()
        {
            dgvDutyRosterSum.Columns.Clear();
            string month = Convert.ToDateTime(cboMonth.Text.ToString()).ToString("MMM");
            string year = cboYear.Text.ToString();
            DateTime firstDay = Convert.ToDateTime(DateTime.Parse(month + ", 1 " + year, CultureInfo.InvariantCulture).ToString("dd/MM/yyyy"));
            DateTime lastDay = Convert.ToDateTime(firstDay.AddMonths(1).AddDays(-1).ToString("dd/MM/yyyy"));
            int LastDay = lastDay.Day;
            dgvDutyRosterSum.Columns.Add(Create_Grid_Column("SHIFT", "SHIFT" + Environment.NewLine, 50, true, DataGridViewContentAlignment.TopLeft, true));
            for (int i = 1; i <= LastDay; i++)
            {
                DateTime dt = new DateTime(firstDay.Year, firstDay.Month, i);
                dgvDutyRosterSum.Columns.Add(Create_Grid_Column(dt.DayOfWeek.ToString().ToUpper().Substring(0, 3), dt.DayOfWeek.ToString().ToUpper().Substring(0, 3) + Environment.NewLine + i.ToString("00"), 50, true, DataGridViewContentAlignment.TopLeft, false));
            }
        }

        private void fmrDutyRoasterNew_Load(object sender, EventArgs e)
        {
            string deptGrp = Utility.UserDepartmentGroupID;
            string dept = Utility.UserDepartID;
            cboUnit.DisplayMember = "Value";
            cboUnit.ValueMember = "Key";
            cboUnit.DataSource = new BindingSource(hmsSC.GetUnitByDepartmentGroupAndDepartment(deptGrp, dept), null);

            cboYear.DisplayMember = "Value";
            cboYear.ValueMember = "Key";
            cboYear.DataSource = new BindingSource(Utility.GetNumbers(2015, 2025), null);
            cboYear.Text = DateTime.Now.ToString("yyyy");


            FormatdgvShiftData(dgvShift);
            LoaddgvShiftData();
            dgvShift.Visible = false;
        }

        private void FormatdgvShiftData(DataGridView dtv)
        {
            dtv.DefaultCellStyle.Font = new Font("Tahoma", 10);
            dtv.ColumnHeadersDefaultCellStyle.Font = new Font("Tahoma", 10);
            dtv.MultiSelect = false;
            dtv.AutoGenerateColumns = false;
            dtv.AllowUserToAddRows = false;
            dtv.RowHeadersVisible = false;

            DataGridViewTextBoxColumn id = new DataGridViewTextBoxColumn();
            id.Name = "ShiftId";
            id.DataPropertyName = "Shift Id";
            id.Visible = false;
            dtv.Columns.Add(id);

            DataGridViewTextBoxColumn shiftName = new DataGridViewTextBoxColumn();
            shiftName.Name = "ShiftName";
            shiftName.DataPropertyName = "Shift Name";
            shiftName.Width = 75;
            shiftName.ReadOnly = true;
            dtv.Columns.Add(shiftName);

            DataGridViewTextBoxColumn shiftTime = new DataGridViewTextBoxColumn();
            shiftTime.Name = "ShiftTime";
            shiftTime.DataPropertyName = "Shift Time";
            shiftTime.Width = 175;
            shiftTime.ReadOnly = true;
            dtv.Columns.Add(shiftTime);

        }
        private void LoaddgvShiftData()
        {
            shiftList = hmsSC.GetShiftList().ToList();
            dgvShift.Rows.Clear();
            int i = 0;
            foreach (var item in shiftList)
            {
                dgvShift.Rows.Add(1);
                dgvShift.Rows[i].Cells[0].Value = item.ShiftID;
                dgvShift.Rows[i].Cells[1].Value = item.ShiftInitial;
                dgvShift.Rows[i].Cells[2].Value = item.ShiftTiming;
                i = i + 1;
            }
        }

        private static string GetMonthName(int monthId)
        {
            string monthName = "";
            switch (monthId)
            {
                case 1:
                    monthName = "JAN";
                    break;
                case 2:
                    monthName = "FEB";
                    break;
                case 3:
                    monthName = "MAR";
                    break;
                case 4:
                    monthName = "APR";
                    break;
                case 5:
                    monthName = "MAY";
                    break;
                case 6:
                    monthName = "JUN";
                    break;
                case 7:
                    monthName = "JUL";
                    break;
                case 8:
                    monthName = "AUG";
                    break;
                case 9:
                    monthName = "SEP";
                    break;
                case 10:
                    monthName = "OCT";
                    break;
                case 11:
                    monthName = "NOV";
                    break;
                case 12:
                    monthName = "DEC";
                    break;
                default:
                    break;

            }
            return monthName;
        }
        private static int GetMonthId(string monthName)
        {
            int intDays = 0;
            switch (monthName.ToUpper())
            {
                case "JAN":
                    intDays = 1;
                    break;
                case "FEB":
                    intDays = 2;
                    break;
                case "MAR":
                    intDays = 3;
                    break;
                case "APR":
                    intDays = 4;
                    break;
                case "MAY":
                    intDays = 5;
                    break;
                case "JUN":
                    intDays = 6;
                    break;
                case "JUL":
                    intDays = 7;
                    break;
                case "AUG":
                    intDays = 8;
                    break;
                case "SEP":
                    intDays = 9;
                    break;
                case "OCT":
                    intDays = 10;
                    break;
                case "NOV":
                    intDays = 11;
                    break;
                case "DEC":
                    intDays = 12;
                    break;
                default:
                    break;

            }
            return intDays;
        }

        private void cboUnit_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboUnit.SelectedIndex > 0)
            {
                cboDesignation.DisplayMember = "Value";
                cboDesignation.ValueMember = "Key";
                cboDesignation.DataSource = new BindingSource(hmsSC.GetDesignationList(cboUnit.SelectedValue.ToString()), null);
            }
        }

        //private void PopulateDataToGrid(DataGridView dtv, List<EmployeeMaster> lst)
        //{
        //    try
        //    {
        //        dtv.Rows.Clear();
        //        int i = 0;
        //        if (lst.Count > 0)
        //        {
        //            foreach (EmployeeMaster employeeMaster in lst)
        //            {
        //                dtv.Rows.Add(1);
        //                dtv.Rows[i].Cells[0].Value = employeeMaster.EmpId;
        //                dtv.Rows[i].Cells[0].ReadOnly = true;
        //                dtv.Rows[i].Cells[1].Value = employeeMaster.FirstName;
        //                dtv.Rows[i].Cells[2].Value = employeeMaster.MiddleName;
        //                dtv.Rows[i].Cells[3].Value = employeeMaster.LastName;
        //                dtv.Rows[i].Cells[4].Value = employeeMaster.Designation.DesignationTitle;
        //                i = i + 1;
        //            }
        //            dtv.AllowUserToAddRows = false;
        //            dtv.CurrentCell = null;
        //            dtv.ClearSelection();
        //        }
        //        else
        //        {
        //            return;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show(ex.ToString(), Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        //        return;
        //    }
        //}

        //private void FormatGrid(DataGridView dtv)
        //{
        //    dtv.DefaultCellStyle.Font = new Font("Tahoma", 10);
        //    dtv.ColumnHeadersDefaultCellStyle.Font = new Font("Tahoma", 10);
        //    dtv.RowHeadersVisible = false;

        //    DataGridViewTextBoxColumn id = new DataGridViewTextBoxColumn();
        //    id.Name = "Card No";
        //    id.DataPropertyName = "EmpId";
        //    id.Width = 100;
        //    id.ReadOnly = true;
        //    dtv.Columns.Add(id);

        //    DataGridViewTextBoxColumn firstName = new DataGridViewTextBoxColumn();
        //    firstName.Name = "First Name";
        //    firstName.DataPropertyName = "FirstName";
        //    firstName.Width = 200;
        //    firstName.ReadOnly = true;
        //    dtv.Columns.Add(firstName);

        //    DataGridViewTextBoxColumn middleName = new DataGridViewTextBoxColumn();
        //    middleName.Name = "Middle Name";
        //    middleName.DataPropertyName = "MiddleName";
        //    middleName.Width = 200;
        //    middleName.Visible = true;
        //    dtv.Columns.Add(middleName);

        //    DataGridViewTextBoxColumn lastName = new DataGridViewTextBoxColumn();
        //    lastName.Name = "Last Name";
        //    lastName.DataPropertyName = "LastName";
        //    lastName.Width = 200;
        //    lastName.Visible = true;
        //    dtv.Columns.Add(lastName);

        //    DataGridViewTextBoxColumn designation = new DataGridViewTextBoxColumn();
        //    designation.Name = "Designation";
        //    designation.DataPropertyName = "Designation";
        //    designation.Width = 250;
        //    designation.Visible = true;
        //    dtv.Columns.Add(designation);
        //}

        //private void txtStaffID_Click(object sender, EventArgs e)
        //{
        //    if (employeeMasterList != null)
        //    {
        //        this.dgvDutyRostervGetData.Visible = true;
        //    }
        //}

        //private void txtStaffID_KeyUp(object sender, KeyEventArgs e)
        //{
        //    PopulateEmployeeByIdToGrid(dgvDutyRostervGetData, txtStaffID.Text);
        //    dgvDutyRostervGetData.Refresh();
        //    if (txtStaffID.Text.Length == 4)
        //    {
        //        if (dgvDutyRostervGetData.Rows.Count == 1)
        //        {
        //            dgvDutyRostervGetData.Focus();
        //        }
        //    }
        //}

        //private void txtStaffID_KeyDown(object sender, KeyEventArgs e)
        //{
        //    if (e.KeyCode == Keys.Enter)
        //    {
        //        for (int i = 0; i < dgvDutyRostervGetData.Rows.Count; i++)
        //        {
        //            if (dgvDutyRostervGetData.Rows[i].Selected == true)
        //            {
        //                txtStaffID.Text = dgvDutyRostervGetData.Rows[i].Cells[0].Value.ToString();
        //                lblDisplayEmpName.Text = dgvDutyRostervGetData.Rows[i].Cells[1].Value.ToString() + dgvDutyRostervGetData.Rows[i].Cells[2].Value.ToString() + dgvDutyRostervGetData.Rows[i].Cells[3].Value.ToString();
        //                lblDisplayDesignation.Text = dgvDutyRostervGetData.Rows[i].Cells[4].Value.ToString();
        //                dgvDutyRostervGetData.Visible = false;
        //            }
        //        }
        //    }
        //}

        //private void btnAdd_Click(object sender, EventArgs e)
        //{
        //    int index = dgvDutyRostervDutyRoster.Rows.Count == 0 ? 0 : dgvDutyRostervDutyRoster.Rows.Count;
        //    dgvDutyRostervDutyRoster.Rows.Add(1);
        //    dgvDutyRostervDutyRoster.Rows[index].Cells[0].Value = txtStaffID.Text;
        //    dgvDutyRostervDutyRoster.Rows[index].Cells[1].Value = lblDisplayEmpName.Text;
        //    dgvDutyRostervDutyRoster.Rows[index].Cells[2].Value = lblDisplayDesignation.Text;
        //    for (int i = 3; i < dgvDutyRostervDutyRoster.Rows[index].Cells.Count; i++)
        //    {
        //        dgvDutyRostervDutyRoster.Rows[index].Cells[i].Value = cboShift.Text;
        //    }
        //}

        //private void dgvDutyRostervGetData_KeyPress(object sender, KeyPressEventArgs e)
        //{
        //    for (int i = 0; i < dgvDutyRostervGetData.Rows.Count; i++)
        //    {
        //        if (dgvDutyRostervGetData.Rows[i].Selected == true)
        //        {
        //            txtStaffID.Text = dgvDutyRostervGetData.Rows[i].Cells[0].Value.ToString();
        //            lblDisplayEmpName.Text = dgvDutyRostervGetData.Rows[i].Cells[1].Value.ToString() + dgvDutyRostervGetData.Rows[i].Cells[2].Value.ToString() + dgvDutyRostervGetData.Rows[i].Cells[3].Value.ToString();
        //            lblDisplayDesignation.Text = dgvDutyRostervGetData.Rows[i].Cells[4].Value.ToString();
        //            dgvDutyRostervGetData.Visible = false;
        //        }
        //    }
        //}

        //private void pnlMain_Click(object sender, EventArgs e)
        //{
        //    dgvDutyRostervGetData.Visible = false;
        //}

        private void PopulateEmployeeMasterListToGrid()
        {
            if (chkAllInOneUnit.Checked == true)
            {
                int i = 0;
                dgvDutyRoster.Rows.Clear();
                try
                {
                    employeeMasterList = hmsSC.GetAllEmployeeMaster(cboUnit.SelectedValue.ToString(), "").ToList();
                    if (employeeMasterList != null)
                    {
                        foreach (EmployeeMaster employeeMaster in employeeMasterList)
                        {
                            dgvDutyRoster.Rows.Add(1);
                            dgvDutyRoster.Rows[i].ReadOnly = true;
                            dgvDutyRoster.Rows[i].Cells[0].Value = employeeMaster.Name; // employeeMaster.FirstName + " " + employeeMaster.MiddleName + " " + employeeMaster.LastName;
                            dgvDutyRoster.Rows[i].Cells[1].Value = employeeMaster.EmpId;
                            dgvDutyRoster.Rows[i].Cells[2].Value = employeeMaster.Designation.DesignationTitle;
                            i = i + 1;
                        }
                        dgvDutyRoster.AllowUserToAddRows = false;
                        dgvDutyRoster.CurrentCell = null;
                        dgvDutyRoster.ClearSelection();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString(), Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                int i = 0;
                dgvDutyRoster.Rows.Clear();
                try
                {
                    employeeMasterList = hmsSC.GetAllEmployeeMaster(cboUnit.SelectedValue.ToString(), cboDesignation.SelectedValue.ToString()).ToList();
                    if (employeeMasterList != null)
                    {
                        foreach (EmployeeMaster employeeMaster in employeeMasterList)
                        {
                            dgvDutyRoster.Rows.Add(1);
                            dgvDutyRoster.Rows[i].ReadOnly = true;
                            dgvDutyRoster.Rows[i].Cells[0].Value = employeeMaster.Name;  //employeeMaster.FirstName + " " + employeeMaster.MiddleName + " " + employeeMaster.LastName;
                            dgvDutyRoster.Rows[i].Cells[1].Value = employeeMaster.EmpId;
                            dgvDutyRoster.Rows[i].Cells[2].Value = employeeMaster.Designation.DesignationTitle;
                            i = i + 1;
                        }
                        dgvDutyRoster.AllowUserToAddRows = false;
                        dgvDutyRoster.CurrentCell = null;
                        dgvDutyRoster.ClearSelection();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString(), Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }
        private void PopulateShiftListToGrid()
        {
            int i = 0;
            dgvDutyRosterSum.Rows.Clear();
            try
            {
                foreach (Shift shift in shiftList)
                {
                    dgvDutyRosterSum.Rows.Add(1);
                    dgvDutyRosterSum.Rows[i].ReadOnly = true;
                    dgvDutyRosterSum.Rows[i].Cells[0].Value = shift.ShiftInitial;
                    if (shift.Mode.ToString() == "1")
                    {
                        dgvDutyRosterSum.Rows[i].DefaultCellStyle.BackColor = Color.Sienna;
                    }
                    i = i + 1;
                }
                dgvDutyRosterSum.AllowUserToAddRows = false;
                dgvDutyRosterSum.CurrentCell = null;
                dgvDutyRosterSum.ClearSelection();


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void CountShiftRow()
        {
            for (int sc = 0; sc < dgvDutyRosterSum.Rows.Count; sc++)
            {
                var counter = 0;
                var sumShift = dgvDutyRosterSum.Rows[sc].Cells[0].Value;
                for (int j = 3; j < dgvDutyRoster.Rows[i].Cells.Count; j++)
                {
                    for (int ec = 0; ec < dgvDutyRoster.Rows.Count; ec++)
                    {
                        var dutyShift = dgvDutyRoster.Rows[ec].Cells[j].Value;
                        if (sumShift.Equals(dutyShift))
                        {
                            counter += 1;
                        }
                    }
                    dgvDutyRosterSum.Rows[sc].Cells[j - 2].Value = counter;
                    counter = 0;
                }
            }
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            dgvShift.Visible = false;
            if (chkAllInOneUnit.Checked == true)
            {
                if (cboUnit.SelectedIndex > 0 && cboYear.SelectedIndex > 0 && cboMonth.SelectedIndex > 0)
                {
                    List<EmployeeMaster> oEmpMass = oEmpMass = hmsSC.GetDutyRosterUnitWise(cboYear.SelectedValue.ToString(), cboMonth.SelectedValue.ToString(), cboUnit.SelectedValue.ToString()).ToList();
                    if (oEmpMass.Count > 0)
                    {
                        grid_column();
                        LoadDutyRoster(cboYear.SelectedValue.ToString(), cboMonth.SelectedValue.ToString(), cboUnit.SelectedValue.ToString());
                        MakeSumGridColumn();

                        PopulateShiftListToGrid();
                        CountShiftRow();
                    }
                    else
                    {
                        grid_column();
                      //  PopulateShiftListToGrid();
                        PopulateEmployeeMasterListToGrid();
                        PopulateShiftListToGrid();
                        //dgvDutyRoster.Rows.Clear();
                        //dgvDutyRosterSum.Rows.Clear();
                        //MessageBox.Show("Duty Roster not yet assign");

                    }
                }
                else
                {
                    dgvDutyRoster.Rows.Clear();
                    dgvDutyRosterSum.Rows.Clear();
                    MessageBox.Show("Please select required data");
                }
            }
            else
            {
                if (cboUnit.SelectedIndex > 0 && cboDesignation.SelectedIndex > 0 && cboYear.SelectedIndex > 0 && cboMonth.SelectedIndex > 0)
                {
                    List<EmployeeMaster> oEmpMass = hmsSC.GetDutyRoster(cboYear.SelectedValue.ToString(), cboMonth.SelectedValue.ToString(), cboUnit.SelectedValue.ToString(), cboDesignation.SelectedValue.ToString()).ToList();
                    if (oEmpMass.Count > 0)
                    {
                        grid_column();
                        LoadDutyRoster(cboYear.SelectedValue.ToString(), cboMonth.SelectedValue.ToString(), cboUnit.SelectedValue.ToString());
                        MakeSumGridColumn();
                        PopulateShiftListToGrid();
                        CountShiftRow();
                    }
                    else
                    {
                        grid_column();
                       // PopulateShiftListToGrid();
                        PopulateEmployeeMasterListToGrid();
                        PopulateShiftListToGrid();
                        //dgvDutyRoster.Rows.Clear();
                        //dgvDutyRosterSum.Rows.Clear();
                        //MessageBox.Show("Duty Roster not yet assign");
                    }
                }
                else
                {
                    dgvDutyRoster.Rows.Clear();
                    dgvDutyRosterSum.Rows.Clear();
                    MessageBox.Show("Please select required data");
                }
            }
        }

        private void dgvDutyRoster_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            if (e.KeyData == Keys.F3)
            {
                for (int i = 1; i < dgvDutyRoster.ColumnCount; i++)
                {
                    if ((dgvDutyRoster.CurrentCell.ColumnIndex != 0 && dgvDutyRoster.CurrentCell.ColumnIndex != 1 && dgvDutyRoster.CurrentCell.ColumnIndex != 2) && dgvDutyRoster.CurrentCell.ColumnIndex == i)
                    {
                        var cellRectangle = dgvDutyRoster.GetCellDisplayRectangle(dgvDutyRoster.CurrentCell.ColumnIndex, dgvDutyRoster.CurrentCell.RowIndex, true);
                        dgvShift.Location = new System.Drawing.Point(cellRectangle.Left-220, cellRectangle.Top + 75);
                        //dgvDutyRoster.Controls.Add(dgvShift);
                        dgvShift.Size = new Size(270, 200);
                        dgvShift.Visible = true;
                        dgvShift.BringToFront();
                        dgvShift.Focus();
                    }
                }
            }
        }

        private void dgvDutyRoster_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (e.Control is DataGridViewTextBoxEditingControl)
            {
                DataGridViewTextBoxEditingControl tb = e.Control as DataGridViewTextBoxEditingControl;
                // tb.KeyDown -= dataGridView_KeyDown;
                tb.PreviewKeyDown -= dgvDutyRoster_PreviewKeyDown;
                //tb.KeyDown += dataGridView_KeyDown;
                tb.PreviewKeyDown += dgvDutyRoster_PreviewKeyDown;
            }
        }

        //private void lbShift_KeyDown(object sender, KeyEventArgs e)
        //{
        //    if (lbShift.Visible == true)
        //    {
        //        if (e.KeyCode.Equals(Keys.Up))
        //        {
        //            selectUpRow();
        //        }
        //        if (e.KeyCode.Equals(Keys.Down))
        //        {
        //            selectDownRow();
        //        }
        //        if (e.KeyCode.Equals(Keys.Enter))
        //        {
        //            string value = lbShift.SelectedValue.ToString();
        //            string text = lbShift.GetItemText(lbShift.SelectedItem);
        //            var rIndx = dgvDutyRoster.CurrentCell.RowIndex;
        //            var colIndx = dgvDutyRoster.CurrentCell.ColumnIndex;
        //            dgvDutyRoster.Rows[rIndx].Cells[colIndx].Value = text;
        //            lbShift.Visible = false;
        //        }
        //        e.Handled = true;
        //    }
        //}

        private void selectUpRow()
        {
            DataGridView dgv = dgvDutyRoster;
            int totalRows = dgv.Rows.Count;
            int rowIndex = dgv.SelectedCells[0].OwningRow.Index;
            if (rowIndex == 0)
                return;
            int colIndex = dgv.SelectedCells[0].OwningColumn.Index;
            DataGridViewRow selectedRow = dgv.Rows[rowIndex];
            dgv.ClearSelection();
            dgv.Rows[rowIndex - 1].Cells[colIndex].Selected = true;
        }

        private void selectDownRow()
        {
            DataGridView dgv = dgvDutyRoster;
            int totalRows = dgv.Rows.Count;
            int rowIndex = dgv.SelectedCells[0].OwningRow.Index;
            if (rowIndex == totalRows - 1)
                return;
            int colIndex = dgv.SelectedCells[0].OwningColumn.Index;
            DataGridViewRow selectedRow = dgv.Rows[rowIndex];
            dgv.ClearSelection();
            dgv.Rows[rowIndex + 1].Cells[colIndex].Selected = true;
        }

        //private void lbShift_MouseDoubleClick(object sender, MouseEventArgs e)
        //{
        //    string value = lbShift.SelectedValue.ToString();
        //    string text = lbShift.GetItemText(lbShift.SelectedItem);
        //    var rIndx = dgvDutyRoster.CurrentCell.RowIndex;
        //    var colIndx = dgvDutyRoster.CurrentCell.ColumnIndex;
        //    dgvDutyRoster.Rows[rIndx].Cells[colIndx].Value = text;
        //    lbShift.Visible = false;
        //    dgvDutyRoster.Focus();
        //}

        private void dgvShift_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            if (dgvDutyRoster.CurrentCell.ColumnIndex != 0 && dgvDutyRoster.CurrentCell.ColumnIndex != 1 && dgvDutyRoster.CurrentCell.ColumnIndex != 2)
            {
                int iRow = dgvShift.CurrentRow.Index;
                int dutyRosterRow = dgvDutyRoster.CurrentRow.Index;
                if (e.KeyCode == Keys.Down)
                {
                    if (iRow < dgvShift.Rows.Count - 1)
                    {
                        dgvShift.CurrentCell = dgvShift.Rows[iRow].Cells[1];
                    }
                }

                if (e.KeyCode == Keys.Up)
                {
                    if (iRow != 0)
                    {
                        dgvShift.CurrentCell = dgvShift.Rows[iRow].Cells[1];
                    }
                }
                if (e.KeyCode == Keys.Enter)
                {
                    if (dgvShift.Rows.Count > 0)
                    {
                        int index = dgvShift.CurrentRow.Index;
                        var rIndx = dgvDutyRoster.CurrentCell.RowIndex;
                        var colIndx = dgvDutyRoster.CurrentCell.ColumnIndex;
                        dgvDutyRoster.Rows[rIndx].Cells[colIndx].Value = dgvShift.Rows[index].Cells[1].Value.ToString();
                        dgvShift.Visible = false;
                        dgvDutyRoster.Focus();
                    }
                }
            }
        }

        private void dgvShift_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvDutyRoster.CurrentCell.ColumnIndex != 0 && dgvDutyRoster.CurrentCell.ColumnIndex != 1 && dgvDutyRoster.CurrentCell.ColumnIndex != 2)
            {
                if (dgvShift.Rows.Count > 0)
                {
                    int index = dgvShift.CurrentRow.Index;
                    var rIndx = dgvDutyRoster.CurrentCell.RowIndex;
                    var colIndx = dgvDutyRoster.CurrentCell.ColumnIndex;
                    dgvDutyRoster.Rows[rIndx].Cells[colIndx].Value = dgvShift.Rows[index].Cells[1].Value.ToString();
                    dgvDutyRoster.Focus();
                    dgvShift.Visible = false;
                }
            }
        }

        private EmployeeMaster PopulateRosterDuty()
        {
            if(chkAllInOneUnit.Checked == true)
            {
                employeeMasterList = hmsSC.GetAllEmployeeMaster(cboUnit.SelectedValue.ToString(), "").ToList();
            }
            else
            {
                employeeMasterList = hmsSC.GetAllEmployeeMaster(cboUnit.SelectedValue.ToString(), cboDesignation.SelectedValue.ToString()).ToList();
            }

            shiftList = hmsSC.GetShiftList().ToList();
            string string1 = "";
            EmployeeMaster oEmployeeMaster = new EmployeeMaster();
            SalaryCycle oSalaryCycle = new SalaryCycle();
            //string monthName = GetMonthName(dtpStart.Value.Month);
            //string monthId = "" + monthName + "-" + dtpStart.Value.Year + "";
            oSalaryCycle.Month = cboMonth.SelectedValue.ToString();
            oSalaryCycle.Year = cboYear.SelectedValue.ToString();
            oEmployeeMaster.SalaryCycle = oSalaryCycle;
            var employee = new EmployeeMaster();
            for (int i = 0; i < dgvDutyRoster.Rows.Count; i++)
            {
                string empId = dgvDutyRoster.Rows[i].Cells[1].Value.ToString();
                employee = employeeMasterList.Where(x => x.EmpId == empId).FirstOrDefault();
                for (int j = 3; j < dgvDutyRoster.Rows[i].Cells.Count; j++)
                {
                    string day = Utility.GetStringPart(dgvDutyRoster.Columns[j].HeaderCell.Value.ToString(), "\r\n", true);
                    string monthName = Convert.ToDateTime(cboMonth.Text.ToString()).ToString("MMM");
                    int monthNumber = GetMonthId(monthName);
                    DateTime date = new DateTime(Convert.ToInt16(cboYear.SelectedValue), monthNumber, Convert.ToInt16(day));
                    var shiftInitial = dgvDutyRoster.Rows[i].Cells[j].Value;
                    var shiftId = "";
                    if (shiftInitial != null)
                    {
                        shiftId = shiftList.Where(x => x.ShiftInitial.Equals(shiftInitial)).FirstOrDefault().ShiftID;
                        string1 += empId +
                               ":" + employee.Department.DepartmentGroup.DepartmentGroupID +
                               ":" + employee.Department.DepartmentID +
                               ":" + employee.DepartmentUnit.UnitId +
                               ":" + employee.Designation.DesignationId +
                               ":" + shiftId +
                               ":" + date.ToString("dd/MM/yyyy") +
                               ":" + ";";
                    }
                }
                string1 = string1 + "~";
            }
            oEmployeeMaster.RosterString = string1;
            Department oDept = new Department();
            DepartmentGroup oDeptGrp = new DepartmentGroup();
            oDeptGrp.DepartmentGroupID = employee.Department.DepartmentGroup.DepartmentGroupID;
            oDept.DepartmentGroup = oDeptGrp;
            oDept.DepartmentID = employee.Department.DepartmentID;
            oEmployeeMaster.Department = oDept;
            DepartmentUnit oDeptUnit = new DepartmentUnit();
            oDeptUnit.UnitId = employee.DepartmentUnit.UnitId;
            oEmployeeMaster.DepartmentUnit = oDeptUnit;

            Shift oShift = new Shift();
            string month = Convert.ToDateTime(cboMonth.Text.ToString()).ToString("MMM");
            string year = cboYear.Text.ToString();
            DateTime firstDay = Convert.ToDateTime(DateTime.Parse(month + ", 1 " + year, CultureInfo.InvariantCulture).ToString("dd/MM/yyyy"));
            DateTime lastDay = Convert.ToDateTime(firstDay.AddMonths(1).AddDays(-1).ToString("dd/MM/yyyy"));
            oShift.StartDate = firstDay.ToString("dd/MM/yyyy");
            oShift.EndDate = lastDay.ToString("dd/MM/yyyy");
            oEmployeeMaster.Shift = oShift;
            EntryParameter ep = new EntryParameter();
            ep.EntryBy = Utility.UserId;
            ep.CompanyID = Utility.CompanyID;
            ep.LocationID = Utility.LocationID;
            ep.MachineID = Utility.MachineID;
            oEmployeeMaster.EntryParameter = ep;
            return oEmployeeMaster;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            List<string> vf = new List<string>() { "cboYear", "cboMonth", "cboUnit" };
            Control control = Utility.ReqFieldValidator(this, vf);
            if (control != null)
            {
                MessageBox.Show(Utility.getFMS(control.Name) + Utility.Req, Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                control.Focus();
                return;
            }
            if (dgvDutyRoster.Rows.Count == 0)
            {
                MessageBox.Show("No Duty Time is Prepared", Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                EmployeeMaster oEmployeeMaster = this.PopulateRosterDuty();
                short i = hmsSC.SaveDutyRoster(oEmployeeMaster);
                if (i == 0)
                {
                    MessageBox.Show(Utility.MistakeMsg, Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else if (i > 0)
                {
                    //LoadDutyRoster(cboYear.SelectedValue.ToString(), cboMonth.SelectedValue.ToString(), cboUnit.SelectedValue.ToString());
                    //MakeSumGridColumn();
                    //PopulateShiftListToGrid();
                    //CountShiftRow();
                    MessageBox.Show("Data saved successfully ................");
                    dgvDutyRoster.Rows.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void GetGridvalue(string strCardNo, int Row)
        {
            List<EmployeeMaster> oEmpMasterList;
            if (chkAllInOneUnit.Checked == true)
            {
                oEmpMasterList = hmsSC.GetDutyRosterDateEach(cboYear.SelectedValue.ToString(), cboMonth.SelectedValue.ToString(), cboUnit.SelectedValue.ToString(),strCardNo.ToString()).ToList();
            }
            else
            {
                oEmpMasterList = hmsSC.GetDutyRosterDate(cboYear.SelectedValue.ToString(), cboMonth.SelectedValue.ToString(), cboUnit.SelectedValue.ToString(), cboDesignation.SelectedValue.ToString(), strCardNo.ToString()).ToList();
            }
             foreach (EmployeeMaster oEmpMas in oEmpMasterList)
            {
                DateTime DutyDate = Convert.ToDateTime(oEmpMas.Shift.DutyDate.ToString());
                string strDutyDate = DutyDate.Day.ToString("00");
                for (int Col = 3; Col < dgvDutyRoster.Columns.Count; Col++)
                {
                    string strCol = Utility.GetStringPart(dgvDutyRoster.Columns[Col].HeaderCell.Value.ToString(), "\r\n", true);
                    if (strCol == strDutyDate)
                    {
                        dgvDutyRoster.Rows[i].Cells[Col].Value = oEmpMas.Shift.ShiftInitial.ToString();
                        if (oEmpMas.Shift.ShiftID.ToString() == "01")
                        {
                            dgvDutyRoster.Rows[i].Cells[Col].Style.BackColor = Color.DarkKhaki;
                        }
                        if (oEmpMas.Shift.ShiftID.ToString() == "02")
                        {
                            dgvDutyRoster.Rows[i].Cells[Col].Style.BackColor = Color.Green;
                        }
                        if (oEmpMas.Shift.ShiftID.ToString() == "03")
                        {
                            dgvDutyRoster.Rows[i].Cells[Col].Style.BackColor = Color.Gray;
                        }
                        if (oEmpMas.Shift.ShiftID.ToString() == "04")
                        {
                            dgvDutyRoster.Rows[i].Cells[Col].Style.BackColor = Color.Purple;
                        }
                        if (oEmpMas.Shift.ShiftID.ToString() == "05")
                        {
                            dgvDutyRoster.Rows[i].Cells[Col].Style.BackColor = Color.Red;
                        }
                        if (oEmpMas.Shift.ShiftID.ToString() == "06")
                        {
                            dgvDutyRoster.Rows[i].Cells[Col].Style.BackColor = Color.DeepSkyBlue;
                        }
                        if (oEmpMas.Shift.ShiftID.ToString() == "07")
                        {
                            dgvDutyRoster.Rows[i].Cells[Col].Style.BackColor = Color.Plum;
                        }
                        if (oEmpMas.Shift.ShiftID.ToString() == "08")
                        {
                            dgvDutyRoster.Rows[i].Cells[Col].Style.BackColor = Color.SandyBrown;
                        }
                        //------------------------------night shift color--------------------------//
                        if (oEmpMas.Shift.Mode.ToString() == "1")
                        {
                            dgvDutyRoster.Rows[i].Cells[Col].Style.BackColor = Color.Sienna;
                        }
                    }
                }
                strCardNo = "";
            }
            dgvDutyRoster.CurrentCell = null;
            dgvDutyRoster.ClearSelection();
        }
        private void GetGridvalueForCopy(string strCardNo, string month, int Row)
        {
            List<EmployeeMaster> oEmpMasterList;
            if (chkAllInOneUnit.Checked == true)
            {
                oEmpMasterList = hmsSC.GetDutyRosterDateEach(cboYear.SelectedValue.ToString(), month, cboUnit.SelectedValue.ToString(),strCardNo.ToString()).ToList();
            }
            else
            {
                oEmpMasterList = hmsSC.GetDutyRosterDate(cboYear.SelectedValue.ToString(), month, cboUnit.SelectedValue.ToString(), cboDesignation.SelectedValue.ToString(), strCardNo.ToString()).ToList();
            }

            foreach (EmployeeMaster oEmpMas in oEmpMasterList)
            {
                DateTime DutyDate = Convert.ToDateTime(oEmpMas.Shift.DutyDate.ToString());
                string strDutyDate = DutyDate.Day.ToString("00");
                for (int Col = 3; Col < dgvDutyRoster.Columns.Count; Col++)
                {
                    string strCol = Utility.GetStringPart(dgvDutyRoster.Columns[Col].HeaderCell.Value.ToString(), "\r\n", true);
                    if (strCol == strDutyDate)
                    {
                        dgvDutyRoster.Rows[i].Cells[Col].Value = oEmpMas.Shift.ShiftInitial.ToString();
                        if (oEmpMas.Shift.ShiftID.ToString() == "01")
                        {
                            dgvDutyRoster.Rows[i].Cells[Col].Style.BackColor = Color.DarkKhaki;
                        }
                        if (oEmpMas.Shift.ShiftID.ToString() == "02")
                        {
                            dgvDutyRoster.Rows[i].Cells[Col].Style.BackColor = Color.Green;
                        }
                        if (oEmpMas.Shift.ShiftID.ToString() == "03")
                        {
                            dgvDutyRoster.Rows[i].Cells[Col].Style.BackColor = Color.Gray;
                        }
                        if (oEmpMas.Shift.ShiftID.ToString() == "04")
                        {
                            dgvDutyRoster.Rows[i].Cells[Col].Style.BackColor = Color.Purple;
                        }
                        if (oEmpMas.Shift.ShiftID.ToString() == "05")
                        {
                            dgvDutyRoster.Rows[i].Cells[Col].Style.BackColor = Color.Red;
                        }
                        if (oEmpMas.Shift.ShiftID.ToString() == "06")
                        {
                            dgvDutyRoster.Rows[i].Cells[Col].Style.BackColor = Color.DeepSkyBlue;
                        }
                        if (oEmpMas.Shift.ShiftID.ToString() == "07")
                        {
                            dgvDutyRoster.Rows[i].Cells[Col].Style.BackColor = Color.Plum;
                        }
                        if (oEmpMas.Shift.ShiftID.ToString() == "08")
                        {
                            dgvDutyRoster.Rows[i].Cells[Col].Style.BackColor = Color.SandyBrown;
                        }
                        if (oEmpMas.Shift.Mode.ToString() == "1")
                        {
                            dgvDutyRoster.Rows[i].Cells[Col].Style.BackColor = Color.Sienna;
                        }
                    }
                }
                strCardNo = "";
            }
            dgvDutyRoster.CurrentCell = null;
            dgvDutyRoster.ClearSelection();
        }

        private Boolean mAdditem(string EmpID)
        {
            string strDown = "";
            for (int j = 0; j < dgvDutyRoster.RowCount; j++)
            {
                if (dgvDutyRoster[0, j].Value != null)
                {
                    strDown = dgvDutyRoster[0, j].Value.ToString();

                }
                if (EmpID == strDown.ToString())
                {
                    return true;

                }
            }
            return false;
        }

        private void LoadDutyRoster(string Year, string Month, string Unit)
        {
            dgvDutyRoster.Rows.Clear();
            string strID = "";
            List<EmployeeMaster> oEmpMass;

            if(chkAllInOneUnit.Checked == true)
            {
                oEmpMass = hmsSC.GetDutyRosterUnitWise(Year, Month, cboUnit.SelectedValue.ToString()).ToList();
            }
            else
            {
                oEmpMass = hmsSC.GetDutyRoster(Year, Month, cboUnit.SelectedValue.ToString(), cboDesignation.SelectedValue.ToString()).ToList();
            }
            if (oEmpMass.Count > 0)
            {
                foreach (EmployeeMaster oEmp in oEmpMass)
                {
                    if (mAdditem(oEmp.EmpId.ToString()) == false)
                    {
                        dgvDutyRoster.Rows.Add(1);
                        dgvDutyRoster.Rows[i].ReadOnly = true;
                        dgvDutyRoster.Rows[i].Selected = false;
                        dgvDutyRoster.Rows[i].Cells[0].Value = oEmp.Name;
                        dgvDutyRoster.Rows[i].Cells[1].Value = oEmp.EmpId;
                        dgvDutyRoster.Rows[i].Cells[2].Value = oEmp.Designation.DesignationTitle;
                        strID = dgvDutyRoster.Rows[i].Cells[1].Value.ToString();
                        GetGridvalue(dgvDutyRoster.Rows[i].Cells[1].Value.ToString(), i);
                        i = i + 1;
                    }
                    dgvDutyRoster.AllowUserToAddRows = false;
                    dgvDutyRoster.CurrentCell = null;
                    dgvDutyRoster.ClearSelection();
                }
                i = 0;
            }
        }

        private void LoadDutyRosterForCopy(string Year, string Month, string Unit)
        {
            dgvDutyRoster.Rows.Clear();
            string strID = "";
            List<EmployeeMaster> oEmpMass;

            if (chkAllInOneUnit.Checked == true)
            {
                oEmpMass = hmsSC.GetDutyRosterUnitWise(Year, Month, cboUnit.SelectedValue.ToString()).ToList();
            }
            else
            {
                oEmpMass = hmsSC.GetDutyRoster(Year, Month, cboUnit.SelectedValue.ToString(), cboDesignation.SelectedValue.ToString()).ToList();
            }
            if (oEmpMass.Count > 0)
            {
                foreach (EmployeeMaster oEmp in oEmpMass)
                {
                    if (mAdditem(oEmp.EmpId.ToString()) == false)
                    {
                        dgvDutyRoster.Rows.Add(1);
                        dgvDutyRoster.Rows[i].ReadOnly = true;
                        dgvDutyRoster.Rows[i].Selected = false;
                        dgvDutyRoster.Rows[i].Cells[0].Value = oEmp.Name;
                        dgvDutyRoster.Rows[i].Cells[1].Value = oEmp.EmpId;
                        dgvDutyRoster.Rows[i].Cells[2].Value = oEmp.Designation.DesignationTitle;
                        strID = dgvDutyRoster.Rows[i].Cells[1].Value.ToString();
                        GetGridvalueForCopy(dgvDutyRoster.Rows[i].Cells[1].Value.ToString(), Month, i);
                        i = i + 1;
                    }
                    dgvDutyRoster.AllowUserToAddRows = false;
                    dgvDutyRoster.CurrentCell = null;
                    dgvDutyRoster.ClearSelection();
                }
                i = 0;
            }
        }

        private void cboYear_SelectedIndexChanged(object sender, EventArgs e)
        {
            cboMonth.DisplayMember = "Value";
            cboMonth.ValueMember = "Key";
            cboMonth.DataSource = new BindingSource(hmsSC.GetMonth(cboYear.SelectedValue.ToString()), null);
            cboMonth.Text = DateTime.Now.ToString("MMM-yyyy");
        }

        private void dgvDutyRoster_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvDutyRoster.Rows.Count > 0)
            {
                int currentRowindex = dgvShift.CurrentRow.Index;
                int columnIndexindex = dgvShift.CurrentCell.ColumnIndex;
                var rIndx = dgvDutyRoster.CurrentCell.RowIndex;
                var colIndx = dgvDutyRoster.CurrentCell.ColumnIndex;
                var hasFirstCellValue = dgvDutyRoster.Rows[rIndx].Cells[colIndx].Value;
                if (hasFirstCellValue != null)
                {
                    for (int j = 3; j < dgvDutyRoster.Rows[rIndx].Cells.Count; j++)
                    {
                        dgvDutyRoster.Rows[rIndx].Cells[j].Value = dgvShift.Rows[currentRowindex].Cells[columnIndexindex].Value.ToString();
                    }
                }
            }
        }

        private void cboMonth_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnNew1_Click(object sender, EventArgs e)
        {
            dgvShift.Visible = false;
            if (cboUnit.SelectedIndex > 0 && cboDesignation.SelectedIndex > 0 && cboYear.SelectedIndex > 0 && cboMonth.SelectedIndex > 0)
            {
                grid_column();
                PopulateEmployeeMasterListToGrid();
                MakeSumGridColumn();
                CountShiftRow();
            }
            else
            {
                MessageBox.Show("Please select the required data");
            }
        }



        private void btnCopy_Click(object sender, EventArgs e)
        {
            dgvShift.Visible = false;
            if (cboUnit.SelectedIndex > 0 && cboYear.SelectedIndex > 0 && cboMonth.SelectedIndex > 0)
            {
                grid_column();
                string monthName = Convert.ToDateTime(cboMonth.Text.ToString()).ToString("MMM");
                int previousMonthId = 0;
                string preMonthName = "";
                string preMonthWithYear = "";
                int year = 0;
                int monthNumber = GetMonthId(monthName);
                if (monthNumber > 1)
                {
                    previousMonthId = (monthNumber - 1);
                    preMonthName = GetMonthName(previousMonthId);
                    preMonthWithYear = "" + preMonthName + "-" + cboYear.SelectedValue + "";
                    year = Convert.ToInt16(cboYear.SelectedValue);
                }
                else
                {
                    previousMonthId = (12 - 1);
                    year = (Convert.ToInt16(cboYear.SelectedValue) - 1);
                    preMonthName = GetMonthName(previousMonthId);
                    preMonthWithYear = "" + preMonthName + "-" + cboYear.SelectedValue + "";
                }

                List<EmployeeMaster> oEmpMass;

                if (chkAllInOneUnit.Checked == true)
                {
                    oEmpMass = hmsSC.GetDutyRosterUnitWise(year.ToString(), preMonthWithYear, cboUnit.SelectedValue.ToString()).ToList();
                }
                else
                {
                    oEmpMass = hmsSC.GetDutyRoster(year.ToString(), preMonthWithYear, cboUnit.SelectedValue.ToString(), cboDesignation.SelectedValue.ToString()).ToList();
                }
                if (oEmpMass.Count > 0)
                {
                    LoadDutyRosterForCopy(year.ToString(), preMonthWithYear, cboUnit.SelectedValue.ToString());
                    MakeSumGridColumn();
                    PopulateShiftListToGrid();
                    CountShiftRow();
                }
                else
                {
                    dgvDutyRoster.Rows.Clear();
                    dgvDutyRosterSum.Rows.Clear();
                    MessageBox.Show("Duty Roster not yet assign");
                }
            }
            else
            {
                MessageBox.Show("Please select the required data");
            }
        }

        private void btnDesignationWisePrint_Click(object sender, EventArgs e)
        {
            if (cboUnit.SelectedIndex > 0 && cboDesignation.SelectedIndex > 0 && cboYear.SelectedIndex > 0 && cboMonth.SelectedIndex > 0)
            {
                frmReportViewer vr = new frmReportViewer();
                vr.selector = ViewerSelector.DutyRosterReport;
                vr.strYear = cboYear.SelectedValue.ToString();
                vr.strMonth = cboMonth.SelectedValue.ToString();
                vr.strUnit = cboUnit.SelectedValue.ToString();
                vr.strDesignation = cboDesignation.SelectedValue.ToString();
                vr.ViewReport();
            }
            else
            {
                MessageBox.Show("Please select the required data");
            }
        }

        private void btnUnitPrint_Click(object sender, EventArgs e)
        {
            if (cboUnit.SelectedIndex > 0 && cboYear.SelectedIndex > 0 && cboMonth.SelectedIndex > 0)
            {
                frmReportViewer vr = new frmReportViewer();
                vr.selector = ViewerSelector.DutyRosterUnitWiseReport;
                vr.strYear = cboYear.SelectedValue.ToString();
                vr.strMonth = cboMonth.SelectedValue.ToString();
                vr.strUnit = cboUnit.SelectedValue.ToString();
                vr.ViewReport();
            }
            else
            {
                MessageBox.Show("Please select the required data");
            }
        }

        private void chkAllInOneUnit_CheckedChanged(object sender, EventArgs e)
        {
            if(chkAllInOneUnit.Checked == true)
            {
                cboDesignation.Enabled = false ;
            }
            else
            {
                cboDesignation.Enabled = true;
            }
        }

        private void btnHideShiftTime_Click(object sender, EventArgs e)
        {
            dgvShift.Visible = false;
        }
    }
}
