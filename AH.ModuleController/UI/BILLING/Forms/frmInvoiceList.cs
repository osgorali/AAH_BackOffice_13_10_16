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
using AH.ModuleController.UI.BILLING.Reports.Viewer;


namespace AH.ModuleController.UI.BILLING.Forms
{
    public partial class frmInvoiceList : AH.Shared.UI.frmSmartFormStandard
    {
        AccountsMSSR.ACCMSWSClient accmSc = new AccountsMSSR.ACCMSWSClient();

        public delegate void AddAllClick(List<Billling> items, object sender, EventArgs e);
        public AddAllClick onAddAllButtonClicked;
        public frmInvoiceList()
        {
            InitializeComponent();
        }
        public string strStoreType { get; set; }
        public string fdate { get; set; }
        public string tDate { get; set; }
        List<Billling> objBill;
        private void frmInvoiceList_Load(object sender, EventArgs e)
        {
            FormatData(DG);
            if (radInventory.Checked == true)
            {
                mGetBiiDetails(strStoreType, fdate, tDate, "8");
            }
            else
            {
                mGetBiiDetails(strStoreType, fdate, tDate, "8.1");
            }
        
        }
        private DataGridViewTextBoxColumn Create_Grid_Column(string pname, string htext, int cwidth, Boolean true_false, DataGridViewContentAlignment Align,
                                                        Boolean read_only)
        {
            DataGridViewTextBoxColumn col0 = new DataGridViewTextBoxColumn();
            col0.DataPropertyName = pname;
            col0.HeaderText = htext;
            col0.DefaultCellStyle.ForeColor = Color.Black;
            col0.DefaultCellStyle.BackColor = Color.White;
            col0.Visible = true_false;
            col0.DefaultCellStyle.Alignment = Align;
            col0.Width = cwidth;
            col0.ReadOnly = read_only;
            return col0;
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
        private void FormatData(DataGridView dtv)
        {
            DG.RowTemplate.Height = 30;
            DG.DefaultCellStyle.Font = new Font("Tahoma", 10);
            DG.Columns.Add(Create_Grid_Column("Invoice No", "Invoice No", 150, true, DataGridViewContentAlignment.TopLeft, true));
            DG.Columns.Add(Create_Grid_Column("Vendor Code", "Ledger Code", 150, false, DataGridViewContentAlignment.TopLeft, false));//false
            DG.Columns.Add(Create_Grid_Column("Vendor Name", "Vendor Name", 500, true, DataGridViewContentAlignment.TopLeft, true));//false
            DG.Columns.Add(CreateChkBxGrd("Payment", "Payment", 80, true, DataGridViewContentAlignment.TopCenter, false, false, "checkbox"));//4
            DG.Columns.Add(CreateChkBxGrd("Head Office", "Head Office", 80, true, DataGridViewContentAlignment.TopCenter, false, false, "checkbox"));//5
            DG.Columns.Add(CreateChkBxGrd("Un-Paid", "Un-Paid", 80, true, DataGridViewContentAlignment.TopCenter, false, false, "checkbox"));//6

            DG.Columns.Add(Create_Grid_Column_button("Print", "Print", "Print", 60, true, DataGridViewContentAlignment.TopCenter, true));
            //DG.Columns.Add(Create_Grid_Column_button("Show", "Show", "Show", 60, true, DataGridViewContentAlignment.TopCenter, true));
            DG.Columns.Add(Create_Grid_Column("Gmr No", "Gmr No", 150, false, DataGridViewContentAlignment.TopLeft, false));
            DG.Columns.Add(Create_Grid_Column("Po No", "Invoice No", 150, false, DataGridViewContentAlignment.TopLeft, false));
            DG.Columns.Add(Create_Grid_Column_button("Det.", "Show", "Show", 60, true, DataGridViewContentAlignment.TopCenter, true));
            DG.Columns.Add(Create_Grid_Column_button("Chacked", "Chacked", "Chacked", 80, true, DataGridViewContentAlignment.TopCenter, true));
        }

        public DataGridViewButtonColumn Create_Grid_Column_button(string pname, string htext, string btext, int cwidth, Boolean true_false,
                                                               DataGridViewContentAlignment Align, Boolean read_only)
        {
            DataGridViewButtonColumn col0 = new DataGridViewButtonColumn();
            col0.DataPropertyName = pname;
            col0.HeaderText = htext;
            col0.Text = btext;
            col0.DataPropertyName = btext;
            col0.DefaultCellStyle.ForeColor = Color.Red;
            col0.DefaultCellStyle.BackColor = Color.White;
            col0.Visible = true_false;
            col0.DefaultCellStyle.Alignment = Align;
            col0.Width = cwidth;
            col0.ReadOnly = read_only;
            return col0;
        }

        private void mGetBiiDetails(string strStoreType, string fdate, string tDate, string call)
        {
            int i = 0;
            objBill = accmSc.GetBiiList(strStoreType, fdate, tDate, call).ToList();
            if (objBill.Count > 0)
            {
                DG.Rows.Clear();
                DG.Rows.Add(objBill.Count);

                foreach (Billling inv in objBill)
                {
                    DG[0, i].Value = inv.BillUniqueKey;
                    DG[1, i].Value = inv.VendorId;
                    DG[2, i].Value = inv.VendorName;
                    if (inv.intPaymentStatus == 1)
                    {
                        Convert.ToBoolean(DG.Rows[i].Cells[3].Value = true);
                        Convert.ToBoolean(DG.Rows[i].Cells[4].Value = true);
                        Convert.ToBoolean(DG.Rows[i].Cells[5].Value = true);
                    }
                    else
                    {
                        Convert.ToBoolean(DG.Rows[i].Cells[3].Value = false);
                    }
                    if (inv.intPaymentStatus == 7)
                    {
                        Convert.ToBoolean(DG.Rows[i].Cells[4].Value = true);
                    }
                   
                    if (inv.intPaymentStatus == 8)
                    {
                        Convert.ToBoolean(DG.Rows[i].Cells[5].Value = true);
                    }
                   

                    DG[6, i].Value = "Print";
                    DG[7, i].Value = inv.GmrNo;
                    DG[8, i].Value = inv.PoNo ;

                    DG[10, i].Value = inv.stroreType;

                    if (inv.intstatus == 0)
                    {
                        if (i % 2 == 0)
                        {
                            DG.Rows[i].DefaultCellStyle.BackColor = Color.Aqua;
                        }
                        else
                        {
                            DG.Rows[i].DefaultCellStyle.BackColor = Color.Beige;
                        }
                        DG[3, i].Style.BackColor = Color.Yellow;
                    }
                    else
                    {

                        DG.Rows[i].DefaultCellStyle.BackColor = Color.White;

                    }

                    //DG[6,i].Style.te .Name = "Go";
                    i = i + 1;
                }
                DG.AllowUserToAddRows = false;
            }
            DG.AllowUserToAddRows = false;

        }

        private void DG_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
           
            
            if (e.ColumnIndex == 6)
            {
                //if (onAddAllButtonClicked != null)
                //    onAddAllButtonClicked(GetSelectedItem(e.RowIndex), sender, e);
                //this.Dispose();
                //if (DG.CurrentRow.Cells[10].Value.ToString().Trim() != "Checked") { MessageBox.Show("This bill has no checked! Please try another."); return; }
              //  if (DG.CurrentRow.Cells[e.ColumnIndex].Value.ToString().Trim() == "Canceled") { MessageBox.Show("This bill already you have checked! Please try another."); return; }
                if (radInventory.Checked == true)
                {
                    frmReportViewer objfrm = new frmReportViewer();
                    objfrm.selector = ViewerSelector.DebitVoucher;
                    objfrm.strFromDate = "";
                    objfrm.strToDate = "";
                    objfrm.strCall = "Debit";
                    objfrm.Where = DG.Rows[e.RowIndex].Cells[0].Value.ToString();
                    objfrm.ShowDialog();
                }
                else
                {
                    frmReportViewer objfrm = new frmReportViewer();
                    objfrm.selector = ViewerSelector.DebitVoucher;
                    objfrm.strFromDate = "";
                    objfrm.strToDate = "";
                    objfrm.strCall = "DebitNew";
                    objfrm.Where = DG.Rows[e.RowIndex].Cells[0].Value.ToString();
                    objfrm.ShowDialog();
                }
            }
            if (e.ColumnIndex == 9)
            {
                int inttype = 0, intprocess = 0;
                if (radInventory.Checked == true)
                {
                    inttype = 0;
                }
                else
                {
                    inttype = 1;
                }
                 intprocess = 1;
                frmReportViewer objfrm = new frmReportViewer();
                objfrm.selector = ViewerSelector.SupplierDetails;
                objfrm.strFromDate = "";
                objfrm.strToDate = "";
                objfrm.strSupplierCode = "";
                objfrm.Where = DG.Rows[e.RowIndex].Cells[0].Value.ToString();
                objfrm.intSelection = inttype;
                objfrm.intProcess = intprocess;
                objfrm.ShowDialog();
            }
            if (e.ColumnIndex == 10)
            {
                int inttype = 0, intprocess = 0;
                if (radInventory.Checked == true)
                {
                    inttype = 0;
                }
                else
                {
                    inttype = 1;
                }
                intprocess = 1;
                if (DG.CurrentRow.Cells[e.ColumnIndex].Value.ToString().Trim() == "Checked") { MessageBox.Show("This bill already you have checked! Please try another."); return; }
                if (DG.CurrentRow.Cells[e.ColumnIndex].Value.ToString().Trim() == "Canceled") { MessageBox.Show("This bill already you have canceled! Please try another."); return; }
                frm_bill_checked_by_Latest objfrm = new frm_bill_checked_by_Latest();
               
                objfrm.Where = DG.Rows[e.RowIndex].Cells[0].Value.ToString();
                objfrm.inttype = inttype;
                objfrm.intprocess = intprocess;
                objfrm.ShowDialog();
            }

            if (e.ColumnIndex == 0 || e.ColumnIndex == 2)
            {

                try
                {
                    if (radInventory.Checked == true)
                    {


                        groupBox2.Visible = true;
                        List<Billling> objfrm = accmSc.GetbangnaNameafterPpayment("Inv", DG.Rows[e.RowIndex].Cells[0].Value.ToString()).ToList();
                        if (objfrm.Count > 0)
                        {
                            txtPrevi.Text = objfrm[0].VendorName.ToString();
                            txtCorre.Text = " হাসপাতালের জন্য ম্যাটেরিয়ালস ক্রয় বাবদ " + objfrm[0].bname + " কে ব্যাংকের মাধ্যমে পরিশোধ করা হলো ";
                            txtKey.Text = DG.Rows[e.RowIndex].Cells[0].Value.ToString();
                        }
                    }
                    else
                    {
                        groupBox2.Visible = true;
                        List<Billling> objfrm = accmSc.GetbangnaNameafterPpayment("Phar", DG.Rows[e.RowIndex].Cells[0].Value.ToString()).ToList();
                        if (objfrm.Count > 0)
                        {
                            txtPrevi.Text = objfrm[0].VendorName.ToString();
                            txtCorre.Text = "হাসপাতালের জন্য মেডিসিন ক্রয় বাবদ " + objfrm[0].bname + " কে ব্যাংকের মাধ্যমে  পরিশোধ করা হলো ";
                            txtKey.Text = DG.Rows[e.RowIndex].Cells[0].Value.ToString();
                        }
                    }

                }
                catch (Exception ex)
                {

                }

            }



        }

        private List<Billling> GetSelectedItem(int col)
        {
            List<Billling> items = new List<Billling>();
            Billling itm = new Billling();
            itm.BillUniqueKey = DG[0, col].Value.ToString();
            itm.VendorId = DG[1, col].Value.ToString();
            itm.VendorName = DG[2, col].Value.ToString();
            items.Add(itm);
            return items;
        }

        private void txtSearch_KeyUp(object sender, KeyEventArgs e)
        {
            SearchListViewCode(objBill, txtSearch.Text);
        }


        private void SearchListViewCode(IEnumerable<Billling> tests, string searchString = "")
        {
            IEnumerable<Billling> query;
           
            if (searchString != "")
            {

                if (lblSearch.Text == "Invoice No:")
                {
                    query = tests.Where(x => x.BillUniqueKey.ToLower().Trim().Contains(searchString.ToLower().Trim()));
                }
                else
                {
                    query = tests.Where(x => x.VendorName.ToLower().Trim().Contains(searchString.ToLower().Trim()));
                }
            }
            else
            {
                query = tests;
            }
           
           


            DG.Rows.Clear();
            int i = 0;
            try
            {

               foreach (Billling inv in query)
                {
                    DG.Rows.Add(1);
                    DG[0, i].Value = inv.BillUniqueKey;
                    DG[1, i].Value = inv.VendorId;
                    DG[2, i].Value = inv.VendorName;
                    if (inv.intPaymentStatus == 1)
                    {
                        Convert.ToBoolean(DG.Rows[i].Cells[3].Value = true);
                        Convert.ToBoolean(DG.Rows[i].Cells[4].Value = true);
                        Convert.ToBoolean(DG.Rows[i].Cells[5].Value = true);
                    }
                    else
                    {
                        Convert.ToBoolean(DG.Rows[i].Cells[3].Value = false);
                    }
                    if (inv.intPaymentStatus == 7)
                    {
                        Convert.ToBoolean(DG.Rows[i].Cells[4].Value = true);
                    }

                    if (inv.intPaymentStatus == 8)
                    {
                        Convert.ToBoolean(DG.Rows[i].Cells[5].Value = true);
                    }


                    DG[6, i].Value = "Print";
                    DG[7, i].Value = inv.GmrNo;
                    DG[8, i].Value = inv.PoNo;
                
                    DG[10, i].Value = inv.stroreType;
                    if (inv.intstatus == 0)
                    {
                        if (i % 2 == 0)
                        {
                            DG.Rows[i].DefaultCellStyle.BackColor = Color.Aqua;
                        }
                        else
                        {
                            DG.Rows[i].DefaultCellStyle.BackColor = Color.Beige;
                        }
                        DG[3, i].Style.BackColor = Color.Yellow;
                    }
                    else
                    {

                        DG.Rows[i].DefaultCellStyle.BackColor = Color.White;

                    }


                    //DG[6,i].Style.te .Name = "Go";
                    i = i + 1;
                }
                DG.AllowUserToAddRows = false;


            }

            catch (Exception ex)
            {

            }

        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
           
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            long lngcount = 0;
            int i = 0;
            if (this.DG.SelectedRows.Count > 0)
            {
                //MessageBox.Show(this.DG.SelectedRows[0].Index.ToString());
                i = Convert.ToInt32(this.DG.SelectedRows[0].Index.ToString());
                string strRefNo="", strgmrno="", strpono="";
                strRefNo = DG.Rows[i].Cells[0].Value.ToString();
                List<Billling> objbill=accmSc.GetPaymentVoucherfromUniq(strRefNo).ToList();
                foreach (Billling oo in objbill)
                {
                    strgmrno = oo.GmrNo;
                    strpono = oo.PoNo;
                    if (Convert.ToBoolean(DG.Rows[i].Cells[3].Value) == true)
                    {
                        //string strgmrno = DG.Rows[i].Cells[7].Value.ToString();
                        //string strpono = DG.Rows[i].Cells[8].Value.ToString();

                       
                        short k = accmSc.UpdateSupplierStatus(strRefNo, strgmrno, strpono, 1); //''4 -dash board payment 1 approved payment
                        lngcount += 1;
                    }
                    else
                    {
                        if (Convert.ToBoolean(DG.Rows[i].Cells[4].Value) == true)
                        {
                           
                            //string strgmrno = DG.Rows[i].Cells[7].Value.ToString();
                            //string strpono = DG.Rows[i].Cells[8].Value.ToString();
                            short k = accmSc.UpdateSupplierStatus(strRefNo, strgmrno, strpono, 7);
                        }
                        if (Convert.ToBoolean(DG.Rows[i].Cells[5].Value) == true)
                        {
                            
                            //string strgmrno = DG.Rows[i].Cells[7].Value.ToString();
                            //string strpono = DG.Rows[i].Cells[8].Value.ToString();
                            short k = accmSc.UpdateSupplierStatus(strRefNo, strgmrno, strpono, 8);
                        }


                    }
                }

                
            }          

            //for (int i = 0; i < DG.Rows.Count; i++)
            //{
            //    if (Convert.ToBoolean(DG.Rows[i].Cells[3].Value) == true )
            //    {
            //        string strRefNo = DG.Rows[i].Cells[0].Value.ToString();
            //        string strgmrno = DG.Rows[i].Cells[7].Value.ToString();
            //        string strpono = DG.Rows[i].Cells[8].Value.ToString();

            //        short k = accmSc.UpdateSupplierStatus(strRefNo,strgmrno,strpono,1); //''4 -dash board payment 1 approved payment
            //        lngcount += 1;
            //    }
            //    else 
            //    {
            //        if (Convert.ToBoolean(DG.Rows[i].Cells[4].Value) == true)
            //        {
            //            string strRefNo = DG.Rows[i].Cells[0].Value.ToString();
            //            string strgmrno = DG.Rows[i].Cells[7].Value.ToString();
            //            string strpono = DG.Rows[i].Cells[8].Value.ToString();
            //            short k = accmSc.UpdateSupplierStatus(strRefNo, strgmrno, strpono, 7);
            //        }
            //        if (Convert.ToBoolean(DG.Rows[i].Cells[5].Value) == true)
            //        {
            //            string strRefNo = DG.Rows[i].Cells[0].Value.ToString();
            //            string strgmrno = DG.Rows[i].Cells[7].Value.ToString();
            //            string strpono = DG.Rows[i].Cells[8].Value.ToString();
            //            short k = accmSc.UpdateSupplierStatus(strRefNo, strgmrno, strpono, 8);
            //        }


            //    }
                   
                 //lngcount += 1;
            //}

            MessageBox.Show(" Records Update Successfully...");


        }

        private void DG_DoubleClick(object sender, EventArgs e)
        {
            //if (e.ColumnIndex == 4)
            //{
                //if (onAddAllButtonClicked != null)
                //    onAddAllButtonClicked(GetSelectedItem(e.RowIndex), sender, e);
                //this.Dispose();

                frmReportViewer objfrm = new frmReportViewer();
                //objfrm.selector = ViewerSelector.DebitVoucher;
                //objfrm.strFromDate = "";
                //objfrm.strToDate = "";
                //objfrm.Where = DG.CurrentCell.RowIndex.ToString();
                //objfrm.ShowDialog();
            //}
        }

        private void radPharmacy_Click(object sender, EventArgs e)
        {
           
                mGetBiiDetails(strStoreType, fdate, tDate, "8.1");
           
        }

        private void radInventory_Click(object sender, EventArgs e)
        {
            mGetBiiDetails(strStoreType, fdate, tDate, "8");
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {

        }

        private void DG_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 0 )
            {
                lblSearch.Text = "Invoice No:";
            }
            else
            {
                lblSearch.Text = "Supplier Name:";
            }

            txtSearch.Focus();

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtKey.Text != "")
            {
                short i = accmSc.UpdateBanglaAfterPayment(txtCorre.Text.ToString(), txtKey.Text.ToString());
                MessageBox.Show("Correction Success..");
            }

        }

        private void btnPayment_Click(object sender, EventArgs e)
        {
            long lngcount = 0;
            string strRefNo = "", strgmrno = "", strpono = "";
            if (radInventory.Checked == true)
            {

                for (int i = 0; i < DG.Rows.Count; i++)
                {
                    if (Convert.ToBoolean(DG.Rows[i].Cells[3].Value) == true)
                    {
                        List<Billling> objinvms = accmSc.GetBiiList(DG.Rows[i].Cells[0].Value.ToString(), fdate, tDate, "25").ToList();
                        if (objinvms.Count > 0)
                        {
                            strgmrno = objinvms[0].GmrNo.ToString();
                            strpono = objinvms[0].PoNo.ToString();

                            short k = accmSc.UpdateSupplierStatus(strRefNo, strgmrno, strpono, 0);
                            lngcount += 1;
                        }

                    }

                }
            }
            else
            {

                for (int i = 0; i < DG.Rows.Count; i++)
                {
                    if (Convert.ToBoolean(DG.Rows[i].Cells[3].Value) == true)
                    {
                        List<Billling> objinvms = accmSc.GetBiiList(DG.Rows[i].Cells[0].Value.ToString(), fdate, tDate, "26").ToList();
                        if (objinvms.Count > 0)
                        {
                            strgmrno = objinvms[0].GmrNo.ToString();
                            strpono = objinvms[0].PoNo.ToString();

                            short k = accmSc.UpdateSupplierStatus(strRefNo, strgmrno, strpono, 0);
                            lngcount += 1;
                        }

                    }

                }
            }

            MessageBox.Show(lngcount + " Records Update Successfully...");
        }

        private void pnlMain_Paint(object sender, PaintEventArgs e)
        {

        }

    }
}
