using System.Linq;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using AH.DUtility;
using AH.ModuleController.HRSR;
using System.Drawing.Drawing2D;
using System.IO;
using System.Drawing.Imaging;
using AH.ModuleController.UI.HR.Reports.Viewer;

namespace AH.ModuleController.UI.HR.Reports.ParameterForms
{
    public partial class frmEmployeeOthersReport : AH.Shared.UI.frmSmartFormReportStandard
    {
        HRSR.HRWSClient hmsSC = new HRSR.HRWSClient();

        public int FormCallingValue { get; set; }
        public frmEmployeeOthersReport()
        {
            InitializeComponent();
        }
        public void EmployeeListByJoingDateReport()
        {
            string strUnit = "";
            if (cboUnit.SelectedValue != null)
            {
                strUnit = cboUnit.SelectedValue.ToString();
            }
            else
            {
                strUnit = "";
            }
            frmReportViewer ofrmReportViewerHR = new frmReportViewer();
            ofrmReportViewerHR.selector = ViewerSelector.EmployeeListByJoiningDate;
            ofrmReportViewerHR.StartDate = Convert.ToDateTime(dtStartDate.Text);
            ofrmReportViewerHR.EndDate = Convert.ToDateTime(dtEndDate.Text);
            ofrmReportViewerHR.ReportSecondParameter = ofrmReportViewerHR.GetDateRange();
            if (rdoAll.Checked == true)
            {
                ofrmReportViewerHR.Mode = "A";
            }
            if (rdoDeptGrp.Checked == true)
            {
                ofrmReportViewerHR.Mode = "B";
            }
            if (rdoDept.Checked == true)
            {
                ofrmReportViewerHR.Mode = "C";
            }
            if (rdoGrpDeptUnit.Checked == true)
            {
                ofrmReportViewerHR.Mode = "D";
            }
            ofrmReportViewerHR.strDeptGrp = cboDepartmentGroup.SelectedValue.ToString();
            ofrmReportViewerHR.strDept = cboDepartment.SelectedValue.ToString();
            ofrmReportViewerHR.strUnit = strUnit;
            ofrmReportViewerHR.Sdate = dtStartDate.Text.ToString();
            ofrmReportViewerHR.Edate = dtEndDate.Text.ToString();
            ofrmReportViewerHR.strHeading = "Employee List By Joining Date";
            ofrmReportViewerHR.ViewReport();
        }

        public void EmployeeListByResignationDateReport()
        {
            string strUnit = "";
            if (cboUnit.SelectedValue != null)
            {
                strUnit = cboUnit.SelectedValue.ToString();
            }
            else
            {
                strUnit = "";
            }
            frmReportViewer ofrmReportViewerHR = new frmReportViewer();
            ofrmReportViewerHR.selector = ViewerSelector.EmployeeListByResignationDate;
            ofrmReportViewerHR.StartDate = Convert.ToDateTime(dtStartDate.Text);
            ofrmReportViewerHR.EndDate = Convert.ToDateTime(dtEndDate.Text);
            ofrmReportViewerHR.ReportSecondParameter = ofrmReportViewerHR.GetDateRange();
            if (rdoAll.Checked == true)
            {
                ofrmReportViewerHR.Mode = "A";
            }
            if (rdoDeptGrp.Checked == true)
            {
                ofrmReportViewerHR.Mode = "B";
            }
            if (rdoDept.Checked == true)
            {
                ofrmReportViewerHR.Mode = "C";
            }
            if (rdoGrpDeptUnit.Checked == true)
            {
                ofrmReportViewerHR.Mode = "D";
            }
            ofrmReportViewerHR.strDeptGrp = cboDepartmentGroup.SelectedValue.ToString();
            ofrmReportViewerHR.strDept = cboDepartment.SelectedValue.ToString();
            ofrmReportViewerHR.strUnit = strUnit;
            ofrmReportViewerHR.Sdate = dtStartDate.Text.ToString();
            ofrmReportViewerHR.Edate = dtEndDate.Text.ToString();
            ofrmReportViewerHR.strHeading = "Employee List By Resignation Date";
            ofrmReportViewerHR.ViewReport();
        }

        public void EmployeeListByConfDueDateReport()
        {
            string strUnit = "";
            if (cboUnit.SelectedValue != null)
            {
                strUnit = cboUnit.SelectedValue.ToString();
            }
            else
            {
                strUnit = "";
            }
            frmReportViewer ofrmReportViewerHR = new frmReportViewer();
            ofrmReportViewerHR.selector = ViewerSelector.EmployeeListByConfirmationDueDate;
            ofrmReportViewerHR.StartDate = Convert.ToDateTime(dtStartDate.Text);
            ofrmReportViewerHR.EndDate = Convert.ToDateTime(dtEndDate.Text);
            ofrmReportViewerHR.ReportSecondParameter = ofrmReportViewerHR.GetDateRange();
            if (rdoAll.Checked == true)
            {
                ofrmReportViewerHR.Mode = "A";
            }
            if (rdoDeptGrp.Checked == true)
            {
                ofrmReportViewerHR.Mode = "B";
            }
            if (rdoDept.Checked == true)
            {
                ofrmReportViewerHR.Mode = "C";
            }
            if (rdoGrpDeptUnit.Checked == true)
            {
                ofrmReportViewerHR.Mode = "D";
            }
            ofrmReportViewerHR.strDeptGrp = cboDepartmentGroup.SelectedValue.ToString();
            ofrmReportViewerHR.strDept = cboDepartment.SelectedValue.ToString();
            ofrmReportViewerHR.strUnit = strUnit;
            ofrmReportViewerHR.Sdate = dtStartDate.Text.ToString();
            ofrmReportViewerHR.Edate = dtEndDate.Text.ToString();
            ofrmReportViewerHR.strHeading = "Employee List By Confirmation Due Date";
            ofrmReportViewerHR.ViewReport();
        }
        public void EmployeeListByOthersDropTypeReport()
        {
            string strUnit = "";
            if (cboUnit.SelectedValue != null)
            {
                strUnit = cboUnit.SelectedValue.ToString();
            }
            else
            {
                strUnit = "";
            }
            frmReportViewer ofrmReportViewerHR = new frmReportViewer();
            ofrmReportViewerHR.selector = ViewerSelector.EmployeeListByOtherDropTypes;
            ofrmReportViewerHR.StartDate = Convert.ToDateTime(dtStartDate.Text);
            ofrmReportViewerHR.EndDate = Convert.ToDateTime(dtEndDate.Text);
            ofrmReportViewerHR.ReportSecondParameter = ofrmReportViewerHR.GetDateRange();
            if (rdoAll.Checked == true)
            {
                ofrmReportViewerHR.Mode = "A";
            }
            if (rdoDeptGrp.Checked == true)
            {
                ofrmReportViewerHR.Mode = "B";
            }
            if (rdoDept.Checked == true)
            {
                ofrmReportViewerHR.Mode = "C";
            }
            if (rdoGrpDeptUnit.Checked == true)
            {
                ofrmReportViewerHR.Mode = "D";
            }
            ofrmReportViewerHR.strDeptGrp = cboDepartmentGroup.SelectedValue.ToString();
            ofrmReportViewerHR.strDept = cboDepartment.SelectedValue.ToString();
            ofrmReportViewerHR.strUnit = strUnit;
            ofrmReportViewerHR.strDropType = cboDropType.SelectedValue.ToString();
            ofrmReportViewerHR.Sdate = dtStartDate.Text.ToString();
            ofrmReportViewerHR.Edate = dtEndDate.Text.ToString();
            ofrmReportViewerHR.strHeading = "Employee List By Others Drop Type";
            ofrmReportViewerHR.ViewReport();
        }
        public void EmployeeListByDepartmentWiseReport()
        {
            string strUnit = "";
            if (cboUnit.SelectedValue != null)
            {
                strUnit = cboUnit.SelectedValue.ToString();
            }
            else
            {
                strUnit = "";
            }
            frmReportViewer ofrmReportViewerHR = new frmReportViewer();
            ofrmReportViewerHR.selector = ViewerSelector.DepartmentWiseEmployeeList;
            ofrmReportViewerHR.ReportSecondParameter = ofrmReportViewerHR.GetDateRange();
            if (rdoAll.Checked == true)
            {
                ofrmReportViewerHR.Mode = "A";
            }
            if (rdoDeptGrp.Checked == true)
            {
                ofrmReportViewerHR.Mode = "B";
            }
            if (rdoDept.Checked == true)
            {
                ofrmReportViewerHR.Mode = "C";
            }
            if (rdoGrpDeptUnit.Checked == true)
            {
                ofrmReportViewerHR.Mode = "D";
            }
            ofrmReportViewerHR.strDeptGrp = cboDepartmentGroup.SelectedValue.ToString();
            ofrmReportViewerHR.strDept = cboDepartment.SelectedValue.ToString();
            ofrmReportViewerHR.strUnit = strUnit;
            ofrmReportViewerHR.strHeading = "Department Wise Employee List";
            ofrmReportViewerHR.ViewReport();
        }
        public void EmployeeListByDesignationWiseReport()
        {
            frmReportViewer ofrmReportViewerHR = new frmReportViewer();
            ofrmReportViewerHR.selector = ViewerSelector.DesignationWiseEmployeeList;
            ofrmReportViewerHR.ReportSecondParameter = ofrmReportViewerHR.GetDateRange();
            ofrmReportViewerHR.strDesignation = cboDesignation.SelectedValue.ToString();
            ofrmReportViewerHR.strHeading = "Designation Wise Employee List";
            ofrmReportViewerHR.ViewReport();
        }
        public void AllEmployeeList()
        {
            frmReportViewer ofrmReportViewerHR = new frmReportViewer();
            ofrmReportViewerHR.selector = ViewerSelector.AllEmpList;
            ofrmReportViewerHR.strHeading = "All Employee List";
            ofrmReportViewerHR.ViewReport();
        }
        public void EmployeeIDCard()//rdoEmpIDCard
        {
            frmReportViewer ofrmReportViewerHR = new frmReportViewer();
            ofrmReportViewerHR.selector = ViewerSelector.EmployeeIDCard;
            ofrmReportViewerHR.strParam = txtEmpID.Text.ToString();
            ofrmReportViewerHR.strImage = (Utility.EmployeePhotoPath) + txtEmpID.Text.ToString() + ".JPEG";
            ofrmReportViewerHR.strSignature = (Utility.EmployeeSignaturePath) + txtEmpID.Text.ToString() + ".JPEG";
            ofrmReportViewerHR.ViewReport();
        }
        public void EmployeeIDCardBackSide()//rdoEmpIDCard
        {
            frmReportViewer ofrmReportViewerHR = new frmReportViewer();
            ofrmReportViewerHR.selector = ViewerSelector.EmployeeIDCardBackSide;
            ofrmReportViewerHR.strParam = txtEmpID.Text.ToString();
            ofrmReportViewerHR.strImage = (Utility.EmployeePhotoPath) + txtEmpID.Text.ToString() + ".JPEG";
            ofrmReportViewerHR.strSignature = (Utility.EmployeeSignaturePath) + txtEmpID.Text.ToString() + ".JPEG";
            ofrmReportViewerHR.ViewReport();
        }
        public void EmployeeInfoForSticker()
        {
            frmReportViewer ofrmReportViewerHR = new frmReportViewer();
            ofrmReportViewerHR.selector = ViewerSelector.EmployeeInfoForLevelPrint;
            ofrmReportViewerHR.strParam = txtEmpID.Text.ToString();

            ofrmReportViewerHR.ViewReport();
        }

        public void GetAllEmployeeInfo()
        {
            string deptType = "";
            if (cboDepartmentType.SelectedValue != null)
            {
                deptType = cboDepartmentType.SelectedValue.ToString();
            }
            else
            {
                deptType = "";
            }
            string deptGrp = "";
            if (cboDepartmentGroup.SelectedValue != null)
            {
                deptGrp = cboDepartmentGroup.SelectedValue.ToString();
            }
            else
            {
                deptGrp = "";
            }
            string dept = "";
            if (cboDepartment.SelectedValue != null)
            {
                dept = cboDepartment.SelectedValue.ToString();
            }
            else
            {
                dept = "";
            }
            string strUnit = "";
            if (cboUnit.SelectedValue != null)
            {
                strUnit = cboUnit.SelectedValue.ToString();
            }
            else
            {
                strUnit = "";
            }
            frmReportViewer ofrmReportViewerHR = new frmReportViewer();
            ofrmReportViewerHR.selector = ViewerSelector.AllEmployeeInfo;
            ofrmReportViewerHR.ReportSecondParameter = ofrmReportViewerHR.GetDateRange();
            ofrmReportViewerHR.strDeptType = cboDepartmentType.SelectedValue.ToString();
            ofrmReportViewerHR.strDeptGrp = cboDepartmentGroup.SelectedValue.ToString();
            ofrmReportViewerHR.strDept = cboDepartment.SelectedValue.ToString();
            ofrmReportViewerHR.strUnit = strUnit;
            ofrmReportViewerHR.strHeading = "Employees Info";
            ofrmReportViewerHR.ViewReport();
        }
        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (rdoEmpIDCard.Checked == true)
            {
                if (txtEmpID.Text != "")
                {
                    EmployeeIDCard();
                }
            }

            else if (rdoEmpIDCardBackSide.Checked == true)
            {
                if (txtEmpID.Text != "")
                {
                    EmployeeIDCardBackSide();
                }
            }

            else if (rdoJoiningDate.Checked == true)
            {
                if (cboDateType.Text != "")
                {
                    if (rdoAll.Checked == false && rdoDeptGrp.Checked == false && rdoDept.Checked == false && rdoGrpDeptUnit.Checked == false)
                    {
                        MessageBox.Show("Please Select a Type From Select Options");
                        return;
                    }
                    EmployeeListByJoingDateReport();
                }
                else
                    MessageBox.Show("You must Have to Give Date Range");
            }

            else if (rdoResigDate.Checked == true)
            {
                if (cboDateType.Text != "")
                {
                    if (rdoAll.Checked == false && rdoDeptGrp.Checked == false && rdoDept.Checked == false && rdoGrpDeptUnit.Checked == false)
                    {
                        MessageBox.Show("Please Select a Type From Select Options");
                        return;
                    }
                    EmployeeListByResignationDateReport();
                }
                else
                    MessageBox.Show("You must Have to Give Date Range");
            }

            else if (rdoConfDueDate.Checked == true)
            {
                if (cboDateType.Text != "")
                {
                    if (rdoAll.Checked == false && rdoDeptGrp.Checked == false && rdoDept.Checked == false && rdoGrpDeptUnit.Checked == false)
                    {
                        MessageBox.Show("Please Select a Type From Select Options");
                        return;
                    }
                    EmployeeListByConfDueDateReport();
                }
                else
                    MessageBox.Show("You must Have to Give Date Range");
            }
            else if (rdoEmpListByDropType.Checked == true)
            {
                if (cboDateType.Text != "")
                {
                    if (rdoAll.Checked == false && rdoDeptGrp.Checked == false && rdoDept.Checked == false && rdoGrpDeptUnit.Checked == false)
                    {
                        MessageBox.Show("Please Select a Type From Select Options");
                        return;
                    }
                    if (cboDropType.SelectedValue != "")
                    {
                        EmployeeListByOthersDropTypeReport();
                    }
                }
                else
                    MessageBox.Show("You must Have to Give Date Range");
            }
            else if (rdoAllEmpList.Checked == true)
            {
                AllEmployeeList();
            }
            else if (rdoDeptWise.Checked == true)
            {
                if (rdoAll.Checked == false && rdoDeptGrp.Checked == false && rdoDept.Checked == false && rdoGrpDeptUnit.Checked == false)
                {
                    MessageBox.Show("Please Select a Type From Select Options");
                    return;
                }
                EmployeeListByDepartmentWiseReport();
            }
            else if (rdoDesignationWise.Checked == true)
            {
                if (cboDesignation.SelectedValue != null)
                {
                    if (cboDesignation.SelectedValue != "")
                    {
                        EmployeeListByDesignationWiseReport();
                    }
                }
            }
            else if (cboEmpInfoForLevel.Checked == true)
            {
                if (txtEmpID.Text != "")
                {
                    EmployeeInfoForSticker();
                }

            }
            else if (rdoAllEmployeeInfo.Checked == true)
            {
                //GetAllEmployeeInfo();
                
                frmReportViewer ofrmReportViewerHR = new frmReportViewer();
                ofrmReportViewerHR.selector = ViewerSelector.AllEmpListNew;
                ofrmReportViewerHR.strHeading = "All Employee List";
                ofrmReportViewerHR.ViewReport();
            }
        }

        private void cboDateType_SelectedIndexChanged(object sender, EventArgs e)
        {
            #region DateLogic
            DateTime _dateTo = DateTime.Parse(DateTime.Now.ToString());
            string sTo = _dateTo.ToString("dd-MM-yyyy");
            dtEndDate.Text = sTo;

            if (cboDateType.Text == "Today")
            {
                DateTime _dFrom = _dateTo.AddDays(0);
                string sdFrom = _dFrom.ToString("dd-MM-yyyy");
                dtStartDate.Text = sdFrom;

            }
            if (cboDateType.Text == "Last One Week")
            {
                DateTime _dFrom = _dateTo.AddDays(-7);
                string sdFrom = _dFrom.ToString("dd-MM-yyyy");
                dtStartDate.Text = sdFrom;

            }

            if (cboDateType.Text == "Last One Month")
            {
                DateTime _dFrom = _dateTo.AddDays(-30);
                string sdFrom = _dFrom.ToString("dd-MM-yyyy");
                dtStartDate.Text = sdFrom;

            }

            if (cboDateType.Text == "Last Three Month")
            {
                DateTime _dFrom = _dateTo.AddMonths(-3);
                string sdFrom = _dFrom.ToString("dd-MM-yyyy");
                dtStartDate.Text = sdFrom;

            }

            if (cboDateType.Text == "Last Six Month")
            {
                DateTime _dFrom = _dateTo.AddMonths(-6);
                string sdFrom = _dFrom.ToString("dd-MM-yyyy");
                dtStartDate.Text = sdFrom;

            }

            if (cboDateType.Text == "Last One Year")
            {
                DateTime _dFrom = _dateTo.AddYears(-1);
                string sdFrom = _dFrom.ToString("dd-MM-yyyy");
                dtStartDate.Text = sdFrom;

            }
            #endregion
        }

        private void frmEmployeeOthersReport_Load(object sender, EventArgs e)
        {
            cboDepartmentType.DisplayMember = "Value";
            cboDepartmentType.ValueMember = "Key";
            cboDepartmentType.DataSource = new BindingSource(Utility.GetDeptTypes(), null);

            cboDropType.DisplayMember = "Value";
            cboDropType.ValueMember = "Key";
            cboDropType.DataSource = new BindingSource(Utility.GetDropTypes(), null);

            cboDesignation.DisplayMember = "Value";
            cboDesignation.ValueMember = "Key";
            cboDesignation.DataSource = new BindingSource(hmsSC.GetDesigDict("D"), null);

            rdoAllEmpList.Checked = true;
            rdoEmpIDCard.Checked = true;

            if (FormCallingValue == 1)
            {
                rdoAllEmployeeInfo.Checked = true;
                rdoAllEmployeeInfo.Visible = true;

                rdoEmpIDCard.Visible = false;
                rdoEmpIDCardBackSide.Visible = false;
                rdoAllEmpList.Visible = false;
                rdoDeptWise.Visible = false;
                rdoDesignationWise.Visible = false;
                rdoJoiningDate.Visible = false;
                rdoResigDate.Visible = false;
                rdoConfDueDate.Visible = false;
                rdoEmpListByDropType.Visible = false;
                cboEmpInfoForLevel.Visible = false;



                lblDropType.Visible = false;
                cboDropType.Visible = false;
                gbSelectOptions.Visible = false;
              //  gbDept.Visible = true;
                gbDateRange.Visible = false;
                gbDesig.Visible = false;
                lblEmpID.Visible = false;
                txtEmpID.Visible = false;
            }
            else if (FormCallingValue == 0)
            {
                rdoAllEmployeeInfo.Visible = false;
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

        private void rdoJoiningDate_CheckedChanged(object sender, EventArgs e)
        {
            lblDropType.Visible = false;
            cboDropType.Visible = false;
            gbSelectOptions.Visible = true;
            gbDept.Visible = true;
            gbDateRange.Visible = true;
            gbDesig.Visible = false;
            lblEmpID.Visible = false;
            txtEmpID.Visible = false;
        }

        private void rdoResigDate_CheckedChanged(object sender, EventArgs e)
        {
            lblDropType.Visible = false;
            cboDropType.Visible = false;
            gbSelectOptions.Visible = true;
            gbDept.Visible = true;
            gbDateRange.Visible = true;
            gbDesig.Visible = false;
            lblEmpID.Visible = false;
            txtEmpID.Visible = false;
        }

        private void rdoConfDueDate_CheckedChanged(object sender, EventArgs e)
        {
            lblDropType.Visible = false;
            cboDropType.Visible = false;
            gbSelectOptions.Visible = true;
            gbDept.Visible = true;
            gbDateRange.Visible = true;
            gbDesig.Visible = false;
            lblEmpID.Visible = false;
            txtEmpID.Visible = false;
        }

        private void rdoEmpListByDropType_CheckedChanged(object sender, EventArgs e)
        {
            lblDropType.Visible = true;
            cboDropType.Visible = true;
            gbSelectOptions.Visible = true;
            gbDept.Visible = true;
            gbDateRange.Visible = true;
            gbDesig.Visible = false;
            lblEmpID.Visible = false;
            txtEmpID.Visible = false;
        }

        private void rdoAllEmpList_CheckedChanged(object sender, EventArgs e)
        {
            lblDropType.Visible = false;
            cboDropType.Visible = false;
            gbSelectOptions.Visible = false;
            gbDept.Visible = false;
            gbDateRange.Visible = false;
            gbDesig.Visible = false;
            lblEmpID.Visible = false;
            txtEmpID.Visible = false;
        }

        private void rdoDeptWise_CheckedChanged(object sender, EventArgs e)
        {
            lblDropType.Visible = false;
            cboDropType.Visible = false;
            gbSelectOptions.Visible = true;
            gbDept.Visible = true;
            gbDateRange.Visible = false;
            gbDesig.Visible = false;
            lblEmpID.Visible = false;
            txtEmpID.Visible = false;
        }

        private void rdoDesignationWise_CheckedChanged(object sender, EventArgs e)
        {
            lblDropType.Visible = false;
            cboDropType.Visible = false;
            gbSelectOptions.Visible = false;
            gbDept.Visible = false;
            gbDateRange.Visible = false;
            gbDesig.Visible = true;
            lblEmpID.Visible = false;
            txtEmpID.Visible = false;
        }

        private void txtSearchDesig_TextChanged(object sender, EventArgs e)
        {
            cboDesignation.SelectedIndex = cboDesignation.FindString(txtSearchDesig.Text);
        }

        private void rdoEmpIDCard_CheckedChanged(object sender, EventArgs e)
        {
            lblDropType.Visible = false;
            cboDropType.Visible = false;
            gbSelectOptions.Visible = false;
            gbDept.Visible = false;
            gbDateRange.Visible = false;
            gbDesig.Visible = false;
            lblEmpID.Visible = true;
            txtEmpID.Visible = true;
        }

        private void rdoEmpIDCardBackSide_CheckedChanged(object sender, EventArgs e)
        {
            lblDropType.Visible = false;
            cboDropType.Visible = false;
            gbSelectOptions.Visible = false;
            gbDept.Visible = false;
            gbDateRange.Visible = false;
            gbDesig.Visible = false;
            lblEmpID.Visible = true;
            txtEmpID.Visible = true;
        }

        private void rdoAllEmployeeInfo_CheckedChanged(object sender, EventArgs e)
        {
            //lblDropType.Visible = false;
            //cboDropType.Visible = false;
            //gbSelectOptions.Visible = false;
            //gbDept.Visible = true;
            //gbDateRange.Visible = false;
            //gbDesig.Visible = false;
            //lblEmpID.Visible = false;
            //txtEmpID.Visible = false;

            lblDropType.Visible = false;
            cboDropType.Visible = false;
            gbSelectOptions.Visible = false;
            gbDept.Visible = false;
            gbDateRange.Visible = false;
            gbDesig.Visible = false;
            lblEmpID.Visible = false;
            txtEmpID.Visible = false;
        }

        private void pnlTop_Paint(object sender, PaintEventArgs e)
        {

        }


    }
}
