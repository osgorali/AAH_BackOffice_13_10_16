using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Linq;
using System.Globalization;
using System.Windows.Forms;
using AH.DUtility;
using AH.ModuleController.AccountsMSSR;



namespace AH.ModuleController.UI.ACCMS.Forms
{
    public partial class frmPostVoucherCancel : AH.Shared.UI.frmSmartFormStandard
    {
        AccountsMSSR.ACCMSWSClient accmsc = new AccountsMSSR.ACCMSWSClient();
        List<VoucherTransaction> objTran;
        public frmPostVoucherCancel()
        {
            InitializeComponent();
        }


        private void FormatGrid()
        {
            lvwCancel.CheckBoxes = true;
            lvwCancel.Columns.Add("Voucher No", 150, HorizontalAlignment.Center);
            lvwCancel.Columns.Add("Voucher Date", 120, HorizontalAlignment.Left);
            lvwCancel.Columns.Add("Ledger Name", 250, HorizontalAlignment.Left);
            lvwCancel.Columns.Add("Month ID", 100, HorizontalAlignment.Left);
            lvwCancel.Columns.Add("Narration", 200, HorizontalAlignment.Left);
            lvwCancel.Columns.Add("Net Amount", 130, HorizontalAlignment.Left);

        }

        private void frmPostVoucherCancel_Load(object sender, EventArgs e)
        {
            FormatGrid();
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            lvwCancel.Items.Clear();
            objTran = accmsc.GetArchieve("Cancel", "", 0, dteFDate.Text.ToString(), dteTDate.Text.ToString(), "Y").ToList();
            if (objTran.Count>0)
            {
                foreach (VoucherTransaction ledgers in objTran)
                {
                    ListViewItem itm = new ListViewItem(ledgers.strRefNo.ToString());
                    itm.SubItems.Add(ledgers.strVoucherDate);
                    itm.SubItems.Add(ledgers.strLedgerName);
                    itm.SubItems.Add(ledgers.strChequeNo);
                    itm.SubItems.Add(ledgers.strDrawnon);
                    itm.SubItems.Add(ledgers.dblCreditAmount.ToString());
                    lvwCancel.Items.Add(itm);
                }
            }


        }

        private void textBox1_KeyUp(object sender, KeyEventArgs e)
        {
            SearchListView(objTran, textBox1.Text);
        }


        private void SearchListView(IEnumerable<VoucherTransaction> tests, string searchString = "")
        {
            IEnumerable<VoucherTransaction> query;
            //if ((searchString.Length > 0))
            //{
            query = tests;

           

           query = tests.Where(x => x.strRefNo.ToLower().Trim().Contains(searchString.ToLower().Trim()));


           lvwCancel.Items.Clear();
            try
            {
                foreach (VoucherTransaction ledgers in query)
                {
                    ListViewItem itm = new ListViewItem(ledgers.strRefNo.ToString());
                    itm.SubItems.Add(ledgers.strVoucherDate);
                    itm.SubItems.Add(ledgers.strLedgerName);
                    itm.SubItems.Add(ledgers.strChequeNo);
                    itm.SubItems.Add(ledgers.strDrawnon);
                    itm.SubItems.Add(ledgers.dblCreditAmount.ToString());
                    lvwCancel.Items.Add(itm);
                }


            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            long lngCount=0;
            try
            {
                var strResponse = MessageBox.Show("Do You  Want to Cancel?", "Cancel Button", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (strResponse == DialogResult.Yes)
                {
                    for (int i = 0; i < lvwCancel.Items.Count; i++)
                    {
                        if (lvwCancel.Items[i].Checked == true)
                        {
                            short k = accmsc.UpdateVoucherPost(lvwCancel.Items[i].Text.ToString(), Utility.UserId, "N", 2);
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
                    btnShow.PerformClick();

                }
            }
            catch (Exception ex)
            {

            }
            finally
            {
                MessageBox.Show(lngCount + " Records Cancel Successfully....");
            }
               
            

              


        }

        private void chkSelectAll_CheckedChanged(object sender, EventArgs e)
        {
            if (chkSelectAll.Checked == true)
            {

                for (int i = 0; i < lvwCancel.Items.Count; i++)
                {
                    lvwCancel.Items[i].Checked = true;

                }
            }
            else
            {
                for (int i = 0; i < lvwCancel.Items.Count; i++)
                {
                    lvwCancel.Items[i].Checked = false;

                }
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Under Construction....");
        }



    }
}
