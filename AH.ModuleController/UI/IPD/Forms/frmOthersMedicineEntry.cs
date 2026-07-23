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
using AH.ModuleController.UI.IPD.Reports.Viewer;
using AH.ModuleController.UI.ACMS.Forms;
using System.Globalization;
using AH.ModuleController.UI.FNB.Forms;


namespace AH.ModuleController.UI.IPD.Forms
{
    public partial class frmOthersMedicineEntry : AH.Shared.UI.frmSmartFormStandard
    {
        IPDSR.IPDWSClient ipdSc = new IPDSR.IPDWSClient();
        private string bedID;
        private string hcn;
        private string photoPath;
        int VQty=0;
        public int checkqty = 0;

        List<InPatient> oPats = new List<InPatient>();
        string MasterCode = Utility.GetMasterChargeCode(Utility.ChargesCode.BedCharges);
        string revenueHeadGroupAdvance = Utility.GetMasterChargeCode(Utility.ChargesCode.AdvanceCharges);
        string revenueHead = Utility.GetHeadChargeCode(Utility.HeadChargeCode.Advance);
        string purposeID = Utility.GetPurposeCode(Utility.PurposeCode.AdvanceCollection);
        PatientAdmissionUtility obj = new PatientAdmissionUtility();
        string admission_id;
      
        public frmOthersMedicineEntry(string bedID)
        {
            this.bedID = bedID;
            InitializeComponent();
        }

        private void tbDetailsInfo_DrawItem(object sender, DrawItemEventArgs e)
        {
            Graphics g = e.Graphics;
            Brush _textBrush;

            // Get the item from the collection.
            TabPage _tabPage = tbDetailsInfo.TabPages[e.Index];

            // Get the real bounds for the tab rectangle.
            Rectangle _tabBounds = tbDetailsInfo.GetTabRect(e.Index);

            if (e.State == DrawItemState.Selected)
            {

                // Draw a different background color, and don't paint a focus rectangle.
                _textBrush = new SolidBrush(Color.Blue);
                g.FillRectangle(Brushes.Orange, e.Bounds);
            }
            else
            {
                _textBrush = new System.Drawing.SolidBrush(e.ForeColor);
                e.DrawBackground();
            }

            // Use our own font.
            Font _tabFont = new Font("Arial", (float)12.0, FontStyle.Bold, GraphicsUnit.Pixel);

            // Draw string. Center the text.
            StringFormat _stringFlags = new StringFormat();
            _stringFlags.Alignment = StringAlignment.Center;
            _stringFlags.LineAlignment = StringAlignment.Center;
            g.DrawString(_tabPage.Text, _tabFont, _textBrush, _tabBounds, new StringFormat(_stringFlags));
        }
     
        private OPDPayment PaymentObject(AH.Shared.MODEL.OPDPayment payment)
        {
            OPDPayment paymentObject = new OPDPayment();
            paymentObject.Advance = payment.Advance;
            paymentObject.Amount = payment.Amount;
            paymentObject.CompanyID = payment.CompanyID;
            paymentObject.ConsultantFee = payment.ConsultantFee;
            paymentObject.Department = payment.Department;
            paymentObject.DepartmentUnit = payment.DepartmentUnit;
            paymentObject.DeptAmount = payment.DeptAmount;
            paymentObject.Discount = payment.Discount;
            paymentObject.EntryBy = payment.EntryBy;
            paymentObject.EntryDate = payment.EntryDate;
            paymentObject.EntryName = payment.EntryName;
            paymentObject.HCN = payment.HCN;
            paymentObject.LocationID = payment.LocationID;
            paymentObject.MachineID = payment.MachineID;
            paymentObject.NetAmount = payment.NetAmount;
            paymentObject.PaymentDate = payment.PaymentDate;
            paymentObject.PaymentType = payment.PaymentType;
            paymentObject.PreviousDue = payment.PreviousDue;
            paymentObject.PurposeID = payment.PurposeID;
            paymentObject.PurposeTitle = payment.PurposeTitle;
            paymentObject.ReffDept = payment.ReffDept;
            paymentObject.ReffDeptAmount = payment.ReffDeptAmount;
            paymentObject.ReffDeptUnit = payment.ReffDeptUnit;
            paymentObject.RefferedFee = payment.RefferedFee;
            paymentObject.RegistrationNo = payment.RegistrationNo;
            paymentObject.Staff = payment.Staff;
            paymentObject.TransactionNo = payment.TransactionNo;
            paymentObject.VAT = payment.VAT;
            paymentObject.discountNote = payment.discountNote;
            paymentObject.PaymentString = payment.PaymentString;
            return paymentObject;
        }
        private DataGridViewTextBoxColumn FormatGrid(string pname, string htext, int cwidth, Boolean true_false, string font, int fontsize, DataGridViewContentAlignment Algin, bool visible, bool readOnly)
        {
            DataGridViewTextBoxColumn Deptcolumn = new DataGridViewTextBoxColumn();
            Deptcolumn.DataPropertyName = pname;
            Deptcolumn.HeaderText = htext;
            Deptcolumn.DefaultCellStyle.ForeColor = Color.Black;
            Deptcolumn.DefaultCellStyle.BackColor = Color.White;
            Deptcolumn.Visible = true_false;
            Deptcolumn.DefaultCellStyle.Alignment = Algin;
            Deptcolumn.Width = cwidth;
            Deptcolumn.ReadOnly = readOnly;
            Deptcolumn.Selected = false;
            Deptcolumn.DefaultCellStyle.Font = new Font(font, fontsize, FontStyle.Regular);

            DataGridViewCellStyle style = dgvPatMessage.ColumnHeadersDefaultCellStyle;
            style.BackColor = Color.LightGreen;
            style.ForeColor = Color.Navy;

            return Deptcolumn;
        }

        private void FormatPatientDrugsList()
        {
            lstDrugs.CheckBoxes = false;
            lstDrugs.Columns.Add("Issu Date", 200, HorizontalAlignment.Center);
            lstDrugs.Columns.Add("Drug Name", 250, HorizontalAlignment.Left);
            lstDrugs.Columns.Add("Issu Qty", 200, HorizontalAlignment.Center);
            lstDrugs.Columns.Add("Amount", 150, HorizontalAlignment.Right);
        }
  
        private void frmAdmittedPatientDetails_Load(object sender, EventArgs e)
        {
           
                txtRegistrationID.Select();
          
                FormatGridAddress();
                FormatGridEmerg();
                FormatAuthorizedInfoList();
                obj.FormatListBedForBedInformation(lvBedHistory);
                obj.FormatListDept(lvDepartmentHist);  

                FormatPatientDrugsList();
            
                admission_id = txtRegistrationID.Text;          
                FormatPatOthersCharge(lstOthersBill);

                cboServiceHead.DisplayMember = "Value";
                cboServiceHead.ValueMember = "Key";
                cboServiceHead.DataSource = new BindingSource(Utility.VerifyDic(ipdSc.IPDRevenueHeadDict()), null);

                obj.ComboDepartment(cboDepartment);
                FormatOthersMedicineGrid();

            
              
        }

   
        private void LoadPatient(InPatient pat)
        {
            
            hcn = pat.HCN;
            txthcn.Text = pat.HCN;
            txtPatHcnNo.Text = pat.HCN;
            txtRegNo.Text = pat.RegistrationNo;
            txtPatRegNo.Text = pat.RegistrationNo;
            txtPatientName.Text = pat.Name;
            txtPatName.Text = pat.Name;

            txtStaffID.Text = pat.StaffID;
            txtDeptID.Text = pat.Department.DepartmentID;
            txtUnitID.Text = pat.DepartmentUnit.UnitId;

          
            AH.DUtility.Age age = Utility.CalculateAge(pat.DOB);
            txtAge.Text = Utility.GetAgeStr(Convert.ToInt16(age.Year), Convert.ToInt16(age.Month), Convert.ToInt16(age.Day), Convert.ToInt16(age.Hour));
            txtPatAge.Text = Utility.GetAgeStr(Convert.ToInt16(age.Year), Convert.ToInt16(age.Month), Convert.ToInt16(age.Day), Convert.ToInt16(age.Hour));

            txtSex.Text = pat.Sex;
            txtFatherName.Text = pat.FathersName;
            txtMotherName.Text = pat.MothersName;
            txtReligion.Text = pat.Religion;
            txtEmail.Text = pat.Email;
            txtContactNo.Text = pat.CellPhone;
            txtBloodGroup.Text = pat.BloodGroup;
            photoPath = pat.Photo;
            rdTxtAdvanceFloor.Text = pat.prms.Floor;   
            txtBedId.Text = pat.prms.BedNo;
            rdPreviousAmount.Text= ipdSc.GetTotalAmount(txtPatRegNo.Text).ToString();
            txtReffDocName.Text = pat.DoctorName;//.Department.DepartmentUnitHead; // pat.Doctor.Name;
         
            cancelUnit.Text = pat.DepartmentUnit.UnitTitle;
        
            txtCorporateID.Text = pat.CorporateID;
            txtAdmittedBy.Text = pat.EntryParameter.EntryBy;
            txtBedTypeID.Text = pat.prms.BedTypeID;
            txtFloorNo.Text = pat.prms.Floor.ToString();
            txtRoomID.Text = pat.prms.RoomID.ToString();
            txtDutyNurse.Text = pat.prms.NurseStationID.ToString();
         
        }
        private void FormatGridEmerg()
        {
            lstContactInfo.CheckBoxes = false;
            lstContactInfo.Columns.Add("Name", 150, HorizontalAlignment.Center);
            lstContactInfo.Columns.Add("Address", 250, HorizontalAlignment.Left);
            lstContactInfo.Columns.Add("Cell Phone", 150, HorizontalAlignment.Left);
            lstContactInfo.Columns.Add("Home Phone", 150, HorizontalAlignment.Left);
            lstContactInfo.Columns.Add("Relation With Patient", 150, HorizontalAlignment.Center);
        }
        private void FormatAuthorizedInfoList()
        {
            lstAuthorizedInfo.CheckBoxes = false;
            lstAuthorizedInfo.Columns.Add("Name", 200, HorizontalAlignment.Center);
            lstAuthorizedInfo.Columns.Add("Address",300, HorizontalAlignment.Left);
            lstAuthorizedInfo.Columns.Add("Cell Phone", 150, HorizontalAlignment.Left);
            lstAuthorizedInfo.Columns.Add("Relation With Patient", 150, HorizontalAlignment.Center);
        }
        private void LoadListViewEmergContact()
        {
            lstContactInfo.Items.Clear();

            InPatient inPat = ipdSc.GetPatientEmergencyContactDetails(hcn);
            ListViewItem itm = new ListViewItem(inPat.EmergencyContactPerson.ToString());
            itm.SubItems.Add(inPat.EmergencyAddress);
            itm.SubItems.Add(inPat.EmergencyCellPhone);
            itm.SubItems.Add(inPat.EmergencyHomePhone);
            itm.SubItems.Add(inPat.EmergencyPersonRelation);
            lstContactInfo.Items.Add(itm);
        }
        private void LoadAuthorizedInfoList()
        {
            lstAuthorizedInfo.Items.Clear();

            InPatient inPat = ipdSc.GetPatientAuthorizedContactDetails(txtRegistrationID.Text);
            ListViewItem itm = new ListViewItem(inPat.AuthorizePersonName.ToString());
            itm.SubItems.Add(inPat.AuthorizeAddress);
            itm.SubItems.Add(inPat.AuthorizeCellPhone);
            itm.SubItems.Add(inPat.RelationWithPatient);
            lstAuthorizedInfo.Items.Add(itm);
        }
        private void FormatGridAddress()
        {
            lstAdressInfo.CheckBoxes = false;
            lstAdressInfo.Columns.Add("Present Address", 150, HorizontalAlignment.Center);
            lstAdressInfo.Columns.Add("Present Post Code", 150, HorizontalAlignment.Left);
            lstAdressInfo.Columns.Add("Present Police Station", 250, HorizontalAlignment.Left);
            lstAdressInfo.Columns.Add("Present District", 150, HorizontalAlignment.Center);
            lstAdressInfo.Columns.Add("Permanent Address", 150, HorizontalAlignment.Center);
            lstAdressInfo.Columns.Add("Permanent Post Code", 150, HorizontalAlignment.Left);
            lstAdressInfo.Columns.Add("Permanent Police Station", 150, HorizontalAlignment.Left);
            lstAdressInfo.Columns.Add("Permanent District", 150, HorizontalAlignment.Center);
            lstAdressInfo.Columns.Add("Country", 200, HorizontalAlignment.Center);
        }
        private void LoadListViewAddressInfo()
        {
            lstAdressInfo.Items.Clear();

            InPatient inPat = ipdSc.GetPatientAdressInformation(hcn);
            ListViewItem itm = new ListViewItem(inPat.Present_H_R_B);
            itm.SubItems.Add(inPat.Present_Post);
            itm.SubItems.Add(inPat.PresentThana);
            itm.SubItems.Add(inPat.PresentDistrict);
            itm.SubItems.Add(inPat.Permanent_H_R_B);
            itm.SubItems.Add(inPat.Permanent_Post);
            itm.SubItems.Add(inPat.PermanentThana);
            itm.SubItems.Add(inPat.PermanentDistrict);
            itm.SubItems.Add(inPat.Country);
            lstAdressInfo.Items.Add(itm);
        }
        private void btnPatientFind_Click(object sender, EventArgs e)
        {
            try
            {
                string vrfy = ipdSc.VerifyInPatient(txtRegistrationID.Text);
                if (vrfy.Length > 0)
                {
                    MessageBox.Show(vrfy, Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtRegNo.Focus();                  
                    return;
                }
                string vIsSendToBill = ipdSc.CheckPatSentToBill(txtPatRegNo.Text);
                if (vIsSendToBill.Length == 1)
                {
                    MessageBox.Show("Patient is in billing process!!!", Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                InPatient pat = ipdSc.GetAdmittedPatient(txtRegistrationID.Text);
                LoadPatient(pat);

                //string LocalSrcFile = Utility.PatientPhotoPath + "Default.JPEG";
                //pbImage.Image = new Bitmap(LocalSrcFile);
                //pbImage.Image = Utility.ScaleImage(pbImage.Image, 220, 257);
             
                obj.LoadListViewDept(lvDepartmentHist, txtRegNo.Text);
             
                LoadListViewAddressInfo();
                LoadListViewEmergContact();
                LoadAuthorizedInfoList();
                LoadFormatPatOthersCharge();
                LoadOthersMedicineGrid();

                txtOthersAmount.Clear();
                txtPurpose.Clear();
                txtReffValue.Text = "";
                txtQuantity.Text = "";
                txtFee.Text = "";            
                txtFee.ReadOnly = false;
                chkReturnMedicine.Checked = false;
                chkReturnMedicine.Enabled = false;
                btnSave.Text = "Save";
                txtPurpose.ReadOnly = false;
            
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
           
        }

        private void txtRegistrationID_KeyUp(object sender, KeyEventArgs e)
        {
            if (txtRegistrationID.Text.Length == Utility.ScanLength)
            {
                btnPatientFind_Click(sender, e);
            }
        }


        private void LoadListPatientDrugs()
        {
            decimal amount = 0;
            lstDrugs.Items.Clear();
            List<PackageSetup> oDrugs = ipdSc.DrugsDetails(txtPatRegNo.Text,"").ToList();
            if (oDrugs.Count > 0)
            {
                foreach (PackageSetup oDrug in oDrugs)
                {
                    ListViewItem itm = new ListViewItem(oDrug.EntryParameter.EntryDate.ToString("dd/MM/yyyy HH:mm:ss"));                  
                    itm.SubItems.Add(oDrug.HeadTitle);
                    itm.SubItems.Add(oDrug.Qty.ToString());
                    itm.SubItems.Add(oDrug.NetAmount.ToString());
                    lstDrugs.Items.Add(itm);
                    amount = amount + Convert.ToDecimal(oDrug.NetAmount);                    
                }
                txtTotalMedAmount.Text = amount.ToString();
            }
        }

        private void FormatPatOthersCharge(ListView lst)
        {
            lst.CheckBoxes = false;
            lst.Columns.Add("Date", 130, HorizontalAlignment.Center);//0
            lst.Columns.Add("Purpose", 320, HorizontalAlignment.Left);//1
            lst.Columns.Add("Rate", 80, HorizontalAlignment.Left);//2
            lst.Columns.Add("Quantity", 80, HorizontalAlignment.Left);//3
            lst.Columns.Add("Amount", 100, HorizontalAlignment.Center);//4
            lst.Columns.Add("Entry By", 200, HorizontalAlignment.Right);//5
            lst.Columns.Add("ReffNo", 0, HorizontalAlignment.Right);//6
        }
        private void LoadFormatPatOthersCharge()
        {
           
         //  lstOthersBill.FullRowSelect = true;
           lstOthersBill.Items.Clear();
            List<InPatient> oIPDPat = ipdSc.GetPatientOthersBill(txtRegistrationID.Text,"").ToList();
            if (oIPDPat.Count > 0)
            {
                double total = 0;
                foreach (InPatient oIPDPro in oIPDPat)
                {
                    ListViewItem itm = new ListViewItem(oIPDPro.EntryParameter.EntryDate.ToString("dd-MM-yyyy hh:mm"));
                    itm.SubItems.Add(oIPDPro.Remarks);
                    itm.SubItems.Add((oIPDPro.Fee.ToString()));
                    itm.SubItems.Add((oIPDPro.Quantity.ToString()));
                    itm.SubItems.Add((oIPDPro.Payment.Amount).ToString());
                    itm.SubItems.Add((oIPDPro.EntryParameter.EntryBy.ToString()));
                    itm.SubItems.Add((oIPDPro.ReferenceNo.ToString()));
                    lstOthersBill.Items.Add(itm);
                    total = total +Convert.ToInt32(Convert.ToDecimal(oIPDPro.Payment.Amount));
                }
                txtOthersBillTotal.Text = total.ToString();
            }
            
        }


        #region Return Patient OthersCharge
        private void ReturnPatientOthersCharge()
        {
            try
            {
                if (Convert.ToDouble(txtQuantity.Text) == 0)
                {
                    MessageBox.Show("Zero quantity can't return!", Utility.MistakeMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtQuantity.Text = "0";
                    return;
                }
                InPatient ipat = this.PopulatePatientOthersChargeReturn();
                string i = ipdSc.ReturnPatientOthersMedicine(ipat);
                if (i != "1")
                {
                    MessageBox.Show(Utility.MistakeMsg, Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("Successfully Return!", Utility.MessageSuccessCaption, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadOthersMedicineGrid();
                    // btnPatientFind.PerformClick();
                    txtOthersAmount.Clear();
                    txtPurpose.Clear();
                    txtReffValue.Text = "";
                    txtQuantity.Text = "";
                    txtFee.Text = "";
                    chkReturnMedicine.Checked = false;
                    chkReturnMedicine.Enabled = false;
                    btnSave.Text = "Save";
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }
        #endregion

        #region Save Patient OthersCharge
        private void SavePatientOthersCharge()
        {
            try
            {
                if (Convert.ToDouble(txtQuantity.Text) == 0)
                {      
                    MessageBox.Show("Zero quantity can't save!", Utility.MistakeMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
              
                InPatient ipat = this.PopulatePatientOthersCharge();
                string i = ipdSc.SavePatientOthersCharge(ipat);
                if (i !="1")
                {
                    MessageBox.Show(Utility.MistakeMsg, Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("Successfully Deposited!", Utility.MessageSuccessCaption, MessageBoxButtons.OK, MessageBoxIcon.Information);
                  //  LoadFormatPatOthersCharge();
                   // btnPatientFind.PerformClick();
                    LoadOthersMedicineGrid();
                    txtOthersAmount.Clear();
                    txtPurpose.Clear();
                    txtReffValue.Text = "";
                    txtQuantity.Text = "";
                    txtFee.Text = "";
                }

            }       
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }
        #endregion

        #region Update Patient OthersCharge
        private void UpdatePatientOthersCharge()
        {
            try
            {
                InPatient ipat = this.PopulateUpdatePatientOthersCharge();
                string i = ipdSc.UpdatePatientOthersCharge(ipat);
                if (i != "1")
                {
                    MessageBox.Show(Utility.MistakeMsg, Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("Update Successfully!", Utility.MessageSuccessCaption, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    //btnPatientFind.PerformClick();
                  //  LoadFormatPatOthersCharge();
                    LoadOthersMedicineGrid();
                    txtOthersAmount.Clear();
                    txtPurpose.Clear();
                    txtReffValue.Text = "";
                    btnSave.Text = "Save";
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }
        #endregion
        private InPatient PopulatePatientOthersCharge()
        {
            InPatient patobj = new InPatient();
            patobj.HCN = txthcn.Text;
            patobj.RegistrationNo = txtRegNo.Text;
            patobj.Remarks = txtPurpose.Text;
            patobj.Quantity =Convert.ToDouble(txtQuantity.Text);
            patobj.Fee = Convert.ToDouble(txtFee.Text);

            RevenueHead rvnHd = new RevenueHead();
            rvnHd.ID = "004";
            

            RevenueHeadGroup rvnHdGroup = new RevenueHeadGroup();
            rvnHdGroup.ID = "004";
            rvnHd.RevenueHeadGroup = rvnHdGroup;
            patobj.RevenueHead = rvnHd;

            Department dept = new Department();
            dept.DepartmentID = txtDeptID.Text;
            patobj.Department = dept;

            DepartmentUnit dunit = new DepartmentUnit();
            dunit.UnitId = txtUnitID.Text;
            patobj.DepartmentUnit = dunit;


            PropertyModel Oprms = new PropertyModel();
            Oprms.BedNo = txtBedId.Text;
            Oprms.BedTypeID = txtBedTypeID.Text;
            Oprms.RoomID = txtRoomID.Text;
            Oprms.Floor = txtFloorNo.Text;
            Oprms.NurseStationID = txtDutyNurse.Text.ToString();
            patobj.prms = Oprms;
      
            OPDPayment oPayment=new OPDPayment ();
            oPayment.Amount=Convert.ToDecimal(txtOthersAmount.Text.ToString());
            patobj.Payment=oPayment;

            EntryParameter ep = new EntryParameter();
            ep.EntryBy = Utility.UserId;
            ep.CompanyID = Utility.CompanyID;
            ep.LocationID = Utility.LocationID;
            ep.MachineID = Utility.MachineID;
            patobj.EntryParameter = ep;

            return patobj;
        }
        private InPatient PopulateUpdatePatientOthersCharge()
        {
            InPatient patobj = new InPatient();
            patobj.Quantity = Convert.ToDouble(txtQuantity.Text);
            patobj.Fee = Convert.ToDouble(txtFee.Text);
            patobj.HCN = txtPatHcnNo.Text;
            patobj.RegistrationNo = txtRegNo.Text;
            patobj.ReferenceNo = txtReffValue.Text;
            patobj.Remarks = txtPurpose.Text;
            RevenueHead rev=new RevenueHead ();
            rev.ID = "004";
            patobj.RevenueHead = rev;

            OPDPayment oPayment = new OPDPayment();
            oPayment.Amount = Convert.ToDecimal(txtOthersAmount.Text.ToString());
            patobj.Payment = oPayment;

            EntryParameter ep = new EntryParameter();
            ep.EntryBy = Utility.UserId;
            ep.CompanyID = Utility.CompanyID;
            ep.LocationID = Utility.LocationID;
            ep.MachineID = Utility.MachineID;
            patobj.EntryParameter = ep;

            return patobj;
        }
        public static string ConvertTo_ProperCase(string text)
        {
            TextInfo txt = new CultureInfo("en-US", false).TextInfo;
            return txt.ToUpper(text.ToLower());
        }
        private void txtRegistrationID_TextChanged(object sender, EventArgs e)
        {
            int x = txtRegistrationID.SelectionStart;
            txtRegistrationID.Text = ConvertTo_ProperCase(txtRegistrationID.Text);
            txtRegistrationID.SelectionStart = x;
            string vIsSendToBill = ipdSc.CheckPatSentToBill(txtRegistrationID.Text);
            if (vIsSendToBill.Length == 1)
            {
                MessageBox.Show("Patient is in billing process!!!", Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (txtRegistrationID.Text != "" && txtRegistrationID.TextLength == 11)
            {
                btnPatientFind.PerformClick();
            }
        }
        private void PrintAdmissionCard(string moneyReceipt)
        {

            frmReportViewer vr = new frmReportViewer();
            vr.selector = ViewerSelector.AdmissionCard;
            vr.TransactionNo = moneyReceipt;
            vr.ReportTitle = "Admission Label";
            //vr.ReportSecondParameter = "Date Range: " + Utility.FormatDateRange(dtStartDate.Text, dtEndDate.Text);
            vr.ViewReport();

        }
        private void tbDetailsInfo_SelectedIndexChanged(object sender, EventArgs e)
        {
         
            try
            {
             
                if (tbDetailsInfo.SelectedTab == tabPageBedInfo)
                {
                    if (txtPatRegNo.Text != "")
                    {
                        obj.LoadListViewBed(lvBedHistory, txtPatRegNo.Text);
                       
                    }
                }
              
                if (tbDetailsInfo.SelectedTab == tabPageDrugInfo)
                {
                    LoadListPatientDrugs();
                }
                
                if (tbDetailsInfo.SelectedTab == tbOthersBill)
                {
                    LoadFormatPatOthersCharge();
                }
           
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
               
                if (tbDetailsInfo.SelectedTab == tbOthersBill)
                {
                    List<string> vf = new List<string>() { "txtRegistrationID", "txtFee", "txtQuantity", "txtOthersAmount", "txtPurpose" };
                    Control control = Utility.ReqFieldValidator(this, vf);
                    if (control != null)
                    {
                        MessageBox.Show(Utility.getFMS(control.Name) + Utility.Req, Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        control.Focus();
                        return;
                    }
                    
                    if (txtReffValue.Text.ToString() == "")
                    {
                        SavePatientOthersCharge();
                    }
                    else
                    {
                        //if (chkReturnMedicine.Checked == false)
                        //{
                        //    UpdatePatientOthersCharge();
                        //}
                        if (chkReturnMedicine.Checked == true)
                        {
                            ReturnPatientOthersCharge();
                        }
                        else
                        {
                            MessageBox.Show("Check on  Medicine Return ", Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            chkReturnMedicine.Focus();
                        }
                      
                    }
                   
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }
        private void PrintPatientOthersMedicineReport(string regID)
        {
            frmReportViewer vr = new frmReportViewer();
            vr.selector = ViewerSelector.OthersMedicineReport;
            vr.TransactionNo = regID;
            vr.ViewReport();
        }
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            this.tbDetailsInfo_SelectedIndexChanged(sender, e);
        }

 
        private void txtRegistrationID_Leave(object sender, EventArgs e)
        {
            txtRegistrationID.Text = txtRegistrationID.Text.ToUpper ();
        }

    
        private void txtPurpose_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                this.isEnterTabAllow = false;
            }
            else
            {
                this.isEnterTabAllow = true;
            }
        }
   

        private void cboServiceHead_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnPackageLoad.PerformClick();
        }
     
        private void lstOthersBill_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstOthersBill.SelectedItems.Count > 0)
            {
                ListViewItem itm = lstOthersBill.SelectedItems[0];
                if (Convert.ToInt32(itm.SubItems[4].Text)> 0)
                {
                    txtPurpose.Text = itm.SubItems[1].Text;
                    txtOthersAmount.Text = itm.SubItems[4].Text;
                    txtReffValue.Text = itm.SubItems[6].Text;
                    txtFee.Text = itm.SubItems[2].Text;
                    txtQuantity.Text = itm.SubItems[3].Text;
                    btnSave.Text = "Return";
                    chkReturnMedicine.Enabled = true;
                    txtFee.ReadOnly = true;
                    txtPurpose.ReadOnly = true;
                    VQty =Convert.ToInt32(itm.SubItems[3].Text);
                    List<InPatient> inPats = ipdSc.GetPatientOthersMedicineAmountAndQty(txtRegistrationID.Text, txtReffValue.Text).ToList();
                    if(inPats.Count>0)
                    {
                        txtQuantity.Text = inPats[0].Quantity.ToString();
                        txtOthersAmount.Text = inPats[0].Payment.Amount.ToString();
                    }

                }
                else
                {
                    MessageBox.Show("Minus amount can't return", Utility.MistakeMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            else
            {
                btnSave.Text = "Save";
                chkReturnMedicine.Enabled = false;
                txtFee.ReadOnly = false;
                txtPurpose.ReadOnly = false;
            }

        }
        private void chkReturnMedicine_CheckedChanged(object sender, EventArgs e)
        {
            //if (chkReturnMedicine.Checked == true)
            //{
            //    if (txtOthersAmount.Text != "")
            //    // txtFee.Enabled = false;
            //    { txtOthersAmount.Text = (Convert.ToDouble(txtOthersAmount.Text) * (-1)).ToString(); }
            //   // btnSave.Text = "Return";
            //}
            //else
            //{
            //    if (txtOthersAmount.Text != "")
            //    // txtFee.Enabled = true;
            //    { txtOthersAmount.Text = (Convert.ToDouble(txtOthersAmount.Text) * (-1)).ToString(); }
            //   // btnSave.Text = "Save";
            //}
        }

        private void txtFee_TextChanged(object sender, EventArgs e)
        {
            //if(Convert.ToInt32(txtFee.Text)>0)
            //{
            //    txtQuantity.Enabled = true;
            //}
            //else
            //{
            //    txtQuantity.Enabled = false;
            //}
        }

        private void txtFee_Leave(object sender, EventArgs e)
        {

            if (Convert.ToDouble(txtFee.Text) > 0)
            {
                txtQuantity.Enabled = true;
            }
            else
            {
                txtQuantity.Enabled = false;
            }
        }

        private void txtQuantity_TextChanged(object sender, EventArgs e)
        {
            if (txtQuantity.Text != string.Empty && txtFee.Text != string.Empty)
            {
                if (Convert.ToDouble(txtQuantity.Text) > 0 )
                {
                    txtOthersAmount.Text = (Convert.ToDouble(txtFee.Text) * Convert.ToDouble(txtQuantity.Text)).ToString();
                }
                else
                {
                    txtOthersAmount.Text = "0";
                }

            }

        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            txtFee.ReadOnly = false;
            btnSave.Text = "Save";
            txtRegistrationID.Text = txtRegistrationID.Text;
            txtReffValue.Text = "";
            txtPurpose.ReadOnly = false;
            chkReturnMedicine.Enabled = false;
            txtQuantity.Enabled = true;
            dgvOthersMedicne.Rows.Clear();
            lstOthersBill.Items.Clear();
        }

        private void chkReturnMedicine_TextChanged(object sender, EventArgs e)
        {
           
        }
        private InPatient PopulatePatientOthersChargeReturn()
        {
            InPatient patobj = new InPatient();
            patobj.HCN = txthcn.Text;
            patobj.ReferenceNo = txtReffValue.Text;
            patobj.RegistrationNo = txtRegNo.Text;
            patobj.Remarks = txtPurpose.Text;

            patobj.Fee = Convert.ToDouble(txtFee.Text);

            RevenueHead rvnHd = new RevenueHead();
            rvnHd.ID = "004";


            RevenueHeadGroup rvnHdGroup = new RevenueHeadGroup();
            rvnHdGroup.ID = "004";
            rvnHd.RevenueHeadGroup = rvnHdGroup;
            patobj.RevenueHead = rvnHd;

            Department dept = new Department();
            dept.DepartmentID = txtDeptID.Text;
            patobj.Department = dept;

            DepartmentUnit dunit = new DepartmentUnit();
            dunit.UnitId = txtUnitID.Text;
            patobj.DepartmentUnit = dunit;


            PropertyModel Oprms = new PropertyModel();
            Oprms.BedNo = txtBedId.Text;
            Oprms.BedTypeID = txtBedTypeID.Text;
            Oprms.RoomID = txtRoomID.Text;
            Oprms.Floor = txtFloorNo.Text;
            Oprms.NurseStationID = txtDutyNurse.Text.ToString();
            patobj.prms = Oprms;

            OPDPayment oPayment = new OPDPayment();
            //if (chkReturnMedicine.Checked == true)
            //{
            //    oPayment.Amount = Convert.ToDecimal(txtOthersAmount.Text.ToString());
            //    patobj.Quantity = Convert.ToDouble(txtQuantity.Text);
            //}
            //else
            //{
            patobj.Quantity = Convert.ToDouble(txtQuantity.Text);
            oPayment.Amount = Convert.ToDecimal(txtOthersAmount.Text.ToString());
            //}
            patobj.Payment = oPayment;
            EntryParameter ep = new EntryParameter();
            ep.EntryBy = Utility.UserId;
            ep.CompanyID = Utility.CompanyID;
            ep.LocationID = Utility.LocationID;
            ep.MachineID = Utility.MachineID;
            patobj.EntryParameter = ep;

            return patobj;
        }

        //private InPatient PopulatePatientOthersChargeReturn()
        //{
        //    InPatient patobj = new InPatient();
        //    patobj.HCN = txthcn.Text;
        //    patobj.ReferenceNo = txtReffValue.Text;
        //    patobj.RegistrationNo = txtRegNo.Text;
        //    patobj.Remarks = txtPurpose.Text;
           
        //    patobj.Fee = Convert.ToDouble(txtFee.Text);

        //    RevenueHead rvnHd = new RevenueHead();
        //    rvnHd.ID = "004";


        //    RevenueHeadGroup rvnHdGroup = new RevenueHeadGroup();
        //    rvnHdGroup.ID = "004";
        //    rvnHd.RevenueHeadGroup = rvnHdGroup;
        //    patobj.RevenueHead = rvnHd;

        //    Department dept = new Department();
        //    dept.DepartmentID = txtDeptID.Text;
        //    patobj.Department = dept;

        //    DepartmentUnit dunit = new DepartmentUnit();
        //    dunit.UnitId = txtUnitID.Text;
        //    patobj.DepartmentUnit = dunit;


        //    PropertyModel Oprms = new PropertyModel();
        //    Oprms.BedNo = txtBedId.Text;
        //    Oprms.BedTypeID = txtBedTypeID.Text;
        //    Oprms.RoomID = txtRoomID.Text;
        //    Oprms.Floor = txtFloorNo.Text;
        //    Oprms.NurseStationID = txtDutyNurse.Text.ToString();
        //    patobj.prms = Oprms;

        //    OPDPayment oPayment = new OPDPayment();
        //    if (chkReturnMedicine.Checked == true)
        //    {
        //        oPayment.Amount = Convert.ToDecimal(txtOthersAmount.Text.ToString())*(-1);
        //        patobj.Quantity = Convert.ToDouble(txtQuantity.Text) *(-1);
        //    }
        //    else
        //    {
        //        patobj.Quantity = Convert.ToDouble(txtQuantity.Text);
        //        oPayment.Amount = Convert.ToDecimal(txtOthersAmount.Text.ToString());
        //    }
        //    patobj.Payment = oPayment;
        //    EntryParameter ep = new EntryParameter();
        //    ep.EntryBy = Utility.UserId;
        //    ep.CompanyID = Utility.CompanyID;
        //    ep.LocationID = Utility.LocationID;
        //    ep.MachineID = Utility.MachineID;
        //    patobj.EntryParameter = ep;

        //    return patobj;
        //}

        private void txtQuantity_Leave(object sender, EventArgs e)
        {
            if (txtQuantity.Text != "")
            {
                if (Convert.ToDouble(txtQuantity.Text) > checkqty && checkqty!=0)
                {
                    MessageBox.Show("Return quantity can't greater from receive quantity", Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtQuantity.Focus();
                    return;
                }
            }
        }
        public DataGridViewCheckBoxColumn CreateGridColumnchkFormat(string pname, string htext, int cwidth, Boolean visibility, DataGridViewContentAlignment Algin, bool IsReadOnly, bool Isfrozen, string columnType)
        {
            DataGridViewCheckBoxColumn Ckbox = new DataGridViewCheckBoxColumn();
            Ckbox.DataPropertyName = pname;
            Ckbox.HeaderText = htext;
            Ckbox.Name = pname;
            Ckbox.DefaultCellStyle.ForeColor = Color.Black;
            Ckbox.DefaultCellStyle.BackColor = Color.White;
            Ckbox.Visible = visibility;
            Ckbox.DefaultCellStyle.Alignment = Algin;
            Ckbox.Width = cwidth - 1;
            Ckbox.ReadOnly = IsReadOnly;
            Ckbox.Frozen = Isfrozen;

            return Ckbox;

        }
        private void FormatOthersMedicineGrid()
        {
            dgvOthersMedicne.Columns.Add(CreateGridColumnchkFormat("CheckBox", "", 30, true, DataGridViewContentAlignment.BottomLeft, false, false, "checkbox"));//0
            dgvOthersMedicne.Columns.Add(FormatGrid("Date", "Date", 100, true, "Microsoft Sans Serif", 8, DataGridViewContentAlignment.MiddleLeft, true, true));//1
            dgvOthersMedicne.Columns.Add(FormatGrid("Purpose", "Purpose", 300, true, "Microsoft Sans Serif", 8, DataGridViewContentAlignment.MiddleLeft, true, true));//2
            dgvOthersMedicne.Columns.Add(FormatGrid("Quantity", "Quantity", 70, true, "Microsoft Sans Serif", 8, DataGridViewContentAlignment.MiddleRight, true, true));//3
            dgvOthersMedicne.Columns.Add(FormatGrid("ReturnQty", "Return Qty", 70, true, "Microsoft Sans Serif", 8, DataGridViewContentAlignment.MiddleCenter, true, true));//4
            dgvOthersMedicne.Columns.Add(FormatGrid("SalesQty", "Sales Qty", 70, true, "Microsoft Sans Serif", 8, DataGridViewContentAlignment.MiddleRight, true, true));//5         
            dgvOthersMedicne.Columns.Add(FormatGrid("Rate", "Rate", 60, true, "Microsoft Sans Serif", 8, DataGridViewContentAlignment.MiddleRight, true, true));//6
            dgvOthersMedicne.Columns.Add(FormatGrid("Amount", "Amount", 60, true, "Microsoft Sans Serif", 8, DataGridViewContentAlignment.MiddleRight, true, true));//7
            dgvOthersMedicne.Columns.Add(FormatGrid("PkgQty", "Pkg Qty", 60, true, "Microsoft Sans Serif", 8, DataGridViewContentAlignment.MiddleLeft, true, true));//8          
            dgvOthersMedicne.Columns.Add(FormatGrid("Entry BY", "Entry BY", 130, true, "Microsoft Sans Serif", 8, DataGridViewContentAlignment.MiddleLeft, true, true));//9
            dgvOthersMedicne.Columns.Add(FormatGrid("ReffNo", "ReffNo", 0, false, "Microsoft Sans Serif", 8, DataGridViewContentAlignment.MiddleCenter, false, false));//10
            dgvOthersMedicne.Columns.Add(FormatGrid("IsPrint", "IsPrint", 0, false, "Microsoft Sans Serif", 8, DataGridViewContentAlignment.MiddleCenter, false, false));//11
            dgvOthersMedicne.Columns.Add(FormatGrid("RevenueHeadID", "RevenueHeadID", 0, false, "Microsoft Sans Serif", 8, DataGridViewContentAlignment.MiddleCenter, false, false));//12

            dgvOthersMedicne.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.TopCenter;
        }
        private void LoadOthersMedicineGrid()
        {
            //  int index=0;
            //  lstOthersBill.FullRowSelect = true;
            dgvOthersMedicne.Rows.Clear();
            List<InPatient> oIPDPat = ipdSc.GetPatientOthersBill(txtRegistrationID.Text, "").ToList();
            if (oIPDPat.Count > 0)
            {
                double total = 0;
                for (int index = 0; index < oIPDPat.Count(); index++)
                {
                    dgvOthersMedicne.Rows.Add();
                    dgvOthersMedicne.Rows[index].Cells[0].Value = false;
                    dgvOthersMedicne.Rows[index].Cells[1].Value = oIPDPat[index].EntryParameter.EntryDate.ToString("dd-MM-yyyy hh:mm");
                    dgvOthersMedicne.Rows[index].Cells[2].Value = oIPDPat[index].Remarks;
                    dgvOthersMedicne.Rows[index].Cells[3].Value = (Convert.ToInt32(oIPDPat[index].Quantity) + Convert.ToInt32(oIPDPat[index].ReturnQty)).ToString();
                    dgvOthersMedicne.Rows[index].Cells[4].Value = oIPDPat[index].ReturnQty;
                    dgvOthersMedicne.Rows[index].Cells[5].Value = oIPDPat[index].Quantity.ToString();
                    dgvOthersMedicne.Rows[index].Cells[6].Value = oIPDPat[index].Fee.ToString();
                    dgvOthersMedicne.Rows[index].Cells[7].Value = oIPDPat[index].Payment.Amount;
                    dgvOthersMedicne.Rows[index].Cells[8].Value = oIPDPat[index].PackageQty;
                    dgvOthersMedicne.Rows[index].Cells[9].Value = oIPDPat[index].EntryParameter.EntryBy.ToString();
                    dgvOthersMedicne.Rows[index].Cells[10].Value = oIPDPat[index].ReferenceNo.ToString();
                    dgvOthersMedicne.Rows[index].Cells[11].Value = oIPDPat[index].IsPrint.ToString();
                    dgvOthersMedicne.Rows[index].Cells[12].Value = oIPDPat[index].RevenueHead.ID.ToString();
                    if (oIPDPat[index].IsPrint.ToString() == "1")
                    {
                        dgvOthersMedicne.Rows[index].Cells[0].Value = true;
                    }


                    //ListViewItem itm = new ListViewItem(oIPDPro.EntryParameter.EntryDate.ToString("dd-MM-yyyy hh:mm"));
                    //itm.SubItems.Add(oIPDPro.Remarks);
                    //itm.SubItems.Add((oIPDPro.Fee.ToString()));
                    //itm.SubItems.Add((oIPDPro.Quantity.ToString()));
                    //itm.SubItems.Add((oIPDPro.Payment.Amount).ToString());
                    //itm.SubItems.Add((oIPDPro.EntryParameter.EntryBy.ToString()));
                    //itm.SubItems.Add((oIPDPro.ReferenceNo.ToString()));
                    //lstOthersBill.Items.Add(itm);
                    total = total + Convert.ToInt32(Convert.ToDecimal(oIPDPat[index].Payment.Amount));
                }
                txtOthersBillTotal.Text = total.ToString();
            }

        }
        string Result;
        private InPatient PopulateUpdatePrintFlag()
        {
            InPatient inPat = new InPatient();
            inPat.RegistrationNo = txtRegistrationID.Text;
            Result = "";
            for (int i = 0; i < dgvOthersMedicne.Rows.Count; i++)
            {
                if (Convert.ToBoolean(dgvOthersMedicne.Rows[i].Cells[0].Value) == true)
                {
                    Result = Result + dgvOthersMedicne.Rows[i].Cells[10].Value.ToString() + ";";
                }
            }

            inPat.ReferenceNo = Result;
            EntryParameter ep = new EntryParameter();
            ep.EntryBy = Utility.UserId;
            ep.CompanyID = Utility.CompanyID;
            ep.LocationID = Utility.LocationID;
            ep.MachineID = Utility.MachineID;
            inPat.EntryParameter = ep;

            return inPat;

        }
        private void btnReportPrint_Click(object sender, EventArgs e)
        {
            //for (int i = 0; i<dgvOthersMedicne.Rows.Count(); i++)
            //    {
          
                InPatient Inpat = this.PopulateUpdatePrintFlag();
                if (Result != "")
                {
                string vrfy = ipdSc.ChangePrintStatus(Inpat);
                PrintPatientOthersMedicineReport(txtRegistrationID.Text);
                }
                if (Result != "")
                {
                InPatient OPat = this.PopulateUpdatePrintFlag();
                string vString = ipdSc.BackToReprintFormat(Inpat);
                }
                LoadOthersMedicineGrid();
          //  }
             //   }
            
        }

        private void dgvOthersMedicne_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvOthersMedicne.Rows.Count > 0)
            {
                if (e.ColumnIndex != 0 && e.RowIndex != -1)
                {
                    // ListViewItem itm = lstOthersBill.SelectedItems[0];
                    if (Convert.ToInt32(dgvOthersMedicne.Rows[e.RowIndex].Cells[3].Value.ToString()) > Convert.ToInt32(dgvOthersMedicne.Rows[e.RowIndex].Cells[4].Value.ToString()))
                    {
                        txtPurpose.Text = dgvOthersMedicne.Rows[e.RowIndex].Cells[2].Value.ToString();
                        txtOthersAmount.Text = dgvOthersMedicne.Rows[e.RowIndex].Cells[7].Value.ToString();
                        txtReffValue.Text = dgvOthersMedicne.Rows[e.RowIndex].Cells[10].Value.ToString();
                        txtFee.Text = dgvOthersMedicne.Rows[e.RowIndex].Cells[6].Value.ToString();
                        txtQuantity.Text = dgvOthersMedicne.Rows[e.RowIndex].Cells[5].Value.ToString();
                        btnSave.Text = "Return";
                        chkReturnMedicine.Enabled = true;
                        txtFee.ReadOnly = true;
                        txtPurpose.ReadOnly = true;
                        checkqty = Convert.ToInt32(dgvOthersMedicne.Rows[e.RowIndex].Cells[3].Value.ToString());
                        //cboHead.SelectedValue = dgvOthersMedicne.Rows[e.RowIndex].Cells[12].Value.ToString();
                        // VQty = Convert.ToInt32(dgvOthersMedicne.Rows[e.RowIndex].Cells[4].Value.ToString());
                        //List<InPatient> inPats = ipdSc.GetPatientOthersMedicineAmountAndQty(txtRegistrationID.Text, txtReffValue.Text).ToList();
                        //if (inPats.Count > 0)
                        //{
                        //   
                        //    txtQuantity.Text = inPats[0].Quantity.ToString();
                        //    txtOthersAmount.Text = inPats[0].Payment.Amount.ToString();
                        //}

                    }
                    else
                    {
                        MessageBox.Show("Zero amount can't return", Utility.MistakeMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }
            }
            else
            {
                btnSave.Text = "Save";
                chkReturnMedicine.Enabled = false;
                txtFee.ReadOnly = false;
                txtPurpose.ReadOnly = false;
            }
        }
        private void AddDataList(List<FNBSR.InPatient> tests, object sender, EventArgs e)
        {


            try
            {

                foreach (FNBSR.InPatient ts in tests)
                {
                    txtRegistrationID.Focus();
                    txtRegistrationID.Text = ts.RegistrationNo;

                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
        }

        private void btnSerach_Click(object sender, EventArgs e)
        {
            if (txtRegistrationID.Text == "")
            {
                frmFnbCurrentPatient odemandlist = new frmFnbCurrentPatient();
                odemandlist.onAddAllButtonClicked = new frmFnbCurrentPatient.AddAllClick(AddDataList);
                odemandlist.ShowDialog();
            }
        }

        private void dgvOthersMedicne_Click(object sender, EventArgs e)
        {

        }
    }
}
