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
    public partial class frmBillProcessApproved : AH.Shared.UI.frmSmartFormStandard
    {
          AccountsMSSR.ACCMSWSClient accmSc = new AccountsMSSR.ACCMSWSClient();
        public frmBillProcessApproved()
        {
            InitializeComponent();
        }
         List<Billling> objBill;
        private void frmBillProcessApproved_Load(object sender, EventArgs e)
        {
            FormatData(DG);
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
            DG.Columns.Add(Create_Grid_Column("Bill Amount", "Bill Amount", 135, true, DataGridViewContentAlignment.TopLeft, true));//false
            DG.Columns.Add(Create_Grid_Column("Tax(%)", "Tax(%)", 100, true, DataGridViewContentAlignment.TopLeft, true));//false
            DG.Columns.Add(Create_Grid_Column("Tax amount", "Tax Amount", 100, true, DataGridViewContentAlignment.TopLeft, true));//false
            DG.Columns.Add(Create_Grid_Column("vat (%)", "Vat (%)", 100, true, DataGridViewContentAlignment.TopLeft, true));//false
            DG.Columns.Add(Create_Grid_Column("VatAmount", "Vat Amount", 95, true, DataGridViewContentAlignment.TopLeft, true));//false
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
                        mGetBiiDetails(txtSupplierCode.Text, "", "", "6", 0);
                    }
                    else
                    {
                        mGetBiiDetails(txtSupplierCode.Text, "", "", "6.1", 1);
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
            objgroups.other_remarks = txt_other_remarks.Text;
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
           if (strAgnstRefNo == "")
           {
               strRefNo = accmSc.InsertBillApprovedMaster(objBillmas);
           }
           else
           {
               strRefNo = strAgnstRefNo;
           }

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



                   k = accmSc.InsertBillApproved(strRefNo, strGmarNo, strPoNo, strSuppID, strGmrDate, strBillNo, strInvoiceDate,
                                                              dblBillAmount, strRemarks, strHisBerKath, objBill, dblTaxPer, dblTaxAmount, dblVatPer, dblvatAmount, dblnetAmount);
                   //DG.Rows.RemoveAt(i);

               }
           }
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

                mGetBiiDetailsEdit(txtSupplierCode.Text, "", "", "9");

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








    }
}
