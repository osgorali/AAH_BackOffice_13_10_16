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
    public partial class frmSerach : AH.Shared.UI.frmSmartFormStandard
    {
        AccountsMSSR.ACCMSWSClient accmSc = new AccountsMSSR.ACCMSWSClient();

        public delegate void AddAllClick(List<Billling> items, object sender, EventArgs e);
        public AddAllClick onAddAllButtonClicked;
        public int inttype = 0;
        public string strStoreType { get; set; }
        public string strSuppCode { get; set; }
        public string fdate { get; set; }
        public string tDate { get; set; }
        public string Status { get; set; }
        List<Billling> objBill;
        public frmSerach()
        {
            InitializeComponent();
        }

        private void frmSerach_Load(object sender, EventArgs e)
        {
          
            if (Status == "Bill")
            {
                lblSearch.Text = "Code:";
                frmLabel.Text = "Po Search";
                radInventory.Visible = false;
                radPharmacy.Visible = false;
               
                FormatDataPo(DG);
                if (inttype == 0)
                {
                    mGetBiiDetails(strSuppCode, fdate, tDate, "19");
                }
                else
                {
                    mGetBiiDetails(strSuppCode, fdate, tDate, "20");
                }
            }
            else  if (Status == "Po")
            {
                lblSearch.Text = "Code:";
                frmLabel.Text = "Po Search";
                radInventory.Visible = false;
                radPharmacy.Visible = false;
               
                FormatDataPo(DG);
                if (inttype == 0)
                {
                    mGetBiiDetails(strSuppCode, fdate, tDate, "10");
                }
                else
                {
                    mGetBiiDetails(strSuppCode, fdate, tDate, "13");
                }
            }
            else  if (Status == "O")
            {
                frmLabel.Text = "Supplier Search";
                FormatData(DG);
                if (inttype == 0)
                {
                    //mGetBiiDetails(strStoreType, fdate, tDate, "7");
                    if (radInventory.Checked == true)
                    {
                        mGetBiiDetails(strStoreType, fdate, tDate, "7");
                    }
                    else
                    {
                        mGetBiiDetails(strStoreType, fdate, tDate, "16");
                    }
                }
                else
                {
                    mGetBiiDetails(strStoreType, fdate, tDate, "12");
                }
            }
            else
            {
                frmLabel.Text = "Supplier Search";
                radInventory.Visible = true;
                radPharmacy.Visible = true;
                FormatData(DG);
                if (inttype == 0)
                {
                    //mGetBiiDetails(strStoreType, fdate, tDate, "7");
                    if (radInventory.Checked == true)
                    {
                        mGetBiiDetails(strStoreType, fdate, tDate, "7");
                    }
                    else
                    {
                        mGetBiiDetails(strStoreType, fdate, tDate, "16");
                    }
                }
                else 
                {
                    mGetBiiDetails(strStoreType, fdate, tDate, "12");
                }
            }

           
        }
       private void mGetBiiDetails(string strStoreType,string fdate,string tDate,string call )
        {
            int i=0;
            objBill = accmSc.GetBiiList(strStoreType, fdate, tDate, call).ToList();
            if (objBill.Count > 0)
            {
                DG.Rows.Clear();
                DG.Rows.Add(objBill.Count);

                foreach (Billling inv in objBill)
                {
                    DG[0, i].Value = inv.PoNo;
                    DG[1, i].Value = inv.VendorId;
                    DG[2, i].Value = inv.VendorName;
                    //DG[3, i].Value = inv.VendorName;
                    //DG[4, i].Value = inv.PoDate;
                    //DG[5, i].Value = inv.BillAmount;
                    DG[3, i].Value = "Go";
                    //DG[7, i].Value = inv.intstatus;
                    //DG[8, i].Value = inv.BillUniqueKey;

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
                        DG[3, i].Style.BackColor = Color.BurlyWood; 
                    }
                    else
                    {

                        DG.Rows[i].DefaultCellStyle.BackColor = Color.White;

                    }

                    //DG[6,i].Style.te .Name = "Go";
                    i = i + 1;
                }
                }
                DG.AllowUserToAddRows = false;
                
            }
        private void FormatData(DataGridView dtv)
        {
            DG.Columns.Add(Create_Grid_Column("Ledger UCode", "Ledger UCode", 200, false, DataGridViewContentAlignment.TopLeft, true));
            DG.Columns.Add(Create_Grid_Column("Vendor Code", "Ledger Code", 150, true, DataGridViewContentAlignment.TopLeft, false));//false
            DG.Columns.Add(Create_Grid_Column("Vendor Name", "Vendor Name", 710, true, DataGridViewContentAlignment.TopLeft, true));//false
            DG.Columns.Add(Create_Grid_Column_button("Go", "Go", "Go", 60, true, DataGridViewContentAlignment.TopCenter, true));
        }
        private void FormatDataPo(DataGridView dtv)
        {
            DG.Columns.Add(Create_Grid_Column("Po No", "Po No", 730, true, DataGridViewContentAlignment.TopLeft, true));
            DG.Columns.Add(Create_Grid_Column("Vendor Code", "Ledger Code", 150, true, DataGridViewContentAlignment.TopLeft, false));//false
            DG.Columns.Add(Create_Grid_Column("Vendor Name", "Vendor Name", 710, false, DataGridViewContentAlignment.TopLeft, true));//false
            DG.Columns.Add(Create_Grid_Column_button("Go", "Go", "Go", 60, true, DataGridViewContentAlignment.TopCenter, true));
        }
        private List<Billling> GetSelectedItem(int col)
        {
          
            if (radInventory.Checked==true)
            {
                inttype = 0;
            }
            else
            {
                inttype = 1;
            }

           
            List<Billling> items = new List<Billling>();
            Billling itm = new Billling();
            itm.PoNo = DG[0, col].Value.ToString();
            itm.VendorId = DG[1, col].Value.ToString();
            itm.VendorName = DG[2, col].Value.ToString();
            itm.intstatus = inttype;
            items.Add(itm);
            return items;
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

        private void DG_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 3)
            {

                if (onAddAllButtonClicked != null)
                    onAddAllButtonClicked(GetSelectedItem(e.RowIndex), sender, e);
                this.Dispose();
            }
           
        }

        private void txtSeacrh_KeyUp(object sender, KeyEventArgs e)
        {
            SearchListViewCode(objBill, txtSearch.Text);
        }





        private void SearchListViewCode(IEnumerable<Billling> tests, string searchString = "")
        {
            IEnumerable<Billling> query;

         if (lblSearch.Text.ToString().Substring(0, 1) == "C")
            {
                //query = tests.Where(x => x.PoNo.Trim().Contains(searchString.Trim()));
                query = tests.Where(x => x.PoNo.ToLower().Trim().Contains(searchString.ToLower().Trim()));
            }
            else
            {
                query = tests.Where(x => x.VendorName.ToLower().Trim().Contains(searchString.ToLower().Trim()));
               // query = tests.Where(x => x.VendorName.Trim().Contains(searchString.Trim()));
                //query = (from test in tests
                //         where test.VendorName.ToString().StartsWith(searchString, StringComparison.OrdinalIgnoreCase)
                //         select test);
            }


            DG.Rows.Clear();
            int i = 0;
                try
                {

                  //  DG.Rows.Add(j);
                    foreach (Billling inv in query)
                    {
                        DG.Rows.Add(1);
                        DG[0, i].Value = inv.PoNo;
                        DG[1, i].Value = inv.VendorId;
                        DG[2, i].Value = inv.VendorName;
                        DG[3, i].Value = "Go";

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
                            DG[3, i].Style.BackColor = Color.BurlyWood;
                        }
                        else
                        {

                            DG.Rows[i].DefaultCellStyle.BackColor = Color.White;

                        }
                        i = i + 1;

                    }
                    DG.AllowUserToAddRows = false;


                }

                catch (Exception ex)
                {

                }

        }

        private void DG_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 0)
            {
                lblSearch.Text = "Code:";
            }
            else 
            {
                lblSearch.Text = "Name:";
            }
            
            txtSearch.Focus();
        }

        private void radPharmacy_Click(object sender, EventArgs e)
        {
            if (radInventory.Checked == true)
            {
                mGetBiiDetails(strStoreType, fdate, tDate, "7");
            }
            else
            {
                mGetBiiDetails(strStoreType, fdate, tDate, "16");
            }
        }

        private void radInventory_Click(object sender, EventArgs e)
        {
            if (radInventory.Checked == true)
            {
                mGetBiiDetails(strStoreType, fdate, tDate, "7");
            }
            else
            {
                mGetBiiDetails(strStoreType, fdate, tDate, "16");
            }
        }

        private void DG_DoubleClick(object sender, EventArgs e)
        {
            int RowIndex = DG.SelectedCells[0].RowIndex;
            if (onAddAllButtonClicked != null)
                onAddAllButtonClicked(GetSelectedItem(RowIndex), sender, e);
            this.Dispose();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {

        }

       

     






    }
}
