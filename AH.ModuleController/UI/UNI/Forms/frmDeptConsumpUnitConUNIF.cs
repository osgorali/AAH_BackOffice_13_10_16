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
using AH.ModuleController.UI.INVMS;


namespace AH.ModuleController.UI.UNI.Forms
{
    public partial class frmDeptConsumpUnitConUNIF : AH.Shared.UI.frmSmartFormStandard
    {
        WUNIClient invSr = new WUNIClient();
        private string storeid;

        GroupBox dummy;
        public int chkInt = 0;
        public bool chked = false;

        public frmDeptConsumpUnitConUNIF()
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
            groupname.Name = "Groups";
            groupname.DataPropertyName = "Groups";
            groupname.Width = 250;
            groupname.Visible = true;
            groupname.ReadOnly = true;
            dtv.Columns.Add(groupname);

            DataGridViewTextBoxColumn compname = new DataGridViewTextBoxColumn();
            compname.Name = "Company";
            compname.DataPropertyName = "Company";
            compname.Width = 0;
            compname.Visible = false;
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
            colStockQty.Name = "ExpDate";
            colStockQty.DataPropertyName = "ExpDate";
            colStockQty.Width = 80;
            colStockQty.ReadOnly = true;
            dtv.Columns.Add(colStockQty);
            dtv.Columns["ExpDate"].DefaultCellStyle.Format = "dd/MM/yyyy";
            //dtv.Columns["StockQty"].DefaultCellStyle.Font = new Font("Garamond", 10, FontStyle.Bold);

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

            DataGridViewTextBoxColumn colConsUnitQty = new DataGridViewTextBoxColumn();
            colConsUnitQty.Name = "ConsUnitQty";
            colConsUnitQty.DataPropertyName = "ConsUnitQty";
            colConsUnitQty.Width = 0;
            colConsUnitQty.Visible = false;
            colConsUnitQty.ReadOnly = true;
            dtv.Columns.Add(colConsUnitQty);

            DataGridViewTextBoxColumn colConsStockQty = new DataGridViewTextBoxColumn();
            colConsStockQty.Name = "ConsStockQty";
            colConsStockQty.DataPropertyName = "ConsStockQty";
            colConsStockQty.Width = 90;
            colConsStockQty.ReadOnly = true;
            dtv.Columns.Add(colConsStockQty);
            //===========================================================================================saif
            DataGridViewTextBoxColumn colEmplID = new DataGridViewTextBoxColumn();
            colEmplID.Name = "EmplID";
            colEmplID.DataPropertyName = "EmplID";
            colEmplID.HeaderText = "Employee";
            colEmplID.Width = 100;
            colEmplID.ReadOnly = true;
            dtv.Columns.Add(colEmplID);



            DataGridViewLinkColumn Deletelink = new DataGridViewLinkColumn();
            Deletelink.UseColumnTextForLinkValue = true;
            Deletelink.HeaderText = "Delete";
            Deletelink.DataPropertyName = "lnkColumn";
            Deletelink.Width = 80;

            Deletelink.Text = "Delete";
            dtv.Columns.Add(Deletelink);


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
            groupname.Name = "Groups";
            groupname.DataPropertyName = "Groups";
            groupname.Width = 200;
            groupname.Visible = true;
            dtv.Columns.Add(groupname);
            DataGridViewTextBoxColumn compname = new DataGridViewTextBoxColumn();
            compname.Name = "Company";
            compname.DataPropertyName = "Company";
            compname.Width = 0;
            compname.Visible = false;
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
            DataGridViewTextBoxColumn colExpDate = new DataGridViewTextBoxColumn();
            colExpDate.Name = "ExpDate";
            colExpDate.DataPropertyName = "ExpDate";
            colExpDate.Width = 90;
            colExpDate.ReadOnly = true;
            dtv.Columns.Add(colExpDate);
            //dtv.Columns["ExpDate"].DefaultCellStyle.ForeColor = Color.Red;
            //dtv.Columns["ExpDate"].DefaultCellStyle.Font = new Font("Garamond", 10, FontStyle.Bold);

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
            colMRRID.Width = 0;
            colMRRID.ReadOnly = true;
            colMRRID.Visible = false;
            dtv.Columns.Add(colMRRID);

            DataGridViewTextBoxColumn colTRRID = new DataGridViewTextBoxColumn();
            colTRRID.Name = "TRRID";
            colTRRID.DataPropertyName = "TRRID";
            colTRRID.Width = 0;
            colTRRID.ReadOnly = true;
            colTRRID.Visible = false;
            dtv.Columns.Add(colTRRID);

            DataGridViewTextBoxColumn colTRRDate = new DataGridViewTextBoxColumn();
            colTRRDate.Name = "TRRDate";
            colTRRDate.DataPropertyName = "TRRDate";
            colTRRDate.Width = 0;
            colTRRDate.ReadOnly = true;
            colTRRDate.Visible = false;
            dtv.Columns.Add(colTRRDate);

            DataGridViewTextBoxColumn colTRRQty = new DataGridViewTextBoxColumn();
            colTRRQty.Name = "TRRQty";
            colTRRQty.DataPropertyName = "TRRQty";
            colTRRQty.Width = 0;
            colTRRQty.ReadOnly = true;
            colTRRQty.Visible = false;
            dtv.Columns.Add(colTRRQty);

            DataGridViewTextBoxColumn colConsUnitName = new DataGridViewTextBoxColumn();
            colConsUnitName.Name = "ConsUnitName";
            colConsUnitName.DataPropertyName = "ConsUnitName";
            colConsUnitName.Width = 130;
            colConsUnitName.ReadOnly = true;
            colConsUnitName.Visible = true;
            dtv.Columns.Add(colConsUnitName);

            //==============================================

            DataGridViewTextBoxColumn colEmpId = new DataGridViewTextBoxColumn();
            colEmpId.Name = "EmpID";
            colEmpId.DataPropertyName = "EmpID";
            colEmpId.HeaderText = "Employee";
            colEmpId.Width = 200;
            colEmpId.ReadOnly = true;
            colEmpId.Visible = true;
            dtv.Columns.Add(colEmpId);

            //==============================================


            DataGridViewTextBoxColumn colConsUnitQty = new DataGridViewTextBoxColumn();
            colConsUnitQty.Name = "ConsUnitQty";
            colConsUnitQty.DataPropertyName = "ConsUnitQty";
            colConsUnitQty.Width = 0;
            colConsUnitQty.ReadOnly = true;
            colConsUnitQty.Visible = false;
            dtv.Columns.Add(colConsUnitQty);

            DataGridViewTextBoxColumn colConsStockQty = new DataGridViewTextBoxColumn();
            colConsStockQty.Name = "ConStockQty";
            colConsStockQty.DataPropertyName = "ConStockQty";
            colConsStockQty.Width = 90;
            colConsStockQty.ReadOnly = true;
            colConsStockQty.Visible = true;
            dtv.Columns.Add(colConsStockQty);

            DataGridViewTextBoxColumn colPurStockQty = new DataGridViewTextBoxColumn();
            colPurStockQty.Name = "PurStockQty";
            colPurStockQty.DataPropertyName = "PurStockQty";
            colPurStockQty.Width = 0;
            colPurStockQty.ReadOnly = true;
            colPurStockQty.Visible = false;
            dtv.Columns.Add(colPurStockQty);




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
            if (dgvIssueDetails.Rows.Count == 0)
            {
                MessageBox.Show("Please Select Item ");
                return;
            }


            //if (string.IsNullOrEmpty(cboSubstore.SelectedText))
            //{
            //    MessageBox.Show("Please Select Store");
            //}


            for (int k = 0; k < dgvIssueDetails.Rows.Count; k++)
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

            //try
            //{

            //    ItemIssueUNI issueObj = this.populateDrugIssue();

            //    string i = invSr.SaveItemIssueDept(issueObj);


            //    if (i == "0")
            //    {
            //        MessageBox.Show(Utility.InsertMsg, Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    }
            //    else
            //    {
            //        MessageBox.Show(Utility.InsertMsg, Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Information);

            //        string firstPart = Utility.GetStringPart(i, "$");
            //        txtIssueID.Text = firstPart;
            //        PrintReport(firstPart);
            //        string secondPart = Utility.GetStringPart(i, "$", true);
            //        dgvIssueDetails.Rows.Clear();
            //        txtEmpId.Text = Utility.UserId;
            //        txtRemarks.Text = string.Empty;

            //        cboDepartmentType.SelectedValue = Utility.UserDepartmentTypeID;
            //        cboDepartmentGroup.SelectedValue = Utility.UserDepartmentGroupID;
            //        cboDepartment.SelectedValue = Utility.UserDepartID;
            //        cboUnit.SelectedValue = Utility.UserUnitID;

            //        cboConsumptionUnit.DisplayMember = "Value";
            //        cboConsumptionUnit.ValueMember = "Key";
            //        cboConsumptionUnit.DataSource = new BindingSource(invSr.GetWhAssDeptUnit(cboDepartmentGroup.SelectedValue.ToString(), cboDepartment.SelectedValue.ToString(), cboUnit.SelectedValue.ToString()), null);

            //        dgvLoadSerialNo.Rows.Clear();

            //        if (secondPart != "0")
            //        {
            //            MessageBox.Show("Complete");
            //        }

            //    }
            //}

            //catch (Exception ex)
            //{
            //    MessageBox.Show(ex.ToString(), Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //}
            try
            {
                
                string prString = "";
                foreach (DataGridViewRow dr in dgvIssueDetails.Rows)
                {
                    string v_cons_pur_qty = Convert.ToString( Convert.ToDouble(dr.Cells[17].Value) / Convert.ToDouble(dr.Cells[23].Value));
                    prString += dr.Cells[1].Value.ToString() + ","

                                  //  + "," + dr.Cells[18].Value.ToString()
                                    + v_cons_pur_qty.ToString()+
                                    "," + dr.Cells[16].Value.ToString()
                                  //  + "," + dr.Cells[4].Value.ToString()
                                     + "," + dr.Cells["EmplID"].Value.ToString();
                    prString += ";";
                }
                //string Priority;
                //if (cboPriority.Text == "Regular")
                //{
                //    Priority = "R";
                //}
                //else
                //{
                //    Priority = "U";
                //}
               
                 //p_str_id in varchar2,
                 //     p_str_type_id in varchar2,
                 //     p_dr_id in varchar2,
                 //     p_issue_type_id in varchar2,
                 //     p_issue_date in date,
                 //     p_cost_center_type_id in varchar2,
                 //     p_cost_center_id in varchar2,
                 //     p_wh_id in varchar2,
                 //     p_hcn in varchar2,
                 //     p_staff_id in varchar2,
                 //     p_dept_grp in varchar2,
                 //     p_dept_id in varchar2,
                 //     p_unit_id in varchar2,
                 //     p_reg_id in varchar2,
                 //     p_room_id in varchar2,
                 //     p_cons_id in varchar2,
                 //     p_trn_type_id in varchar2,
                 //     p_received_by in varchar2,
                 //     p_remarks in varchar2,
                 //     p_issue_details varchar2,
                 //     p_entry_by in varchar2,
                 //     p_comp_id in varchar2,
                 //     p_loc_id in varchar2,
                 //     p_mac_id in varchar2,
                 //     p_trr_id in varchar2
              

                var t = new MyClass().MakeJson(new Dictionary<string, string> { { "tag", "88" }, 
            { "p_str_id", cboSubstore.SelectedValue.ToString()},
               
                { "p_wh_id",cboConsumptionUnit.SelectedValue.ToString() },
              
                { "p_dept_id", cboDepartment.SelectedValue.ToString() },
                { "p_unit_id", cboUnit.SelectedValue.ToString()},
             
                { "p_received_by", txtEmpId.Text.ToString() },
                { "p_remarks", txtRemarks.Text.ToString()}
                ,{ "p_issue_details", prString.ToString() },
                { "p_entry_by", Utility.UserId.ToString() },
              
                { "p_mac_id", Utility.MachineID.ToString() },
                { "p_trr_id", lblTrrId.Text.ToString() }
                });
                if (txtIssueID.Text == string.Empty)
                {
                    var id = new MyClass().GetStatus(new UNISR.WUNIClient ().set(t));
                    if (id == string.Empty) { return; }
                    btnSave.Enabled = false;
                    dgvIssueDetails.Rows.Clear();
                    txtIssueID.Text = id;
               
                    PrintReport(id);

                }
                else
                {
                    MessageBox.Show("Refresh page and tyr again!");
                }






            }
            catch (System.ServiceModel.CommunicationException commp)
            {
                MessageBox.Show(Utility.CommunicationErrorMsg, Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
            oitemissue.TRRID = lblTrrId.Text;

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
                IssueString += dr.Cells[1].Value.ToString()
                                + "," + dr.Cells[3].Value.ToString()
                                + "," + dr.Cells[4].Value.ToString()
                                + "," + dr.Cells[5].Value.ToString()
                                + "," + dr.Cells[6].Value.ToString()
                                + "," + dr.Cells[7].Value.ToString()
                                + "," + dr.Cells[8].Value.ToString()
                                + "," + dr.Cells[9].Value.ToString()
                                + "," + dr.Cells[10].Value.ToString()
                                + "," + dr.Cells[17].Value.ToString()
                                + "," + dr.Cells[17].Value.ToString()
                                + "," + dr.Cells[18].Value.ToString()
                                + "," + dr.Cells[20].Value.ToString()
                                + "," + dr.Cells[21].Value.ToString()
                                + "," + dr.Cells[16].Value.ToString()
                                + "," + dr.Cells[22].Value.ToString()
                                + "," + dr.Cells[23].Value.ToString()
                                + "," + dr.Cells[24].Value.ToString()
                                 + "," + dr.Cells["EmplID"].Value.ToString();
                IssueString += ";";
            }
            oitemissue.IssueDetails = IssueString;

            string assettrackerslno = "";

            foreach (DataGridViewRow sl in dgvLoadSerialNo.Rows)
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
        private void populateItemListSubstore(DataGridView dtv, string storetype, string strid)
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
            dgvStockDetails.Rows.Clear();
            var t = new MyClass().MakeJson(new Dictionary<string, string> { { "tag", "84" }, { "p_str_type_id", storetype },
           { "p_str_id", strid },{ "p_searchname", txtItemID.Text}, { "p_searchtype", intCheck.ToString() } });
            DataTable dt = new DataTable();
            dt = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(new UNISR.WUNIClient ().get(t));
            int i = 0;
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow r in dt.Rows)
                {
                    dgvStockDetails.Rows.Add(1);
                    dgvStockDetails.Rows[i].Cells["ItemID"].Value = r["ItemID"].ToString();
                    dgvStockDetails.Rows[i].Cells["Item"].Value = r["Item"].ToString();
                    dgvStockDetails.Rows[i].Cells["TypeID"].Value = r["TypeID"].ToString();
                    dgvStockDetails.Rows[i].Cells["UnitID"].Value = r["UnitID"].ToString();
                    dgvStockDetails.Rows[i].Cells["GroupID"].Value = r["GroupID"].ToString();
                    dgvStockDetails.Rows[i].Cells["CompanyID"].Value = r["CompanyID"].ToString();
                    dgvStockDetails.Rows[i].Cells["BrandID"].Value = r["BrandID"].ToString();
                    dgvStockDetails.Rows[i].Cells["ModelID"].Value = r["ModelID"].ToString();
                    dgvStockDetails.Rows[i].Cells["StoreTypeID"].Value = r["StoreTypeID"].ToString();
                    dgvStockDetails.Rows[i].Cells["MajorGroup"].Value = r["MajorGroup"].ToString();
                    dgvStockDetails.Rows[i].Cells["Groups"].Value = r["Groups"].ToString();
                    dgvStockDetails.Rows[i].Cells["Company"].Value = r["Company"].ToString();
                    dgvStockDetails.Rows[i].Cells["Brand"].Value = r["Brand"].ToString();
                    dgvStockDetails.Rows[i].Cells["Model"].Value = r["Model"].ToString();
                    dgvStockDetails.Rows[i].Cells["ExpDate"].Value = r["ExpDate"].ToString();
                    dgvStockDetails.Rows[i].Cells["Batch"].Value = r["Batch"].ToString();
                   //  dgvStockDetails.Rows[i].Cells["IssueQty"].Value = "0";
                    dgvStockDetails.Rows[i].Cells["Rate"].Value = r["Rate"].ToString();
                    dgvStockDetails.Rows[i].Cells["Vat"].Value = r["Vat"].ToString();
                    dgvStockDetails.Rows[i].Cells["Disc"].Value = r["Disc"].ToString();
                    dgvStockDetails.Rows[i].Cells["MRRID"].Value = r["MRRID"].ToString();
                    dgvStockDetails.Rows[i].Cells["TRRID"].Value = r["TRRID"].ToString();
                    dgvStockDetails.Rows[i].Cells["TRRDate"].Value = r["TRRDate"].ToString();
                     dgvStockDetails.Rows[i].Cells["TRRQty"].Value = r["TRRQty"].ToString();
                     dgvStockDetails.Rows[i].Cells["ConsUnitName"].Value = r["ConsUnitName"].ToString();
                     dgvStockDetails.Rows[i].Cells["ConsUnitQty"].Value = r["ConsUnitQty"].ToString();
                     dgvStockDetails.Rows[i].Cells["ConStockQty"].Value = r["ConStockQty"].ToString();
                     dgvStockDetails.Rows[i].Cells["PurStockQty"].Value = r["PurStockQty"].ToString();
                     dgvStockDetails.Rows[i].Cells["ConStockQty"].Value = r["ConStockQty"].ToString();
                     dgvStockDetails.Rows[i].Cells["EmpID"].Value = r["EmpID"].ToString();


                    i++;
                }
                this.dgvStockDetails.Focus();
            }
            else
            {
                dgvStockDetails.Visible = false;
                MessageBox.Show("There is no item in this store");
                return;
            }






            //List<ItemMasterUNI> list = new List<ItemMasterUNI>();
            //list.Clear();
            //list.AddRange(invSr.GetItemStockBatchForCons(storetype, strid, txtItemID.Text, intCheck).ToList());

            //if (list.Count > 0)
            //{
            //    dgvStockDetails.DataSource = list.Select(data => new
            //    {
            //        ItemID = data.ID,
            //        Item = data.Name,
            //        TypeID = data.PacketType.ID,
            //        UnitID = data.Units.ID,
            //        GroupID = data.GroupDetails.ID,
            //        CompanyID = data.Company.ID,
            //        BrandID = data.BrandSetup.ID,
            //        ModelID = data.ModelSetup.ID,
            //        StoreTypeID = data.StoreType.strTypeID,
            //        MajorGroup = data.Majorgroup.MajorgrpID,
            //        Group = data.GroupDetails.Name,
            //        Company = data.Company.Name,
            //        Brand = data.BrandSetup.Name,
            //        Model = data.ModelSetup.Name,
            //        ExpDate = data.ExpDate,
            //        Batch = data.BatchID,
            //        IssueQty = 0,
            //        Rate = data.Urate,
            //        Vat = data.VAT,
            //        Disc = data.Discount,
            //        MRRID = data.MRRID,
            //        TRRID = data.TransferReceiveUNI.ID,
            //        TRRDate = data.TransferReceiveUNI.Date,
            //        TRRQty = data.TransferReceiveUNI.TransferRequisitionUNI.TrrQty,
            //        ConsUnitName = data.ConsUnitName,
            //        ConsUnitQty = data.ConsUnitQty,
            //        ConStockQty = data.ConsStock,
            //        PurStockQty = data.purchaseStock,
            //        data.EmpID,
              


            //    }).ToList();
            //    this.dgvStockDetails.Focus();
            //}


            //else
            //{
            //    dgvStockDetails.Visible = false;
            //    MessageBox.Show("There is no item in this store");
            //    return;
            //}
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
                txtGroupName.Text = dgvIssueDetails.CurrentRow.Cells["Groups"].Value.ToString();
                txtQuantity.Text = dgvIssueDetails.CurrentRow.Cells["IssueQty"].Value.ToString();
                txtEmployeeId.Text = dgvIssueDetails.CurrentRow.Cells["EmplID"].Value.ToString();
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
        private bool Checkduplicate(string strSlNo)
        {

            for (int j = 0; j < dgvLoadSerialNo.Rows.Count; j++)
            {
                if (strSlNo == dgvLoadSerialNo.Rows[j].Cells[0].Value)
                {
                    return true;
                }
            }
            return false;

        }

        private void btnAddSerial_Click(object sender, EventArgs e)
        {

            for (int k = 0; k <= dgvIssueDetails.Rows.Count - 1; k++)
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

                    if (Checkduplicate(row.Cells["serialno"].Value.ToString()) == false)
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

            int i = 1, intCount = 0;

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


            if (e.ColumnIndex == 26)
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

            dgvIssueDetails.Rows.Clear();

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
            lblInfo.Text = oEmpMas.FirstName + ' ' + ',' + ' ' + oEmpMas.Department.DepartmentTitle.ToString() + ',' + oEmpMas.DepartmentUnit.UnitId.ToString() + ',' + oEmpMas.Designation.DesignationId.ToString();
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
        private void populateDataToGridForStock(DataGridView dtv, string itemid, string drid, string substore)
        {

            short index = 0;
            dgvStockDetails.Visible = true;
            dgvStockDetails.Rows.Clear();
            List<ItemOrderUNI> list = new List<ItemOrderUNI>();
            list.Clear();
            list.AddRange(invSr.GetItemDetailsBatch(itemid, drid, substore).ToList());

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

            if (e.KeyCode == Keys.Enter && txtItemID.Text != "")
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
            else if (e.KeyCode == Keys.Down)
            {
                if (txtItemID.Text.Length == 0)
                {
                    MessageBox.Show("Please Put a Valid Name", DUtility.Utility.MessageCaptionMsg, MessageBoxButtons.OK);
                    return;
                }
                populateItemListSubstore(dgvStockDetails, cboStoreType.SelectedValue.ToString(), cboSubstore.SelectedValue.ToString());
                dgvStockDetails.Focus();

            }
            else
            {
                dgvStockDetails.Visible = false;
            }
        }
        private void GetStoreType()
        {
            var t = new MyClass().MakeJson(new Dictionary<string, string> { { "tag", "66" }, { "empid", " " } });
            DataTable dt = new DataTable();
            dt = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(new UNISR.WUNIClient().get(t));


            cboStoreType.ValueMember = "STR_TYPE_ID";
            cboStoreType.DisplayMember = "WH_NAME";


            cboStoreType.DataSource = new BindingSource(dt, null);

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
            GetStoreType();
            //cboStoreType.ValueMember = "strTypeID";
            //cboStoreType.DisplayMember = "TypeTitle";
            //cboStoreType.DataSource = new BindingSource(invSr.GetStoreType(), null);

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
                txtGroupName.Text = row.Cells["Groups"].Value.ToString();
                txtMajorGroup.Text = row.Cells["MajorGroup"].Value.ToString();
                txtStoreType.Text = row.Cells["StoreTypeID"].Value.ToString();
                txtExpDate.Text = row.Cells["StockQty"].Value.ToString();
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
                txtGroupName.Text = dtv["Groups", currentRow + 1].Value.ToString();
                txtCompanyName.Text = dtv["Company", currentRow + 1].Value.ToString();
                txtBrandName.Text = dtv["Brand", currentRow + 1].Value.ToString();
                txtModelName.Text = dtv["Model", currentRow + 1].Value.ToString();
                txtStoreType.Text = dtv["StoreTypeID", currentRow + 1].Value.ToString();
                txtMajorGroup.Text = dtv["MajorGroup", currentRow + 1].Value.ToString();
                txtExpDate.Text = dtv["ExpDate", currentRow + 1].Value.ToString();
                txtBatchID.Text = dtv["Batch", currentRow + 1].Value.ToString();
                txtRate.Text = dtv["Rate", currentRow + 1].Value.ToString();
                txtVat.Text = dtv["Vat", currentRow + 1].Value.ToString();
                txtDisc.Text = dtv["Disc", currentRow + 1].Value.ToString();
                txtMRRID.Text = dtv["MRRID", currentRow + 1].Value.ToString();
                txtConsUnitName.Text = dtv["ConsUnitName", currentRow + 1].Value.ToString();
                txtConsUnitQty.Text = dtv["ConsUnitQty", currentRow + 1].Value.ToString();
                txtConStockQty.Text = dtv["ConStockQty", currentRow + 1].Value.ToString();
                txtPurStockQty.Text = dtv["PurStockQty", currentRow + 1].Value.ToString();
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

            //if ((float.Parse(txtQuantity.Text)  % float.Parse(txtConsUnitQty.Text) != 0))
            //{
            //     MessageBox.Show("IssueQty must be multiple of ConsUnitQty");
            //     return;
            //}

            if (float.Parse(txtQuantity.Text) > float.Parse(txtConStockQty.Text))
            {
                MessageBox.Show("IssueQty can not be more than StockQty");
                return;
            }
            for (int j = 0; j < dgvIssueDetails.Rows.Count; j++)
            {

                if (txtItemID.Text == dgvIssueDetails.Rows[j].Cells[1].Value.ToString() && txtBatchID.Text == dgvIssueDetails.Rows[j].Cells[16].Value.ToString() && dgvIssueDetails.Rows[j].Cells["EmplID"].Value.ToString() == txtEmployeeId.Text)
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
            dgvIssueDetails.Rows[i].Cells["Groups"].Value = txtGroupName.Text;
            dgvIssueDetails.Rows[i].Cells["Company"].Value = txtCompanyName.Text;
            dgvIssueDetails.Rows[i].Cells["Brand"].Value = txtBrandName.Text;
            dgvIssueDetails.Rows[i].Cells["Model"].Value = txtModelName.Text;
            dgvIssueDetails.Rows[i].Cells["ExpDate"].Value = txtExpDate.Text;
            dgvIssueDetails.Rows[i].Cells["Batch"].Value = txtBatchID.Text;
            dgvIssueDetails.Rows[i].Cells["IssueQty"].Value = txtQuantity.Text;
            dgvIssueDetails.Rows[i].Cells["Rate"].Value = txtRate.Text;
            dgvIssueDetails.Rows[i].Cells["Vat"].Value = txtVat.Text;
            dgvIssueDetails.Rows[i].Cells["Disc"].Value = txtDisc.Text;
            dgvIssueDetails.Rows[i].Cells["MRRID"].Value = txtMRRID.Text;
            dgvIssueDetails.Rows[i].Cells["ConsUnitQty"].Value = txtConsUnitQty.Text;
            dgvIssueDetails.Rows[i].Cells["ConsStockQty"].Value = txtConStockQty.Text;
            dgvIssueDetails.Rows[i].Cells["EmplID"].Value = txtEmployeeId.Text;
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
                txtGroupName.Text = row.Cells["Groups"].Value.ToString();
                txtCompanyName.Text = row.Cells["Company"].Value.ToString();
                txtBrandName.Text = row.Cells["Brand"].Value.ToString();
                txtModelName.Text = row.Cells["Model"].Value.ToString();
                txtMajorGroup.Text = row.Cells["MajorGroup"].Value.ToString();
                txtStoreType.Text = row.Cells["StoreTypeID"].Value.ToString();
                txtExpDate.Text = row.Cells["ExpDate"].Value.ToString();
                txtBatchID.Text = row.Cells["Batch"].Value.ToString();
                txtRate.Text = row.Cells["Rate"].Value.ToString();
                txtVat.Text = row.Cells["Vat"].Value.ToString();
                txtDisc.Text = row.Cells["Disc"].Value.ToString();
                txtMRRID.Text = row.Cells["MRRID"].Value.ToString();
                txtConsUnitName.Text = row.Cells["ConsUnitName"].Value.ToString();
                txtConsUnitQty.Text = row.Cells["ConsUnitQty"].Value.ToString();
                txtConStockQty.Text = row.Cells["ConStockQty"].Value.ToString();
                txtPurStockQty.Text = row.Cells["PurStockQty"].Value.ToString();
                txtEmployeeId.Text = row.Cells["EmpID"].Value.ToString();
                //labelRate.Text = row.Cells["Rate"].Value.ToString();
                //LabelVat.Text = row.Cells["Vat"].Value.ToString();

                //LabelDiscount.Text = row.Cells["Discount"].Value.ToString();

                lblTrrId.Text = row.Cells["TRRID"].Value.ToString();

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
            txtEmployeeId.Text = string.Empty;
            lblEmpInfo.Text = string.Empty;
        }
        private void txtItemID_TextChanged(object sender, EventArgs e)
        {
            txtItemName.Text = string.Empty;
            txtGroupName.Text = string.Empty;
            txtQuantity.Text = string.Empty;
            txtEmployeeId.Text = string.Empty;
            lblEmpInfo.Text = string.Empty;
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

           // frmDepartmentalConsListUNIF odemandlist = new frmDepartmentalConsListUNIF();
          //  odemandlist.onAddAllButtonClicked = new frmDepartmentalConsListUNIF.AddAllClick(AddDataToReqList);
           // odemandlist.ShowDialog();
           // populateItemIssueDet(dgvIssueDetails, txtIssueID.Text);
        }

        private void cboUnit_SelectedIndexChanged(object sender, EventArgs e)
        {
            cboSubstore.DisplayMember = "Value";
            cboSubstore.ValueMember = "Key";
            cboSubstore.DataSource = new BindingSource(invSr.GetWhAssDeptUnit(cboDepartmentGroup.SelectedValue.ToString(), cboDepartment.SelectedValue.ToString(), cboUnit.SelectedValue.ToString()), null);
        }

        private void ChkSelf_CheckedChanged(object sender, EventArgs e)
        {
            if (ChkSelf.Checked == true)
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

        private void pnlTop_Paint(object sender, PaintEventArgs e)
        {

        }

        private void cboStoreType_SelectedIndexChanged(object sender, EventArgs e)
        {
            dgvIssueDetails.Rows.Clear();
        }

        private void txtEmployeeId_TextChanged(object sender, EventArgs e)
        {
            if (txtEmployeeId.TextLength == 4)
            {
                lblEmpInfo.Visible = true;
                lblEmpInfo.Text = "";
                HrEmployeeMaster oEmpMas = new HrEmployeeMaster();
                oEmpMas = invSr.GetEmpMaster(txtEmployeeId.Text);
                lblEmpInfo.Text = oEmpMas.FirstName + ' ' + ',' + ' ' + oEmpMas.Department.DepartmentTitle.ToString() + ',' +
                    Environment.NewLine + oEmpMas.DepartmentUnit.UnitId.ToString() + ',' + oEmpMas.Designation.DesignationId.ToString();
            }
        }

        private void btnStock_Click(object sender, EventArgs e)
        {
            frmSubstoreStockUNI frm = new frmSubstoreStockUNI(cboSubstore.SelectedValue.ToString());
            frm.ShowDialog();
        }






    }
}
