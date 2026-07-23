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
    public partial class frmSupplierVoucher : AH.Shared.UI.frmSmartFormStandard
    {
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
        AccountsMSSR.ACCMSWSClient accmSc = new AccountsMSSR.ACCMSWSClient();
        public frmSupplierVoucher()
        {
            InitializeComponent();
        }

       


        private void txtSuppCode_KeyDown(object sender, KeyEventArgs e)
        {
            DGSupplier.Visible = true;
            //txtSuppCode.Text = "";
            if (txtSuppCode.Text =="" )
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
                    //if (intVoucherType == (int)Utility.VoucherType.vtPayment)
                    //{
                    //    cboDrCr.Text = "Dr";
                    //}
                    //else if (intVoucherType == (int)Utility.VoucherType.vtJournal)
                    //{
                    //    cboDrCr.Text = "Dr";
                    //}
                    //else
                    //{
                    cboDrCr.Text = "Cr";
                    //}
                   // GetBranchName();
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

                    //GetVoucherAutoNo();
                    if (strVoucherNo != "")
                    {
                        List<VoucherTransaction> Voucher = accmSc.GetdisplayvoucherDetails(strVoucherNo, intVoucherType).ToList();
                        foreach (VoucherTransaction vstr in Voucher)
                        {
                            GetVoucherDisplay(vstr);
                        }
                        CalculateTotal();
                    }
                    lvwVoucher.Items.Clear();
                    txtDrAmount.Text = "0";
                    txtCrAmount.Text = "0";
                    txtTotalDebit.Text = "0";
                    txtTotalCredit.Text = "0";
                    txtVoucherNo.Text = "";
                    txtAgnstRefNo.Text = "";
                    txtsuppAmount.Text = "";
                    txtSuppCode.Text = "";
                    txtSuppName.Text = "";
                    lblAgnstRefNo.Visible = false;
                    txtAgnstRefNo.Visible = false;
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

        private void GetLedgersNameJVDr()
        {

            DGSupplier.Rows.Clear();
            //objldr = accmSc.GetLedgersNameDr().ToList();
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

      



        private void GetLedgersNameDr()
        {

            DGLedger.Rows.Clear();
            //objldr = accmSc.GetLedgersNameDr().ToList();
            objldr = accmSc.GetLedgerNameJVDr().ToList();
            int i = objldr.Count();
            int j = 0;
            if (i > 0)
            {
                foreach (Ledgers ldr in objldr)
                {
                    DGLedger.Rows.Add(1);
                    DGLedger.Rows[j].Cells[0].Value = ldr.CodeAllocation;
                    DGLedger.Rows[j].Cells[1].Value = ldr.strLedgerName;
                    //DGLedger.Rows[j].Cells[2].Value = ldr.strLedgerCode ;
                    j = j + 1;
                }
                DGLedger.AllowUserToAddRows = false;
            }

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


        private void txtSuppCode_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Return)
            {
                if (txtSuppCode.Text != "")
                {
                    if (DGSupplier.Rows.Count > 0)
                    {
                        DGSupplier.Focus();
                    }
                    else
                    {
                        cboIssueNo.Focus();
                    }
                }
                else
                {
                    DGSupplier.Visible = false;
                    cboIssueNo.Focus();

                }

            }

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
                    DGLedger.AllowUserToAddRows = false;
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

        private void DGSupplier_DoubleClick(object sender, EventArgs e)
        {
            if (DGSupplier.SelectedRows.Count > 0)
            {
                int i = Convert.ToInt16(DGSupplier.CurrentRow.Index.ToString());
                txtScode.Text = "";
                txtsuppAmount.Text = "";
                cboIssueNo.Text = "";
                txtSuppCode.Text = DGSupplier.Rows[i].Cells[0].Value.ToString();
                txtSuppName.Text = DGSupplier.Rows[i].Cells[1].Value.ToString();
                txtScode.Text = DGSupplier.Rows[i].Cells[2].Value.ToString();
                GetJournalVoucher(txtScode.Text);
                cboIssueNo.Focus();
                DGSupplier.Visible = false;
            }
        }


        private void GetBankInformation()
        {
            if (intVoucherType == (int)Utility.VoucherType.vtPayment)
            {

                if (cboDrCr.Text == "Dr")
                {
                    txtDrAmount.ReadOnly = false;
                    txtCrAmount.ReadOnly = true;
                    txtDrAmount.Text = "0";
                    txtCrAmount.Text = "0";
                    txtDrAmount.Focus();
                }
                else
                {
                    txtCrAmount.ReadOnly = false;
                    txtDrAmount.ReadOnly = true;
                    txtDrAmount.Text = "0";
                    txtCrAmount.Text = "0";
                    txtCrAmount.Text = mdblDebit.ToString();
                    txtCrAmount.Focus();
                }
            }
            else if (intVoucherType == (int)Utility.VoucherType.vtReceipt)
            {
                if (cboDrCr.Text == "Dr")
                {
                    CalculateTotal();

                    txtDrAmount.ReadOnly = false;
                    txtCrAmount.ReadOnly = true;
                    txtDrAmount.Text = "0";
                    txtCrAmount.Text = "0";
                    txtDrAmount.Focus();
                    txtDrAmount.Text = mdblDebit.ToString();
                }
                else
                {
                    if (txtCrAmount.Text == "0")
                    {
                        txtCrAmount.ReadOnly = false;
                        txtDrAmount.ReadOnly = true;
                        txtDrAmount.Text = "0";
                        txtCrAmount.Text = "0";
                    }

                    txtCrAmount.Focus();
                }
            }
            else if (intVoucherType == (int)Utility.VoucherType.vtContra)
            {
                if (cboDrCr.Text == "Dr")
                {
                    txtDrAmount.ReadOnly = false;
                    txtCrAmount.ReadOnly = true;
                    txtDrAmount.Text = "0";
                    txtCrAmount.Text = "0";
                    txtDrAmount.Focus();
                }
                else
                {
                    txtCrAmount.ReadOnly = false;
                    txtDrAmount.ReadOnly = true;
                    txtDrAmount.Text = "0";
                    txtCrAmount.Text = "0";
                    txtCrAmount.Text = mdblDebit.ToString();
                    txtCrAmount.Focus();
                }
            }
            else if (intVoucherType == (int)Utility.VoucherType.vtJournal)
            {
                if (cboDrCr.Text == "Dr")
                {
                    txtDrAmount.ReadOnly = false;
                    txtCrAmount.ReadOnly = true;
                    txtDrAmount.Text = "0";
                    txtCrAmount.Text = "0";
                    txtDrAmount.Focus();
                }
                else
                {
                    txtCrAmount.ReadOnly = false;
                    txtDrAmount.ReadOnly = true;
                    txtDrAmount.Text = "0";
                    txtCrAmount.Text = "0";
                    txtCrAmount.Text = mdblDebit.ToString();
                    txtCrAmount.Focus();
                }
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
        private void GetFiscalYear()
        {
            List<FinancialYear> objYear = accmSc.GetActiveFiscalYear().ToList();
            foreach (FinancialYear fy in objYear)
            {
                dteFinancialyearform = Convert.ToDateTime(fy.FinancialYearForm);
                dteFinancialyearTo = Convert.ToDateTime(fy.FinancialYearTo);
            }

        }

        private void frmSupplierVoucher_Load(object sender, EventArgs e)
        {
            try
            {

                //mloadType();
                //GetBranchName();
                cboDrCr.Items.Clear();
                cboDrCr.Items.Add("Cr");
                cboDrCr.Items.Add("Dr");
                if (Postvoucher == "Y")
                {
                    chkPost.Visible = false;
                }
                else
                {
                    chkPost.Visible = true;
                }

                cboDrCr.Text = "Cr";
                cboVoucherMode.Select();
                cboVoucherMode.SelectedIndex = 0;
                formatSerach();
                frmLabel.Text  = "Supplier Payment Status";
                GetFiscalYear();
            }

            catch (System.ServiceModel.CommunicationException commp)
            {

                MessageBox.Show(Utility.CommunicationErrorMsg, Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

        private void formatSerach()
        {
            lvwSearch.Items.Clear();
            lvwSearch.Columns.Add("Voucher No", 120, HorizontalAlignment.Left);
            lvwSearch.Columns.Add("Voucher Date", 130, HorizontalAlignment.Left);
            lvwSearch.Columns.Add("Ledger Name", 230, HorizontalAlignment.Left);
            lvwSearch.Columns.Add("Net Amount", 120, HorizontalAlignment.Left);
            lvwSearch.Columns.Add("Entry by", 150, HorizontalAlignment.Left);
        }

        private void txtSuppCode_KeyUp(object sender, KeyEventArgs e)
        {
            try
            {
                long result;
                int intCheck;
                if (long.TryParse(txtSuppCode.Text, out result))
                {
                    intCheck = 0;
                }
                else
                {
                    intCheck = 1;
                }

                SearchListViewsupplier(objSupp, intCheck, txtSuppCode.Text);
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

        private void DGSupplier_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Return)
            {
                
                int i = Convert.ToInt16(DGSupplier.CurrentRow.Index.ToString());

                txtScode.Text = "";
                txtsuppAmount.Text = "";
                cboIssueNo.Text = "";

                txtSuppCode.Text = DGSupplier.Rows[i].Cells[0].Value.ToString();
                txtSuppName.Text = DGSupplier.Rows[i].Cells[1].Value.ToString();
                txtScode.Text = DGSupplier.Rows[i].Cells[2].Value.ToString();
               
                GetJournalVoucher(txtScode.Text);
                cboIssueNo.Focus();
                DGSupplier.Visible = false;

            }
        }


    private void GetJournalVoucher(string strLedger)
    {
        cboIssueNo.Items.Clear();
        List<VoucherTransaction> objvc = accmSc.GetAgnstRefNoFromLedger(strLedger).ToList();
        if (objvc.Count() > 0)
        {
           
            foreach(VoucherTransaction vc in objvc)
            {
                cboIssueNo.Items.Add(vc.strRefNo);
            }
                
        }

        //cboIssueNo.ValueMember = "Key";
        //cboIssueNo.DisplayMember = "Value";
        //cboIssueNo.DataSource = accmSc.GetAgnstRefNoFromLedger(strLedger).ToList();


    
    }

    private void txtSuppCode_TextChanged(object sender, EventArgs e)
    {

    }

    private void cboIssueNo_KeyPress(object sender, KeyPressEventArgs e)
    {
        if (e.KeyChar == (char)Keys.Return)
        {
            GetAmount(cboIssueNo.Text);
            txtDrAmount.Focus();
        }
    }

     private void GetAmount(string strRefNo)
    {
        List <VoucherTransaction> objBou = accmSc.GetAmountFRefNo(strRefNo).ToList();
         if (objBou.Count > 0 )
         {
             foreach (VoucherTransaction vt in objBou)
             {
                 txtsuppAmount.Text = vt.dblNetDebitAmount.ToString();
                 txtDrAmount.Text = vt.dblNetDebitAmount.ToString();

             }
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
               
                txtNarration.Focus();

            }

        }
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
                    //lstLedger.Items.Add(ldr.strLedgerName);
                    DGLedger.Rows[j].Cells[0].Value = ldr.strLedgerCode;
                    DGLedger.Rows[j].Cells[1].Value = ldr.strLedgerName;
                    j = j + 1;
                }
                DGLedger.AllowUserToAddRows = false;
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



    private void cboIssueNo_SelectedIndexChanged(object sender, EventArgs e)
    {
        GetAmount(cboIssueNo.Text);
        //txtLedgerCode.Focus();
        
    }

    private void txtSuppCode_TextChanged_1(object sender, EventArgs e)
    {

    }

    private void cboIssueNo_Click(object sender, EventArgs e)
    {
        //GetAmount(cboIssueNo.Text);
        //txtLedgerCode.Focus();
    }

    private void cboIssueNo_TextChanged(object sender, EventArgs e)
    {
       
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
            txtCrAmount.ReadOnly = false ;
            GetJournalVoucher(txtScode.Text);
            txtSingleNarration.Focus();
            DGSupplier.Visible = false;
            DGLedger.Visible = false;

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
            GetBankInformation();
            txtCrAmount.Text = txtDrAmount.Text;
            txtSingleNarration.Focus();
            //}
        }
    }

    private void txtsuppAmount_KeyPress(object sender, KeyPressEventArgs e)
    {
        if (e.KeyChar == (char)Keys.Return)
        {
            //GetAmount(cboIssueNo.Text);
            txtLedgerCode.Focus();
        }
    }

    private void txtSingleNarration_KeyPress(object sender, KeyPressEventArgs e)
    {
        if (e.KeyChar == (char)Keys.Return)
        {
            //GetAmount(cboIssueNo.Text);
            txtCrAmount.Focus();
        }
    }

    private void txtDrAmount_KeyPress(object sender, KeyPressEventArgs e)
    {
        if (e.KeyChar == (char)Keys.Return)
        {
            //GetAmount(cboIssueNo.Text);
            if (grpBankInformation.Enabled)
            {
                txtChequeNo.Focus();
            }
            else
            {
                txtLedgerCode.Focus();
            }
           
        }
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

            if (txtDrAmount.Text.ToString()  != "" &&  txtDrAmount.Text.ToString()  != "0") 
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

        if (Utility.val(txtTotalDebit.Text) > Utility.val(txtsuppAmount.Text))
        {
            MessageBox.Show("Balance Amount mismatch", "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }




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



        return true;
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

            strissueNo = cboIssueNo.Text;

            List<Ledgers> objLedgers = accmSc.GetLedegrCode(lvwVoucher.Items[0].SubItems[0].Text).ToList();
            foreach (Ledgers ldr in objLedgers)
            {
                strLedgerCode = ldr.strLedgerCode;
            }
            VoucherTransaction objTran = this.PopulatevoucherTransaction(strLedgerCode,
                                                     "", "", "", "", 0, 0, "", intVoucherType, 0, "", 0, intMode);
            strVoucherNo = accmSc.SaveVoucherSetupSupp("",strissueNo, objTran);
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

                //CostCenterTransation objCost = this.PopulateCostCenter();
                //for (int C = 0; C < DGdown.Rows.Count - 1; C++)
                //{

                //    int k = accmSc.SaveCostCentertransaction(strVoucherNo, DGdown[0, C].Value.ToString(), dteVoucherDate.Text, DGdown[2, C].Value.ToString(),
                //                                                  DGdown[4, C].Value.ToString(), Convert.ToDouble(DGdown[5, C].Value), objCost);
                //}

            }

            if (j == 0)
            {
                MessageBox.Show(Utility.InsertMsg, Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (j > 0)
            {
                MessageBox.Show(Utility.InsertMsg, Utility.MessageSuccessCaption, MessageBoxButtons.OK, MessageBoxIcon.Information);
                //btnNew.PerformClick();
                txtSuppCode.Focus();
                //lvwVoucher.Items.Clear();
                txtVoucherNo.Text = strVoucherNo.ToString();
                //DGdown.Rows.Clear();
                //DGUP.Rows.Clear();
                lvwVoucher.Items.Clear();
                //txtNetTotal.Text = "0";
                //lblTotalAmount.Text = "0";
                txtTotalDebit.Text = "0";
                txtTotalCredit.Text = "0";
                txtVoucherNo.Text = "";
                dteVoucherDate.Text = "";
                txtSuppName.Text = "";
                txtSuppCode.Text = "";
                txtsuppAmount.Text = "";
                cboIssueNo.Items.Clear();
                cboIssueNo.Text = "";

                //GetVoucherAutoNo();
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
        if (chkPost.Checked == true)
        {
            objtran.PostStatus = "Y";
        }
        else
        {
            objtran.PostStatus = "N";
        }
        EntryParameter ep = new EntryParameter();
        ep.EntryBy = Utility.UserId;
        ep.CompanyID = Utility.CompanyID;
        ep.LocationID = Utility.LocationID;
        ep.MachineID = Utility.MachineID;
        objtran.EntryParameter = ep;
        return objtran;
    }

    private void btnSerach_Click(object sender, EventArgs e)
    {
        grpSerach.Visible = true;
        lvwSearch.Items.Clear();
        LoadListView();
    }

    private void lblClose_Click(object sender, EventArgs e)
    {
        grpSerach.Visible = false;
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
            lblAgnstRefNo.Visible = true;
            txtAgnstRefNo.Visible = true;
        }
        else
        {
            lblAgnstRefNo.Visible = false;
            txtAgnstRefNo.Visible = false;
        }

        GetEditDisplay(strvNo, intVoucherType);
       // LoadListView(strvNo);
        grpSerach.Visible = false;
        btnSave.Enabled = false;
        btnEdit.Enabled = true;
        CalculateTotal();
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
                txtAgnstRefNo.Text = tran.ModuleRefNo;
                if (tran.PostStatus == "Y")
                {
                    chkPost.Checked = true;
                }
                else
                {
                    chkPost.Checked = false;
                }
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

    private void lvwVoucher_DoubleClick(object sender, EventArgs e)
    {
        if (lvwVoucher.SelectedItems.Count > 0)
        {


            txtLedger.Text = lvwVoucher.FocusedItem.SubItems[0].Text;
            txtSingleNarration.Text = lvwVoucher.FocusedItem.SubItems[1].Text;
            txtDrAmount.Text = lvwVoucher.FocusedItem.SubItems[5].Text;
            txtCrAmount.Text = lvwVoucher.FocusedItem.SubItems[6].Text;
            if (Utility.val(txtDrAmount.Text) > 0)
            {
                //txtSuppCode.Text = lvwVoucher.FocusedItem.SubItems[0].Text;
                lblissueNo.Visible = false;
                cboIssueNo.Visible = false;
                txtDrAmount.ReadOnly = false;
                txtDrAmount.Enabled = true; // Enabled true/False
            }
            else
            {
                txtDrAmount.ReadOnly = false;
                txtDrAmount.Enabled = false; // Enabled true/False
            }

            if (Utility.val(txtCrAmount.Text) > 0)
            {
                txtCrAmount.ReadOnly = false;
                txtCrAmount.Enabled = true;
            }
            else
            {
                txtCrAmount.ReadOnly = false;
                txtCrAmount.Enabled = false;
            }

            cboDrCr.Text = lvwVoucher.FocusedItem.SubItems[7].Text;
           
            txtChequeNo.Text = lvwVoucher.FocusedItem.SubItems[2].Text;
            mskChequeDate.Text = lvwVoucher.FocusedItem.SubItems[3].Text;
            txtDrawnon.Text = lvwVoucher.FocusedItem.SubItems[4].Text;
            if (txtChequeNo.Text != "")
            {
                grpBankInformation.Enabled = true;
            }
            else
            {
                grpBankInformation.Enabled = false;
            }
            lngPos = lvwVoucher.FocusedItem.Index;
            strVoucherNo = "";
            var strResponse = MessageBox.Show("Do You  Want to Edit?", "Edit Button", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (strResponse == DialogResult.Yes)
            {
                txtLedger.Text = lvwVoucher.FocusedItem.Text;
                txtDrAmount.Text = lvwVoucher.FocusedItem.SubItems[5].Text;
                txtCrAmount.Text = lvwVoucher.FocusedItem.SubItems[6].Text;
                lvwVoucher.Items.RemoveAt(lvwVoucher.FocusedItem.Index);
                txtLedger.Focus();
            }
            //intMode = 1;
        }

        CalculateTotal();
    }

    private void cboVoucherMode_KeyPress(object sender, KeyPressEventArgs e)
    {
        if (e.KeyChar ==(char) Keys.Return)
        {
            dteVoucherDate.Focus();
        }
    }

    private void dteVoucherDate_KeyPress(object sender, KeyPressEventArgs e)
    {
        if (e.KeyChar == (char)Keys.Return)
        {
            txtSuppCode.Focus();
        }
    }

    private void txtChequeNo_KeyPress(object sender, KeyPressEventArgs e)
    {
        if (e.KeyChar == (char)Keys.Return)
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
            txtLedgerCode.Focus();
        }
    }

    private void txtNarration_KeyPress(object sender, KeyPressEventArgs e)
    {
        if (e.KeyChar == (char)Keys.Return)
        {
            btnSave.Focus();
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

    private void btnAdd_Click(object sender, EventArgs e)
    {
        frmSupplierRefNoSerach objfrm = new frmSupplierRefNoSerach();
        //objfrm.gstrSupplierCode = txtScode.Text.ToString();
        //objfrm.gstrSupplierName = txtSuppName.Text.ToString();
        objfrm.ShowDialog();
    }

   






    }
}
