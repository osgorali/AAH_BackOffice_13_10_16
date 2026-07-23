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
    public partial class frmSupplierList : AH.Shared.UI.frmSmartFormStandard
    {
        AccountsMSSR.ACCMSWSClient accmSc = new AccountsMSSR.ACCMSWSClient();
        List<ContractorType> objCon1;
        public frmSupplierList()
        {
            InitializeComponent();
        }

        private void frmSupplierList_Load(object sender, EventArgs e)
        {
            if (radInventory.Checked == true)
            {
                objCon1 = accmSc.DisplayContractorType("Supp", "", 0).ToList();
                {
                    foreach (ContractorType objType in objCon1)
                    {
                        ListViewItem itm = new ListViewItem(objType.SupplierName);
                        //itm.SubItems.Add(objType.SupplierName.ToString());
                        itm.SubItems.Add(objType.TypeNameBangla.ToString());
                        itm.SubItems.Add(objType.TypeNameEng.ToString());
                        lvwSuppList.Items.Add(itm);
                    }
                }
            }
            else
            {
                objCon1 = accmSc.DisplayContractorType("Phar", "", 0).ToList();
                {
                    foreach (ContractorType objType in objCon1)
                    {
                        ListViewItem itm = new ListViewItem(objType.SupplierName);
                        //itm.SubItems.Add(objType.SupplierName.ToString());
                        itm.SubItems.Add(objType.TypeNameBangla.ToString());
                        itm.SubItems.Add(objType.TypeNameEng.ToString());
                        lvwSuppList.Items.Add(itm);
                    }
                }
            }






        }

        private void radInventory_CheckedChanged(object sender, EventArgs e)
        {
            lvwSuppList.Items.Clear();
                objCon1 = accmSc.DisplayContractorType("Supp", "", 0).ToList();
                {
                    foreach (ContractorType objType in objCon1)
                    {
                        ListViewItem itm = new ListViewItem(objType.SupplierName);
                        //itm.SubItems.Add(objType.SupplierName.ToString());
                        itm.SubItems.Add(objType.TypeNameBangla.ToString());
                        itm.SubItems.Add(objType.TypeNameEng.ToString());
                        lvwSuppList.Items.Add(itm);
                    }
                }
            }

        private void radPhramacy_CheckedChanged(object sender, EventArgs e)
        {
            lvwSuppList.Items.Clear();
            objCon1 = accmSc.DisplayContractorType("Phar", "", 0).ToList();
                {
                    foreach (ContractorType objType in objCon1)
                    {
                        ListViewItem itm = new ListViewItem(objType.SupplierName);
                        //itm.SubItems.Add(objType.SupplierName.ToString());
                        itm.SubItems.Add(objType.TypeNameBangla.ToString());
                        itm.SubItems.Add(objType.TypeNameEng.ToString());
                        lvwSuppList.Items.Add(itm);
                    }
                }
        
          
        }







    }
}
