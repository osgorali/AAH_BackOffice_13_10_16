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
    public partial class frmPaymentNo : AH.Shared.UI.frmSmartFormStandard
    {
        AccountsMSSR.ACCMSWSClient accmSc = new AccountsMSSR.ACCMSWSClient();
        public delegate void AddAllClick(List<Billling> items, object sender, EventArgs e);
        public AddAllClick onAddAllButtonClicked;

        List<Billling> objBill;
        public string where { get; set; }
        public string strIndex { get; set; }
        public frmPaymentNo()
        {
            InitializeComponent();
        }

        private void pnlTop_Paint(object sender, PaintEventArgs e)
        {

        }
      
        private void frmPaymentNo_Load(object sender, EventArgs e)
        {
            
            mGetBiiDetails(strIndex, where);
            
        }
        private void mGetBiiDetails(string call,string where)
        {
            int i = 0;
            objBill = accmSc.GetDebitvoucherNo(call,where).ToList();
            if (objBill.Count > 0)
            {
                DG.Rows.Clear();
                DG.Rows.Add(objBill.Count);

                foreach (Billling inv in objBill)
                {
                DG[0, i].Value = inv.paymentno;
                if (i % 2 == 0)
                {
                    DG.Rows[i].DefaultCellStyle.BackColor = Color.Aqua;
                }
                else
                {
                    DG.Rows[i].DefaultCellStyle.BackColor = Color.Beige;
                }
                //DG[3, i].Style.BackColor = Color.BurlyWood;


                    i = i + 1;
                }
            }
            DG.AllowUserToAddRows = false;

        }

        private void SearchListViewCode(IEnumerable<Billling> tests, string searchString = "")
        {
            IEnumerable<Billling> query;

          query = tests.Where(x => x.paymentno.ToLower().Trim().Contains(searchString.ToLower().Trim()));
           
            DG.Rows.Clear();
            int i = 0;
            try
            {

                //  DG.Rows.Add(j);
                foreach (Billling inv in query)
                {
                    DG.Rows.Add(objBill.Count);
                    if (i % 2 == 0)
                    {
                        DG.Rows[i].DefaultCellStyle.BackColor = Color.Aqua;
                    }
                    else
                    {
                        DG.Rows[i].DefaultCellStyle.BackColor = Color.Beige;
                    }
                    //DG[3, i].Style.BackColor = Color.BurlyWood;
                    
                    
                    i = i + 1;

                }
                DG.AllowUserToAddRows = false;


            }

            catch (Exception ex)
            {

            }

        }

        private void txtSearch_Layout(object sender, LayoutEventArgs e)
        {

        }

        private void txtSearch_KeyUp(object sender, KeyEventArgs e)
        {
            SearchListViewCode(objBill, txtSearch.Text);
        }

        private void DG_DoubleClick(object sender, EventArgs e)
        {
            int RowIndex = DG.SelectedCells[0].RowIndex;
            if (onAddAllButtonClicked != null)
                onAddAllButtonClicked(GetSelectedItem(RowIndex), sender, e);
            this.Dispose();
        }


        private List<Billling> GetSelectedItem(int col)
        {

            List<Billling> items = new List<Billling>();
            Billling itm = new Billling();
            itm.paymentno = DG[0,col].Value.ToString();
            items.Add(itm);
            return items;
        }



    }
}
