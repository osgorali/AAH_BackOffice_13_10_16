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
using AH.ModuleController.UNISR;
using AH.ModuleController.UI.UNI.Reports.Viewer;


namespace AH.ModuleController.UI.UNI.Forms
{
    public partial class frmTransferReceiveUNIF : AH.Shared.UI.frmSmartFormStandard
    {
        WUNIClient invSr = new WUNIClient();
        List<TransferRequisitionUNI> list;
        class MyClass
        {
            public string Text { get; set; }
        }
        public frmTransferReceiveUNIF()
        {
            InitializeComponent();
        }

        TreeNode parentNode;
        TreeNode childNode;
        TreeNode scndChild;

        //List<WarehouseConfig> substorelist;
        private void PopulateTreeViewControl()
        {
            //--------------------------------
            var trdate1 = invSr.GetTRInTreeUNI().ToList();
            DataTable dtchildc = new DataTable();
            dtchildc.Columns.Add("EntryDate", typeof(string));
            dtchildc.Columns.Add("TRID", typeof(string));
            dtchildc.Columns.Add("ToStoreName", typeof(string));
            dtchildc.Columns.Add("ToStoreID", typeof(string));
            foreach (var str in trdate1)
            {
                DataRow row = dtchildc.NewRow();

                row["EntryDate"] = str.EntryDate.ToShortDateString();
                row["TRID"] = str.TRID;
                row["ToStoreName"] = str.ToStoreName;
                row["ToStoreID"] = str.ToStoreID;
                dtchildc.Rows.Add(row);
            }




            string x = ""; string y = ""; string z = "";
            foreach (DataRow row in dtchildc.Rows)
            {
                if (x == row["ToStoreName"].ToString())
                {
                    continue;
                }
                else
                {
                    parentNode = new TreeNode(row["ToStoreName"].ToString() + "[" + row["ToStoreID"].ToString() + "]");
                    trList.Nodes.Add(parentNode);
                    int startIndex = parentNode.Text.IndexOf("[");
                    List<MyClass> lst = (from f in dtchildc.AsEnumerable()
                                         where f.Field<string>("ToStoreID").ToString() == parentNode.Text.Substring(startIndex + 1, 4)
                                         select new MyClass { Text = f.Field<string>("EntryDate") }).Distinct().ToList();
                    foreach (MyClass row1 in lst)
                    {
                        if (y == row1.Text)
                        {
                            continue;
                        }
                        else
                        {
                            childNode = parentNode.Nodes.Add(row1.Text);

                            List<MyClass> trid = (from f in dtchildc.AsEnumerable()
                                                  where f.Field<string>("ToStoreID").ToString() == parentNode.Text.Substring(startIndex + 1, 4) && f.Field<string>("EntryDate").ToString() == childNode.Text
                                                  select new MyClass { Text = f.Field<string>("TRID") }).Distinct().ToList();
                            foreach (var transferid in trid)
                            {
                                if (z == transferid.Text)
                                {
                                    continue;
                                }
                                else
                                {
                                    scndChild = childNode.Nodes.Add(transferid.Text);

                                }
                                z = transferid.Text;
                            }
                            childNode.Collapse();
                        }
                        y = row1.Text;

                    }
                    parentNode.Collapse();
                }
                x = row["ToStoreName"].ToString();


            }
            //---------------------------------------------------------
            //substorelist = invSr.GetWarehouseTypewise("0", "1").ToList();

            //foreach (WarehouseConfig ostore in substorelist)
            //{
            //    // parentNode = new TreeNode(ostore.WhName + "[" + ostore.Whid + "]");
            //    parentNode = new TreeNode(ostore.WhName);
            //    trList.Nodes.Add(parentNode);
            //    List<TransferRequisitionUNI> trdate = invSr.GetTRDATE(ostore.Whid).ToList();
            //    foreach (TransferRequisitionUNI transfer in trdate)
            //    {
            //        childNode = parentNode.Nodes.Add(transfer.RequisitionDate.ToShortDateString());

            //        //string str = e.Node.Text.Substring(startIndex + 1, 4);
            //        //string dtt = trList.Nodes[e.Node.Index].Nodes[iParent].Text;
            //        List<TransferRequisitionUNI> trid = invSr.GetTRID(ostore.Whid, childNode.Text).ToList();
            //        foreach (var transferid in trid)
            //        {
            //            scndChild = childNode.Nodes.Add(transferid.ID);

            //        }
            //        childNode.Collapse();


            //    }
            //    parentNode.Collapse();
            //}

            //---------------------------------
          

        }


        private void frmTransferReceive_Load(object sender, EventArgs e)
        {
            PopulateTreeViewControl();






            //txtPharmacy.DataBindings.Clear();

            //txtPharmacy.DataBindings.Add("Text", phrSr.GetUserByID(Utility.UserId).ToList(), "Warehouse.TypeID");
            FormatGridProd(dgvTRDetails);
            FormatGridProd(dgvStockDetails);
            FormatGridProd(dgvTransferReceive);
            dgvTRDetails.Columns["StoreID"].Visible = false;
            dgvTRDetails.Columns["Rate"].Visible = false;
            dgvTRDetails.Columns["SlRate"].Visible = false;
            dgvTRDetails.Columns["Vat"].Visible = false;
            dgvTRDetails.Columns["Disc"].Visible = false;
            dgvTRDetails.Columns["MRRID"].Visible = false;
            dgvTRDetails.Columns["BatchID"].Visible = false;
            dgvTRDetails.Columns["ExpireDate"].Visible = false;
            dgvTRDetails.Columns["checkBoxColumn"].Visible = false;
            dgvTRDetails.Columns["StockQty"].Visible = false;
            dgvTRDetails.Columns["checkBoxColumn"].Visible = false;
            dgvTRDetails.Columns["lnkColumn"].Visible = false;
            dgvTransferReceive.Columns["TrrQty"].ReadOnly = true;
            dgvStockDetails.Columns["StoreID"].Visible = false;
            grpStockDet.Visible = false;
            dgvStockDetails.Visible = false;
            btnAddItems.Visible = false;
            btnCloseStockDetails.Visible = false;

        }
        private void FormatGridProd(DataGridView dtv)
        {

            dtv.AutoGenerateColumns = false;
            //dtv.EditMode = DataGridViewEditMode.EditOnKeystroke;
            //dtv.Location = new Point(lvPurchaseOrder.Location.X, lvPurchaseOrder.Location.Y);

            DataGridViewTextBoxColumn colTrId = new DataGridViewTextBoxColumn();
            colTrId.Name = "TRID";
            colTrId.DataPropertyName = "TRID";
            colTrId.Width = 80;
            colTrId.Visible = true;
            dtv.Columns.Add(colTrId);

            DataGridViewTextBoxColumn colDrugId = new DataGridViewTextBoxColumn();
            colDrugId.Name = "ITEMID";
            colDrugId.DataPropertyName = "ITEMID";
            colDrugId.Width = 60;
            colDrugId.Visible = true;
            dtv.Columns.Add(colDrugId);
            DataGridViewTextBoxColumn colDrugTitle = new DataGridViewTextBoxColumn();
            colDrugTitle.Name = "ItemName";
            colDrugTitle.DataPropertyName = "ITEMNAME";
            colDrugTitle.Width = 210;
            colDrugTitle.ReadOnly = true;
            colDrugTitle.Visible = true;
            dtv.Columns.Add(colDrugTitle);

            DataGridViewTextBoxColumn colTypeID = new DataGridViewTextBoxColumn();
            colTypeID.Name = "TYPEID";
            colTypeID.DataPropertyName = "TYPEID";
            colTypeID.Width = 0;
            colTypeID.Visible = false;
            dtv.Columns.Add(colTypeID);

            DataGridViewTextBoxColumn colUnitID = new DataGridViewTextBoxColumn();
            colUnitID.Name = "UNITID";
            colUnitID.DataPropertyName = "UNITID";
            colUnitID.Width = 0;
            colUnitID.Visible = false;
            dtv.Columns.Add(colUnitID);

            DataGridViewTextBoxColumn colGroupID = new DataGridViewTextBoxColumn();
            colGroupID.Name = "GROUPID";
            colGroupID.DataPropertyName = "GROUPID";
            colGroupID.Width = 0;
            colGroupID.Visible = false;
            dtv.Columns.Add(colGroupID);

            DataGridViewTextBoxColumn colCompanyID = new DataGridViewTextBoxColumn();
            colCompanyID.Name = "COMPANYID";
            colCompanyID.DataPropertyName = "COMPANYID";
            colCompanyID.Width = 0;
            colCompanyID.Visible = false;
            dtv.Columns.Add(colCompanyID);

            DataGridViewTextBoxColumn colBrandID = new DataGridViewTextBoxColumn();
            colBrandID.Name = "BrandID";
            colBrandID.DataPropertyName = "BrandID";
            colBrandID.Width = 0;
            colBrandID.Visible = false;
            dtv.Columns.Add(colBrandID);

            DataGridViewTextBoxColumn colModelID = new DataGridViewTextBoxColumn();
            colModelID.Name = "ModelID";
            colModelID.DataPropertyName = "ModelID";
            colModelID.Width = 0;
            colModelID.Visible = false;
            dtv.Columns.Add(colModelID);

            DataGridViewTextBoxColumn colStoreTypeID = new DataGridViewTextBoxColumn();
            colStoreTypeID.Name = "StoreTypeID";
            colStoreTypeID.DataPropertyName = "StoreTypeID";
            colStoreTypeID.Width = 0;
            colStoreTypeID.Visible = false;
            dtv.Columns.Add(colStoreTypeID);

            DataGridViewTextBoxColumn colMajorGroupID = new DataGridViewTextBoxColumn();
            colMajorGroupID.Name = "MajorGroupID";
            colMajorGroupID.DataPropertyName = "MajorGroupID";
            colMajorGroupID.Width = 0;
            colMajorGroupID.Visible = false;
            dtv.Columns.Add(colMajorGroupID);

            DataGridViewTextBoxColumn colCompanyTitle = new DataGridViewTextBoxColumn();
            colCompanyTitle.Name = "Company";
            colCompanyTitle.DataPropertyName = "COMPANYNAME";
            colCompanyTitle.Width = 200;
            colCompanyTitle.Visible = true;
            colCompanyTitle.ReadOnly = true;
            dtv.Columns.Add(colCompanyTitle);

            DataGridViewTextBoxColumn colGroupTitle = new DataGridViewTextBoxColumn();
            colGroupTitle.Name = "Generic Name";
            colGroupTitle.DataPropertyName = "GROUPNAME";
            colGroupTitle.Width = 230;
            colGroupTitle.Visible = true;
            colGroupTitle.ReadOnly = true;
            dtv.Columns.Add(colGroupTitle);

            DataGridViewTextBoxColumn colUnitName = new DataGridViewTextBoxColumn();
            colUnitName.Name = "Unit";
            colUnitName.DataPropertyName = "UNITNAME";
            colUnitName.Width = 0;
            colUnitName.Visible = false;
            colUnitName.ReadOnly = true;
            dtv.Columns.Add(colUnitName);

            DataGridViewTextBoxColumn colPackName = new DataGridViewTextBoxColumn();
            colPackName.Name = "Unit Pack";
            colPackName.DataPropertyName = "PACKNAME";
            colPackName.Width = 0;
            colPackName.Visible = false;
            colPackName.ReadOnly = true;
            dtv.Columns.Add(colPackName);

            DataGridViewTextBoxColumn colpharmacyid = new DataGridViewTextBoxColumn();
            colpharmacyid.Name = "StoreID";
            colpharmacyid.DataPropertyName = "StoreID";
            colpharmacyid.Width = 0;
            colpharmacyid.Visible = false;
            dtv.Columns.Add(colpharmacyid);

            DataGridViewTextBoxColumn colreqqty = new DataGridViewTextBoxColumn();
            colreqqty.Name = "ReqQty";
            colreqqty.DataPropertyName = "ReqQty";
            colreqqty.Width = 60;
            colreqqty.ReadOnly = true;
            dtv.Columns.Add(colreqqty);

            DataGridViewTextBoxColumn coltrrqty = new DataGridViewTextBoxColumn();
            coltrrqty.Name = "TrrQty";
            coltrrqty.DataPropertyName = "TrrQty";
            coltrrqty.Width = 60;
            coltrrqty.ReadOnly = false;
            coltrrqty.DefaultCellStyle.Format = "0.00##";
            dtv.Columns.Add(coltrrqty);

            DataGridViewTextBoxColumn colUrate = new DataGridViewTextBoxColumn();
            colUrate.Name = "Rate";
            colUrate.DataPropertyName = "Rate";
            colUrate.Width = 0;
            colUrate.Visible = false;
            colUrate.DefaultCellStyle.Format = "0.00##";
            dtv.Columns.Add(colUrate);

            DataGridViewTextBoxColumn colSlrate = new DataGridViewTextBoxColumn();
            colSlrate.Name = "SlRate";
            colSlrate.DataPropertyName = "SlRate";
            colSlrate.Width = 0;
            colSlrate.Visible = false;
            dtv.Columns.Add(colSlrate);

            DataGridViewTextBoxColumn colvat = new DataGridViewTextBoxColumn();
            colvat.Name = "Vat";
            colvat.DataPropertyName = "Vat";
            colvat.Width = 0;
            colvat.Visible = false;
            dtv.Columns.Add(colvat);

            DataGridViewTextBoxColumn colDiscount = new DataGridViewTextBoxColumn();
            colDiscount.Name = "Disc";
            colDiscount.DataPropertyName = "Disc";
            colDiscount.Width = 0;
            colDiscount.Visible = false;
            dtv.Columns.Add(colDiscount);

            DataGridViewTextBoxColumn colMrrID = new DataGridViewTextBoxColumn();
            colMrrID.Name = "MRRID";
            colMrrID.DataPropertyName = "MRRID";
            colMrrID.Width = 70;
            colMrrID.Visible = true;
            dtv.Columns.Add(colMrrID);

            DataGridViewTextBoxColumn colBatchID = new DataGridViewTextBoxColumn();
            colBatchID.Name = "BatchID";
            colBatchID.DataPropertyName = "BatchID";
            colBatchID.Width = 80;
            colBatchID.ReadOnly = true;
            colBatchID.Visible = true;
            dtv.Columns.Add(colBatchID);

            DataGridViewTextBoxColumn colExpDate = new DataGridViewTextBoxColumn();
            colExpDate.Name = "ExpireDate";
            colExpDate.DataPropertyName = "ExpireDate";
            colExpDate.Width = 0;
            colExpDate.Visible = false;
            dtv.Columns.Add(colExpDate);

            DataGridViewTextBoxColumn colstockqty = new DataGridViewTextBoxColumn();
            colstockqty.Name = "StockQty";
            colstockqty.DataPropertyName = "StockQty";
            colstockqty.Width = 60;
            colstockqty.Visible = true;
            colstockqty.ReadOnly = true;
            dtv.Columns.Add(colstockqty);

            DataGridViewTextBoxColumn colPriority = new DataGridViewTextBoxColumn();
            colPriority.Name = "Priority";
            colPriority.DataPropertyName = "Priority";
            colPriority.Width = 60;
            colPriority.Visible = true;
            colPriority.ReadOnly = true;
            dtv.Columns.Add(colPriority);

            DataGridViewTextBoxColumn colEmp = new DataGridViewTextBoxColumn();//27
            colEmp.Name = "ConsumEmp";
            colEmp.HeaderText = "Consumer Employee";
            colEmp.DataPropertyName = "ConsumEmp";
            colEmp.Width = 150;
            colEmp.Visible = true;
            colEmp.ReadOnly = true;
            dtv.Columns.Add(colEmp);

            //DataGridViewLinkColumn colEmp = new DataGridViewLinkColumn();
            //colEmp.UseColumnTextForLinkValue = true;
            //colEmp.HeaderText = "Consumer Employee";
            //colEmp.DataPropertyName = "ConsumEmp";
            //colEmp.Name = "ConsumEmp";
            //colEmp.Width = 150;
            ////Deletelink.LinkBehavior = LinkBehavior.SystemDefault;
            ////Deletelink.Text = "Delete";
            //dtv.Columns.Add(colEmp);

            DataGridViewCheckBoxColumn checkBoxColumn = new DataGridViewCheckBoxColumn();
            checkBoxColumn.HeaderText = "";
            checkBoxColumn.Width = 27;
            checkBoxColumn.Visible = true;
            checkBoxColumn.Name = "checkBoxColumn";
            dtv.Columns.Insert(28, checkBoxColumn);


            DataGridViewLinkColumn Deletelink = new DataGridViewLinkColumn();
            Deletelink.UseColumnTextForLinkValue = true;
            Deletelink.HeaderText = "Delete";
            Deletelink.DataPropertyName = "lnkColumn";
            Deletelink.Name = "lnkColumn";
            Deletelink.Width = 60;
            //Deletelink.LinkBehavior = LinkBehavior.SystemDefault;
            Deletelink.Text = "Delete";
            dtv.Columns.Add(Deletelink);





        }




        private DataGridViewCellStyle GetHyperLinkStyleForGridCell(DataGridView dgv, string colname)
        {
            // Set the Font and Uderline into the Content of the grid cell .  
            {
                // DataGridViewCellStyle l_objDGVCS = new DataGridViewCellStyle();
                DataGridViewCellStyle l_objDGVCS = dgv.Columns[colname].DefaultCellStyle;
                System.Drawing.Font l_objFont = new System.Drawing.Font(FontFamily.GenericSansSerif, 8, FontStyle.Underline);
                l_objDGVCS.Font = l_objFont;
                l_objDGVCS.ForeColor = Color.Blue;
                return l_objDGVCS;
            }
        }






        private void populateDataToGridDrug(DataGridView dtv, string trid)
        {

            short index = 0;
            dgvTRDetails.Rows.Clear();
            dgvTRDetails.Visible = true;
            list = new List<TransferRequisitionUNI>();
            list.Clear();
            list.AddRange(invSr.GetTRDetails(trid).ToList());

            foreach (TransferRequisitionUNI data in list)
            {
                string[] row = new string[] { data.ID,
                                              data.ItemMasterUNI.ID,
                                              data.ItemMasterUNI.Name,
                                              data.ItemMasterUNI.PacketType.ID,
                                              data.ItemMasterUNI.Units.ID,
                                              data.ItemMasterUNI.GroupDetails.ID,
                                              data.ItemMasterUNI.Company.ID,
                                              data.ItemMasterUNI.BrandSetup.ID,
                                              data.ItemMasterUNI.ModelSetup.ID,
                                              data.ItemMasterUNI.StoreType.strTypeID,
                                              data.ItemMasterUNI.Majorgroup.MajorgrpID,
                                              data.ItemMasterUNI.Company.Name,
                                              data.ItemMasterUNI.GroupDetails.Name,
                                              data.ItemMasterUNI.Units.Name,
                                              data.ItemMasterUNI.PacketType.Name,
                                              data.Warehouse.TypeID,
                                              data.TrQty.ToString(),
                                              data.TrrQty.ToString(),
                                              "0",
                                              "0",
                                              "0",
                                              "0",
                                              "0",
                                              "0",
                                              "0",
                                              "0",
                                              data.PriorityTypeSCM.TypeTitle,
                                              data.EmpID
                };
                AddRowsToCollection(dgvTRDetails, row, index);
                index++;
            }
        }
        private void AddRowsToCollection(DataGridView dtv, string[] row, short index)
        {
            dtv.Rows.Insert(index, row);
        }

        private void trList_AfterSelect(object sender, TreeViewEventArgs e)
        {
            //string strPRID = trList.SelectedNode.Text;
            txtTRID.Text = trList.SelectedNode.Text;

            populateDataToGridDrug(dgvTRDetails, txtTRID.Text);
            //========================================================================
            GetHyperLinkStyleForGridCell(dgvTRDetails, "ConsumEmp");
            //========================================================================
            txtfromStoreLocation.DataBindings.Clear();
            txttoStoreLocation.DataBindings.Clear();
            txtFromPhar.DataBindings.Clear();
            txtToPhar.DataBindings.Clear();
            txtfromStoreLocation.DataBindings.Add("Text", invSr.GetTRDetails(txtTRID.Text).ToList(), "Warehouse.TypeID");
            txtFromPhar.DataBindings.Add("Text", invSr.GetTRDetails(txtTRID.Text).ToList(), "Warehouse.TypeName");
            txttoStoreLocation.DataBindings.Add("Text", invSr.GetTRDetails(txtTRID.Text).ToList(), "Warehouse.ToTypeID");
            txtToPhar.DataBindings.Add("Text", invSr.GetTRDetails(txtTRID.Text).ToList(), "Warehouse.ToTypeName");

            btnSave.Enabled = true;
            //===================================================
            grpStockDet.Visible = false;
            pnlConsumEmpInfo.Visible = false;
            btnAddItems.Visible = false;
            btnCloseStockDetails.Visible = false;

            if (dgvTransferReceive.Rows.Count > 0)
            {


                for (int i = 0; i < dgvTransferReceive.Rows.Count; i++)
                {
                    dgvTransferReceive.Rows.RemoveAt(i);
                    i--;
                }
            }
            //===================================================

        }

        private void dgvTRDetails_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //string i = dgvDemandReq.CurrentRow.Cells[0].Value.ToString();
            //frmItemDetailsByBatch oitmdet = new frmItemDetailsByBatch(i);
            //oitmdet.ShowDialog();
            grpStockDet.Visible = true;
            btnAddItems.Visible = true;
            btnCloseStockDetails.Visible = true;
            grpStockDet.Height = 200;
            grpStockDet.Width = 1070;
            dgvStockDetails.Height = 170;
            dgvStockDetails.Width = 940;
            populateDataToGridForStock(dgvStockDetails, dgvTRDetails.CurrentRow.Cells[0].Value.ToString(), dgvTRDetails.CurrentRow.Cells[1].Value.ToString(), dgvTRDetails.CurrentRow.Cells[15].Value.ToString(), dgvTRDetails.CurrentRow.Cells["ConsumEmp"].Value.ToString(), dgvTRDetails.CurrentRow.Cells[26].Value.ToString());//saif
            txtTrrQty.Text = dgvTRDetails.CurrentRow.Cells[17].Value.ToString();
            btnAddItems.Location = new Point(grpStockDet.Location.X + 960, grpStockDet.Location.Y + 12);
            btnCloseStockDetails.Location = new Point(grpStockDet.Location.X + 960, grpStockDet.Location.Y + 40);
            dgvStockDetails.Columns["StoreID"].Visible = false;
            dgvStockDetails.Columns["Rate"].Visible = false;
            dgvStockDetails.Columns["SlRate"].Visible = false;
            dgvStockDetails.Columns["Vat"].Visible = false;
            dgvStockDetails.Columns["Disc"].Visible = false;
            dgvStockDetails.Columns["MRRID"].Visible = false;
            dgvStockDetails.Columns["Company"].Visible = false;
            dgvStockDetails.Columns["Priority"].Visible = false;
            dgvStockDetails.Columns["lnkColumn"].Visible = false;
            LoadListDataGrid();
            //========================================================================
            GetHyperLinkStyleForGridCell(dgvStockDetails, "ConsumEmp");
            //========================================================================

            if (dgvTRDetails.Columns[e.ColumnIndex].Name == "ConsumEmp")
            {
                pnlConsumEmpInfo.Visible = true;
                lblEmpID.Text = dgvTRDetails.CurrentRow.Cells["ConsumEmp"].Value.ToString();
                EmpInfo();

                //==========================================================================================
            }
            else
            {
                pnlConsumEmpInfo.Visible = false;
            }
        }

        private void EmpInfo()
        {
            if (lblEmpID.Text.Length == 4)
            {
                lblEmpInfo.Visible = true;
                lblEmpInfo.Text = "";
                HrEmployeeMaster oEmpMas = new HrEmployeeMaster();
                oEmpMas = invSr.GetEmpMaster(lblEmpID.Text);
                lblEmpInfo.Text = oEmpMas.FirstName + ' ' + ',' + ' ' + oEmpMas.Department.DepartmentTitle.ToString() + ',' +
                    Environment.NewLine + oEmpMas.DepartmentUnit.UnitId.ToString() + ',' + oEmpMas.Designation.DesignationId.ToString();

                var data = invSr.GetConsumerEmpInfoUNI(lblEmpID.Text).ToList();
                var dt = (from f in data select new { Requisition = f.TR_ID, Reciept = f.TRR_ID, Item = f.PROD_NAME, Quantity = f.ISSUED_QUANTITY, Date = f.ISSUE_DATE, Is_consumed = f.IS_CONSUMED, Is_Emp_Rec = f.IS_REC_BY_EMP }).ToList();
                dgvEmpConsumpInfo.DataSource = dt.ToList();
            }
        }
        private void LoadListDataGrid()
        {
            if (dgvTRDetails.CurrentRow.Cells[25].Value.ToString() != "0")
            {
                txtPR.DataBindings.Clear();
                txtPO.DataBindings.Clear();
                txtGRN.DataBindings.Clear();
                txtTransNo.DataBindings.Clear();
                txtChallanNo.DataBindings.Clear();
                txtChallanDate.DataBindings.Clear();
                txtPR.DataBindings.Add("Text", invSr.GetItemDetBatchTransfer(dgvTRDetails.CurrentRow.Cells[0].Value.ToString(), dgvTRDetails.CurrentRow.Cells[1].Value.ToString(), dgvTRDetails.CurrentRow.Cells[15].Value.ToString(), dgvTRDetails.CurrentRow.Cells["ConsumEmp"].Value.ToString()).ToList(), "PurchaseOrder.PurchaseRequisition.ID");
                txtPO.DataBindings.Add("Text", invSr.GetItemDetBatchTransfer(dgvTRDetails.CurrentRow.Cells[0].Value.ToString(), dgvTRDetails.CurrentRow.Cells[1].Value.ToString(), dgvTRDetails.CurrentRow.Cells[15].Value.ToString(), dgvTRDetails.CurrentRow.Cells["ConsumEmp"].Value.ToString()).ToList(), "PurchaseOrder.ID");
                txtGRN.DataBindings.Add("Text", invSr.GetItemDetBatchTransfer(dgvTRDetails.CurrentRow.Cells[0].Value.ToString(), dgvTRDetails.CurrentRow.Cells[1].Value.ToString(), dgvTRDetails.CurrentRow.Cells[15].Value.ToString(), dgvTRDetails.CurrentRow.Cells["ConsumEmp"].Value.ToString()).ToList(), "ID");
                txtTransNo.DataBindings.Add("Text", invSr.GetItemDetBatchTransfer(dgvTRDetails.CurrentRow.Cells[0].Value.ToString(), dgvTRDetails.CurrentRow.Cells[1].Value.ToString(), dgvTRDetails.CurrentRow.Cells[15].Value.ToString(), dgvTRDetails.CurrentRow.Cells["ConsumEmp"].Value.ToString()).ToList(), "TransactionType");
                txtChallanNo.DataBindings.Add("Text", invSr.GetItemDetBatchTransfer(dgvTRDetails.CurrentRow.Cells[0].Value.ToString(), dgvTRDetails.CurrentRow.Cells[1].Value.ToString(), dgvTRDetails.CurrentRow.Cells[15].Value.ToString(), dgvTRDetails.CurrentRow.Cells["ConsumEmp"].Value.ToString()).ToList(), "ChallanNo");
                txtChallanDate.DataBindings.Add("Text", invSr.GetItemDetBatchTransfer(dgvTRDetails.CurrentRow.Cells[0].Value.ToString(), dgvTRDetails.CurrentRow.Cells[1].Value.ToString(), dgvTRDetails.CurrentRow.Cells[15].Value.ToString(), dgvTRDetails.CurrentRow.Cells["ConsumEmp"].Value.ToString()).ToList(), "ChallanDate");
            }
        }
        private void populateDataToGridForStock(DataGridView dtv, string trid, string itemid, string storeid, string emp_id, string prioritylevel)//saif
        {

            short index = 0;
            dgvStockDetails.Visible = true;
            dgvStockDetails.Rows.Clear();
            List<MaterialReceiveUNI> list = new List<MaterialReceiveUNI>();
            list.Clear();
            list.AddRange(invSr.GetItemDetBatchTransfer(trid, itemid, storeid, emp_id).ToList());//saif

            foreach (MaterialReceiveUNI data in list)
            {
                string[] row = new string[] { "",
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
                                              data.ItemOrderUNI.ItemMasterUNI.Company.Name,
                                              data.ItemOrderUNI.ItemMasterUNI.GroupDetails.Name,
                                              data.ItemOrderUNI.ItemMasterUNI.Units.Name,
                                              data.ItemOrderUNI.ItemMasterUNI.PacketType.Name,   
                                              "",
                                              data.PurchaseOrder.PurchaseRequisition.RequisitionQty.ToString(),
                                              "0",                                               
                                              data.ItemOrderUNI.Rate.ToString(),
                                              data.ItemOrderUNI.SlRate.ToString(),
                                              data.ItemOrderUNI.VAT.ToString(),
                                              data.ItemOrderUNI.Discount.ToString(),
                                              data.ID,
                                              data.BatchID,
                                              data.ExpDate.ToString("dd/MM/yyyy"),
                                              data.StockQty.ToString(),
                                              prioritylevel,
                                              data.EmpID
                                           
                                              //data.MRRID,
                                              //data.ExpireDate.ToString("dd/MM/yyyy")
                                              
            };
                AddRowsToCollection(dgvStockDetails, row, index);
                index++;

            }
            dgvStockDetails.Columns[0].Visible = false;
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {


        }

        private void btnCloseStockDetails_Click(object sender, EventArgs e)
        {
            grpStockDet.Visible = false;
            dgvStockDetails.Visible = false;
            btnAddItems.Visible = false;
            btnCloseStockDetails.Visible = false;
        }

        private void btnAddItems_Click(object sender, EventArgs e)
        {

            foreach (DataGridViewRow row in dgvStockDetails.Rows)
            {

                float sum = 0;
                bool isSelected = Convert.ToBoolean(row.Cells["checkBoxColumn"].Value);
                if (isSelected)
                {
                    for (int i = 0; i < dgvStockDetails.Rows.Count; i++)
                    {

                        if (Convert.ToBoolean(dgvStockDetails.Rows[i].Cells["checkBoxColumn"].Value) == true)
                        {
                            sum += float.Parse(dgvStockDetails.Rows[i].Cells["TrrQty"].Value.ToString());

                            txtSumTrrQty.Text = sum.ToString();
                            //sum += float.Parse(dgvStockDetails.Rows[i].Cells["IssueQty"].Value.ToString());

                            //lblTotalReq.Text = sum.ToString();
                            //if (float.Parse(lblTotalReq.Text.ToString()) > float.Parse(dgvStockDetails.Rows[i].Cells["ReqQty"].Value.ToString()))
                            //{
                            //    MessageBox.Show("IssueQty cann't be more than ReqQty");
                            //    return;
                            //}
                            if (float.Parse(dgvStockDetails.Rows[i].Cells["StockQty"].Value.ToString()) == 0)
                            {
                                MessageBox.Show("Stock is Empty");
                                return;
                            }
                            if (float.Parse(dgvStockDetails.Rows[i].Cells["TrrQty"].Value.ToString()) > float.Parse(dgvStockDetails.Rows[i].Cells["StockQty"].Value.ToString()))
                            {
                                MessageBox.Show("IssueQty cann't be more than StockQty");
                                return;
                            }
                            if (float.Parse(dgvStockDetails.Rows[i].Cells["TrrQty"].Value.ToString()) == 0)
                            {
                                MessageBox.Show("TrrQty can not be zero");
                                return;
                            }

                            if (float.Parse(txtSumTrrQty.Text) > float.Parse(txtTrrQty.Text))
                            {
                                MessageBox.Show("TrrQty cann't be more than RemQty");
                                return;
                            }
                            //if (float.Parse(dgvStockDetails.Rows[i].Cells["IssueQty"].Value.ToString()) > float.Parse(dgvStockDetails.Rows[i].Cells["RemCalc"].Value.ToString()))
                            //{
                            //    MessageBox.Show("IssueQty cann't be more than PendingReqQty");
                            //    return;
                            //}
                        }
                    }
                    for (int j = 0; j < dgvTransferReceive.Rows.Count; j++)
                    {
                        if (row.Cells[1].Value.ToString() == dgvTransferReceive.Rows[j].Cells[1].Value.ToString() && row.Cells[23].Value.ToString() == dgvTransferReceive.Rows[j].Cells[23].Value.ToString() && row.Cells["ConsumEmp"].Value.ToString() == dgvTransferReceive.Rows[j].Cells["ConsumEmp"].Value.ToString())
                        {
                            MessageBox.Show("This Item is Duplicate");
                            grpStockDet.Visible = false;
                            btnAddItems.Visible = false;
                            btnCloseStockDetails.Visible = false;
                            return;

                        }

                    }
                    for (int m = 0; m < dgvTRDetails.Rows.Count; m++)
                    {
                        if (float.Parse(row.Cells["TrrQty"].Value.ToString()) > float.Parse(dgvTRDetails.CurrentRow.Cells["TrrQty"].Value.ToString()))
                        {
                            MessageBox.Show("TrrQty can not be more than RemQty");
                            return;
                        }
                    }
                    dgvTransferReceive.Rows.Add(row.Cells[0].Value.ToString(),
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
                                             row.Cells[24].Value.ToString(),
                                             row.Cells[25].Value.ToString(),
                                             row.Cells[26].Value.ToString(),
                                             row.Cells[27].Value.ToString(),
                                             row.Cells[28].Value.ToString(),
                                             row.Cells[29].Value.ToString()
                                         );
                    dgvTransferReceive.Columns["checkBoxColumn"].Visible = false;
                    dgvTransferReceive.Columns["TRID"].Visible = false;
                    dgvTransferReceive.Columns["StoreID"].Visible = false;
                    dgvTransferReceive.Columns["Rate"].Visible = false;
                    dgvTransferReceive.Columns["SlRate"].Visible = false;
                    dgvTransferReceive.Columns["MRRID"].Visible = false;
                    dgvTransferReceive.Columns["StockQty"].Visible = false;
                    dgvTransferReceive.Columns["Priority"].Visible = false;

                    this.dgvTransferReceive.Focus();

                    //========================================================================
                    GetHyperLinkStyleForGridCell(dgvTransferReceive, "ConsumEmp");
                    //========================================================================
                }
            }
            //dgvIssueDetails.Columns["ReqQty"].HeaderText = "IssueQty";
            //for (int i = 0; i < dgvIssueDetails.Rows.Count; i++)
            //{
            //    dgvIssueDetails.Rows[i].Cells[19].Value = float.Parse(dgvIssueDetails.Rows[i].Cells[15].Value.ToString()) * float.Parse(dgvIssueDetails.Rows[i].Cells[18].Value.ToString());
            //    dgvIssueDetails.Rows[i].Cells[22].Value = float.Parse(dgvIssueDetails.Rows[i].Cells[15].Value.ToString()) * float.Parse(dgvIssueDetails.Rows[i].Cells[18].Value.ToString()) + float.Parse(dgvIssueDetails.Rows[i].Cells[20].Value.ToString()) - float.Parse(dgvIssueDetails.Rows[i].Cells[21].Value.ToString());
            //}
            grpStockDet.Visible = false;
            btnAddItems.Visible = false;
            btnCloseStockDetails.Visible = false;
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {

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
            if (dgvTransferReceive.Rows.Count == 0)
            {
                MessageBox.Show("Please Select Item ");
                return;
            }


            try
            {

                TransferReceiveUNI issueObj = this.populateTransferReceive();

                string i = invSr.SaveTransferReceive(issueObj);


                if (i == "0")
                {
                    MessageBox.Show(Utility.InsertMsg, Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show(Utility.InsertMsg, Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtTrrIssueID.Text = i;
                    PrintReport(i);
                    btnSave.Enabled = false;
                    dgvTRDetails.Rows.Clear();
                    dgvTransferReceive.Rows.Clear();
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }
        private TransferReceiveUNI populateTransferReceive()
        {
            TransferReceiveUNI otransfer = new TransferReceiveUNI();
            otransfer.TrrType = "1";
            otransfer.TrrDate = DateTime.Parse(txtTransactionDate.Text);
            otransfer.Remarks = txtRemarks.Text;

            TransferRequisitionUNI otr = new TransferRequisitionUNI();
            otr.ID = txtTRID.Text;
            otransfer.TransferRequisitionUNI = otr;

            Warehouse ophr = new Warehouse();
            ophr.TypeID = txtfromStoreLocation.Text;
            ophr.ToTypeID = txttoStoreLocation.Text;
            otransfer.Warehouse = ophr;

            MaterialReceiveUNI omr = new MaterialReceiveUNI();
            omr.ID = txtGRN.Text;

            if (txtChallanNo.Text == string.Empty)
            {
                omr.ChallanNo = "102254";
            }
            else
            {
                omr.ChallanNo = txtChallanNo.Text;
            }
            if (txtChallanDate.Text == "  /  /")
            {
                omr.ChallanDate = DateTime.Now;
            }
            else
            {
                omr.ChallanDate = DateTime.Parse(txtChallanDate.Text);
            }
            omr.VoucherNo = "1234";
            omr.TransactionType = txtTransNo.Text;

            PurchaseOrder opo = new PurchaseOrder();
            opo.ID = txtPO.Text;

            PurchaseRequisition opr = new PurchaseRequisition();
            opr.ID = txtPR.Text;
            opo.PurchaseRequisition = opr;
            omr.PurchaseOrder = opo;
            otransfer.MaterialReceiveUNI = omr;

            EntryParameter ep = new EntryParameter();
            ep.CompanyID = Utility.CompanyID;
            ep.EntryBy = Utility.UserId;
            ep.LocationID = Utility.LocationID;
            ep.MachineID = Utility.MachineID;
            otransfer.EntryParameter = ep;

            string trrstring = "";

            foreach (DataGridViewRow dr in dgvTransferReceive.Rows)
            {
                trrstring += dr.Cells[1].Value.ToString() + "," +        //ItemID
                             dr.Cells[3].Value.ToString() + "," +        //TypeID
                             dr.Cells[4].Value.ToString() + "," +        //UnitID
                             dr.Cells[5].Value.ToString() + "," +        //GroupID
                             dr.Cells[6].Value.ToString() + "," +        //CompanyID
                             dr.Cells[7].Value.ToString() + "," +        //BrandID
                             dr.Cells[8].Value.ToString() + "," +        //ModelID
                             dr.Cells[9].Value.ToString() + "," +        //StoreTypeID
                             dr.Cells[10].Value.ToString() + "," +       //MajorGroupID
                             dr.Cells[18].Value.ToString() + "," +       //Rate
                             dr.Cells[19].Value.ToString() + "," +       //SlRate
                             dr.Cells[20].Value.ToString() + "," +       //Vat
                             dr.Cells[21].Value.ToString() + "," +       //Disc
                             dr.Cells[16].Value.ToString() + "," +       //ReqQty
                             dr.Cells[17].Value.ToString() + "," +       //TrrQty
                             dr.Cells[24].Value.ToString() + "," +       //ExpDate
                             dr.Cells[23].Value.ToString() + "," +       //BatchID
                             dr.Cells["ConsumEmp"].Value.ToString();     //Emp_ID
                trrstring += ";";
            }
            otransfer.TrrDetails = trrstring;

            return otransfer;
        }
        private void PrintReport(string trrrid)
        {
            frmReportViewer ofrmreportviewer = new frmReportViewer();
            ofrmreportviewer.selector = ViewerSelector.TRIssueReport;
            ofrmreportviewer.TRRID = trrrid;
            ofrmreportviewer.ReportTitle = "Transfer Issue Report Uniform";
            ofrmreportviewer.ViewReport();
        }
        private void dgvStockDetails_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            if (e.ColumnIndex == dgvStockDetails.Columns["TrrQty"].Index)
            {
                dgvStockDetails.Rows[e.RowIndex].ErrorText = "";
                float newInteger;

                // Don't try to validate the 'new row' until finished  
                // editing since there 
                // is not any point in validating its initial value. 
                if (dgvStockDetails.Rows[e.RowIndex].IsNewRow) { return; }
                if (!float.TryParse(e.FormattedValue.ToString(),
                    out newInteger) || newInteger < 0)
                {
                    e.Cancel = true;
                    dgvStockDetails.Rows[e.RowIndex].ErrorText = "the value must be a Positive integer";
                }
            }
        }

        private void dgvTransferReceive_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvTransferReceive_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 29)
            {
                int selRowIndex = e.RowIndex;
                if (selRowIndex < 0)
                {
                    dgvTransferReceive.Rows.Clear();
                }
                else
                {
                    dgvTransferReceive.Rows.RemoveAt(selRowIndex);
                }

            }
        }

        private void btnPreview_Click(object sender, EventArgs e)
        {
            PrintReport(txtTrrIssueID.Text);
        }

        private void dgvTRDetails_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            //GetHyperLinkStyleForGridCell(27);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            pnlConsumEmpInfo.Visible = false;
        }

        private void dgvStockDetails_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvStockDetails.Columns[e.ColumnIndex].Name == "ConsumEmp")
            {
                pnlConsumEmpInfo.Visible = true;
                lblEmpID.Text = dgvStockDetails.CurrentRow.Cells["ConsumEmp"].Value.ToString();
                EmpInfo();

                //==========================================================================================
            }
            else
            {
                pnlConsumEmpInfo.Visible = false;
            }
        }

        private void dgvTransferReceive_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvTransferReceive.Columns[e.ColumnIndex].Name == "ConsumEmp")
            {
                pnlConsumEmpInfo.Visible = true;
                lblEmpID.Text = dgvTransferReceive.CurrentRow.Cells["ConsumEmp"].Value.ToString();
                EmpInfo();

                //==========================================================================================
            }
            else
            {
                pnlConsumEmpInfo.Visible = false;
            }
        }
        //int count = 0;
        private void trList_AfterExpand(object sender, TreeViewEventArgs e)
        {
            //count += 1;
            //if (count==1)
            //{
            //    TreeNode scndChild;
            //    int startIndex = e.Node.Text.IndexOf("[");
            //    for (int iParent = 0; iParent < trList.Nodes[e.Node.Index].Nodes.Count; iParent++)
            //    {
            //        string str = e.Node.Text.Substring(startIndex + 1, 4);
            //        string dtt = trList.Nodes[e.Node.Index].Nodes[iParent].Text;
            //        List<TransferRequisitionUNI> trid = invSr.GetTRID(e.Node.Text.Substring(startIndex + 1, 4), trList.Nodes[e.Node.Index].Nodes[iParent].Text).ToList();
            //        foreach (var transferid in trid)
            //        {
            //            scndChild = trList.Nodes[e.Node.Index].Nodes[iParent].Nodes.Add(transferid.ID);

            //        }
            //        trList.Nodes[e.Node.Index].Nodes[iParent].Collapse();

            //    }
            //}


        }

    }
}
