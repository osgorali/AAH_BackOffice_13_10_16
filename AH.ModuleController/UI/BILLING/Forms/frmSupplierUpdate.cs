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
    public partial class frmSupplierUpdate : AH.Shared.UI.frmSmartFormStandard
    {
        AccountsMSSR.ACCMSWSClient accmSc = new AccountsMSSR.ACCMSWSClient();
        List<Billling> objCat;
        public frmSupplierUpdate()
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
            DGLeft.Columns.Add(Create_Grid_Column("Name", "Name", 270, true, DataGridViewContentAlignment.TopLeft, true));//false
            DGLeft.Columns.Add(CreateChkBxGrd(" ", " ", 80, true, DataGridViewContentAlignment.TopCenter, false, false, "checkbox"));

            DGRight.Columns.Add(Create_Grid_Column("Code", "code", 140, false, DataGridViewContentAlignment.TopLeft, true));
            DGRight.Columns.Add(Create_Grid_Column("English Name", "English Name", 230, true, DataGridViewContentAlignment.TopLeft, true));//false
            DGRight.Columns.Add(Create_Grid_Column("Bangla Name", "Bangla Name", 100, true, DataGridViewContentAlignment.TopLeft, true));//false
            DGRight.Columns.Add(Create_Grid_Column("Type Name", "Type Name", 100, true, DataGridViewContentAlignment.TopLeft, true));//false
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

        private void frmSupplierUpdate_Load(object sender, EventArgs e)
        {
            FormatData();
            LoadSupplier(1);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            
            if (txtSupplierNameBangle.Text =="")
            {
                MessageBox.Show("Cannot Empty..");
                txtSupplierNameBangle.Focus();
                return;
            }
            if (txtSupplierTypeBangla.Text == "")
            {
                MessageBox.Show("Cannot Empty..");
                txtSupplierTypeBangla.Focus();
                return;
            }

            for (int i = 0; i < DGLeft.Rows.Count; i++)
            {
                if (Convert.ToBoolean(DGLeft.Rows[i].Cells[2].Value) == true)
                {

                    if (DGLeft[0, i].Value != null)
                    {
                        mAdditem(DGLeft[0, i].Value.ToString(), DGLeft[1, i].Value.ToString(), txtSupplierNameBangle.Text, txtSupplierTypeBangla.Text);
                            
                    }
                    txtSupplierNameBangle.Text = "";
                    txtSupplierTypeBangla.Text = "";
                }
            }
        }
        private void LoadSupplier(int intsuptype)
        {
            try
            {

                DGLeft.Rows.Clear();
                objCat = accmSc.GetBiilingSupplier(intsuptype).ToList();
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


        private void mAdditem(string strVendorID, string strVendorName, string strBangleName, string strBanglaSuppType)
        {
            int selRaw;
            int intTotal = 0;
            string strDown = "";
            Boolean blngCheck = false;
            for (int j = 0; j < DGRight.RowCount; j++)
            {
                if (DGRight[0, j].Value != null)
                {
                    strDown = DGRight[0, j].Value.ToString();
                }
                if (strVendorID == strDown.ToString())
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
                    DGRight[0, selRaw].Value = strVendorID;
                    DGRight[1, selRaw].Value = strVendorName;
                    DGRight[2, selRaw].Value = strBangleName;
                    DGRight[3, selRaw].Value = strBanglaSuppType;
                    intTotal = intTotal + 1;
                }
                //txtNetTotal.Text = intTotal.ToString();
            }
            DGRight.AllowUserToAddRows = false;
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            short i=0;
            for (int j=0;j<DGRight.Rows.Count;j++)
            {
                i = accmSc.UpdateSupplirBangla(DGRight.Rows[i].Cells[0].Value.ToString(), 
                                                    DGRight.Rows[i].Cells[2].Value.ToString(), DGRight.Rows[i].Cells[3].Value.ToString());
            }

            if (i==1)
            {
                MessageBox.Show("Update Successfully..");
            }

        }

        private void btnList_Click(object sender, EventArgs e)
        {
            frmSupplierList objfrm = new frmSupplierList();
            objfrm.ShowDialog();
        }

        private void radInventory_CheckedChanged(object sender, EventArgs e)
        {
            LoadSupplier(1);
        }

        private void radPhramacy_CheckedChanged(object sender, EventArgs e)
        {
            LoadSupplier(2);
        }

        private void radcontartcor_CheckedChanged(object sender, EventArgs e)
        {
            LoadSupplier(3);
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

    }
}
