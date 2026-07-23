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
using AH.Shared.UI;
using AH.ModuleController.IPDSR;



namespace AH.ModuleController.UI.IPD.Forms
{
    public partial class frmAdmittedPatientInfo : AH.Shared.UI.frmSmartFormStandard
    {
        IPDSR.IPDWSClient ipdSc = new IPDSR.IPDWSClient();

        List<InPatient> patLists = new List<InPatient>();
        List<string> list;
        public delegate void AddAllClick(List<InPatient> patLists, object sender, EventArgs e);
        public AddAllClick onAddAllButtonClicked;

       
        PatientAdmissionUtility obj = new PatientAdmissionUtility();
        int DayCare = 0; int Inpatient = 0;
        public frmAdmittedPatientInfo()
        {            
            InitializeComponent();
        }
        private void GridFormat()
        {
            dgvPatList.Columns.Add(FormatGrid("SL.", "SL.",25, true, "Microsoft Sans Serif", 8, DataGridViewContentAlignment.MiddleLeft));
            dgvPatList.Columns.Add(FormatGrid("AdmissionID", "Adm ID", 80, true, "Microsoft Sans Serif", 8, DataGridViewContentAlignment.MiddleLeft));
            dgvPatList.Columns.Add(FormatGrid("HCN", "HCN", 80, true, "Microsoft Sans Serif", 8, DataGridViewContentAlignment.MiddleLeft));
            dgvPatList.Columns.Add(FormatGrid("BedNo", "Bed No", 80, true, "Microsoft Sans Serif", 8, DataGridViewContentAlignment.MiddleLeft));
            dgvPatList.Columns.Add(FormatGrid("Name", "Name", 200, true, "Microsoft Sans Serif", 8, DataGridViewContentAlignment.MiddleLeft));
            dgvPatList.Columns.Add(FormatGrid("Age/Sex", "Age/Sex", 200, true, "Microsoft Sans Serif", 8, DataGridViewContentAlignment.MiddleLeft));          
            dgvPatList.Columns.Add(FormatGrid("AdmissionDate/Time", "Admission Date/Time", 130, true, "Microsoft Sans Serif", 8, DataGridViewContentAlignment.MiddleLeft));
            dgvPatList.Columns.Add(FormatGrid("Department", "Department", 80, true, "Microsoft Sans Serif", 8, DataGridViewContentAlignment.MiddleLeft));
            dgvPatList.Columns.Add(FormatGrid("UnitName", "Unit", 150, true, "Microsoft Sans Serif", 8, DataGridViewContentAlignment.MiddleLeft));
            dgvPatList.Columns.Add(FormatGrid("Doctor", "Doctor", 210, true, "Microsoft Sans Serif", 8, DataGridViewContentAlignment.MiddleLeft));
            dgvPatList.Columns.Add(FormatGrid("Floor", "Floor", 40, true, "Microsoft Sans Serif", 8, DataGridViewContentAlignment.MiddleCenter));
            dgvPatList.Columns.Add(FormatGrid("TypeId", "TypeId", 0, false, "Microsoft Sans Serif", 8, DataGridViewContentAlignment.MiddleLeft));
            dgvPatList.Columns.Add(FormatGrid("BedTypeTitle", "Bed Type", 90, true, "Microsoft Sans Serif", 8, DataGridViewContentAlignment.MiddleLeft));
            dgvPatList.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.TopCenter;
        }

        
        private DataGridViewTextBoxColumn FormatGrid(string pname, string htext, int cwidth, Boolean true_false, string font, int fontsize, DataGridViewContentAlignment Algin)
        {
            DataGridViewTextBoxColumn Deptcolumn = new DataGridViewTextBoxColumn();
            Deptcolumn.DataPropertyName = pname;
            Deptcolumn.HeaderText = htext;
            Deptcolumn.DefaultCellStyle.ForeColor = Color.Black;
            Deptcolumn.DefaultCellStyle.BackColor = Color.White;
            Deptcolumn.Visible = true_false;
            Deptcolumn.DefaultCellStyle.Alignment = Algin;
            Deptcolumn.Width = cwidth;
            Deptcolumn.ReadOnly = true;
            Deptcolumn.DefaultCellStyle.Font = new Font(font, fontsize, FontStyle.Regular);
            DataGridViewCellStyle style =
            dgvPatList.ColumnHeadersDefaultCellStyle;
            style.BackColor = Color.LightGreen;
            style.ForeColor = Color.Black;
            style.Font = new Font(dgvPatList.Font, FontStyle.Bold);
            Deptcolumn.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            //Deptcolumn.Selected = false;

            return Deptcolumn;
        }
        private void frmAdmittedPatientInfo_Load(object sender, EventArgs e)
        {
            GridFormat();
            rdoCensus.Checked = true;
            //groupBox2.Enabled = false;
            dgvPatList.Rows[0].Selected = false;
            obj.ComboDepartment(cboPatDept);
            cboFloorNo.DisplayMember = "Floor";
            cboFloorNo.DataSource = Utility.GetNumbers(4,11);
            cboFloorNo.Enabled = false;
            cboPatDept.Enabled = false;
            cboUnit.Enabled = false;
            cboDoctorName.Enabled = false;
        }

        private void rdoCensus_CheckedChanged(object sender, EventArgs e)
        {
            if(rdoCensus.Checked==true)
            {            
                patLists.Clear();
                patLists = ipdSc.GetAdmittedAllPatList("0").ToList();
                lblText.Text = "Total Admitted Patient :" +""+ patLists.Count.ToString();
               
                dgvPatList.Rows.Clear();
                if (patLists.Count > 0)
                {
                    for (int rcont = 0; rcont < patLists.Count; rcont++)
                    {
                        dgvPatList.Rows.Add();
                        dgvPatList[0, rcont].Value = rcont + 1;
                        dgvPatList[1, rcont].Value = patLists[rcont].RegistrationNo;
                        dgvPatList[2, rcont].Value = patLists[rcont].HCN;
                        dgvPatList[3, rcont].Value = patLists[rcont].prms.BedTitle;
                        dgvPatList[4, rcont].Value = patLists[rcont].Name;
                        dgvPatList[5, rcont].Value = patLists[rcont].AgeFull + "/" + patLists[rcont].Sex;
                        dgvPatList[6, rcont].Value = patLists[rcont].AdmissionDate.ToString();
                        dgvPatList[7, rcont].Value = patLists[rcont].Department.DepartmentTitle.ToString();
                        dgvPatList[8, rcont].Value = patLists[rcont].DepartmentUnit.UnitTitle.ToString();
                        dgvPatList[9, rcont].Value = patLists[rcont].Department.DepartmentUnitHead;
                        dgvPatList[10, rcont].Value = patLists[rcont].prms.Floor.ToString();
                        dgvPatList[11, rcont].Value = patLists[rcont].prms.BedTypeID.ToString();
                        dgvPatList[12, rcont].Value = patLists[rcont].prms.BedTypeTitle.ToString();
                    }
                    ColourGrid();
                }
                countAdmittedPatientType();
                lblInpatient.Text = "Total Inpatient :" + "" + Inpatient.ToString();
                txtDayCare.Text = "Total DayCare Patient :" + "" + DayCare.ToString(); 
                //rdoAdmissionDate.Checked = false;
                //rdoDischargeDate.Checked = false;
                //rdoTransferDate.Checked = false;
            }
            
           
        }

        private void rdoATD_CheckedChanged(object sender, EventArgs e)
        {
            //if (rdoATD.Checked == true)
            //{
            //    groupBox2.Enabled = true;
            //    dgvPatList.Rows.Clear();
            //    lblText.Text = "";
            //}
        }

        private void rdoAdmissionDate_CheckedChanged(object sender, EventArgs e)
        {
            if(rdoAdmissionDate.Checked==true)
            {                         
                patLists.Clear();
                patLists = ipdSc.GetAdmDateWisePatList(dtpFromDate.Value, dtpToDate.Value).ToList();
                lblText.Text = "Total Admission Between  " + dtpFromDate.Value.ToString("dd/MM/yyyy") + " and " + dtpToDate.Value.ToString("dd/MM/yyyy") + " : " + "" + patLists.Count.ToString();
                dgvPatList.Rows.Clear();
                if (patLists.Count > 0)
                {
                    for (int rcont = 0; rcont < patLists.Count; rcont++)
                    {
                        dgvPatList.Rows.Add();
                        dgvPatList[0, rcont].Value = rcont + 1;
                        dgvPatList[1, rcont].Value = patLists[rcont].RegistrationNo;
                        dgvPatList[2, rcont].Value = patLists[rcont].HCN;
                        dgvPatList[3, rcont].Value = patLists[rcont].prms.BedTitle;
                        dgvPatList[4, rcont].Value = patLists[rcont].Name;
                        dgvPatList[5, rcont].Value = patLists[rcont].AgeFull + "/" + patLists[rcont].Sex;
                        dgvPatList[6, rcont].Value = patLists[rcont].AdmissionDate.ToString();
                        dgvPatList[7, rcont].Value = patLists[rcont].Department.DepartmentTitle.ToString();
                        dgvPatList[8, rcont].Value = patLists[rcont].DepartmentUnit.UnitTitle.ToString();
                        dgvPatList[9, rcont].Value = patLists[rcont].Department.DepartmentUnitHead;
                        dgvPatList[10, rcont].Value = patLists[rcont].prms.Floor.ToString();
                        dgvPatList[11, rcont].Value = patLists[rcont].prms.BedTypeID.ToString();
                        dgvPatList[12, rcont].Value = patLists[rcont].prms.BedTypeTitle.ToString();
                    }
                  
                    ColourGrid();
                }
            }
            countAdmittedPatientType();
            lblInpatient.Text = "Total Inpatient :" + "" + Inpatient.ToString();
            txtDayCare.Text = "Total DayCare Patient :" + "" + DayCare.ToString();
        }

        private void rdoTransferDate_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoTransferDate.Checked == true)
            {                         
                patLists.Clear();
                patLists = ipdSc.GetBedTransferDateWisePatList(dtpFromDate.Value, dtpToDate.Value,"0").ToList();
                lblText.Text = "Total Bed Transfer Between  " + dtpFromDate.Value.ToString("dd/MM/yyyy") + " and " + dtpToDate.Value.ToString("dd/MM/yyyy") + " : " + "" + patLists.Count.ToString();
                dgvPatList.Rows.Clear();
                if (patLists.Count > 0)
                {
                    for (int rcont = 0; rcont < patLists.Count; rcont++)
                    {
                        dgvPatList.Rows.Add();
                        dgvPatList[0, rcont].Value = rcont + 1;
                        dgvPatList[1, rcont].Value = patLists[rcont].RegistrationNo;
                        dgvPatList[2, rcont].Value = patLists[rcont].HCN;
                        dgvPatList[3, rcont].Value = patLists[rcont].prms.BedTitle;
                        dgvPatList[4, rcont].Value = patLists[rcont].Name;
                        dgvPatList[5, rcont].Value = patLists[rcont].AgeFull + "/" + patLists[rcont].Sex;
                        dgvPatList[6, rcont].Value = patLists[rcont].AdmissionDate.ToString();
                        dgvPatList[7, rcont].Value = patLists[rcont].Department.DepartmentTitle.ToString();
                        dgvPatList[8, rcont].Value = patLists[rcont].DepartmentUnit.UnitTitle.ToString();
                        dgvPatList[9, rcont].Value = patLists[rcont].Department.DepartmentUnitHead;
                        dgvPatList[10, rcont].Value = patLists[rcont].prms.Floor.ToString();
                        dgvPatList[11, rcont].Value = patLists[rcont].prms.BedTypeID.ToString();
                        dgvPatList[12, rcont].Value = patLists[rcont].prms.BedTypeTitle.ToString();
                    }
                  
                    ColourGrid();
                }
                
            }
            countAdmittedPatientType();
            lblInpatient.Text = "Total Inpatient :" + "" + Inpatient.ToString();
            txtDayCare.Text = "Total DayCare Patient :" + "" + DayCare.ToString(); 
        }

        private void rdoDischargeDate_CheckedChanged(object sender, EventArgs e)
        {

                        //if (rdoDischargeDate.Checked == true)
            //{                          
            //    patLists.Clear();
            //    patLists = ipdSc.GetDischargeDateWisePatList(dtpFromDate.Value, dtpToDate.Value).ToList();
            //    lblText.Text = "Total Discharge Between" + dtpFromDate.Value.ToString("dd/MM/yyyy") + " and " + dtpToDate.Value.ToString("dd/MM/yyyy") + " : " + "" + patLists.Count.ToString();
            //    dgvPatList.Rows.Clear();
            //    if (patLists.Count > 0)
            //    {
            //        for (int rcont = 0; rcont < patLists.Count; rcont++)
            //        {
            //            dgvPatList.Rows.Add();
            //            dgvPatList[0, rcont].Value = rcont + 1;
            //            dgvPatList[1, rcont].Value = patLists[rcont].RegistrationNo;
            //            dgvPatList[2, rcont].Value = patLists[rcont].HCN;
            //            dgvPatList[3, rcont].Value = patLists[rcont].Bed.BedTitle;
            //            dgvPatList[4, rcont].Value = patLists[rcont].Name;
            //            dgvPatList[5, rcont].Value = patLists[rcont].AgeFull + "/" + patLists[rcont].Sex;
            //            dgvPatList[6, rcont].Value = patLists[rcont].AdmissionDate.ToString();
            //            dgvPatList[7, rcont].Value = patLists[rcont].Department.DepartmentTitle.ToString();
            //            dgvPatList[8, rcont].Value = patLists[rcont].DepartmentUnit.UnitTitle.ToString();
            //            dgvPatList[9, rcont].Value = patLists[rcont].Department.DepartmentUnitHead;
            //            dgvPatList[10, rcont].Value = patLists[rcont].Room.Floor.ToString();
            //            dgvPatList[11, rcont].Value = patLists[rcont].DischargeDate.ToString();
            //            // dgvPatList[9, rcont].Value = patLists[rcont].NurseStation.NurseStationTitle;
            //        }
            //        ColourGrid();
            //    }}
        }
        private void SearchPatientList()
        {
            if (txtSearchItem.Text.Length == 11)
            {
                patLists = ipdSc.GetAdmittedAllPatList("0").ToList();
                IEnumerable<InPatient> query = patLists;

                if (txtSearchItem.Text.Length == 11)
                {
                    query = (from inPats in patLists
                             where 
                             inPats.HCN == txtSearchItem.Text.ToUpper() || inPats.RegistrationNo == txtSearchItem.Text.ToUpper()                             
                             select inPats);
                }

                dgvPatList.Rows.Clear();
                foreach (InPatient inPat in query)
                {
                    dgvPatList.Rows.Add();
                    dgvPatList[1, 0].Value = inPat.RegistrationNo;
                    dgvPatList[2, 0].Value = inPat.HCN;
                    dgvPatList[3, 0].Value = inPat.prms.BedTitle;
                    dgvPatList[4, 0].Value = inPat.Name;
                    dgvPatList[5, 0].Value = inPat.AgeFull + "/" + inPat.Sex;
                    dgvPatList[6, 0].Value = inPat.AdmissionDate.ToString();
                    dgvPatList[7, 0].Value = inPat.Department.DepartmentTitle;  
                    dgvPatList[8, 0].Value = inPat.DepartmentUnit.UnitTitle;  
                    dgvPatList[9, 0].Value = inPat.Department.DepartmentUnitHead;
                    dgvPatList[10,0].Value = inPat.prms.Floor;
                    dgvPatList[11,0].Value = inPat.prms.BedTypeID.ToString();
                    dgvPatList[12,0].Value = inPat.prms.BedTypeTitle.ToString();
                   
                }
            }
           
        }
        private void SearchPatientListByName()
        {        
            IEnumerable<InPatient> query = patLists;    
            query = (from inPats in patLists
                     where (inPats.Name.ToUpper().StartsWith(txtName.Text.ToUpper()))
                     select inPats);        
            dgvPatList.Rows.Clear();
            foreach (InPatient inPat in query)
            {
                dgvPatList.Rows.Add();
                dgvPatList[1, 0].Value = inPat.RegistrationNo;
                dgvPatList[2, 0].Value = inPat.HCN;
                dgvPatList[3, 0].Value = inPat.prms.BedTitle;
                dgvPatList[4, 0].Value = inPat.Name;
                dgvPatList[5, 0].Value = inPat.AgeFull + "/" + inPat.Sex;
                dgvPatList[6, 0].Value = inPat.AdmissionDate.ToString();
                dgvPatList[7, 0].Value = inPat.Department.DepartmentTitle;
                dgvPatList[8, 0].Value = inPat.DepartmentUnit.UnitTitle;
                dgvPatList[9, 0].Value = inPat.Department.DepartmentUnitHead;
                dgvPatList[10,0].Value = inPat.prms.Floor;
                dgvPatList[11,0].Value = inPat.prms.BedTypeID.ToString();
                dgvPatList[12, 0].Value = inPat.prms.BedTypeTitle.ToString();

            }
          
        }
        private void txtSearchItem_Leave(object sender, EventArgs e)
        {
            //if (txtSearchItem.Text.Length == 11)
            //{
            //    SearchPatientList();
            //}
        }
        private void ColourGrid()
        {
            for (int i = 0; i < dgvPatList.Rows.Count; i++)
            {
                if (i % 2 != 0)
                    dgvPatList.Rows[i].DefaultCellStyle.BackColor = Color.FloralWhite;
            }
        }
        private void NewAdmission()
        {
            for (int i = 0; i < patLists.Count; i++)
            {         
                dgvPatList.Rows[i].DefaultCellStyle.BackColor = Color.LightSalmon;
                //if (patLists[i].AdmissionDate.ToString("dd/MM/yyyy") == DateTime.Today.ToString("dd/MM/yyyy"))
                //{
                //    dgvPatList.Rows[i].DefaultCellStyle.BackColor = Color.LimeGreen;
                //}
                //if (dgvPatList.Rows[i].Cells[6].Value != "")
                //{
                //    dgvPatList.Rows[i].Cells[6].Style.ForeColor = Color.Maroon;
                //}
            }
        }
        private void txtSearchItem_TextChanged(object sender, EventArgs e)
        {
            if (txtSearchItem.Text.Length == 11)
            {
                SearchPatientList();
                //lblText.Text = "Search Item  " + dtpFromDate.Value.ToString("dd/MM/yyyy") + " and " + dtpToDate.Value.ToString("dd/MM/yyyy") + " : " + "" + "1";
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            if(txtSearchItem.Text=="")
            {
                if (rdoCensus.Checked == true)
                {
                    this.rdoCensus_CheckedChanged(sender, e);
                }
                if (rdoAdmissionDate.Checked == true)
                {
                    this.rdoAdmissionDate_CheckedChanged(sender, e);
                }
                if (rdoTransferDate.Checked == true)
                {
                    this.rdoTransferDate_CheckedChanged(sender, e);
                }
                if (rdoDischargeDate.Checked == true)
                {
                    this.rdoDischargeDate_CheckedChanged(sender, e);
                }
                if (rdoSearchByDepartment.Checked == true)
                {
                    this.rdoSearchByDepartment_CheckedChanged(sender, e);
                }
                if (cboDoctorWise.Checked == true)
                {
                    this.cboDoctorWise_CheckedChanged(sender, e);
                }
                if (rdoFloorWise.Checked == true)
                {
                    this.rdoFloorWise_CheckedChanged(sender, e);
                }
                //if (rdoCurrentPat.Checked== true)
                //{
                //    this.rdoCurrentPat_CheckedChanged(sender, e);
                //}
            }
            else
            {
                SearchPatientList();
            }
          
        }

        private void cboPatDept_SelectedIndexChanged(object sender, EventArgs e)
        {
            cboUnit.DisplayMember = "Value";
            cboUnit.ValueMember = "Key";
            cboUnit.DataSource = new BindingSource(Utility.VerifyDic(ipdSc.GetDeptUnitDic("03", cboPatDept.SelectedValue.ToString())), null);

        }

        private void cboUnit_SelectedIndexChanged(object sender, EventArgs e)
        {
            cboDoctorName.ValueMember = "Key";
            cboDoctorName.DisplayMember = "Value";
            cboDoctorName.DataSource = new BindingSource(ipdSc.GetIPDDoctorsDict(cboPatDept.SelectedValue.ToString(), cboUnit.SelectedValue.ToString()), null);
           
        }

        private void pnlTop_Paint(object sender, PaintEventArgs e)
        {

        }

        private void rdoSearchByDepartment_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoSearchByDepartment.Checked == true)
            {
                cboDoctorName.Enabled = false;
                cboPatDept.Enabled = true;
                cboUnit.Enabled = true;
                patLists.Clear();
                patLists = ipdSc.GetDepWisePatList(dtpFromDate.Value, dtpToDate.Value,cboPatDept.SelectedValue.ToString(),cboUnit.SelectedValue.ToString(),"0").ToList();
                lblText.Text = "Total Patient In "+cboUnit.Text.ToString()+ ":" + patLists.Count.ToString();
                dgvPatList.Rows.Clear();
                if (patLists.Count > 0)
                {
                    for (int rcont = 0; rcont < patLists.Count; rcont++)
                    {
                        dgvPatList.Rows.Add();
                        dgvPatList[0, rcont].Value = rcont + 1;
                        dgvPatList[1, rcont].Value = patLists[rcont].RegistrationNo;
                        dgvPatList[2, rcont].Value = patLists[rcont].HCN;
                        dgvPatList[3, rcont].Value = patLists[rcont].prms.BedTitle;
                        dgvPatList[4, rcont].Value = patLists[rcont].Name;
                        dgvPatList[5, rcont].Value = patLists[rcont].AgeFull + "/" + patLists[rcont].Sex;
                        dgvPatList[6, rcont].Value = patLists[rcont].AdmissionDate.ToString();
                        dgvPatList[7, rcont].Value = patLists[rcont].Department.DepartmentTitle.ToString();
                        dgvPatList[8, rcont].Value = patLists[rcont].DepartmentUnit.UnitTitle.ToString();
                        dgvPatList[9, rcont].Value = patLists[rcont].Department.DepartmentUnitHead;
                        dgvPatList[10, rcont].Value = patLists[rcont].prms.Floor.ToString();
                        dgvPatList[11, rcont].Value = patLists[rcont].prms.BedTypeID.ToString();
                        dgvPatList[12, rcont].Value = patLists[rcont].prms.BedTypeTitle.ToString();
                    }
                  
                    ColourGrid();
                }
            }
            countAdmittedPatientType();
            lblInpatient.Text = "Total Inpatient :" + "" + Inpatient.ToString();
            txtDayCare.Text = "Total DayCare Patient :" + "" + DayCare.ToString(); 
        }

        private void cboFloorNo_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void rdoFloorWise_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoFloorWise.Checked == true)
            {
                cboFloorNo.Enabled = true;
                cboPatDept.Enabled = false;
                cboUnit.Enabled = false;
                cboDoctorName.Enabled = false;
                patLists.Clear();
                patLists = ipdSc.GetFloorPatList(dtpFromDate.Value, dtpToDate.Value, cboFloorNo.SelectedValue.ToString(),"0").ToList();
                lblText.Text = "Total Patient In Floor" +" " +cboFloorNo.Text.ToString() + "is"+ " : " + "" + patLists.Count.ToString();
                dgvPatList.Rows.Clear();
                if (patLists.Count > 0)
                {
                    for (int rcont = 0; rcont < patLists.Count; rcont++)
                    {
                        dgvPatList.Rows.Add();
                        dgvPatList[0, rcont].Value = rcont + 1;
                        dgvPatList[1, rcont].Value = patLists[rcont].RegistrationNo;
                        dgvPatList[2, rcont].Value = patLists[rcont].HCN;
                        dgvPatList[3, rcont].Value = patLists[rcont].prms.BedTitle;
                        dgvPatList[4, rcont].Value = patLists[rcont].Name;
                        dgvPatList[5, rcont].Value = patLists[rcont].AgeFull + "/" + patLists[rcont].Sex;
                        dgvPatList[6, rcont].Value = patLists[rcont].AdmissionDate.ToString();
                        dgvPatList[7, rcont].Value = patLists[rcont].Department.DepartmentTitle.ToString();
                        dgvPatList[8, rcont].Value = patLists[rcont].DepartmentUnit.UnitTitle.ToString();
                        dgvPatList[9, rcont].Value = patLists[rcont].Department.DepartmentUnitHead;
                        dgvPatList[10, rcont].Value = patLists[rcont].prms.Floor.ToString();
                        dgvPatList[11, rcont].Value = patLists[rcont].prms.BedTypeID.ToString();
                        dgvPatList[12, rcont].Value = patLists[rcont].prms.BedTypeTitle.ToString();
                    }
                    
                    ColourGrid();
                }
            }
            countAdmittedPatientType();
            lblInpatient.Text = "Total Inpatient :" + "" + Inpatient.ToString();
            txtDayCare.Text = "Total DayCare Patient :" + "" + DayCare.ToString(); 
        }

        private void cboDoctorWise_CheckedChanged(object sender, EventArgs e)
        {
            if (cboDoctorWise.Checked == true)
            {
                cboPatDept.Enabled = true;
                cboUnit.Enabled = true;
                cboDoctorName.Enabled = true;
                patLists.Clear();
                patLists = ipdSc.GetDoctorWisePatList(dtpFromDate.Value, dtpToDate.Value, cboDoctorName.SelectedValue.ToString(),"0").ToList();
                lblText.Text = "Total Patient Of " +cboDoctorName.Text.ToString() + ":"+ "" + patLists.Count.ToString();
                dgvPatList.Rows.Clear();
                if (patLists.Count > 0)
                {
                    for (int rcont = 0; rcont < patLists.Count; rcont++)
                    {
                        dgvPatList.Rows.Add();
                        dgvPatList[0, rcont].Value = rcont + 1;
                        dgvPatList[1, rcont].Value = patLists[rcont].RegistrationNo;
                        dgvPatList[2, rcont].Value = patLists[rcont].HCN;
                        dgvPatList[3, rcont].Value = patLists[rcont].prms.BedTitle;
                        dgvPatList[4, rcont].Value = patLists[rcont].Name;
                        dgvPatList[5, rcont].Value = patLists[rcont].AgeFull + "/" + patLists[rcont].Sex;
                        dgvPatList[6, rcont].Value = patLists[rcont].AdmissionDate.ToString();
                        dgvPatList[7, rcont].Value = patLists[rcont].Department.DepartmentTitle.ToString();
                        dgvPatList[8, rcont].Value = patLists[rcont].DepartmentUnit.UnitTitle.ToString();
                        dgvPatList[9, rcont].Value = patLists[rcont].Department.DepartmentUnitHead;
                        dgvPatList[10, rcont].Value = patLists[rcont].prms.Floor.ToString();
                        dgvPatList[11, rcont].Value = patLists[rcont].prms.BedTypeID.ToString();
                        dgvPatList[12, rcont].Value = patLists[rcont].prms.BedTypeTitle.ToString();
                    }
                   
                    ColourGrid();
                }
            }
            countAdmittedPatientType();
            lblInpatient.Text = "Total Inpatient :" + "" + Inpatient.ToString();
            txtDayCare.Text = "Total DayCare Patient :" + "" + DayCare.ToString(); 
        }

    
        private void rdoCurrentPat_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoCurrentPat.Checked == true)
            {
                patLists.Clear();
                patLists = ipdSc.GetCurrentPatList(dtpFromDate.Value, dtpToDate.Value).ToList();
                lblText.Text = "Total Admission Between  " + dtpFromDate.Value.ToString("dd/MM/yyyy") + " and " + dtpToDate.Value.ToString("dd/MM/yyyy") + " : " + "" + patLists.Count.ToString();
                dgvPatList.Rows.Clear();
                if (patLists.Count > 0)
                {
                    for (int rcont = 0; rcont < patLists.Count; rcont++)
                    {
                        dgvPatList.Rows.Add();
                        dgvPatList[0, rcont].Value = rcont + 1;
                        dgvPatList[1, rcont].Value = patLists[rcont].RegistrationNo;
                        dgvPatList[2, rcont].Value = patLists[rcont].HCN;
                        dgvPatList[3, rcont].Value = patLists[rcont].prms.BedTitle;
                        dgvPatList[4, rcont].Value = patLists[rcont].Name;
                        dgvPatList[5, rcont].Value = patLists[rcont].AgeFull + "/" + patLists[rcont].Sex;
                        dgvPatList[6, rcont].Value = patLists[rcont].AdmissionDate.ToString();
                        dgvPatList[7, rcont].Value = patLists[rcont].Department.DepartmentTitle.ToString();
                        dgvPatList[8, rcont].Value = patLists[rcont].DepartmentUnit.UnitTitle.ToString();
                        dgvPatList[9, rcont].Value = patLists[rcont].Department.DepartmentUnitHead;
                        dgvPatList[10, rcont].Value = patLists[rcont].prms.Floor.ToString();
                        dgvPatList[11, rcont].Value = patLists[rcont].prms.BedTypeID.ToString();
                        dgvPatList[12, rcont].Value = patLists[rcont].prms.BedTypeTitle.ToString();
                    }
                   
                    ColourGrid();
                }
            }
            countAdmittedPatientType();
            lblInpatient.Text = "Total Inpatient :" + "" + Inpatient.ToString();
            txtDayCare.Text = "Total DayCare Patient :" + "" + DayCare.ToString(); 
        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {
            //if (txtName.Text != "")
            //{
            //    rdoCensus.Checked = false;
            //    SearchPatientListByName();
            //}
            //else
            //{
            //    rdoCensus.Checked = true;
            //}
        }

        private void txtName_KeyUp(object sender, KeyEventArgs e)
        {
            if (txtName.Text != "")
            {
               // rdoCensus.Checked = false;
                SearchPatientListByName();
            }
            else
            {
                btnRefresh.PerformClick();
            }
        }
      
        private void countAdmittedPatientType()
        {
            DayCare = 0; Inpatient = 0;
            for(int i=0;i<dgvPatList.Rows.Count;i++)
            {
                if(dgvPatList.Rows[i].Cells[11].Value.ToString()=="14")
                {
                    DayCare++;
                }
                else
                {
                    Inpatient++;
                }
            }
        }

        private void dgvPatList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
          
        }
        private List<InPatient> GetSelectedItem()
        {
            List<InPatient> patLists = new List<InPatient>();

            InPatient itm = new InPatient();
            itm.RegistrationNo = dgvPatList.CurrentRow.Cells[1].Value.ToString();

            patLists.Add(itm);
            //}
            return patLists;
        }
        private void dgvPatList_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (onAddAllButtonClicked != null)
                onAddAllButtonClicked(GetSelectedItem(), sender, e);

            this.Dispose();
        }
    }
}
