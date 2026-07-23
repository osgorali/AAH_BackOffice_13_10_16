using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AH.DUtility;
using AH.ModuleController.HRSR;
using System.Globalization;
using AH.ModuleController.UI.HR.Reports.Viewer;
using AH.ModuleController.UI.FNB.Reports.Viewer;

namespace AH.ModuleController.UI.OnLineLeave.Forms
{
    public partial class frmEmployee : AH.Shared.UI.frmSmartFormStandard
    {
        HRSR.HRWSClient hmsSC = new HRSR.HRWSClient();
        private string empType = "";

        List<EmployeeMaster> emp;
        public frmEmployee()
        {
            InitializeComponent();
        }

        private void frmEmployee_Load(object sender, EventArgs e)
        {

            FormatdgvEmpList();
            FormatdgvLeaveStatus();

            lblCLDeduct.Text = "";
            lblMLDeduct.Text = "";

            cboLeaveType.DisplayMember = "Value";
            cboLeaveType.ValueMember = "Key";
            cboLeaveType.DataSource = new BindingSource(hmsSC.GetLeaveID("D"), null);
            cboDepartmentType.DisplayMember = "Value";
            cboDepartmentType.ValueMember = "Key";
            cboDepartmentType.DataSource = new BindingSource(Utility.GetDeptTypes(), null);

            cboDateType.SelectedIndex = 0;
            dtStartDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
            dtEndDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
           
            dtpLVStart.Format = DateTimePickerFormat.Custom;
            dtpLVStart.CustomFormat = "dd/MM/yyyy";
            dtpLVStart.Value = DateTime.Today;

            dtpLVEnd.Format = DateTimePickerFormat.Custom;
            dtpLVEnd.CustomFormat = "dd/MM/yyyy";
            dtpLVEnd.Value = DateTime.Today;

            dtpLStartDate.Format = DateTimePickerFormat.Custom;
            dtpLStartDate.CustomFormat = "dd/MM/yyyy";
            dtpLStartDate.Value = DateTime.Today.AddDays(-30);

            dtpLEndDate.Format = DateTimePickerFormat.Custom;
            dtpLEndDate.CustomFormat = "dd/MM/yyyy";
            dtpLEndDate.Value = DateTime.Today.AddDays(30);

            empType = hmsSC.GETEmpTypeFrPortal(Utility.UserId);

            if(empType == "1")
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

            rdoPunchReport.Checked = true;
            gbDept.Enabled = false;
            cboYear.Enabled = false;
            cboDateType.Enabled = true;
            dtStartDate.Enabled = true;
            dtEndDate.Enabled = true;
            cboYear.Text = DateTime.Today.Year.ToString();

            tabLv.SelectedIndex = 0;
            this.tabLv_SelectedIndexChanged(sender, e);
        }

        private void FormatdgvEmpList()
        {
            dgvEmpList.RowHeadersVisible = false;
            dgvEmpList.AutoGenerateColumns = false;
            dgvEmpList.AllowUserToAddRows = false;
            dgvEmpList.MultiSelect = false;
            dgvEmpList.DefaultCellStyle.Font = new Font("Tahoma", 9);
            dgvEmpList.ColumnHeadersDefaultCellStyle.Font = new Font("Tahoma", 9, FontStyle.Bold);
            dgvEmpList.RowTemplate.Height = 23;
            dgvEmpList.ColumnCount = 4;

            dgvEmpList.Columns[0].Name = "Emp ID";
            dgvEmpList.Columns[0].Width = 85;
            dgvEmpList.Columns[0].ReadOnly = true;

            dgvEmpList.Columns[1].Name = "Name";
            dgvEmpList.Columns[1].Width = 220;
            dgvEmpList.Columns[1].ReadOnly = true;

            dgvEmpList.Columns[2].Name = "Dept.";
            dgvEmpList.Columns[2].Width = 120;
            dgvEmpList.Columns[2].ReadOnly = true;

            dgvEmpList.Columns[3].Name = "Unit";
            dgvEmpList.Columns[3].ReadOnly = true;
            dgvEmpList.Columns[3].Width = 200;

            dgvEmpList.Columns.Add(CreateGridColumnButtonFormat1("Leave Application", "Leave Application", "Leave Application", 150, Color.DarkGreen));
            dgvEmpList.Columns.Add(CreateGridColumnButtonFormat1("Leave Status", "Leave Status", "Leave Status", 150, Color.CornflowerBlue));
            dgvEmpList.Columns.Add(CreateGridColumnButtonFormat1("Show Report", "Show Report", "Show Report", 150, Color.DarkViolet));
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
     

        private void FormatdgvLeaveStatus()
        {
            dgvLeaveStatus.RowHeadersVisible = false;
            dgvLeaveStatus.AutoGenerateColumns = false;
            dgvLeaveStatus.AllowUserToAddRows = false;
            dgvLeaveStatus.MultiSelect = false;
            dgvLeaveStatus.DefaultCellStyle.Font = new Font("Tahoma", 9);
            dgvLeaveStatus.ColumnHeadersDefaultCellStyle.Font = new Font("Tahoma", 9, FontStyle.Bold);
            dgvLeaveStatus.RowTemplate.Height = 32;
            dgvLeaveStatus.ColumnCount = 13;
           // dgvLeaveStatus.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            dgvLeaveStatus.Columns[0].Name = "Leave Type";
            dgvLeaveStatus.Columns[0].ReadOnly = true;
            dgvLeaveStatus.Columns[0].Width = 115;

            dgvLeaveStatus.Columns[1].Name = "Leave Start";
            dgvLeaveStatus.Columns[1].ReadOnly = true;
            dgvLeaveStatus.Columns[1].Width = 80;

            dgvLeaveStatus.Columns[2].Name = "Leave End";
            dgvLeaveStatus.Columns[2].ReadOnly = true;
            dgvLeaveStatus.Columns[2].Width = 80;

            dgvLeaveStatus.Columns[3].Name = "Days";
            dgvLeaveStatus.Columns[3].ReadOnly = true;
            dgvLeaveStatus.Columns[3].Width = 40;

            dgvLeaveStatus.Columns[4].Name = "Responsibility Holder";
            dgvLeaveStatus.Columns[4].ReadOnly = true;
            dgvLeaveStatus.Columns[4].Width = 120;

            dgvLeaveStatus.Columns[5].Name = "Application Date";
            dgvLeaveStatus.Columns[5].ReadOnly = true;
            dgvLeaveStatus.Columns[5].Width = 80;

            dgvLeaveStatus.Columns[6].Name = "Supervisor Approval";
            dgvLeaveStatus.Columns[6].ReadOnly = true;
            dgvLeaveStatus.Columns[6].Width = 185;

            dgvLeaveStatus.Columns[7].Name = "HOD Approval";
            dgvLeaveStatus.Columns[7].ReadOnly = true;
            dgvLeaveStatus.Columns[7].Width = 185;

            dgvLeaveStatus.Columns[8].Name = "HR Approval";
            dgvLeaveStatus.Columns[8].ReadOnly = true;
            dgvLeaveStatus.Columns[8].Width = 185;

            dgvLeaveStatus.Columns[9].Name = "Cancel";
            dgvLeaveStatus.Columns[9].ReadOnly = true;
            dgvLeaveStatus.Columns[9].Width = 50;

            dgvLeaveStatus.Columns[10].Name = "Cancel Reason";
            dgvLeaveStatus.Columns[10].ReadOnly = true;
            dgvLeaveStatus.Columns[10].Width = 180;

            dgvLeaveStatus.Columns[11].Name = "Canceled By";
            dgvLeaveStatus.Columns[11].ReadOnly = true;
            dgvLeaveStatus.Columns[11].Width = 130;

            dgvLeaveStatus.Columns[12].Name = "Serial";
            dgvLeaveStatus.Columns[12].Visible = false;

            dgvLeaveStatus.Columns.Add(CreateGridColumnButtonFormat1("Delete", "Delete", "Delete", 50, Color.Crimson));
        }

        private void LoadEmpInfo()
        {
            txtEmpID.Text = Utility.UserId;
           
            string year = DateTime.Today.Year.ToString();

            if (txtEmpID.Text != "")
            {
                EmployeeMaster oEmpMas = hmsSC.GetEmployeeInfoForLeave(txtEmpID.Text);
                
                txtEmpName.Text = oEmpMas.FirstName;
                txtEmail.Text = oEmpMas.Email;
                txtDptGrp.Text = oEmpMas.Department.DepartmentGroup.DepartmentGroupID;
                txtDptID.Text = oEmpMas.Department.DepartmentID;
                txtUnitID.Text = oEmpMas.DepartmentUnit.UnitId;
                txtEmpDepartment.Text = oEmpMas.Department.DepartmentTitle;
                txtEmpDeptUnit.Text = oEmpMas.DepartmentUnit.UnitTitle;
                txtEmpDOJ.Text = oEmpMas.DOJ.ToString();
                txtEmpDOC.Text = oEmpMas.DOC.ToString();
                txtHOD1ID.Text = oEmpMas.EmployeeJobInformation.Head1;
                txtHOD1Name.Text = oEmpMas.EmployeeJobInformation.Head1Name;
                txtHOD2ID.Text = oEmpMas.EmployeeJobInformation.Head2;
                txtHOD2Name.Text = oEmpMas.EmployeeJobInformation.Head2Name;
                txtSuperviosr1ID.Text = oEmpMas.EmployeeJobInformation.Supervisor1;
                txtSuperviosr1Name.Text = oEmpMas.EmployeeJobInformation.Supervisor1Name;
                txtSuperviosr2ID.Text = oEmpMas.EmployeeJobInformation.Supervisor2;
                txtSuperviosr2Name.Text = oEmpMas.EmployeeJobInformation.Supervisor2Name;

                if (year != "")
                {
                    LoadEmployeeLeaveSummary(year, txtEmpID.Text);
                }
            }
        }

        private void LoadEmployeeLeaveSummary(string Year, string Employee)
        {
            double totaldays = 0;
            DateTime lastDate = Convert.ToDateTime(("31/12/" + DateTime.Now.Year.ToString()));
            DateTime firstdate = Convert.ToDateTime(("01/01/" + DateTime.Now.Year.ToString()));

            //List<LeaveRO> oPays = hmsSC.GetEmployeeLeaveSummary(Year, Employee).ToList();
            List<LeaveRO> oPays = hmsSC.GetEmployeeLeaveSummary_NEW(Year, Employee).ToList();
            if (oPays.Count > 0)
            {
                foreach (LeaveRO oPay in oPays)
                {
                    if (txtEmpDOC.Text != null && txtEmpDOC.Text != "  /  /")
                    {
                        if (Convert.ToDateTime(txtEmpDOC.Text) > firstdate)
                        {
                            if (Convert.ToDateTime(txtEmpDOC.Text) < DateTime.Today)
                            {
                                totaldays = Math.Abs((DateTime.Today - Convert.ToDateTime(txtEmpDOC.Text)).TotalDays + 1);
                                totaldays = Math.Round(0.027 * totaldays);  //for formula 10 / 365 =0.027

                                lblCas.Text = totaldays.ToString(); //oPay.Casual.ToString();
                            }
                            else
                            {
                                lblCas.Text = "0"; //oPay.Casual.ToString();
                            }
                        }
                        else
                        {
                            totaldays = Math.Abs((DateTime.Today -  firstdate).TotalDays + 1);
                            totaldays = Math.Round(0.027 * totaldays);  //for formula 10 / 365 =0.027

                            lblCas.Text = totaldays.ToString(); //oPay.Casual.ToString();
                        }
                    }
                    else
                    {
                        lblCas.Text = oPay.Casual.ToString();
                    }
                   
                    lblMed.Text = oPay.Medical.ToString();
                    lblEar.Text = oPay.Earn.ToString();
                    lblMat.Text = oPay.Maternity.ToString();
                    lblPat.Text = oPay.Paternity.ToString();
                    lblCME.Text = oPay.CME.ToString();
                    lblCons.Text = oPay.HolidayLeave.ToString();
                    lblLWP.Text = oPay.WithoutPayLeave.ToString();

                    lblCasEnj.Text = oPay.Cas_enj.ToString();
                    lblMedEnj.Text = oPay.Med_enj.ToString();
                    lblEarEnj.Text = oPay.Ear_enj.ToString();
                    lblMatEnj.Text = oPay.Mat_enj.ToString();
                    lblPatEnj.Text = oPay.Pat_enj.ToString();
                    lblCMEEnj.Text = oPay.Cme_enj.ToString();
                    lblConsEnj.Text = oPay.Holidays.ToString();
                    lblLWPEnj.Text = oPay.Without_pay_enj.ToString();

                    if (oPay.Cas_deduct != 0)
                    {
                        lblCLDeduct.Text = "+  " + oPay.Cas_deduct.ToString() + " = " + (oPay.Cas_enj + oPay.Cas_deduct).ToString();
                    }
                    else
                    {
                        lblCLDeduct.Text = "";
                    }
                    if (oPay.Med_deduct != 0)
                    {
                        lblMLDeduct.Text = "+  " + oPay.Med_deduct.ToString() + " = " + (oPay.Med_enj + oPay.Med_deduct).ToString();
                    }
                    else
                    {
                        lblMLDeduct.Text = "";
                    }

                    lblCasRem.Text = (Convert.ToDouble(lblCas.Text.ToString()) - Convert.ToDouble(lblCasEnj.Text.ToString()) - Convert.ToDouble(oPay.Cas_deduct)).ToString();
                    lblMedRem.Text = (Convert.ToDouble(lblMed.Text.ToString()) - Convert.ToDouble(lblMedEnj.Text.ToString()) - Convert.ToDouble(oPay.Med_deduct)).ToString();
                    lblEarRem.Text = (Convert.ToDouble(lblEar.Text.ToString()) - Convert.ToDouble(lblEarEnj.Text.ToString())).ToString();
                    lblMatRem.Text = (Convert.ToDouble(lblMat.Text.ToString()) - Convert.ToDouble(lblMatEnj.Text.ToString())).ToString();
                    lblPatRem.Text = (Convert.ToDouble(lblPat.Text.ToString()) - Convert.ToDouble(lblPatEnj.Text.ToString())).ToString();
                    lblCMERem.Text = (Convert.ToDouble(lblCME.Text.ToString()) - Convert.ToDouble(lblCMEEnj.Text.ToString())).ToString();
                    lblConsRem.Text =(Convert.ToDouble(lblCons.Text.ToString())- Convert.ToDouble(lblConsEnj.Text.ToString())).ToString();
                    lblLWPRem.Text = (Convert.ToDouble(lblLWP.Text.ToString()) - Convert.ToDouble(lblLWPEnj.Text.ToString())).ToString();
                }
            }
            if (oPays.Count == 0)
            {
                //List<LeaveRO> oLeavs = hmsSC.GetEmployeeLeaveDays(Year).ToList();
                List<LeaveRO> oLeavs = hmsSC.GetEmployeeLeaveOpening(Year, Employee).ToList();
                foreach (LeaveRO oPay in oLeavs)
                {
                    lblCas.Text = oPay.Casual.ToString();
                    lblMed.Text = oPay.Medical.ToString();
                    lblEar.Text = oPay.Earn.ToString();
                    lblMat.Text = oPay.Maternity.ToString();
                    lblPat.Text = oPay.Paternity.ToString();
                    lblCME.Text = oPay.CME.ToString();
                    lblCons.Text = oPay.HolidayLeave.ToString();
                    lblLWP.Text = oPay.WithoutPayLeave.ToString();

                    lblCasEnj.Text = oPay.Cas_enj.ToString();
                    lblMedEnj.Text = oPay.Med_enj.ToString();
                    lblEarEnj.Text = oPay.Ear_enj.ToString();
                    lblMatEnj.Text = oPay.Mat_enj.ToString();
                    lblPatEnj.Text = oPay.Pat_enj.ToString();
                    lblCMEEnj.Text = oPay.Cme_enj.ToString();
                    lblConsEnj.Text = oPay.Holidays.ToString();
                    lblLWPEnj.Text = oPay.Without_pay_enj.ToString();

                    lblCasRem.Text = (Convert.ToDouble(lblCas.Text.ToString()) - Convert.ToDouble(lblCasEnj.Text.ToString())).ToString();
                    lblMedRem.Text = (Convert.ToDouble(lblMed.Text.ToString()) - Convert.ToDouble(lblMedEnj.Text.ToString())).ToString();
                    lblEarRem.Text = (Convert.ToDouble(lblEar.Text.ToString()) - Convert.ToDouble(lblEarEnj.Text.ToString())).ToString();
                    lblMatRem.Text = (Convert.ToDouble(lblMat.Text.ToString()) - Convert.ToDouble(lblMatEnj.Text.ToString())).ToString();
                    lblPatRem.Text = (Convert.ToDouble(lblPat.Text.ToString()) - Convert.ToDouble(lblPatEnj.Text.ToString())).ToString();
                    lblCMERem.Text = (Convert.ToDouble(lblCME.Text.ToString()) - Convert.ToDouble(lblCMEEnj.Text.ToString())).ToString();
                    lblConsRem.Text=(Convert.ToDouble(lblCons.Text.ToString()) - Convert.ToDouble(lblConsEnj.Text.ToString())).ToString();
                    lblLWPRem.Text = (Convert.ToDouble(lblLWP.Text.ToString()) - Convert.ToDouble(lblLWPEnj.Text.ToString())).ToString();
                }
            }
        }

        private void txtRespEmpID_KeyUp(object sender, KeyEventArgs e)
        {
            if (txtRespEmpID.Text.ToUpper().Length == 4)
            {
                EmployeeMaster oEmpMas = new EmployeeMaster();

                oEmpMas = hmsSC.GetEmployeeInfoForLeave(txtRespEmpID.Text);
                if (oEmpMas.IsSentToDropList == "0")
                {
                    if (txtRespEmpID.Text == oEmpMas.EmpId)
                    {
                        txtRespEmpName.Text = oEmpMas.FirstName;
                        txtRespEmpDept.Text = oEmpMas.Department.DepartmentTitle;
                        txtRespEmpUnit.Text = oEmpMas.DepartmentUnit.UnitTitle;
                        txtRespEmpDOJ.Text = oEmpMas.DOJ.ToString();
                    }             
                }
                else
                {
                    MessageBox.Show("Drop Listed Employee ID !!!", "HRM", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                txtRespEmpName.Text = string.Empty;
                txtRespEmpDept.Text = string.Empty;
                txtRespEmpUnit.Text = string.Empty;
                txtRespEmpDOJ.Text  = string.Empty;
            }
        }
        
        private void dtpLVEnd_Leave(object sender, EventArgs e)
        {
            if (Convert.ToDateTime(dtpLVStart.Text) <= Convert.ToDateTime(dtpLVEnd.Text))
            {
                int daysDiff = 0;
                if (Convert.ToDateTime(dtpLVStart.Text) <= Convert.ToDateTime(dtpLVEnd.Text))
                {
                    DateTime StartDate = Convert.ToDateTime(dtpLVStart.Text);
                    DateTime EndDate = Convert.ToDateTime(dtpLVEnd.Text);

                    daysDiff = ((TimeSpan)(EndDate - StartDate)).Days + 1;
                    txtTotalDays.Text = daysDiff.ToString();
                    if (cboLeaveType.SelectedValue.ToString() != "0008")
                    {
                        txtWithPayDays.Text = daysDiff.ToString();
                        txtWithoutPayDays.Text = "0";
                    }
                    else
                    {
                        txtWithPayDays.Text = "0";
                        txtWithoutPayDays.Text = daysDiff.ToString();
                    }
                }
            }
            //else
            //{
            //    MessageBox.Show("Start date can not be greater than end date", Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    dtpLVEnd.Focus();
            //}
        }

        private void rdoEmp_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoEmp.Checked == true)
            {
                cboUnit.Enabled = false;
                string EmpID = Utility.UserId;
                txtEmpID.Text = EmpID;
                lbSubName.Visible = false;
                lbSubName.Text = string.Empty;
                lbSubNm.Visible = false;
                txtSearchEmp.Text = string.Empty;
                dgvEmpList.Rows.Clear();
                dgvLeaveStatus.Rows.Clear();

                txtRptSubID.Text = string.Empty;
                txtRptSubTitle.Text = string.Empty;

                dtpLStartDate.Value = DateTime.Today.AddDays(-30);
                dtpLEndDate.Value = DateTime.Today.AddDays(30);

                LoadEmpInfo();
            }
        }

        private void rdoSub_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoSub.Checked == true)
            {
                grpSubInfo.Enabled = true;
                string EmpID = Utility.UserId;
                txtEmpID.Text = string.Empty;
                txtEmpName.Text  = string.Empty;
                txtEmail.Text = string.Empty;
                txtDptGrp.Text  = string.Empty;
                txtDptID.Text = string.Empty;
                txtUnitID.Text = string.Empty;
                txtEmpDepartment.Text  = string.Empty;
                txtEmpDeptUnit.Text = string.Empty;
                txtEmpDOJ.Text = string.Empty;
                txtEmpDOC.Text = string.Empty;
                txtHOD1ID.Text = string.Empty;
                txtHOD1Name.Text = string.Empty;
                txtHOD2ID.Text = string.Empty;
                txtHOD2Name.Text = string.Empty;
                txtSuperviosr1ID.Text = string.Empty;
                txtSuperviosr1Name.Text = string.Empty;
                txtSuperviosr2ID.Text = string.Empty;
                txtSuperviosr2Name.Text = string.Empty;

                txtRespEmpID.Text = string.Empty;
                txtRespEmpName.Text = string.Empty;
                txtRespEmpDept.Text = string.Empty;
                txtRespEmpUnit.Text = string.Empty;
                txtRespEmpDOJ.Text =  string.Empty;
                txtRemarks.Text = string.Empty;

                cboLeaveType.SelectedIndex = 0;
                dtpLVStart.Value = DateTime.Today;
                dtpLVEnd.Value = DateTime.Today;
                txtTotalDays.Text = string.Empty;
                txtContactAddress.Text = string.Empty;
                txtContactNumber.Text = string.Empty;
                txtLVReason.Text = string.Empty;

                lblCas.Text = "0";
                lblMed.Text = "0";
                lblEar.Text = "0";
                lblMat.Text = "0";
                lblPat.Text = "0";
                lblCME.Text = "0";
                lblCons.Text= "0";
                lblLWP.Text = "0";

                lblCasEnj.Text = "0";
                lblMedEnj.Text = "0";
                lblEarEnj.Text = "0";
                lblMatEnj.Text = "0";
                lblPatEnj.Text = "0";
                lblCMEEnj.Text = "0";
                lblConsEnj.Text= "0";
                lblLWPEnj.Text = "0";
              
                lblCasRem.Text = "0";
                lblMedRem.Text = "0";
                lblEarRem.Text = "0";
                lblMatRem.Text = "0";
                lblPatRem.Text = "0";
                lblCMERem.Text = "0";
                lblConsRem.Text= "0";
                lblLWPRem.Text = "0";

                if(empType =="3" ||  empType =="2")
                {
                    cboUnit.Enabled = true;
                    LoadUnits(EmpID, empType);
                }
            }
        }

        private void LoadUnits(string EmpID, string empType)
        {
            if (EmpID != "" && empType !="")
            {
                cboUnit.DisplayMember = "Value";
                cboUnit.ValueMember = "Key";
                cboUnit.DataSource = new BindingSource(Utility.VerifyDic(hmsSC.GetAssignedUnitListDict(EmpID, empType)), null);
            }
        }

        private void btnFormClose_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void btnSaveLeaveApplication_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show("Do you want to Send Application ??", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
              if (dr == DialogResult.Yes)
              {
                  List<string> vf = new List<string>() { "txtEmpID", "txtHOD1ID", "txtSuperviosr1ID", "cboLeaveType", "txtContactNumber", "cboLeaveCause", "dtpLVStart", "dtpLVEnd" };
                  Control control = Utility.ReqFieldValidator(this, vf);
                  if (control != null)
                  {
                      MessageBox.Show(Utility.getFMS(control.Name) + Utility.Req, Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                      control.Focus();
                      return;
                  }
                  if (Convert.ToDateTime(dtpLVStart.Text) <= Convert.ToDateTime(dtpLVEnd.Text))
                  {
                      string a = CheckLeave();
                      if (a == "")
                      {
                          try
                          {
                              EmployeeJobInformation oEmpLvRegis = this.PopulateLeaveApplicationInfo();
                              short i = hmsSC.InsertLeaveApplication(oEmpLvRegis);
                              if (i == 0)
                              {
                                  MessageBox.Show("Application sending failed", Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                              }
                              else if (i > 0)
                              {
                                  if (rdoSub.Checked == true)
                                  {
                                      ClearEmpInfo();
                                  }
                                  else
                                  {
                                      cboLeaveType.SelectedIndex = 0;
                                      txtTotalDays.Text = string.Empty;
                                      txtContactAddress.Text = string.Empty;
                                      txtContactNumber.Text = string.Empty;
                                      txtRemarks.Text = string.Empty;
                                      txtLVReason.Text = string.Empty;
                                      txtRespEmpID.Text = string.Empty;
                                      txtRespEmpName.Text = string.Empty;
                                      txtRespEmpDept.Text = string.Empty;
                                      txtRespEmpUnit.Text = string.Empty;
                                  }
                                  MessageBox.Show("Application sending successful", Utility.MessageSuccessCaption, MessageBoxButtons.OK, MessageBoxIcon.Information);
                              }
                          }
                          catch (Exception ex)
                          {
                              MessageBox.Show(ex.ToString(), Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                          }
                      }
                      else
                      {
                          MessageBox.Show(a, Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                      }
                  }
                  else
                  {
                      MessageBox.Show("Start date can not be greater than end date", Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                      dtpLVEnd.Select();
                  }
              }
        }

        private void ClearEmpInfo()
        {
            txtSearchEmp.Text = string.Empty;
            txtEmpID.Text = string.Empty;
            txtEmpName.Text = string.Empty;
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

            txtRespEmpID.Text = string.Empty;
            txtRespEmpName.Text = string.Empty;
            txtRespEmpDept.Text = string.Empty;
            txtRespEmpUnit.Text = string.Empty;
            txtRespEmpDOJ.Text = string.Empty;
            txtRemarks.Text = string.Empty;

            cboLeaveType.SelectedIndex = 0;
            dtpLVStart.Value = DateTime.Today;
            dtpLVEnd.Value = DateTime.Today;
            txtTotalDays.Text = string.Empty;
            txtContactAddress.Text = string.Empty;
            txtContactNumber.Text = string.Empty;
            txtLVReason.Text = string.Empty;

            lblCas.Text = "0";
            lblMed.Text = "0";
            lblEar.Text = "0";
            lblMat.Text = "0";
            lblPat.Text = "0";
            lblCME.Text = "0";
            lblCons.Text = "0";
            lblLWP.Text = "0";

            lblCasEnj.Text = "0";
            lblMedEnj.Text = "0";
            lblEarEnj.Text = "0";
            lblMatEnj.Text = "0";
            lblPatEnj.Text = "0";
            lblCMEEnj.Text = "0";
            lblConsEnj.Text = "0";
            lblLWPEnj.Text = "0";

            lblCasRem.Text = "0";
            lblMedRem.Text = "0";
            lblEarRem.Text = "0";
            lblMatRem.Text = "0";
            lblPatRem.Text = "0";
            lblCMERem.Text = "0";
            lblConsRem.Text = "0";
            lblLWPRem.Text = "0";
            cboUnit.SelectedIndex = 0;
        }

        private EmployeeJobInformation PopulateLeaveApplicationInfo()
        {  
            EmployeeJobInformation info = new EmployeeJobInformation();

            EmployeeMaster oEmpMas = new EmployeeMaster();
            oEmpMas.EmpId = txtEmpID.Text;
            info.EmployeeMaster = oEmpMas;

            DepartmentGroup grp = new DepartmentGroup();
            grp.DepartmentGroupID = txtDptGrp.Text;
            info.DepartmentGroup = grp;

            Department dpt = new Department();
            dpt.DepartmentID = txtDptID.Text;
            info.Department = dpt;

            DepartmentUnit duni = new DepartmentUnit();
            duni.UnitId = txtUnitID.Text;
            info.DepartmentUnit = duni;

            info.Supervisor1 = txtSuperviosr1ID.Text;
            info.Supervisor2 = txtSuperviosr2ID.Text;
            info.Head1 = txtHOD1ID.Text;
            info.Head2 = txtHOD2ID.Text;

            EmpLeaveRegister oEmpLeaveRegis = new EmpLeaveRegister();
            oEmpLeaveRegis.year = DateTime.Today.Year.ToString();

            LeaveType oLvTp = new LeaveType();
            oLvTp.TypeID = cboLeaveType.SelectedValue.ToString();
            oEmpLeaveRegis.LeaveType = oLvTp;

            oEmpLeaveRegis.StartDate = DateTime.ParseExact(dtpLVStart.Text, "dd/MM/yyyy", new System.Globalization.CultureInfo("en-GB"));
            oEmpLeaveRegis.EndDate = DateTime.ParseExact(dtpLVEnd.Text, "dd/MM/yyyy", new System.Globalization.CultureInfo("en-GB"));
            oEmpLeaveRegis.LeaveDays = Convert.ToDouble( txtTotalDays.Text);
            oEmpLeaveRegis.LeaveCauseFlag = txtLVReason.Text;

            oEmpLeaveRegis.AddrtessWhileOnLeave = txtContactAddress.Text;
            oEmpLeaveRegis.ContractNumberWhileOnLeave = txtContactNumber.Text;
            oEmpLeaveRegis.ResponsibilityHolderID = txtRespEmpID.Text;
            oEmpLeaveRegis.Remarks =txtRemarks.Text;

            if(rdoEmp.Checked == true)
            {
                 oEmpLeaveRegis.ApplicationSendBy = "1";
            }
            else
            {
                 oEmpLeaveRegis.ApplicationSendBy = "2";
            }

            oEmpLeaveRegis.AuthorityType = empType;
            info.EmpLeaveRegister = oEmpLeaveRegis;
            
            EntryParameter ep = new EntryParameter();
            ep.CompanyID = Utility.CompanyID;
            ep.EntryBy = Utility.UserId;
            ep.UpdateBy = Utility.UserId;
            ep.LocationID = Utility.LocationID;
            ep.MachineID = Utility.MachineID;
            info.Entryparameter = ep;            
            return info;

        }

      
        private void btnShowLeaveStatus_Click(object sender, EventArgs e)
        {
            if (rdoEmp.Checked == true)
            {
                dgvLeaveStatus.Rows.Clear();
                int i = 0;
                List<EmployeeJobInformation> LeaveApp = hmsSC.GetLeaveStatus(dtpLStartDate.Value.ToLongDateString(), dtpLEndDate.Value.ToLongDateString(), Utility.UserId).ToList();
                if (LeaveApp.Count > 0)
                {
                    foreach (EmployeeJobInformation ds in LeaveApp)
                    {
                        dgvLeaveStatus.Rows.Add(1);
                        dgvLeaveStatus.Rows[i].Cells[0].Value = ds.EmpLeaveRegister.LeaveType.TypeTitle;
                        dgvLeaveStatus.Rows[i].Cells[1].Value = ds.EmpLeaveRegister.StartDate.Value.ToString("dd/MM/yyyy");
                        dgvLeaveStatus.Rows[i].Cells[2].Value = ds.EmpLeaveRegister.EndDate.Value.ToString("dd/MM/yyyy");
                        dgvLeaveStatus.Rows[i].Cells[3].Value = ds.EmpLeaveRegister.LeaveDays;
                        dgvLeaveStatus.Rows[i].Cells[4].Value = ds.EmpLeaveRegister.ResponsibilityHolderName;
                        dgvLeaveStatus.Rows[i].Cells[5].Value = ds.Entryparameter.EntryDate.ToString("dd/MM/yyyy");
                        if (ds.EmpLeaveRegister.IsCancel == "No")
                        {
                            dgvLeaveStatus.Rows[i].Cells[6].Value = ds.EmpLeaveRegister.IsSVApproved;
                            dgvLeaveStatus.Rows[i].Cells[7].Value = ds.EmpLeaveRegister.IsHODApproved;
                            dgvLeaveStatus.Rows[i].Cells[8].Value = ds.EmpLeaveRegister.IsHRApproved;
                        }
                        else
                        {
                            dgvLeaveStatus.Rows[i].Cells[6].Value = "N/A";
                            dgvLeaveStatus.Rows[i].Cells[7].Value = "N/A";
                            dgvLeaveStatus.Rows[i].Cells[8].Value = "N/A";
                        }
                        dgvLeaveStatus.Rows[i].Cells[9].Value = ds.EmpLeaveRegister.IsCancel;
                        dgvLeaveStatus.Rows[i].Cells[10].Value = ds.EmpLeaveRegister.CancelReason;
                        dgvLeaveStatus.Rows[i].Cells[11].Value = ds.EmpLeaveRegister.CancelByName;
                        dgvLeaveStatus.Rows[i].Cells[12].Value = ds.EmpLeaveRegister.Serial;

                        i = i + 1;
                    }
                    dgvLeaveStatus.ClearSelection();
                }
                else
                {
                    return;
                }
            }
            if (rdoSub.Checked == true)
            {
                if (lbSubName.Text != "")
                {
                    dgvLeaveStatus.Rows.Clear();
                    int i = 0;
                    List<EmployeeJobInformation> LeaveApp = hmsSC.GetLeaveStatus(dtpLStartDate.Value.ToLongDateString(), dtpLEndDate.Value.ToLongDateString(), lbSubName.Text).ToList();
                    if (LeaveApp.Count > 0)
                    {
                        foreach (EmployeeJobInformation ds in LeaveApp)
                        {
                            dgvLeaveStatus.Rows.Add(1);
                            dgvLeaveStatus.Rows[i].Cells[0].Value = ds.EmpLeaveRegister.LeaveType.TypeTitle;
                            dgvLeaveStatus.Rows[i].Cells[1].Value = ds.EmpLeaveRegister.StartDate.Value.ToString("dd/MM/yyyy");
                            dgvLeaveStatus.Rows[i].Cells[2].Value = ds.EmpLeaveRegister.EndDate.Value.ToString("dd/MM/yyyy");
                            dgvLeaveStatus.Rows[i].Cells[3].Value = ds.EmpLeaveRegister.LeaveDays;
                            dgvLeaveStatus.Rows[i].Cells[4].Value = ds.EmpLeaveRegister.ResponsibilityHolderName;
                            dgvLeaveStatus.Rows[i].Cells[5].Value = ds.Entryparameter.EntryDate.ToString("dd/MM/yyyy");
                            if (ds.EmpLeaveRegister.IsCancel == "No")
                            {
                                dgvLeaveStatus.Rows[i].Cells[6].Value = ds.EmpLeaveRegister.IsSVApproved;
                                dgvLeaveStatus.Rows[i].Cells[7].Value = ds.EmpLeaveRegister.IsHODApproved;
                                dgvLeaveStatus.Rows[i].Cells[8].Value = ds.EmpLeaveRegister.IsHRApproved;
                            }
                            else
                            {
                                dgvLeaveStatus.Rows[i].Cells[6].Value = "N/A";
                                dgvLeaveStatus.Rows[i].Cells[7].Value = "N/A";
                                dgvLeaveStatus.Rows[i].Cells[8].Value = "N/A";
                            }
                            dgvLeaveStatus.Rows[i].Cells[9].Value = ds.EmpLeaveRegister.IsCancel;
                            dgvLeaveStatus.Rows[i].Cells[10].Value = ds.EmpLeaveRegister.CancelReason;
                            dgvLeaveStatus.Rows[i].Cells[11].Value = ds.EmpLeaveRegister.CancelByName;
                            dgvLeaveStatus.Rows[i].Cells[12].Value = ds.EmpLeaveRegister.Serial;

                            i = i + 1;
                        }
                        dgvLeaveStatus.ClearSelection();
                    }
                    else
                    {
                        return;
                    }
                }
                else
                {
                    MessageBox.Show("Select the subordinate please", Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void txtSearchEmp_KeyUp(object sender, KeyEventArgs e)
        {
            if (dgvEmpList.Rows.Count > 0)
            {
                FilterEmployeeList(dgvEmpList, txtSearchEmp.Text);
            }
        }

        private void cboUnit_SelectedIndexChanged(object sender, EventArgs e)
        {
            dgvEmpList.Rows.Clear();
            int i = 0;
            emp = hmsSC.GetUnitWiseEmpList(cboUnit.SelectedValue.ToString(), Utility.UserId).ToList();
            if (emp.Count > 0)
            {
                foreach (EmployeeMaster ds in emp)
                {
                    if (ds.EmpId != Utility.UserId)
                    {
                        dgvEmpList.Rows.Add(1);
                        dgvEmpList.Rows[i].Cells[0].Value = ds.EmpId;
                        dgvEmpList.Rows[i].Cells[1].Value = ds.FirstName;
                        dgvEmpList.Rows[i].Cells[2].Value = ds.Department.DepartmentTitle;
                        dgvEmpList.Rows[i].Cells[3].Value = ds.DepartmentUnit.UnitTitle;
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
                    dgvEmpList.Rows[i].Cells[2].Value = ds.Department.DepartmentTitle;
                    dgvEmpList.Rows[i].Cells[3].Value = ds.DepartmentUnit.UnitTitle;
                    i = i + 1;
                }
                dgvEmpList.ClearSelection();
            }
        }

        private void dgvEmpList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvEmpList.Rows.Count > 0)
            {
                dgvEmpList.CurrentRow.Selected = true;
            }
        }

        private void dgvEmpList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (rdoSub.Checked == true)
            {
                if (dgvEmpList.Rows.Count > 0)
                {
                    if (e.ColumnIndex == 4 && e.RowIndex != -1)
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
                                txtDptGrp.Text = oEmpMas.Department.DepartmentGroup.DepartmentGroupID;
                                txtDptID.Text = oEmpMas.Department.DepartmentID;
                                txtUnitID.Text = oEmpMas.DepartmentUnit.UnitId;
                                txtEmpDepartment.Text = oEmpMas.Department.DepartmentTitle;
                                txtEmpDeptUnit.Text = oEmpMas.DepartmentUnit.UnitTitle;
                                txtEmpDOJ.Text = oEmpMas.DOJ.ToString();
                                txtEmpDOC.Text = oEmpMas.DOC.ToString();
                                txtHOD1ID.Text = oEmpMas.EmployeeJobInformation.Head1;
                                txtHOD1Name.Text = oEmpMas.EmployeeJobInformation.Head1Name;
                                txtHOD2ID.Text = oEmpMas.EmployeeJobInformation.Head2;
                                txtHOD2Name.Text = oEmpMas.EmployeeJobInformation.Head2Name;
                                txtSuperviosr1ID.Text = oEmpMas.EmployeeJobInformation.Supervisor1;
                                txtSuperviosr1Name.Text = oEmpMas.EmployeeJobInformation.Supervisor1Name;
                                txtSuperviosr2ID.Text = oEmpMas.EmployeeJobInformation.Supervisor2;
                                txtSuperviosr2Name.Text = oEmpMas.EmployeeJobInformation.Supervisor2Name;

                                if (year != "")
                                {
                                    LoadEmployeeLeaveSummary(year, Emp_ID);
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.ToString(), Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                    if (e.ColumnIndex == 5 && e.RowIndex != -1)
                    {
                        tabLv.SelectedIndex = 1;
                        lbSubName.Visible = true;
                        lbSubNm.Visible = true;
                        lbSubName.Text = dgvEmpList.Rows[e.RowIndex].Cells[0].Value.ToString();

                        dtpLStartDate.Value = DateTime.Today.AddDays(-30);
                        dtpLEndDate.Value = DateTime.Today.AddDays(30);
                        btnShowLeaveStatus.PerformClick();

                    }
                    if (e.ColumnIndex == 6 && e.RowIndex != -1)
                    {
                        tabLv.SelectedIndex = 2;
                        txtRptSubID.Text = dgvEmpList.Rows[e.RowIndex].Cells[0].Value.ToString();
                        txtRptSubTitle.Text = dgvEmpList.Rows[e.RowIndex].Cells[1].Value.ToString();

                        //try
                        //{
                        //    string year = DateTime.Today.Year.ToString();

                        //    if (txtRptSubID.Text != "")
                        //    {
                        //        EmployeeMaster oEmpMas = hmsSC.GetEmployeeInfoForLeave(txtRptSubID.Text);

                        //        cboDepartmentType.SelectedValue = oEmpMas.Department.DepartmentType.TypeID.ToString();
                        //        cboDepartmentGroup.SelectedValue = oEmpMas.Department.DepartmentGroup.DepartmentGroupID.ToString();
                        //        cboDepartment.SelectedValue = oEmpMas.Department.DepartmentID.ToString();
                        //        cboDeptUnit.SelectedValue = oEmpMas.DepartmentUnit.UnitId.ToString();

                        //        txtRptEmpID.Text = Utility.UserId.ToString();

                        //    }
                        //}
                        //catch (Exception ex)
                        //{
                        //    MessageBox.Show(ex.ToString(), Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        //}
                    }
                }
            }
        }

        private void cboLeaveType_SelectedIndexChanged(object sender, EventArgs e)
        {
            //lblCasRem.Text = "0";//lblMedRem.Text = "0";  //lblEarRem.Text = "0"; //lblMatRem.Text = "0";
            //lblPatRem.Text = "0"; //lblCMERem.Text = "0";   //lblConsRem.Text = "0";//lblLWPRem.Text = "0";

            dtpLVStart.Value = DateTime.Today;
            dtpLVEnd.Value = DateTime.Today;
            if (cboLeaveType.SelectedValue.ToString() == "0001" && Convert.ToInt32(lblCasRem.Text) <= 0)
            {
                 MessageBox.Show("You do not have Casual Leave balance", Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                 cboLeaveType.SelectedIndex = 0;
            }
            else if (cboLeaveType.SelectedValue.ToString() == "0002" && Convert.ToInt32(lblMedRem.Text) <= 0)
            {
                 MessageBox.Show("You do not have Medical Leave balance", Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                 cboLeaveType.SelectedIndex = 0;
            }
            else if (cboLeaveType.SelectedValue.ToString() == "0003" && Convert.ToInt32(lblEarRem.Text) <= 0)
            {
                MessageBox.Show("You do not have Earn Leave balance", Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboLeaveType.SelectedIndex = 0;
            }
            else if (cboLeaveType.SelectedValue.ToString() == "0004" && Convert.ToInt32(lblMatRem.Text) <= 0)
            {
                MessageBox.Show("You do not have Maternity Leave balance", Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboLeaveType.SelectedIndex = 0;
            }
            else if (cboLeaveType.SelectedValue.ToString() == "0005" && Convert.ToInt32(lblPatRem.Text) <= 0)
            {
                MessageBox.Show("You do not have Paternity Leave balance", Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboLeaveType.SelectedIndex = 0;
            }
            else if (cboLeaveType.SelectedValue.ToString() == "0006" && Convert.ToInt32(lblCMERem.Text) <= 0)
            {
                MessageBox.Show("You do not have CME Leave balance", Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboLeaveType.SelectedIndex = 0;
            }
            else if (cboLeaveType.SelectedValue.ToString() == "0007" && Convert.ToInt32(lblConsRem.Text) <= 0)
            {
                MessageBox.Show("You do not have Consolidated Leave balance", Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboLeaveType.SelectedIndex = 0;
            }
            else if (cboLeaveType.SelectedValue.ToString() == "0008" && Convert.ToInt32(lblLWPRem.Text) <= 0)
            {
                MessageBox.Show("You do not have Leave Without Pay balance", Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboLeaveType.SelectedIndex = 0;
            }
            else
            {
                //do nothing
            }
        }
        private void txtTotalDays_TextChanged(object sender, EventArgs e)
        {
            //lblCasRem.Text = "0";//lblMedRem.Text = "0";  //lblEarRem.Text = "0"; //lblMatRem.Text = "0";
            //lblPatRem.Text = "0"; //lblCMERem.Text = "0";   //lblConsRem.Text = "0";//lblLWPRem.Text = "0";
            
            if (cboLeaveType.SelectedValue.ToString() == "0001" && Convert.ToInt32(lblCasRem.Text) < Convert.ToInt32(txtTotalDays.Text))
            {
                MessageBox.Show("Total leave days can not be greater than Remaining Casual leave balance", Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (cboLeaveType.SelectedValue.ToString() == "0002" && Convert.ToInt32(lblMedRem.Text) < Convert.ToInt32(txtTotalDays.Text))
            {
                MessageBox.Show("Total leave days can not be greater than Remaining Medical Leave balance", Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (cboLeaveType.SelectedValue.ToString() == "0003" && Convert.ToInt32(lblEarRem.Text) < Convert.ToInt32(txtTotalDays.Text))
            {
                MessageBox.Show("Total leave days can not be greater than Remaining Earn Leave balance", Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (cboLeaveType.SelectedValue.ToString() == "0004" && Convert.ToInt32(lblMatRem.Text) < Convert.ToInt32(txtTotalDays.Text))
            {
                MessageBox.Show("Total leave days can not be greater than Remaining Maternity Leave balance", Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (cboLeaveType.SelectedValue.ToString() == "0005" && Convert.ToInt32(lblPatRem.Text) < Convert.ToInt32(txtTotalDays.Text))
            {
                MessageBox.Show("Total leave days can not be greater than Remaining Paternity Leave balance", Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (cboLeaveType.SelectedValue.ToString() == "0006" && Convert.ToInt32(lblCMERem.Text) < Convert.ToInt32(txtTotalDays.Text))
            {
                MessageBox.Show("Total leave days can not be greater than Remaining CME Leave balance", Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (cboLeaveType.SelectedValue.ToString() == "0007" && Convert.ToInt32(lblConsRem.Text) < Convert.ToInt32(txtTotalDays.Text))
            {
                MessageBox.Show("Total leave days can not be greater than Remaining Consolidated Leave balance", Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (cboLeaveType.SelectedValue.ToString() == "0008" && Convert.ToInt32(lblLWPRem.Text) < Convert.ToInt32(txtTotalDays.Text))
            {
                MessageBox.Show("Total leave days can not be greater than Remaining Leave Without Pay balance", Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                //do nothing
            }
        }

        private void dtpLVEnd_ValueChanged(object sender, EventArgs e)
        {
            int daysDiff = 0;
            if (Convert.ToDateTime(dtpLVStart.Text) <= Convert.ToDateTime(dtpLVEnd.Text))
            {
                DateTime StartDate = Convert.ToDateTime(dtpLVStart.Text);
                DateTime EndDate = Convert.ToDateTime(dtpLVEnd.Text);

                daysDiff = ((TimeSpan)(EndDate - StartDate)).Days + 1;
                txtTotalDays.Text = daysDiff.ToString();
                if (cboLeaveType.SelectedValue.ToString() != "0008")
                {
                    txtWithPayDays.Text = daysDiff.ToString();
                    txtWithoutPayDays.Text = "0";
                }
                else
                {
                    txtWithPayDays.Text = "0";
                    txtWithoutPayDays.Text = daysDiff.ToString();
                }
            }
            else
            {
                MessageBox.Show("Start date can not be greater than end date", Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpLVEnd.Focus();
            }
        }

        private string CheckLeave()
        {
            string a = "";
            if (cboLeaveType.SelectedValue.ToString() == "0001" && Convert.ToInt32(txtTotalDays.Text) > 3)
            {
                dtpLVEnd.Select();
                a = "You can enjoy maximum 3 days Casual leave at a time";
            }
            else if (cboLeaveType.SelectedValue.ToString() == "0002" && Convert.ToInt32(txtTotalDays.Text) > 2)
            {
                MessageBox.Show("Please provide proper documents to HR Department for more than 2 days medical leave" , Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                a = "";
            }
            //else if (cboLeaveType.SelectedValue.ToString() == "0003" && Convert.ToInt32(lblEarRem.Text) < Convert.ToInt32(txtTotalDays.Text))
            //{
            //    MessageBox.Show("Total leave days can not be greater than Remaining Earn Leave balance", Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //}
            //else if (cboLeaveType.SelectedValue.ToString() == "0004" && Convert.ToInt32(lblMatRem.Text) < Convert.ToInt32(txtTotalDays.Text))
            //{
            //    MessageBox.Show("Total leave days can not be greater than Remaining Maternity Leave balance", Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //}
            //else if (cboLeaveType.SelectedValue.ToString() == "0005" && Convert.ToInt32(lblPatRem.Text) < Convert.ToInt32(txtTotalDays.Text))
            //{
            //    MessageBox.Show("Total leave days can not be greater than Remaining Paternity Leave balance", Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //}
            //else if (cboLeaveType.SelectedValue.ToString() == "0006" && Convert.ToInt32(lblCMERem.Text) < Convert.ToInt32(txtTotalDays.Text))
            //{
            //    MessageBox.Show("Total leave days can not be greater than Remaining CME Leave balance", Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //}
            //else if (cboLeaveType.SelectedValue.ToString() == "0007" && Convert.ToInt32(lblConsRem.Text) < Convert.ToInt32(txtTotalDays.Text))
            //{
            //    MessageBox.Show("Total leave days can not be greater than Remaining Consolidated Leave balance", Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //}
            //else if (cboLeaveType.SelectedValue.ToString() == "0008" && Convert.ToInt32(lblLWPRem.Text) < Convert.ToInt32(txtTotalDays.Text))
            //{
            //    MessageBox.Show("Total leave days can not be greater than Remaining Leave Without Pay balance", Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //}
            else
            {
                a = "";
            }
            return a;
        }

        private void grpSubInfo_Enter(object sender, EventArgs e)
        {

        }

        private void rdoMonthlyAttendanceSheet_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoMonthlyAttendanceSheet.Checked == true)
            {
                if (rdoEmp.Checked == true)
                {
                    gbDept.Enabled = false;

                    cboDepartmentType.SelectedValue = Utility.UserDepartmentTypeID.ToString();
                    cboDepartmentGroup.SelectedValue = Utility.UserDepartmentGroupID.ToString();
                    cboDepartment.SelectedValue = Utility.UserDepartID.ToString();
                    cboDeptUnit.SelectedValue = Utility.UserUnitID.ToString();

                    txtRptEmpID.Text = Utility.UserId.ToString();

                    cboYear.Enabled = false;
                    cboDateType.Enabled = true;
                    dtStartDate.Enabled = true;
                    dtEndDate.Enabled = true;
                }
                if (rdoSub.Checked == true)
                {
                    gbDept.Enabled = false;

                    string year = DateTime.Today.Year.ToString();

                    if (txtRptSubID.Text != "")
                    {
                        EmployeeMaster oEmpMas = hmsSC.GetEmployeeInfoForLeave(txtRptSubID.Text);

                        cboDepartmentType.SelectedValue = oEmpMas.Department.DepartmentType.TypeID.ToString();
                        cboDepartmentGroup.SelectedValue = oEmpMas.Department.DepartmentGroup.DepartmentGroupID.ToString();
                        cboDepartment.SelectedValue = oEmpMas.Department.DepartmentID.ToString();
                        cboDeptUnit.SelectedValue = oEmpMas.DepartmentUnit.UnitId.ToString();

                    }
                    cboYear.Enabled = false;
                    cboDateType.Enabled = true;
                    dtStartDate.Enabled = true;
                    dtEndDate.Enabled = true;
                }
            }
        }

        private void rdoPunchReport_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoPunchReport.Checked == true)
            {
                if (rdoEmp.Checked == true)
                {
                    gbDept.Enabled = false;

                    cboDepartmentType.SelectedValue = Utility.UserDepartmentTypeID.ToString();
                    cboDepartmentGroup.SelectedValue = Utility.UserDepartmentGroupID.ToString();
                    cboDepartment.SelectedValue = Utility.UserDepartID.ToString();
                    cboDeptUnit.SelectedValue = Utility.UserUnitID.ToString();

                    txtRptEmpID.Text = Utility.UserId.ToString();

                    cboYear.Enabled = false;
                    cboDateType.Enabled = true;
                    dtStartDate.Enabled = true;
                    dtEndDate.Enabled = true;
                }
                if (rdoSub.Checked == true)
                {
                    gbDept.Enabled = false;

                    string year = DateTime.Today.Year.ToString();

                    if (txtRptSubID.Text != "")
                    {
                        EmployeeMaster oEmpMas = hmsSC.GetEmployeeInfoForLeave(txtRptSubID.Text);

                        cboDepartmentType.SelectedValue = oEmpMas.Department.DepartmentType.TypeID.ToString();
                        cboDepartmentGroup.SelectedValue = oEmpMas.Department.DepartmentGroup.DepartmentGroupID.ToString();
                        cboDepartment.SelectedValue = oEmpMas.Department.DepartmentID.ToString();
                        cboDeptUnit.SelectedValue = oEmpMas.DepartmentUnit.UnitId.ToString();
                    }
                    cboYear.Enabled = false;
                    cboDateType.Enabled = true;
                    dtStartDate.Enabled = true;
                    dtEndDate.Enabled = true;
                }
            }
        }

        private void rdoLeave_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoLeave.Checked == true)
            {
                if (rdoEmp.Checked == true)
                {
                    gbDept.Enabled = false;

                    cboDepartmentType.SelectedValue = Utility.UserDepartmentTypeID.ToString();
                    cboDepartmentGroup.SelectedValue = Utility.UserDepartmentGroupID.ToString();
                    cboDepartment.SelectedValue = Utility.UserDepartID.ToString();
                    cboDeptUnit.SelectedValue = Utility.UserUnitID.ToString();

                    txtRptEmpID.Text = Utility.UserId.ToString();
                    cboYear.Enabled = true;
                    cboDateType.Enabled = false;
                    dtStartDate.Enabled = false;
                    dtEndDate.Enabled = false;
                }
                if(rdoSub.Checked == true)
                {
                    gbDept.Enabled = false;

                    string year = DateTime.Today.Year.ToString();

                    if (txtRptSubID.Text != "")
                    {
                        EmployeeMaster oEmpMas = hmsSC.GetEmployeeInfoForLeave(txtRptSubID.Text);

                        cboDepartmentType.SelectedValue = oEmpMas.Department.DepartmentType.TypeID.ToString();

                        if (cboDepartmentType.SelectedValue != null)
                        {
                            cboDepartmentGroup.DisplayMember = "Value";
                            cboDepartmentGroup.ValueMember = "Key";
                            cboDepartmentGroup.DataSource = new BindingSource(hmsSC.GetDeptGroupDicByType(cboDepartmentType.SelectedValue.ToString()), null);
                        }
                        cboDepartmentGroup.SelectedValue = oEmpMas.Department.DepartmentGroup.DepartmentGroupID.ToString();
                        cboDepartment.SelectedValue = oEmpMas.Department.DepartmentID.ToString();
                        cboDeptUnit.SelectedValue = oEmpMas.DepartmentUnit.UnitId.ToString();

                    }

                    cboYear.Enabled = true;
                    cboDateType.Enabled = false;
                    dtStartDate.Enabled = false;
                    dtEndDate.Enabled = false;
                }
            }
        }

        private void rdoFoodBill_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoFoodBill.Checked == true)
            {
                if (rdoEmp.Checked == true)
                {
                    gbDept.Enabled = false;

                    cboDepartmentType.SelectedValue = Utility.UserDepartmentTypeID.ToString();
                    cboDepartmentGroup.SelectedValue = Utility.UserDepartmentGroupID.ToString();
                    cboDepartment.SelectedValue = Utility.UserDepartID.ToString();
                    cboDeptUnit.SelectedValue = Utility.UserUnitID.ToString();

                    txtRptEmpID.Text = Utility.UserId.ToString();
                    cboYear.Enabled = false;
                    cboDateType.Enabled = true;
                    dtStartDate.Enabled = true;
                    dtEndDate.Enabled = true;
                    dtStartDate.Text = DateTime.Today.AddDays(-30).ToShortDateString();
                    dtEndDate.Text = DateTime.Today.ToShortDateString();
                }
                else
                {
                    cboYear.Enabled = false;
                    cboDateType.Enabled = true;
                    dtStartDate.Enabled = true;
                    dtEndDate.Enabled = true;
                    dtStartDate.Text = DateTime.Today.AddDays(-30).ToShortDateString();
                    dtEndDate.Text = DateTime.Today.ToShortDateString();
                }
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
            if (cboDepartment.SelectedValue != null)
            {
                cboDeptUnit.DisplayMember = "Value";
                cboDeptUnit.ValueMember = "Key";
                cboDeptUnit.DataSource = new BindingSource(Utility.VerifyDic(hmsSC.GetDeptUnitDic(cboDepartmentGroup.SelectedValue.ToString(), cboDepartment.SelectedValue.ToString())), null);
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

        private void btnShowReport_Click(object sender, EventArgs e)
        {

 #region Emp Rpt
            if (rdoEmp.Checked == true)
            {
                if (rdoPunchReport.Checked == true)
                {
                    if (cboDateType.Text != "" && dtStartDate.Text != "  /  /" && dtEndDate.Text != "  /  /")
                    {
                        PunchReport(txtRptEmpID.Text);
                    }
                    else
                        MessageBox.Show("You must have to give date range");
                }
                if (rdoMonthlyAttendanceSheet.Checked == true)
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
                            MonthlyAttendanceSheet(txtRptEmpID.Text);
                        }
                        else
                        {
                            MonthlyAttendanceSheet(txtRptEmpID.Text);
                        }
                    }
                    else
                        MessageBox.Show("You must have to give date range");
                }
                if (rdoLeave.Checked == true)
                {
                    if (cboYear.Text != "")
                    {
                        LeaveReport(txtRptEmpID.Text);
                    }
                    else
                        MessageBox.Show("Please select Year");
                }

                if ( rdoFoodBill.Checked == true)
                {
                    if (cboDateType.Text != "" && dtStartDate.Text != "  /  /" && dtEndDate.Text != "  /  /")
                    {
                        FoodBillReport(txtRptEmpID.Text);
                    }
                    else
                        MessageBox.Show("You must have to give date range");
                }
            }
 #endregion Emp Rpt
 #region  Sub Rpt 
            if (rdoSub.Checked == true)
            {
                if (rdoPunchReport.Checked == true)
                {
                    if (cboDateType.Text != "" && dtStartDate.Text != "  /  /" && dtEndDate.Text != "  /  /")
                    {
                        PunchReport(txtRptSubID.Text);
                    }
                    else
                        MessageBox.Show("You must have to give date range");
                }
                if (rdoMonthlyAttendanceSheet.Checked == true)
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
                            MonthlyAttendanceSheet(txtRptSubID.Text);
                        }
                        else
                        {
                            MonthlyAttendanceSheet(txtRptSubID.Text);
                        }
                    }
                    else
                        MessageBox.Show("You must have to give date range");
                }
                if (rdoLeave.Checked == true)
                {
                    if (cboYear.Text != "")
                    {
                        LeaveReport(txtRptSubID.Text);
                    }
                    else
                        MessageBox.Show("Please select Year");
                }

                if (rdoFoodBill.Checked == true)
                {
                    if (cboDateType.Text != "" && dtStartDate.Text != "  /  /" && dtEndDate.Text != "  /  /")
                    {
                        FoodBillReport(txtRptSubID.Text);
                    }
                    else
                        MessageBox.Show("You must have to give date range");
                }
            }
#endregion Sub Rpt
        }

        private void FoodBillReport(string Emp_ID)
        {
            AH.ModuleController.UI.FNB.Reports.Viewer.frmReportViewer frm = new AH.ModuleController.UI.FNB.Reports.Viewer.frmReportViewer();
            frm.selector = AH.ModuleController.UI.FNB.Reports.Viewer.ViewerSelector.MealDetails;
            frm.strFromDate =dtStartDate.Text.ToString();
            frm.strToDate = dtEndDate.Text.ToString();
            frm.Where = Emp_ID;
            frm.CallName = "All";
            frm.ShowDialog();

        }

        private void LeaveReport(string Emp_ID)
        {
            AH.ModuleController.UI.HR.Reports.Viewer.frmReportViewer ofrmReportViewerHR = new AH.ModuleController.UI.HR.Reports.Viewer.frmReportViewer();
            ofrmReportViewerHR.selector = AH.ModuleController.UI.HR.Reports.Viewer.ViewerSelector.leaveReport;
            //ofrmReportViewerHR.StartDate = Convert.ToDateTime(dtStartDate.Text);
            //ofrmReportViewerHR.EndDate = Convert.ToDateTime(dtEndDate.Text);
            //ofrmReportViewerHR.ReportSecondParameter = ofrmReportViewerHR.GetDateRange();
            //ofrmReportViewerHR.strDeptGrp = cboDepartmentGroup.SelectedValue.ToString();
            //ofrmReportViewerHR.strDept = cboDepartment.SelectedValue.ToString();
            //ofrmReportViewerHR.strUnit = cboDeptUnit.SelectedValue.ToString();
            ofrmReportViewerHR.strEmpID = Emp_ID;
            //ofrmReportViewerHR.Sdate = dtStartDate.Text.ToString();
           // ofrmReportViewerHR.Edate = dtEndDate.Text.ToString();
            ofrmReportViewerHR.strYear = cboYear.Text;
            ofrmReportViewerHR.ViewReport();
        }
        public void PunchReport(string Emp_ID)
        {
            AH.ModuleController.UI.HR.Reports.Viewer.frmReportViewer ofrmReportViewerHR = new AH.ModuleController.UI.HR.Reports.Viewer.frmReportViewer();
            ofrmReportViewerHR.selector = AH.ModuleController.UI.HR.Reports.Viewer.ViewerSelector.Punch;
            ofrmReportViewerHR.StartDate = Convert.ToDateTime(dtStartDate.Text);
            ofrmReportViewerHR.EndDate = Convert.ToDateTime(dtEndDate.Text);
            ofrmReportViewerHR.ReportSecondParameter = ofrmReportViewerHR.GetDateRange();
            ofrmReportViewerHR.strDeptGrp = cboDepartmentGroup.SelectedValue.ToString();
            ofrmReportViewerHR.strDept = cboDepartment.SelectedValue.ToString();
            ofrmReportViewerHR.strUnit = cboDeptUnit.SelectedValue.ToString();
            ofrmReportViewerHR.strEmpID = Emp_ID;
            ofrmReportViewerHR.Sdate = dtStartDate.Text.ToString();
            ofrmReportViewerHR.Edate = dtEndDate.Text.ToString();
            ofrmReportViewerHR.ViewReport();
        }
        public void MonthlyAttendanceSheet(string Emp_ID)
        {
            string strDrop = "";
            AH.ModuleController.UI.HR.Reports.Viewer.frmReportViewer ofrmReportViewerHR = new AH.ModuleController.UI.HR.Reports.Viewer.frmReportViewer();
            ofrmReportViewerHR.selector = AH.ModuleController.UI.HR.Reports.Viewer.ViewerSelector.MonthlyAttendanceNew;
            ofrmReportViewerHR.StartDate = Convert.ToDateTime(dtStartDate.Text);
            ofrmReportViewerHR.EndDate = Convert.ToDateTime(dtEndDate.Text);
            ofrmReportViewerHR.ReportSecondParameter = ofrmReportViewerHR.GetDateRange();
            ofrmReportViewerHR.strDeptGrp = cboDepartmentGroup.SelectedValue.ToString();
            ofrmReportViewerHR.strDept = cboDepartment.SelectedValue.ToString();
            ofrmReportViewerHR.strUnit = cboDeptUnit.SelectedValue.ToString();
            ofrmReportViewerHR.strEmpID = Emp_ID; 
            ofrmReportViewerHR.Sdate = dtStartDate.Text.ToString();
            ofrmReportViewerHR.Edate = dtEndDate.Text.ToString();
            ofrmReportViewerHR.ViewReport();
        }

        private void dgvLeaveStatus_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvLeaveStatus.Rows.Count > 0)
            {
                dgvLeaveStatus.CurrentRow.Selected = true;
            }
        }

        private void pnlTop_Paint(object sender, PaintEventArgs e)
        {

        }

        private void tabLv_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabLv.SelectedIndex == 0)
            {
                #region Active
                pnl1.BackColor  = Color.Crimson;
                pnl2.BackColor  = Color.Crimson;
                uPnl1.BackColor = Color.Crimson;
                dPnl1.BackColor = Color.Crimson;
                #endregion

                #region InActive

                pnl3.BackColor  = Color.RoyalBlue;
                pnl4.BackColor  = Color.RoyalBlue;

                uPnl2.BackColor = Color.RoyalBlue;
                uPnl3.BackColor = Color.RoyalBlue;

                dPnl2.BackColor = Color.RoyalBlue;
                dPnl3.BackColor = Color.RoyalBlue;
                dPnl4.BackColor = Color.RoyalBlue;
                dPnl5.BackColor = Color.RoyalBlue;
                dPnl6.BackColor = Color.RoyalBlue;
                dPnl7.BackColor = Color.RoyalBlue;
                dPnl8.BackColor = Color.RoyalBlue;
                dPnl9.BackColor = Color.RoyalBlue;
                #endregion
            }
            if (tabLv.SelectedIndex == 1)
            {
                #region Active
                pnl2.BackColor = Color.Crimson;
                pnl3.BackColor = Color.Crimson;
                uPnl2.BackColor = Color.Crimson;
                dPnl5.BackColor = Color.Crimson;
                #endregion

                #region InActive
                pnl1.BackColor = Color.RoyalBlue;
                pnl4.BackColor = Color.RoyalBlue;

                uPnl1.BackColor = Color.RoyalBlue;
                uPnl3.BackColor = Color.RoyalBlue;

                dPnl1.BackColor = Color.RoyalBlue;
                dPnl2.BackColor = Color.RoyalBlue;
                dPnl3.BackColor = Color.RoyalBlue;
                dPnl4.BackColor = Color.RoyalBlue;
                dPnl6.BackColor = Color.RoyalBlue;
                dPnl7.BackColor = Color.RoyalBlue;
                dPnl8.BackColor = Color.RoyalBlue;
                dPnl9.BackColor = Color.RoyalBlue;
                #endregion

                if(rdoEmp.Checked ==true)
                {
                    dtpLStartDate.Value = DateTime.Today.AddDays(-30);
                    dtpLEndDate.Value = DateTime.Today.AddDays(30);
                    btnShowLeaveStatus.PerformClick();
                }
            }
            if (tabLv.SelectedIndex == 2)
            {
                #region Active
                pnl3.BackColor = Color.Crimson;
                pnl4.BackColor = Color.Crimson;
                uPnl3.BackColor = Color.Crimson;
                dPnl9.BackColor = Color.Crimson;
                #endregion

                #region InActive

                pnl1.BackColor = Color.RoyalBlue;
                pnl2.BackColor = Color.RoyalBlue;

                uPnl1.BackColor = Color.RoyalBlue;
                uPnl2.BackColor = Color.RoyalBlue;

                dPnl1.BackColor = Color.RoyalBlue;
                dPnl2.BackColor = Color.RoyalBlue;
                dPnl3.BackColor = Color.RoyalBlue;
                dPnl4.BackColor = Color.RoyalBlue;
                dPnl5.BackColor = Color.RoyalBlue;
                dPnl6.BackColor = Color.RoyalBlue;
                dPnl7.BackColor = Color.RoyalBlue;
                dPnl8.BackColor = Color.RoyalBlue;
                #endregion
            }
        }

        private void rdoEmp_Click(object sender, EventArgs e)
        {
            if (rdoEmp.Checked == true)
            {
                cboUnit.Enabled = false;
                string EmpID = Utility.UserId;
                txtEmpID.Text = EmpID;
                lbSubName.Visible = false;
                lbSubName.Text = string.Empty;
                lbSubNm.Visible = false;
                txtSearchEmp.Text = string.Empty;
                dgvEmpList.Rows.Clear();
                dgvLeaveStatus.Rows.Clear();

                txtRptSubID.Text = string.Empty;
                txtRptSubTitle.Text = string.Empty;

                dtpLStartDate.Value = DateTime.Today.AddDays(-30);
                dtpLEndDate.Value = DateTime.Today.AddDays(30);
                btnShowLeaveStatus.PerformClick();

                LoadEmpInfo();
            }
        }

        private void rdoSub_Click(object sender, EventArgs e)
        {
            if (rdoSub.Checked == true)
            {
                grpSubInfo.Enabled = true;
                string EmpID = Utility.UserId;
                txtEmpID.Text = string.Empty;
                txtEmpName.Text = string.Empty;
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

                txtRespEmpID.Text = string.Empty;
                txtRespEmpName.Text = string.Empty;
                txtRespEmpDept.Text = string.Empty;
                txtRespEmpUnit.Text = string.Empty;
                txtRespEmpDOJ.Text = string.Empty;
                txtRemarks.Text = string.Empty;

                cboLeaveType.SelectedIndex = 0;
                dtpLVStart.Value = DateTime.Today;
                dtpLVEnd.Value = DateTime.Today;
                txtTotalDays.Text = string.Empty;
                txtContactAddress.Text = string.Empty;
                txtContactNumber.Text = string.Empty;
                txtLVReason.Text = string.Empty;

                lblCas.Text = "0";
                lblMed.Text = "0";
                lblEar.Text = "0";
                lblMat.Text = "0";
                lblPat.Text = "0";
                lblCME.Text = "0";
                lblCons.Text = "0";
                lblLWP.Text = "0";

                lblCasEnj.Text = "0";
                lblMedEnj.Text = "0";
                lblEarEnj.Text = "0";
                lblMatEnj.Text = "0";
                lblPatEnj.Text = "0";
                lblCMEEnj.Text = "0";
                lblConsEnj.Text = "0";
                lblLWPEnj.Text = "0";

                lblCasRem.Text = "0";
                lblMedRem.Text = "0";
                lblEarRem.Text = "0";
                lblMatRem.Text = "0";
                lblPatRem.Text = "0";
                lblCMERem.Text = "0";
                lblConsRem.Text = "0";
                lblLWPRem.Text = "0";

                if (empType == "3" || empType == "2")
                {
                    cboUnit.Enabled = true;
                    LoadUnits(EmpID, empType);
                }
            }
        }

        private void dgvLeaveStatus_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (rdoEmp.Checked == true)
            {
                if (dgvLeaveStatus.Rows.Count > 0)
                {
                    if (e.ColumnIndex == 13 && e.RowIndex != -1)
                    {
                      if (dgvLeaveStatus.CurrentRow.Cells[9].Value.ToString() == "No"
                          && dgvLeaveStatus.CurrentRow.Cells[6].Value.ToString() == "Pending"
                          && dgvLeaveStatus.CurrentRow.Cells[7].Value.ToString() == "Pending"
                          && dgvLeaveStatus.CurrentRow.Cells[8].Value.ToString() == "Pending")
                        {
                            DialogResult dr = MessageBox.Show("Do you want to delete this Application ??", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
                            if (dr == DialogResult.Yes)
                            {
                                string Serial = dgvLeaveStatus.CurrentRow.Cells[12].Value.ToString();
                                string Emp_ID = txtEmpID.Text;

                                EmployeeJobInformation Proc = this.PopulateAprovalData(Serial, Emp_ID);
                                short j = hmsSC.UpdateLvNAttnApplication(Proc);
                                if (j > 0)
                                {
                                    MessageBox.Show("Application cancel successful", Utility.MessageSuccessCaption, MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    btnShowLeaveStatus.PerformClick();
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
            info.UpdateType = "L";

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
