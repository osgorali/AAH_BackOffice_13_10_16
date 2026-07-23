using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Linq;
using System.Windows.Forms;
using System.Threading.Tasks;
using AH.DUtility;
using AH.ModuleController.HRSR;
using System.Drawing.Drawing2D;
using System.IO;
using System.Globalization;
using AH.ModuleController.UI.HR.Reports.Viewer;
namespace AH.ModuleController.UI.HR.Forms
{
    public partial class frmDisplayRosterDuty : AH.Shared.UI.frmSmartFormStandard
    {
        HRSR.HRWSClient hmsSC = new HRSR.HRWSClient();
        private List<EmployeeMaster> oEmpMass;
        private List<EmployeeMaster> oEmpMasters;
        private int i = 0;
        private string strDeptType = "";
        private string strDeptGrp = "";
        private string strDept = "";
        private string strUnit = "";
        public frmDisplayRosterDuty()
        {
            InitializeComponent();
        }
        public frmDisplayRosterDuty(string DeptType, string DeptGroup, string Dept, string Unit)
        {
            InitializeComponent();
            this.strDeptType = DeptType.ToString();
            this.strDeptGrp = DeptGroup.ToString();
            this.strDept = Dept.ToString();
            this.strUnit = Unit.ToString();
        }
        private void frmDisplayRosterDuty_Load(object sender, EventArgs e)
        {
            rdoDept.Checked = true;

            cboYear.DisplayMember = "Value";
            cboYear.ValueMember = "Key";
            cboYear.DataSource = new BindingSource(Utility.GetNumbers(2015, 2025), null);
            cboYear.Text = DateTime.Now.ToString("yyyy");

            cboDepartmentType.DisplayMember = "Value";
            cboDepartmentType.ValueMember = "Key";
            cboDepartmentType.DataSource = new BindingSource(Utility.GetDeptTypes(), null);

            if (strDeptGrp != "")
            {
                cboDepartmentType.SelectedValue = strDeptType.ToString();
                cboDepartmentType.Enabled = false;
                cboDepartmentGroup.SelectedValue = strDeptGrp.ToString();
                cboDepartmentGroup.Enabled = false;
                cboDepartment.SelectedValue = strDept.ToString();
                cboUnit.SelectedValue = strUnit.ToString();
                if (strDeptGrp != "00" && strDept == "0000" && strUnit == "00")
                {
                    cboDepartment.Enabled = true;
                    cboUnit.Enabled = true;
                    rdoDeptGrp.Checked = true;
                }
                if (strDeptGrp != "00" && strDept != "0000" && strUnit == "00")
                {
                    cboDepartment.Enabled = false;
                    cboUnit.Enabled = true;
                    rdoDept.Checked = true;
                }
                if (strDeptGrp != "00" && strDept != "0000" && strUnit != "00")
                {
                    cboDepartment.Enabled = false;
                    cboUnit.Enabled = false;
                    rdoGrpDeptUnit.Checked = true;
                }
                this.btnShow_Click(sender, e);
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

        private void cboYear_SelectedIndexChanged(object sender, EventArgs e)
        {
            cboMonth.DisplayMember = "Value";
            cboMonth.ValueMember = "Key";
            cboMonth.DataSource = new BindingSource(hmsSC.GetMonth(cboYear.SelectedValue.ToString()), null);

            cboMonth.Text = DateTime.Now.ToString("MMM-yyyy");                      
        }
        private DataGridViewTextBoxColumn FormatColumns(string pname, string htext, int cwidth, Boolean true_false, string font, int fontsize, DataGridViewContentAlignment Algin)
        {
            DataGridViewTextBoxColumn DutyDatecolumn = new DataGridViewTextBoxColumn();
            DutyDatecolumn.DataPropertyName = pname;
            DutyDatecolumn.HeaderText = htext;
            DutyDatecolumn.DefaultCellStyle.ForeColor = Color.Black;
            DutyDatecolumn.DefaultCellStyle.BackColor = Color.White;
            DutyDatecolumn.Visible = true_false;
            DutyDatecolumn.DefaultCellStyle.Alignment = Algin;
            DutyDatecolumn.Width = cwidth;
            DutyDatecolumn.ReadOnly = true;
            DutyDatecolumn.DefaultCellStyle.Font = new Font(font, fontsize, FontStyle.Regular);
            DutyDatecolumn.DefaultCellStyle.WrapMode = DataGridViewTriState.True;

            return DutyDatecolumn;
        }

        private Boolean mAdditem(string EmpID)
        {
            string strDown = "";
            for (int j = 0; j < dgvRosterDuty.RowCount; j++)
            {
                if (dgvRosterDuty[0, j].Value != null)
                {
                    strDown = dgvRosterDuty[0, j].Value.ToString();
                    
                }
                if (EmpID == strDown.ToString())
                {
                    return true;
                   
                }
            }
            return false;
        }

        private void GetGridvalue( string strCardNo, int Row)
        {           
            if (rdoAll.Checked == true)
            {
                oEmpMasters = hmsSC.GetRosterDutyDate("A",cboYear.SelectedValue.ToString(), cboMonth.SelectedValue.ToString(), cboDepartmentGroup.SelectedValue.ToString(), cboDepartment.SelectedValue.ToString(), cboUnit.SelectedValue.ToString(), strCardNo.ToString()).ToList();
            }
            if (rdoDeptGrp.Checked == true)
            {
                oEmpMasters = hmsSC.GetRosterDutyDate("B",cboYear.SelectedValue.ToString(), cboMonth.SelectedValue.ToString(), cboDepartmentGroup.SelectedValue.ToString(), cboDepartment.SelectedValue.ToString(), cboUnit.SelectedValue.ToString(), strCardNo.ToString()).ToList();
            }
            if (rdoGrpDeptUnit.Checked == true)
            {
                oEmpMasters = hmsSC.GetRosterDutyDate("C",cboYear.SelectedValue.ToString(), cboMonth.SelectedValue.ToString(), cboDepartmentGroup.SelectedValue.ToString(), cboDepartment.SelectedValue.ToString(), cboUnit.SelectedValue.ToString(), strCardNo.ToString()).ToList();
            }
            if (rdoDept.Checked == true)
            {
                oEmpMasters = hmsSC.GetRosterDutyDate("D", cboYear.SelectedValue.ToString(), cboMonth.SelectedValue.ToString(), cboDepartmentGroup.SelectedValue.ToString(), cboDepartment.SelectedValue.ToString(), cboUnit.SelectedValue.ToString(), strCardNo.ToString()).ToList();
            }
          
           foreach (EmployeeMaster oEmpMas in oEmpMasters)
            {
                DateTime DutyDate = Convert.ToDateTime(oEmpMas.Shift.DutyDate.ToString());
                string strDutyDate = DutyDate.Day.ToString("00");
                for (int Col = 3; Col < dgvRosterDuty.Columns.Count; Col++)
                {
                    string strCol = dgvRosterDuty.Columns[Col].HeaderCell.Value.ToString();
                    if (strCol == strDutyDate)
                    {
                        dgvRosterDuty.Rows[i].Cells[Col].Value = oEmpMas.Shift.ShiftInitial.ToString();
                        if(oEmpMas.Shift.ShiftID.ToString()=="01")
                        {
                            dgvRosterDuty.Rows[i].Cells[Col].Style.BackColor = Color.DarkKhaki;
                        }
                        if (oEmpMas.Shift.ShiftID.ToString() == "02")
                        {
                            dgvRosterDuty.Rows[i].Cells[Col].Style.BackColor = Color.Green;
                        }
                        if (oEmpMas.Shift.ShiftID.ToString() == "03")
                        {
                            dgvRosterDuty.Rows[i].Cells[Col].Style.BackColor = Color.Gray;
                        }
                        if (oEmpMas.Shift.ShiftID.ToString() == "04")
                        {
                            dgvRosterDuty.Rows[i].Cells[Col].Style.BackColor = Color.Purple;
                        }
                        if (oEmpMas.Shift.ShiftID.ToString() == "05")
                        {
                            dgvRosterDuty.Rows[i].Cells[Col].Style.BackColor = Color.Red;
                        }
                        if (oEmpMas.Shift.ShiftID.ToString() == "06")
                        {
                            dgvRosterDuty.Rows[i].Cells[Col].Style.BackColor = Color.DeepSkyBlue;
                        }
                        if (oEmpMas.Shift.ShiftID.ToString() == "07")
                        {
                            dgvRosterDuty.Rows[i].Cells[Col].Style.BackColor = Color.Plum;
                        }
                        if (oEmpMas.Shift.ShiftID.ToString() == "08")
                        {
                            dgvRosterDuty.Rows[i].Cells[Col].Style.BackColor = Color.Chocolate;
                        }

                     }                 
                }         
                strCardNo = "";
            }
           dgvRosterDuty.CurrentCell = null;
           dgvRosterDuty.ClearSelection();
        }

        private void LoadRosterDuty(string Mode,string Year, string Month, string DeptGroup, string Department, string Unit)
        {
            dgvRosterDuty.Rows.Clear();            
            string strID = "";           
            oEmpMass = hmsSC.GetRosterDuty(Mode.ToString(),cboYear.SelectedValue.ToString(), cboMonth.SelectedValue.ToString(), cboDepartmentGroup.SelectedValue.ToString(), cboDepartment.SelectedValue.ToString(), cboUnit.SelectedValue.ToString()).ToList();
            if (oEmpMass.Count > 0)
            {
                foreach (EmployeeMaster oEmp in oEmpMass)
                {
                    if (mAdditem(oEmp.EmpId.ToString())==false)
                    {
                        dgvRosterDuty.Rows.Add(1);
                        dgvRosterDuty.Rows[i].Cells[0].Value = oEmp.EmpId;
                        dgvRosterDuty.Rows[i].Cells[1].Value = oEmp.Name;
                        dgvRosterDuty.Rows[i].Cells[2].Value = oEmp.Designation.DesignationTitle;
                        strID = dgvRosterDuty.Rows[i].Cells[0].Value.ToString();
                        GetGridvalue(dgvRosterDuty.Rows[i].Cells[0].Value.ToString(), i);
                        i = i + 1;
                    }                 
                    dgvRosterDuty.AllowUserToAddRows = false;
                    dgvRosterDuty.CurrentCell = null;
                    dgvRosterDuty.ClearSelection();
                }
                i = 0;
            }
        }
        private void btnShow_Click(object sender, EventArgs e)
        {
            dgvRosterDuty.Columns.Clear();
            if (cboMonth.SelectedValue.ToString() != "")
            {
                int j = 1;
                string month = Convert.ToDateTime(cboMonth.SelectedValue.ToString()).ToString("MMM");
                string year = cboYear.SelectedValue.ToString();
                DateTime firstDay = Convert.ToDateTime(DateTime.Parse(month + ", 1 " + year, CultureInfo.InvariantCulture).ToString("dd/MM/yyyy"));
                DateTime lastDay = Convert.ToDateTime(firstDay.AddMonths(1).AddDays(-1).ToString("dd/MM/yyyy"));

                int LastDay = lastDay.Day;
                for (int i = 1; i <= LastDay + 3; i++)
                {
                    if (i == 1)
                    {
                        dgvRosterDuty.Columns.Add(FormatColumns("ID", "ID", 50, true, "Microsoft Sans Serif", 8, DataGridViewContentAlignment.BottomLeft));
                    }
                    if (i == 2)
                    {
                        dgvRosterDuty.Columns.Add(FormatColumns("Name", "Name", 220, true, "Microsoft Sans Serif", 8, DataGridViewContentAlignment.BottomLeft));
                    }
                    if (i == 3)
                    {
                        dgvRosterDuty.Columns.Add(FormatColumns("Designation", "Designation", 192, true, "Microsoft Sans Serif", 8, DataGridViewContentAlignment.BottomLeft));
                    }
                    if (i > 3)
                    {
                        string FirstTwoDigits = j.ToString("00");
                        dgvRosterDuty.Columns.Add(FormatColumns(FirstTwoDigits, FirstTwoDigits, 32, true, "Microsoft Sans Serif", 8, DataGridViewContentAlignment.MiddleCenter));
                        j = j + 1;
                    }
                }
                if (rdoAll.Checked == true)
                {
                    LoadRosterDuty("A",cboYear.SelectedValue.ToString(), cboMonth.SelectedValue.ToString(), cboDepartmentGroup.SelectedValue.ToString(), cboDepartment.SelectedValue.ToString(), cboUnit.SelectedValue.ToString());                    
                }
                if (rdoDeptGrp.Checked == true)
                {
                    LoadRosterDuty("B",cboYear.SelectedValue.ToString(), cboMonth.SelectedValue.ToString(), cboDepartmentGroup.SelectedValue.ToString(), cboDepartment.SelectedValue.ToString(), cboUnit.SelectedValue.ToString());
                }
                if (rdoGrpDeptUnit.Checked == true)
                {
                    LoadRosterDuty("C",cboYear.SelectedValue.ToString(), cboMonth.SelectedValue.ToString(), cboDepartmentGroup.SelectedValue.ToString(), cboDepartment.SelectedValue.ToString(), cboUnit.SelectedValue.ToString());
                }
                if (rdoDept.Checked == true)
                {
                    LoadRosterDuty("D", cboYear.SelectedValue.ToString(), cboMonth.SelectedValue.ToString(), cboDepartmentGroup.SelectedValue.ToString(), cboDepartment.SelectedValue.ToString(), cboUnit.SelectedValue.ToString());
                }
            }
        }

        private void btnAddDuty_Click(object sender, EventArgs e)
        {
            frmRosterDutySetup oRosterDuty = new frmRosterDutySetup();
            oRosterDuty.DepartmentType = cboDepartmentType.SelectedValue.ToString();
            oRosterDuty.DepartmentGroup = cboDepartmentGroup.SelectedValue.ToString();
            oRosterDuty.Department = cboDepartment.SelectedValue.ToString();
            oRosterDuty.Unit = cboUnit.SelectedValue.ToString();
            oRosterDuty.Year = cboYear.SelectedValue.ToString();
            oRosterDuty.Month = cboMonth.SelectedValue.ToString();
            if (rdoAll.Checked == true)
            {
                oRosterDuty.Mode = "A";
            }
            if (rdoDeptGrp.Checked == true)
            {
                oRosterDuty.Mode = "B";
            }
            if (rdoGrpDeptUnit.Checked == true)
            {
                oRosterDuty.Mode = "C";
            }
            if (rdoDept.Checked == true)
            {
                oRosterDuty.Mode = "D";
            }
            //frmRosterDutySetup oRosterDuty = new frmRosterDutySetup(cboDepartmentType.SelectedValue.ToString(), cboDepartmentGroup.SelectedValue.ToString(), cboDepartment.SelectedValue.ToString(), cboUnit.SelectedValue.ToString());
            oRosterDuty.ShowDialog();
        }

        private void dgvRosterDuty_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            //if (cboMonth.SelectedValue.ToString() != "")
            //{
            //    string ColumnName = dgvRosterDuty.Columns[e.ColumnIndex].HeaderCell.Value.ToString();
            //    frmRosterDutySetup oRosterDuty = new frmRosterDutySetup();
            //    oRosterDuty.DepartmentType = cboDepartmentType.SelectedValue.ToString();
            //    oRosterDuty.DepartmentGroup = cboDepartmentGroup.SelectedValue.ToString();
            //    oRosterDuty.Department = cboDepartment.SelectedValue.ToString();
            //    oRosterDuty.Unit = cboUnit.SelectedValue.ToString();
            //    oRosterDuty.Year = cboYear.SelectedValue.ToString();
            //    oRosterDuty.Month = cboMonth.SelectedValue.ToString();
            //    oRosterDuty.DutyDate = ColumnName.ToString();
            //    if (rdoAll.Checked == true)
            //    {
            //        oRosterDuty.Mode = "A";                    
            //    }
            //    if (rdoDeptGrp.Checked == true)
            //    {
            //        oRosterDuty.Mode = "B";
            //    }
            //    if (rdoGrpDeptUnit.Checked == true)
            //    {
            //        oRosterDuty.Mode = "C";
            //    }
            //    if (rdoDept.Checked == true)
            //    {
            //        oRosterDuty.Mode = "D";
            //    }
            //    oRosterDuty.ShowDialog();
            //}
        }
        private void cboUnit_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.btnShow_Click(sender, e);
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            frmReportViewer vr = new frmReportViewer();
            vr.selector = ViewerSelector.RosterDutyReport;
            if (rdoAll.Checked == true)
            {
                vr.Mode = "A";
            }
            if (rdoDeptGrp.Checked == true)
            {
                vr.Mode = "B";
            }
            if (rdoDept.Checked == true)
            {
                vr.Mode = "C";
            }
            if (rdoGrpDeptUnit.Checked == true)
            {
                vr.Mode = "D";
            }
            vr.strYear = cboYear.SelectedValue.ToString();
            vr.strMonth = cboMonth.SelectedValue.ToString();
            vr.strDeptGrp = cboDepartmentGroup.SelectedValue.ToString();
            vr.strDept = cboDepartment.SelectedValue.ToString();
            vr.strUnit = cboUnit.SelectedValue.ToString();
            vr.ViewReport();
        }
       
    }
}
