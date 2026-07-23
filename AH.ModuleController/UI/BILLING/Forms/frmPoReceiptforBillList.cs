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
    public partial class frmPoReceiptforBillList : AH.Shared.UI.frmSmartFormStandard
    {
        AccountsMSSR.ACCMSWSClient accmSc = new AccountsMSSR.ACCMSWSClient();
        public frmPoReceiptforBillList()
        {
            InitializeComponent();
        }

        private void frmPoReceiptforBillList_Load(object sender, EventArgs e)
        {
            FormatData(DG);
            if (radInventory.Checked==true)
            {
                mGetBiiDetails(dteFdate.Text, dteToDate.Text, "Inv");
            }
            else
            {
                mGetBiiDetails(dteFdate.Text, dteToDate.Text, "Pha");
            }
        }

        private void mGetBiiDetails(string fdate, string tDate, string call)
        {
            int i = 0;
            List<Billling> objBill = accmSc.GetPoDetailsforBill(call, fdate, tDate).ToList();
            DG.Rows.Clear();
            if (objBill.Count > 0)
            {
               
                DG.Rows.Add(objBill.Count);

                foreach (Billling inv in objBill)
                {
                    DG[0, i].Value = inv.PoNo;
                    DG[1, i].Value = inv.VendorName;
                    DG[2, i].Value = inv.BillAmount;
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
                        //DG[3, i].Style.BackColor = Color.BurlyWood;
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
            dtv.RowTemplate.Height = 30;
            dtv.DefaultCellStyle.Font = new Font("Tahoma", 10);
            dtv.Columns.Add(Create_Grid_Column("POID", "POID", 200, true, DataGridViewContentAlignment.TopLeft, true));//false
            dtv.Columns.Add(Create_Grid_Column("Supplier Name", "Supplier Name", 400, true, DataGridViewContentAlignment.TopLeft, true));//false
            dtv.Columns.Add(Create_Grid_Column("Bill Amount", "Bill Amount", 150, true, DataGridViewContentAlignment.TopLeft, true));//false
            dtv.Columns.Add(Create_Grid_Column_button("Delete", "Delete", "Delete", 60, true, DataGridViewContentAlignment.TopCenter, true));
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

        private void btnShow_Click(object sender, EventArgs e)
        {
            if (radInventory.Checked == true)
            {
                mGetBiiDetails(dteFdate.Value.ToShortDateString() , dteToDate.Value.ToShortDateString(), "Inv");
            }
            else
            {
                mGetBiiDetails(dteFdate.Value.ToShortDateString(), dteToDate.Value.ToShortDateString(), "Pha");
            }
        }

        private void radInventory_Click(object sender, EventArgs e)
        {
            if (radInventory.Checked == true)
            {
                mGetBiiDetails(dteFdate.Value.ToShortDateString(), dteToDate.Value.ToShortDateString(), "Inv");
            }
            else
            {
                mGetBiiDetails(dteFdate.Value.ToShortDateString(), dteToDate.Value.ToShortDateString(), "Pha");
            }
        }

        private void radPhramacy_Click(object sender, EventArgs e)
        {
            if (radInventory.Checked == true)
            {
                mGetBiiDetails(dteFdate.Value.ToShortDateString(), dteToDate.Value.ToShortDateString(), "Inv");
            }
            else
            {
                mGetBiiDetails(dteFdate.Value.ToShortDateString(), dteToDate.Value.ToShortDateString(), "Pha");
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
             int i;
             if (radInventory.Checked == true)
             {
                 i = 0;
             }
             else
             {
                 i = 1;
             }
            frmReportViewer objfrm = new frmReportViewer();
            objfrm.selector = ViewerSelector.PoBillReceiptList;
            objfrm.strFromDate = dteFdate.Value.ToShortDateString ();
            objfrm.strToDate = dteToDate.Value.ToShortDateString();
            objfrm.intSelection = i;
            objfrm.ShowDialog();
        }











    }
}
