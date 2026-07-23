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
    public partial class frmDashBoard : Form
    {
        AccountsMSSR.ACCMSWSClient accmSc = new AccountsMSSR.ACCMSWSClient();
        public frmDashBoard()
        {
            InitializeComponent();
        }
        public string strStoreType { get; set; }
        public string fdate { get; set; }
        public string tDate { get; set; }
        public string strForm { get; set; }
        List<Billling> objBill;
        private void frmDashBoard_Load(object sender, EventArgs e)
        {
            this.Top = 50;
            this.Left = 0;
            cboStoreType.ValueMember = "stroreType";
            cboStoreType.DisplayMember = "stroreTypeTitle";
            cboStoreType.DataSource = accmSc.GetStrotetYpe();
            FormatData(DG);
            mGetBiiDetails(strStoreType, fdate, tDate, "0");
            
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
                    DG[0, i].Value = inv.GmrNo;
                    DG[1, i].Value = inv.PoNo;
                    DG[2, i].Value = inv.VendorId;
                    DG[3, i].Value = inv.VendorName;
                    DG[4, i].Value = inv.PoDate;
                    DG[5, i].Value = inv.BillAmount;
                    if (strForm == "B")
                    {
                        DG[6, i].Value = "Go";
                    }
                    else
                    {
                        DG[6, i].Value = "Approved";
                    }
                    DG[7, i].Value = inv.intstatus;
                    DG[8, i].Value = inv.BillUniqueKey;

                    if (inv.intstatus == 0)
                    {
                        DG[9, i].Value = "None";
                    }
                    else if (inv.intstatus == 1)
                    {
                        DG[9, i].Style.BackColor = Color.White;
                        DG[9, i].Style.ForeColor = Color.Red;
                        DG[9, i].Value = "Forwaded to A/C";
                    }
                    else if (inv.intstatus == 2)
                    {
                        DG[9, i].Value = "Receipt";
                    }
                    else if (inv.intstatus == 3)
                    {
                        DG[9, i].Style.BackColor = Color.White;
                        DG[9, i].Style.ForeColor = Color.Red;
                        DG[9, i].Value = "Return";
                    }
                    else if (inv.intstatus == 4)
                    {
                        DG[9, i].Value = "Payment";
                        DG[9, i].Style.BackColor = Color.White;
                        DG[9, i].Style.ForeColor = Color.Green;
                    }
                    else if (inv.intstatus == 7)
                    {
                        DG[9, i].Value = "Head Office";
                        DG[9, i].Style.BackColor = Color.White;
                        DG[9, i].Style.ForeColor = Color.Blue;
                    }
                    else if (inv.intstatus == 8)
                    {
                        DG[9, i].Value = "Un-Paid";
                    }

                    //if (inv.intstatus == 0)
                    //{
                        if (i % 2 == 0)
                        {
                            DG.Rows[i].DefaultCellStyle.BackColor = Color.Aqua;
                        }
                        else
                        {
                            DG.Rows[i].DefaultCellStyle.BackColor = Color.Beige;
                        }
                        DG[10, i].Value = inv.PAYMENT_DATE;
                        //DG[6, i].Style.BackColor = Color.Yellow;
                        //DG[9, i].Style.BackColor = Color.White;
                        //DG[9, i].Style.ForeColor = Color.Red;
                    //}
                    //else
                    //{

                    //    DG.Rows[i].DefaultCellStyle.BackColor = Color.White;

                    //}

                    //DG[6,i].Style.te .Name = "Go";
                    i = i + 1;
                    
                }
                DG.AllowUserToAddRows = false;
                lblTotal.Text = "Total " + cboStoreType.Text + " GMR :" + i;

            }

        }




        private void FormatData(DataGridView dtv)
        {
            DG.RowTemplate.Height = 30;
            DG.DefaultCellStyle.Font = new Font("Tahoma", 10);
            DG.Columns.Add(Create_Grid_Column("GRNO", "GRNO", 200, true, DataGridViewContentAlignment.TopLeft, true));
            DG.Columns.Add(Create_Grid_Column("POID", "POID", 150, true, DataGridViewContentAlignment.TopLeft, true));//false
            DG.Columns.Add(Create_Grid_Column("Vendor code", "Vendor code", 100, false, DataGridViewContentAlignment.TopLeft, true));//false
            DG.Columns.Add(Create_Grid_Column("Vendor Name", "Vendor Name", 600, true, DataGridViewContentAlignment.TopLeft, true));//false
            DG.Columns.Add(Create_Grid_Column("GMR Date", "GMR Date", 100, true, DataGridViewContentAlignment.TopLeft, true));//false
            DG.Columns.Add(Create_Grid_Column("Bill Amount", "Bill Amount", 150, true, DataGridViewContentAlignment.TopLeft, true));//false
           DG.Columns.Add(Create_Grid_Column_button("Go", "Go", "Go", 90, false, DataGridViewContentAlignment.TopCenter, true));
           
            
            DG.Columns.Add(Create_Grid_Column("Status", "Status", 90, false, DataGridViewContentAlignment.TopLeft, false));//false
            DG.Columns.Add(Create_Grid_Column("Bill", "Bill", 150, false, DataGridViewContentAlignment.TopLeft, false));//false
            DG.Columns.Add(Create_Grid_Column("Bill Status", "Bill Status", 120, true, DataGridViewContentAlignment.TopLeft, true));//false
            DG.Columns.Add(Create_Grid_Column("Payment Date", "Payment Date", 150, true, DataGridViewContentAlignment.TopLeft, true));//false


        }

        //private void FormatDataAccms(DataGridView dtv)
        //{
        //    DG.Columns.Add(Create_Grid_Column("GRNO", "GRNO", 200, true, DataGridViewContentAlignment.TopLeft, true));
        //    DG.Columns.Add(Create_Grid_Column("POID", "POID", 150, true, DataGridViewContentAlignment.TopLeft, true));//false
        //    DG.Columns.Add(Create_Grid_Column("Vendor code", "Vendor code", 100, false, DataGridViewContentAlignment.TopLeft, true));//false
        //    DG.Columns.Add(Create_Grid_Column("Vendor Name", "Vendor Name", 390, true, DataGridViewContentAlignment.TopLeft, true));//false
        //    DG.Columns.Add(Create_Grid_Column("GMR Date", "GMR Date", 100, true, DataGridViewContentAlignment.TopLeft, true));//false
        //    DG.Columns.Add(Create_Grid_Column("Bill Amount", "Bill Amount", 150, true, DataGridViewContentAlignment.TopLeft, true));//false
        //    DG.Columns.Add(Create_Grid_Column_button("Approved", "Approved", "Approved", 90, true, DataGridViewContentAlignment.TopCenter, true));
        //    DG.Columns.Add(Create_Grid_Column("Status", "Status", 150, false, DataGridViewContentAlignment.TopLeft, false));//false
        //    DG.Columns.Add(Create_Grid_Column("Bill", "Bill", 150, false, DataGridViewContentAlignment.TopLeft, false));//false
        //}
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

        }

        private void cboStoreType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboStoreType.Text !="--Select--")
            {
                if (cboStoreType.SelectedValue.ToString() != "10")
                {
                    mGetBiiDetails(cboStoreType.SelectedValue.ToString(), fdate, tDate, "0");
                }
                else
                {
                    mGetBiiDetails(cboStoreType.SelectedValue.ToString(), fdate, tDate, "0.1");
                }
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int i = 0;
            objBill.Clear();
            DG.Rows.Clear();
         
                //objBill = accmSc.GetBiiList(cboStoreType.SelectedValue.ToString(), dteFdate.Text, dteTDate.Text, "21").ToList();
            if (cboStoreType.SelectedValue.ToString() != "10")
            {
                mGetBiiDetails(cboStoreType.SelectedValue.ToString(), fdate, tDate, "0");
            }
            else
            {
                mGetBiiDetails(cboStoreType.SelectedValue.ToString(), fdate, tDate, "0.1");
            }

                //if (objBill.Count > 0)
                //{

                //    DG.Rows.Add(objBill.Count);

                //    foreach (Billling inv in objBill)
                //    {
                //        DG[0, i].Value = inv.GmrNo;
                //        DG[1, i].Value = inv.PoNo;
                //        DG[2, i].Value = inv.VendorId;
                //        DG[3, i].Value = inv.VendorName;
                //        DG[4, i].Value = inv.PoDate;
                //        DG[5, i].Value = inv.BillAmount;
                //        if (strForm == "B")
                //        {
                //            DG[6, i].Value = "Go";
                //        }
                //        else
                //        {
                //            DG[6, i].Value = "Approved";
                //        }
                //        DG[7, i].Value = inv.intstatus;
                //        DG[8, i].Value = inv.BillUniqueKey;

                //        if (inv.intstatus == 0)
                //        {
                //            DG[9, i].Value = "None";
                //        }
                //        else if (inv.intstatus == 1)
                //        {
                //            DG[9, i].Value = "Forwaded to A/C";
                //        }
                //        else if (inv.intstatus == 2)
                //        {
                //            DG[9, i].Value = "Receipt";
                //        }
                //        else if (inv.intstatus == 3)
                //        {
                //            DG[9, i].Value = "Return";
                //        }

                //        if (inv.intstatus == 0)
                //        {
                //            if (i % 2 == 0)
                //            {
                //                DG.Rows[i].DefaultCellStyle.BackColor = Color.Aqua;
                //            }
                //            else
                //            {
                //                DG.Rows[i].DefaultCellStyle.BackColor = Color.Beige;
                //            }
                //            DG[6, i].Style.BackColor = Color.Yellow;
                //            DG[9, i].Style.BackColor = Color.White;
                //            DG[9, i].Style.ForeColor = Color.Red;
                //        }
                //        else
                //        {

                //            DG.Rows[i].DefaultCellStyle.BackColor = Color.White;

                //        }

                //        //DG[6,i].Style.te .Name = "Go";
                //        i = i + 1;

                //    }
                //    DG.AllowUserToAddRows = false;
                //}
        }

        private void txtSearch_KeyUp(object sender, KeyEventArgs e)
        {
            SearchListViewCode(objBill, txtSearch.Text);
        }


        private void SearchListViewCode(IEnumerable<Billling> tests, string searchString = "")
        {
            IEnumerable<Billling> query;

            if (lblSearch.Text.ToString().Substring(0, 1) == "G")
            {

                query = tests.Where(x => x.GmrNo.ToUpper().Trim().Contains(searchString.ToUpper().Trim()));
            }
            else if (lblSearch.Text.ToString().Substring(0, 1) == "P")
            {
                query = tests.Where(x => x.PoNo.ToUpper().Trim().Contains(searchString.ToUpper().Trim()));
            }

            else
            {
                query = tests.Where(x => x.VendorName.Trim().Contains(searchString.Trim()));
            }



            DG.Rows.Clear();
            int i = 0;
            int j = 0;
            j = query.Count();
            if (j > 0)
            {
                try
                {

                    DG.Rows.Add(j);
                    foreach (Billling inv in query)
                    {
                        DG[0, i].Value = inv.GmrNo;
                        DG[1, i].Value = inv.PoNo;
                        DG[2, i].Value = inv.VendorId;
                        DG[3, i].Value = inv.VendorName;
                        DG[4, i].Value = inv.PoDate;
                        DG[5, i].Value = inv.BillAmount;
                        if (strForm == "B")
                        {
                            DG[6, i].Value = "Go";
                        }
                        else
                        {
                            DG[6, i].Value = "Approved";
                        }
                        DG[7, i].Value = inv.intstatus;
                        DG[8, i].Value = inv.BillUniqueKey;

                        if (inv.intstatus == 0)
                        {
                            DG[9, i].Value = "None";
                        }
                        else if (inv.intstatus == 1)
                        {
                            DG[9, i].Style.BackColor = Color.White;
                            DG[9, i].Style.ForeColor = Color.Red;
                            DG[9, i].Value = "Forwaded to A/C";
                        }
                        else if (inv.intstatus == 2)
                        {
                            DG[9, i].Value = "Receipt";
                        }
                        else if (inv.intstatus == 3)
                        {
                            DG[9, i].Style.BackColor = Color.White;
                            DG[9, i].Style.ForeColor = Color.Red;
                            DG[9, i].Value = "Return";
                        }
                        else if (inv.intstatus == 4)
                        {
                            DG[9, i].Value = "Payment";
                            DG[9, i].Style.BackColor = Color.White;
                            DG[9, i].Style.ForeColor = Color.Green;
                        }
                        else if (inv.intstatus == 7)
                        {
                            DG[9, i].Value = "Head Office";
                            DG[9, i].Style.BackColor = Color.White;
                            DG[9, i].Style.ForeColor = Color.Blue;
                        }
                        else if (inv.intstatus == 8)
                        {
                            DG[9, i].Value = "Un-Paid";
                        }

                       
                            if (i % 2 == 0)
                            {
                                DG.Rows[i].DefaultCellStyle.BackColor = Color.Aqua;
                            }
                            else
                            {
                                DG.Rows[i].DefaultCellStyle.BackColor = Color.Beige;
                            }
                        //    DG[6, i].Style.BackColor = Color.Yellow;
                        //    DG[9, i].Style.BackColor = Color.White;
                        //    DG[9, i].Style.ForeColor = Color.Red;
                        //}
                       

                        //DG[6,i].Style.te .Name = "Go";
                        i = i + 1;

                    }
                    DG.AllowUserToAddRows = false;


                }

                catch (Exception ex)
                {

                }
            }

        }

        private void DG_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void DG_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 0)
            {
                lblSearch.Text = "GMR No.:";
            }
            else if (e.ColumnIndex == 1)
            {
                lblSearch.Text = "PO No.:";
            }
            else if (e.ColumnIndex == 3)
            {
                lblSearch.Text = "Supplier Name";
            }

            txtSearch.Focus();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnShowDetails_Click(object sender, EventArgs e)
        {
            frmBillReceipt dd = new frmBillReceipt();
            //dd.statusBill = 1;
            dd.ShowDialog();



        }

        

    }
}
