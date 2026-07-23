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
    public partial class frmConfig : AH.Shared.UI.frmSmartFormStandard
    {
        AccountsMSSR.ACCMSWSClient accmSc = new AccountsMSSR.ACCMSWSClient();

        public string strGmrNo { set; get; }
        public string strPoNo { set; get; }
        public string strSupplierNo { set; get; }
        public string strSupplierName { set; get; }

        public frmConfig()
        {
            InitializeComponent();
        }

        private void frmConfig_Load(object sender, EventArgs e)
        {
            txtGmrNo.Text = strGmrNo;
            txtPoNo.Text = strPoNo;
            txtSupplierCode.Text = strSupplierNo;
            txtSupplierName.Text = strSupplierName;
            List<Billling> objbill = accmSc.GetBillConfig(strGmrNo, strPoNo, strSupplierNo).ToList();
            if (objbill.Count >0)
            {
                foreach (Billling bill in objbill)
                {
                    if (bill.intVatInclusive ==1)
                    {
                        chkvat.Checked = true;
                    }
                    else
                    {
                        chkvat.Checked = false;
                    }
                    if (bill.intTaxInclusive == 1)
                    {
                        chkTax.Checked = true;
                    }
                    else
                    {
                        chkTax.Checked = false;
                    }


                }

            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            //short i=accmSc.InsertBillConfig()
            int vat=0,tax=0;
            if (chkvat.Checked==true )
            {
                vat=1;
            }

            if (chkTax.Checked==true )
            {
                tax=1;
            }

            short i = accmSc.InsertBillConfig(txtGmrNo.Text, txtPoNo.Text, txtSupplierCode.Text, vat, tax);

            if (i==1)
            {
                MessageBox.Show("Inserted Successfully...");
                this.Dispose();
            }


        }











    }
}
