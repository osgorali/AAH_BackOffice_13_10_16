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
    public partial class frmSearch : AH.Shared.UI.frmSmartFormStandard
    {
        AccountsMSSR.ACCMSWSClient accmSc = new AccountsMSSR.ACCMSWSClient();
        List<VoucherTransaction> objTran;
        public int intVoucherType { get; set; }
        public string strDate { set; get; }
        public string c { set; get; }
        public string Poststatus = "";
        public delegate void AddAllClick(List<VoucherTransaction> items, object sender, EventArgs e);
        public AddAllClick onAddAllButtonClicked;
        public frmSearch()
        {
            InitializeComponent();
           

        }
        private void formatSerach()
        {
            lvwVoucherDetails.Clear();

            lvwVoucherDetails.Items.Clear();
            lvwVoucherDetails.Columns.Add("Voucher No", 120, HorizontalAlignment.Left);
            lvwVoucherDetails.Columns.Add("Voucher Date", 130, HorizontalAlignment.Left);
            lvwVoucherDetails.Columns.Add("Ledger Name", 230, HorizontalAlignment.Left);
            lvwVoucherDetails.Columns.Add("Net Amount", 120, HorizontalAlignment.Left);
            lvwVoucherDetails.Columns.Add("Entry by", 220, HorizontalAlignment.Left);
            if (Poststatus=="N")
            {
                lvwVoucherDetails.CheckBoxes = true;
                btnEdit.Visible = true;
                chkPost.Visible = true;
            }
            else
            {
                lvwVoucherDetails.CheckBoxes = false;
                btnEdit.Visible = false;
                chkPost.Visible = false;
            }

        }

        private void SearchListView(IEnumerable<VoucherTransaction> tests, string searchString = "")
        {
            IEnumerable<VoucherTransaction> query;
            //if ((searchString.Length > 0))
            //{
                query = tests;

                if (chkVoucheNo.Checked == true)
                {
                   
                    query = tests.Where(x => x.strRefNo.ToLower().Trim().Contains(searchString.ToLower().Trim()));

                }
                else if (chkEntryby.Checked)
                {
                    query = (from test in tests
                             where test.entryby.StartsWith(searchString, StringComparison.OrdinalIgnoreCase)
                             select test);
                    
                }

                else if (chkAmount.Checked)
                {
                    query = (from test in tests
                             where test.dblNetDebitAmount.ToString().StartsWith(searchString, StringComparison.OrdinalIgnoreCase)
                             select test);
                }
                lvwVoucherDetails.Items.Clear();
                try
                {
                    foreach (VoucherTransaction tran in query)
                    {
                        ListViewItem itm = new ListViewItem(tran.strRefNo);
                        itm.SubItems.Add(tran.strVoucherDate.ToString());
                        itm.SubItems.Add(tran.strLedgerName);
                        itm.SubItems.Add(Convert.ToDouble(tran.dblNetDebitAmount).ToString());
                        itm.SubItems.Add(tran.entryby.ToString());
                        lvwVoucherDetails.Items.Add(itm);
                    }


                }
                catch (Exception ex)
                {
                    ex.ToString();
                }
            }
        //}
        private void LoadListView()
        {
            try
            {
                lvwVoucherDetails.Items.Clear();
                objTran = accmSc.GetVoucherTransactionDetails(intVoucherType, strDate, strDate, Poststatus).ToList();
                foreach (VoucherTransaction tran in objTran)
                {
                    ListViewItem itm = new ListViewItem(tran.strRefNo);
                    itm.SubItems.Add(tran.strVoucherDate.ToString());
                    itm.SubItems.Add(tran.strLedgerName);
                    itm.SubItems.Add(Convert.ToDouble(tran.dblNetDebitAmount).ToString());
                    itm.SubItems.Add(tran.entryby.ToString());
                    lvwVoucherDetails.Items.Add(itm);
                }
            }

            //catch (System.ServiceModel.CommunicationException commp)
            //{
            //    MessageBox.Show(Utility.CommunicationErrorMsg, Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //}
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }

        private void lvwVoucherDetails_DoubleClick(object sender, EventArgs e)
        {
            if (lvwVoucherDetails.SelectedItems.Count == 0)
            {
                return;
            }

            if (onAddAllButtonClicked != null)
                onAddAllButtonClicked(GetSelectedItem(), sender, e);
            this.Dispose();

            //frmVoucher frm = new frmVoucher(lvwVoucherDetails.FocusedItem.SubItems[0].Text.ToString(), intVoucherType);
           // this.Dispose();
            
        }
        private List<VoucherTransaction> GetSelectedItem()
        {
            List<VoucherTransaction> items = new List<VoucherTransaction>();
            VoucherTransaction itm = new VoucherTransaction();
            itm.strRefNo = lvwVoucherDetails.FocusedItem.SubItems[0].Text.ToString();
            itm.vintVoucherType = intVoucherType;

            items.Add(itm);
            //}
            return items;
        }
        private void pnlMain_Paint(object sender, PaintEventArgs e)
        {

        }

        private void frmSearch_Load(object sender, EventArgs e)
        {
            frmLabel.Text = GetVoucherName(intVoucherType);
            formatSerach();
            LoadListView();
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

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (lvwVoucherDetails.SelectedItems.Count > 0)
            {
                frmReportViewer frm = new frmReportViewer();
                frm.selector = ViewerSelector.Pvoucher;
                frm.intVoucherType = (int)(intVoucherType);
                frm.WhereCondition = lvwVoucherDetails.FocusedItem.SubItems[0].Text.ToString();
                frm.Where2 =Poststatus ;
                frm.strFromDate = strDate;
                frm.strToDate = strDate;
                frm.strBranchID = "0001";
                if (intVoucherType == (int)Utility.VoucherType.vtReceipt)
                {
                    frm.strControls = "IndividualRevenue";
                }
                else
                {
                    frm.strControls = "Individual";
                }
                frm.ShowDialog();
                frm.ShowDialog();
            }
        }

        private void chkVoucheNo_CheckedChanged(object sender, EventArgs e)
        {
            if (chkVoucheNo.Checked==true)
            {
                chkEntryby.Checked = false;
                chkAmount.Checked = false;
                chkDate.Checked = false;
                groupBox2.Visible = false;
            }
        }

        private void chkAmount_CheckedChanged(object sender, EventArgs e)
        {
            if (chkAmount.Checked==true)
            {
                chkVoucheNo.Checked = false;
                chkEntryby.Checked = false;
                chkDate.Checked = false;
                groupBox2.Visible = false;
            }
        }

        private void chkEntryby_CheckedChanged(object sender, EventArgs e)
        {
            if (chkEntryby.Checked==true)
            {
                chkAmount.Checked = false;
                chkVoucheNo.Checked = false;
                chkDate.Checked = false;
                groupBox2.Visible = false;
            }
        }

        private void txtSerach_KeyUp(object sender, KeyEventArgs e)
        {
            //if (txtSerach.Text != "")
            //{
            SearchListView(objTran, txtSerach.Text);
            //}
        }

        private void chkPost_CheckedChanged(object sender, EventArgs e)
        {
            if (chkPost.Checked == true)
            {

                for (int i = 0; i < lvwVoucherDetails.Items.Count; i++)
                {
                    lvwVoucherDetails.Items[i].Checked = true;

                }
            }
            else
            {
                for (int i = 0; i < lvwVoucherDetails.Items.Count; i++)
                {
                    lvwVoucherDetails.Items[i].Checked = false;

                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            long lngCount = 0;
            try
            {
                var strResponse = MessageBox.Show("Do You  want to Post?", "Post Button", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (strResponse == DialogResult.Yes)
                {
                    for (int i = 0; i < lvwVoucherDetails.Items.Count; i++)
                    {
                        if (lvwVoucherDetails.Items[i].Checked == true)
                        {
                            short k = accmSc.UpdateVoucherPost(lvwVoucherDetails.Items[i].Text.ToString(), Utility.UserId, "Y", 1);
                            if (k == 0)
                            {
                                MessageBox.Show(Utility.InsertMsg, Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                            else
                            {
                                lngCount = lngCount + 1;

                            }

                        }
                    }
                    LoadListView();
                }
            }
            catch (Exception ex)
            {

            }
            finally
            {
                MessageBox.Show(lngCount + " Records Post Successfully....");
            }
        }

        private void chkDate_Click(object sender, EventArgs e)
        {
            if (chkDate.Checked == true)
            {
                chkEntryby.Checked = false;
                chkAmount.Checked = false;
                chkVoucheNo.Checked = false;
                groupBox2.Visible = true;
            }
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            lvwVoucherDetails.Items.Clear();
            objTran.Clear();
            objTran = accmSc.GetVoucherTransactionDetails(intVoucherType, dtStartDate.Value.ToShortDateString(), dtEndDate.Value.ToShortDateString(), Poststatus).ToList();
            foreach (VoucherTransaction tran in objTran)
            {
                ListViewItem itm = new ListViewItem(tran.strRefNo);
                itm.SubItems.Add(tran.strVoucherDate.ToString());
                itm.SubItems.Add(tran.strLedgerName);
                itm.SubItems.Add(Convert.ToDouble(tran.dblNetDebitAmount).ToString());
                itm.SubItems.Add(tran.entryby.ToString());
                lvwVoucherDetails.Items.Add(itm);
            }
            
        }






    }
}
