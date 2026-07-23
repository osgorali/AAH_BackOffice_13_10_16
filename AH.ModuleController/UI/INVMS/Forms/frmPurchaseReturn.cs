using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Linq;
using System.Globalization;
using System.Windows.Forms;
using AH.DUtility;
using AH.ModuleController.INVMSSR;
using AH.ModuleController.UI.InvMS.Reports.Viewer;

namespace AH.ModuleController.UI.INVMS.Forms
{
    public partial class frmPurchaseReturn : AH.Shared.UI.frmSmartFormStandard
    {
        INVMSSR.INVMSWSClient invSr = new INVMSSR.INVMSWSClient();
        List<MaterialReceive> list;
        public frmPurchaseReturn()
        {
            InitializeComponent();
        }

        private void FormatGridProd(DataGridView dtv)
        {
            dtv.AutoGenerateColumns = false;
            dtv.AllowUserToAddRows = false;
            //dtv.Location = new Point(txtItemID.Location.X, txtItemID.Location.Y);

            DataGridViewTextBoxColumn itemid = new DataGridViewTextBoxColumn();
            itemid.Name = "ItemID";
            itemid.DataPropertyName = "ItemID";
            itemid.Width = 70;
            itemid.Visible = true;
            itemid.ReadOnly = true;
            dtv.Columns.Add(itemid);

            DataGridViewTextBoxColumn itemname = new DataGridViewTextBoxColumn();
            itemname.Name = "ItemName";
            itemname.DataPropertyName = "ItemName";
            itemname.Width = 230;
            itemname.Visible = true;
            itemname.ReadOnly = true;
            dtv.Columns.Add(itemname);

            DataGridViewTextBoxColumn typeid = new DataGridViewTextBoxColumn();
            typeid.Name = "TypeID";
            typeid.DataPropertyName = "TypeID";
            typeid.Width = 0;
            typeid.Visible = false;
            dtv.Columns.Add(typeid);

            DataGridViewTextBoxColumn unitid = new DataGridViewTextBoxColumn();
            unitid.Name = "UnitID";
            unitid.DataPropertyName = "UnitID";
            unitid.Width = 0;
            unitid.Visible = false;
            dtv.Columns.Add(unitid);

            DataGridViewTextBoxColumn groupid = new DataGridViewTextBoxColumn();
            groupid.Name = "GroupID";
            groupid.DataPropertyName = "GroupID";
            groupid.Width = 0;
            groupid.Visible = false;
            dtv.Columns.Add(groupid);

            DataGridViewTextBoxColumn compid = new DataGridViewTextBoxColumn();
            compid.Name = "CompanyID";
            compid.DataPropertyName = "CompanyID";
            compid.Width = 0;
            compid.Visible = false;
            dtv.Columns.Add(compid);
            
            DataGridViewTextBoxColumn groupname = new DataGridViewTextBoxColumn();
            groupname.Name = "Group Name";
            groupname.DataPropertyName = "Group";
            groupname.Width = 150;
            groupname.Visible = true;
            groupname.ReadOnly = true;
            dtv.Columns.Add(groupname);

            DataGridViewTextBoxColumn cunitname = new DataGridViewTextBoxColumn();
            cunitname.Name = "Unit";
            cunitname.DataPropertyName = "Unit";
            cunitname.Width = 50;
            cunitname.Visible = true;
            cunitname.ReadOnly = true;
            dtv.Columns.Add(cunitname);

            DataGridViewTextBoxColumn colbrandid = new DataGridViewTextBoxColumn();
            colbrandid.Name = "BrandID";
            colbrandid.DataPropertyName = "BrandID";
            colbrandid.Width = 0;
            colbrandid.Visible = false;
            colbrandid.ReadOnly = true;
            dtv.Columns.Add(colbrandid);

            DataGridViewTextBoxColumn colmodelid = new DataGridViewTextBoxColumn();
            colmodelid.Name = "ModelID";
            colmodelid.DataPropertyName = "ModelID";
            colmodelid.Width = 0;
            colmodelid.Visible = false;
            colmodelid.ReadOnly = true;
            dtv.Columns.Add(colmodelid);

            DataGridViewTextBoxColumn colstoretype = new DataGridViewTextBoxColumn();
            colstoretype.Name = "StoreType";
            colstoretype.DataPropertyName = "StoreType";
            colstoretype.Width = 0;
            colstoretype.Visible = false;
            colstoretype.ReadOnly = true;
            dtv.Columns.Add(colstoretype);

            DataGridViewTextBoxColumn colmajorgroup = new DataGridViewTextBoxColumn();
            colmajorgroup.Name = "MajorGroup";
            colmajorgroup.DataPropertyName = "MajorGroup";
            colmajorgroup.Width = 0;
            colmajorgroup.Visible = false;
            colmajorgroup.ReadOnly = true;
            dtv.Columns.Add(colmajorgroup);
    

            DataGridViewTextBoxColumn colUrate = new DataGridViewTextBoxColumn();
            colUrate.Name = "Rate";
            colUrate.DataPropertyName = "Rate";
            colUrate.Width = 0;
            colUrate.Visible = false;
            dtv.Columns.Add(colUrate);

            DataGridViewTextBoxColumn colvat = new DataGridViewTextBoxColumn();
            colvat.Name = "Vat";
            colvat.DataPropertyName = "Vat";
            colvat.Width = 0;
            colvat.Visible = false;
            dtv.Columns.Add(colvat);

            DataGridViewTextBoxColumn colDiscount = new DataGridViewTextBoxColumn();
            colDiscount.Name = "Discount";
            colDiscount.DataPropertyName = "Discount";
            colDiscount.Width = 0;
            colDiscount.Visible = false;
            dtv.Columns.Add(colDiscount);

            DataGridViewTextBoxColumn ReturnQty = new DataGridViewTextBoxColumn();
            ReturnQty.Name = "ReturnQty";
            ReturnQty.DataPropertyName = "ReturnQty";
            ReturnQty.Width = 70;
            ReturnQty.Visible = true;
            ReturnQty.ReadOnly = false;
            dtv.Columns.Add(ReturnQty);

            DataGridViewTextBoxColumn POQuantity = new DataGridViewTextBoxColumn();
            POQuantity.Name = "POQuantity";
            POQuantity.DataPropertyName = "POQuantity";
            POQuantity.Width = 0;
            POQuantity.Visible = false;
            POQuantity.ReadOnly = true;
            dtv.Columns.Add(POQuantity);

            DataGridViewTextBoxColumn colMrrQty = new DataGridViewTextBoxColumn();
            colMrrQty.Name = "MrrQty";
            colMrrQty.DataPropertyName = "MrrQty";
            colMrrQty.Width = 70;
            colMrrQty.Visible = true;
            colMrrQty.ReadOnly = true;
            dtv.Columns.Add(colMrrQty);

            DataGridViewTextBoxColumn ExpDate = new DataGridViewTextBoxColumn();
            ExpDate.Name = "ExpireDate";
            ExpDate.DataPropertyName = "ExpireDate";
            ExpDate.Width = 80;
            ExpDate.Visible = true;
            ExpDate.ReadOnly = true;
            dtv.Columns.Add(ExpDate);

            DataGridViewTextBoxColumn colBatchID = new DataGridViewTextBoxColumn();
            colBatchID.Name = "Batch";
            colBatchID.DataPropertyName = "Batch";
            colBatchID.Width = 0;
            colBatchID.Visible = false;
            colBatchID.ReadOnly = true;
            dtv.Columns.Add(colBatchID);

            DataGridViewTextBoxColumn CompareQty = new DataGridViewTextBoxColumn();
            CompareQty.Name = "StockQty";
            CompareQty.DataPropertyName = "StockQty";
            CompareQty.Width = 70;
            CompareQty.Visible = true;
            CompareQty.ReadOnly = true;
            dtv.Columns.Add(CompareQty);

            DataGridViewTextBoxColumn colpharmacyid = new DataGridViewTextBoxColumn();
            colpharmacyid.Name = "PharmacyID";
            colpharmacyid.DataPropertyName = "PharmacyID";
            colpharmacyid.Width = 0;
            colpharmacyid.Visible = false;
            colpharmacyid.ReadOnly = true;
            dtv.Columns.Add(colpharmacyid);

            DataGridViewTextBoxColumn colpharmacy = new DataGridViewTextBoxColumn();
            colpharmacy.Name = "Pharmacy";
            colpharmacy.DataPropertyName = "Pharmacy";
            colpharmacy.Width = 0;
            colpharmacy.Visible = false;
            colpharmacy.ReadOnly = true;
            dtv.Columns.Add(colpharmacy);

            DataGridViewTextBoxColumn colmrrid = new DataGridViewTextBoxColumn();
            colmrrid.Name = "GRNNO";
            colmrrid.DataPropertyName = "GRNNO";
            colmrrid.Width = 0;
            colmrrid.Visible = false;
            colmrrid.ReadOnly = true;
            dtv.Columns.Add(colmrrid);

            DataGridViewLinkColumn Deletelink = new DataGridViewLinkColumn();
            Deletelink.UseColumnTextForLinkValue = true;
            Deletelink.HeaderText = "Delete";
            Deletelink.DataPropertyName = "lnkColumn";
            Deletelink.Width = 55;
            //Deletelink.LinkBehavior = LinkBehavior.SystemDefault;
            Deletelink.Text = "Delete";
            dtv.Columns.Add(Deletelink);

            DataGridViewCheckBoxColumn checkBoxColumn = new DataGridViewCheckBoxColumn();
            checkBoxColumn.HeaderText = "";
            checkBoxColumn.Width = 30;
            checkBoxColumn.Visible = true;
            checkBoxColumn.Name = "checkBoxColumn";
            dtv.Columns.Insert(25, checkBoxColumn);
        }
        private void populateDataToGrid(DataGridView dtv, string mrid)
        {
            short index = 0;
            dtv.DefaultCellStyle.BackColor = Color.Bisque;
            dgvMrrDetails.Rows.Clear();
            dgvMrrDetails.Visible = true;
            list = new List<MaterialReceive>();
            list.Clear();
            list.AddRange(invSr.GetMrrDetailsForPurchaseReturn(mrid).ToList());

            foreach (MaterialReceive data in list)
            {
                string[] row = new string[] { data.ItemOrder.ItemMaster.ID,
                                              data.ItemOrder.ItemMaster.Name,
                                              data.ItemOrder.ItemMaster.PacketType.ID,
                                              data.ItemOrder.ItemMaster.Units.ID,
                                              data.ItemOrder.ItemMaster.GroupDetails.ID,
                                              data.ItemOrder.ItemMaster.Company.ID,
                                              data.ItemOrder.ItemMaster.GroupDetails.Name,
                                              data.ItemOrder.ItemMaster.Units.Name,
                                              data.ItemOrder.ItemMaster.BrandSetup.ID,
                                              data.ItemOrder.ItemMaster.ModelSetup.ID,
                                              data.ItemOrder.ItemMaster.StoreType.strTypeID,
                                              data.ItemOrder.ItemMaster.Majorgroup.MajorgrpID,
                                              data.ItemOrder.Rate.ToString(),
                                              data.ItemOrder.VAT.ToString(),
                                              data.ItemOrder.Discount.ToString(),
                                              data.ReturnQty.ToString(),
                                              data.ItemOrder.POQty.ToString(),
                                              data.ReturnQty.ToString(),
                                              data.ExpDate.ToString("dd/MM/yyyy"),
                                              data.BatchID,
                                              data.StockQty.ToString(),
                                              data.Warehouse.TypeID,
                                              data.Warehouse.TypeName,
                                              data.ID
                };
                AddRowsToCollection(dgvMrrDetails, row, index);
                index++;
            }
            dgvMrrDetails.Columns[24].Visible = false;
        }
        private void AddRowsToCollection(DataGridView dtv, string[] row, short index)
        {
            dtv.Rows.Insert(index, row);
        }
        private void frmPurchaseReturn_Load(object sender, EventArgs e)
        {
            FormatGridProd(dgvMrrDetails);
            FormatGridProd(dgvPurchaseReturn);              
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadListData();
            populateDataToGrid(dgvMrrDetails, txtMrrID.Text);
            dgvMrrDetails.Columns[24].Visible = false;
            btnSave.Enabled = true;
        }
        private void SearchListView(IEnumerable<MaterialReceive> oResults, string searchString = "")
        {
            short index = 0;
            IEnumerable<MaterialReceive> query;
            if (oResults != null)
            {
                if (!(searchString.Length > 0))
                {
                    query = oResults;
                }
                else
                {
                    query = (from oRes in oResults
                             where oRes.ItemOrder.ItemMaster.Name.StartsWith(searchString, StringComparison.OrdinalIgnoreCase)
                             select oRes);
                }

                dgvMrrDetails.Rows.Clear();
                foreach (MaterialReceive data in query)
                {
                    string[] row = new string[] { data.ItemOrder.ItemMaster.ID,
                                              data.ItemOrder.ItemMaster.Name,
                                              data.ItemOrder.ItemMaster.PacketType.ID,
                                              data.ItemOrder.ItemMaster.Units.ID,
                                              data.ItemOrder.ItemMaster.GroupDetails.ID,
                                              data.ItemOrder.ItemMaster.Company.ID,
                                              data.ItemOrder.ItemMaster.GroupDetails.Name,
                                              data.ItemOrder.ItemMaster.Units.Name,
                                              data.ItemOrder.ItemMaster.BrandSetup.ID,
                                              data.ItemOrder.ItemMaster.ModelSetup.ID,
                                              data.ItemOrder.ItemMaster.StoreType.strTypeID,
                                              data.ItemOrder.ItemMaster.Majorgroup.MajorgrpID,
                                              data.ItemOrder.Rate.ToString(),
                                              data.ItemOrder.VAT.ToString(),
                                              data.ItemOrder.Discount.ToString(),
                                              data.ReturnQty.ToString(),
                                              data.ItemOrder.POQty.ToString(),
                                              data.ReturnQty.ToString(),
                                              data.ExpDate.ToString("dd/MM/yyyy"),
                                              data.BatchID,
                                              data.StockQty.ToString(),
                                              data.Warehouse.TypeID,
                                              data.Warehouse.TypeName,
                                              data.ID
                     };
                    AddRowsToCollection(dgvMrrDetails, row, index);
                    index++;
                }
                dgvMrrDetails.AllowUserToAddRows = false;
            }

        }
        private void LoadListData()
        {
            txtPOID.DataBindings.Clear();
            txtStoreID.DataBindings.Clear();
            txtStoreName.DataBindings.Clear();
            txtSupplierID.DataBindings.Clear();
            txtSupplierName.DataBindings.Clear();
            txtStoreID.DataBindings.Add("Text", invSr.GetMrrDetailsForPurchaseReturn(txtMrrID.Text).ToList(), "Warehouse.TypeID");
            txtStoreName.DataBindings.Add("Text", invSr.GetMrrDetailsForPurchaseReturn(txtMrrID.Text).ToList(), "Warehouse.TypeName");
            txtSupplierID.DataBindings.Add("Text", invSr.GetMrrDetailsForPurchaseReturn(txtMrrID.Text).ToList(), "Supplier.ID");
            txtSupplierName.DataBindings.Add("Text", invSr.GetMrrDetailsForPurchaseReturn(txtMrrID.Text).ToList(), "Supplier.Name");
            txtPOID.DataBindings.Add("Text", invSr.GetMrrDetailsForPurchaseReturn(txtMrrID.Text).ToList(), "PurchaseOrder.ID");
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            dgvPurchaseReturn.DefaultCellStyle.BackColor = Color.Aqua;
            dgvPurchaseReturn.Rows.Clear();


            foreach (DataGridViewRow row in dgvMrrDetails.Rows)
            {
                if (dgvMrrDetails.CurrentRow.Cells[0].Value != null)
                {
                    //int vrfy = phrSr.VarifyDrugForReturn(dgvMrrDetails.CurrentRow.Cells[0].Value.ToString());
                    bool isSelected = Convert.ToBoolean(row.Cells["checkBoxColumn"].Value);
                    if (isSelected)
                    {
                        for (int k = 0; k < dgvMrrDetails.Rows.Count ; k++)
                        {
                            if (Convert.ToBoolean(dgvMrrDetails.Rows[k].Cells["checkBoxColumn"].Value) == true)
                            {
                               
                                if (float.Parse(dgvMrrDetails.Rows[k].Cells["ReturnQty"].Value.ToString()) > float.Parse(dgvMrrDetails.Rows[k].Cells["MrrQty"].Value.ToString()))
                                {
                                    MessageBox.Show("Return Qty can not exceed more than RemQty");
                                    return;
                                }
                                if (float.Parse(dgvMrrDetails.Rows[k].Cells["ReturnQty"].Value.ToString()) == 0)
                                {
                                    MessageBox.Show("Return Qty can not be or equal 0");
                                    return;
                                }
                                if (float.Parse(dgvMrrDetails.Rows[k].Cells["ReturnQty"].Value.ToString()) > float.Parse(dgvMrrDetails.Rows[k].Cells["StockQty"].Value.ToString()))
                                {
                                    MessageBox.Show("Return Qty can not exceed more than StockQty");
                                    return;
                                }
                            }
                        }
                        dgvPurchaseReturn.Rows.Add(row.Cells[0].Value.ToString(),
                                                row.Cells[1].Value.ToString(),
                                                row.Cells[2].Value.ToString(),
                                                row.Cells[3].Value.ToString(),
                                                row.Cells[4].Value.ToString(),
                                                row.Cells[5].Value.ToString(),
                                                row.Cells[6].Value.ToString(),
                                                row.Cells[7].Value.ToString(),
                                                row.Cells[8].Value.ToString(),
                                                row.Cells[9].Value.ToString(),
                                                row.Cells[10].Value.ToString(),
                                                row.Cells[11].Value.ToString(),
                                                row.Cells[12].Value.ToString(),
                                                row.Cells[13].Value.ToString(),
                                                row.Cells[14].Value.ToString(),
                                                row.Cells[15].Value.ToString(),
                                                row.Cells[16].Value.ToString(),
                                                row.Cells[17].Value.ToString(),
                                                row.Cells[18].Value.ToString(),
                                                row.Cells[19].Value.ToString(),
                                                row.Cells[20].Value.ToString(),
                                                row.Cells[21].Value.ToString(),
                                                row.Cells[22].Value.ToString(),
                                                row.Cells[23].Value.ToString(),
                                                row.Cells[24].Value.ToString()
                                            );
                        dgvPurchaseReturn.Columns["checkBoxColumn"].Visible = false;
                        //dgvPurchaseReturn.Columns[12].Visible = false;
                        //dgvPurchaseReturn.Columns[13].Visible = false;
                        this.dgvPurchaseReturn.Focus();
                    }
                }
            }
           
        }
        private void PrintReport(string retid)
        {
            frmReportViewer ofrmreportviewer = new frmReportViewer();
            ofrmreportviewer.selector = ViewerSelector.PurchaseRet;
            ofrmreportviewer.RETID = retid;
            ofrmreportviewer.ReportTitle = "Purchase Return";
            ofrmreportviewer.ViewReport();
        }
        private void btnSave_Click(object sender, EventArgs e)
        {

            List<string> vf = new List<string>() { };
            Control control = Utility.ReqFieldValidator(this, vf);
            if (control != null)
            {
                MessageBox.Show(Utility.getFMS(control.Name) + Utility.Req, Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                control.Focus();
                return;
            }
            if (dgvPurchaseReturn.Rows.Count == 0)
            {
                MessageBox.Show("Please Select Item ");
                return;
            }
         
            try
            {

                PurchaseReturn mstr = this.populatePurchaseReturn();
                string i = invSr.SavePurchaseReturn(mstr);

                if (i == "0")
                {
                    MessageBox.Show(Utility.InsertMsg, Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show(Utility.InsertMsg, Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtReturnID.Text = i;
                    PrintReport(i);
                    btnSave.Enabled = false;
                    dgvMrrDetails.Rows.Clear();
                    dgvPurchaseReturn.Rows.Clear();
                    txtMrrID.Text = string.Empty;
                    txtReturnID.Text = string.Empty;
                    txtStoreID.Text = string.Empty;
                    txtStoreName.Text = string.Empty;
                    txtSupplierID.Text = string.Empty;
                    txtSupplierName.Text = string.Empty;
                    txtRemarks.Text = string.Empty;
                }
            }
            
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private PurchaseReturn populatePurchaseReturn()
        {
            PurchaseReturn oret = new PurchaseReturn();
                      
            oret.ReturnDate = DateTime.Parse(txtReturnDate.Text);
            oret.ReturnType = txtReturnTypeID.Text;
            oret.ReturnCause = txtRetCauseID.Text;
            oret.Remarks = txtRemarks.Text;

            Warehouse ophr = new Warehouse();
            ophr.TypeID = txtStoreID.Text;
            oret.Warehouse = ophr;

            PurchaseOrder po = new PurchaseOrder();
            po.ID = txtPOID.Text;
            oret.PurchaseOrder = po;

            MaterialReceive omaterialrec = new MaterialReceive();
            omaterialrec.ID = txtMrrID.Text;
            oret.MaterialReceive = omaterialrec;

            Supplier osupp = new Supplier();
            osupp.ID = txtSupplierID.Text;
            oret.Supplier = osupp;

            string IssueString = "";

            for (int i = 0; i < dgvPurchaseReturn.Rows.Count ; i++)
            {

                if (dgvPurchaseReturn.Rows[i].Cells[0].Value != null)

                    IssueString += dgvPurchaseReturn.Rows[i].Cells[0].Value + "," +            //ItemId
                                   dgvPurchaseReturn.Rows[i].Cells[2].Value + "," +            //TypeId
                                   dgvPurchaseReturn.Rows[i].Cells[3].Value + "," +            //UnitId
                                   dgvPurchaseReturn.Rows[i].Cells[4].Value + "," +            //GroupID
                                   dgvPurchaseReturn.Rows[i].Cells[5].Value + "," +            //CompanyID
                                   dgvPurchaseReturn.Rows[i].Cells[8].Value + "," +            //BrandID
                                   dgvPurchaseReturn.Rows[i].Cells[9].Value + "," +            //ModelID
                                   dgvPurchaseReturn.Rows[i].Cells[10].Value + "," +           //StoreType
                                   dgvPurchaseReturn.Rows[i].Cells[11].Value + "," +           //MajorGroup
                                   dgvPurchaseReturn.Rows[i].Cells[12].Value + "," +           //Rate
                                   dgvPurchaseReturn.Rows[i].Cells[13].Value + "," +           //Vat
                                   dgvPurchaseReturn.Rows[i].Cells[14].Value + "," +           //Discount
                                   dgvPurchaseReturn.Rows[i].Cells[15].Value + "," +           //RetQty
                                   dgvPurchaseReturn.Rows[i].Cells[16].Value + "," +           //POQty
                                   dgvPurchaseReturn.Rows[i].Cells[17].Value + "," +           //GRNQty
                                   dgvPurchaseReturn.Rows[i].Cells[18].Value + "," +           //ExpDate
                                   dgvPurchaseReturn.Rows[i].Cells[19].Value;                  //BatchID
                IssueString += ";";
                //v = v + 1;
            }
            oret.ReturnDetails = IssueString;

            EntryParameter ep = new EntryParameter();
            ep.CompanyID = Utility.CompanyID;
            ep.EntryBy = Utility.UserId;
            ep.LocationID = Utility.LocationID;
            ep.MachineID = Utility.MachineID;
            oret.EntryParameter = ep;


            return oret;
        }

        private void dgvPurchaseReturn_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            if (e.ColumnIndex == dgvPurchaseReturn.Columns["POQty"].Index)
            {
                dgvPurchaseReturn.Rows[e.RowIndex].ErrorText = "";
                int newInteger;
                // Don't try to validate the 'new row' until finished  
                // editing since there 
                // is not any point in validating its initial value. 
                if (dgvPurchaseReturn.Rows[e.RowIndex].IsNewRow) { return; }
                if (!int.TryParse(e.FormattedValue.ToString(),
                    out newInteger) || newInteger < 0)
                {
                    e.Cancel = true;
                    dgvPurchaseReturn.Rows[e.RowIndex].ErrorText = "the value must be a Positive integer";
                }
            }

        }

        private void treeviewPurchaseReturn_AfterSelect(object sender, TreeViewEventArgs e)
        {
            txtMrrID.Text = treeviewPurchaseReturn.SelectedNode.Text;
            LoadListData();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            dgvMrrDetails.Rows.Clear();
            dgvPurchaseReturn.Rows.Clear();
            txtMrrID.Text = string.Empty;
            txtReturnID.Text = string.Empty;
            txtStoreID.Text = string.Empty;
            txtStoreName.Text = string.Empty;
            txtSupplierID.Text = string.Empty;
            txtSupplierName.Text = string.Empty;
            txtRemarks.Text = string.Empty;
        }

        private void dgvPurchaseReturn_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 24)
            {
                int selRowIndex = e.RowIndex;
                if (selRowIndex < 0)
                {
                    dgvPurchaseReturn.Rows.Clear();
                }
                else
                {
                    dgvPurchaseReturn.Rows.RemoveAt(selRowIndex);
                }

            }
        }
        private void AddDataToReqList(List<MaterialReceive> tests, object sender, EventArgs e)
        {

            try
            {
                foreach (MaterialReceive ts in tests)
                {
                    txtMrrID.Text = ts.ID;
                }

               
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
        }
        private void btnGRNSearch_Click(object sender, EventArgs e)
        {
            frmGRNSearchForReturn opur = new frmGRNSearchForReturn();
            opur.onAddAllButtonClicked = new frmGRNSearchForReturn.AddAllClick(AddDataToReqList);
            opur.ShowDialog();
            LoadListData();
            populateDataToGrid(dgvMrrDetails, txtMrrID.Text);

        }

        private void btnDrugSearch_Click(object sender, EventArgs e)
        {
            SearchListView(list, txtItem.Text);
        }

        private void smartLabel8_Click(object sender, EventArgs e)
        {

        }

        private void txtItem_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                SendKeys.Send("{TAB}");
            }
        }

        private void txtItem_Leave(object sender, EventArgs e)
        {
            SearchListView(list, txtItem.Text);
        }
    }
}
