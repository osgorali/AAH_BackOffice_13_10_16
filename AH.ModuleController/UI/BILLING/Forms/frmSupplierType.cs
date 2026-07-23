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
    public partial class frmSupplierType : AH.Shared.UI.frmSmartFormStandard
    {
        AccountsMSSR.ACCMSWSClient accmSc = new AccountsMSSR.ACCMSWSClient();
        public frmSupplierType()
        {
            InitializeComponent();
        }
        private ContractorType PopulateContractorType()
        {
            ContractorType objcTtype = new ContractorType();

            if (txtCode.Text !="")
            {
                objcTtype.ContractorTypeCode = txtCode.Text;
            }
            else
            {
                objcTtype.ContractorTypeCode = "";
            }
            objcTtype.TypeNameEng = txtTypeNameEng.Text;
            objcTtype.TypeNameBangla = txtTypeNameBangla.Text;
            objcTtype.dblFrange = Convert.ToDouble(txtFrmRange.Text.ToString());
            objcTtype.dblTrange = Convert.ToDouble(txtTRange.Text.ToString());
            objcTtype.dbTaxlPercenatge = Convert.ToDouble(txtPercentage.Text);
            objcTtype.dblVatPercenatge = Convert.ToDouble(txtVat.Text);
            objcTtype.intSuppType = Convert.ToInt16(cboSupplierType.SelectedValue.ToString());

            EntryParameter ep = new EntryParameter();
            ep.EntryBy = Utility.UserId;
            ep.CompanyID = Utility.CompanyID;
            ep.LocationID = Utility.LocationID;
            ep.MachineID = Utility.MachineID;
            objcTtype.EntryParameter = ep;
            return objcTtype;
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
           
            if (cboSupplierType.Text =="--Select--")
            {
                MessageBox.Show("Select Supplier Type");
                return;
            }
            var strResponse = MessageBox.Show("Do You  want to Save?", "Save Button", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            
            try
            {
                if (strResponse == DialogResult.Yes)
                {
                    ContractorType objcc = PopulateContractorType();
                    short i = accmSc.InserSupplierType(objcc);

                    if (i == 1)
                    {
                        MessageBox.Show("Inserted Successfully...");
                    }

                    txtTypeNameBangla.Text = "";
                    txtTypeNameEng.Text = "";
                    txtFrmRange.Text = "";
                    txtTRange.Text = "";
                    txtPercentage.Text = "";
                    txtTypeNameEng.Focus();
                    LoadListView();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

        }



        private void LoadListView()
        {
            lvwContractorType.Items.Clear();
            List<ContractorType> objCon = accmSc.DisplayContractorType("All","",0).ToList();
            if (objCon.Count > 0)
            {
                foreach (ContractorType Con in objCon)
                {

                    ListViewItem itm = new ListViewItem(Con.ContractorTypeCode);
                    itm.SubItems.Add(Con.TypeNameEng);
                    itm.SubItems.Add(Con.TypeNameBangla);
                    itm.SubItems.Add(Con.dblFrange.ToString());
                    itm.SubItems.Add(Con.dblTrange.ToString());
                    itm.SubItems.Add(Con.dbTaxlPercenatge.ToString());
                    itm.SubItems.Add(Con.dblVatPercenatge.ToString());
                    itm.SubItems.Add(Con.intSuppType.ToString());

                    lvwContractorType.Items.Add(itm);
                }

            }
        }

        private void frmSupplierType_Load(object sender, EventArgs e)
        {
            Dictionary<string, string> objType = new Dictionary<string, string>();
            objType.Add("0", "--Select--");
            objType.Add("1", "Contractor");
            objType.Add("2", "Supplier");
            objType.Add("3", "Others");
            cboSupplierType.DataSource = new BindingSource(objType, null);
            cboSupplierType.DisplayMember = "Value";
            cboSupplierType.ValueMember = "Key";
            LoadListView();
        }

        private void lvwContractorType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lvwContractorType.SelectedItems.Count > 0)
            {

                ListViewItem itm = lvwContractorType.SelectedItems[0];
                txtCode.Text = itm.SubItems[0].Text;
                txtTypeNameEng.Text = itm.SubItems[1].Text;
                txtTypeNameBangla.Text = itm.SubItems[2].Text;
                txtFrmRange.Text = itm.SubItems[3].Text;
                txtTRange.Text = itm.SubItems[4].Text;
                txtPercentage.Text = itm.SubItems[5].Text;
                txtVat.Text  = itm.SubItems[6].Text;
                cboSupplierType.SelectedValue = itm.SubItems[7].Text;

                txtTypeNameEng.Focus();
                btnSave.Enabled = false;
                btnEdit.Enabled = true;

            }
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            btnSave.Enabled = true;
            btnEdit.Enabled = false;
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (cboSupplierType.Text == "--Select--")
            {
                MessageBox.Show("Select Supplier Type");
                return;
            }
            var strResponse = MessageBox.Show("Do You  want to Update?", "Save Button", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            try
            {
                if (strResponse == DialogResult.Yes)
                {
                    ContractorType objcc = PopulateContractorType();
                    short i = accmSc.UpdateSupplierType(objcc);

                    if (i == 1)
                    {
                        MessageBox.Show("Updated Successfully...");
                    }

                    txtTypeNameBangla.Text = "";
                    txtTypeNameEng.Text = "";
                    txtFrmRange.Text = "";
                    txtTRange.Text = "";
                    txtPercentage.Text = "";
                    LoadListView();
                    txtTypeNameEng.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void txtTypeNameEng_KeyPress(object sender, KeyPressEventArgs e)
        {

            if (e.KeyChar == (char)Keys.Return)
            {
                txtTypeNameBangla.Focus();
            }

        }

        private void txtTypeNameBangla_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Return)
            {
                txtFrmRange.Focus();
            }

        }

        private void txtTRange_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Return)
            {
                txtPercentage.Focus();
            }
        }

        private void txtFrmRange_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Return)
            {
                txtTRange.Focus();
            }

        }

        private void txtPercentage_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Return)
            {
                txtVat.Focus();
            }
        }

        private void cboSupplierType_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar ==(char)Keys.Return)
            {
                txtTypeNameBangla.Focus();
            }
        }

        private void txtVat_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Return)
            {
                btnSave.Focus();
            }
        }









    }
}
