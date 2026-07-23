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
    public partial class frmApprovedBillEntry : AH.Shared.UI.frmSmartFormStandard
    {

        public frmApprovedBillEntry()
        {
            InitializeComponent();
        }

        private void FormatDataAccms(DataGridView dtv)
        {
            DG.Columns.Add(Create_Grid_Column("DR/CR", "DR/CR", 100, true, DataGridViewContentAlignment.TopLeft, true));
            DG.Columns.Add(Create_Grid_Column("Code", "Code", 150, false, DataGridViewContentAlignment.TopLeft, true));//false
            DG.Columns.Add(Create_Grid_Column("Particulars", "Particulars", 470, true, DataGridViewContentAlignment.TopLeft, true));//false
            DG.Columns.Add(Create_Grid_Column("Narration", "Narration", 200, true, DataGridViewContentAlignment.TopLeft, true));//false
            DG.Columns.Add(Create_Grid_Column("Dr Amount", "Dr Amount", 150, true, DataGridViewContentAlignment.TopLeft, true));//false
            DG.Columns.Add(Create_Grid_Column("Cr Amount", "Cr Amount", 150, true, DataGridViewContentAlignment.TopLeft, true));//false
            DG.Columns.Add(Create_Grid_Column_button("Delete", "Delete", "Delete", 90, true, DataGridViewContentAlignment.TopCenter, true));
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

        private void btnShow_Click(object sender, EventArgs e)
        {
            frmBillTrackingList objfrm = new frmBillTrackingList();
            objfrm.strStoreType = "";
            objfrm.onAddAllButtonClicked = new frmBillTrackingList.AddAllClick(AddDataToReqList);
            objfrm.strForm = "A";
            objfrm.fdate = "1";
            objfrm.tDate = "";
            objfrm.ShowDialog();
        }


        private void AddDataToReqListSupplier(List<Billling> tests, object sender, EventArgs e)
        {
            try
            {
                int selRaw;
                foreach (Billling ts in tests)
                {
                   
                    txtLedgerCode.Text = ts.VendorId;
                    txtCrLedger.Text = ts.VendorName;
                    if (txtCrAmount.Text != "")
                    {
                        txtCrAmount.Text = (Math.Abs(Convert.ToDouble(txtDrAmount.Text) - Convert.ToDouble(txtCrAmount.Text))).ToString();
                    }
                    else
                    {
                        txtCrAmount.Text = txtDrAmount.Text;
                    }
                    txtDrSupplier.Focus();
                }


                
            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.ToString(), Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
        }

        private void frmApprovedBillEntry_Load(object sender, EventArgs e)
        {
            FormatDataAccms(DG);
        }

        private void btnCr_Click(object sender, EventArgs e)
        {
            frmSerach objfrm = new frmSerach();
            objfrm.strStoreType = "";
            objfrm.onAddAllButtonClicked = new frmSerach.AddAllClick(AddDataToReqListSupplier);
            //objfrm.strForm = "A";
            objfrm.fdate = "1";
            objfrm.tDate = "";
            objfrm.ShowDialog();
        }



        private void AddDataToReqList(List<Billling> tests, object sender, EventArgs e)
        {
            try
            {
              
                foreach (Billling ts in tests)
                {
                    txtbillKey.Text = ts.BillUniqueKey;
                    txtGmrNo.Text = ts.PoNo;
                    txtSupplierCode.Text = ts.VendorId;
                    txtDrSupplier.Text = ts.VendorName;
                    txtDrAmount.Text = ts.BillAmount.ToString();
                    txtDrSupplier.Focus();
                }


               
            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.ToString(), Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            int selraw ;
            if (txtDrAmount.Text =="" && txtDrAmount.Text =="0")
            {
                MessageBox.Show("Debit Amount Cannot be Empty");
                txtDrAmount.Focus();
                return;
            }
            if (txtDrSupplier.Text == "" && txtDrAmount.Text == "0")
            {
                MessageBox.Show("Supplier Ledger Cannot be Empty");
                txtDrSupplier.Focus();
                return;
            }
            if (txtCrLedger.Text == "" && txtDrAmount.Text == "0")
            {
                MessageBox.Show("Credit Ledger Cannot be Empty");
                txtCrLedger.Focus();
                return;
            }
            if (txtCrAmount.Text == "" && txtCrAmount.Text =="0")
            {
                MessageBox.Show("Credit Amount Cannot be Empty");
                txtDrAmount.Focus();
                return;
            }


            if (txtDrSupplier.Text != "")
            {

                selraw = 1;
                selraw = selraw - 1;
                if (selraw == -1)
                {
                    selraw = 0;
                }
                DG.Rows.Add(1);
                DG[0, selraw].Value = "Dr";
                DG[1, selraw].Value = txtSupplierCode.Text;
                DG[2, selraw].Value = txtDrSupplier.Text;
                DG[3, selraw].Value = txtRemarks.Text;
                DG[4, selraw].Value = txtDrAmount.Text;
                DG[5, selraw].Value = 0;
                
                selraw = Convert.ToInt16(DG.Rows.Count) - 1;
                DG.Rows.Add(1);
                DG[0, selraw].Value = "Cr";
                DG[1, selraw].Value = txtLedgerCode.Text;
                DG[2, selraw].Value = txtCrLedger.Text;
                DG[3, selraw].Value = txtRemarks.Text;
                DG[4, selraw].Value = 0;
                DG[5, selraw].Value = txtCrAmount.Text;

                DG.AllowUserToAddRows = false;

            }
            else
            {
                DG.Rows.Add(1);
                selraw = Convert.ToInt16(DG.Rows.Count) - 1;
                
                DG[0, selraw].Value = "Cr";
                DG[1, selraw].Value = txtLedgerCode.Text;
                DG[2, selraw].Value = txtCrLedger.Text;
                DG[3, selraw].Value = txtRemarks.Text;
                DG[4, selraw].Value = 0;
                DG[5, selraw].Value = txtCrAmount.Text;
               
            }
            DG.AllowUserToAddRows = false;
            txtDrSupplier.Text = "";
            txtLedgerCode.Text = "";
            txtSupplierCode.Text = "";
            txtCrLedger.Text = "";
            txtRemarks.Text = "";
            txtCrAmount.Text = "";
            txtDrAmount.Text = "";
            txtbillKey.Text = "";

            mCalculateTotal();

        }
        private void mCalculateTotal()
        {
            double dblDrTotal = 0,dblCrTotal=0;

            for(int i=0;i< DG.Rows.Count ;i++)
            {
                dblDrTotal = dblDrTotal + Convert.ToDouble(DG.Rows[i].Cells[4].Value);
                dblCrTotal = dblCrTotal + Convert.ToDouble(DG.Rows[i].Cells[5].Value);
            }

            lblDrTotal.Text = dblDrTotal.ToString();
            lblCrAmount.Text = dblCrTotal.ToString();
           
        }
        private void DG_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex ==6)
            {
                DG.Rows.RemoveAt(Convert.ToInt16(e.RowIndex));
                mCalculateTotal();
            }
        }














    }
}
