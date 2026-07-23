using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Linq;
using AH.ModuleController.AccountsMSSR;
using AH.DUtility;
namespace AH.ModuleController.UI.BILLING.Forms
{
    public partial class frm_bill_checked_by_Latest : AH.Shared.UI.frmSmartFormStandard
    {
          AccountsMSSR.ACCMSWSClient accmSc = new AccountsMSSR.ACCMSWSClient();
          public int inttype { get; set; }
          public int intprocess { get; set; }
          public string Where { get; set; }
   

          public frm_bill_checked_by_Latest()
        {
            InitializeComponent();
        }
         List<Billling> objBill;
        private void frmBillProcessApproved_Load(object sender, EventArgs e)
        {
            FormatData(DG);
            bill_details(Where);
        }

        private void bill_details(string payment_no)
        {
            try
            {

               
                    //txtSupplierCode.Text = ts.VendorId;
                    //txtSupplierName.Text = ts.VendorName;
                    //txtstatus.Text = ts.intstatus.ToString();
                    //if (ts.intstatus == 0)
                    //{
                        txtHisaberKath.Text = "ম্যাটেরিয়্যালস ক্রয়";
                        mGetBiiDetailsChecked(payment_no,1);
                    //}
                    //else
                    //{
                    //    mGetBiiDetailsChecked(payment_no,1);
                    //}

            


            }
            catch (Exception ex)
            {
                return;
            }

        }

        private void mGetBiiDetailsChecked(string payment_no, int intstaus)
        {
            int i = 0;
            objBill = accmSc.GetBiiListChecked(payment_no).ToList();
            if (objBill.Count > 0)
            {
                DG.Rows.Clear();
                DG.Rows.Add(objBill.Count);

                foreach (Billling inv in objBill)
                {
                    txtBillPayNo.Text = inv.stroreType.ToString();
                    if (inv.bname != "")
                    {
                        txtSupplierNameBangla.Text = inv.bname ;
                        txtSupplierName.Text = inv.VendorName;
                        txtSupplierCode.Text = inv.VendorId;
                    }
                    else
                    {
                        txtSupplierNameBangla.Text = inv.VendorName;
                        txtSupplierName.Text = inv.VendorName;
                        txtSupplierCode.Text = inv.VendorId;
                    }
                    DG[0, i].Value = inv.GmrNo;
                    DG[1, i].Value = inv.PoNo;
                    DG[2, i].Value = inv.VendorId;
                    DG[3, i].Value = inv.VendorName;
                    DG[4, i].Value = inv.PoDate;
                    DG[5, i].Value = inv.BillUniqueKey;

                    DG[6, i].Value = inv.BillAmount;
                    DG[7, i].Value = inv.dblTaxPer;
                    DG[8, i].Value = inv.dblTaxAmount;
                    DG[9, i].Value = inv.dblVatPer;
                    DG[10, i].Value = inv.dblVatAmount;

                    // DG[11, i].Value = (inv.BillAmount - inv.dblTaxAmount) + inv.dblVatAmount;
                    DG[11, i].Value = Math.Round((inv.BillAmount - (inv.dblTaxAmount + inv.dblVatAmount)), 0).ToString();
                    if (inv.intstatus == 0)
                    {
                        if (i % 2 == 0)
                        {
                            DG.Rows[i].DefaultCellStyle.BackColor = Color.Azure;
                        }
                        else
                        {
                            DG.Rows[i].DefaultCellStyle.BackColor = Color.Beige;
                        }
                        DG[9, i].Style.ForeColor = Color.Purple;
                        //DG[10, i].Style.BackColor = Color.Gray;
                        DG[12, i].Style.BackColor = Color.Gray;
                    }
                    else
                    {

                        DG.Rows[i].DefaultCellStyle.BackColor = Color.White;

                    }

                    //DG[8, i].Style.BackColor = Color.Yellow;
                    i = i + 1;

                }
                if (intstaus == 0)
                {
                    txtRemarks.Text = "হাসপাতালের জন্য ম্যাটেরিয়্যালস ক্রয় বাবদ " + txtSupplierNameBangla.Text + " কে ব্যাংকের মাধ্যমে  পরিশোধ করা হলো ";
                }
                else
                {
                    txtRemarks.Text = "হাসপাতালের জন্য মেডিসিন ক্রয় বাবদ " + txtSupplierNameBangla.Text + " কে ব্যাংকের মাধ্যমে  পরিশোধ করা হলো ";
                }
                DG.AllowUserToAddRows = false;

            }

        }
        public DataGridViewButtonColumn Create_Grid_Column_button(string pname, string htext, string btext, int cwidth, Boolean true_false,
                                                                DataGridViewContentAlignment Align, Boolean read_only)
        {
            DataGridViewButtonColumn col0 = new DataGridViewButtonColumn();
            col0.DataPropertyName = pname;
            col0.HeaderText = htext;
            col0.Text = btext;
            //col0.DefaultCellStyle.ForeColor = Color.Yellow;
            //col0.DefaultCellStyle.BackColor = Color.BlueViolet;
            col0.Visible = true_false;
            col0.DefaultCellStyle.Alignment = Align;
            col0.Width = cwidth;
            col0.ReadOnly = read_only;
            return col0;
        }
        private DataGridViewTextBoxColumn Create_Grid_Column(string pname, string htext, int cwidth, Boolean true_false, DataGridViewContentAlignment Align,
                                                         Boolean read_only)
        {
            DataGridViewTextBoxColumn col0 = new DataGridViewTextBoxColumn();
            col0.DataPropertyName = pname;
            col0.HeaderText = htext;
            //col0.DefaultCellStyle.ForeColor = Color.Black;
            //col0.DefaultCellStyle.BackColor = Color.White;
            col0.Visible = true_false;
            col0.DefaultCellStyle.Alignment = Align;
            col0.Width = cwidth;
            col0.ReadOnly = read_only;
            return col0;
        }
        private void FormatData(DataGridView dtv)
        {
            DG.RowTemplate.Height = 30;
            DG.DefaultCellStyle.Font = new Font("Tahoma", 10);
            DG.Columns.Add(Create_Grid_Column("GRNO", "GRNO", 180, true, DataGridViewContentAlignment.TopLeft, true));
            DG.Columns.Add(Create_Grid_Column("POID", "POID", 170, true, DataGridViewContentAlignment.TopLeft, true));//false
            DG.Columns.Add(Create_Grid_Column("Vendor code", "Vendor code", 100, false, DataGridViewContentAlignment.TopLeft, false));//false
            DG.Columns.Add(Create_Grid_Column("Vendor Name", "Vendor Name", 280, false, DataGridViewContentAlignment.TopLeft, true));//false
            DG.Columns.Add(Create_Grid_Column("GMR Date", "GMR Date", 100, true, DataGridViewContentAlignment.TopLeft, true));//false
            DG.Columns.Add(Create_Grid_Column("Bill No", "Bill No", 100, false, DataGridViewContentAlignment.TopLeft, false));//false
            //DG.Columns.Add(Create_Grid_Column("Bill Date", "Bill Date", 100, false, DataGridViewContentAlignment.TopLeft, false));//false
            DG.Columns.Add(Create_Grid_Column("Bill Amount", "Bill Amount", 135, true, DataGridViewContentAlignment.TopLeft, false));//false
            DG.Columns.Add(Create_Grid_Column("Tax(%)", "Tax(%)", 100, true, DataGridViewContentAlignment.TopLeft, false));//false
            DG.Columns.Add(Create_Grid_Column("Tax amount", "Tax Amount", 100, true, DataGridViewContentAlignment.TopLeft, false));//false
            DG.Columns.Add(Create_Grid_Column("vat (%)", "Vat (%)", 100, true, DataGridViewContentAlignment.TopLeft, false));//false
            DG.Columns.Add(Create_Grid_Column("VatAmount", "Vat Amount", 95, true, DataGridViewContentAlignment.TopLeft, false));//false
            //DG.Columns.Add(Create_Grid_Column_button("Cal", "Cal", "Cal", 40, false, DataGridViewContentAlignment.TopCenter, true));
            DG.Columns.Add(Create_Grid_Column("Net Amount", "Net Amount", 135, true, DataGridViewContentAlignment.TopLeft, true));//false
            DG.Columns.Add(CreateChkBxGrd("", "", 80, true, DataGridViewContentAlignment.TopCenter, false, false, "checkbox"));
        }

        private DataGridViewCheckBoxColumn CreateChkBxGrd(string pname, string htext, int cwidth, Boolean visibility, DataGridViewContentAlignment Algin, bool IsReadOnly, bool Isfrozen, string columnType)
        {
            DataGridViewCheckBoxColumn Ckbox = new DataGridViewCheckBoxColumn();
            Ckbox.DataPropertyName = pname;
            Ckbox.HeaderText = htext;
            Ckbox.Name = pname;
            //Ckbox.DefaultCellStyle.ForeColor = Color.Black;
            //Ckbox.DefaultCellStyle.BackColor = Color.White;
            Ckbox.Visible = visibility;
            Ckbox.DefaultCellStyle.Alignment = Algin;
            Ckbox.Width = cwidth - 1;
            Ckbox.ReadOnly = IsReadOnly;
            Ckbox.Frozen = Isfrozen;
            return Ckbox;

        }

     

        private void AddDataToReqList(List<Billling> tests, object sender, EventArgs e)
        {
            try
            {

                foreach (Billling ts in tests)
                {
                    txtSupplierCode.Text = ts.VendorId;
                    txtSupplierName.Text = ts.VendorName;
                    txtstatus.Text = ts.intstatus.ToString();
                    if (ts.intstatus == 0)
                    {
                        txtHisaberKath.Text = "ম্যাটেরিয়্যালস ক্রয়";
                       // mGetBiiDetails(txtSupplierCode.Text, "", "", "6", 0);
                    }
                    else
                    {
                        //mGetBiiDetails(txtSupplierCode.Text, "", "", "6.1", 1);
                    }

                }
              

            }
            catch (Exception ex)
            {
                return;
            }
        }



        private void mGetBiiDetails(string strStoreType, string fdate, string tDate, string call, int intstaus)
        {
            int i = 0;
            objBill = accmSc.GetBiiList(strStoreType, fdate, tDate, call).ToList();
            if (objBill.Count > 0)
            {
                DG.Rows.Clear();
                DG.Rows.Add(objBill.Count);

                foreach (Billling inv in objBill)
                {
                    if (inv.bname != "")
                    {
                        txtSupplierNameBangla.Text = inv.bname;
                    }
                    else
                    {
                        txtSupplierNameBangla.Text = inv.VendorName;
                    }
                    DG[0, i].Value = inv.GmrNo;
                    DG[1, i].Value = inv.PoNo;
                    DG[2, i].Value = inv.VendorId;
                    DG[3, i].Value = inv.VendorName;
                    DG[4, i].Value = inv.PoDate;
                    DG[5, i].Value = inv.BillUniqueKey;

                    DG[6, i].Value = inv.BillAmount;
                    DG[7, i].Value = inv.dblTaxPer;
                    DG[8, i].Value = inv.dblTaxAmount;
                    DG[9, i].Value = inv.dblVatPer;
                    DG[10, i].Value = inv.dblVatAmount;

                    // DG[11, i].Value = (inv.BillAmount - inv.dblTaxAmount) + inv.dblVatAmount;
                    DG[11, i].Value = Math.Round((inv.BillAmount - (inv.dblTaxAmount + inv.dblVatAmount)), 0).ToString();
                    if (inv.intstatus == 0)
                    {
                        if (i % 2 == 0)
                        {
                            DG.Rows[i].DefaultCellStyle.BackColor = Color.Azure;
                        }
                        else
                        {
                            DG.Rows[i].DefaultCellStyle.BackColor = Color.Beige;
                        }
                        DG[9, i].Style.ForeColor = Color.Purple;
                        //DG[10, i].Style.BackColor = Color.Gray;
                        DG[12, i].Style.BackColor = Color.Gray;
                    }
                    else
                    {

                        DG.Rows[i].DefaultCellStyle.BackColor = Color.White;

                    }

                    //DG[8, i].Style.BackColor = Color.Yellow;
                    i = i + 1;

                }
                if (intstaus == 0)
                {
                    txtRemarks.Text = "হাসপাতালের জন্য ম্যাটেরিয়্যালস ক্রয় বাবদ " + txtSupplierNameBangla.Text + " কে ব্যাংকের মাধ্যমে  পরিশোধ করা হলো ";
                }
                else
                {
                    txtRemarks.Text = "হাসপাতালের জন্য মেডিসিন ক্রয় বাবদ " + txtSupplierNameBangla.Text + " কে ব্যাংকের মাধ্যমে  পরিশোধ করা হলো ";
                }
                DG.AllowUserToAddRows = false;

            }

        }
        private Billling PopulateBilling()
        {
            Billling objgroups = new Billling();
            EntryParameter ep = new EntryParameter();
            ep.EntryBy = Utility.UserId;
            ep.CompanyID = Utility.CompanyID;
            ep.LocationID = Utility.LocationID;
            ep.MachineID = Utility.MachineID;
            objgroups.EntryParameter = ep;
            return objgroups;
        }
        private void btnEdit_Click(object sender, EventArgs e)
        {
            string strGmarNo = "", strPoNo = "", strGmrDate = "", strSuppID = "", strInvoiceDate = "", strBillNo = "", strRemarks = "", strHisBerKath = "", strAgnstRefNo = "", strRefNo="";
            double dblBillAmount=0, dblTaxPer = 0, dblTaxAmount = 0, dblVatPer = 0, dblvatAmount = 0, dblnetAmount = 0;
            short k = 0;
           Billling objBillmas = this.PopulateBilling();

           if (txtdebitVoucherNo.Text != "")
           {
               strAgnstRefNo = txtdebitVoucherNo.Text;
           }
           else
           {
               strAgnstRefNo = "";
           }
           //if (strAgnstRefNo == "")
           //{
           //    strRefNo = accmSc.UpdateBillApprovedMaster(objBillmas);
           //}
           //else
           //{
           //    strRefNo = strAgnstRefNo;
           //}

           for (int i = 0; i < DG.Rows.Count; i++)
           {
               Billling objBill = this.PopulateBilling();
               if (Convert.ToBoolean(DG.Rows[i].Cells[12].Value) == true)
               {
                   strGmarNo = DG.Rows[i].Cells[0].Value.ToString();
                   strPoNo = DG.Rows[i].Cells[1].Value.ToString();
                   strSuppID = DG.Rows[i].Cells[2].Value.ToString();
                   strGmrDate = DG.Rows[i].Cells[4].Value.ToString();
                   if (DG[5, i].Value != null)
                   {
                       strBillNo = DG.Rows[i].Cells[5].Value.ToString();
                   }
                   else
                   {
                       strBillNo = "";
                   }
                 
                   strInvoiceDate = dteInvoiceDate.Text;
                   dblBillAmount = Convert.ToDouble(DG.Rows[i].Cells[6].Value.ToString());
                   dblTaxPer = Convert.ToDouble(DG.Rows[i].Cells[7].Value.ToString());
                   dblTaxAmount = Convert.ToDouble(DG.Rows[i].Cells[8].Value.ToString());
                   dblVatPer = Convert.ToDouble(DG.Rows[i].Cells[9].Value.ToString());
                   dblvatAmount = Convert.ToDouble(DG.Rows[i].Cells[10].Value.ToString());
                   dblnetAmount = Convert.ToDouble(DG.Rows[i].Cells[11].Value.ToString());
                   if (txtRemarks.Text != "")
                   {
                       strRemarks = txtRemarks.Text;
                   }
                   else
                   {
                       strRemarks = "";
                   }

                   if (txtHisaberKath.Text != "")
                   {
                       strHisBerKath = txtHisaberKath.Text;
                   }
                   else
                   {
                       strHisBerKath = "";
                   }



                   k = accmSc.UpdateBillApproved(txtBillPayNo.Text, strGmarNo, strPoNo, strSuppID, strGmrDate, strBillNo, strInvoiceDate,
                                                              dblBillAmount, strRemarks, strHisBerKath, objBill, dblTaxPer, dblTaxAmount, dblVatPer, dblvatAmount, dblnetAmount);
                   //DG.Rows.RemoveAt(i);

               }
           }
          // if (k == 1)
         //  {
            
               int dd = accmSc.UpdateBillApprovedMasters(txtBillPayNo.Text, Utility.UserId.ToString());
               if (dd == 1)
               {
                   MessageBox.Show("Bill approved successfully! Try again.");
               }
          // }
           

           DG.Rows.Clear();
           txtRemarks.Text = "";
           txtHisaberKath.Text = "";
           txtdebitVoucherNo.Text = "";
           txtSupplierCode.Text = "";
           txtSupplierName.Text = "";


        }

        private void txtHisaberKath_KeyPress(object sender, KeyPressEventArgs e)
        {
          if (e.KeyChar ==(char)Keys.Return)
          {
              txtRemarks.Focus();
          }
        }

        private void txtRemarks_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Return)
            {
                btnEdit.Focus();
            }
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            try
            {
                DG.Rows.Clear();
                frmSerach objfrm = new frmSerach();
                objfrm.onAddAllButtonClicked = new frmSerach.AddAllClick(AddDataToReqList);
                objfrm.ShowDialog();
            }
            catch (Exception ex )
            {

            }
     
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            frmInvoiceList objfrm = new frmInvoiceList();
           // objfrm.onAddAllButtonClicked = new frmInvoiceList.AddAllClick(AddDataToReqListEdit);
            objfrm.ShowDialog();
        }


        private void AddDataToReqListEdit(List<Billling> tests, object sender, EventArgs e)
        {
            try
            {

                foreach (Billling ts in tests)
                {
                    txtSupplierCode.Text = ts.VendorId;
                    txtSupplierName.Text = ts.VendorName;
                }

              //  mGetBiiDetailsEdit(txtSupplierCode.Text, "", "", "9");

            }
            catch (Exception ex)
            {
                return;
            }
        }




        private void mGetBiiDetailsEdit(string strStoreType, string fdate, string tDate, string call)
        {
            int i = 0;
            objBill = accmSc.GetBiiList(strStoreType, fdate, tDate, call).ToList();
            if (objBill.Count > 0)
            {
                DG.Rows.Clear();
                DG.Rows.Add(objBill.Count);

                foreach (Billling inv in objBill)
                {
                    DG[0, i].Value = inv.GmrNo;
                    DG[1, i].Value = inv.PoNo;
                    DG[2, i].Value = inv.VendorId;
                    DG[3, i].Value = inv.VendorName;
                    DG[4, i].Value = inv.PoDate;
                    DG[5, i].Value = inv.BillUniqueKey;

                    DG[6, i].Value = inv.BillAmount;
                    DG[7, i].Value = inv.dblTaxPer;
                    DG[8, i].Value = inv.dblTaxAmount;
                    DG[9, i].Value = inv.dblVatPer;
                    DG[10, i].Value = inv.dblVatAmount;

                   // DG[11, i].Value = (inv.BillAmount - inv.dblTaxAmount) + inv.dblVatAmount;

                    DG[11, i].Value = Math.Round((inv.BillAmount - (inv.dblTaxAmount + inv.dblVatAmount)), 0).ToString();


                    if (inv.intstatus == 0)
                    {
                        if (i % 2 == 0)
                        {
                            DG.Rows[i].DefaultCellStyle.BackColor = Color.Azure;
                        }
                        else
                        {
                            DG.Rows[i].DefaultCellStyle.BackColor = Color.Beige;
                        }
                        DG[9, i].Style.ForeColor = Color.Purple;
                        DG[10, i].Style.BackColor = Color.Gray;
                        DG[12, i].Style.BackColor = Color.Magenta;
                    }
                    else
                    {

                        DG.Rows[i].DefaultCellStyle.BackColor = Color.White;

                    }

                    //DG[8, i].Style.BackColor = Color.Yellow;
                    i = i + 1;

                }
                DG.AllowUserToAddRows = false;

            }

        }

        private void btndrNo_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtSupplierCode.Text =="")
                {
                    return;
                }
               
                frmPaymentNo objfrm = new frmPaymentNo();
                objfrm.where = txtSupplierCode.Text;
                objfrm.strIndex = txtstatus.Text.ToString();
                objfrm.onAddAllButtonClicked = new frmPaymentNo.AddAllClick(AddDataToReqListpayment);
              
                objfrm.ShowDialog();
            }
            catch (Exception ex)
            {

            }
        }
        private void AddDataToReqListpayment(List<Billling> tests, object sender, EventArgs e)
        {
            try
            {

                foreach (Billling ts in tests)
                {
                    txtdebitVoucherNo.Text = ts.paymentno;

                }


            }
            catch (Exception ex)
            {
                return;
            }
        }

        private void pnlMain_Paint(object sender, PaintEventArgs e){

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {

            if (txtBillPayNo.Text != "")
            {
                int dd = accmSc.UpdateBillCancelMasters(txtBillPayNo.Text, Utility.UserId.ToString());
                if (dd == 1)
                {
                    MessageBox.Show("Bill canceled successfully! Try again.");
                }
            }
        }

        private void DG_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            double bill_amt = 0;
                //Convert.ToDouble(DG.CurrentRow.Cells[6].Value);
            double tax_per = 0;
                //Convert.ToDouble(DG.CurrentRow.Cells[7].Value);
            double tax_amt = 0;
                //Convert.ToDouble(DG.CurrentRow.Cells[8].Value);
            double vat_per = 0;
                //Convert.ToDouble(DG.CurrentRow.Cells[9].Value);
            double vat_amt = 0;
                //Convert.ToDouble(DG.CurrentRow.Cells[10].Value);
            double net_amt = 0;
                //Convert.ToDouble(DG.CurrentRow.Cells[11].Value);
            if (e.ColumnIndex == 6)
            {
                bill_amt = Convert.ToDouble(DG.CurrentRow.Cells[6].Value);
                tax_per = Convert.ToDouble(DG.CurrentRow.Cells[7].Value);
                vat_per = Convert.ToDouble(DG.CurrentRow.Cells[9].Value);
          
                tax_amt = ((bill_amt * tax_per)/100);
                DG.CurrentRow.Cells[8].Value =  tax_amt;
                vat_amt = ((bill_amt * vat_per)/100) ;
               DG.CurrentRow.Cells[10].Value =  vat_amt;
               net_amt = (bill_amt - tax_amt - vat_amt);
               DG.CurrentRow.Cells[11].Value = net_amt;

            }
            else if (e.ColumnIndex == 7) {

                bill_amt = Convert.ToDouble(DG.CurrentRow.Cells[6].Value);
                tax_per = Convert.ToDouble(DG.CurrentRow.Cells[7].Value);
                vat_per = Convert.ToDouble(DG.CurrentRow.Cells[9].Value);

                tax_amt = ((bill_amt * tax_per) / 100);
                DG.CurrentRow.Cells[8].Value = tax_amt;
                vat_amt = ((bill_amt * vat_per) / 100);
                DG.CurrentRow.Cells[10].Value = vat_amt;
                net_amt = (bill_amt - tax_amt - vat_amt);
                DG.CurrentRow.Cells[11].Value = net_amt;
            }
            else if (e.ColumnIndex == 8) {

                tax_amt = Convert.ToDouble(DG.CurrentRow.Cells[8].Value);
                bill_amt = Convert.ToDouble(DG.CurrentRow.Cells[6].Value);
                tax_per =  Math.Round( ((tax_amt / bill_amt) * 100),2);
                DG.CurrentRow.Cells[7].Value = tax_per;
                  
                vat_per = Convert.ToDouble(DG.CurrentRow.Cells[9].Value);
                 
               
                DG.CurrentRow.Cells[8].Value = tax_amt;
                vat_amt = Convert.ToDouble(DG.CurrentRow.Cells[10].Value);
                DG.CurrentRow.Cells[10].Value = vat_amt;
                net_amt = (bill_amt - tax_amt - vat_amt);
                DG.CurrentRow.Cells[11].Value = net_amt;
            }
            else if (e.ColumnIndex == 9) {

                bill_amt = Convert.ToDouble(DG.CurrentRow.Cells[6].Value);
                tax_per = Convert.ToDouble(DG.CurrentRow.Cells[7].Value);
                vat_per = Convert.ToDouble(DG.CurrentRow.Cells[9].Value);

                tax_amt = ((bill_amt * tax_per) / 100);
                DG.CurrentRow.Cells[8].Value = tax_amt;
                vat_amt = ((bill_amt * vat_per) / 100);
                DG.CurrentRow.Cells[10].Value = vat_amt;
                net_amt = (bill_amt - tax_amt - vat_amt);
                DG.CurrentRow.Cells[11].Value = net_amt;
            }
            else if (e.ColumnIndex == 10) {
                bill_amt = Convert.ToDouble(DG.CurrentRow.Cells[6].Value);
                tax_per = Convert.ToDouble(DG.CurrentRow.Cells[7].Value);
           
                tax_amt = ((bill_amt * tax_per) / 100);
                vat_amt = Convert.ToDouble(DG.CurrentRow.Cells[10].Value);
              

                vat_per = Math.Round( ((vat_amt / bill_amt) * 100),2);
               


                DG.CurrentRow.Cells[8].Value = tax_amt;
              
                net_amt = (bill_amt - tax_amt - vat_amt);
                DG.CurrentRow.Cells[11].Value = net_amt;
            
            }
        }
      

        //private void Validation()
        //{
        //    //double bill_amt = Convert.ToDouble(DG.CurrentRow.Cells[6].Value);
        //    //double tax_per = Convert.ToDouble(DG.CurrentRow.Cells[7].Value);
        //    //double tax_amt = Convert.ToDouble(DG.CurrentRow.Cells[8].Value);
        //    //double vat_per = Convert.ToDouble(DG.CurrentRow.Cells[9].Value);
        //    //double vat_amt = Convert.ToDouble(DG.CurrentRow.Cells[10].Value);
        //    //double net_amt = Convert.ToDouble(DG.CurrentRow.Cells[11].Value);



        //}






    }
}
