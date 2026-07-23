using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using AH.DUtility;
using AH.ModuleController.UNISR;
using AH.ModuleController.UI.UNI.Reports.Viewer;

namespace AH.ModuleController.UI.UNI.Forms
{
    public partial class frmDepartmentalConsumptionUNIF : AH.Shared.UI.frmSmartFormStandard
    {
        WUNIClient invSr = new WUNIClient();
        private string storeid;
        
        GroupBox dummy;
        public int chkInt = 0;
        public bool chked = false;

        public frmDepartmentalConsumptionUNIF()
        {
            InitializeComponent();
           
            dummy = new GroupBox();
            dummy.Visible = false;
            dummy.Enabled = false;
            this.Controls.Add(dummy);
            
        }     
        private void FormatData(DataGridView dtv)
        {
            dtv.AutoGenerateColumns = false;
            //dtv.Location = new Point(dgvDRDetails.Location.X, dgvDRDetails.Location.Y);
            //dtv.Location = new Point(txtItemID.Location.X, txtItemID.Location.Y);

            DataGridViewTextBoxColumn colSlno = new DataGridViewTextBoxColumn();
            colSlno.Name = "SNo";
            colSlno.DataPropertyName = "SNo";
            colSlno.Width = 50;
            colSlno.Visible = true;
            colSlno.ReadOnly = false;
            dtv.Columns.Add(colSlno);

            DataGridViewTextBoxColumn itemid = new DataGridViewTextBoxColumn();
            itemid.Name = "ItemID";
            itemid.DataPropertyName = "ItemID";
            itemid.Width = 0;
            itemid.Visible = false;
            dtv.Columns.Add(itemid);
            DataGridViewTextBoxColumn itemname = new DataGridViewTextBoxColumn();
            itemname.Name = "Item";
            itemname.DataPropertyName = "Item";
            itemname.Width = 450;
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
           

            DataGridViewTextBoxColumn brandid = new DataGridViewTextBoxColumn();
            brandid.Name = "BrandID";
            brandid.DataPropertyName = "BrandID";
            brandid.Width = 0;
            brandid.Visible = false;
            dtv.Columns.Add(brandid);
           
            DataGridViewTextBoxColumn modelid = new DataGridViewTextBoxColumn();
            modelid.Name = "ModelID";
            modelid.DataPropertyName = "ModelID";
            modelid.Width = 0;
            modelid.Visible = false;
            dtv.Columns.Add(modelid);

            DataGridViewTextBoxColumn storetype = new DataGridViewTextBoxColumn();
            storetype.Name = "StoreTypeID";
            storetype.DataPropertyName = "StoreTypeID";
            storetype.Width = 0;
            storetype.Visible = false;
            dtv.Columns.Add(storetype);

            DataGridViewTextBoxColumn majorgroup = new DataGridViewTextBoxColumn();
            majorgroup.Name = "MajorGroup";
            majorgroup.DataPropertyName = "MajorGroup";
            majorgroup.Width = 0;
            majorgroup.Visible = false;
            dtv.Columns.Add(majorgroup);

            DataGridViewTextBoxColumn groupname = new DataGridViewTextBoxColumn();
            groupname.Name = "Group";
            groupname.DataPropertyName = "Group";
            groupname.Width = 250;
            groupname.Visible = true;
            groupname.ReadOnly = true;
            dtv.Columns.Add(groupname);

            DataGridViewTextBoxColumn compname = new DataGridViewTextBoxColumn();
            compname.Name = "Company";
            compname.DataPropertyName = "Company";
            compname.Width = 150;
            compname.Visible = true;
            compname.ReadOnly = true;
            dtv.Columns.Add(compname);


            DataGridViewTextBoxColumn brandname = new DataGridViewTextBoxColumn();
            brandname.Name = "Brand";
            brandname.DataPropertyName = "Brand";
            brandname.Width = 0;
            brandname.Visible = false;
            brandname.ReadOnly = true;
            dtv.Columns.Add(brandname);

            DataGridViewTextBoxColumn modelname = new DataGridViewTextBoxColumn();
            modelname.Name = "Model";
            modelname.DataPropertyName = "Model";
            modelname.Width = 0;
            modelname.Visible = false;
            modelname.ReadOnly = true;
            dtv.Columns.Add(modelname);

            DataGridViewTextBoxColumn colStockQty = new DataGridViewTextBoxColumn();
            colStockQty.Name = "StockQty";
            colStockQty.DataPropertyName = "StockQty";
            colStockQty.Width = 70;
            colStockQty.ReadOnly = true;
            dtv.Columns.Add(colStockQty);
            dtv.Columns["StockQty"].DefaultCellStyle.ForeColor = Color.Red;
            dtv.Columns["StockQty"].DefaultCellStyle.Font = new Font("Garamond", 10, FontStyle.Bold);

            DataGridViewTextBoxColumn colbatchid = new DataGridViewTextBoxColumn();
            colbatchid.Name = "Batch";
            colbatchid.DataPropertyName = "Batch";
            colbatchid.Width = 80;
            colbatchid.ReadOnly = true;
            dtv.Columns.Add(colbatchid);

            DataGridViewTextBoxColumn colissueqty = new DataGridViewTextBoxColumn();
            colissueqty.Name = "IssueQty";
            colissueqty.DataPropertyName = "IssueQty";
            colissueqty.Width = 70;
            colissueqty.Visible = true;
            colissueqty.ReadOnly = false;
            dtv.Columns.Add(colissueqty);

            DataGridViewTextBoxColumn colUrate = new DataGridViewTextBoxColumn();
            colUrate.Name = "Rate";
            colUrate.DataPropertyName = "Rate";
            colUrate.Width = 0;
            colUrate.Visible = false;
            colUrate.ReadOnly = true;
            dtv.Columns.Add(colUrate);

            DataGridViewTextBoxColumn colamount = new DataGridViewTextBoxColumn();
            colamount.Name = "Amount";
            colamount.DataPropertyName = "Amount";
            colamount.Width = 0;
            colamount.Visible = false;
            colamount.ReadOnly = true;
            dtv.Columns.Add(colamount);

            DataGridViewTextBoxColumn colVat = new DataGridViewTextBoxColumn();
            colVat.Name = "VAT";
            colVat.DataPropertyName = "VAT";
            colVat.Width = 0;
            colVat.Visible = false;
            colVat.ReadOnly = true;
            dtv.Columns.Add(colVat);

            DataGridViewTextBoxColumn colDiscount = new DataGridViewTextBoxColumn();
            colDiscount.Name = "Disc";
            colDiscount.DataPropertyName = "Disc";
            colDiscount.Width = 0;
            colDiscount.Visible = false;
            colDiscount.ReadOnly = true;
            dtv.Columns.Add(colDiscount);

            DataGridViewTextBoxColumn colmrrid = new DataGridViewTextBoxColumn();
            colmrrid.Name = "MRRID";
            colmrrid.DataPropertyName = "MRRID";
            colmrrid.Width = 120;
            colmrrid.Visible = true;
            colmrrid.ReadOnly = true;
            dtv.Columns.Add(colmrrid);

            //DataGridViewTextBoxColumn colnetamount = new DataGridViewTextBoxColumn();
            //colnetamount.Name = "NetAmount";
            //colnetamount.DataPropertyName = "NetAmount";
            //colnetamount.Width = 70;
            //colnetamount.ReadOnly = true;
            //dtv.Columns.Add(colnetamount);

           

            //DataGridViewTextBoxColumn colmrrid = new DataGridViewTextBoxColumn();
            //colmrrid.Name = "GRNNO";
            //colmrrid.DataPropertyName = "GRNNO";
            //colmrrid.Width = 90;
            //colmrrid.ReadOnly = true;
            //dtv.Columns.Add(colmrrid);

            //DataGridViewTextBoxColumn colexpiredate = new DataGridViewTextBoxColumn();
            //colexpiredate.Name = "ExpireDate";
            //colexpiredate.DataPropertyName = "ExpireDate";
            //colexpiredate.Width = 80;
            //colexpiredate.ReadOnly = true;
            //dtv.Columns.Add(colexpiredate);

            DataGridViewLinkColumn Deletelink = new DataGridViewLinkColumn();
            Deletelink.UseColumnTextForLinkValue = true;
            Deletelink.HeaderText = "Delete";
            Deletelink.DataPropertyName = "lnkColumn";
            Deletelink.Width = 80;
            //Deletelink.LinkBehavior = LinkBehavior.SystemDefault;
            Deletelink.Text = "Delete";
            dtv.Columns.Add(Deletelink);

            //DataGridViewCheckBoxColumn checkBoxColumn = new DataGridViewCheckBoxColumn();
            //checkBoxColumn.HeaderText = "";
            //checkBoxColumn.Width = 30;
            //checkBoxColumn.Visible = true;
            //checkBoxColumn.Name = "checkBoxColumn";
            //dtv.Columns.Insert(28, checkBoxColumn);
            //dtv.Columns["IssueQty"].DefaultCellStyle.ForeColor = Color.DarkCyan;
        }
        private void FormatDataStock(DataGridView dtv)
        {
            dtv.Height = 300;
            dtv.Width = 1300;

            dtv.AutoGenerateColumns = false;
            dtv.Location = new Point(txtItemID.Location.X, txtItemID.Location.Y + txtItemID.Height);

            DataGridViewTextBoxColumn itemid = new DataGridViewTextBoxColumn();
            itemid.Name = "ItemID";
            itemid.DataPropertyName = "ItemID";
            itemid.Width = 80;
            itemid.Visible = true;
            dtv.Columns.Add(itemid);
            DataGridViewTextBoxColumn itemname = new DataGridViewTextBoxColumn();
            itemname.Name = "Item";
            itemname.DataPropertyName = "Item";
            itemname.Width = 310;
            itemname.Visible = true;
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
            DataGridViewTextBoxColumn brandid = new DataGridViewTextBoxColumn();
            brandid.Name = "BrandID";
            brandid.DataPropertyName = "BrandID";
            brandid.Width = 0;
            brandid.Visible = false;
            dtv.Columns.Add(brandid);
            DataGridViewTextBoxColumn modelid = new DataGridViewTextBoxColumn();
            modelid.Name = "ModelID";
            modelid.DataPropertyName = "ModelID";
            modelid.Width = 0;
            modelid.Visible = false;
            dtv.Columns.Add(modelid);
            DataGridViewTextBoxColumn storetype = new DataGridViewTextBoxColumn();
            storetype.Name = "StoreTypeID";
            storetype.DataPropertyName = "StoreTypeID";
            storetype.Width = 0;
            storetype.Visible = false;
            dtv.Columns.Add(storetype);
            DataGridViewTextBoxColumn majorgroup = new DataGridViewTextBoxColumn();
            majorgroup.Name = "MajorGroup";
            majorgroup.DataPropertyName = "MajorGroup";
            majorgroup.Width = 0;
            majorgroup.Visible = false;
            dtv.Columns.Add(majorgroup);
            DataGridViewTextBoxColumn groupname = new DataGridViewTextBoxColumn();
            groupname.Name = "Group";
            groupname.DataPropertyName = "Group";
            groupname.Width = 200;
            groupname.Visible = true;
            dtv.Columns.Add(groupname);
            DataGridViewTextBoxColumn compname = new DataGridViewTextBoxColumn();
            compname.Name = "Company";
            compname.DataPropertyName = "Company";
            compname.Width = 150;
            compname.Visible = true;
            dtv.Columns.Add(compname);
            DataGridViewTextBoxColumn brandname = new DataGridViewTextBoxColumn();
            brandname.Name = "Brand";
            brandname.DataPropertyName = "Brand";
            brandname.Width = 0;
            brandname.Visible = false;
            dtv.Columns.Add(brandname);       
            DataGridViewTextBoxColumn modelname = new DataGridViewTextBoxColumn();
            modelname.Name = "Model";
            modelname.DataPropertyName = "Model";
            modelname.Width = 0;
            modelname.Visible = false;
            dtv.Columns.Add(modelname);       
            DataGridViewTextBoxColumn colStockQty = new DataGridViewTextBoxColumn();
            colStockQty.Name = "StockQty";
            colStockQty.DataPropertyName = "StockQty";
            colStockQty.Width = 70;
            colStockQty.ReadOnly = true;
            dtv.Columns.Add(colStockQty);
            dtv.Columns["StockQty"].DefaultCellStyle.ForeColor = Color.Red;
            dtv.Columns["StockQty"].DefaultCellStyle.Font = new Font("Garamond", 10, FontStyle.Bold);
            DataGridViewTextBoxColumn colbatchid = new DataGridViewTextBoxColumn();
            colbatchid.Name = "Batch";
            colbatchid.DataPropertyName = "Batch";
            colbatchid.Width = 80;
            colbatchid.ReadOnly = true;
            dtv.Columns.Add(colbatchid);

            DataGridViewTextBoxColumn colUrate = new DataGridViewTextBoxColumn();
            colUrate.Name = "Rate";
            colUrate.DataPropertyName = "Rate";
            colUrate.Width = 0;
            colUrate.Visible = false;
            colUrate.ReadOnly = true;
            dtv.Columns.Add(colUrate);
         
            DataGridViewTextBoxColumn colVat = new DataGridViewTextBoxColumn();
            colVat.Name = "VAT";
            colVat.DataPropertyName = "VAT";
            colVat.Width = 0;
            colVat.ReadOnly = false;
            colVat.Visible = false;
            dtv.Columns.Add(colVat);

            DataGridViewTextBoxColumn colDiscount = new DataGridViewTextBoxColumn();
            colDiscount.Name = "Disc";
            colDiscount.DataPropertyName = "Disc";
            colDiscount.Width = 0;
            colDiscount.ReadOnly = false;
            colDiscount.Visible = false;
            dtv.Columns.Add(colDiscount);

            DataGridViewTextBoxColumn colMRRID = new DataGridViewTextBoxColumn();
            colMRRID.Name = "MRRID";
            colMRRID.DataPropertyName = "MRRID";
            colMRRID.Width = 100;
            colMRRID.ReadOnly = true;
            colMRRID.Visible = true;
            dtv.Columns.Add(colMRRID);

            DataGridViewTextBoxColumn colTRRID = new DataGridViewTextBoxColumn();
            colTRRID.Name = "TRRID";
            colTRRID.DataPropertyName = "TRRID";
            colTRRID.Width = 80;
            colTRRID.ReadOnly = true;
            colTRRID.Visible = true;
            dtv.Columns.Add(colTRRID);

            DataGridViewTextBoxColumn colTRRDate = new DataGridViewTextBoxColumn();
            colTRRDate.Name = "TRRDate";
            colTRRDate.DataPropertyName = "TRRDate";
            colTRRDate.Width = 80;
            colTRRDate.ReadOnly = true;
            colTRRDate.Visible = true;
            dtv.Columns.Add(colTRRDate);

            DataGridViewTextBoxColumn colTRRQty = new DataGridViewTextBoxColumn();
            colTRRQty.Name = "TRRQty";
            colTRRQty.DataPropertyName = "TRRQty";
            colTRRQty.Width = 60;
            colTRRQty.ReadOnly = true;
            colTRRQty.Visible = true;
            dtv.Columns.Add(colTRRQty);

            DataGridViewTextBoxColumn colReqQty = new DataGridViewTextBoxColumn();
            colReqQty.Name = "ReqQty";
            colReqQty.DataPropertyName = "ReqQty";
            colReqQty.Width = 60;
            colReqQty.ReadOnly = true;
            colReqQty.Visible = true;
            dtv.Columns.Add(colReqQty);
        }
       
       
       
        private void btnSave_Click(object sender, EventArgs e)
        {
            List<string> vf = new List<string>() { "txtReceivedBy", "cboCostCategoey", "cboCostCenter" };
            Control control = Utility.ReqFieldValidator(this, vf);
            
            if (control != null)
            {
                MessageBox.Show(Utility.getFMS(control.Name) + Utility.Req, Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                control.Focus();
                return;
            }
            if(dgvIssueDetails.Rows.Count == 0)
            {
                MessageBox.Show("Please Select Item ");
                return;
            }


            //if (string.IsNullOrEmpty(cboSubstore.SelectedText))
            //{
            //    MessageBox.Show("Please Select Store");
            //}


            for (int k = 0; k < dgvIssueDetails.Rows.Count;k++ )
            {

                if (float.Parse(dgvIssueDetails.Rows[k].Cells["IssueQty"].Value.ToString()) == 0)
                {
                    MessageBox.Show("Issue Quantity can not be zero");
                    return;
                }
                //if (Convert.ToDateTime(dgvIssueDetails.Rows[k].Cells["ExpireDate"].Value) < Convert.ToDateTime(DateTime.Now.ToString("dd/MM/yyyy")))
                //{
                //    MessageBox.Show("Expire Date cannot be earlier than Current Date");
                //    return;
                //}
            }
              
                if (txtIssueDate.Text == "  /  /")
                {
                    MessageBox.Show("Date cannot be Empty");
                    return;
                }
         
            try
            {

                ItemIssueUNI issueObj = this.populateDrugIssue();

                string i = invSr.SaveItemIssue(issueObj);


                if (i == "0")
                {
                    MessageBox.Show(Utility.InsertMsg, Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else 
                {
                    MessageBox.Show(Utility.InsertMsg, Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    btnSave.Enabled = false;
                    string firstPart = Utility.GetStringPart(i, "$");
                    txtIssueID.Text = firstPart;
                    PrintReport(firstPart);
                    string secondPart = Utility.GetStringPart(i, "$", true);
                    dgvIssueDetails.Rows.Clear();                                    
                    txtEmpId.Text = Utility.UserId;                    
                    txtRemarks.Text = string.Empty;

                    cboDepartmentType.SelectedValue = Utility.UserDepartmentTypeID;
                    cboDepartmentGroup.SelectedValue = Utility.UserDepartmentGroupID;
                    cboDepartment.SelectedValue = Utility.UserDepartID;
                    cboUnit.SelectedValue = Utility.UserUnitID;

                    cboConsumptionUnit.DisplayMember = "Value";
                    cboConsumptionUnit.ValueMember = "Key";
                    cboConsumptionUnit.DataSource = new BindingSource(invSr.GetWhAssDeptUnit(cboDepartmentGroup.SelectedValue.ToString(), cboDepartment.SelectedValue.ToString(), cboUnit.SelectedValue.ToString()), null);
                    //txtWarehouseID.Text = string.Empty;
                    //txtWarehouseName.Text = string.Empty;
                    //dgvSerialNo.Rows.Clear();
                    dgvLoadSerialNo.Rows.Clear();
                    //treeviewItemIssue.Nodes.Clear();
                    //List<SCMTree> ItemIssueUNI = invSr.GetDrID().Select(c => new SCMTree { Date = c.RequisitionDate, ID = c.ID }).ToList();
                    //Utility.PopulateTreeSCM(treeviewItemIssue, ItemIssueUNI);
                    //lvDrugIssue.Items.Clear();
                    if (secondPart != "0")
                    {
                        MessageBox.Show("Complete");
                    }

                }
            }
          
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }
        private void PrintReport(string issueid)
        {
            frmReportViewer ofrmreportviewer = new frmReportViewer();
            ofrmreportviewer.selector = ViewerSelector.IssueReport;
            ofrmreportviewer.issueid = issueid;
            ofrmreportviewer.ViewReport();
        }
        private ItemIssueUNI populateDrugIssue()
        {
            ItemIssueUNI oitemissue = new ItemIssueUNI();
           
            //oitemissue.ConsumptionHeadID = "0001";
            oitemissue.ConsumptionID = "0001";
            oitemissue.IssueDate = DateTime.Parse(txtIssueDate.Text);
            oitemissue.IssueType = "D";
            oitemissue.ReceivedBy = txtEmpId.Text;
            oitemissue.Remarks = txtRemarks.Text;
            oitemissue.TransactionType = "CO";

            AccmsCostCategoryTreeview ocostcenter = new AccmsCostCategoryTreeview();
            ocostcenter.CategoryID = cboCostCategoey.SelectedValue.ToString();
            ocostcenter.CostCenterID = cboCostCenter.SelectedValue.ToString();
            oitemissue.CostCategoryTreeview = ocostcenter;

            StoreTypeSCM ostrtype = new StoreTypeSCM();
            ostrtype.strTypeID = cboStoreType.SelectedValue.ToString();
            oitemissue.StoreTypeSCM = ostrtype;


            DemandRequisition ir = new DemandRequisition();
            ir.ID = "DR11600000";          
            oitemissue.DemandRequisition = ir;

            Warehouse owarehouse = new Warehouse();
            owarehouse.TypeID = cboSubstore.SelectedValue.ToString();
            owarehouse.ToTypeID = cboConsumptionUnit.SelectedValue.ToString();
            oitemissue.Warehouse = owarehouse;
            
            oitemissue.Doctor = "001";
            oitemissue.PrescriptionNo = "T115-0001";
            oitemissue.RegID = "P0115-555";
            oitemissue.Staff = "01245";
            oitemissue.HCN = "010124556";


            
            oitemissue.BedID = "001";


            
            oitemissue.RoomID = "001";
            
            //oitemissue.Doctor = txtDoctor.Text;

            DepartmentGroup odeptgrp = new DepartmentGroup();
            odeptgrp.DepartmentGroupID = cboDepartmentGroup.SelectedValue.ToString();
            oitemissue.DepartmentGroup = odeptgrp;

            Department dpt = new Department();
            dpt.DepartmentID = cboDepartment.SelectedValue.ToString();
            oitemissue.Department = dpt;

            DepartmentUnit dunit = new DepartmentUnit();
            dunit.UnitId = cboUnit.SelectedValue.ToString();
            oitemissue.DepartmentUnit = dunit;
           
            //PurchaseOrder po = new PurchaseOrder();
            //po.ID = cboPurchaseOrder.Text;
            //po.PODate = DateTime.Parse(txtPODate.Text);
            //dr.PurchaseOrder = po;

            EntryParameter ep = new EntryParameter();
            ep.CompanyID = Utility.CompanyID;
            ep.EntryBy = Utility.UserId;
            ep.LocationID = Utility.LocationID;
            ep.MachineID = Utility.MachineID;
            oitemissue.EntryParameter = ep;

            string IssueString = "";

            foreach (DataGridViewRow dr in dgvIssueDetails.Rows)
            {
                IssueString += dr.Cells[1].Value.ToString() + "," + dr.Cells[3].Value.ToString() + "," + dr.Cells[4].Value.ToString() + "," + dr.Cells[5].Value.ToString() + "," + dr.Cells[6].Value.ToString() + "," + dr.Cells[7].Value.ToString() + "," + dr.Cells[8].Value.ToString() + "," + dr.Cells[9].Value.ToString() + "," + dr.Cells[10].Value.ToString() + "," + dr.Cells[17].Value.ToString() + "," + dr.Cells[17].Value.ToString() + "," + dr.Cells[18].Value.ToString() + "," + dr.Cells[20].Value.ToString() + "," + dr.Cells[21].Value.ToString() + "," + dr.Cells[16].Value.ToString() + "," + dr.Cells[22].Value.ToString();
                IssueString += ";";
            }
            oitemissue.IssueDetails = IssueString;

            string assettrackerslno = "";

            foreach(DataGridViewRow sl in dgvLoadSerialNo.Rows)
            {
                assettrackerslno += sl.Cells[0].Value.ToString();
                assettrackerslno += ":";
            }

            oitemissue.AssetTrackerSerialNo = assettrackerslno;

            return oitemissue;
        }
       
      
     
       

        private void dgvIssueDetails_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            //if (e.ColumnIndex == dgvIssueDetails.Columns["ReqQty"].Index)
            //{
            //    dgvIssueDetails.Rows[e.RowIndex].ErrorText = "";
            //    float newInteger;

            //    // Don't try to validate the 'new row' until finished  
            //    // editing since there 
            //    // is not any point in validating its initial value. 
            //    if (dgvIssueDetails.Rows[e.RowIndex].IsNewRow) { return; }
            //    if (!float.TryParse(e.FormattedValue.ToString(),
            //        out newInteger) || newInteger <= 0)
            //    {
            //        e.Cancel = true;
            //        dgvIssueDetails.Rows[e.RowIndex].ErrorText = "the value must be a Positive integer";
            //    }
            //}

        }

       

        private void dgvIssueDetails_DoubleClick(object sender, EventArgs e)
        {
            //foreach (DataGridViewRow  dv in dgvIssueDetails.SelectedRows)
            //{
            //    dgvIssueDetails.Rows.Remove(dv);
            //}
        }

        private void txtEmpId_Leave(object sender, EventArgs e)
        {
            
            lblInfo.Visible = true;
            lblInfo.Text = "";
            HrEmployeeMaster oEmpMas = new HrEmployeeMaster();
            oEmpMas = invSr.GetEmpMaster(txtEmpId.Text);
            if (txtEmpId.Text == "")
            {
                lblInfo.Text = "";
                return;
            }
            if (txtEmpId.Text != "")
            {
                if (txtEmpId.Text == oEmpMas.EmpId)
                {

                    lblInfo.Text = oEmpMas.FirstName + Utility.CrLf + oEmpMas.Department.DepartmentTitle.ToString() + ',' + oEmpMas.DepartmentUnit.UnitId.ToString() + ',' + oEmpMas.Designation.DesignationId.ToString();
                    //lblDept.Text = oEmpMas.Department.DepartmentID;
                }

                else
                {
                    MessageBox.Show("Invalid EmployeeID!!!Please Enter Correct ID", "HRM", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtEmpId.Select();
                }
            }

        }

        private void txtEmpId_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                //if (txtEmpId.Text == "")
                //{
                //    MessageBox.Show("Please select Employee");
                //    return;
                //}
                lblInfo.Visible = true;
                lblInfo.Text = "";
                HrEmployeeMaster oEmpMas = new HrEmployeeMaster();
                oEmpMas = invSr.GetEmpMaster(txtEmpId.Text);
                if (txtEmpId.Text == "")
                {
                    lblInfo.Text = "";
                    return;
                }
                if (txtEmpId.Text != "")
                {
                    if (txtEmpId.Text == oEmpMas.EmpId)
                    {

                        lblInfo.Text = oEmpMas.FirstName + Utility.CrLf + oEmpMas.Department.DepartmentTitle.ToString() + ',' + oEmpMas.DepartmentUnit.UnitId.ToString() + ',' + oEmpMas.Designation.DesignationId.ToString();
                        //lblDept.Text = oEmpMas.Department.DepartmentID;
                    }

                    else
                    {
                        MessageBox.Show("Invalid EmployeeID!!!Please Enter Correct ID", "HRM", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtEmpId.Select();
                    }
                }

            }
        }

        private void txtReceivedBy_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                SendKeys.Send("{TAB}");
            }
        }

        private void cboSalesTypes_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtCostCenter.DataBindings.Clear();
            txtCostCenter.DataBindings.Add("Text", invSr.GetCostCenterByIssueType(cboSalesTypes.SelectedValue.ToString()), "CostCenterTitle");
        }
        private void populateItemListSubstore(DataGridView dtv,string storetype, string strid)
        {
           
            dgvStockDetails.Visible = true;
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
            List<ItemMasterUNI> list = new List<ItemMasterUNI>();
            list.Clear();
            list.AddRange(invSr.GetItemStockBatchSubstore(storetype, strid, txtItemID.Text, intCheck).ToList());

           if (list.Count > 0)
            {
                dgvStockDetails.DataSource = list.Select(data => new
                {
                                              ItemID =  data.ID,
                                              Item = data.Name,
                                              TypeID = data.PacketType.ID,
                                              UnitID = data.Units.ID,
                                              GroupID = data.GroupDetails.ID,
                                              CompanyID = data.Company.ID,
                                              BrandID = data.BrandSetup.ID,
                                              ModelID = data.ModelSetup.ID,                                             
                                              StoreTypeID = data.StoreType.strTypeID,
                                              MajorGroup = data.Majorgroup.MajorgrpID,
                                              Group = data.GroupDetails.Name,
                                              Company = data.Company.Name,
                                              Brand = data.BrandSetup.Name,
                                              Model = data.ModelSetup.Name,
                                              StockQty = data.StockQty,
                                              Batch = data.BatchID,
                                              IssueQty = 0,
                                              Rate = data.Urate,
                                              Vat = data.VAT,
                                              Disc = data.Discount,
                                              MRRID = data.MRRID,
                                              TRRID = data.TransferReceiveUNI.ID,
                                              TRRDate = data.TransferReceiveUNI.Date,
                                              TRRQty = data.TransferReceiveUNI.TransferRequisitionUNI.TrrQty,
                                              ReqQty = data.TransferReceiveUNI.TransferRequisitionUNI.TrQty

                }).ToList();
                this.dgvStockDetails.Focus();
            }


           else
           {
               dgvStockDetails.Visible = false;
               MessageBox.Show("There is no item in this store");
               return;
           }
        }
        private void AddRowsToCollection(DataGridView dtv, string[] row, short index)
        {
            dtv.Rows.Insert(index, row);
        }
        private void txtDemandRequisition_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                SendKeys.Send("{TAB}");
            }
            
        }

        private void treeviewItemIssue_AfterSelect(object sender, TreeViewEventArgs e)
        {
       
            //txtDemandRequisition.Text = treeviewItemIssue.SelectedNode.Text;
            //populateDataToGridForIssue(dgvDemandReq,txtDemandRequisition.Text);
            //LoadListItems();
            //btnSave.Enabled = true;
        }

        private void cboCostCategoey_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboCostCategoey.SelectedValue != null)
            {

                //CostCenterID,CostcenterName  
                cboCostCenter.DisplayMember = "CostcenterName";
                cboCostCenter.ValueMember = "CostCenterID";
                cboCostCenter.DataSource = invSr.GetAccmsCostcenterTreeview("CostcenterTreeview", cboCostCategoey.SelectedValue.ToString(), "").ToList();
            }
        }

       
        private void setvaluesFromList(DataGridView dtv, object sender)
        {

            if (dgvIssueDetails.Rows.Count > 0)
            {

                int currentRow = dgvIssueDetails.CurrentRow.Index;
                currentRow--;
                //txtProductID.Text = dtv.CurrentRow.Cells["DRUGID"].Value.ToString();
                txtItemID.Text = dgvIssueDetails[0, currentRow + 1].Value.ToString();
            } 
           

        }
        private void FormatDataForSerialNo(DataGridView dtv)
        {
            //dtv.Height = 300;
            //dtv.Width = 840;

            //dtv.AutoGenerateColumns = false;
            //dtv.Location = new Point(txtItemID.Location.X, txtItemID.Location.Y);

            

            DataGridViewTextBoxColumn serialno = new DataGridViewTextBoxColumn();
            serialno.Name = "serialno";
            serialno.DataPropertyName = "serialno";
            serialno.Width = 100;
            serialno.Visible = true;
            dtv.Columns.Add(serialno);
            dtv.Columns[0].DefaultCellStyle.ForeColor = Color.Black;

            DataGridViewTextBoxColumn itemid = new DataGridViewTextBoxColumn();
            itemid.Name = "ItemID";
            itemid.DataPropertyName = "ItemID";
            itemid.Width = 0;
            itemid.Visible = false;
            dtv.Columns.Add(itemid);
            //dtv.Columns[1].DefaultCellStyle.ForeColor = Color.Black;

            DataGridViewCheckBoxColumn checkBoxColumn = new DataGridViewCheckBoxColumn();
            checkBoxColumn.HeaderText = "";
            checkBoxColumn.Width = 30;
            checkBoxColumn.Visible = true;
            checkBoxColumn.Name = "checkBoxColumn";
            dtv.Columns.Insert(2, checkBoxColumn);
        }
        private void populateDataToGridForSerialNo(DataGridView dtv, string itemid)
        {
                
                //dgvSerialNo.Visible = true;
                List<AssetTrackerMasterUNI> list = new List<AssetTrackerMasterUNI>();
                list.AddRange(invSr.GetAssetTrackerSerialNo(itemid).ToList());

                dgvSerialNo.DataSource = list.Select(data => new
                {
                    
                    serialno = data.SerialNo,
                    ItemID = data.ItemMasterUNI.ID

                }).ToList();
               
                //this.dgvSerialNo.Focus();
            

        }
     
        private void dgvIssueDetails_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvIssueDetails.CurrentRow.Cells["IssueQty"].Value != null)
            {
                txtItemID.Text = dgvIssueDetails.CurrentRow.Cells["ItemID"].Value.ToString();
                txtItemName.Text = dgvIssueDetails.CurrentRow.Cells["Item"].Value.ToString();
                txtGroupName.Text = dgvIssueDetails.CurrentRow.Cells["Group"].Value.ToString();
                txtQuantity.Text = dgvIssueDetails.CurrentRow.Cells["IssueQty"].Value.ToString();
            }            
            CalculateQty();                    
        }
        private void CalculateQty()
        {
            for (int i = 0; i < dgvIssueDetails.Rows.Count; i++)
            {
                dgvIssueDetails.Rows[i].Cells["Amount"].Value = float.Parse(dgvIssueDetails.Rows[i].Cells["IssueQty"].Value.ToString()) * float.Parse(dgvIssueDetails.Rows[i].Cells["Rate"].Value.ToString());
                //dgvIssueDetails.Rows[i].Cells[23].Value = float.Parse(dgvIssueDetails.Rows[i].Cells[15].Value.ToString()) * float.Parse(dgvIssueDetails.Rows[i].Cells[18].Value.ToString()) + float.Parse(dgvIssueDetails.Rows[i].Cells[20].Value.ToString()) - float.Parse(dgvIssueDetails.Rows[i].Cells[21].Value.ToString());
            }
        }
        private bool Checkduplicate (string strSlNo)
        {
            
            for (int j = 0; j < dgvLoadSerialNo.Rows.Count ; j++)
            {
                if (strSlNo == dgvLoadSerialNo.Rows[j].Cells[0].Value)
                {
                    return  true ;
                }
            }
            return false;
            
        }

        private void btnAddSerial_Click(object sender, EventArgs e)
        {

            for (int k = 0; k <= dgvIssueDetails.Rows.Count-1; k++)
            {
                if (dgvIssueDetails.Rows[k].Cells[0].Value != "")
                {

                    if (CheckItemIssueQty(dgvIssueDetails.Rows[k].Cells[0].Value.ToString(), Convert.ToInt32(dgvIssueDetails.Rows[k].Cells[15].Value)))
                    {
                        MessageBox.Show("Please select serial number as Issue Quantity");
                        return;
                    }
                }
            }

           
            foreach (DataGridViewRow row in dgvSerialNo.Rows)
            {
                bool isSelected = Convert.ToBoolean(row.Cells["checkBoxColumn"].Value);
                if (isSelected)
                {
                  
                    if (Checkduplicate(row.Cells["serialno"].Value.ToString())==false)
                    {
                        dgvLoadSerialNo.Rows.Add(row.Cells["serialno"].Value.ToString());
                    }
                    dgvLoadSerialNo.Columns["checkBoxColumn"].Visible = false;
                    this.dgvSerialNo.Focus();
                }

            }
           
        }


        private bool CheckItemIssueQty(string strItemCode, int dblQty)
        {

            int i=1, intCount = 0;
        
            foreach (DataGridViewRow row in dgvSerialNo.Rows)
            {
                bool isSelected = Convert.ToBoolean(row.Cells["checkBoxColumn"].Value);
                if (isSelected)
                {

                    if (strItemCode == dgvSerialNo.Rows[i].Cells[2].Value.ToString())
                    {
                        intCount = intCount + 1;
                        
                    }
                }
            }
            if (intCount > 0)
            {
                if (intCount != dblQty)
                {

                    return true;
                }
            }

            return false;

        }

        private void dgvIssueDetails_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
          
              
            if (e.ColumnIndex == 23)
            {
                int selRowIndex = e.RowIndex;
                if (selRowIndex < 0)
                {

                    dgvIssueDetails.Rows.Clear();
                }
                else
                {
                    dgvIssueDetails.Rows.RemoveAt(selRowIndex);
                }

            }
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            txtEmpId.Text = Utility.UserId;
            btnSave.Enabled = true;
            btnEdit.Enabled = false;

            cboDepartmentType.SelectedValue = Utility.UserDepartmentTypeID;            
            cboDepartmentGroup.SelectedValue = Utility.UserDepartmentGroupID;
            cboDepartment.SelectedValue = Utility.UserDepartID;
            cboUnit.SelectedValue = Utility.UserUnitID;

            cboConsumptionUnit.DisplayMember = "Value";
            cboConsumptionUnit.ValueMember = "Key";
            cboConsumptionUnit.DataSource = new BindingSource(invSr.GetWhAssDeptUnit(cboDepartmentGroup.SelectedValue.ToString(), cboDepartment.SelectedValue.ToString(), cboUnit.SelectedValue.ToString()), null);
            //txtDeptID.Text = string.Empty;
            //txtDeptUnitID.Text = string.Empty;
            //txtDepartment.Text = string.Empty;
            //txtDepartmentUnit.Text = string.Empty;
            //txtWarehouseID.Text = string.Empty;
            //txtWarehouseName.Text = string.Empty;

            dgvIssueDetails.Rows.Clear();
            
            //dgvLoadSerialNo.Rows.Clear();
            //treeviewItemIssue.Nodes.Clear();
            //List<SCMTree> ItemIssueUNI = invSr.GetDrID().Select(c => new SCMTree { Date = c.RequisitionDate, ID = c.ID }).ToList();
            //Utility.PopulateTreeSCM(treeviewItemIssue, ItemIssueUNI);
        }

        private void dgvLoadSerialNo_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvIssueDetails_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            //if (e.ColumnIndex == 0 && e.RowIndex != this.dgvIssueDetails.NewRowIndex)
            //{
            //    double d = double.Parse(e.Value.ToString());
            //    e.Value = d.ToString("0.00##");
            //}
        }
        private void UserID()
        {
            txtEmpId.Text = Utility.UserId;
            lblInfo.Visible = true;
            lblInfo.Text = "";
            HrEmployeeMaster oEmpMas = new HrEmployeeMaster();
            oEmpMas = invSr.GetEmpMaster(txtEmpId.Text);
            lblInfo.Text = oEmpMas.FirstName +' '+ ',' +' '+ oEmpMas.Department.DepartmentTitle.ToString() + ',' + oEmpMas.DepartmentUnit.UnitId.ToString() + ',' + oEmpMas.Designation.DesignationId.ToString();
            //lblInfo.Text = oEmpMas.FirstName + Utility.CrLf + oEmpMas.Department.DepartmentTitle.ToString() + ',' + oEmpMas.DepartmentUnit.UnitId.ToString() + ',' + oEmpMas.Designation.DesignationId.ToString();
        }
        private void txtEmpId_TextChanged(object sender, EventArgs e)
        {
            UserID();
        }

        private void dgvIssueDetails_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
           
        }

      

       
        private void btnAddItems_Click(object sender, EventArgs e)
        {

        }
        private void populateDataToGridForStock(DataGridView dtv, string itemid,string drid,string substore)
        {
            
            short index = 0;
            dgvStockDetails.Visible = true;
            dgvStockDetails.Rows.Clear();
            List<ItemOrderUNI> list = new List<ItemOrderUNI>();
            list.Clear();           
            list.AddRange(invSr.GetItemDetailsBatch(itemid, drid,substore).ToList());      
           
            foreach (ItemOrderUNI data in list)
            {
                string[] row = new string[] { data.ItemMasterUNI.ID,
                                              data.ItemMasterUNI.Name,
                                              data.ItemMasterUNI.PacketType.ID,
                                              data.ItemMasterUNI.Units.ID,
                                              data.ItemMasterUNI.GroupDetails.ID,
                                              data.ItemMasterUNI.Company.ID,
                                              data.ItemMasterUNI.BrandSetup.ID,
                                              data.ItemMasterUNI.ModelSetup.ID,
                                              data.ItemMasterUNI.StoreType.strTypeID,
                                              data.ItemMasterUNI.Majorgroup.MajorgrpID,
                                              data.ItemMasterUNI.GroupDetails.Name,
                                              data.ItemMasterUNI.Company.Name,
                                              data.ItemMasterUNI.BrandSetup.Name,
                                              data.ItemMasterUNI.ModelSetup.Name,
                                              data.StockQty.ToString(),
                                              data.ReqQty.ToString(),
                                              data.ReqQty.ToString(),
                                              data.RemQty.ToString(),                
                                              data.Rate.ToString(),
                                              "0",
                                              data.VAT.ToString(),
                                              data.Discount.ToString(),
                                              data.RemQty.ToString(),
                                              "0",
                                              data.Batch,
                                              data.MRRID,
                                              data.ExpireDate.ToString("dd/MM/yyyy")
                                              
            };
                AddRowsToCollection(dgvStockDetails, row, index);
                index++;
               // dgvStockDetails.Columns["ReqQty"].HeaderText = "IssueQty";
            }

        }

        private void pnlMain_Paint(object sender, PaintEventArgs e)
        {
            dgvStockDetails.Visible = false;
        }

     

     
        private void RemCalculation()
        {
            double dblRemQty = 0;
            for (int i = 0; i < dgvStockDetails.Rows.Count; i++)
            {
                if (i == 0)
                {
                    dblRemQty = float.Parse(dgvStockDetails.Rows[i].Cells["RemCalc"].Value.ToString()) - float.Parse(dgvStockDetails.Rows[i].Cells["IssueQty"].Value.ToString());
                }
                else
                {
                    dblRemQty = dblRemQty - float.Parse(dgvStockDetails.Rows[i].Cells["IssueQty"].Value.ToString());
                }
                dgvStockDetails.Rows[i].Cells["PendingReqQty"].Value = dblRemQty;


            }
        }
              

        private void txtItemID_KeyDown(object sender, KeyEventArgs e)
        {
            

            if (cboSubstore.SelectedItem == null)
            {
                MessageBox.Show("Please Select Store");
                return;
            }

            if (e.KeyCode == Keys.Enter)
            {
                //if (int.TryParse(txtItemID.Text, out number2))
                //{
                    
                //    txtItemID.Select();
                //}
                //else
                //{
                    populateItemListSubstore(dgvStockDetails, cboStoreType.SelectedValue.ToString(), cboSubstore.SelectedValue.ToString());
                    dgvStockDetails.Focus();
                //}
            }
            if (e.KeyCode == Keys.Down)
            {
                if (txtItemID.Text.Length == 0)
                {
                    MessageBox.Show("Please Put a Valid Name", DUtility.Utility.MessageCaptionMsg, MessageBoxButtons.OK);
                    return;
                }
                populateItemListSubstore(dgvStockDetails, cboStoreType.SelectedValue.ToString(), cboSubstore.SelectedValue.ToString());
                dgvStockDetails.Focus();

            }
        }

        private void frmDepartmentalConsumption_Load(object sender, EventArgs e)
        {
            cboDepartmentType.Enabled = false;
            cboDepartmentGroup.Enabled = false;
            cboDepartment.Enabled = false;
            cboUnit.Enabled = false;
            cboDepartmentType.DisplayMember = "Value";
            cboDepartmentType.ValueMember = "Key";
            cboDepartmentType.DataSource = new BindingSource(Utility.GetDeptTypes(), null);
      
            //cboConsumptionUnit.DisplayMember = "WhName";
            //cboConsumptionUnit.ValueMember = "Whid";
            //cboConsumptionUnit.DataSource = new BindingSource(invSr.GetWhtypewise("1", "1"), null);

            cboCostCategoey.DisplayMember = "CategoryName";
            cboCostCategoey.ValueMember = "CategoryID";
            cboCostCategoey.DataSource = invSr.GetAccmsCostcategoryTree("CostcategoryTreeview", "", "").ToList();

            cboStoreType.ValueMember = "strTypeID";
            cboStoreType.DisplayMember = "TypeTitle";
            cboStoreType.DataSource = new BindingSource(invSr.GetStoreType(), null);
            
            cboSalesTypes.DisplayMember = "Name";
            cboSalesTypes.ValueMember = "ID";
            cboSalesTypes.DataSource = new BindingSource(invSr.GetIssueType(), null);

            txtStoreID.Text = this.storeid;
           
            txtIssueDate.Text = DateTime.Now.ToString();
            txtEmpId.Text = Utility.UserId;
           

            dgvSerialNo.Visible = true;

            FormatData(dgvIssueDetails);
            FormatDataStock(dgvStockDetails);

            FormatDataForSerialNo(dgvSerialNo);
            FormatDataForSerialNo(dgvLoadSerialNo);
            dgvLoadSerialNo.Columns[1].Visible = false;
            dgvStockDetails.Visible = false;
            cboDepartmentType.SelectedValue = Utility.UserDepartmentTypeID;
            ///Utility.user
            cboDepartmentGroup.SelectedValue = Utility.UserDepartmentGroupID;
            cboDepartment.SelectedValue = Utility.UserDepartID;
            cboUnit.SelectedValue = Utility.UserUnitID;

            cboConsumptionUnit.DisplayMember = "Value";
            cboConsumptionUnit.ValueMember = "Key";
            cboConsumptionUnit.DataSource = new BindingSource(invSr.GetWhAssDeptUnit(cboDepartmentGroup.SelectedValue.ToString(), cboDepartment.SelectedValue.ToString(), cboUnit.SelectedValue.ToString()), null);
        }

        private void pnlMain_MouseClick(object sender, MouseEventArgs e)
        {
            dgvStockDetails.Visible = false;
        }

        private void dgvStockDetails_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = this.dgvStockDetails.Rows[e.RowIndex];

                txtItemID.Text = row.Cells["ItemID"].Value.ToString();
                txtItemName.Text = row.Cells["Item"].Value.ToString();
                txtCompanyID.Text = row.Cells["CompanyID"].Value.ToString();
                txtGroupID.Text = row.Cells["GroupID"].Value.ToString();
                txtUnitID.Text = row.Cells["UnitID"].Value.ToString();
                txtTypeID.Text = row.Cells["TypeID"].Value.ToString();
                txtModelID.Text = row.Cells["ModelID"].Value.ToString();
                txtBrandID.Text = row.Cells["BrandID"].Value.ToString();
                txtGroupName.Text = row.Cells["Group"].Value.ToString();
                txtMajorGroup.Text = row.Cells["MajorGroup"].Value.ToString();
                txtStoreType.Text = row.Cells["StoreTypeID"].Value.ToString();
                txtStock.Text = row.Cells["StockQty"].Value.ToString();
                txtBatchID.Text = row.Cells["Batch"].Value.ToString();
                txtRate.Text = row.Cells["Rate"].Value.ToString();
                txtVat.Text = row.Cells["Vat"].Value.ToString();
                txtDisc.Text = row.Cells["Disc"].Value.ToString();
                //labelRate.Text = row.Cells["Rate"].Value.ToString();
                //LabelVat.Text = row.Cells["Vat"].Value.ToString();
                
                //LabelDiscount.Text = row.Cells["Discount"].Value.ToString();
               

                dgvStockDetails.Visible = false;

                txtQuantity.Select();

            }
        }
        private void setvaluesFromGridview(DataGridView dtv, object sender)
        {
            if (dtv.Rows.Count > 0)
            {
                int currentRow = dtv.CurrentRow.Index;
                currentRow--;
                
                txtItemID.Text = dtv["ItemID", currentRow + 1].Value.ToString();
                txtItemName.Text = dtv["Item", currentRow + 1].Value.ToString();
                txtCompanyID.Text = dtv["CompanyID", currentRow + 1].Value.ToString();
                txtGroupID.Text = dtv["GroupID", currentRow + 1].Value.ToString();
                txtUnitID.Text = dtv["UnitID", currentRow + 1].Value.ToString();
                txtTypeID.Text = dtv["TypeID", currentRow + 1].Value.ToString();
                txtModelID.Text = dtv["ModelID", currentRow + 1].Value.ToString();
                txtBrandID.Text = dtv["BrandID", currentRow + 1].Value.ToString();
                txtGroupName.Text = dtv["Group", currentRow + 1].Value.ToString();
                txtCompanyName.Text = dtv["Company", currentRow + 1].Value.ToString();
                txtBrandName.Text = dtv["Brand", currentRow + 1].Value.ToString();
                txtModelName.Text = dtv["Model", currentRow + 1].Value.ToString();
                txtStoreType.Text = dtv["StoreTypeID", currentRow + 1].Value.ToString();
                txtMajorGroup.Text = dtv["MajorGroup", currentRow + 1].Value.ToString();
                txtStock.Text = dtv["StockQty", currentRow + 1].Value.ToString();
                txtBatchID.Text = dtv["Batch", currentRow + 1].Value.ToString();
                txtRate.Text = dtv["Rate", currentRow + 1].Value.ToString();
                txtVat.Text = dtv["Vat", currentRow + 1].Value.ToString();
                txtDisc.Text = dtv["Disc", currentRow + 1].Value.ToString();
                txtMRRID.Text = dtv["MRRID", currentRow + 1].Value.ToString();
                dtv.Visible = false;
                txtQuantity.Select();
                
            }
            else
            {
                dtv.Visible = false;
                txtQuantity.Select();
            }
            
        }
        private void smartTextBox5_TextChanged(object sender, EventArgs e)
        {

        }
        private void dgvStockDetails_KeyPress(object sender, KeyPressEventArgs e)
        {
            setvaluesFromGridview(dgvStockDetails, sender);
        }       
        private void LoadListDataGridView()
        {        
               if(float.Parse(txtQuantity.Text) > float.Parse(txtStock.Text))
               {
                   MessageBox.Show("IssueQty can not be more than StockQty");
                   return;
               }
                for (int j = 0; j < dgvIssueDetails.Rows.Count; j++)
                {
                   
                    if (txtItemID.Text == dgvIssueDetails.Rows[j].Cells[1].Value.ToString() && txtBatchID.Text == dgvIssueDetails.Rows[j].Cells[16].Value.ToString())
                    {
                        MessageBox.Show("This Item is Duplicate");
                        return;
                    }
                }
           
            short rowindex = 1;
            int i = Convert.ToInt16(dgvIssueDetails.Rows.Count);
            dgvIssueDetails.Rows.Add(1);
            dgvIssueDetails.Rows[i].Cells["ItemID"].Value = txtItemID.Text;
            dgvIssueDetails.Rows[i].Cells["Item"].Value = txtItemName.Text;
            dgvIssueDetails.Rows[i].Cells["TypeID"].Value = txtTypeID.Text;
            dgvIssueDetails.Rows[i].Cells["UnitID"].Value = txtUnitID.Text;
            dgvIssueDetails.Rows[i].Cells["GroupID"].Value = txtGroupID.Text;
            dgvIssueDetails.Rows[i].Cells["CompanyID"].Value = txtCompanyID.Text;
            dgvIssueDetails.Rows[i].Cells["BrandID"].Value = txtBrandID.Text;            
            dgvIssueDetails.Rows[i].Cells["ModelID"].Value = txtModelID.Text;            
            dgvIssueDetails.Rows[i].Cells["StoreTypeID"].Value = txtStoreType.Text;
            dgvIssueDetails.Rows[i].Cells["MajorGroup"].Value = txtMajorGroup.Text;
            dgvIssueDetails.Rows[i].Cells["Group"].Value = txtGroupName.Text;
            dgvIssueDetails.Rows[i].Cells["Company"].Value = txtCompanyName.Text;
            dgvIssueDetails.Rows[i].Cells["Brand"].Value = txtBrandName.Text;
            dgvIssueDetails.Rows[i].Cells["Model"].Value = txtModelName.Text;
            dgvIssueDetails.Rows[i].Cells["StockQty"].Value = txtStock.Text;
            dgvIssueDetails.Rows[i].Cells["Batch"].Value = txtBatchID.Text;
            dgvIssueDetails.Rows[i].Cells["IssueQty"].Value = txtQuantity.Text;
            dgvIssueDetails.Rows[i].Cells["Rate"].Value = txtRate.Text;
            dgvIssueDetails.Rows[i].Cells["Vat"].Value = txtVat.Text;
            dgvIssueDetails.Rows[i].Cells["Disc"].Value = txtDisc.Text;
            dgvIssueDetails.Rows[i].Cells["MRRID"].Value = txtMRRID.Text;
            //dgvIssueDetails.Rows[i].Cells["DRQty"].Value = txtQuantity.Text;

            foreach (DataGridViewRow row in dgvIssueDetails.Rows)
            {
                row.Cells["SNo"].Value = rowindex;
                rowindex++;
            }
            CalculateQty();
            
        }

        private void txtQuantity_Leave(object sender, EventArgs e)
        {
            if (txtItemID.Text.Length == 7 && Utility.IsNumeric(txtItemID.Text))
            {
                ButtonAdd();
            }
        }

        private void txtQuantity_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Return)
            {
                txtItemID.Select();
            }
        }
        private void ButtonAdd()
        {
            if (String.IsNullOrEmpty(txtQuantity.Text))
            {
                MessageBox.Show("Please put Quantity");
                return;
            }
            //LoadListView();
            LoadListDataGridView();
            RefreshGrid();
            txtItemID.Select();

        }

        private void dgvStockDetails_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = this.dgvStockDetails.Rows[e.RowIndex];

                txtItemID.Text = row.Cells["ItemID"].Value.ToString();
                txtItemName.Text = row.Cells["Item"].Value.ToString();
                txtCompanyID.Text = row.Cells["CompanyID"].Value.ToString();
                txtGroupID.Text = row.Cells["GroupID"].Value.ToString();
                txtUnitID.Text = row.Cells["UnitID"].Value.ToString();
                txtTypeID.Text = row.Cells["TypeID"].Value.ToString();
                txtModelID.Text = row.Cells["ModelID"].Value.ToString();
                txtBrandID.Text = row.Cells["BrandID"].Value.ToString();
                txtGroupName.Text = row.Cells["Group"].Value.ToString();
                txtCompanyName.Text = row.Cells["Company"].Value.ToString();
                txtBrandName.Text = row.Cells["Brand"].Value.ToString();
                txtModelName.Text = row.Cells["Model"].Value.ToString();
                txtMajorGroup.Text = row.Cells["MajorGroup"].Value.ToString();
                txtStoreType.Text = row.Cells["StoreTypeID"].Value.ToString();
                txtStock.Text = row.Cells["StockQty"].Value.ToString();
                txtBatchID.Text = row.Cells["Batch"].Value.ToString();
                txtRate.Text = row.Cells["Rate"].Value.ToString();
                txtVat.Text = row.Cells["Vat"].Value.ToString();
                txtDisc.Text = row.Cells["Disc"].Value.ToString();
                txtMRRID.Text = row.Cells["MRRID"].Value.ToString();
                //labelRate.Text = row.Cells["Rate"].Value.ToString();
                //LabelVat.Text = row.Cells["Vat"].Value.ToString();

                //LabelDiscount.Text = row.Cells["Discount"].Value.ToString();


                dgvStockDetails.Visible = false;

                txtQuantity.Select();

            }
           
        }
        private void RefreshGrid()
        {
            txtItemID.Text = string.Empty;
            txtItemName.Text = string.Empty;
            txtGroupName.Text = string.Empty;
            txtQuantity.Text = string.Empty;
        }
        private void txtItemID_TextChanged(object sender, EventArgs e)
        {
            txtItemName.Text = string.Empty;
            txtGroupName.Text = string.Empty;
            txtQuantity.Text = string.Empty;
        }

        private void cboSubstore_SelectedIndexChanged(object sender, EventArgs e)
        {
            dgvIssueDetails.Rows.Clear();
        }

        private void cboDepartment_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboDepartment.SelectedValue != "")
            {
                cboUnit.DisplayMember = "Value";
                cboUnit.ValueMember = "Key";
                cboUnit.DataSource = new BindingSource(Utility.VerifyDic(invSr.GetDeptUnitDic(cboDepartmentGroup.SelectedValue.ToString(), cboDepartment.SelectedValue.ToString())), null);
            }

        }

        private void cboDepartmentType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboDepartmentType.SelectedValue != null)
            {
                cboDepartmentGroup.DisplayMember = "Value";
                cboDepartmentGroup.ValueMember = "Key";
                cboDepartmentGroup.DataSource = new BindingSource(invSr.GetDeptGroupDicByType(cboDepartmentType.SelectedValue.ToString()), null);
            }

        }

        private void cboDepartmentGroup_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboDepartmentGroup.SelectedValue != null)
            {
                cboDepartment.DisplayMember = "Value";
                cboDepartment.ValueMember = "Key";
                cboDepartment.DataSource = new BindingSource(invSr.GetDepartmentsetupDic(null, cboDepartmentGroup.SelectedValue.ToString()), null);
            }

        }
        private void AddDataToReqList(List<ItemIssueUNI> tests, object sender, EventArgs e)
        {


            try
            {

                foreach (ItemIssueUNI ts in tests)
                {
                    txtIssueID.Text = ts.ID;
                }

                //Ticket tktObj = this.PopulateTicket(payment);
                //string i = opdsr.SaveOPDTicket(tktObj);
                //txtTicketNo.Text = i;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
        }
        private void populateItemIssueDet(DataGridView dtv, string issueid)
        {
            short index = 0, rowindex = 1;
            dgvIssueDetails.Rows.Clear();
            dgvIssueDetails.Visible = true;

            List<ItemIssueUNI> list = new List<ItemIssueUNI>();
            list.Clear();
            list.AddRange(invSr.GetIssueDetails(issueid).ToList());

            foreach (ItemIssueUNI data in list)
            {
                string[] row = new string[] {
                                              rowindex.ToString(),
                                              data.ItemOrderUNI.ItemMasterUNI.ID,
                                              data.ItemOrderUNI.ItemMasterUNI.Name,
                                              data.ItemOrderUNI.ItemMasterUNI.PacketType.ID,
                                              data.ItemOrderUNI.ItemMasterUNI.Units.ID,
                                              data.ItemOrderUNI.ItemMasterUNI.GroupDetails.ID,
                                              data.ItemOrderUNI.ItemMasterUNI.Company.ID,
                                              data.ItemOrderUNI.ItemMasterUNI.BrandSetup.ID,
                                              data.ItemOrderUNI.ItemMasterUNI.ModelSetup.ID,
                                              data.ItemOrderUNI.ItemMasterUNI.StoreType.strTypeID,
                                              data.ItemOrderUNI.ItemMasterUNI.Majorgroup.MajorgrpID,
                                              data.ItemOrderUNI.ItemMasterUNI.GroupDetails.Name,
                                              data.ItemOrderUNI.ItemMasterUNI.Company.Name,
                                              data.ItemOrderUNI.ItemMasterUNI.BrandSetup.Name,
                                              data.ItemOrderUNI.ItemMasterUNI.ModelSetup.Name,
                                              data.ItemOrderUNI.StockQty.ToString(),
                                              data.BatchID,
                                              data.IssueQty.ToString(),
                                              data.ItemOrderUNI.Rate.ToString(),
                                              data.ItemOrderUNI.VAT.ToString(),
                                              data.ItemOrderUNI.Discount.ToString(),
                                              "0"
                                             
                                              };
                AddRowsToCollection(dgvIssueDetails, row, index);
                index++;
                rowindex++;
            }           
            
            dgvIssueDetails.Columns["MRRID"].Visible = false;
            btnSave.Enabled = false;
        }
        private void btnSearch_Click(object sender, EventArgs e)
        {

            frmDepartmentalConsListUNIF odemandlist = new frmDepartmentalConsListUNIF();
            odemandlist.onAddAllButtonClicked = new frmDepartmentalConsListUNIF.AddAllClick(AddDataToReqList);
            odemandlist.ShowDialog();
            populateItemIssueDet(dgvIssueDetails, txtIssueID.Text);
        }

        private void cboUnit_SelectedIndexChanged(object sender, EventArgs e)
        {
            cboSubstore.DisplayMember = "Value";
            cboSubstore.ValueMember = "Key";
            cboSubstore.DataSource = new BindingSource(invSr.GetWhAssDeptUnit(cboDepartmentGroup.SelectedValue.ToString(), cboDepartment.SelectedValue.ToString(), cboUnit.SelectedValue.ToString()), null);
        }

        private void ChkSelf_CheckedChanged(object sender, EventArgs e)
        {
            if(ChkSelf.Checked == true)
            {
                cboConsumptionUnit.DisplayMember = "Value";
                cboConsumptionUnit.ValueMember = "Key";
                cboConsumptionUnit.DataSource = new BindingSource(invSr.GetWhAssDeptUnit(cboDepartmentGroup.SelectedValue.ToString(), cboDepartment.SelectedValue.ToString(), cboUnit.SelectedValue.ToString()), null);
            }
            else
            {
                cboConsumptionUnit.DisplayMember = "Value";
                cboConsumptionUnit.ValueMember = "Key";
                cboConsumptionUnit.DataSource = new BindingSource(invSr.GetWhtypewise("1", "1"), null);
            }
        }

        private void btnPreview_Click(object sender, EventArgs e)
        {
            PrintReport(txtIssueID.Text);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmDeptConsumpUnitConUNIF odeptunitcon = new frmDeptConsumpUnitConUNIF();
            odeptunitcon.ShowDialog();
        }

        
    }
}
