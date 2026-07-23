using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Linq;
using System.Windows.Forms;
using AH.DUtility;
using AH.ModuleController.INVMSSR;

namespace AH.ModuleController.UI.INVMS.Forms
{
    public partial class frmGRNSearchForReturn : AH.Shared.UI.frmSmartFormStandard
    {
        INVMSSR.INVMSWSClient invSr = new INVMSSR.INVMSWSClient();

        public delegate void AddAllClick(List<MaterialReceive> items, object sender, EventArgs e);
        public AddAllClick onAddAllButtonClicked;
        public frmGRNSearchForReturn()
        {
            InitializeComponent();
        }
        private void FormatData(DataGridView dtv)
        {
            dtv.Height = 270;
            dtv.Width = 210;

            dtv.AutoGenerateColumns = false;
            dtv.EditMode = DataGridViewEditMode.EditProgrammatically;

            //dtv.Location = new Point(cboParam3.Location.X, cboParam3.Location.Y);

            DataGridViewTextBoxColumn ID = new DataGridViewTextBoxColumn();
            ID.Name = "ID";
            ID.DataPropertyName = "ID";
            ID.Width = 0;
            ID.Visible = false;
            dtv.Columns.Add(ID);

            DataGridViewTextBoxColumn Name = new DataGridViewTextBoxColumn();
            Name.Name = "Name";
            Name.DataPropertyName = "Name";
            Name.Width = 200;
            dtv.Columns.Add(Name);


        }
        private void populateDataToGrid(DataGridView dtv)
        {

            dgvProductList.Visible = true;

            long result;
            Int16 intCheck;
            if (long.TryParse(txtItemID.Text, out result))
            {
                intCheck = 0;
            }
            else
            {
                intCheck = 1;
            }
            List<ItemMaster> list = new List<ItemMaster>();

            list.AddRange(invSr.GetItemsName(txtItemID.Text, intCheck).ToList());
            dgvProductList.DataSource = list.Select(data => new { ID = data.ID, Name = data.Name }).ToList();
            this.dgvProductList.Focus();
        }
        private void txtItemID_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                
                        populateDataToGrid(dgvProductList);
                        dgvProductList.Focus();
                  
                   
            }
            if (e.KeyCode == Keys.Down)
            {
                if (txtItemID.Text.Length == 0)
                {
                    MessageBox.Show("Please put a valid name", Utility.MessageCaptionMsg, MessageBoxButtons.OK);
                    txtItemID.Select();
                    return;

                }
                populateDataToGrid(dgvProductList);
                dgvProductList.Focus();
            }
        }
        private void FormatDataGridViewForMrr(DataGridView dtv)
        {
            dtv.AutoGenerateColumns = false;
            dtv.AllowUserToAddRows = false;

            DataGridViewTextBoxColumn coldate = new DataGridViewTextBoxColumn();
            coldate.Name = "GRN Date";
            coldate.DataPropertyName = "GRN Date";
            coldate.Width = 90;
            coldate.Visible = true;
            coldate.ReadOnly = true;
            dtv.Columns.Add(coldate);
            DataGridViewTextBoxColumn colprno = new DataGridViewTextBoxColumn();
            colprno.Name = "GRN No";
            colprno.DataPropertyName = "GRN No";
            colprno.Width = 150;
            colprno.Visible = true;
            colprno.ReadOnly = true;
            dtv.Columns.Add(colprno);
            DataGridViewTextBoxColumn itemid = new DataGridViewTextBoxColumn();
            itemid.Name = "ID";
            itemid.DataPropertyName = "ID";
            itemid.Width = 100;
            itemid.Visible = true;
            itemid.ReadOnly = true;
            dtv.Columns.Add(itemid);
            DataGridViewTextBoxColumn itemname = new DataGridViewTextBoxColumn();
            itemname.Name = "Item Name";
            itemname.DataPropertyName = "Item Name";
            itemname.Width = 300;
            itemname.Visible = true;
            itemname.ReadOnly = true;
            dtv.Columns.Add(itemname);
            DataGridViewTextBoxColumn colunit = new DataGridViewTextBoxColumn();
            colunit.Name = "Unit";
            colunit.DataPropertyName = "Unit";
            colunit.Width = 80;
            colunit.Visible = true;
            colunit.ReadOnly = true;
            dtv.Columns.Add(colunit);
            DataGridViewTextBoxColumn colquantity = new DataGridViewTextBoxColumn();
            colquantity.Name = "Qty";
            colquantity.DataPropertyName = "Qty";
            colquantity.Width = 80;
            colquantity.Visible = true;
            colquantity.ReadOnly = true;
            dtv.Columns.Add(colquantity);
            DataGridViewTextBoxColumn colrate = new DataGridViewTextBoxColumn();
            colrate.Name = "Rate";
            colrate.DataPropertyName = "Rate";
            colrate.Width = 80;
            colrate.Visible = true;
            colrate.ReadOnly = true;
            dtv.Columns.Add(colrate);

        }
        private void frmGRNSearchForReturn_Load(object sender, EventArgs e)
        {
            cboStore.DisplayMember = "WhName";
            cboStore.ValueMember = "Whid";
            cboStore.DataSource = new BindingSource(invSr.GetWhTypeforSCM("0062", "1"), null);
            FormatData(dgvProductList);
            FormatDataGridViewForMrr(dgvMrrDetails);
            dgvProductList.Visible = false;
        }
        private void PopulateDataToGridForMrr(DataGridView dtv, string itemid,string storeid, string startdate, string enddate)
        {
            dtv.DefaultCellStyle.BackColor = Color.Aqua;
            short index = 0;

            dgvMrrDetails.Rows.Clear();
            List<MaterialReceive> list = new List<MaterialReceive>();
            list.Clear();
            list.AddRange(invSr.GetMrrTrackDrugwise(itemid, storeid, startdate, enddate).ToList());
            foreach (MaterialReceive data in list)
            {
                string[] row = new string[] { data.MrrDate.ToString("dd/MM/yyyy"),
                                              data.ID,
                                              data.ItemOrder.ItemMaster.ID,
                                              data.ItemOrder.ItemMaster.Name,
                                              data.ItemOrder.ItemMaster.Units.Name,
                                              data.MrrQuantity.ToString(),
                                              data.ItemOrder.Rate.ToString(),
                                              
                                              };
                AddRowsToCollection(dgvMrrDetails, row, index);
                index++;

            }
        }
        private void AddRowsToCollection(DataGridView dtv, string[] row, short index)
        {
            dtv.Rows.Insert(index, row);
        }
        private void dgvProductList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                
                DataGridViewRow row = this.dgvProductList.Rows[e.RowIndex];
                txtItemID.Text = row.Cells["ID"].Value.ToString();
                txtItemName.Text = row.Cells["Name"].Value.ToString();
                dgvProductList.Visible = false;
                txtItemID.Focus();
            }
        }
        private void setvaluesFromList(DataGridView dtv, object sender)
        {
          
                if (dtv.Rows.Count > 0)
                {
                    int currentRow = dtv.CurrentRow.Index;
                    currentRow--;

                    txtItemID.Text = dtv["ID", currentRow + 1].Value.ToString();
                    txtItemName.Text = dtv["NAME", currentRow + 1].Value.ToString();
                    dtv.Visible = false;
                    txtItemID.Focus();
                }
                else
                {
                    dtv.Visible = false;
                    txtItemID.Focus();
                }
          
        }

        private void dgvProductList_KeyPress(object sender, KeyPressEventArgs e)
        {
            setvaluesFromList(dgvProductList, sender);
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            PopulateDataToGridForMrr(dgvMrrDetails, txtItemID.Text, cboStore.SelectedValue.ToString(), dtFromDate.Text, dtToDate.Text);
        }
        private List<MaterialReceive> GetSelectedItem()
        {
            List<MaterialReceive> items = new List<MaterialReceive>();

            
            MaterialReceive itm = new MaterialReceive();
            itm.ID = dgvMrrDetails.CurrentRow.Cells[1].Value.ToString();

            items.Add(itm);
            //}
            return items;
        }
        private void dgvMrrDetails_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (onAddAllButtonClicked != null)
                onAddAllButtonClicked(GetSelectedItem(), sender, e);

            this.Dispose();
        }

        private void txtItemID_TextChanged(object sender, EventArgs e)
        {
            txtItemName.Text = string.Empty;
        }

        private void pnlMain_Click(object sender, EventArgs e)
        {
            dgvProductList.Visible = false;
        }
    }
}
