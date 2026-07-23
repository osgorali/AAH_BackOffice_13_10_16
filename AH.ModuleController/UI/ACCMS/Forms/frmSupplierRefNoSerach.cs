using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AH.ModuleController.AccountsMSSR;
using AH.DUtility;
using AH.ModuleController.UI.ACCMS.Reports.Viewer;

namespace AH.ModuleController.UI.ACCMS.Forms
{
    public partial class frmSupplierRefNoSerach : AH.Shared.UI.frmSmartFormStandard
    {
        AccountsMSSR.ACCMSWSClient accmSc = new AccountsMSSR.ACCMSWSClient();
        public string gstrSupplierName ;
        public string gstrSupplierCode;
        public string gstrcodeallocation;
        public string gstrRefNo;
        string paymentstring = "";
        public int intVoucherType { get; set; }
        private double mdblDebit;
        private double mdblCredit;
        private int intPos { set; get; }
        private long lngPos;
        public const string gcMaskDate = "  /  /";
        public string strVoucherNo { get; set; }
        public int intMode { get; set; }
        public string VoucherNo { get; set; }
        public string Postvoucher { get; set; }
        DateTime dteFinancialyearform, dteFinancialyearTo;


        List<Ledgers> objldr;
        List<Ledgers> objSupp;
        public frmSupplierRefNoSerach()
        {
            InitializeComponent();
        }

        private void mAddDetails()
        {
            try
            {

                if (cboVoucherMode.Text == "")
                {
                    MessageBox.Show(Utility.getFMS(cboVoucherMode.Name) + Utility.Req, Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cboVoucherMode.Focus();
                }
                else
                {

                    if (cboVoucherMode.Text == "Cash Payment")
                    {
                        intVoucherType = 1;
                    }
                    else if (cboVoucherMode.Text == "Cash Receipt")
                    {
                        intVoucherType = 2;
                    }
                    else if (cboVoucherMode.Text == "Journal")
                    {
                        intVoucherType = 3;
                    }
                    else if (cboVoucherMode.Text == "Contra")
                    {
                        intVoucherType = 4;
                    }
                    else if (cboVoucherMode.Text == "Bank Payment")
                    {
                        intVoucherType = 1;
                    }
                    else if (cboVoucherMode.Text == "Bank Receipt")
                    {
                        intVoucherType = 2;
                    }

                    frmLabel.Text = GetVoucherName(intVoucherType);
                    cboDrCr.Text = "Cr";
                    if (intVoucherType == (int)Utility.VoucherType.vtContra)
                    {
                        GetLedgersNameCr();
                    }
                    else if (intVoucherType == (int)Utility.VoucherType.vtJournal)
                    {
                        GetLedgers();
                    }
                    else
                    {
                        GetLedgersNameCr();
                        GetLedgersNameJVDr();
                    }

                    if (strVoucherNo != "")
                    {
                        List<VoucherTransaction> Voucher = accmSc.GetdisplayvoucherDetails(strVoucherNo, intVoucherType).ToList();
                        foreach (VoucherTransaction vstr in Voucher)
                        {
                            GetVoucherDisplay(vstr);
                        }
                        CalculateTotal();
                    }
                   
                    txtDrAmount.Text = "0";
                    txtCrAmount.Text = "0";
                    txtVoucherNo.Text = "";
                    txtsuppAmount.Text = "";
                    txtSuppCode.Text = "";
                    txtSuppName.Text = "";
                    dteVoucherDate.Text = "";
                    dteVoucherDate.Focus();
                }
            }

            catch (System.ServiceModel.CommunicationException commp)
            {
                MessageBox.Show(Utility.CommunicationErrorMsg, Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }

        private void GetVoucherDisplay(VoucherTransaction vouchertran)
        {
            txtVoucherNo.Text = vouchertran.strRefNo;
            dteVoucherDate.Text = vouchertran.strVoucherDate;
            //cboBranchName.Text = vouchertran.strBranchName;
            txtNarration.Text = vouchertran.strNarration;
            ListViewItem lvi = new ListViewItem();
            lvi.Text = vouchertran.strLedgerName;
            lvi.SubItems.Add(vouchertran.strSingleNarration);
            lvi.SubItems.Add(vouchertran.strChequeNo.ToString());
            lvi.SubItems.Add(vouchertran.strChequedate.ToString());

            lvi.SubItems.Add(vouchertran.strDrawnon.ToString());
            lvi.SubItems.Add(vouchertran.dblDebitamount.ToString());
            lvi.SubItems.Add(vouchertran.dblCreditAmount.ToString());
            lvi.SubItems.Add(vouchertran.strDrCr);
            lvwVoucher.Items.Add(lvi);
        }

        private void GetLedgers()
        {
            DGLedger.Rows.Clear();
            objldr = accmSc.GetAllLedgers().ToList();
            int i = objldr.Count();
            int j = 0;
            if (i > 0)
            {
                DGLedger.Rows.Add(i);
                foreach (Ledgers ldr in objldr)
                {
                    DGLedger.Rows[j].Cells[0].Value = ldr.CodeAllocation;
                    DGLedger.Rows[j].Cells[1].Value = ldr.strLedgerName;
                    //DGLedger.Rows[j].Cells[2].Value = ldr.strLedgerCode;
                    j = j + 1;
                }
                DGLedger.AllowUserToAddRows = false;
            }

        }



        private static string GetVoucherName(int intVoucherType)
        {
            string strVoucherName = "";
            if (intVoucherType == (int)Utility.VoucherType.vtPayment)
            {
                strVoucherName = "Payment Voucher";
            }
            else if (intVoucherType == (int)Utility.VoucherType.vtReceipt)
            {
                strVoucherName = "Receipt Voucher";
            }
            else if (intVoucherType == (int)Utility.VoucherType.vtJournal)
            {
                strVoucherName = "Journal Voucher";
            }
            else if (intVoucherType == (int)Utility.VoucherType.vtContra)
            {
                strVoucherName = "Contra Voucher";
            }
            return strVoucherName.ToString();
        }
      


        private void GetLedgersNameJVDr()
        {

            DGSupplier.Rows.Clear();
            objSupp = accmSc.GetLedgerNameJVDr().ToList();
            int i = objSupp.Count();
            int j = 0;
            if (i > 0)
            {
                foreach (Ledgers ldr in objSupp)
                {
                    DGSupplier.Rows.Add(1);
                    DGSupplier.Rows[j].Cells[0].Value = ldr.CodeAllocation;
                    DGSupplier.Rows[j].Cells[1].Value = ldr.strLedgerName;
                    DGSupplier.Rows[j].Cells[2].Value = ldr.strLedgerCode;
                    j = j + 1;
                }
                DGSupplier.AllowUserToAddRows = false;
            }

        }



        private void GetLedgersNameCr()
        {

            DGLedger.Rows.Clear();
            objldr = accmSc.GetLedgersNameCr().ToList();
            int i = objldr.Count();
            int j = 0;
            if (i > 0)
            {
                DGLedger.Rows.Add(i);
                foreach (Ledgers ldr in objldr)
                {
                    DGLedger.Rows[j].Cells[0].Value = ldr.strLedgerCode;
                    DGLedger.Rows[j].Cells[1].Value = ldr.strLedgerName;
                    //DGLedger.Rows[j].Cells[2].Value = ldr.strLedgerCode;
                    j = j + 1;
                }
                DGLedger.AllowUserToAddRows = false;
            }

        }
        private void CalculateTotal()
        {
            double DrAmount = 0, CrAmount = 0;
            mdblDebit = 0;
            mdblCredit = 0;
            foreach (ListViewItem lstItem in lvwVoucher.Items) // sum from listOpening as list View
            {
                DrAmount = DrAmount + double.Parse(lstItem.SubItems[5].Text); // Columns 5
                CrAmount = CrAmount + double.Parse(lstItem.SubItems[6].Text); //columns 6
            }
            mdblDebit = DrAmount;
            mdblCredit = CrAmount;
            if (intVoucherType == (int)Utility.VoucherType.vtPayment)
            {
                if (cboDrCr.Text == "Cr")
                {
                    mdblDebit = DrAmount - CrAmount;
                }
            }
            if (intVoucherType == (int)Utility.VoucherType.vtReceipt)
            {
                if (cboDrCr.Text == "Dr")
                {
                    mdblDebit = CrAmount - DrAmount;
                }
            }


            txtTotalDebit.Text = DrAmount.ToString();
            txtTotalCredit.Text = CrAmount.ToString();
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
            Ckbox.DefaultCellStyle.ForeColor = Color.Black;
            Ckbox.DefaultCellStyle.BackColor = Color.White;
            Ckbox.Visible = visibility;
            Ckbox.DefaultCellStyle.Alignment = Algin;
            Ckbox.Width = cwidth - 1;
            Ckbox.ReadOnly = IsReadOnly;
            Ckbox.Frozen = Isfrozen;
            return Ckbox;

        }
        private void Format_Grid()
        {
            DG.Columns.Add(Create_Grid_Column("Refence No", "Refence No", 150, true, DataGridViewContentAlignment.TopLeft, true));
            DG.Columns.Add(Create_Grid_Column("Bill Amount ", "Bill Amount", 130, true, DataGridViewContentAlignment.TopLeft, true));
            DG.Columns.Add(Create_Grid_Column("Debit Amount ", "Debit Amount", 130, true, DataGridViewContentAlignment.TopLeft, false ));
            DG.Columns.Add(CreateChkBxGrd("Status", "", 80, true, DataGridViewContentAlignment.TopCenter, false, false, "checkbox"));

            DGDown.Columns.Add(Create_Grid_Column("Refence No", "Refence No", 280, true, DataGridViewContentAlignment.TopLeft, true));
            DGDown.Columns.Add(Create_Grid_Column("Debit Amount ", "Debit Amount", 130, true, DataGridViewContentAlignment.TopLeft, false));
            DGDown.Columns.Add(Create_Grid_Column_button("Del", "Del", "Del", 40, true, DataGridViewContentAlignment.TopCenter, true));
        }


        public DataGridViewButtonColumn Create_Grid_Column_button(string pname, string htext, string btext, int cwidth, Boolean true_false,
          DataGridViewContentAlignment Align, Boolean read_only)
        {
            DataGridViewButtonColumn col0 = new DataGridViewButtonColumn();
            col0.DataPropertyName = pname;
            col0.HeaderText = htext;
            col0.Text = btext;
            col0.DefaultCellStyle.ForeColor = Color.Red;
            col0.DefaultCellStyle.BackColor = Color.White;
            col0.Visible = true_false;
            col0.DefaultCellStyle.Alignment = Align;
            col0.Width = cwidth;
            col0.ReadOnly = read_only;
            return col0;
        }

        private void SearchListView(IEnumerable<Ledgers> tests, int intcheck, string searchString = "")
        {
            IEnumerable<Ledgers> query;
            if (!(searchString.Length > 0))
            {
                query = tests;
            }
            else
            {
                if (intcheck == 1)
                {
                    query = (from test in tests
                             where test.strLedgerName.StartsWith(searchString, StringComparison.OrdinalIgnoreCase)
                             select test);
                }
                else
                {
                    query = (from test in tests
                             where test.strLedgerCode.StartsWith(searchString, StringComparison.OrdinalIgnoreCase)
                             select test);
                }


            }

            DGLedger.Rows.Clear();
            try
            {

                int i = query.Count();
                int j = 0;
                if (i > 0)
                {
                    DGLedger.Rows.Add(i);
                    foreach (Ledgers ldr in query)
                    {
                        DGLedger.Rows[j].Cells[0].Value = ldr.strLedgerCode;
                        DGLedger.Rows[j].Cells[1].Value = ldr.strLedgerName;
                        j = j + 1;
                    }
                    DGLedger.AllowUserToAddRows = false;
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }

        private void LoadListView()
        {
            try
            {
                List<VoucherTransaction> objTran = accmSc.GetVoucherTransactionDetails(intVoucherType, dteVoucherDate.Text.ToString(), dteVoucherDate.Text.ToString(), "Y").ToList();
                foreach (VoucherTransaction tran in objTran)
                {
                    ListViewItem itm = new ListViewItem(tran.strRefNo);
                    itm.SubItems.Add(tran.strVoucherDate.ToString());
                    itm.SubItems.Add(tran.strLedgerName);
                    itm.SubItems.Add(Convert.ToDouble(tran.dblNetDebitAmount).ToString());
                    itm.SubItems.Add(tran.entryby.ToString());
                    lvwSearch.Items.Add(itm);
                }
            }

            catch (System.ServiceModel.CommunicationException commp)
            {
                MessageBox.Show(Utility.CommunicationErrorMsg, Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }
        private void frmSupplierRefNoSerach_Load(object sender, EventArgs e)
        {
            cboDrCr.Items.Clear();
            cboDrCr.Items.Add("Cr");
            cboDrCr.Items.Add("Dr");
            cboVoucherMode.Select();
            cboVoucherMode.SelectedIndex = 0;
            Format_Grid();
            formatSerach();
            frmLabel.Text = "Supplier Payment Status";
            GetFiscalYear();
        }

        private void GetFiscalYear()
        {
            List<FinancialYear> objYear = accmSc.GetActiveFiscalYear().ToList();
            foreach (FinancialYear fy in objYear)
            {
                dteFinancialyearform = Convert.ToDateTime(fy.FinancialYearForm);
                dteFinancialyearTo = Convert.ToDateTime(fy.FinancialYearTo);
            }

        }

        private void formatSerach()
        {
            lvwSearch.Items.Clear();
            lvwSearch.Columns.Add("Voucher No", 120, HorizontalAlignment.Left);
            lvwSearch.Columns.Add("Voucher Date", 130, HorizontalAlignment.Left);
            lvwSearch.Columns.Add("Ledger Name", 230, HorizontalAlignment.Left);
            lvwSearch.Columns.Add("Net Amount", 120, HorizontalAlignment.Left);
            lvwSearch.Columns.Add("Entry by", 150, HorizontalAlignment.Left);
        }

        private void GetJournalVoucherDump(string strLedger)
        {
            int j = 0;
            string strRefNo = "";
            List<VoucherTransaction> objvc = accmSc.GetSuppJvfromDump(strLedger).ToList();
            if (objvc.Count() > 0)
            {
                for (int i = 0; i < DG.Rows.Count - 1; i++)
                {
                    strRefNo = DG.Rows[i].Cells[0].Value.ToString();
                    foreach (VoucherTransaction vc in objvc)
                    {
                        if (strRefNo == vc.strRefNo)
                        {
                            Convert.ToBoolean(DG.Rows[i].Cells[3].Value = true);
                        }
                        
                    }

                }
                //CalculateTotal();
            }
        }
        private void GetJournalVoucher(string strLedger)
        {
            int j = 0;
            List<VoucherTransaction> objvc = accmSc.GetAgnstRefNoFromLedger(strLedger).ToList();
            if (objvc.Count() > 0)
            {
                DG.Rows.Add(Convert.ToInt16(objvc.Count));
                foreach (VoucherTransaction vc in objvc)
                {
                    DG.Rows[j].Cells[0].Value = vc.strRefNo;
                    DG.Rows[j].Cells[1].Value = vc.dblDebitamount;
                    DG.Rows[j].Cells[2].Value = vc.dblDebitamount;
                    j = j + 1;
                }

            }
        }

      private bool ValidateFields()
    {
        List<string> vf = new List<string>() { "dteVoucherDate" };
        Control control = Utility.ReqFieldValidator(this, vf);
        if (control != null)
        {
            MessageBox.Show(Utility.getFMS(control.Name) + Utility.Req, Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            control.Focus();
            return false;
        }
        //if (cboBranchName.Text == "")
        //{
        //    MessageBox.Show(Utility.getFMS(cboBranchName.Name) + Utility.Req, Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        //    cboBranchName.Focus();
        //    return false;
        //}
        if (intMode == 0)
        {
            //if (cboLedgerName.Text == "")
            //{
            //    MessageBox.Show(Utility.getFMS(cboLedgerName.Name) + Utility.Req, Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    cboLedgerName.Focus();
            //    return false;
            //}
        }
        if (dteVoucherDate.Text == "  /  /")
        {
            MessageBox.Show(Utility.getFMS(dteVoucherDate.Name) + Utility.Req, Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            dteVoucherDate.Focus();
            return false;
        }

        if (Utility.val(txtTotalDebit.Text) != Utility.val(txtTotalCredit.Text))
        {
            MessageBox.Show("Total Amount mismatch", "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        //if (Utility.val(txtTotalDebit.Text) > Utility.val(txtsuppAmount.Text))
        //{
        //    MessageBox.Show("Balance Amount mismatch", "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        //    return false;
        //}




        if (cboVoucherMode.Text == "")
        {
            MessageBox.Show(Utility.getFMS(cboVoucherMode.Name) + Utility.Req, Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            cboVoucherMode.Focus();
            return false;
        }
        //if (DGdown.Rows.Count > 1)
        //{
        //    if (txtNetTotal.Text != "")
        //    {
        //        if (txtNetTotal.Text != txtTotalDebit.Text)
        //        {
        //            MessageBox.Show("Total Amount Mismatch of Cost Center");
        //            return false;
        //        }
        //    }
        //}

        if (Convert.ToDateTime(dteVoucherDate.Text.ToString()) < dteFinancialyearform)
        {
            MessageBox.Show("Check Your Financial Year,Financial Year Should be  " + dteFinancialyearform.ToString("dd/MM/yyyy") + " to " + dteFinancialyearTo.ToString("dd/MM/yyyy"));
            dteVoucherDate.Focus();
            return false;
        }

        if ((Convert.ToDateTime(dteVoucherDate.Text.ToString()) > dteFinancialyearTo))
        {
            MessageBox.Show("Check Your Financial Year,Financial Year Should be  " + dteFinancialyearform.ToString("dd/MM/yyyy") + " to " + dteFinancialyearTo.ToString("dd/MM/yyyy"));
            dteVoucherDate.Focus();
            return false;
        }

          if (lvwVoucher.Items.Count ==0)
          {
              MessageBox.Show ("Cannot Empty");
              lvwVoucher.Focus();
              return false;
          }


        return true;
    }

        private VoucherTransaction PopulatevoucherTransaction(string vstrLedgerName, string vstrSingleNarration, string vstrChequeNo,
                                                           string vstrChequedate, string vstrDrawnon, double dblDrAmount, double dblCrAmount,
                                                           string strDRCR, int intVoucherType, int intCashFlow, string strReverseLedger, int voucherPosition, int mode)
    {
        VoucherTransaction objtran = new VoucherTransaction();
        DateTime dte;
        dte = Convert.ToDateTime(dteVoucherDate.Text.ToString());
        //objtran.strRefNo = txtVoucherNo.Text;
        objtran.strVoucherDate = dteVoucherDate.Text;
        //objtran.strBranchName = cboBranchName.Text;
        objtran.strLedgerName = vstrLedgerName;
        objtran.strSingleNarration = vstrSingleNarration;
        objtran.strChequeNo = vstrChequeNo;
        objtran.strChequedate = vstrChequedate;
        objtran.strDrawnon = vstrDrawnon;
        objtran.dblDebitamount = dblDrAmount;
        objtran.dblCreditAmount = dblCrAmount;
        objtran.vintVoucherType = intVoucherType;
        objtran.strNarration = txtNarration.Text;
        objtran.strDrCr = strDRCR;
        objtran.strReferseLedger = strReverseLedger;
        objtran.intVoucherPos = voucherPosition;
        objtran.dbleNetCreditAmount = Utility.val(txtTotalCredit.Text);
        objtran.strMonthID = dte.ToString("MMMyy").ToUpper();
        objtran.intCashflow = intCashFlow;
        objtran.intmodetype = mode;
        //if (chkPost.Checked == true)
        //{
            objtran.PostStatus = "N";
        //}
        //else
        //{
        //    objtran.PostStatus = "N";
        //}
        EntryParameter ep = new EntryParameter();
        ep.EntryBy = Utility.UserId;
        ep.CompanyID = Utility.CompanyID;
        ep.LocationID = Utility.LocationID;
        ep.MachineID = Utility.MachineID;
        objtran.EntryParameter = ep;
        return objtran;
    }

        private void btnSave_Click(object sender, EventArgs e)
        {

            if (ValidateFields() == false)
            {
                return;
            }
            try
            {
                string strVoucherNo;
                short intCashFlow = 0;

                short K = 0;
                short j = 0;
                int intLedgerCount;
                string strReverseLedger = "";
                string strLedgerCode = "";
                string strissueNo = "";
                intLedgerCount = lvwVoucher.Items.Count;
                
                if (intLedgerCount == 0)
                {
                    MessageBox.Show("No Vocuher Found");
                    return;
                }

               

                List<Ledgers> objLedgers = accmSc.GetLedegrCode(lvwVoucher.Items[0].SubItems[0].Text).ToList();
                foreach (Ledgers ldr in objLedgers)
                {
                    strLedgerCode = ldr.strLedgerCode;
                }


                for (int i = 0; i < DGDown.RowCount; i++)
                {

                    if (DGDown[0, i].Value != null)
                    {
                        strissueNo = strissueNo + DG[0, i].Value.ToString() + ","
                                + strLedgerCode + ","
                                + Convert.ToDouble(DG[2, i].Value.ToString()).ToString() + ",";
                        strissueNo += ";";
                    }
                }



                VoucherTransaction objTran = this.PopulatevoucherTransaction(strLedgerCode,
                                                         "", "", "", "", 0, 0, "", intVoucherType, 0, "", 0, intMode);
                strVoucherNo = accmSc.SaveVoucherSetupSupp("", strissueNo, objTran);
                if (strVoucherNo != "")
                {
                    for (int i = 0; i < lvwVoucher.Items.Count; i++)
                    {
                        if (intLedgerCount > 2)
                        {
                            strReverseLedger = "As Per Details";
                        }
                        else if (i == 0)
                        {
                            List<Ledgers> objLedgers1 = accmSc.GetLedegrCode(lvwVoucher.Items[1].SubItems[0].Text).ToList();
                            foreach (Ledgers ldr in objLedgers1)
                            {
                                strReverseLedger = ldr.strLedgerCode;
                            }
                            //strReverseLedger = lvwVoucher.Items[0].SubItems[0].Text;
                        }
                        else if (i == 1)
                        {
                            List<Ledgers> objLedgers2 = accmSc.GetLedegrCode(lvwVoucher.Items[0].SubItems[0].Text).ToList();
                            foreach (Ledgers ldr in objLedgers2)
                            {
                                strReverseLedger = ldr.strLedgerCode;
                            }
                            //strReverseLedger = lvwVoucher.Items[1].SubItems[0].Text;
                        }
                        List<Ledgers> objldr = accmSc.CheckBankLedger(lvwVoucher.Items[i].SubItems[0].Text.ToString()).ToList();
                        foreach (Ledgers ldr in objldr)
                        {
                            if (ldr.lngLegerGroup <= 101)
                            {
                                intCashFlow = 1;
                            }
                        }
                        List<Ledgers> objLedgers3 = accmSc.GetLedegrCode(lvwVoucher.Items[i].SubItems[0].Text).ToList();
                        foreach (Ledgers ldr in objLedgers3)
                        {
                            strLedgerCode = ldr.strLedgerCode;
                        }

                        VoucherTransaction objTran1 = this.PopulatevoucherTransaction(strLedgerCode.ToString(),
                                                                lvwVoucher.Items[i].SubItems[1].Text.ToString(), lvwVoucher.Items[i].SubItems[2].Text.ToString(),
                                                               lvwVoucher.Items[i].SubItems[3].Text.ToString(), lvwVoucher.Items[i].SubItems[4].Text.ToString(),
                                                               double.Parse(lvwVoucher.Items[i].SubItems[5].Text), double.Parse(lvwVoucher.Items[i].SubItems[6].Text),
                                                               lvwVoucher.Items[i].SubItems[7].Text.ToString(), intVoucherType, intCashFlow, strReverseLedger, i + 1, intMode);

                        j = accmSc.SaveVoucheChildrSetupSupp(strVoucherNo, objTran1);
                    }

                }

                if (j == 0)
                {

                    MessageBox.Show(Utility.InsertMsg, Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else if (j > 0)
                {
                   // short j = accmSc.SaveDumpSuppRefNo(paymentstring);
                    MessageBox.Show(Utility.InsertMsg, Utility.MessageSuccessCaption, MessageBoxButtons.OK, MessageBoxIcon.Information);

                    txtSuppName.Focus();

                    txtVoucherNo.Text = strVoucherNo.ToString();
                    lvwVoucher.Items.Clear();

                    txtTotalDebit.Text = "0";
                    txtTotalCredit.Text = "0";
                    txtVoucherNo.Text = "";
                    dteVoucherDate.Text = "";
                    txtSuppName.Text = "";
                    txtSuppCode.Text = "";
                    txtsuppAmount.Text = "";
                    DGDown.Rows.Clear();
                    DG.Rows.Clear();

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString());
            }
        
    }



        private void mAdditem(string strRefNo,double dblNetAmount)
        {
            int selRaw;
            
            string strDown = "";
            Boolean blngCheck = false;
            for (int j = 0; j < DGDown.RowCount; j++)
            {
                if (DGDown[0, j].Value != null)
                {
                    strDown = DGDown[0, j].Value.ToString();
                }
                if (strRefNo == strDown.ToString())
                {
                    blngCheck = true;
                }

            }
            if (blngCheck == false)
            {
                gstrRefNo = gstrRefNo + strRefNo + ",";
                DGDown.AllowUserToAddRows = true;
                selRaw = Convert.ToInt16(DGDown.RowCount.ToString());
                selRaw = selRaw - 1;
                DGDown.Rows.Add(1);
                DGDown[0, selRaw].Value = strRefNo.ToString();
                DGDown[1, selRaw].Value = dblNetAmount.ToString();
               

               
                //paymentstring = paymentstring + strRefNo + ","
                //                + dblNetAmount.ToString() + ",";
                //paymentstring += ";";
            }

        }

        private void DG_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex ==3)
            {
                //CalculateTotal();
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            //DGDown.Rows.Clear();
            string strRefNo = "";
            double dblNetAmount = 0;
            double dblGivenAmount = 0;
            for (int i = 0; i < DG.RowCount; i++)
            {


                if (Convert.ToBoolean(DG.Rows[i].Cells[3].Value) == true)
                {
                    if (DG[0, i].Value != null)
                    {
                        if (DG[1, i].Value.ToString() != "")
                        {
                            dblNetAmount= Convert.ToDouble(DG[1, i].Value.ToString());
                        }
                        else
                        { dblNetAmount = 0; }

                        if (DG[2, i].Value.ToString() != "")
                        {
                            dblGivenAmount = Convert.ToDouble(DG[2, i].Value.ToString());
                        }
                        else
                        { dblGivenAmount = 0; }

                        if (dblGivenAmount > dblNetAmount)
                        {
                            MessageBox.Show("Amount Mismatch");
                            return;
                        }


                        mAdditem(DG[0, i].Value.ToString(), Convert.ToDouble(DG[2, i].Value.ToString()));
                        //strRefNo = DG[0, i].Value.ToString();
                        //dblNetAmount = Convert.ToDouble(DG[2, i].Value.ToString());

                        //paymentstring = paymentstring + strRefNo + ","
                        //        + dblNetAmount.ToString() + ",";
                        //paymentstring += ";";
                    }
                }
                DGDown.AllowUserToAddRows = false;
                mCalculate();
            }


        }

        private void mCalculate()
        {
            double dblNetCrAmount = 0;

            for (int i=0;i<DGDown.Rows.Count;i++)
            {
                if (DGDown.Rows[i].Cells[1].Value !="")
                {
                dblNetCrAmount = dblNetCrAmount + Convert.ToDouble(DGDown.Rows[i].Cells[1].Value); 
                }
            }
            txtDrAmount.Text = dblNetCrAmount.ToString();
            txtCrAmount.Text = dblNetCrAmount.ToString();
        }

        private void DGDown_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            double  dblTotal = 0;
            if (e.ColumnIndex == 2)
            {
                int selRowIndex = e.RowIndex;

                if (e.RowIndex != -1)
                {
                    if (DGDown.Rows[e.RowIndex].Cells[1].Value != null)
                    {
                        DGDown.Rows.RemoveAt(selRowIndex);
                        
                        for (int i = 1; i < DGDown.Rows.Count; i++)
                        {

                            dblTotal = dblTotal + Convert.ToDouble(DGDown.Rows[e.RowIndex].Cells[1]);
                        }
                        txtDrAmount.Text = dblTotal.ToString();
                    }
                    else
                    {
                        for (int i = 1; i < DGDown.Rows.Count; i++)
                        {

                            dblTotal = dblTotal + Convert.ToDouble(DGDown.Rows[e.RowIndex].Cells[2]);
                        }
                        txtDrAmount.Text = dblTotal.ToString();
                    }
                }
            }
        }

        private void txtSuppCode_KeyDown(object sender, KeyEventArgs e)
        {
           
        }

        private void txtSuppCode_KeyPress(object sender, KeyPressEventArgs e)
        {
          
        }
        private void SearchListViewsupplier(IEnumerable<Ledgers> tests, int intcheck, string searchString = "")
        {
            IEnumerable<Ledgers> query;
            if (!(searchString.Length > 0))
            {
                query = tests;
            }
            else
            {
                if (intcheck == 1)
                {
                    query = (from test in tests
                             where test.strLedgerName.StartsWith(searchString, StringComparison.OrdinalIgnoreCase)
                             select test);
                }
                else
                {
                    query = (from test in tests
                             where test.strLedgerCode.StartsWith(searchString, StringComparison.OrdinalIgnoreCase)
                             select test);
                }


            }

            DGSupplier.Rows.Clear();
            try
            {

                int i = query.Count();
                int j = 0;
                if (i > 0)
                {
                    DGSupplier.Rows.Add(i);
                    foreach (Ledgers ldr in query)
                    {
                        //lstLedger.Items.Add(ldr.strLedgerName);
                        // DGSupplier.Rows.Add(1);
                        DGSupplier.Rows[j].Cells[0].Value = ldr.CodeAllocation;
                        DGSupplier.Rows[j].Cells[1].Value = ldr.strLedgerName;
                        DGSupplier.Rows[j].Cells[2].Value = ldr.strLedgerCode;
                        j = j + 1;
                    }
                    //DGLedger.AllowUserToAddRows = false;
                }
                //if (i==0)
                //{
                //    //MessageBox.Show("No Records Found");
                //    //txtLedgerCode.Focus();
                //    return;
                //}
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }
        private void txtSuppCode_KeyUp(object sender, KeyEventArgs e)
        {
          
        }

        private void DGSupplier_DoubleClick(object sender, EventArgs e)
        {
            if (DGSupplier.SelectedRows.Count > 0)
            {
                int i = Convert.ToInt16(DGSupplier.CurrentRow.Index.ToString());
                txtScode.Text = "";
                txtsuppAmount.Text = "";
               // cboIssueNo.Text = "";
                txtSuppCode.Text = DGSupplier.Rows[i].Cells[0].Value.ToString();
                txtSuppName.Text = DGSupplier.Rows[i].Cells[1].Value.ToString();
                txtScode.Text = DGSupplier.Rows[i].Cells[2].Value.ToString();
                GetJournalVoucher(txtScode.Text);
                if (cboVoucherMode.SelectedIndex == 1)
                {
                    txtLedger.Text = "Cash:Petty Cash";
                    txtLedgerCode.Text = "103010000005";

                }
                else
                {
                    txtLedger.Text = "";
                    txtLedgerCode.Text = "";
                }
                if (cboVoucherMode.SelectedIndex == 1)
                {
                    txtChequeNo.Focus();
                }
                else
                {
                    DG.Focus();
                }
                DGSupplier.Visible = false;
            }
        }

       

        private void cboVoucherMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            mAddDetails();
            if (cboVoucherMode.Text == "Bank Payment")
            {
                grpBankInformation.Enabled = true;
            }
            else if (cboVoucherMode.Text == "Bank Receipt")
            {
                grpBankInformation.Enabled = true;
            }
            else
            {
                grpBankInformation.Enabled = false;
            }
        }

        private void DGSupplier_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Return)
            {

                int i = Convert.ToInt16(DGSupplier.CurrentRow.Index.ToString());

                txtScode.Text = "";
                txtsuppAmount.Text = "";
                //cboIssueNo.Text = "";

                txtSuppCode.Text = DGSupplier.Rows[i].Cells[0].Value.ToString();
                txtSuppName.Text = DGSupplier.Rows[i].Cells[1].Value.ToString();
                txtScode.Text = DGSupplier.Rows[i].Cells[2].Value.ToString();

                //GetJournalVoucher(txtScode.Text);
                GetJournalVoucher(txtScode.Text);
                if (cboVoucherMode.SelectedIndex == 0)
                {
                    txtLedger.Text = "Cash:Petty Cash";
                    txtLedgerCode.Text = "103010000005";

                }
                else
                {
                    txtLedger.Text = "";
                    txtLedgerCode.Text = "";
                }
                DG.Focus();
                DGSupplier.Visible = false;

            }
        }

        private void txtSuppName_KeyDown(object sender, KeyEventArgs e)
        {
            DGSupplier.Visible = true;
            //txtSuppCode.Text = "";
            if (txtSuppName.Text == "")
            {
                txtSuppName.Text = "";
                txtsuppAmount.Text = "0";
                txtScode.Text = "";

            }
            if (e.KeyCode == Keys.Up)
            {
                DGSupplier.Focus();
            }
            if (e.KeyCode == Keys.Down)
            {
                DGSupplier.Focus();
            }
        }

        private void txtSuppName_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Return)
            {
                if (txtSuppName.Text != "")
                {
                    if (DGSupplier.Rows.Count > 0)
                    {
                        DGSupplier.Focus();
                    }
                    else
                    {
                        if (cboVoucherMode.SelectedIndex==0)
                        {
                            txtLedger.Text = "Cash:Petty Cash";
                            txtLedgerCode.Text = "103010000005";
                                
                        }
                        else
                        {
                            txtLedger.Text = "";
                            txtLedgerCode.Text = "";
                        }
                        if (cboVoucherMode.SelectedIndex == 1)
                        {
                            txtChequeNo.Focus();
                        }
                        else
                        {
                            DG.Focus();
                        }
                    }
                }
                else
                {
                    DGSupplier.Visible = false;
                    if (cboVoucherMode.SelectedIndex == 0)
                    {
                        txtLedger.Text = "Cash:Petty Cash";
                        txtLedgerCode.Text = "103010000005";

                    }
                    else
                    {
                        txtLedger.Text = "";
                        txtLedgerCode.Text = "";
                    }
                    if (cboVoucherMode.SelectedIndex == 1)
                    {
                        txtChequeNo.Focus();
                    }
                    else
                    {
                        DG.Focus();
                    }
                 

                }

            }
        }

        private void txtSuppName_KeyUp(object sender, KeyEventArgs e)
        {
            try
            {
                long result;
                int intCheck;
                if (long.TryParse(txtSuppName.Text, out result))
                {
                    intCheck = 0;
                }
                else
                {
                    intCheck = 1;
                }

                SearchListViewsupplier(objSupp, intCheck, txtSuppName.Text);
            }

            catch (System.ServiceModel.CommunicationException commp)
            {
                MessageBox.Show(Utility.CommunicationErrorMsg, Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void cboVoucherMode_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar==(char)Keys.Return)
            {
                dteVoucherDate.Focus();
            }
        }

        private void DG_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Return)
            {
                txtLedgerCode.Focus();
            }
        }

        private void txtLedger_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void txtLedgerCode_KeyDown(object sender, KeyEventArgs e)
        {
            DGLedger.Visible = true;
            txtLedger.Text = "";
            if (e.KeyCode == Keys.Up)
            {
                DGLedger.Focus();
            }
            if (e.KeyCode == Keys.Down)
            {
                DGLedger.Focus();
            }
        }

        private void txtLedgerCode_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Return)
            {
                if (txtLedgerCode.Text != "")
                {
                    if (DGLedger.Rows.Count > 0)
                    {
                        DGLedger.Focus();
                    }
                    else
                    {
                        txtLedgerCode.Focus();
                    }
                }
                else
                {
                    DGLedger.Visible = false;
                    txtSingleNarration.Focus();

                }

            }
        }

        private void txtLedgerCode_KeyUp(object sender, KeyEventArgs e)
        {
            try
            {
                long result;
                int intCheck;
                if (long.TryParse(txtLedgerCode.Text, out result))
                {
                    intCheck = 0;
                }
                else
                {
                    intCheck = 1;
                }

                SearchListView(objldr, intCheck, txtLedgerCode.Text);
            }

            catch (System.ServiceModel.CommunicationException commp)
            {
                MessageBox.Show(Utility.CommunicationErrorMsg, Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void DGLedger_DoubleClick(object sender, EventArgs e)
        {
            if (DGLedger.SelectedRows.Count > 0)
            {
                int i = Convert.ToInt16(DGLedger.CurrentRow.Index.ToString());
                //if (Dg.Rows[i].Cells[0].Value.ToString() != "0")
                //{
                txtLedgerCode.Text = DGLedger.Rows[i].Cells[0].Value.ToString();
                txtLedger.Text = DGLedger.Rows[i].Cells[1].Value.ToString();
                DGLedger.Visible = false;
                DGSupplier.Visible = false;
                txtCrAmount.ReadOnly = false;
               // GetBankInformation();
                txtCrAmount.Text = txtDrAmount.Text;
                txtSingleNarration.Focus();
                //}
            }
        }

        private void DGLedger_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Return)
            {

                int i = Convert.ToInt16(DGLedger.CurrentRow.Index.ToString());

                //txtScode.Text = "";
                //txtsuppAmount.Text = "";
                //cboIssueNo.Text = "";

                txtLedgerCode.Text = DGLedger.Rows[i].Cells[0].Value.ToString();
                txtLedger.Text = DGLedger.Rows[i].Cells[1].Value.ToString();
                //txtScode.Text = DGLedger.Rows[i].Cells[2].Value.ToString();
                txtCrAmount.Text = txtDrAmount.Text;
                txtCrAmount.ReadOnly = false;
                //GetJournalVoucher(txtScode.Text);
                txtSingleNarration.Focus();
                DGSupplier.Visible = false;
                DGLedger.Visible = false;

            }
        }

        private void txtLedgerCode_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtCrAmount_KeyPress(object sender, KeyPressEventArgs e)
        {
            string strLedgerCode = "";
            string strCheckDate = "";
            double dblNetCr = 0;
            if (e.KeyChar == (char)Keys.Return)
            {
                if (mskChequeDate.Text != gcMaskDate)
                {
                    strCheckDate = mskChequeDate.Text;
                }
                if (strVoucherNo != "" && (int)intMode == 1)
                {
                    lvwVoucher.Items.RemoveAt((int)lngPos);

                }

                for (int i = 0; i < lvwVoucher.Items.Count; i++)
                {
                    if (lvwVoucher.Items[i].SubItems[0].Text.ToString() == txtLedger.Text.ToString())
                    {
                        dblNetCr = Convert.ToDouble(lvwVoucher.Items[i].SubItems[6].Text);
                        lvwVoucher.Items.RemoveAt(i);
                    }
                }

                if (txtDrAmount.Text.ToString() != "" && txtDrAmount.Text.ToString() != "0")
                {
                    addItem(txtSuppName.Text.ToString(), txtSingleNarration.Text.ToString(), txtChequeNo.Text.ToString(),
                            strCheckDate, txtDrawnon.Text.ToString(), Convert.ToDouble(txtDrAmount.Text.ToString()),
                            0 + dblNetCr, cboDrCr.Text, strLedgerCode);
                    txtDrAmount.Text = "0";
                }
                if (txtCrAmount.Text.ToString() != "")
                {

                    addItem(txtLedger.Text.ToString(), txtSingleNarration.Text.ToString(), txtChequeNo.Text.ToString(),
                                strCheckDate, txtDrawnon.Text.ToString(), Convert.ToDouble(txtDrAmount.Text.ToString()),
                                Convert.ToDouble(txtCrAmount.Text.ToString()) + dblNetCr, cboDrCr.Text, strLedgerCode);
                }

                //LoadListView(txtLedger.Text);

                txtSingleNarration.Text = "";
                txtDrAmount.Text = "0";
                txtCrAmount.Text = "0";
                txtChequeNo.Text = "";
                mskChequeDate.Text = "";
                txtDrawnon.Text = "";
                txtLedger.Text = "";
                txtLedgerCode.Text = "";
                CalculateTotal();
                txtLedgerCode.Focus();
            }


        }

        //private void CalculateTotal()
        //{
        //    double DrAmount = 0, CrAmount = 0;
        //    mdblDebit = 0;
        //    mdblCredit = 0;
        //    foreach (ListViewItem lstItem in lvwVoucher.Items) // sum from listOpening as list View
        //    {
        //        DrAmount = DrAmount + double.Parse(lstItem.SubItems[5].Text); // Columns 5
        //        CrAmount = CrAmount + double.Parse(lstItem.SubItems[6].Text); //columns 6
        //    }
        //    mdblDebit = DrAmount;
        //    mdblCredit = CrAmount;
        //    if (intVoucherType == (int)Utility.VoucherType.vtPayment)
        //    {
        //        if (cboDrCr.Text == "Cr")
        //        {
        //            mdblDebit = DrAmount - CrAmount;
        //        }
        //    }
        //    if (intVoucherType == (int)Utility.VoucherType.vtReceipt)
        //    {
        //        if (cboDrCr.Text == "Dr")
        //        {
        //            mdblDebit = CrAmount - DrAmount;
        //        }
        //    }


        //    txtTotalDebit.Text = DrAmount.ToString();
        //    txtTotalCredit.Text = CrAmount.ToString();
        //}


        private void addItem(string strLegderName
                      , string strSinleNarration
                      , string strChechueNo
                      , string strchequedate
                      , string strDrawnOn
                      , double dblDrAmount
                      , double dblCrAmount, string strDrCr, string strLedgerCode)
        {
            if (strLegderName != "")
            {
                ListViewItem lvi = new ListViewItem();
                mdblDebit = mdblDebit + dblDrAmount;
                mdblCredit = mdblCredit + dblCrAmount;
                lvi.Text = strLegderName;
                lvi.SubItems.Add(strSinleNarration);
                lvi.SubItems.Add(strChechueNo);
                lvi.SubItems.Add(strchequedate);
                lvi.SubItems.Add(strDrawnOn);
                lvi.SubItems.Add(dblDrAmount.ToString());
                lvi.SubItems.Add(dblCrAmount.ToString());
                lvi.SubItems.Add(strDrCr.ToString());
                lvi.SubItems.Add(strLedgerCode.ToString());
                lvwVoucher.Items.Add(lvi);
                txtTotalDebit.Text = mdblDebit.ToString();
                txtTotalCredit.Text = mdblCredit.ToString();
            }
        }

        private void txtSingleNarration_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar==(char)Keys.Return)
            {
                txtCrAmount.Focus();
            }
        }

        private void btnSerach_Click(object sender, EventArgs e)
        {
            grpSerach.Visible = true;
            lvwSearch.Items.Clear();
            LoadListView();
        }
        private void GetEditDisplay(string strvNo, int vtype)
        {

            try
            {
                lvwSearch.Items.Clear();
                List<VoucherTransaction> objTran = accmSc.GetVoucherSearch(strvNo, vtype).ToList();
                foreach (VoucherTransaction tran in objTran)
                {
                    txtVoucherNo.Text = tran.strRefNo.ToString();
                    dteVoucherDate.Text = tran.strVoucherDate.ToString();
                    //cboBranchName.Text = tran.strBranchName.ToString();
                    txtNarration.Text = tran.strNarration.ToString();
                  
                    ListViewItem itm = new ListViewItem(tran.strLedgerName.ToString());
                    itm.SubItems.Add(tran.strSingleNarration.ToString());
                    itm.SubItems.Add(tran.strChequeNo.ToString());
                    itm.SubItems.Add(tran.strChequedate.ToString());
                    itm.SubItems.Add(tran.strDrawnon.ToString());
                    itm.SubItems.Add(tran.dblDebitamount.ToString());
                    itm.SubItems.Add(tran.dblCreditAmount.ToString());
                    itm.SubItems.Add(tran.strDrCr.ToString());
                    itm.SubItems.Add(tran.LedgerCode.ToString());
                    //itm.SubItems.Add(tran.LedgerCode.ToString());
                    //itm.SubItems.Add(Convert.ToDouble(tran.dblNetDebitAmount).ToString());
                    lvwVoucher.Items.Add(itm);
                }
            }

            catch (System.ServiceModel.CommunicationException commp)
            {
                MessageBox.Show(Utility.CommunicationErrorMsg, Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }
        private void lvwSearch_DoubleClick(object sender, EventArgs e)
        {
            if (lvwSearch.SelectedItems.Count == 0)
            {
                return;
            }
            lvwVoucher.Items.Clear();
            btnPrint.Enabled = true;
            intMode = 1;
            string strvNo = lvwSearch.FocusedItem.SubItems[0].Text.ToString();
            if (intVoucherType == 3)
            {
                //lblAgnstRefNo.Visible = true;
                //txtAgnstRefNo.Visible = true;
            }
            else
            {
                //lblAgnstRefNo.Visible = false;
                //txtAgnstRefNo.Visible = false;
            }

            GetEditDisplay(strvNo, intVoucherType);
            // LoadListView(strvNo);
            grpSerach.Visible = false;
            btnSave.Enabled = false;
            btnEdit.Enabled = true;
            CalculateTotal();
        }

        private void dteVoucherDate_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar ==(char)Keys.Return)
            {
                txtSuppName.Focus();
            }
        }

        private void lblClose_Click(object sender, EventArgs e)
        {
            grpSerach.Visible = false;
        }

        private void txtSuppName_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtChequeNo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar ==(char) Keys.Return)
            {
                mskChequeDate.Focus();
            }
        }

        private void mskChequeDate_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Return)
            {
                txtDrawnon.Focus();
            }
        }

        private void txtDrawnon_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Return)
            {
                DG.Focus();
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            frmReportViewer frm = new frmReportViewer();
            frm.selector = ViewerSelector.Pvoucher;
            frm.intVoucherType = (int)(intVoucherType);
            frm.WhereCondition = txtVoucherNo.Text.ToString();
            frm.Where2 = "Y";
            frm.strFromDate = dteVoucherDate.Text;
            frm.strToDate = dteVoucherDate.Text;
            frm.strBranchID = "0001";
            frm.strControls = "Individual";
            frm.ShowDialog();
        }

        private void txtCrAmount_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            string strLedgerCode = "";
            string strCheckDate = "";
            double dblNetCr = 0;
           
                if (mskChequeDate.Text != gcMaskDate)
                {
                    strCheckDate = mskChequeDate.Text;
                }
                if (strVoucherNo != "" && (int)intMode == 1)
                {
                    lvwVoucher.Items.RemoveAt((int)lngPos);

                }

                for (int i = 0; i < lvwVoucher.Items.Count; i++)
                {
                    if (lvwVoucher.Items[i].SubItems[0].Text.ToString() == txtLedger.Text.ToString())
                    {
                        dblNetCr = Convert.ToDouble(lvwVoucher.Items[i].SubItems[6].Text);
                        lvwVoucher.Items.RemoveAt(i);
                    }
                }

                if (txtDrAmount.Text.ToString() != "" && txtDrAmount.Text.ToString() != "0")
                {
                    addItem(txtSuppName.Text.ToString(), txtSingleNarration.Text.ToString(), txtChequeNo.Text.ToString(),
                            strCheckDate, txtDrawnon.Text.ToString(), Convert.ToDouble(txtDrAmount.Text.ToString()),
                            0 + dblNetCr, cboDrCr.Text, strLedgerCode);
                    txtDrAmount.Text = "0";
                }
                if (txtCrAmount.Text.ToString() != "")
                {

                    addItem(txtLedger.Text.ToString(), txtSingleNarration.Text.ToString(), txtChequeNo.Text.ToString(),
                                strCheckDate, txtDrawnon.Text.ToString(), Convert.ToDouble(txtDrAmount.Text.ToString()),
                                Convert.ToDouble(txtCrAmount.Text.ToString()) + dblNetCr, cboDrCr.Text, strLedgerCode);
                }

                //LoadListView(txtLedger.Text);

                txtSingleNarration.Text = "";
                txtDrAmount.Text = "0";
                txtCrAmount.Text = "0";
                txtChequeNo.Text = "";
                mskChequeDate.Text = "";
                txtDrawnon.Text = "";
                txtLedger.Text = "";
                txtLedgerCode.Text = "";
                CalculateTotal();
                txtLedgerCode.Focus();
            }
      
        





    }
}
