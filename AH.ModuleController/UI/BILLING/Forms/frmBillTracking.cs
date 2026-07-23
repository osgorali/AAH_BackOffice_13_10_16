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
    public partial class frmBillTracking : AH.Shared.UI.frmSmartFormStandard
    {
        //INVMSSR.INVMSWSClient invSr = new INVMSSR.INVMSWSClient();
        //FNBSR.FNBWSClient fnbs = new FNBSR.FNBWSClient();
        
        AccountsMSSR.ACCMSWSClient accmSc = new AccountsMSSR.ACCMSWSClient();

        List<Billling> objBill;
        private const string mcGROUP_PREFIX = "G_";
        public frmBillTracking()
        {
            InitializeComponent();
        }

        private void frmBillTracking_Load(object sender, EventArgs e)
        {
            cboStoreType.ValueMember = "stroreType";
            cboStoreType.DisplayMember = "stroreTypeTitle";
            cboStoreType.DataSource = accmSc.GetStrotetYpe();
            FormatData(DG);
            cboYear.Text = DateTime.Now.ToString("yyyy");
            mLoadMonthTree("",DateTime.Now.ToString("yyyy"));

            //cboSupplierName.ValueMember = "VendorId";
            //cboSupplierName.DisplayMember = "VendorName";
            //cboSupplierName.DataSource = accmSc.GetSupplier().ToList();

            //DG[10, 1].Style.BackColor = Color.Red;
        }

        private void FormatData(DataGridView dtv)
        {
            DG.RowTemplate.Height = 30;
            DG.DefaultCellStyle.Font = new Font("Tahoma", 10);
            DG.Columns.Add(Create_Grid_Column("GRNO", "GRNO", 140, true, DataGridViewContentAlignment.TopLeft, true));
            DG.Columns.Add(Create_Grid_Column("POID", "POID", 150, true, DataGridViewContentAlignment.TopLeft, true));//false
            DG.Columns.Add(Create_Grid_Column("Vendor code", "Vendor code", 100, false, DataGridViewContentAlignment.TopLeft, true));//false
            DG.Columns.Add(Create_Grid_Column("Vendor Name", "Vendor Name", 300, true, DataGridViewContentAlignment.TopLeft, true));//false
            DG.Columns.Add(Create_Grid_Column("Bill Rcecipt Date", "Bill Rcecipt Date", 100, true, DataGridViewContentAlignment.TopLeft, true));//false
            DG.Columns.Add(Create_Grid_Column("Bill No", "Bill No", 100, false, DataGridViewContentAlignment.TopLeft, false));//false
            DG.Columns.Add(Create_Grid_Column("Bill Date", "Bill Date", 100, true, DataGridViewContentAlignment.TopLeft, false));//false
            DG.Columns.Add(Create_Grid_Column("Bill Amount", "Bill Amount", 100, true, DataGridViewContentAlignment.TopLeft, true));//false
            DG.Columns.Add(Create_Grid_Column("Certify Amount", "Certify Amount", 100, true, DataGridViewContentAlignment.TopLeft, true));//false
            DG.Columns.Add(Create_Grid_Column("Remarks", "Remarks", 150, true, DataGridViewContentAlignment.TopLeft, false ));//false
            DG.Columns.Add(Create_Grid_Column_button("Send", "Send", "Send", 50, true, DataGridViewContentAlignment.TopCenter, true));
            DG.Columns.Add(Create_Grid_Column("FW to A/C", "FW to A/C", 120, true, DataGridViewContentAlignment.TopLeft, false));//false
            DG.Columns.Add(Create_Grid_Column_buttonnew("Delete", "Delete", "Delete", 60, true, DataGridViewContentAlignment.TopCenter, true));
            DG.Columns.Add(Create_Grid_Column("Status", "status", 150, false, DataGridViewContentAlignment.TopLeft, false));//false
            DG.Columns.Add(Create_Grid_Column_button("+", "+", "+", 60, true, DataGridViewContentAlignment.TopCenter, true));
            DG.Columns.Add(Create_Grid_Column("key", "key", 150, false, DataGridViewContentAlignment.TopLeft, false));//false

        }

        //private void FormatDataManual(DataGridView dtv)
        //{

        //    DG.Columns.Add(Create_Grid_Column("GRNO", "GRNO", 140, true, DataGridViewContentAlignment.TopLeft, false));
        //    DG.Columns.Add(Create_Grid_Column("POID", "POID", 150, true, DataGridViewContentAlignment.TopLeft, false));//false
        //    DG.Columns.Add(Create_Grid_Column("Vendor code", "Vendor code", 100, false, DataGridViewContentAlignment.TopLeft, false));//false
        //    DG.Columns.Add(Create_Grid_Column("Vendor Name", "Vendor Name", 200, true, DataGridViewContentAlignment.TopLeft, false));//false
        //    DG.Columns.Add(Create_Grid_Column("GMR Date", "GMR Date", 100, true, DataGridViewContentAlignment.TopLeft, false));//false
        //    DG.Columns.Add(Create_Grid_Column("Challan No", "Challan No", 100, true, DataGridViewContentAlignment.TopLeft, false));//false
        //    DG.Columns.Add(Create_Grid_Column("GMR Date", "GMR Date", 100, true, DataGridViewContentAlignment.TopLeft, false));//false
        //    DG.Columns.Add(Create_Grid_Column("Bill Amount", "Bill Amount", 150, true, DataGridViewContentAlignment.TopLeft, false));//false
        //    DG.Columns.Add(Create_Grid_Column("Remarks", "Remarks", 150, true, DataGridViewContentAlignment.TopLeft, false));//false
        //    DG.Columns.Add(Create_Grid_Column_button("Send", "Send", "Send", 90, true, DataGridViewContentAlignment.TopCenter, true));

        //}

        public DataGridViewButtonColumn Create_Grid_Column_button(string pname, string htext, string btext, int cwidth, Boolean true_false,
                                                                    DataGridViewContentAlignment Align, Boolean read_only)
        {
            DataGridViewButtonColumn col0 = new DataGridViewButtonColumn();
            col0.DataPropertyName = pname;
            col0.HeaderText = htext;
            col0.Text = btext;
            col0.DefaultCellStyle.ForeColor = Color.Yellow;
            col0.DefaultCellStyle.BackColor = Color.Gray;
            col0.Visible = true_false;
            col0.DefaultCellStyle.Alignment = Align;
            col0.Width = cwidth;
            col0.ReadOnly = read_only;
            return col0;
        }
        public DataGridViewButtonColumn Create_Grid_Column_buttonnew(string pname, string htext, string btext, int cwidth, Boolean true_false,
                                                                   DataGridViewContentAlignment Align, Boolean read_only)
        {
            DataGridViewButtonColumn col0 = new DataGridViewButtonColumn();
            col0.DataPropertyName = pname;
            col0.HeaderText = htext;
            col0.Text = btext;
            col0.DefaultCellStyle.ForeColor = Color.White;
            col0.DefaultCellStyle.BackColor = Color.Red;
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

        private void mLoadMonthTree(string strStoreType,string strYear)
        {

            string strMonthType = "";
            string strDate = "";
            DateTime dteDate;
            System.Windows.Forms.TreeNode oNodex = null;
            int i = 0;
            //string strSelection;
            ////strSelection = tvNode.SelectedNode.Text;
            this.tvNode.Nodes.Clear();

            for (int intNode = 1; intNode <= 12; intNode++)
            {
                string strMonthName = GetMonth(intNode);
                oNodex = tvNode.Nodes.Add(mcGROUP_PREFIX + strMonthName, strMonthName, "");
                oNodex.Expand();
            }

            //if (Vtype == 2)
            //{
             objBill = accmSc.GetAllPoFromStroreType(strStoreType, strYear).ToList();

             foreach (Billling inv in objBill)
             {

                 int intMonth = Convert.ToDateTime(inv.PoDate).Month;
                 strMonthType = GetMonth(intMonth);
                 if (strDate != inv.PoDate)
                 {
                     oNodex = tvNode.Nodes.Find(mcGROUP_PREFIX + strMonthType, true)[0].Nodes.Add(mcGROUP_PREFIX + inv.PoDate, inv.PoDate, "closed");
                     //dteDate = Convert.ToDateTime(inv.PoDate);
                     //strDate = dteDate.ToString("dd/MM/yyyy");
                     strDate = inv.PoDate;
                     oNodex.Expand();
                 }
                 //oNodex.Expand();
             }

                foreach (Billling inv in objBill)
                {
                    oNodex = tvNode.Nodes.Find(mcGROUP_PREFIX + inv.PoDate, true)[0].Nodes.Add(mcGROUP_PREFIX + inv.PoNo, inv.PoNo, "closed");
                    oNodex.Expand();
                }
          

        }

        private static string GetMonth(int intDay)
        {
            string Month = "";
            if (intDay == 1)
            {
                Month = "January";
            }
            else if (intDay == 2)
            {
                Month = "February";
            }
            else if (intDay == 3)
            {
                Month = "March";
            }
            else if (intDay == 4)
            {
                Month = "April";
            }
            else if (intDay == 5)
            {
                Month = "May";
            }
            else if (intDay == 6)
            {
                Month = "June";
            }
            else if (intDay == 7)
            {
                Month = "July";
            }
            else if (intDay == 8)
            {
                Month = "August";
            }
            else if (intDay == 9)
            {
                Month = "September";
            }
            else if (intDay == 10)
            {
                Month = "October";
            }
            else if (intDay == 11)
            {
                Month = "November";
            }
            else if (intDay == 12)
            {
                Month = "December";
            }
            return Month;
        }

        private void cboStoreType_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (cboStoreType.SelectedValue != "--Select--" && cboStoreType.SelectedValue != "")
            {
                mLoadMonthTree(cboStoreType.SelectedValue.ToString(), cboYear.Text);
            }
            
        }

        private void cboYear_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboStoreType.SelectedValue != "--Select--" && cboStoreType.SelectedValue != "")
            {
                mLoadMonthTree(cboStoreType.SelectedValue.ToString(), cboYear.Text);
            }
        }

       

        private void AddDataToReqList(List<Billling> tests, object sender, EventArgs e)
        {
            try
            {
                DG.Rows.Clear();
                int selRaw;
                 DG.AllowUserToAddRows = true;
                selRaw = Convert.ToInt16(DG.RowCount.ToString());
                selRaw = selRaw - 1;
                DG.Rows.Add(1);
                foreach (Billling ts in tests)
                {
                    populateDataToGridDrug(DG, ts.BillUniqueKey);
                }
                DG.AllowUserToAddRows = false;
            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.ToString(), Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
        }

        private void tvNode_AfterSelect(object sender, TreeViewEventArgs e)
        {
            string strPOID = tvNode.SelectedNode.Text;
            foreach (Billling objscm in objBill)
            {
                if (strPOID == objscm.PoNo)
                {
                    //txtPOID.Text = strPOID;
                var results = objscm.PoNo.Split(new string[] { "~" }, StringSplitOptions.None);
                populateDataToGridDrug(DG, results[1].ToString());
                }
            }
        }



        private void populateDataToGridDrug(DataGridView dtv, string BillRefKey)
        {
            short index = 0;

            //DG.Visible = true;
            //DG.Rows.Clear();
            string strpoNo = "";
            List<Billling> list = new List<Billling>();
            list.Clear();
            if (cboStoreType.SelectedValue.ToString() == "10")
            {
                list.AddRange(accmSc.GetBiiList(BillRefKey, "", "", "15").ToList());
            }
            else
            {
                list.AddRange(accmSc.GetBiiList(BillRefKey, "", "", "11").ToList());
            }
            for (int i = 0; i < DG.Rows.Count;i++ )
            {
                if (DG[15, i].Value != null)
                {
                    strpoNo = DG[1, i].Value.ToString();
                }
                else
                {
                    strpoNo = "";
                }

                if (strpoNo == BillRefKey)
                {
                    return;
                }
            }

                foreach (Billling data in list)
                {
                    string[] row = new string[] { data.GmrNo ,
                                              data.PoNo,
                                              data.VendorId,
                                              data.VendorName,
                                              data.PoDate,
                                              data.BillUniqueKey,
                                              data.BillDate,
                                              data.dblNetAmount.ToString(),
                                              data.dblCertifyAmnt.ToString(),
                                               "",
                                              "Go",
                                              "",
                                              "Delete",
                                              data.intstatus.ToString(),
                                              "+",
                                              BillRefKey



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
        private void pnlTop_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnShow_Click(object sender, EventArgs e)
        {
       
            frmBillTrackingList objfrm = new frmBillTrackingList();
            objfrm.strStoreType = cboStoreType.SelectedValue.ToString();
            objfrm.onAddAllButtonClicked = new frmBillTrackingList.AddAllClick(AddDataToReqList);
            objfrm.strForm = "B";
            objfrm.fdate = "0";
            objfrm.tDate = "";
            objfrm.ShowDialog();
        }

        private void chkManual_Click(object sender, EventArgs e)
        {
            if (chkManual.Checked==true)
            {
                groupBox2.Visible = true;
            }
            else
            {
                groupBox2.Visible = false;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            int selRaw;
            DG.AllowUserToAddRows = true;

            if (txtBillAmount.Text =="")
            {
                MessageBox.Show("Cannot Empty");
                txtBillAmount.Focus();
               return ;
            }
            if (txtBillAmount.Text == "0")
            {
                MessageBox.Show("Cannot Empty");
                txtBillAmount.Focus();
                return;
            }
            if (cboSupplierName.Text == "--Select--")
            {
                MessageBox.Show("Cannot Empty");
                cboSupplierName.Focus();
                return;
            }
            if (txtChallanNo.Text=="")
            {
                MessageBox.Show("Cannot Empty");
                txtChallanNo.Focus();
                return;
            }

            selRaw = Convert.ToInt16(DG.RowCount.ToString());
            selRaw = selRaw - 1;
            DG.Rows.Add(1);
            //foreach (Billling ts in tests)
            //{
                //DG[0, selRaw].Value = ts.GmrNo;
                //DG[1, selRaw].Value = ts.PoNo;
                DG[2, selRaw].Value = cboSupplierName.SelectedValue; ;
                DG[3, selRaw].Value = cboSupplierName.Text;
                DG[4, selRaw].Value = dteDate.Text;
                DG[7, selRaw].Value = txtBillAmount.Text.ToString();
                DG[9, selRaw].Value = "Send";
                DG[11, selRaw].Value = "Delete";
                //DG[6, selRaw].Style.BackColor = Color.Red;
                //DG[10, selRaw].Style.BackColor = Color.Red;
                DG[9, selRaw].Style.BackColor = Color.BlueViolet;
                DG[11, selRaw].Style.BackColor = Color.Red;
                if (selRaw % 2 == 0)
                {
                    DG.Rows[selRaw].DefaultCellStyle.BackColor = Color.Aqua;
                }
                else
                {
                    DG.Rows[selRaw].DefaultCellStyle.BackColor = Color.Beige;
                }
                DG[10, selRaw].Style.BackColor = Color.White;
                DG[10, selRaw].Value = DateTime.Now.ToShortDateString();

                txtBillAmount.Text = "";
                cboSupplierName.SelectedIndex = 1;
                txtChallanNo.Text = "";
                txtChallanNo.Focus();

            //}
            DG.AllowUserToAddRows = false;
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
        private void DG_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex==12)
            {
                int i = e.RowIndex;
                DG.Rows.RemoveAt(i);
            }

            else if(e.ColumnIndex==10)
            {
                string strmrNo="", strpoNo="", strSupplierID="", strgmrDate="", strBillNo="", strBillDate="",  strRemarks="", strFwtoAc="",strReceiptKey="";
                double dblBillAmount = 0,dblCertifyAmnt=0;
                
                try
                {
                    int intStatus = Convert.ToInt16(DG.Rows[e.RowIndex].Cells[13].Value);

                    if (intStatus==1 || intStatus == 2)
                    {
                        MessageBox.Show("Already Forwaded to A/C!!");
                        return;
                    }

                    if (DG[0, e.RowIndex].Value != null && DG[0, e.RowIndex].Value != "")
                    {
                        strmrNo = DG.Rows[e.RowIndex].Cells[0].Value.ToString();
                    }
                    if (DG[1, e.RowIndex].Value != null && DG[1, e.RowIndex].Value != "")
                    {
                        strpoNo = DG.Rows[e.RowIndex].Cells[1].Value.ToString();
                    }
                    if (DG[2, e.RowIndex].Value != null && DG[2, e.RowIndex].Value != "")
                    {
                        strSupplierID = DG.Rows[e.RowIndex].Cells[2].Value.ToString();
                    }
                    if (DG[4, e.RowIndex].Value != null && DG[4, e.RowIndex].Value != "")
                    {
                        strgmrDate = DG.Rows[e.RowIndex].Cells[4].Value.ToString();
                    }
                    if (DG[5, e.RowIndex].Value != null && DG[5, e.RowIndex].Value != "")
                    {
                        strBillNo = DG.Rows[e.RowIndex].Cells[5].Value.ToString();
                    }
                    if (DG[6, e.RowIndex].Value != null && DG[6, e.RowIndex].Value != "")
                    {
                        strBillDate = DG.Rows[e.RowIndex].Cells[6].Value.ToString();
                    }
                    if (DG[7, e.RowIndex].Value != null && DG[7, e.RowIndex].Value != "")
                    {
                        dblBillAmount = Convert.ToDouble(DG.Rows[e.RowIndex].Cells[7].Value.ToString());
                    }
                    if (DG[8, e.RowIndex].Value != null && DG[8, e.RowIndex].Value != "")
                    {
                        dblCertifyAmnt = Convert.ToDouble(DG.Rows[e.RowIndex].Cells[8].Value.ToString());
                    }

                    if (DG[9, e.RowIndex].Value != null && DG[9, e.RowIndex].Value != "")
                    {
                        strRemarks = DG.Rows[e.RowIndex].Cells[9].Value.ToString();
                    }

                    if (DG[11, e.RowIndex].Value != null && DG[11, e.RowIndex].Value != "")
                    {
                        strFwtoAc = DG.Rows[e.RowIndex].Cells[11].Value.ToString();
                    }
                    if (DG[15, e.RowIndex].Value != null && DG[15, e.RowIndex].Value != "")
                    {
                        strReceiptKey = DG.Rows[e.RowIndex].Cells[15].Value.ToString();
                    }
                    if (strBillNo == "")
                    {
                        MessageBox.Show("Bill No Cannot be Empty");
                        return;
                    }
                    if (strFwtoAc == "")
                    {
                        MessageBox.Show("F/W Date Cannot be Empty");
                        return;
                    }
                    
                    Billling objBill = this.PopulateBilling();
                    short i = accmSc.InsertBillTracking(strmrNo, strpoNo, strSupplierID, strgmrDate, strBillNo, strBillDate, dblBillAmount, strRemarks, strFwtoAc, objBill, intStatus, dblCertifyAmnt, strReceiptKey);

                    if (i == 1)
                    {
                        MessageBox.Show("Forwad Success....");
                        int j = e.RowIndex;
                        DG.Rows.RemoveAt(j);

                    }
                    else
                    {
                        MessageBox.Show("Cannot Forwaded....");
                    }

                }
                catch (Exception  ex)
                {
                    MessageBox.Show(ex.ToString());
                }

            }
            else if (e.ColumnIndex == 14)
            {
                int intStatus = Convert.ToInt16(DG.Rows[e.RowIndex].Cells[13].Value);

                if (intStatus == 1 || intStatus == 2)
                {
                    MessageBox.Show("Already Forwaded to A/C, You Cannot Add Vat/Tax");
                    return;
                }
                frmConfig objfrm = new frmConfig();
                objfrm.strGmrNo = DG.Rows[e.RowIndex].Cells[0].Value.ToString();
                objfrm.strPoNo = DG.Rows[e.RowIndex].Cells[1].Value.ToString();
                objfrm.strSupplierNo = DG.Rows[e.RowIndex].Cells[2].Value.ToString();
                objfrm.strSupplierName = DG.Rows[e.RowIndex].Cells[3].Value.ToString();
                objfrm.ShowDialog();
            }

        }

        private void smartLabel14_Click(object sender, EventArgs e)
        {

        }
     
       

      





    }
}
