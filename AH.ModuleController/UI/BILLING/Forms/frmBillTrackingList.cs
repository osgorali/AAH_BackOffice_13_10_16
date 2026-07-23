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
    public partial class frmBillTrackingList : AH.Shared.UI.frmSmartFormStandard
    {
        AccountsMSSR.ACCMSWSClient accmSc = new AccountsMSSR.ACCMSWSClient();

        public delegate void AddAllClick(List<Billling> items, object sender, EventArgs e);
        public AddAllClick onAddAllButtonClicked;

        public string strStoreType { get; set; }
        public string fdate { get; set; }
        public string tDate { get; set; }
        public string strForm { get; set; }
        List<Billling> objBill;
        public frmBillTrackingList()
        {
            InitializeComponent();
        }

        private void FormatData(DataGridView dtv)
        {
            DG.RowTemplate.Height = 30;
            DG.DefaultCellStyle.Font = new Font("Tahoma", 10);
            DG.Columns.Add(Create_Grid_Column("GRNO", "GRNO", 200, true, DataGridViewContentAlignment.TopLeft, true));
            DG.Columns.Add(Create_Grid_Column("POID", "POID", 150, true, DataGridViewContentAlignment.TopLeft, true));//false
            DG.Columns.Add(Create_Grid_Column("Vendor code", "Vendor code", 100, false, DataGridViewContentAlignment.TopLeft, true));//false
            DG.Columns.Add(Create_Grid_Column("Vendor Name", "Vendor Name", 390, true, DataGridViewContentAlignment.TopLeft, true));//false
            DG.Columns.Add(Create_Grid_Column("GMR Date", "GMR Date", 100, true, DataGridViewContentAlignment.TopLeft, true));//false
            DG.Columns.Add(Create_Grid_Column("Bill Amount", "Bill Amount", 150, true, DataGridViewContentAlignment.TopLeft, true));//false
            DG.Columns.Add(Create_Grid_Column_button("Go", "Go", "Go", 90, true, DataGridViewContentAlignment.TopCenter, true));
            DG.Columns.Add(Create_Grid_Column("Status", "Status", 90, false, DataGridViewContentAlignment.TopLeft, false));//false
            DG.Columns.Add(Create_Grid_Column("Bill", "Bill", 150, false, DataGridViewContentAlignment.TopLeft, false));//false
            DG.Columns.Add(Create_Grid_Column("Bill Status", "Bill Status", 90, true, DataGridViewContentAlignment.TopLeft, true));//false
            DG.Columns.Add(Create_Grid_Column_button("Cal", "Cal", "Cal", 40, true, DataGridViewContentAlignment.TopCenter, true));

        }

        private void FormatDataAccms(DataGridView dtv)
        {
            DG.Columns.Add(Create_Grid_Column("GRNO", "GRNO", 200, true, DataGridViewContentAlignment.TopLeft, true));
            DG.Columns.Add(Create_Grid_Column("POID", "POID", 150, true, DataGridViewContentAlignment.TopLeft, true));//false
            DG.Columns.Add(Create_Grid_Column("Vendor code", "Vendor code", 100, false, DataGridViewContentAlignment.TopLeft, true));//false
            DG.Columns.Add(Create_Grid_Column("Vendor Name", "Vendor Name", 390, true, DataGridViewContentAlignment.TopLeft, true));//false
            DG.Columns.Add(Create_Grid_Column("GMR Date", "GMR Date", 100, true, DataGridViewContentAlignment.TopLeft, true));//false
            DG.Columns.Add(Create_Grid_Column("Bill Amount", "Bill Amount", 150, true, DataGridViewContentAlignment.TopLeft, true));//false
            DG.Columns.Add(Create_Grid_Column_button("Approved", "Approved", "Approved", 90, true, DataGridViewContentAlignment.TopCenter, true));
            DG.Columns.Add(Create_Grid_Column("Status", "Status", 150, false, DataGridViewContentAlignment.TopLeft, false));//false
            DG.Columns.Add(Create_Grid_Column("Bill", "Bill", 150, false, DataGridViewContentAlignment.TopLeft, false));//false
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
                    DG[0,i].Value = inv.GmrNo;
                    DG[1,i].Value = inv.PoNo;
                    DG[2,i].Value = inv.VendorId;
                    DG[3,i].Value = inv.VendorName;
                    DG[4,i].Value = inv.PoDate;
                    DG[5,i].Value = inv.BillAmount;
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
                        DG[9, i].Value = "Forwaded to A/C";
                    }
                    else if (inv.intstatus == 2)
                    {
                        DG[9, i].Value = "Receipt";
                    }
                    else if (inv.intstatus == 3)
                    {
                        DG[9, i].Value = "Return";
                    }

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
                        DG[6, i].Style.BackColor = Color.Yellow;
                        DG[9, i].Style.BackColor = Color.White;
                        DG[9, i].Style.ForeColor = Color.Red;
                    }
                    else
                    {

                        DG.Rows[i].DefaultCellStyle.BackColor = Color.White;

                    }

                     //DG[6,i].Style.te .Name = "Go";
                    i = i + 1;

                }
                DG.AllowUserToAddRows = false;
                
            }

        }

        private void frmBillTrackingList_Load(object sender, EventArgs e)
        {
            if (strForm == "B")
            {
                FormatData(DG);
                if (strStoreType != "10")
                {
                    mGetBiiDetails(strStoreType, fdate, tDate, "0");
                }
                else
                {
                    mGetBiiDetails(strStoreType, fdate, tDate, "0.1");
                }
                
            }
            else
            {
                FormatDataAccms(DG);
                mGetBiiDetails(strStoreType, fdate, tDate,"1");
            }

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
                            DG[9, i].Value = "Forwaded to A/C";
                        }
                        else if (inv.intstatus == 2)
                        {
                            DG[9, i].Value = "Receipt";
                        }
                        else if (inv.intstatus == 3)
                        {
                            DG[9, i].Value = "Return";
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
                            DG[6, i].Style.BackColor = Color.Yellow;
                            DG[9, i].Style.BackColor = Color.White;
                            DG[9, i].Style.ForeColor = Color.Red;
                        //}
                        //else
                        //{

                        //    DG.Rows[i].DefaultCellStyle.BackColor = Color.White;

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

        private void DG_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex==0)
            {
                lblSearch.Text = "GMR No.:";
            }
            else if (e.ColumnIndex==1)
            {
                lblSearch.Text = "PO No.:";
            }
            else if (e.ColumnIndex == 3)
            {
                lblSearch.Text = "Supplier Name";
            }
        
            txtSearch.Focus();
        }

        private void btnShow_Click(object sender, EventArgs e)
        {

            int i = 0;
            objBill.Clear();
            DG.Rows.Clear();
            if (strForm == "B")
            {
                objBill = accmSc.GetBiiList(strStoreType, dteFdate.Text, dteTDate.Text,"21").ToList();
            }
            else
            {
                objBill = accmSc.GetBiiList(strStoreType, dteFdate.Text, dteTDate.Text, "2").ToList();
            }

            if (objBill.Count > 0)
            {
                
                DG.Rows.Add(objBill.Count);

                 foreach (Billling inv in objBill)
                {
                    DG[0,i].Value = inv.GmrNo;
                    DG[1,i].Value = inv.PoNo;
                    DG[2,i].Value = inv.VendorId;
                    DG[3,i].Value = inv.VendorName;
                    DG[4,i].Value = inv.PoDate;
                    DG[5,i].Value = inv.BillAmount;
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
                        DG[9, i].Value = "Forwaded to A/C";
                    }
                    else if (inv.intstatus == 2)
                    {
                        DG[9, i].Value = "Receipt";
                    }
                    else if (inv.intstatus == 3)
                    {
                        DG[9, i].Value = "Return";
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
                        DG[6, i].Style.BackColor = Color.Yellow;
                        DG[9, i].Style.BackColor = Color.White;
                        DG[9, i].Style.ForeColor = Color.Red;
                    //}
                    ////else
                    //{

                    //    DG.Rows[i].DefaultCellStyle.BackColor = Color.White;

                    //}

                     //DG[6,i].Style.te .Name = "Go";
                    i = i + 1;

                }
                  

                
                DG.AllowUserToAddRows = false;
            }
        }

        private void DG_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (strForm == "B")
            {
                if (e.ColumnIndex == 6)
                {
                    int i = Convert.ToInt16(DG[7, e.RowIndex].Value.ToString());
                    if (i == 1 || i == 2)
                    {
                        MessageBox.Show("It is Already Send to Accounts for Approved...");
                        return;
                    }
                    if (onAddAllButtonClicked != null)
                        onAddAllButtonClicked(GetSelectedItem(e.RowIndex), sender, e);
                    this.Dispose();
                }
                if (e.ColumnIndex == 10)
                {
                    frmConfig objfrm = new frmConfig();
                    objfrm.strGmrNo = DG.Rows[e.RowIndex].Cells[0].Value.ToString();
                    objfrm.strPoNo = DG.Rows[e.RowIndex].Cells[1].Value.ToString();
                    objfrm.strSupplierNo = DG.Rows[e.RowIndex].Cells[2].Value.ToString();
                    objfrm.strSupplierName = DG.Rows[e.RowIndex].Cells[3].Value.ToString();
                    objfrm.ShowDialog();
                }
            }
            else
            {
                if (e.ColumnIndex == 6)
                {
                    int i = Convert.ToInt16(DG[7, e.RowIndex].Value.ToString());
                    if (i == 1)
                    {
                        MessageBox.Show("It is Already Send to Accounts for Approved...");
                        return;
                    }
                    if (onAddAllButtonClicked != null)
                        onAddAllButtonClicked(GetSelectedItem(e.RowIndex), sender, e);
                    this.Dispose();
                }
            }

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
        private List<Billling> GetSelectedItem(int col)
        {
            List<Billling> items = new List<Billling>();
            Billling itm = new Billling();
            itm.GmrNo = DG[0, col].Value.ToString();
            itm.PoNo = DG[1, col].Value.ToString();
            itm.VendorId = DG[2, col].Value.ToString();
            itm.VendorName = DG[3, col].Value.ToString();
            itm.PoDate = DG[4, col].Value.ToString();
            itm.BillAmount =Convert.ToDouble(DG[5, col].Value);
            itm.intstatus = Convert.ToInt16(DG[7, col].Value.ToString());
            itm.BillUniqueKey  = DG[8, col].Value.ToString();
            
            items.Add(itm);
            return items;
        }

        private void DG_DoubleClick(object sender, EventArgs e)
        {
            int introw = Convert.ToInt16(DG.SelectedRows[0].Index);
            int i = Convert.ToInt16(DG[7, introw].Value.ToString());
            if (i == 1 || i == 2)
            {
                MessageBox.Show("It is Already Send to Accounts for Approved...");
                return;
            }
            if (onAddAllButtonClicked != null)
                onAddAllButtonClicked(GetSelectedItem(introw), sender, e);
            this.Dispose();
        }








    }
}
