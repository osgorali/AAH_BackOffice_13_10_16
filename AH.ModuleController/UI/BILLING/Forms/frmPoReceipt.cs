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
    public partial class frmPoReceipt : AH.Shared.UI.frmSmartFormStandard
    {
        AccountsMSSR.ACCMSWSClient accmSc = new AccountsMSSR.ACCMSWSClient();
        public frmPoReceipt()
        {
            InitializeComponent();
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

        private void frmpoSerach_Click(object sender, System.EventArgs e)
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
            objfrm.Status = "Po";
            objfrm.strSuppCode = txtSupplierCode.Text;
            objfrm.inttype = inttype;
            objfrm.onAddAllButtonClicked = new frmSerach.AddAllClick(AddDataToReqListPo);
            objfrm.ShowDialog();
        }

        private void frmPoReceipt_Load(object sender, System.EventArgs e)
        {
            txtPoNo.Focus();
            FormatData(DG);
           
        }
        private void FormatData(DataGridView dtv)
        {
            DG.RowTemplate.Height = 30;
            DG.DefaultCellStyle.Font = new Font("Tahoma", 10);
            DG.Columns.Add(Create_Grid_Column("POID", "POID", 150, true, DataGridViewContentAlignment.TopLeft, true));//false
            DG.Columns.Add(Create_Grid_Column("GRNO", "GRNO", 140, true, DataGridViewContentAlignment.TopLeft, true));
            DG.Columns.Add(Create_Grid_Column("Vendor code", "Vendor code", 100, false, DataGridViewContentAlignment.TopLeft, true));//false
            DG.Columns.Add(Create_Grid_Column("Vendor Name", "Vendor Name", 370, true, DataGridViewContentAlignment.TopLeft, true));//false
            DG.Columns.Add(Create_Grid_Column("GMR Date", "GMR Date", 100, true, DataGridViewContentAlignment.TopLeft, true));//false
            DG.Columns.Add(Create_Grid_Column("Bill No", "Bill No", 100, true, DataGridViewContentAlignment.TopLeft, false));//false
            DG.Columns.Add(Create_Grid_Column("Bill Date", "Bill Date", 100, true, DataGridViewContentAlignment.TopLeft, false));//false
            DG.Columns.Add(Create_Grid_Column("Receipt Date", "Receipt Date", 100, true, DataGridViewContentAlignment.TopLeft, false));//false
            DG.Columns.Add(Create_Grid_Column("Bill Amount", "Bill Amount", 110, true, DataGridViewContentAlignment.TopLeft, true));//false
            DG.Columns.Add(Create_Grid_Column("Certify Amount", "Certify Amount", 110, true, DataGridViewContentAlignment.TopLeft, false));//false
            DG.Columns.Add(Create_Grid_Column_button("Delete", "Delete", "Delete", 60, true, DataGridViewContentAlignment.TopCenter, true));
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

        private void btnAdd_Click(object sender, System.EventArgs e)
        {

            populateDataToGridDrug(DG, txtPoNo.Text);
        }
        private void populateDataToGridDrug(DataGridView dtv, string poid)
        {
            short index = 0;
            string VendorId = "";
            string VendorName = "";

            //DG.Visible = true;
            // DG.Rows.Clear();
            string strpoNo = "";
            List<Billling> list = new List<Billling>();
            list.Clear();
            if (radInventory.Checked == true)
            {
                list.AddRange(accmSc.GetBiiList(poid, "", "", "4").ToList());
            }
            else
            {
                list.AddRange(accmSc.GetBiiList(poid, "", "", "14").ToList());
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
            dtv.Rows.Clear();
            foreach (Billling data in list)
            {
                VendorId = data.VendorId;
                VendorName = data.VendorName;
                //string[] row ;


                string[] row = new string[] {  data.PoNo,
                                              data.GmrNo , 
                                              data.VendorId,
                                              data.VendorName,
                                              data.PoDate,
                                              txtBillNo.Text,
                                              dteBillDate.Text ,
                                              dteReceiptDate.Text,
                                              (data.dblNetAmount-data.dblCertifyAmnt).ToString() ,
                                               (data.dblNetAmount-data.dblCertifyAmnt).ToString() ,
                                              "Delete"
                                              



           

                };
            

                AddRowsToCollection(DG, row, index);
                index++;
                DG.AllowUserToAddRows = false;
            }
            txtSupplierCode.Text = VendorId;
            txtSupplierName.Text = VendorName;

        }


        private void AddRowsToCollection(DataGridView dtv, string[] row, short index)
        {
           // dtv.Rows.Clear();
         //   dtv.AllowUserToAddRows = true;
            dtv.Rows.Insert(index, row);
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
            string strGrNo = "", strpoNo = "", strSupplierID = "", strReceiptDate = "", strgmrDate = "", strBillNo = "", strBillDate = "", strRemarks = "", strFwtoAc = "";
            double dblBillAmount = 0, dblCertifyAmount = 0;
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
                        strGrNo = DG.Rows[i].Cells[1].Value.ToString();
                    }
                    if (DG[2, i].Value != null && DG[2, i].Value != "")
                    {
                        strSupplierID = DG.Rows[i].Cells[2].Value.ToString();
                    }
                    if (DG[4, i].Value != null && DG[4, i].Value != "")
                    {
                        strgmrDate = DG.Rows[i].Cells[4].Value.ToString();
                    }
                    if (DG[5, i].Value != null && DG[5, i].Value != "")
                    {
                        strBillNo = DG.Rows[i].Cells[5].Value.ToString();
                    }
                    if (DG[6, i].Value != null && DG[6, i].Value != "")
                    {
                        strBillDate = DG.Rows[i].Cells[6].Value.ToString();
                    }

                    if (DG[7, i].Value != null && DG[7, i].Value != "")
                    {
                        strReceiptDate = DG.Rows[i].Cells[7].Value.ToString();
                    }
                    if (DG[8, i].Value != null && DG[8, i].Value != "")
                    {
                        dblBillAmount = Convert.ToDouble(DG.Rows[i].Cells[8].Value.ToString());
                    }
                    if (DG[9, i].Value != null && DG[9, i].Value != "")
                    {
                        dblCertifyAmount = Convert.ToDouble(DG.Rows[i].Cells[9].Value.ToString());
                    }

                    if (dblCertifyAmount > dblBillAmount)
                    {
                        MessageBox.Show("Certify Amount Cannot be Greter than Bill Amount");
                        return;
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
                    if (strBillNo == "")
                    {
                        MessageBox.Show("Bill No Cannot be Empty");
                        return;
                    }

                    j = accmSc.InsertBillReceipt(strBillNo, strReceiptDate, strSupplierID, strBillDate, strpoNo, strGrNo, dblBillAmount, dblCertifyAmount, strRemarks, objBill);
                }



                if (j == 1)
                {
                    MessageBox.Show("Receipt Success....");
                    DG.Rows.Clear();
                    string invChecked = radInventory.Checked.ToString();
                    string pharChecked = radPhramacy.Checked.ToString();
                    btnNew.PerformClick();
                    if (invChecked == "True")
                    {
                        radInventory.Checked = true;
                    }
                    else
                    {
                        radInventory.Checked = false;
                    }
                    if (pharChecked == "True")
                    {
                        radPhramacy.Checked = true;
                    }
                    else
                    {
                        radPhramacy.Checked = false;
                    }
                    txtPoNo.Focus();
                    
                   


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

        private void DG_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 10)
            {
                DG.Rows.RemoveAt(e.RowIndex);
            }
        }

        private void btnList_Click(object sender, EventArgs e)
        {

        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            frmBillReceiptList objfrm = new frmBillReceiptList();
            objfrm.ShowDialog();
        }

        private void txtPoNo_TextChanged(object sender, EventArgs e)
        {
            populateDataToPO();
        }

        private void populateDataToPO()
        {

            short index = 0;

            //DG.Visible = true;
            // DG.Rows.Clear();
            string strpoNo = "";
            string PONO = txtPoNo.Text.ToString();
            List<Billling> list = new List<Billling>();
            list.Clear();
            if (radInventory.Checked == true)
            {
                list.AddRange(accmSc.GetBiiListForGrn(PONO, "", "", "50").ToList());
            }
            else
            {
                //  list.AddRange(accmSc.GetBiiListForGrn(poid, "", "", "14").ToList());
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

                if (strpoNo == PONO)
                {
                    return;
                }
            }

            foreach (Billling data in list)
            {
                string[] row = new string[] {  data.PoNo,
                                              data.GmrNo , 
                                              data.VendorId,
                                              data.VendorName,
                                              data.PoDate,
                                              txtBillNo.Text,
                                              dteBillDate.Text ,
                                              dteReceiptDate.Text,
                                              (data.dblNetAmount-data.dblCertifyAmnt).ToString() ,
                                               (data.dblNetAmount-data.dblCertifyAmnt).ToString() ,
                                              "Delete"
                                              



            };

                AddRowsToCollection(DG, row, index);
                index++;
                DG.AllowUserToAddRows = false;
            }
        }

        private void dteReceiptDate_ValueChanged(object sender, EventArgs e)
        {

        }

        private void btnGrnWiseAdd_Click(object sender, EventArgs e)
        {
            populateDataGrnWiseGridDrug(DG, txtPoNo.Text);
        }
        private void populateDataGrnWiseGridDrug(DataGridView dtv, string poid)
        {
            short index = 0;
            string VendorId = "";
            string VendorName = "";

            //DG.Visible = true;
            // DG.Rows.Clear();
            string strpoNo = "";
            List<Billling> list = new List<Billling>();
            list.Clear();
            if (radInventory.Checked == true)
            {
                list.AddRange(accmSc.GetBiiList(txtGrnNo.Text, "", "", "51").ToList());
            }
            else
            {
                list.AddRange(accmSc.GetBiiList(txtGrnNo.Text, "", "", "52").ToList());
            }
            //for (int i = 0; i < DG.Rows.Count; i++)
            //{
            //    if (DG[1, i].Value != null)
            //    {
            //        strpoNo = DG[1, i].Value.ToString();
            //    }
            //    else
            //    {
            //        strpoNo = "";
            //    }

            //    if (strpoNo == poid)
            //    {
            //        return;
            //    }
            //}
            dtv.Rows.Clear();
            foreach (Billling data in list)
            {
                VendorId = data.VendorId;
                VendorName = data.VendorName;
                //string[] row ;


                string[] row = new string[] {  data.PoNo,
                                              data.GmrNo , 
                                              data.VendorId,
                                              data.VendorName,
                                              data.PoDate,
                                              txtBillNo.Text,
                                              dteBillDate.Text ,
                                              dteReceiptDate.Text,
                                              (data.dblNetAmount-data.dblCertifyAmnt).ToString() ,
                                               (data.dblNetAmount-data.dblCertifyAmnt).ToString() ,
                                              "Delete"
                                              



           

                };


                AddRowsToCollection(DG, row, index);
                index++;
                DG.AllowUserToAddRows = false;
            }
            txtSupplierCode.Text = VendorId;
            txtSupplierName.Text = VendorName;

        }




        //private void AddRowsToCollection(DataGridView dtv, string[] row, short index)
        //{
        //    dtv.Rows.Insert(index, row);
        //}
        //private Billling PopulateBilling()
        //{
        //    int inttype = 0;
        //    Billling objgroups = new Billling();
        //    if (radInventory.Checked==true)
        //    {
        //        inttype=0;
        //    }
        //    else
        //    {
        //        inttype=1;
        //    }
        //    objgroups.intstatus = inttype;

        //    EntryParameter ep = new EntryParameter();
        //    ep.EntryBy = Utility.UserId;
        //    ep.CompanyID = Utility.CompanyID;
        //    ep.LocationID = Utility.LocationID;
        //    ep.MachineID = Utility.MachineID;
        //    objgroups.EntryParameter = ep;
        //    return objgroups;
        //}
        //}

    }
}


