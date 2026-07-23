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
    public partial class frmTrackingPrPoMr : AH.Shared.UI.frmSmartFormStandard
    {
        INVMSSR.INVMSWSClient invSr = new INVMSSR.INVMSWSClient();
       
        public frmTrackingPrPoMr()
        {
            InitializeComponent();
        }
        private void FormatData(DataGridView dtv)
        {
            dtv.Height = 250;
            dtv.Width = 300;

            dtv.AutoGenerateColumns = false;
            dtv.EditMode = DataGridViewEditMode.EditProgrammatically;

            dtv.Location = new Point(dgvReqDetails.Location.X, dgvReqDetails.Location.Y);

            DataGridViewTextBoxColumn ID = new DataGridViewTextBoxColumn();
            ID.Name = "ID";
            ID.DataPropertyName = "ID";
            ID.Width = 0;
            ID.Visible = false;
            dtv.Columns.Add(ID);

            DataGridViewTextBoxColumn Name = new DataGridViewTextBoxColumn();
            Name.Name = "Name";
            Name.DataPropertyName = "Name";
            Name.Width = 300;
            dtv.Columns.Add(Name);

        }
        private void frmTrackingPrPoMr_Load(object sender, EventArgs e)
        {
            dgvItemList.Visible = false;
            //cboStoreLocation.ValueMember = "Whid";
            //cboStoreLocation.DisplayMember = "WhName";
            //cboStoreLocation.DataSource = new BindingSource(invSr.GetWarehouse(), null);
            cboStoreLocation.DataSource = null;

            //cboStoreType.ValueMember = "strTypeID";
            //cboStoreType.DisplayMember = "TypeTitle";
            //cboStoreType.DataSource = new BindingSource(invSr.GetStoreTypeGMAM(), null);

            cboStoreType.ValueMember = "strTypeID";
            cboStoreType.DisplayMember = "TypeTitle";
            cboStoreType.DataSource = new BindingSource(invSr.GetStoreTypeInd("02"), null);


            //cboStoreLocation.ValueMember = "Whid";
            //cboStoreLocation.DisplayMember = "WhName";
            //cboStoreLocation.DataSource = new BindingSource(invSr.GetWhTypeforSCM("0062", "1"), null);

            FormatData(dgvItemList);
          
            FormatDataGridView(dgvReqDetails);
            FormatDataGridViewForPO(dgvPODetails);
            FormatDataGridViewForMrr(dgvMrrDetails);
        }
        private void FormatDataGridView(DataGridView dtv)
        {
            dtv.AutoGenerateColumns = false;

            DataGridViewTextBoxColumn coldate = new DataGridViewTextBoxColumn();
            coldate.Name = "PR Date";
            coldate.DataPropertyName = "PR Date";
            coldate.Width = 90;
            coldate.Visible = true;
            coldate.ReadOnly = true;
            dtv.Columns.Add(coldate);
            DataGridViewTextBoxColumn colprno = new DataGridViewTextBoxColumn();
            colprno.Name = "PR No";
            colprno.DataPropertyName = "PR No";
            colprno.Width = 150;
            colprno.Visible = true;
            colprno.ReadOnly = true;
            dtv.Columns.Add(colprno);
            DataGridViewTextBoxColumn itemid = new DataGridViewTextBoxColumn();
            itemid.Name = "ItemID";
            itemid.DataPropertyName = "ItemID";
            itemid.Width = 100;
            itemid.Visible = true;
            itemid.ReadOnly = true;
            dtv.Columns.Add(itemid);
            DataGridViewTextBoxColumn itemname = new DataGridViewTextBoxColumn();
            itemname.Name = "Item";
            itemname.DataPropertyName = "Item";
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
        }
        private void FormatDataGridViewForPO(DataGridView dtv)
        {
            dtv.AutoGenerateColumns = false;

            DataGridViewTextBoxColumn coldate = new DataGridViewTextBoxColumn();
            coldate.Name = "PO Date";
            coldate.DataPropertyName = "PO Date";
            coldate.Width = 90;
            coldate.Visible = true;
            coldate.ReadOnly = true;
            dtv.Columns.Add(coldate);
            DataGridViewTextBoxColumn colprno = new DataGridViewTextBoxColumn();
            colprno.Name = "PO No";
            colprno.DataPropertyName = "PO No";
            colprno.Width = 150;
            colprno.Visible = true;
            colprno.ReadOnly = true;
            dtv.Columns.Add(colprno);
            DataGridViewTextBoxColumn itemid = new DataGridViewTextBoxColumn();
            itemid.Name = "ItemID";
            itemid.DataPropertyName = "ItemID";
            itemid.Width = 100;
            itemid.Visible = true;
            itemid.ReadOnly = true;
            dtv.Columns.Add(itemid);
            DataGridViewTextBoxColumn itemname = new DataGridViewTextBoxColumn();
            itemname.Name = "Item";
            itemname.DataPropertyName = "Item";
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
            DataGridViewTextBoxColumn colsupplier = new DataGridViewTextBoxColumn();
            colsupplier.Name = "Supplier";
            colsupplier.DataPropertyName = "Supplier";
            colsupplier.Width = 180;
            colsupplier.Visible = true;
            colsupplier.ReadOnly = true;
            dtv.Columns.Add(colsupplier);
        }
        private void FormatDataGridViewForMrr(DataGridView dtv)
        {
            dtv.AutoGenerateColumns = false;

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
            itemid.Name = "ItemID";
            itemid.DataPropertyName = "ItemID";
            itemid.Width = 100;
            itemid.Visible = true;
            itemid.ReadOnly = true;
            dtv.Columns.Add(itemid);
            DataGridViewTextBoxColumn itemname = new DataGridViewTextBoxColumn();
            itemname.Name = "Item";
            itemname.DataPropertyName = "Item";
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
        private void PopulateDataToGridForReq(DataGridView dtv,string itemid,string strid,string startdate,string enddate)
        {
            //dtv.DefaultCellStyle.BackColor = Color.Bisque;
            short index = 0;
            dgvReqDetails.Rows.Clear();
            List<PurchaseRequisition> list = new List<PurchaseRequisition>();
            list.Clear();
            list.AddRange(invSr.GetRequisitionTrack(itemid,strid, startdate, enddate).ToList());
            foreach(PurchaseRequisition data in list)
            {
                string[] row = new string[] { data.RequisitionDate.ToString("dd/MM/yyyy"),
                                              data.ID,
                                              data.ItemMaster.ID,
                                              data.ItemMaster.Name,
                                              data.ItemMaster.Units.Name,
                                              data.RequisitionQty.ToString()
                                              };
                AddRowsToCollection(dgvReqDetails, row, index);
                index++;

            }
        }
        private void PopulateDataToGridForPO(DataGridView dtv,string itemid, string strid, string startdate, string enddate)
        {
            dtv.DefaultCellStyle.BackColor = Color.Bisque;
            short index = 0;

            dgvPODetails.Rows.Clear();
            List<PurchaseOrder> list = new List<PurchaseOrder>();
            list.Clear();
            list.AddRange(invSr.GetPOTracking(itemid,strid, startdate, enddate).ToList());
            foreach (PurchaseOrder data in list)
            {
                string[] row = new string[] { data.PODate.ToString("dd/MM/yyyy"),
                                              data.ID,
                                              data.ItemOrder.ItemMaster.ID,
                                              data.ItemOrder.ItemMaster.Name,
                                              data.ItemOrder.ItemMaster.Units.Name,
                                              data.ItemOrder.POQty.ToString(),
                                              data.ItemOrder.Rate.ToString(),
                                              data.Supplier.Name
                                              };
                AddRowsToCollection(dgvPODetails, row, index);
                index++;

            }
        }
        private void PopulateDataToGridForPOByPrNo(DataGridView dtv, string itemid,string prid)
        {
            dtv.DefaultCellStyle.BackColor = Color.Bisque;
            short index = 0;

            dgvPODetails.Rows.Clear();
            List<PurchaseOrder> list = new List<PurchaseOrder>();
            list.Clear();
            list.AddRange(invSr.GetPOTrackingByPrId(itemid,prid).ToList());
            foreach (PurchaseOrder data in list)
            {
                string[] row = new string[] { data.PODate.ToString("dd/MM/yyyy"),
                                              data.ID,
                                              data.ItemOrder.ItemMaster.ID,
                                              data.ItemOrder.ItemMaster.Name,
                                              data.ItemOrder.ItemMaster.Units.Name,
                                              data.ItemOrder.POQty.ToString(),
                                              data.ItemOrder.Rate.ToString(),
                                              data.Supplier.Name
                                              };
                AddRowsToCollection(dgvPODetails, row, index);
                index++;

            }
        }
        private void PopulateDataToGridForMrr(DataGridView dtv, string itemid,string strid, string startdate, string enddate)
        {
            dtv.DefaultCellStyle.BackColor = Color.Aqua;
            short index = 0;

            dgvMrrDetails.Rows.Clear();
            List<MaterialReceive> list = new List<MaterialReceive>();
            list.Clear();
            list.AddRange(invSr.GetMrrTracking(itemid,strid, startdate, enddate).ToList());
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
        private void PopulateDataToGridForMrrByPOID(DataGridView dtv,string itemid, string poid)
        {
            dtv.DefaultCellStyle.BackColor = Color.Aqua;
            short index = 0;

            dgvMrrDetails.Rows.Clear();
            List<MaterialReceive> list = new List<MaterialReceive>();
            list.Clear();
            list.AddRange(invSr.GetMrrTrackingByPONo(itemid,poid).ToList());
            foreach (MaterialReceive data in list)
            {
                string[] row = new string[] { data.MrrDate.ToString("dd/MM/yyyy"),
                                              data.ID,
                                              data.ItemOrder.ItemMaster.ID,
                                              data.ItemOrder.ItemMaster.Name,
                                              data.ItemOrder.ItemMaster.Units.Name,
                                              data.MrrQuantity.ToString(),
                                              data.ItemOrder.Rate.ToString()
                                              
                                              };
                AddRowsToCollection(dgvMrrDetails, row, index);
                index++;

            }
        }
        private void AddRowsToCollection(DataGridView dtv, string[] row, short index)
        {
            dtv.Rows.Insert(index, row);
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            PopulateDataToGridForReq(dgvReqDetails, txtItemID.Text,cboStoreLocation.SelectedValue.ToString(), dtFromDate.Text, dtToDate.Text);
            PopulateDataToGridForPO(dgvPODetails, txtItemID.Text, cboStoreLocation.SelectedValue.ToString(), dtFromDate.Text, dtToDate.Text);
            PopulateDataToGridForMrr(dgvMrrDetails, txtItemID.Text, cboStoreLocation.SelectedValue.ToString(), dtFromDate.Text, dtToDate.Text);
        }

        private void dgvReqDetails_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
            PopulateDataToGridForPOByPrNo(dgvPODetails,dgvReqDetails.CurrentRow.Cells[2].Value.ToString(), dgvReqDetails.CurrentRow.Cells[1].Value.ToString());
            PopulateDataToGridForMrrByPOID(dgvMrrDetails, dgvReqDetails.CurrentRow.Cells[2].Value.ToString(), dgvReqDetails.CurrentRow.Cells[1].Value.ToString());
        }

        private void dgvPODetails_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            PopulateDataToGridForMrrByPOID(dgvMrrDetails, dgvReqDetails.CurrentRow.Cells[2].Value.ToString(), dgvPODetails.CurrentRow.Cells[1].Value.ToString());
        }
        private void populateDataToList(DataGridView dtv, string itemname, string strtypeid)
        {

            dgvItemList.Visible = true;

            List<ItemMaster> list = new List<ItemMaster>();

            list.AddRange(invSr.GetItemsByName(itemname, strtypeid).ToList());
            if (list.Count > 0)
            {
                dgvItemList.DataSource = list.Select(data => new { ID = data.ID, Name = data.Name }).ToList();
                this.dgvItemList.Focus();
            }
            else
            {
                dgvItemList.Visible = false;
                MessageBox.Show("There is no item in this store");
                return;
            }
        }
        private void txtItemID_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                int number2;

                if (e.KeyCode == Keys.Enter)
                {
                    if (int.TryParse(txtItemID.Text, out number2))
                    {
                        //gbDateRange.Select();
                    }
                    else
                    {
                        populateDataToList(dgvItemList, txtItemID.Text, cboStoreType.SelectedValue.ToString());
                        dgvItemList.Focus();
                    }

                }
            }
            if (e.KeyCode == Keys.Down)
            {
                if (txtItemID.Text.Length == 0)
                {
                    MessageBox.Show("Please put a valid name", Utility.MessageCaptionMsg, MessageBoxButtons.OK);
                    txtItemID.Select();
                    return;

                }
                populateDataToList(dgvItemList, txtItemID.Text, cboStoreType.SelectedValue.ToString());
                dgvItemList.Focus();
            }
        }

        private void pnlMain_MouseClick(object sender, MouseEventArgs e)
        {
            dgvItemList.Visible = false;
        }

        private void txtItemID_TextChanged(object sender, EventArgs e)
        {
            txtItemName.Text = string.Empty;
        }

        private void dgvItemList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = this.dgvItemList.Rows[e.RowIndex];
                txtItemID.Text = row.Cells["ID"].Value.ToString();
                txtItemName.Text = row.Cells["Name"].Value.ToString();
                dgvItemList.Visible = false;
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

        private void dgvItemList_KeyPress(object sender, KeyPressEventArgs e)
        {
            setvaluesFromList(dgvItemList, sender);
        }

        private void cboStoreType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboStoreType.SelectedValue != null)
            {
                cboStoreLocation.ValueMember = "Whid";
                cboStoreLocation.DisplayMember = "WhName";
                cboStoreLocation.DataSource = invSr.GetLoadStoreByType(cboStoreType.SelectedValue.ToString()).ToList();
            }
        }
    }
}
