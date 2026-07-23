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
    public partial class frmTaxVatMapping : AH.Shared.UI.frmSmartFormStandard
    {
        AccountsMSSR.ACCMSWSClient accmSc = new AccountsMSSR.ACCMSWSClient();

        List<Billling> objCat;
        List<ContractorType> objCon1;
        public frmTaxVatMapping()
        {
            InitializeComponent();
        }

        private void FormatData()
        {
            DGLeft.RowTemplate.Height = 30;
            DGLeft.DefaultCellStyle.Font = new Font("Tahoma", 10);
            DGRight.RowTemplate.Height = 30;

            DGRight.DefaultCellStyle.Font = new Font("Tahoma", 10);
            DGLeft.Columns.Add(Create_Grid_Column("Code", "code", 140, false, DataGridViewContentAlignment.TopLeft, true));
            DGLeft.Columns.Add(Create_Grid_Column("Name", "Name", 300, true, DataGridViewContentAlignment.TopLeft, true));//false
            DGLeft.Columns.Add(CreateChkBxGrd(" ", " ", 80, true, DataGridViewContentAlignment.TopCenter, false, false, "checkbox"));
            DGRight.Columns.Add(Create_Grid_Column("Code", "code", 140, true, DataGridViewContentAlignment.TopLeft, true));
            DGRight.Columns.Add(Create_Grid_Column("Name", "Name", 300, true, DataGridViewContentAlignment.TopLeft, true));//false
            DGRight.Columns.Add(Create_Grid_Column("Frange", "Frange", 100, false, DataGridViewContentAlignment.TopLeft, true));//false
            DGRight.Columns.Add(Create_Grid_Column("Trange", "Trange", 100, false, DataGridViewContentAlignment.TopLeft, true));//false
            DGRight.Columns.Add(Create_Grid_Column("Tax", "Tax", 40, true, DataGridViewContentAlignment.TopLeft, false));//false
            DGRight.Columns.Add(Create_Grid_Column("Vat", "Vat", 50, true, DataGridViewContentAlignment.TopLeft, false));//false
            DGRight.Columns.Add(Create_Grid_Column_button("Del.", "Del.", "Del.", 40, true, DataGridViewContentAlignment.TopCenter, true));
           
        }
        private DataGridViewCheckBoxColumn CreateChkBxGrd(string pname, string htext, int cwidth, Boolean visibility, DataGridViewContentAlignment Algin, bool IsReadOnly, bool Isfrozen, string columnType)
        {
            DataGridViewCheckBoxColumn Ckbox = new DataGridViewCheckBoxColumn();
            Ckbox.DataPropertyName = pname;
            Ckbox.HeaderText = htext;
            Ckbox.Name = pname;
            Ckbox.DefaultCellStyle.ForeColor = Color.Black;
            Ckbox.DefaultCellStyle.BackColor = Color.White;
            Ckbox.Visible = visibility;
            Ckbox.DefaultCellStyle.Alignment = Algin;
            Ckbox.Width = cwidth - 1;
            Ckbox.ReadOnly = IsReadOnly;
            Ckbox.Frozen = Isfrozen;
            return Ckbox;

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
        private void btnAdd_Click(object sender, EventArgs e)
        {
          
            for (int i = 0; i < DGLeft.Rows.Count; i++)
            {
                if (Convert.ToBoolean(DGLeft.Rows[i].Cells[2].Value) == true)
                {

                    if (DGLeft[0, i].Value != null)
                    {
                        mAdditem(DGLeft[0, i].Value.ToString(), DGLeft[1, i].Value.ToString(),
                            Convert.ToDouble(txtFRange.Text), Convert.ToDouble(txtTRange.Text),Convert.ToDouble(txtTax.Text),
                            Convert.ToDouble(txtVat.Text));
                    }
                }
            }
        }


        private void mAdditem(string strVendorID, string strVendorName,double  dblFRange,double dblTrange,double dblTax,double dblVat)
        {
            int selRaw;
            int intTotal = 0;
            string strDown = "";
            string strDownName = "";
            Boolean blngCheck = false;
            for (int j = 0; j < DGRight.RowCount; j++)
            {
                if (DGRight[0, j].Value != null)
                {
                    strDown = DGRight[0, j].Value.ToString();
                    strDownName = DGRight[1, j].Value.ToString();
                }
                if (strVendorID == strDown.ToString() &&  strVendorName ==strDownName)
                {
                    blngCheck = true;
                }

            }
            if (blngCheck == false)
            {

                DGRight.AllowUserToAddRows = true;
                selRaw = Convert.ToInt16(DGRight.RowCount.ToString());
                selRaw = selRaw - 1;
                DGRight.Rows.Add(1);
                for (int i = 1; i < DGRight.Rows.Count; i++)
                {
                    DGRight[0, selRaw].Value = strVendorID.ToString();
                    DGRight[1, selRaw].Value = strVendorName.ToString();
                    DGRight[2, selRaw].Value = dblFRange.ToString();
                    DGRight[3, selRaw].Value = dblTrange.ToString();
                    DGRight[4, selRaw].Value = dblTax.ToString();
                    DGRight[5, selRaw].Value = dblVat.ToString();
                    intTotal = intTotal + 1;
                }
                //txtNetTotal.Text = intTotal.ToString();
            }
            DGRight.AllowUserToAddRows = false;
        }

        private void frmTaxVatMapping_Load(object sender, EventArgs e)
        {
            FormatData();
            Dictionary<string, string>objType = new Dictionary<string, string>();
            objType.Add("0", "--Select--");
            objType.Add("1", "Contractor");
            objType.Add("2", "Supplier");
            objType.Add("3", "Others");
            cboSupplierType.DataSource = new BindingSource(objType, null);
            cboSupplierType.DisplayMember = "Value";
            cboSupplierType.ValueMember = "Key";
            //cboSupplierType.ValueMember = "Key";
            //cboSupplierType.DisplayMember = "Value";
            //cboSupplierType.DataSource = new BindingSource(accmSc.GetBiilingContractorType(), null);
            LoadSupplier(1);

        }


        private void LoadSupplier(int inttype)
        {
            try
            {
             
                DGLeft.Rows.Clear();
                objCat = accmSc.GetBiilingSupplier(inttype).ToList();
                foreach (Billling dc in objCat)
                {
                    if (dc.VendorId != "")
                    {
                        maddItem(dc.VendorId, dc.VendorName);
                    }
                }
            }

           
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }



        private void maddItem(string strSuppCode, string strSuppName)
        {
            int selRaw;
            DGLeft.AllowUserToAddRows = true;
            selRaw = Convert.ToInt16(DGLeft.RowCount.ToString());
            selRaw = selRaw - 1;
            DGLeft.Rows.Add(1);
            DGLeft[0, selRaw].Value = strSuppCode.ToString();
            DGLeft[1, selRaw].Value = strSuppName.ToString();
            DGLeft.AllowUserToAddRows = false;
        
        }

        private void cboSupplierType_SelectedIndexChanged(object sender, EventArgs e)
        {
            int intModule;
            if (cboSupplierType.Text !="--Select--")
            {
                //List<ContractorType> objCon = accmSc.DisplayContractorType("Ind", cboSupplierType.SelectedValue.ToString()).ToList();
                //if (objCon.Count > 0)
                //{
                //    foreach (ContractorType Con in objCon)
                //    {
                //        txtFRange.Text = Con.dblFrange.ToString();
                //        txtTRange.Text = Con.dblTrange.ToString();
                //        txtTax.Text = Con.dbTaxlPercenatge.ToString();
                      
                //    }

                //}
                if (radcontartcor.Checked==true)
                {
                    intModule = 2;
                }
                else if (radInventory.Checked==true)
                {
                    intModule = 1;
                }
                else
                {
                    intModule = 0;
                }
                DGRight.Rows.Clear();
                if (intModule == 1)
                {
                    objCon1 = accmSc.DisplayContractorType("Det", cboSupplierType.SelectedValue.ToString(), intModule).ToList();
                }
                else if (intModule==0)
                {
                    objCon1 = accmSc.DisplayContractorType("DetPhar", cboSupplierType.SelectedValue.ToString(), intModule).ToList();
                }

                if (objCon1.Count > 0)
                {
                    int i = 0;

                    //DGRight.Rows.Add(objCon1.Count);
                  
                    foreach (ContractorType Con in objCon1)
                    {
                        DGRight.Rows.Add(1);
                        DGRight[0, i].Value = Con.SupplierCode ;
                        DGRight[1, i].Value = Con.SupplierName;
                        DGRight[2, i].Value = Con.dblFrange;
                        DGRight[3, i].Value = Con.dblTrange;
                        DGRight[4, i].Value = Con.dbTaxlPercenatge;
                        DGRight[5, i].Value = Con.dblVatPercenatge;

                        i += 1;
                    }

                }

                DGRight.AllowUserToAddRows = false;

            }
        }

        private void SearchListViewCodeRight(IEnumerable<ContractorType> tests, string searchString = "")
        {
            IEnumerable<ContractorType> query;



            query = tests.Where(x => x.SupplierName.ToLower().Trim().Contains(searchString.ToLower().Trim()));

            DGRight.Rows.Clear();
            int i = 0;
            try
            {

                //  DG.Rows.Add(j);
                foreach (ContractorType inv in query)
                {
                    DGRight.Rows.Add(1);
                    DGRight[0, i].Value = inv.SupplierCode;
                    DGRight[1, i].Value = inv.SupplierName;
                    DGRight[2, i].Value = inv.dblFrange;
                    DGRight[3, i].Value = inv.dblTrange;
                    DGRight[4, i].Value = inv.dbTaxlPercenatge;
                    DGRight[5, i].Value = inv.dblVatPercenatge;
                    i = i + 1;
                }
                DGRight.AllowUserToAddRows = false;


            }

            catch (Exception ex)
            {

            }

        }

        private void textBox1_KeyUp(object sender, KeyEventArgs e)
        {
            SearchListViewCode(objCat, textBox1.Text);
        }



        private void SearchListViewCode(IEnumerable<Billling> tests, string searchString = "")
        {
            IEnumerable<Billling> query;

           
           
           query = tests.Where(x => x.VendorName.ToLower().Trim().Contains(searchString.ToLower().Trim()));
           
            DGLeft.Rows.Clear();
            int i = 0;
            try
            {

                //  DG.Rows.Add(j);
                foreach (Billling inv in query)
                {
                    DGLeft.Rows.Add(1);
                    DGLeft[0, i].Value = inv.VendorId;
                    DGLeft[1, i].Value = inv.VendorName;
                    i = i + 1;
                }
                DGLeft.AllowUserToAddRows = false;


            }

            catch (Exception ex)
            {

            }

        }
        private ContractorType PopulateContractorType(string strCType,string strSupplierCode,
                                                        double fRange,double tRange,double Tax,double Vat,int intModule)
        {
            ContractorType objcTtype = new ContractorType();
            objcTtype.ContractorTypeCode = strCType;
            objcTtype.SupplierCode = strSupplierCode;
            objcTtype.dblFrange = fRange;
            objcTtype.dblTrange = tRange;
            objcTtype.dbTaxlPercenatge = Tax;
            objcTtype.dblVatPercenatge = Vat;
            objcTtype.Module = intModule;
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
            var strResponse = MessageBox.Show("Do You  want to Save?", "Save Button", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            short i=0,intModule=0;
            string strcTypeCode="", vendorid="";
            double dblFRange=0, dblTrange=0, vat=0,tax=0;
            if (radcontartcor.Checked==true)
            {
                intModule = 0;
            }
            else if (radInventory.Checked==true)
            {
                intModule = 1;
            }
            else
            {
                intModule = 0;
            }



            try
            {
                if (strResponse == DialogResult.Yes)
                {
                    for (int k = 0; k < DGRight.Rows.Count; k++)
                    {
                        strcTypeCode =cboSupplierType.SelectedValue.ToString();
                        vendorid = DGRight.Rows[k].Cells[0].Value.ToString();
                        dblFRange = Convert.ToDouble(DGRight.Rows[k].Cells[2].Value.ToString());
                        dblTrange = Convert.ToDouble(DGRight.Rows[k].Cells[3].Value.ToString());
                        tax = Convert.ToDouble(DGRight.Rows[k].Cells[4].Value.ToString());
                        vat = Convert.ToDouble(DGRight.Rows[k].Cells[5].Value.ToString());

                        ContractorType objcc = PopulateContractorType(strcTypeCode, vendorid, dblFRange, dblTrange,tax, vat,intModule);
                        i = accmSc.InserContMapping(objcc);
                    }
                    if (i == 1)
                    {
                        MessageBox.Show("Inserted Successfully...");
                        chkSelect.Checked = false;
                    }

                    
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void DGRight_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex==6)
            {
                DGRight.Rows.RemoveAt(e.RowIndex);
            }
        }

        private void radPhramacy_CheckedChanged(object sender, EventArgs e)
        {
            DGRight.Rows.Clear();
            cboSupplierType.SelectedIndex = 0;
            LoadSupplier(2);
        }

        private void radcontartcor_CheckedChanged(object sender, EventArgs e)
        {
            DGRight.Rows.Clear();
            cboSupplierType.SelectedIndex = 0;
            LoadSupplier(3);
        }

        private void radInventory_CheckedChanged(object sender, EventArgs e)
        {
            DGRight.Rows.Clear();
            cboSupplierType.SelectedIndex = 0;
            LoadSupplier(1);
        }

        private void chkSelect_CheckedChanged(object sender, EventArgs e)
        {
            if (chkSelect.Checked==true)
            {
                for (int k = 0; k < DGLeft.Rows.Count; k++)
                {
                    Convert.ToBoolean(DGLeft.Rows[k].Cells[2].Value = true);
                }
            }
            else
            {
                for (int k = 0; k < DGLeft.Rows.Count; k++)
                {
                    Convert.ToBoolean(DGLeft.Rows[k].Cells[2].Value = false);
                }


            }
        }

        private void txtSerachNew_KeyUp(object sender, KeyEventArgs e)
        {
            SearchListViewCodeRight(objCon1, txtSerachNew.Text);
        }





    }
}
