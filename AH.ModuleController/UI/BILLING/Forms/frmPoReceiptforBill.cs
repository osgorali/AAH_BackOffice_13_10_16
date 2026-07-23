using System;
using AH.ModuleController.AccountsMSSR;
using AH.ModuleController.UI.BILLING.Forms;
using AH.ModuleController.UI.BILLING.Reports.Viewer;
using System.Linq;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using AH.DUtility;

namespace AH.ModuleController.UI.BILLING.Forms
{
    public partial class frmPoReceiptforBill : AH.Shared.UI.frmSmartFormStandard
    {
        AccountsMSSR.ACCMSWSClient accmSc = new AccountsMSSR.ACCMSWSClient();
        public frmPoReceiptforBill()
        {
            InitializeComponent();
        }

        private void FormatData(DataGridView dtv)
        {
            dtv.RowTemplate.Height = 30;
            dtv.DefaultCellStyle.Font = new Font("Tahoma", 10);
            dtv.Columns.Add(Create_Grid_Column("POID", "POID", 120, true, DataGridViewContentAlignment.TopLeft, true));//false
            dtv.Columns.Add(Create_Grid_Column("Vendor code", "Vendor code", 150, false, DataGridViewContentAlignment.TopLeft, true));//false
            dtv.Columns.Add(Create_Grid_Column("Vendor Name", "Vendor Name", 400, true, DataGridViewContentAlignment.TopLeft, true));//false
            dtv.Columns.Add(Create_Grid_Column("Receipt Date", "Receipt Date", 100, true, DataGridViewContentAlignment.TopLeft, false));//false
            dtv.Columns.Add(Create_Grid_Column("Bill Amount", "Bill Amount", 200, true, DataGridViewContentAlignment.TopLeft, true));//false
            dtv.Columns.Add(Create_Grid_Column_button("Delete", "Delete", "Delete", 60, true, DataGridViewContentAlignment.TopCenter, true));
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

        public DataGridViewButtonColumn Create_Grid_Column_button(string pname, string htext, string btext, int cwidth, Boolean true_false,
                                                                   DataGridViewContentAlignment Align, Boolean read_only)
        {
            DataGridViewButtonColumn col0 = new DataGridViewButtonColumn();
            col0.DataPropertyName = pname;
            col0.HeaderText = htext;
            col0.Text = btext;
            col0.DefaultCellStyle.ForeColor = Color.Yellow;
            col0.DefaultCellStyle.BackColor = Color.BlueViolet;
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

        private void frmPoReceiptforBill_Load(object sender, EventArgs e)
        {
            FormatData(DG);
        }

        private void frmpoSerach_Click(object sender, EventArgs e)
        {
            int inttype = 0;
            if (radInventory.Checked == true)
            {
                inttype = 0;
            }
            else
            {
                inttype = 1;
            }
            frmSerach objfrm = new frmSerach();
            objfrm.Status = "Bill";
            objfrm.strSuppCode = txtSupplierCode.Text;
            objfrm.inttype = inttype;
            objfrm.onAddAllButtonClicked = new frmSerach.AddAllClick(AddDataToReqListPo);
            objfrm.ShowDialog();
        }

        private void btnSerach_Click(object sender, EventArgs e)
        {
            int inttype = 0;
            if (radInventory.Checked == true)
            {
                inttype = 0;
            }
            else
            {
                inttype = 1;
            }
            frmSerach objfrm = new frmSerach();
            objfrm.inttype = inttype;
            objfrm.onAddAllButtonClicked = new frmSerach.AddAllClick(AddDataToReqList);
            objfrm.ShowDialog();
        }

        private void AddDataToReqList(List<Billling> tests, object sender, EventArgs e)
        {
            try
            {

                foreach (Billling ts in tests)
                {
                    txtSupplierCode.Text = ts.VendorId;
                    txtSupplierName.Text = ts.VendorName;
                }

            }
            catch (Exception ex)
            {
                return;
            }
        }

        private void AddDataToReqListPo(List<Billling> tests, object sender, EventArgs e)
        {
            try
            {

                foreach (Billling ts in tests)
                {
                    txtPoNo.Text = ts.PoNo;
                }

            }
            catch (Exception ex)
            {
                return;
            }
        }


        private void populateDataToGridDrug(DataGridView dtv, string poid)
        {
            short index = 0;

            //DG.Visible = true;
            DG.Rows.Clear();
            string strpoNo = "";
            List<Billling> list = new List<Billling>();
            list.Clear();
            if (radInventory.Checked == true)
            {
                list.AddRange(accmSc.GetBiiList(poid, "", "", "17").ToList());
            }
            else
            {
                list.AddRange(accmSc.GetBiiList(poid, "", "", "18").ToList());
            }
            for (int i = 0; i < DG.Rows.Count; i++)
            {
                if (DG[1, i].Value != null)
                {
                    strpoNo = DG[1, i].Value.ToString();
                }
                else
                {
                    strpoNo = "";
                }

                if (strpoNo == poid)
                {
                    return;
                }
            }

            foreach (Billling data in list)
            {
                string[] row = new string[] { data.PoNo,
                                              data.VendorId,
                                              data.VendorName,
                                              dteBillDate.Text ,
                                              data.dblNetAmount.ToString(),
                                              "Delete"
                                              



            };

                AddRowsToCollection(DG, row, index);
                index++;
                DG.AllowUserToAddRows = false;
            }

        }


        private void AddRowsToCollection(DataGridView dtv, string[] row, short index)
        {
            dtv.Rows.Insert(index, row);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            populateDataToGridDrug(DG, txtPoNo.Text);
        }

        private void DG_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex==5)
            {
                DG.Rows.RemoveAt(e.RowIndex);
            }
        }
        private Billling PopulateBilling()
        {
            int inttype = 0;
            Billling objgroups = new Billling();
            if (radInventory.Checked == true)
            {
                inttype = 0;
            }
            else
            {
                inttype = 1;
            }
            objgroups.intstatus = inttype;

            EntryParameter ep = new EntryParameter();
            ep.EntryBy = Utility.UserId;
            ep.CompanyID = Utility.CompanyID;
            ep.LocationID = Utility.LocationID;
            ep.MachineID = Utility.MachineID;
            objgroups.EntryParameter = ep;
            return objgroups;
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            string strpoNo = "", strSupplierID = "", strReceiptDate = "", strRemarks = "" ;
            double dblBillAmount = 0;
            int inttype=0;
            if (radInventory.Checked ==true)
            {
                inttype=0;
            }
            else
            {
                inttype=1;
            }

            short j = 0;
            try
            {
                Billling objBill = this.PopulateBilling();

                for (int i = 0; i < DG.Rows.Count; i++)
                {

                    if (DG[0, i].Value != null && DG[0, i].Value != "")
                    {
                        strpoNo = DG.Rows[i].Cells[0].Value.ToString();
                    }
                   
                    if (DG[1, i].Value != null && DG[1, i].Value != "")
                    {
                        strSupplierID = DG.Rows[i].Cells[1].Value.ToString();
                    }

                    if (DG[3, i].Value != null && DG[3, i].Value != "")
                    {
                        strReceiptDate = DG.Rows[i].Cells[3].Value.ToString();
                    }
                    if (DG[4, i].Value != null && DG[4, i].Value != "")
                    {
                        dblBillAmount = Convert.ToDouble(DG.Rows[i].Cells[4].Value.ToString());
                    }

                    if (txtRemarks.Text != "")
                    {
                        strRemarks = txtRemarks.Text;
                    }
                    else
                    {
                        strRemarks = "";
                    }

                    if (dblBillAmount == 0)
                    {
                        MessageBox.Show("Bill Amount Cannot be Zero");
                        return;
                    }

                    j = accmSc.InsertPoReceipt(strpoNo, strSupplierID, strReceiptDate, dblBillAmount, inttype, strRemarks, objBill);
                }

                if (j == 1)
                {
                    MessageBox.Show("PO Receipt Success....");
                    DG.Rows.Clear();
                    btnNew.PerformClick();
                    radInventory.Checked = true;

                }
                else
                {
                    MessageBox.Show("Error");
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            frmPoReceiptforBillList objfrm = new frmPoReceiptforBillList();
            objfrm.ShowDialog();
        }






    }
}
