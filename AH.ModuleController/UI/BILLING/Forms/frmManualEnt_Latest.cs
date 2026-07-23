using AH.DUtility;
using AH.ModuleController.AccountsMSSR;
using AH.ModuleController.INVMSSR;
using  AH.ModuleController.UI.BILLING.Reports.Viewer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AH.ModuleController.UI.INVMS.Forms
{
    public partial class frmManualEnt_Latest : Form
    {
        AccountsMSSR.ACCMSWSClient accmsc = new AccountsMSSR.ACCMSWSClient();
        INVMSSR.INVMSWSClient invSr = new INVMSSR.INVMSWSClient();
        List<LedgerRO> objldr;
        List<ItemMaster> list;
        AutoCompleteStringCollection coll = new AutoCompleteStringCollection();
        private UUL.ControlFrame.Controls.TabControl bTab;
       
        public frmManualEnt_Latest(UUL.ControlFrame.Controls.TabControl bt)
        {
            InitializeComponent();
            this.bTab = bt;
        }
        public frmManualEnt_Latest()
        {
            InitializeComponent();
        }
        private void FormatData(DataGridView dtv)
        {
            dtv.Height = 300;
            dtv.Width = 840;
            dtv.AutoGenerateColumns = false;
         //   dtv.Location = new Point(grpPRDetails.Location.X, grpPRDetails.Location.Y);

            DataGridViewTextBoxColumn itemid = new DataGridViewTextBoxColumn();
            itemid.Name = "ItemID";
            itemid.DataPropertyName = "ItemID";
            itemid.Width = 70;
            itemid.Visible = true;
            dtv.Columns.Add(itemid);
            DataGridViewTextBoxColumn itemname = new DataGridViewTextBoxColumn();
            itemname.Name = "Item";
            itemname.DataPropertyName = "Item";
            itemname.Width = 200;
            itemname.Visible = true;
            dtv.Columns.Add(itemname);
            DataGridViewTextBoxColumn colstock = new DataGridViewTextBoxColumn();
            colstock.Name = "StockQty";
            colstock.DataPropertyName = "StockQty";
            colstock.Width = 90;
            colstock.Visible = true;
            dtv.Columns.Add(colstock);
            DataGridViewTextBoxColumn compid = new DataGridViewTextBoxColumn();
            compid.Name = "CompanyID";
            compid.DataPropertyName = "CompanyID";
            compid.Width = 0;
            compid.Visible = false;
            dtv.Columns.Add(compid);
            DataGridViewTextBoxColumn compname = new DataGridViewTextBoxColumn();
            compname.Name = "Company";
            compname.DataPropertyName = "Company";
            compname.Width = 150;
            compname.Visible = true;
            dtv.Columns.Add(compname);
            DataGridViewTextBoxColumn groupid = new DataGridViewTextBoxColumn();
            groupid.Name = "GroupID";
            groupid.DataPropertyName = "GroupID";
            groupid.Width = 0;
            groupid.Visible = false;
            dtv.Columns.Add(groupid);
            DataGridViewTextBoxColumn groupname = new DataGridViewTextBoxColumn();
            groupname.Name = "Group";
            groupname.DataPropertyName = "Group";
            groupname.Width = 150;
            groupname.Visible = true;
            dtv.Columns.Add(groupname);
            DataGridViewTextBoxColumn typeid = new DataGridViewTextBoxColumn();
            typeid.Name = "TypeID";
            typeid.DataPropertyName = "TypeID";
            typeid.Width = 0;
            typeid.Visible = false;
            dtv.Columns.Add(typeid);
            DataGridViewTextBoxColumn typename = new DataGridViewTextBoxColumn();
            typename.Name = "Type";
            typename.DataPropertyName = "Type";
            typename.Width = 0;
            typename.Visible = false;
            dtv.Columns.Add(typename);
            DataGridViewTextBoxColumn unitid = new DataGridViewTextBoxColumn();
            unitid.Name = "UnitID";
            unitid.DataPropertyName = "UnitID";
            unitid.Width = 0;
            unitid.Visible = false;
            dtv.Columns.Add(unitid);
            DataGridViewTextBoxColumn unitname = new DataGridViewTextBoxColumn();
            unitname.Name = "Unit";
            unitname.DataPropertyName = "Unit";
            unitname.Width = 100;
            unitname.Visible = true;
            dtv.Columns.Add(unitname);
            DataGridViewTextBoxColumn modelid = new DataGridViewTextBoxColumn();
            modelid.Name = "ModelID";
            modelid.DataPropertyName = "ModelID";
            modelid.Width = 0;
            modelid.Visible = false;
            dtv.Columns.Add(modelid);
            DataGridViewTextBoxColumn modelname = new DataGridViewTextBoxColumn();
            modelname.Name = "Model";
            modelname.DataPropertyName = "Model";
            modelname.Width = 0;
            modelname.Visible = false;
            dtv.Columns.Add(modelname);
            DataGridViewTextBoxColumn brandid = new DataGridViewTextBoxColumn();
            brandid.Name = "BrandID";
            brandid.DataPropertyName = "BrandID";
            brandid.Width = 0;
            brandid.Visible = false;
            dtv.Columns.Add(brandid);
            DataGridViewTextBoxColumn brandname = new DataGridViewTextBoxColumn();
            brandname.Name = "Brand";
            brandname.DataPropertyName = "Brand";
            brandname.Width = 0;
            brandname.Visible = false;
            dtv.Columns.Add(brandname);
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
            DataGridViewTextBoxColumn colipconsump = new DataGridViewTextBoxColumn();
            colipconsump.Name = "IPDCons";
            colipconsump.DataPropertyName = "IPDCons";
            colipconsump.Width = 90;
            colipconsump.Visible = true;
            dtv.Columns.Add(colipconsump);
            DataGridViewTextBoxColumn coldeptconsump = new DataGridViewTextBoxColumn();
            coldeptconsump.Name = "DeptCons";
            coldeptconsump.DataPropertyName = "DeptCons";
            coldeptconsump.Width = 90;
            coldeptconsump.Visible = true;
            dtv.Columns.Add(coldeptconsump);
            dtv.Columns["StockQty"].DefaultCellStyle.ForeColor = Color.Red;
            dtv.Columns["StockQty"].DefaultCellStyle.Font = new Font("Garamond", 10, FontStyle.Bold);

        }
        private void FormatDataForPR(DataGridView dtv)
        {
            dtv.AutoGenerateColumns = false;
        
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
            itemname.Width = 600 ;
           // dg_search.Columns[i].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            itemname.Visible = true;
            itemname.ReadOnly = true;
            dtv.Columns.Add(itemname);
           
          


          

           
            DataGridViewTextBoxColumn colremarks = new DataGridViewTextBoxColumn();
            colremarks.Name = "Remarks";
            colremarks.DataPropertyName = "Remarks";
            colremarks.Width = 300;
            colremarks.Visible = true;
            colremarks.ReadOnly = false;
            dtv.Columns.Add(colremarks);
            DataGridViewTextBoxColumn reqquantity = new DataGridViewTextBoxColumn();
            reqquantity.Name = "ReqQty";
            reqquantity.DataPropertyName = "ReqQuantity";
            reqquantity.HeaderText = "Qty";
            reqquantity.Width = 100;
            reqquantity.Visible = true;
            reqquantity.ReadOnly = true;
            dtv.Columns.Add(reqquantity);
            DataGridViewTextBoxColumn reqrate = new DataGridViewTextBoxColumn();
            reqrate.Name = "Rate";
            reqrate.DataPropertyName = "Rate";
            reqrate.HeaderText = "Rate";
            reqrate.Width = 100;
            reqrate.Visible = true;
            reqrate.ReadOnly = true;
            dtv.Columns.Add(reqrate);
            DataGridViewTextBoxColumn reqamount = new DataGridViewTextBoxColumn();
            reqamount.Name = "Amount";
            reqamount.DataPropertyName = "Amount";
            reqamount.HeaderText = "Amount";
            reqamount.Width = 100;
            reqamount.Visible = true;
            reqamount.ReadOnly = true;
            dtv.Columns.Add(reqamount);

           

            DataGridViewLinkColumn Deletelink = new DataGridViewLinkColumn();
            Deletelink.UseColumnTextForLinkValue = true;
            Deletelink.HeaderText = "Delete";
            Deletelink.DataPropertyName = "lnkColumn";
            Deletelink.Width = 60;
         
            Deletelink.Text = "Delete";
            dtv.Columns.Add(Deletelink);

          


        }
        //private void populateDataToGridDrug(DataGridView dtv, string storetype)
        //{


        //    dgvProduction.Visible = true;
        //    dgvProduction.Rows.Clear();
        //    long result;
        //    Int16 intCheck;
        //    if (long.TryParse(txtProductionID.Text, out result))
        //    {
        //        intCheck = 0;
        //    }
        //    else
        //    {
        //        intCheck = 1;
        //    }
       

        //    var t = new MyClass().MakeJson(new Dictionary<string, string> { { "tag", "6" }, { "p_str_id", storetype }, { "p_searchname", txtProductionID.Text.ToString() }, { "p_searchtype", intCheck.ToString() } });
        //    DataTable dt = new DataTable();
        //    dt = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(new INVMSSR.INVMSWSClient().get(t));
        //    int i = 0;
          
        //    foreach (DataRow r in dt.Rows)
        //    {
        //        dgvProduction.Rows.Add(1);
        //        dgvProduction.Rows[i].Cells[0].Value = r["ItemID"].ToString();
        //        dgvProduction.Rows[i].Cells[1].Value = r["ItemName"].ToString();
        //        dgvProduction.Rows[i].Cells[2].Value = r["CompanyID"].ToString();
        //        dgvProduction.Rows[i].Cells[3].Value = r["CompanyName"].ToString();
        //        dgvProduction.Rows[i].Cells[4].Value = r["GroupID"].ToString();
        //        dgvProduction.Rows[i].Cells[5].Value = r["GroupName"].ToString();
        //        dgvProduction.Rows[i].Cells[6].Value = r["UnitID"].ToString();
        //        dgvProduction.Rows[i].Cells[7].Value = r["UnitName"].ToString();
        //        dgvProduction.Rows[i].Cells[8].Value = r["TypeID"].ToString();
        //        dgvProduction.Rows[i].Cells[9].Value = r["TypeName"].ToString();
        //        dgvProduction.Rows[i].Cells[10].Value = r["BrandID"].ToString();
        //        dgvProduction.Rows[i].Cells[11].Value = r["BrandName"].ToString();
        //        dgvProduction.Rows[i].Cells[12].Value = r["ModelID"].ToString();
        //        dgvProduction.Rows[i].Cells[13].Value = r["ModelName"].ToString();
        //        dgvProduction.Rows[i].Cells[14].Value = r["STORETYPE"].ToString();
        //        dgvProduction.Rows[i].Cells[15].Value = r["STORETYPENAME"].ToString();
        //        dgvProduction.Rows[i].Cells[16].Value = r["MAJORGROUPID"].ToString();


        //        dgvProduction.Rows[i].Cells[17].Value = r["MAJORGROUPNAME"].ToString();
        //        dgvProduction.Rows[i].Cells[18].Value = r["StoreName"].ToString();
        //        dgvProduction.Rows[i].Cells[19].Value = r["Stock"].ToString();

        //        i++;
        //    }


        //    this.dgvProduction.Focus();
        //    txtQuantity.Select();


        //}
        private void populateDataToGrid(DataGridView dtv, string storetype, string storeid)
        {
            dgvItem.Top = txtItemID.Bottom + txtItemID.Height + 10;
            dgvItem.Left = txtItemID.Left + 20;
            dgvItem.BringToFront();
            dgvItem.Visible = true;
            dgvItem.Rows.Clear();
            //groupBox1.BringToFront();
            //panel2.SendToBack();
           dgvPRDetails.SendToBack();
           // panel2.SendToBack();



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

           var t = new MyClass().MakeJson(new Dictionary<string, string> { { "tag", "37" }, { "p_str_type_id", storetype },
           { "p_str_id", storeid },{ "p_searchname", txtItemID.Text }, { "p_searchtype", intCheck.ToString() } });
           DataTable dt = new DataTable();
           dt = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(new INVMSSR.INVMSWSClient().get(t));
           int i = 0;
           if (dt.Rows.Count > 0)
           {
               foreach (DataRow r in dt.Rows)
               {
                   dgvItem.Rows.Add(1);
                   dgvItem.Rows[i].Cells[0].Value = r["ItemID"].ToString();
                   dgvItem.Rows[i].Cells[1].Value = r["Item"].ToString();
                   dgvItem.Rows[i].Cells[2].Value = r["StockQty"].ToString();
                   dgvItem.Rows[i].Cells[3].Value = r["COMPANYID"].ToString();
                   dgvItem.Rows[i].Cells[4].Value = r["COMPANY"].ToString();
                   dgvItem.Rows[i].Cells[5].Value = r["GROUPID"].ToString();
                   dgvItem.Rows[i].Cells[6].Value = r["GROUPNAME"].ToString();
                   dgvItem.Rows[i].Cells[7].Value = r["TYPEID"].ToString();
                   dgvItem.Rows[i].Cells[8].Value = r["Type"].ToString();
                   dgvItem.Rows[i].Cells[9].Value = r["UNITID"].ToString();
                   dgvItem.Rows[i].Cells[10].Value = r["Unit"].ToString();
                   dgvItem.Rows[i].Cells[11].Value = r["ModelID"].ToString();
                   dgvItem.Rows[i].Cells[12].Value = r["Model"].ToString();
                   dgvItem.Rows[i].Cells[13].Value = r["BrandID"].ToString();
                   dgvItem.Rows[i].Cells[14].Value = r["Brand"].ToString();
                   dgvItem.Rows[i].Cells[15].Value = r["StoreTypeID"].ToString();
                   dgvItem.Rows[i].Cells[16].Value = r["MajorGroup"].ToString();
                   dgvItem.Rows[i].Cells[17].Value = r["IPDCons"].ToString();
                   dgvItem.Rows[i].Cells[18].Value = r["DeptCons"].ToString();
                  
                 

                   i++;
               }
               this.dgvItem.Focus();
           }
           else
           {
               dgvItem.Visible = false;
               MessageBox.Show("There is no item in this store");
               return;
           }
           



           //list = new List<ItemMaster>();
           //list.AddRange(invSr.GetItemsByNameForPR(storetype, storeid, txtItemID.Text, intCheck).ToList());
           //if (list.Count > 0)
           //{
           //    dgvItem.DataSource = list.Select(data => new
           //    {
           //        ItemID = data.ID,
           //        Item = data.Name,
           //        StockQty = data.StockQty,
           //        TYPEID = data.PacketType.ID,
           //        UNITID = data.Units.ID,
           //        GROUPID = data.GroupDetails.ID,
           //        COMPANYID = data.Company.ID,
           //        BrandID = data.BrandSetup.ID,
           //        ModelID = data.ModelSetup.ID,
           //        StoreTypeID = data.StoreType.strTypeID,
           //        MajorGroup = data.Majorgroup.MajorgrpID,
           //        GROUP = data.GroupDetails.Name,
           //        COMPANY = data.Company.Name,
           //        Type = data.PacketType.Name,
           //        Unit = data.Units.Name,
           //        Brand = data.BrandSetup.Name,
           //        Model = data.ModelSetup.Name,
           //        IPDCons = data.IPDConsmp,
           //        DeptCons = data.DeptConsmp
           //    }).ToList();
           //    this.dgvItem.Focus();
           //}
           //else
           //{
           //    dgvItem.Visible = false;
           //    MessageBox.Show("There is no item in this store");
           //    return;
           //}

        }
        private void SearchListView(IEnumerable<ItemMaster> tests, int intcheck, string searchString = "")
        {
            dgvItem.Visible = true;
            short index = 0;
            IEnumerable<ItemMaster> query;
            if (!(searchString.Length > 0))
            {
                query = tests;
            }
            else
            {
                if (intcheck == 1)
                {
                    query = (from list in tests
                             where list.Name.StartsWith(searchString, StringComparison.OrdinalIgnoreCase)
                             select list);
                }
                else
                {
                    query = (from list in tests
                             where list.ID.StartsWith(searchString, StringComparison.OrdinalIgnoreCase)
                             select list);
                }
            }

            dgvItem.Rows.Clear();
            int i = query.Count();
            int j = 0;
            if (i > 0)
            {
                dgvItem.Rows.Add(i);
                foreach (ItemMaster ldr in query)
                {
                    string[] row = new string[] { 
                                              ldr.ID,                                              
                                              ldr.Name,
                                              ldr.StockQty.ToString(),
                                              ldr.PacketType.ID,
                                              ldr.Units.ID,
                                              ldr.GroupDetails.ID,
                                              ldr.Company.ID,
                                              ldr.BrandSetup.ID,
                                              ldr.ModelSetup.ID,
                                              ldr.StoreType.strTypeID,
                                              ldr.Majorgroup.MajorgrpID,
                                              ldr.GroupDetails.Name,
                                              ldr.Company.Name,
                                              ldr.PacketType.Name,
                                              ldr.Units.Name,
                                              ldr.BrandSetup.Name,
                                              ldr.ModelSetup.Name
                                              };
                    AddRowsToCollection(dgvItem, row, index);
                    index++;
                    j = j + 1;
                }
                txtItemID.Select();
               
            }
        }
        private void LoadSerialNo()
        {
            //int i = 1;
            //foreach (DataGridViewRow row in dgvDRDetails.Rows)
            //{
            //    row.Cells["SNo"].Value = i;
            //    i++;
            //}
        }
        private void GetLedgerInformation(string strControl)
        {
            //cboLedgerName.ValueMember = "Key";
            //cboLedgerName.DisplayMember = "Value";
            //cboLedgerName.DataSource = new BindingSource(accmsc.GetLedgerInformation(strControl), null);

            //lstLedgerName.ValueMember = "key";
            //lstLedgerName.DisplayMember = "Value";
            //lstLedgerName.DataSource = new BindingSource(accmsc.GetLedgerInformation(strControl), null);
            DGLedger.Visible = false;
            if (radInventory.Checked == true)
            {
                DGLedger.Rows.Clear();
                DGLedger.DataSource = null;
                txtCodeAllocation.Text = "";
                txtLName.Text = "";
                objldr = accmsc.get_vendor_id(strControl).ToList();
                int i = objldr.Count();
                int j = 0;
                if (i > 0)
                {
                    foreach (LedgerRO ldr in objldr)
                    {
                        DGLedger.Rows.Add(1);
                        DGLedger.Rows[j].Cells[0].Value = ldr.codeAllocation;
                        DGLedger.Rows[j].Cells[1].Value = ldr.strLedgerCode;
                        DGLedger.Rows[j].Cells[2].Value = ldr.strLedgerName;
                        j = j + 1;
                    }
                    DGLedger.AllowUserToAddRows = false;
                }
            }
            else if (radPharmacy.Checked == true)
            {

                DGLedger.Rows.Clear();
                DGLedger.DataSource = null;
                txtCodeAllocation.Text = "";
                txtLName.Text = "";
                objldr = accmsc.get_phar_vendor_id(strControl).ToList();
                int i = objldr.Count();
                int j = 0;
                if (i > 0)
                {
                    foreach (LedgerRO ldr in objldr)
                    {
                        DGLedger.Rows.Add(1);
                        DGLedger.Rows[j].Cells[0].Value = ldr.codeAllocation;
                        DGLedger.Rows[j].Cells[1].Value = ldr.strLedgerCode;
                        DGLedger.Rows[j].Cells[2].Value = ldr.strLedgerName;
                        j = j + 1;
                    }
                    DGLedger.AllowUserToAddRows = false;
                }
               


            }
            dgvPRDetails.Rows.Clear();
            dgvPRDetails.DataSource = null;

            txtCodeAllocation.Select();
           // txtCodeAllocation.Cursor 
        }
        private void frmPurchaseRequisition_Latest_Load(object sender, EventArgs e)
        {
            GetLedgerInformation("Ledger");
          //  cboPriority.SelectedIndex = 0;

          //  txtPRDate.Text = DateTime.Now.ToString();

            txtRequisitionBy.Text = Utility.UserId;

           // cboDepartment.DisplayMember = "Value";
           // cboDepartment.ValueMember = "Key";
           // cboDepartment.DataSource = new BindingSource(invSr.GetDepartments("D"), null);

            //cboUnit.DataSource = null;

            //cboStoreLocation.DataSource = null;

            //cboStoreType.ValueMember = "strTypeID";
            //cboStoreType.DisplayMember = "TypeTitle";
            //cboStoreType.DataSource = new BindingSource(invSr.GetStoreTypeGMAM(), null);
            GetStoreType();

           // cboCostCategoey.DisplayMember = "CategoryName";
          //  cboCostCategoey.ValueMember = "CategoryID";
           // cboCostCategoey.DataSource = invSr.GetAccmsCostcategoryTree("CostcategoryTreeview", "", "").ToList();

           // FormatDataForPR(dgvDRDetails);
            FormatDataForPR(dgvPRDetails);
            this.dgvPRDetails.Columns["Item"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
           // FormatData(dgvItem);
            dgvItem.Visible = false;
          //  dgvDRDetails.Columns[15].Visible = false;

            txtQuantity.Text = "0";
            //txtQuantity.Text = "0";
            Auto();
            txtCodeAllocation.Select();
            dgvPRDetails.Rows.Clear();
            dgvPRDetails.DataSource = null;
        }
        public void Auto()
        {


            var tsglpskf = new MyClass().MakeJson(new Dictionary<string, string> { { "tag", "258" },  { "p_str_type", _Utility.store_type_id }  });
            DataTable dtsplpskf = new DataTable();
            dtsplpskf = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(new INVMSSR.INVMSWSClient().get(tsglpskf));
            if (dtsplpskf.Rows.Count == 0) { MessageBox.Show("No Record found!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            else
            {
                for (int i = 0; i < dtsplpskf.Rows.Count; i++)
                {

                    coll.Add(dtsplpskf.Rows[i]["PR_ID"].ToString());

                }
            }


         //   cboRequisition.AutoCompleteMode = AutoCompleteMode.Suggest;

           // cboRequisition.AutoCompleteSource = AutoCompleteSource.CustomSource;

         //   cboRequisition.AutoCompleteCustomSource = coll;

        } 

        private void GetStoreType()
        {
            var t = new MyClass().MakeJson(new Dictionary<string, string> { { "tag", "82" }, { "empid", " " }, { "store_type_id", _Utility.store_type_id } });
            DataTable dt = new DataTable();
            dt = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(new INVMSSR.INVMSWSClient().get(t));

            string storetype = _Utility.store_type_id;




        //    cboStoreType.ValueMember = "STR_TYPE_ID";
          //  cboStoreType.DisplayMember = "WH_NAME";


          //  cboStoreType.DataSource = new BindingSource(dt, null);
          //  cboStoreType.SelectedValue = _Utility.store_type_id;

        }
        private void GetStoreLocation()
        {
           // var t = new MyClass().MakeJson(new Dictionary<string, string> { { "tag", "5" }, { "StrTypeId", cboStoreType.SelectedValue.ToString() } });
           // DataTable dt = new DataTable();
           // dt = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(new INVMSSR.INVMSWSClient().get(t));

           // cboStoreLocation.DataSource = dt;
          //  cboStoreLocation.ValueMember = "WH_ID";
           // cboStoreLocation.DisplayMember = "WH_NAME";



        }
        private void btnSave_Click(object sender, EventArgs e)
        {
           // short i = accmSc.InsertBillTracking(strmrNo, strpoNo, strSupplierID, strgmrDate, strBillNo, strBillDate, dblBillAmount, strRemarks, strFwtoAc, objBill, intStatus, dblCertifyAmnt, strReceiptKey);


            //List<string> vf = new List<string>() { "txtRequisitionBy", "txtPriority" };
            //Control control = Utility.ReqFieldValidator(this, vf);

            //if (control != null)
            //{
            //    MessageBox.Show(Utility.getFMS(control.Name) + Utility.Req, Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    control.Focus();
            //    return;
            //}

            if (txtBillNo.Text =="")
            {
                MessageBox.Show("Please input bill number.");
                txtItemID.Focus();
                return;
            }

            if (dgvPRDetails.Rows.Count == 0)
            {
                MessageBox.Show("Please choose item from item list");
                txtItemID.Focus();
                return;
            }

            for (int k = 0; k < dgvPRDetails.Rows.Count; k++)
            {

                //if ((dgvPRDetails.Rows[k].Cells["StoreTypeID"].Value.ToString()) != cboStoreType.SelectedValue.ToString())
                //{
                //    MessageBox.Show("Please change StoreType");
                //    return;
                //}
                if (float.Parse(dgvPRDetails.Rows[k].Cells["ReqQty"].Value.ToString()) <= 0)
                {
                    MessageBox.Show("Any Item's Amount can not be zero");
                    return;
                }
            }


            if (invSr.VarifyPRForModify(txtPrId.Text) > 0)
            {
                MessageBox.Show("This bill no is already saved.");
                return;
            }

            else
            {
                try
                {
//SNo
//ItemID
//Item
//Remarks
//ReqQuantity
//Rate
//Amount
                    string prString = "";
                    foreach (DataGridViewRow dr in dgvPRDetails.Rows)
                    {
                        prString += dr.Cells[1].Value.ToString() +
                            "," +
                            dr.Cells[2].Value.ToString() +
                               "," + dr.Cells[3].Value.ToString() +
                            "," + dr.Cells[4].Value.ToString() + "," + dr.Cells[5].Value.ToString() 
                           ;
                        prString += ";";
                    }
                    string Priority;
                    //if (cboPriority.Text == "Regular")
                    //{
                    //    Priority = "R";
                    //}
                    //else
                    //{
                    //    Priority = "U";
                    //}
                   // DateTime.Parse(txtPRDate.Text);
                    string prid = txtPrId.Text.Trim();
                    if (prid == "" || prid == null)
                    {
                        prid = "0";
                    }
                    //var t = new MyClass().MakeJson(new Dictionary<string, string> { { "tag", "187" }, 
                   // short i = accmSc.InsertBillTracking(strmrNo, strpoNo, strSupplierID, strgmrDate, strBillNo, strBillDate, dblBillAmount, strRemarks, strFwtoAc, objBill, intStatus, dblCertifyAmnt, strReceiptKey);
                    string vat = "0", tax = "0";
                    if (chkvat.Checked == true)
                    {
                        vat = "1";
                    }

                    if (chkTax.Checked == true)
                    {
                        tax = "1";
                    }
                    string str_id = "";
                    if (radInventory.Checked == true)
                    {
                        str_id = "0";
                    }
                    else if (radPharmacy.Checked == true)
                    {
                        str_id = "10";
                    }

                    var tsglpskf = new MyClass().MakeJson(new Dictionary<string, string> { { "tag", "396" }, { "p_supp_id", txtCodeAllocation.Text.ToString() },
                    { "p_total", lblNetTotal.Text },{ "p_bill_date", fdt.Value.ToShortDateString()}});
                    DataTable dtsplpskf = new DataTable();
                    dtsplpskf = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(new INVMSSR.INVMSWSClient().get(tsglpskf));
                    if (dtsplpskf.Rows.Count <= 0) 
                    
                    
                    {
                        var t = new MyClass().MakeJson(new Dictionary<string, string> { { "tag", "386" },
                
                           { "p_supp_id", txtCodeAllocation.Text.ToString()} ,
                            { "p_bill_no", txtBillNo.Text.ToString() },{ "p_bill_date", fdt.Value.ToShortDateString()},
                            { "p_vat", vat },{ "p_tax", tax },{ "p_total", lblNetTotal.Text },
               
                            { "p_string", prString.ToString() },
                            { "p_entry_by", Utility.UserId.ToString() },{ "p_comp_id", Utility.CompanyID },{ "p_loc_id", Utility.LocationID.ToString() }
                            ,{ "p_mac_id", Utility.MachineID.ToString() } ,{ "p_store_id", str_id } 
                
                            });
                        var id = new MyClass().GetStatus(new INVMSSR.INVMSWSClient().set(t));
                        if (id == string.Empty) { return; }

                        dgvPRDetails.Rows.Clear();
                        txtPrId.Text = id;

                        PrintReport(id);
                        //MessageBox.Show("No Record found!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning); return;
                    
                    
                    }
                    else
                    {

                        DialogResult dr = MessageBox.Show("This amount has already exist for this vendor's within this bill date. Are you sure this is another bill?", "?", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                       

                        if (dr == DialogResult.Yes)
                        {

                            var t = new MyClass().MakeJson(new Dictionary<string, string> { { "tag", "386" },
                
                           { "p_supp_id", txtCodeAllocation.Text.ToString()} ,
                            { "p_bill_no", txtBillNo.Text.ToString() },{ "p_bill_date", fdt.Value.ToShortDateString()},
                            { "p_vat", vat },{ "p_tax", tax },{ "p_total", lblNetTotal.Text },
               
                            { "p_string", prString.ToString() },
                            { "p_entry_by", Utility.UserId.ToString() },{ "p_comp_id", Utility.CompanyID },{ "p_loc_id", Utility.LocationID.ToString() }
                            ,{ "p_mac_id", Utility.MachineID.ToString() } ,{ "p_store_id", str_id } 
                
                            });
                            var id = new MyClass().GetStatus(new INVMSSR.INVMSWSClient().set(t));
                            if (id == string.Empty) { return; }

                            dgvPRDetails.Rows.Clear();
                            txtPrId.Text = id;

                            PrintReport(id);
                        }
                        else
                        {
                            return;
                        }
                    }

                   
             
                 







                }
                catch (System.ServiceModel.CommunicationException commp)
                {
                    MessageBox.Show(Utility.CommunicationErrorMsg, Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

               


            }

        }
        private PurchaseRequisition ModifyPurchaseRequisition()
        {
            PurchaseRequisition oreq = new PurchaseRequisition();
            oreq.ID = txtPrId.Text;

            string alterprString = "";

            foreach (DataGridViewRow dr in dgvPRDetails.Rows)
            {
                alterprString += dr.Cells[0].Value.ToString() + "," + dr.Cells[15].Value.ToString();
                alterprString += ";";
            }
            oreq.AlterPrDetails = alterprString;
          

            return oreq;

        }
        private void PrintReport(string prid)
        {
            frmReportViewer ofrmreportviewer = new frmReportViewer();
            ofrmreportviewer.selector = ViewerSelector.ManualBillRepoer;
            ofrmreportviewer.bill_id = prid;
            ofrmreportviewer.ReportTitle = "Manual Invoice";
            //ofrmreportviewer.ViewReport();
            ofrmreportviewer.ShowDialog();
        }

        private PurchaseRequisition populatePurchaseRequisition()
        {

            PurchaseRequisition oreq = new PurchaseRequisition();
            if (txtPrId.Text != "")
            {
                oreq.ID = txtPrId.Text;
            }
            else
            {
                oreq.ID = "0";
            }
            oreq.TransactionType = "DR";

            
            //oreq.DeliveryDate = DateTime.Parse(txtDeliveryDate.Text);
            //oreq.RequisitionDate = DateTime.Parse(txtPRDate.Text);
            //oreq.RequisitionType = "D";
            //oreq.RequisitionBy = txtRequisitionBy.Text;
            //oreq.Remarks = txtRemarks.Text;

            AccmsCostCategoryTreeview ocostcenter = new AccmsCostCategoryTreeview();
            ocostcenter.CategoryID = "000014";
            ocostcenter.CostCenterID = "00001";
            oreq.CostCategoryTreeview = ocostcenter;

            //StoreTypeSCM ostrtype = new StoreTypeSCM();
            //ostrtype.strTypeID = cboStoreType.SelectedValue.ToString();
            //oreq.StoreType = ostrtype;

            //Warehouse ostore = new Warehouse();
            //ostore.TypeID = cboStoreLocation.SelectedValue.ToString();
            //oreq.Warehouse = ostore;

            string prString = "";
            foreach (DataGridViewRow dr in dgvPRDetails.Rows)
            {
                prString += dr.Cells[1].Value.ToString() + 
                    "," + dr.Cells[4].Value.ToString() +
                    "," + dr.Cells[5].Value.ToString() + "," +
                    dr.Cells[6].Value.ToString() + 
                    "," + dr.Cells[7].Value.ToString() + 
                    "," + dr.Cells[8].Value.ToString() +
                    "," + dr.Cells[9].Value.ToString() +
                    "," + dr.Cells[10].Value.ToString() + 
                    "," + dr.Cells[11].Value.ToString() + 
                    "," + dr.Cells[16].Value.ToString() +
                    "," + dr.Cells[19].Value.ToString() + 
                    "," + dr.Cells[17].Value.ToString() +
                    "," + dr.Cells[18].Value.ToString() +
                    "," + ((dr.Cells[20].Value.ToString() == "") ? "--" : dr.Cells[20].Value.ToString());
                prString += ";";
            }
            oreq.PrDetails = prString;

            //EntryParameter ep = new EntryParameter();
            //ep.CompanyID = Utility.CompanyID;
            //ep.EntryBy = Utility.UserId;
            //ep.LocationID = Utility.LocationID;
            //ep.MachineID = Utility.MachineID;
            //oreq.EntryParameter = ep;
            return oreq;
        }

        private void dgvPRDetails_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
           
        }
        private void UserID()
        {
         // txtRequisitionBy.Text = Utility.UserId;
         // lblInfo.Visible = true;
          //  lblInfo.Text = "";
            HrEmployeeMaster oEmpMas = new HrEmployeeMaster();
           // oEmpMas = invSr.GetEmpMaster(txtRequisitionBy.Text);
           // lblInfo.Text = oEmpMas.FirstName + Utility.CrLf + oEmpMas.Department.DepartmentTitle.ToString() + ',' + oEmpMas.DepartmentUnit.UnitId.ToString() + ',' + oEmpMas.Designation.DesignationId.ToString();
        }

        private void txtRequisitionBy_Leave(object sender, EventArgs e)
        {

           // lblInfo.Visible = true;
           // lblInfo.Text = "";
            HrEmployeeMaster oEmpMas = new HrEmployeeMaster();
           // oEmpMas = invSr.GetEmpMaster(txtRequisitionBy.Text);
            //if (txtRequisitionBy.Text == "")
            //{
            //    lblInfo.Text = "";
            //    return;
            //}
            //if (txtRequisitionBy.Text != "")
            //{
            //    if (txtRequisitionBy.Text == oEmpMas.EmpId)
            //    {

            //        lblInfo.Text = oEmpMas.FirstName + Utility.CrLf + oEmpMas.Department.DepartmentTitle.ToString() + ',' + oEmpMas.DepartmentUnit.UnitId.ToString() + ',' + oEmpMas.Designation.DesignationId.ToString();
                  
            //    }

            //    else
            //    {
            //        MessageBox.Show("Invalid EmployeeID!!!Please Enter Correct ID", "HRM", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //        txtRequisitionBy.Select();
            //    }
           // }
        }

        private void txtRequisitionBy_KeyDown(object sender, KeyEventArgs e)
        {
            //if (e.KeyCode == Keys.Enter)
            //{
               
            //    lblInfo.Visible = true;
            //    lblInfo.Text = "";
            //    HrEmployeeMaster oEmpMas = new HrEmployeeMaster();
            //    oEmpMas = invSr.GetEmpMaster(txtRequisitionBy.Text);
            //    if (txtRequisitionBy.Text == "")
            //    {
            //        lblInfo.Text = "";
            //        return;
            //    }
            //    if (txtRequisitionBy.Text != "")
            //    {
            //        if (txtRequisitionBy.Text == oEmpMas.EmpId)
            //        {

            //            lblInfo.Text = oEmpMas.FirstName + Utility.CrLf + oEmpMas.Department.DepartmentTitle.ToString() + ',' + oEmpMas.DepartmentUnit.UnitId.ToString() + ',' + oEmpMas.Designation.DesignationId.ToString();
                      
            //        }

            //        else
            //        {
            //            MessageBox.Show("Invalid EmployeeID!!!Please Enter Correct ID", "HRM", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //            txtRequisitionBy.Select();
            //        }
            //    }

            //}
        }

        private void cboCostCategoey_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if (cboCostCategoey.SelectedValue != null)
            //{

               
            //    cboCostCenter.DisplayMember = "CostcenterName";
            //    cboCostCenter.ValueMember = "CostCenterID";
            //    cboCostCenter.DataSource = invSr.GetAccmsCostcenterTreeview("CostcenterTreeview", cboCostCategoey.SelectedValue.ToString(), "").ToList();

            //}
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            //dgvPRDetails.Rows.Clear();

            //foreach (DataGridViewRow row in dgvDRDetails.Rows)
            //{

            //    bool isSelected = Convert.ToBoolean(row.Cells["checkBoxColumn"].Value);
            //    if (isSelected)
            //    {
                    

            //        dgvPRDetails.Rows.Add(row.Cells[0].Value.ToString(),
            //                              row.Cells[1].Value.ToString(),
            //                              row.Cells[2].Value.ToString(),
            //                              row.Cells[3].Value.ToString(),
            //                              row.Cells[4].Value.ToString(),
            //                              row.Cells[5].Value.ToString(),
            //                              row.Cells[6].Value.ToString(),
            //                              row.Cells[7].Value.ToString(),
            //                              row.Cells[8].Value.ToString(),
            //                              row.Cells[9].Value.ToString(),
            //                              row.Cells[10].Value.ToString(),
            //                              row.Cells[11].Value.ToString(),
            //                              row.Cells[12].Value.ToString(),
            //                              row.Cells[13].Value.ToString(),
            //                              row.Cells[14].Value.ToString()

            //                          );
            //        dgvPRDetails.Columns["checkBoxColumn"].Visible = false;
            //        this.dgvPRDetails.Focus();
            //    }

            //}
        }

        private void dgvPRDetails_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 7)
            {
                int selRowIndex = e.RowIndex;
                if (selRowIndex < 0)
                {
                    dgvPRDetails.Rows.Clear();
                    Set_Total();
                }
                else
                {
                    dgvPRDetails.Rows.RemoveAt(selRowIndex);
                    Set_Total();
                }

            }
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            txtRequisitionBy.Text = Utility.UserId;
            UserID();
            btnSave.Enabled = true;
            dgvPRDetails.Rows.Clear();
            treeviewPurchaseRequisition.Nodes.Clear();
            List<SCMTree> purchaseRequisitions = invSr.GetDrID().Select(c => new SCMTree { Date = c.RequisitionDate, ID = c.ID }).ToList();
            Utility.PopulateTreeSCM(treeviewPurchaseRequisition, purchaseRequisitions);
            txtItemID.Focus();
        }
   
        private void txtItemID_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

                //populateDataToGrid(dgvItem, cboStoreType.SelectedValue.ToString(), cboStoreLocation.SelectedValue.ToString());
                //txtItemID.Select();
                //dgvItem.Focus();
               

            }

            if (e.KeyCode == Keys.Down)
            {

                if (txtItemID.Text.Length == 0)
                {
                    MessageBox.Show("Please Put a Valid Name", DUtility.Utility.MessageCaptionMsg, MessageBoxButtons.OK);
                    return;
                }
                //populateDataToGrid(dgvItem, cboStoreType.SelectedValue.ToString(), cboStoreLocation.SelectedValue.ToString());
                dgvItem.Focus();

            }
        }

        private void panel1_Click(object sender, EventArgs e)
        {
            dgvItem.Visible = false;
        }
        private void setvaluesFromList(DataGridView dtv, object sender)
        {
            if (dtv.Rows.Count > 0)
            {
                int currentRow = dtv.CurrentRow.Index;
                currentRow--;
                txtItemID.Text = dtv["ItemID", currentRow + 1].Value.ToString();
                txtItemName.Text = dtv["Item", currentRow + 1].Value.ToString();
                txtStockQty.Text = dtv["StockQty", currentRow + 1].Value.ToString();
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
               // txtIPDConsump.Text = dtv["IPDCons", currentRow + 1].Value.ToString();
              //  txtDeptConsump.Text = dtv["DeptCons", currentRow + 1].Value.ToString();
                dtv.Visible = false;
              //  cboDepartment.Select();
            }
            else
            {
                dtv.Visible = false;
               // cboDepartment.Select();
            }
        }

        private void dgvItem_KeyPress(object sender, KeyPressEventArgs e)
        {
            setvaluesFromList(dgvItem, sender);
            AmountSummary();
            txtQuantity.Focus();
        }
        
       private void AmountSummary()
        {
            double d = 0,r=0,q=0;
            try {
                q = double.Parse(txtMrrQuantity.Text.Trim() == "" ? "0" : txtMrrQuantity.Text.Trim());
                r = double.Parse(txtURate.Text.Trim() == "" ? "0" : txtURate.Text.Trim());
            }
            catch { }
            txtTotal.Text = (r * q).ToString("f2");

        
           // txtTotalConsump.Text = (Utility.ParseFloat(txtIPDConsump.Text) + Utility.ParseFloat(txtDeptConsump.Text)).ToString();
        }

        private void dgvItem_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = this.dgvItem.Rows[e.RowIndex];

                txtItemID.Text = row.Cells["ItemID"].Value.ToString();
                txtItemName.Text = row.Cells["Item"].Value.ToString();
                txtStockQty.Text = row.Cells["StockQty"].Value.ToString();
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
                txtStoreType.Text = row.Cells["StoreTypeID"].Value.ToString();
                txtMajorGroup.Text = row.Cells["MajorGroup"].Value.ToString();
              //  txtIPDConsump.Text = row.Cells["IPDCons"].Value.ToString();
               // txtDeptConsump.Text = row.Cells["DeptCons"].Value.ToString();
                dgvItem.Visible = false;

               // cboDepartment.Select();

            }
            AmountSummary();
        }
        public bool IsDuplicateFoundInList(DataGridView lv, short columnIndex, string keyword)
        {
            for (int i = 0; i < lv.Rows.Count; i++)
            {

                DataGridViewRow item = lv.Rows[i];
                if (item.Cells[columnIndex].Value.ToString().ToUpper() == keyword.ToString().ToUpper())
                {
                    return true;
                }
            }
            return false;
        }

        public void RefreshList()
        {
            txtItemID.Text = string.Empty;
            txtItemName.Text = string.Empty;
            txtCompanyID.Text = string.Empty;
            txtGroupID.Text = string.Empty;
            txtUnitID.Text = string.Empty;
            txtTypeID.Text = string.Empty;
            txtModelID.Text = string.Empty;
            txtBrandID.Text = string.Empty;
            txtStoreType.Text = string.Empty;
            txtMajorGroup.Text = string.Empty;
            txtQuantity.Text = string.Empty;
            txtMrrQuantity.Text = string.Empty;
            txtURate.Text = string.Empty;
            txtTotal.Text = string.Empty;
            txtRemarksDetails.Text = string.Empty;
        }
        private void ButtonAdd()
        {
            if (txtMrrQuantity.Text == "0" || string.IsNullOrEmpty(txtMrrQuantity.Text))
            {
                MessageBox.Show("Quantity Required");
                txtMrrQuantity.Select();
                return;
            }
            if (txtURate.Text == "0" || string.IsNullOrEmpty(txtURate.Text))
            {
                MessageBox.Show("Rate Required");
                txtURate.Select();
                return;
            }

            LoadListDataGridView();
        }
      
        private void LoadListDataGridView()
        {

            if (IsDuplicateFoundInList(dgvPRDetails, 2, txtItemName.Text))
            {
                MessageBox.Show("This Item is a duplicate");
                return;
            }
            short rowindex = 1;
            int i = Convert.ToInt16(dgvPRDetails.Rows.Count);

            dgvPRDetails.Rows.Add(1);
       
            dgvPRDetails.Rows[i].Cells["Item"].Value = txtItemName.Text;
            if (txtRemarksDetails.Text != null)
            {

                dgvPRDetails.Rows[i].Cells["Remarks"].Value = txtRemarksDetails.Text;
            }
            else
            {
                dgvPRDetails.Rows[i].Cells["Remarks"].Value = "";
            }
      
            dgvPRDetails.Rows[i].Cells["ReqQty"].Value = txtMrrQuantity.Text;
            dgvPRDetails.Rows[i].Cells["Rate"].Value = txtURate.Text;
            dgvPRDetails.Rows[i].Cells["Amount"].Value = txtTotal.Text;
            
           

            
            foreach (DataGridViewRow row in dgvPRDetails.Rows)
            {
                row.Cells["SNo"].Value = rowindex;
                row.Cells["ItemID"].Value = rowindex;
                rowindex++;
            }

            
            RefreshList();
            txtItemName.Select();
        }
        private void PopulateDataToGridForReq(DataGridView dtv, string prid)
        {
            dtv.DefaultCellStyle.BackColor = Color.Bisque;
            short index = 0, rowindex = 1;

            dgvPRDetails.Rows.Clear();
            List<PurchaseRequisition> list = new List<PurchaseRequisition>();
            list.Clear();
            list.AddRange(invSr.GetPRDetailsForPR(prid).ToList());
            foreach (PurchaseRequisition data in list)
            {
                double amountSumamry = Convert.ToDouble(data.IPDConsmp.ToString()) + Convert.ToDouble(data.DeptConsmp.ToString());
                string[] row = new string[] { rowindex.ToString(),
                                              data.ItemMaster.ID,
                                              data.ItemMaster.Name,   
                                              data.ItemMaster.StockQty.ToString(),
                                              data.ItemMaster.PacketType.ID,
                                              data.ItemMaster.Units.ID,
                                              data.ItemMaster.GroupDetails.ID,
                                              data.ItemMaster.Company.ID,
                                              data.ItemMaster.BrandSetup.ID,
                                              data.ItemMaster.ModelSetup.ID,
                                              data.ItemMaster.StoreType.strTypeID,
                                              data.ItemMaster.Majorgroup.MajorgrpID,
                                              data.ItemMaster.GroupDetails.Name,
                                              data.ItemMaster.Company.Name,
                                              data.ItemMaster.BrandSetup.Name,
                                              data.ItemMaster.ModelSetup.Name,                                              
                                              data.RequisitionQty.ToString(),
                                              data.Department.DepartmentID,
                                              data.DepartmentUnit.UnitId,
                                              data.DemandRequisition.ID,
                                              data.RemarkDetails,
                                              data.IPDConsmp.ToString(),
                                              data.DeptConsmp.ToString(),
                                              amountSumamry.ToString()
                                            
                                              };

                AddRowsToCollection(dgvPRDetails, row, index);
                index++;
                rowindex++;
            }
        }
        private void AddRowsToCollection(DataGridView dtv, string[] row, short index)
        {
            dtv.Rows.Insert(index, row);
        }

        private void cboStoreType_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if (cboStoreType.SelectedValue != null)
            //{
            //    //cboStoreLocation.ValueMember = "Whid";
            //    //cboStoreLocation.DisplayMember = "WhName";
            //    //cboStoreLocation.DataSource = invSr.GetLoadStoreByType(cboStoreType.SelectedValue.ToString()).ToList();
            //    GetStoreLocation();
            //}
            dgvPRDetails.Rows.Clear();
            dgvItem.Rows.Clear();
            dgvItem.Visible = false;
            txtItemID.Text=string.Empty;
            txtItemName.Text= string.Empty;
           // txtDrID.Text=string.Empty;
            txtRemarksDetails.Text=string.Empty;
            txtQuantity.Text = string.Empty;
        }


        private void cboDepartment_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if (cboDepartment.Text != "--Select--")
            //{
            //    if (cboDepartment.Text != "")
            //    {
            //        cboUnit.DisplayMember = "Value";
            //        cboUnit.ValueMember = "Key";
            //        cboUnit.DataSource = new BindingSource(Utility.VerifyDic(invSr.GetUnitDict(cboDepartment.SelectedValue.ToString())), null);
            //    }
            //}
        }

        private void cboDepartment_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
               // cboUnit.Focus();
            }
        }

        private void cboUnit_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
               // txtDrID.Focus();
            }
        }

        private void txtRequisitionBy_TextChanged(object sender, EventArgs e)
        {
            UserID();    
        }
        private void AddDataToReqList(List<PurchaseRequisition> tests, object sender, EventArgs e)
        {
            try
            {
                foreach (PurchaseRequisition ts in tests)
                {
                    txtPrId.Text = ts.ID;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            dgvPRDetails.Rows.Clear();

            int vrfy = invSr.VarifyPurchaseReqNo(txtPrId.Text);
            if (txtPrId.Text == "")
            {

                //string i = cboStoreType.SelectedValue.ToString();
                //string j = cboStoreLocation.SelectedValue.ToString();
                //frmPurchaseRequisitionList oreqlist = new frmPurchaseRequisitionList(i, j);
                //oreqlist.onAddAllButtonClicked = new frmPurchaseRequisitionList.AddAllClick(AddDataToReqList);
               // oreqlist.ShowDialog();
                if (invSr.VarifyPRForModify(txtPrId.Text) > 0)
                {
                    MessageBox.Show("This Requisition is already Ordered.", "Important Message");
                    
                }
                PopulateDataToGridForReq(dgvPRDetails, txtPrId.Text);

            }
            else if (vrfy == 0)
            {
                MessageBox.Show("Please put valid DR No");
                dgvPRDetails.Rows.Clear();
                txtPrId.Select();
                return;

            }
            else
            {
                if (invSr.VarifyPRForModify(txtPrId.Text) > 0)
                {
                    MessageBox.Show("This Requisition is already Ordered.", "Important Message");
                   
                }
                PopulateDataToGridForReq(dgvPRDetails, txtPrId.Text);
               // txtRemarks.Select();
            }
            
        }

        private void txtPrId_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Return)
            {
                btnSearch.Select();
            }
        }

        private void txtDrID_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Return)
            {
                txtRemarksDetails.Select();
            }
        }

        private void txtQuantity_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Return)
            {
                txtItemID.Select();
            }
        }

        private void txtRemarksDetails_KeyPress(object sender, KeyPressEventArgs e)
        {

            if (e.KeyChar == (char)Keys.Return)
            {
                txtMrrQuantity.Select();
            }
           
        }

        private void btnItemStock_Click(object sender, EventArgs e)
        {
           
        }

        private void txtQuantity_Leave(object sender, EventArgs e)
        {
            ButtonAdd();   
        }

        private void dgvPRDetails_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txtItemID.Text = dgvPRDetails.CurrentRow.Cells["ItemID"].Value.ToString();
            txtItemName.Text = dgvPRDetails.CurrentRow.Cells["Item"].Value.ToString();

            txtMrrQuantity.Text = dgvPRDetails.CurrentRow.Cells["ReqQty"].Value.ToString();
            txtURate.Text = dgvPRDetails.CurrentRow.Cells["Rate"].Value.ToString();
            txtTotal.Text = dgvPRDetails.CurrentRow.Cells["Amount"].Value.ToString();
            txtRemarksDetails.Text = dgvPRDetails.CurrentRow.Cells["Remarks"].Value.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            PrintReport(txtPrId.Text);
        }

        private void txtItemID_TextChanged(object sender, EventArgs e)
        {
        
            if (txtItemID.Text == "")
            {
                txtItemName.Text = string.Empty;
              
                txtQuantity.Text = string.Empty;
                dgvItem.Visible = false;
            }

        }

        private void txtRemarks_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Return)
            {
                txtItemID.Select();
            }
        }

        private void dgvPRDetails_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            if (e.ColumnIndex == dgvPRDetails.Columns["ReqQty"].Index)
            {
                dgvPRDetails.Rows[e.RowIndex].ErrorText = "";
                float newInteger;

              
                if (dgvPRDetails.Rows[e.RowIndex].IsNewRow) { return; }
                if (!float.TryParse(e.FormattedValue.ToString(),
                    out newInteger) || newInteger < 0)
                {
                    e.Cancel = true;
                    dgvPRDetails.Rows[e.RowIndex].ErrorText = "the value must be a Positive integer";
                }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            new VisualFormStyle().CloseForm(bTab, this);
        }

        private void btnPreview_Click(object sender, EventArgs e)
        {
            PrintReport(txtPrId.Text);
        }

        private void button3_Click(object sender, EventArgs e)
        {
           // PrintReportTest();
        }
        //private void PrintReportTest()
        //{
        //    frmReportViewer_Latest ofrmreportviewer = new frmReportViewer_Latest();
        //    ofrmreportviewer.selector = ViewerSelector.DocWisDet;
        //    // ofrmreportviewer.MrrID = mrid;
        //    //  ofrmreportviewer.StoreType = _Utility.store_type_id.ToString();
        //    //  ofrmreportviewer.ReportTitle = "GRN Report";
        //    ofrmreportviewer.ViewReport();
        //}
        private void LoadListGrid(string ItemID,string Item , string StockQty,string CompanyID, string GroupID,string UnitID,string TypeID,
            string ModelID,string BrandID,
            string Groups,string Company,string Brand,string Model,string StoreTypeID,string MajorGroup,
            string ReqQty,string Dept,string Unit,string DR_No,string Remarks,
            string IPDCons,string DeptCons,string TotalCons
             )
            
          
        {

            if (IsDuplicateFoundInList(dgvPRDetails, 1, ItemID))
            {
                MessageBox.Show("This Item is a duplicate");
                return;
            }
            short rowindex = 1;
            int i = Convert.ToInt16(dgvPRDetails.Rows.Count);

            dgvPRDetails.Rows.Add(1);
            dgvPRDetails.Rows[i].Cells["ItemID"].Value = ItemID;
            dgvPRDetails.Rows[i].Cells["Item"].Value = Item;
            dgvPRDetails.Rows[i].Cells["StockQty"].Value = StockQty;
            dgvPRDetails.Rows[i].Cells["CompanyID"].Value = CompanyID;
            dgvPRDetails.Rows[i].Cells["GroupID"].Value = GroupID;
            dgvPRDetails.Rows[i].Cells["UnitID"].Value = UnitID;
            dgvPRDetails.Rows[i].Cells["TypeID"].Value = TypeID;
            dgvPRDetails.Rows[i].Cells["ModelID"].Value = ModelID;
            dgvPRDetails.Rows[i].Cells["BrandID"].Value = BrandID;
            dgvPRDetails.Rows[i].Cells["Group"].Value = Groups;
            dgvPRDetails.Rows[i].Cells["Company"].Value = Company;
            dgvPRDetails.Rows[i].Cells["Brand"].Value = Brand;
            dgvPRDetails.Rows[i].Cells["Model"].Value = Model;
            dgvPRDetails.Rows[i].Cells["StoreTypeID"].Value = StoreTypeID;
            dgvPRDetails.Rows[i].Cells["MajorGroup"].Value = MajorGroup;
            dgvPRDetails.Rows[i].Cells["ReqQty"].Value = ReqQty;
            //if (cboDepartment.SelectedValue != null)
            //{
            //    dgvPRDetails.Rows[i].Cells["Dept"].Value = cboDepartment.SelectedValue.ToString();
            //}
            //else
            //{
            //    dgvPRDetails.Rows[i].Cells["Dept"].Value = 0;

            //}
            //if (cboUnit.SelectedValue != null)
            //{
            //    dgvPRDetails.Rows[i].Cells["Unit"].Value = cboUnit.SelectedValue.ToString();
            //}
            //else
            //{
            //    dgvPRDetails.Rows[i].Cells["Unit"].Value = 0;
            //}
            if (DR_No != null || DR_No !="")
            {
            dgvPRDetails.Rows[i].Cells["DR No"].Value = DR_No;
            }
            else
            {
                dgvPRDetails.Rows[i].Cells["DR No"].Value = 0;
            }
            //if (txtRemarksDetails.Text != null)
            //{

            dgvPRDetails.Rows[i].Cells["Remarks"].Value = Remarks;
            //}
            //else
            //{
            //    dgvPRDetails.Rows[i].Cells["Remarks"].Value = "";
            //}

            dgvPRDetails.Rows[i].Cells["IPDCons"].Value = IPDCons;
            dgvPRDetails.Rows[i].Cells["DeptCons"].Value = DeptCons;

            dgvPRDetails.Rows[i].Cells["TotalCons"].Value = TotalCons;
            foreach (DataGridViewRow row in dgvPRDetails.Rows)
            {
                row.Cells["SNo"].Value = rowindex;
                rowindex++;
            }

            txtItemID.Select();
            RefreshList();
        }
        private void cboRequisition_TextChanged(object sender, EventArgs e)
        {
            string req ="" ;//cboRequisition.Text.ToString();
            string requisition = "";
            if (req.Length > 11)
            {
                var ts = new MyClass().MakeJson(new Dictionary<string, string> { { "tag", "262" }, { "p_str_type", _Utility.store_type_id }, { "p_tr_id", req.ToString() } });

                DataTable dts = new DataTable();
                dts = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(new INVMSSR.INVMSWSClient().get(ts));
                int p = 0;


                if (dts.Rows.Count > 0)
                {
                    //  lvOpeningEntry.Items.Clear();
                    foreach (DataRow r in dts.Rows)
                    {
                        //LoadListGrid(r["ItemID"].ToString(), r["Item"].ToString(), r["StockQty"].ToString(), r["CompanyID"].ToString(), r["GroupID"].ToString(),
                        //    r["UnitID"].ToString(),
                        //    r["TypeID"].ToString(), r["ModelID"].ToString(), r["BrandID"].ToString(), r["Groups"].ToString(), r["Company"].ToString(),
                        //    r["Brand"].ToString(), r["Model"].ToString(), r["StoreTypeID"].ToString(), r["MajorGroup"].ToString(), r["ReqQty"].ToString()
                        //    , r["Dept"].ToString(), r["Unit"].ToString(), r["DR_No"].ToString(), r["Remarks"].ToString(), r["IPDCons"].ToString()
                        //    , r["DeptCons"].ToString(), r["TotalCons"].ToString());


                        requisition = r["TR_ID"].ToString();
                        p++;
                    }
                    // this.dgvProduction.Focus();
                }

              //  string requisition = req.Substring(0, 11);
                    //req.Split(", ");
                    //req.Substring(0, 12);
                
               // Console.Write(requisition);
                var t = new MyClass().MakeJson(new Dictionary<string, string> { { "tag", "260" }, { "p_pr_id", requisition.ToString() } });

                DataTable dt = new DataTable();
                dt = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(new INVMSSR.INVMSWSClient().get(t));
                int i = 0;


                if (dt.Rows.Count > 0)
                {
                    //  lvOpeningEntry.Items.Clear();
                    foreach (DataRow r in dt.Rows)
                    {
                        LoadListGrid(r["ItemID"].ToString(), r["Item"].ToString(), r["StockQty"].ToString(), r["CompanyID"].ToString(), r["GroupID"].ToString(),
                            r["UnitID"].ToString(),
                            r["TypeID"].ToString(), r["ModelID"].ToString(), r["BrandID"].ToString(), r["Groups"].ToString(), r["Company"].ToString(),
                            r["Brand"].ToString(), r["Model"].ToString(), r["StoreTypeID"].ToString(), r["MajorGroup"].ToString(), r["ReqQty"].ToString()
                            , r["Dept"].ToString(), r["Unit"].ToString(), r["DR_No"].ToString(), r["Remarks"].ToString(), r["IPDCons"].ToString()
                            , r["DeptCons"].ToString(), r["TotalCons"].ToString());



                        i++;
                    }
                    // this.dgvProduction.Focus();
                }
            }
           // Console.WriteLine(requisition);
          
        }

        private void txtCodeAllocation_KeyDown(object sender, KeyEventArgs e)
        {
            DGLedger.Visible = true;
           // txtLName.Text = "";
            //txtLCode.Text = "";
            if (e.KeyCode == Keys.Up)
            {
                DGLedger.Focus();
            }
            if (e.KeyCode == Keys.Down)
            {
                DGLedger.Focus();
            }
        }

        private void txtCodeAllocation_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Return)
            {
                if (txtCodeAllocation.Text != "")
                {
                    DGLedger.Focus();
                }
                else
                {
                    DGLedger.Visible = false;
                    // dtStartDate.Focus();

                }
            }
        }

        private void txtCodeAllocation_KeyUp(object sender, KeyEventArgs e)
        {
            long result;
            int intCheck;
            if (long.TryParse(txtCodeAllocation.Text, out result))
            {
                intCheck = 0;
            }
            else
            {
                intCheck = 1;
            }

            SearchListView(objldr, intCheck, txtCodeAllocation.Text);
        }
        private void SearchListView(IEnumerable<LedgerRO> tests, int intcheck, string searchString = "")
        {
            IEnumerable<LedgerRO> query;
            if (!(searchString.Length > 0))
            {
                query = tests;
            }
            else
            {
                if (intcheck == 1)
                {
                    query = (from test in tests
                             where test.strLedgerName.StartsWith(searchString, StringComparison.OrdinalIgnoreCase)
                             select test);
                }
                else
                {
                    query = (from test in tests
                             where test.codeAllocation.StartsWith(searchString, StringComparison.OrdinalIgnoreCase)
                             select test);
                }
            }

            DGLedger.Rows.Clear();
            try
            {
                int i = query.Count();
                int j = 0;
                if (i > 0)
                {
                    DGLedger.Rows.Add(i);
                    foreach (LedgerRO ldr in query)
                    {
                        //lstLedger.Items.Add(ldr.strLedgerName);
                        DGLedger.Rows[j].Cells[0].Value = ldr.codeAllocation;
                        DGLedger.Rows[j].Cells[1].Value = ldr.strLedgerCode;
                        DGLedger.Rows[j].Cells[2].Value = ldr.strLedgerName;
                        j = j + 1;
                    }
                    DGLedger.AllowUserToAddRows = false;
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }

        private void DGLedger_DoubleClick(object sender, EventArgs e)
        {
            if (DGLedger.SelectedRows.Count > 0)
            {
                int i = Convert.ToInt16(DGLedger.CurrentRow.Index.ToString());
                //if (Dg.Rows[i].Cells[0].Value.ToString() != "0")
                //{
                //txtLName.Text = DGLedger.Rows[i].Cells[1].Value.ToString();
                //txtLCode.Text = DGLedger.Rows[i].Cells[0].Value.ToString();
                //txtCodeAllocation.Text = DGLedger.Rows[i].Cells[2].Value.ToString();

                txtLCode.Text = DGLedger.Rows[i].Cells[1].Value.ToString();
                txtCodeAllocation.Text = DGLedger.Rows[i].Cells[0].Value.ToString();
                txtLName.Text = DGLedger.Rows[i].Cells[2].Value.ToString();


                DGLedger.Visible = false;
                //GetBankInformation();
                // dtStartDate.Focus();

            }
        }

        private void DGLedger_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Return)
            {
                int i = Convert.ToInt16(DGLedger.CurrentRow.Index.ToString());

                txtLCode.Text = DGLedger.Rows[i].Cells[1].Value.ToString();
                txtCodeAllocation.Text = DGLedger.Rows[i].Cells[0].Value.ToString();
                txtLName.Text = DGLedger.Rows[i].Cells[2].Value.ToString();
                //dtStartDate.Focus();
                DGLedger.Visible = false;
            }
        }

        private void txtBillNo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Return)
            {
                txtItemName.Select();
            }
        }

        private void txtItemName_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Return)
            {
                txtRemarksDetails.Select();
            }
        }

        private void txtItemName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down)
            {

                if (txtItemID.Text.Length == 0)
                {
                    MessageBox.Show("Please Put a Valid Name", DUtility.Utility.MessageCaptionMsg, MessageBoxButtons.OK);
                    return;
                }
                //populateDataToGrid(dgvItem, cboStoreType.SelectedValue.ToString(), cboStoreLocation.SelectedValue.ToString());
                dgvItem.Focus();

            }
        }

        private void txtMrrQuantity_KeyDown(object sender, KeyEventArgs e)
        {
            //if (e.KeyCode == Keys.Enter)
            //{
            //    e.Handled = true;
            //    SendKeys.Send("{TAB}");

            //}
            AmountSummary();
        }

        private void txtURate_KeyDown(object sender, KeyEventArgs e)
        {
            //if (e.KeyCode == Keys.Enter)
            //{
            //    e.Handled = true;
            //    SendKeys.Send("{TAB}");

            //}
            AmountSummary();
        }

        private void txtMrrQuantity_TextChanged(object sender, EventArgs e)
        {
            AmountSummary();
        }

        private void txtURate_TextChanged(object sender, EventArgs e)
        {
            AmountSummary();
        }

        private void btnCloseclk_Click(object sender, EventArgs e)
        {

        }

        private void btnAddItem_Click(object sender, EventArgs e)
        {

        }

        private void txtQuantity_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click_1(object sender, EventArgs e)
        {
            if (Utility.ParseFloat(txtTotal.Text) > 0)
            {
                if (Utility.ParseFloat(txtURate.Text) == 0)
                {
                    MessageBox.Show("Please put item rate");
                    txtURate.Select();
                    return;
                }


                ButtonAdd();  

              //  txtItemName.Text = string.Empty;
                Set_Total();
            }
            else
            {
                MessageBox.Show("Total Amount must be non-negative", "Caution"); return;
            }

        }

        private void txtMrrQuantity_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Return)
            {
                txtURate.Select();
            }
        }

        private void txtURate_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Return)
            {
                btnAdd.Select();
            }
        }

        private void fdt_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Return)
            {
                txtItemName.Select();
            }
        }

        private void dgvPRDetails_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvPRDetails.IsCurrentCellDirty) { dgvPRDetails.CommitEdit(DataGridViewDataErrorContexts.Commit); return; }
            if (dgvPRDetails.CurrentRow.Index <= -1) { return; }
            Set_Total();

        }
        private void Set_Total()
        {
            double d = 0;
            foreach (DataGridViewRow r in dgvPRDetails.Rows)
            {
                d += double.Parse(r.Cells["Amount"].EditedFormattedValue.ToString());
            }
          //  lblTotalItem.Text = dg_grn.Rows.Count.ToString();
            lblNetTotal.Text = Math.Round(d, 0, MidpointRounding.AwayFromZero).ToString();
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            PrintReport(txtPrId.Text);
        }

        private void radInventory_CheckedChanged(object sender, EventArgs e)
        {
           
        }

        private void radInventory_Click(object sender, EventArgs e)
        {
            GetLedgerInformation("Ledger");
        }

        private void radPharmacy_Click(object sender, EventArgs e)
        {
            GetLedgerInformation("Ledger");
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {
            
        }

        private void txtLName_TextChanged(object sender, EventArgs e)
        {

        }

        private void radPharmacy_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void panel2_Click(object sender, EventArgs e)
        {
            DGLedger.Visible = false;
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {

            if (radInventory.Checked == true)
            {
                frmReportViewer objfrm = new frmReportViewer();
                objfrm.selector = ViewerSelector.ForwadedManualBill;
                objfrm.strFromDate = mskFDate.Text;
                objfrm.strToDate = mskTDate.Text;
                objfrm.ShowDialog();
            }
            else if (radPharmacy.Checked == true)
            {
                frmReportViewer objfrm = new frmReportViewer();
                objfrm.selector = ViewerSelector.ForwadedPharManualBill;
                objfrm.strFromDate = mskFDate.Text;
                objfrm.strToDate = mskTDate.Text;
                objfrm.ShowDialog();
            }
        }

        

    }
}
