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
    public partial class frmBillReceiptList : AH.Shared.UI.frmSmartFormStandard
    {
         AccountsMSSR.ACCMSWSClient accmSc = new AccountsMSSR.ACCMSWSClient();
         List<Billling> objBill;
        public frmBillReceiptList()
        {
            InitializeComponent();
        }

        private void frmBillReceiptList_Load(object sender, EventArgs e)
        {
            FormatData(DG);
            if (radInventory.Checked == true)
            {
                mGetBiiDetails("1", "","","");
            }
            else
            {
                mGetBiiDetails("4"," ","","");
            }
        }
        private void SearchListViewCode(IEnumerable<Billling> tests, string searchString = "")
        {
            IEnumerable<Billling> query;


            query = tests.Where(x => x.BillNumber.ToLower().Trim().Contains(searchString.ToLower().Trim()));



            DG.Rows.Clear();
            int i = 0;

            try
            {
                foreach (Billling inv in query)
                {
                    DG.Rows.Add(1);
                    DG[0, i].Value = inv.BillNumber;
                    DG[1, i].Value = inv.strReceiveddate;
                    DG[2, i].Value = inv.dblCertifyAmnt;

                    DG[3, i].Value = "Print";


                    if (i % 2 == 0)
                    {
                        DG.Rows[i].DefaultCellStyle.BackColor = Color.Aqua;
                    }
                    else
                    {
                        DG.Rows[i].DefaultCellStyle.BackColor = Color.Beige;
                    }
                    DG[3, i].Style.BackColor = Color.Beige;


                    //DG[6,i].Style.te .Name = "Go";
                    i = i + 1;
                }
                DG.AllowUserToAddRows = false;

            }
            catch (Exception ex)
            {

            }
        
    }

        

        private void mGetBiiDetails(string strCall, string strwhere,string strFDate,string strTDate)
        {
            int i = 0;
            DG.Rows.Clear();
            objBill = accmSc.GetBillReceiptList(strCall, strwhere, strFDate,strTDate).ToList();
            if (objBill.Count > 0)
            {
                DG.Rows.Add(objBill.Count);
                foreach (Billling inv in objBill)
                {
                    DG[0, i].Value = inv.BillNumber;
                    DG[1, i].Value = inv.strReceiveddate;
                    DG[2, i].Value = inv.dblCertifyAmnt;
                    
                    DG[3, i].Value = "Print";

                   
                        if (i % 2 == 0)
                        {
                            DG.Rows[i].DefaultCellStyle.BackColor = Color.Aqua;
                        }
                        else
                        {
                            DG.Rows[i].DefaultCellStyle.BackColor = Color.Beige;
                        }
                        DG[3, i].Style.BackColor = Color.Beige;
                   

                    //DG[6,i].Style.te .Name = "Go";
                    i = i + 1;
                }
                DG.AllowUserToAddRows = false;
            }
            DG.AllowUserToAddRows = false;

        }



        private void FormatData(DataGridView dtv)
        {
            DG.RowTemplate.Height = 30;
            DG.DefaultCellStyle.Font = new Font("Tahoma", 10);
            DG.Columns.Add(Create_Grid_Column("Bill No", "Bill No", 300, true, DataGridViewContentAlignment.TopLeft, false));//false
            DG.Columns.Add(Create_Grid_Column("Receipt Date", "Receipt Date", 200, true, DataGridViewContentAlignment.TopLeft, false));//false
            DG.Columns.Add(Create_Grid_Column("Certify Amount", "Certify Amount", 200, true, DataGridViewContentAlignment.TopLeft, false));//false
            DG.Columns.Add(Create_Grid_Column_button("Print", "Print", "Print", 100, true, DataGridViewContentAlignment.TopCenter, true));
        }


        public DataGridViewButtonColumn Create_Grid_Column_button(string pname, string htext, string btext, int cwidth, Boolean true_false,
                                                                  DataGridViewContentAlignment Align, Boolean read_only)
        {
            DataGridViewButtonColumn col0 = new DataGridViewButtonColumn();
            col0.DataPropertyName = pname;
            col0.HeaderText = htext;
            col0.Text = btext;
            col0.DefaultCellStyle.ForeColor = Color.Red;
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

        private void DG_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex==3)
            {
                frmReportViewer objfrm = new frmReportViewer();
                objfrm.selector = ViewerSelector.BillReceiptList;
                objfrm.Where = DG.Rows[e.RowIndex].Cells[0].Value.ToString();
                objfrm.ShowDialog();
            }
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
           
            if (radInventory.Checked == true)
            {
                mGetBiiDetails("3", "", dteFdate.Text, dteToDate.Text);
            }
            else
            {
                mGetBiiDetails("5", " ", dteFdate.Text, dteToDate.Text);
            }
        }

        private void radPharmacy_Click(object sender, EventArgs e)
        {
            mGetBiiDetails("4", "", "", "");
        }

        private void radInventory_Click(object sender, EventArgs e)
        {
            mGetBiiDetails("1", "", "", "");
        }

        private void txtSerach_KeyUp(object sender, KeyEventArgs e)
        {
            SearchListViewCode(objBill, txtSerach.Text);
        }

    }
}
