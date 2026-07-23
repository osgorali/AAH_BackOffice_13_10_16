using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Linq;
using System.Windows.Forms;
using AH.DUtility;
using AH.ModuleController.ATMSSR;
using AH.ModuleController.UI.INVMS;

namespace AH.ModuleController.UI.ATMS.Forms
{
    public partial class frmBuildingFollrConfig : AH.Shared.UI.frmSmartFormStandard
    {
        ATMSSR.ATMSWSClient atms = new ATMSSR.ATMSWSClient();
        public string DeptId { get; set; }
        public frmBuildingFollrConfig()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {

            List<string> vf = new List<string>() { "cboBuilding", "cboFromFloor", "cboToFloor" };
            Control control = Utility.ReqFieldValidator(this,vf);
            
            if (control != null)
            {
                MessageBox.Show(Utility.getFMS(control.Name) + Utility.Req, Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                control.Focus();
                return;
            }
            if (cboBuilding.SelectedValue == null) { MessageBox.Show("Please select building. Try Again!"); return; }
            if (cboFromFloor.SelectedValue == null || cboFromFloor.SelectedIndex == 0) { MessageBox.Show("Please select from floor. Try again!"); return; }
           // if (cboToFloor.SelectedValue == null || cboToFloor.SelectedIndex == 0) { MessageBox.Show("Please select to floor. Try again!"); return; }
        
        
            //if(Utility.IsDuplicateFoundInList(lvStoreLocation,1,txtBuildingName.Text
            //    ))
            //{
            //    MessageBox.Show("This building name already exist");
            //    return;
            //}
            try
            {
                int is_act = 0;
                //if (cboActive.SelectedIndex == 0)
                //{
                //    is_act = 1;
                //}
                //else
                //{
                //    is_act = 0;
                //}
                DataTable dt = new DataTable();
                dt = new DataTable();
                dt = new AH.ModuleController.UI.INVMS.MyClass().GetTable(new Dictionary<string, string> { { "tag", "432" }, { "p_from_floor", cboFromFloor.SelectedValue.ToString() }, { "p_to_floor", cboToFloor.SelectedValue.ToString() } });
                //dt = new MyClass().GetTable(new Dictionary<string, string> { { "tag", "250" }, { "p_tag", tag_no } });
                if (dt.Rows.Count == 0) { return; }



                //  dg_search.Enabled = false;
                //int k = 0;
                //lvStoreLocation.Items.Clear();
                string s = string.Empty;
                double stockQty = 0;
                int d = 0;
                var k ="";
                foreach (DataRow r in dt.Rows)
                {
                    s = r["floor_id"].ToString();



                    k = new AH.ModuleController.UI.INVMS.MyClass().GetStatus(new INVMSSR.INVMSWSClient().set(new AH.ModuleController.UI.INVMS.MyClass().MakeJson(new Dictionary<string, string>{{"tag","422"},
       
                            {"p_build_id",cboBuilding.SelectedValue.ToString()},{"p_string",s},
                            //,{"p_from_floor",cboFromFloor.SelectedValue.ToString()},{"p_to_floor",cboToFloor.SelectedValue.ToString()},
                           {"p_entry_by",Utility.UserId},{"p_comp_id",Utility.CompanyID},{"p_loc_id",Utility.LocationID},{"p_mac_id",Utility.LocationID}
                            })));


                    d++;

                }

               // string s_data = s + ",";

                MessageBox.Show("Data inserted successfully!");
               


                ClearAll();
                txtBuildingId.Text = k;
                LoadListView();
            
            }
           
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

         }

        private void ClearAll()
        {
            cboBuilding.SelectedIndex = 0;
            cboFromFloor.SelectedIndex = 0;
            cboToFloor.SelectedIndex = 0;

           // if (cboBuilding.SelectedValue == null) { MessageBox.Show("Please select building. Try Again!"); return; }
            //if (cboFromFloor.SelectedValue == null || cboFromFloor.SelectedIndex == 0) { MessageBox.Show("Please select from floor. Try again!"); return; }
           // if (cboToFloor.SelectedValue == null || cboToFloor.SelectedIndex == 0) { MessageBox.Show("Please select to floor. Try again!"); return; }
        }
        private PhysicalStoreLocation populateStoreLoc()
        {
            PhysicalStoreLocation ostore = new PhysicalStoreLocation();
            ostore.ID = txtBuildingId.Text;
            //ostore.Name = txtBuildingName.Text;
           // ostore.Block = txtBlockNo.Text;
           // ostore.Phone = txtPhoneNo.Text;
          //  ostore.ContactPerson = txtContactPerson.Text;
          //  ostore.Remarks = txtRemarks.Text;
           // ostore.Priority = txtPriority.Text;
          //  ostore.DepartmentId = cboDepartment.SelectedValue.ToString();

            StoreTypeSCM ostrtype = new StoreTypeSCM();
           // ostrtype.strTypeID = cboStoreType.SelectedValue.ToString();
            ostore.StoreType = ostrtype;

          
          //  ostore.BuildingID = cboBuilding.SelectedValue.ToString();
          //  ostore.Floors = short.Parse(cboFloorNo.SelectedValue.ToString());
          
          

            EntryParameter ep = new EntryParameter();
            ep.CompanyID = Utility.CompanyID;
            ep.EntryBy = Utility.UserId;
            ep.LocationID = Utility.LocationID;
            ep.MachineID = Utility.MachineID;

            ostore.EntryParameter = ep;
            ostore.StoreType = ostrtype;
            return ostore;
        }
        private void Load_to_floor()
        {
            try
            {

                DataTable dt = new DataTable();
                dt = new MyClass().GetTable(new Dictionary<string, string> { { "tag", "421" } });
                if (dt.Rows.Count == 0) { return; }
               // cboToFloor.DataSource = dt;
                //cboToFloor.DisplayMember = "DEPT_NAME";
               // cboToFloor.ValueMember = "DEPT_ID";


            }
            catch
            {
                MessageBox.Show("User Access  required for loading to floor.", "warning", MessageBoxButtons.OK, MessageBoxIcon.Warning); return;
            }



        }
        private void Load_from_floor()
        {
            try
            {

                DataTable dt = new DataTable();
                dt = new MyClass().GetTable(new Dictionary<string, string> { { "tag", "420" } });
                if (dt.Rows.Count == 0) { return; }
                cboFromFloor.DataSource = dt;
                cboFromFloor.DisplayMember = "DEPT_NAME";
                cboFromFloor.ValueMember = "DEPT_ID";


            }
            catch
            {
                MessageBox.Show("User Access  required for loading from floor.", "warning", MessageBoxButtons.OK, MessageBoxIcon.Warning); return;
            }



        }
        private void frmStoreLocation_Load(object sender, EventArgs e)
        {
            
            List<short> listvalues = atms.GetNumbers(0, 12).ToList();
           // cboFloorNo.DataSource = listvalues;

          //  cboStoreType.ValueMember = "strTypeID";
          //  cboStoreType.DisplayMember = "TypeTitle";
         //   cboStoreType.DataSource = new BindingSource(atms.LoadAssetStoreType(), null);

          //  cboBuilding.DisplayMember = "Value";
           // cboBuilding.ValueMember = "Key";
           // cboBuilding.DataSource = new BindingSource(atms.GetBuildingDict("D"),null);

            cboBuilding.DisplayMember = "Value";
            cboBuilding.ValueMember = "Key";
            cboBuilding.DataSource = new BindingSource(atms.GetBuildingDict("D"), null);

            FormatGrid();
            LoadListView();
            btnEdit.Enabled = false;


            if (DeptId != "")
            {
                List<Department> dept = atms.GetAssetDept().ToList();
             //   cboDepartment.ValueMember = "DepartmentID";
              //  cboDepartment.DisplayMember = "DepartmentTitle";
              //  cboDepartment.DataSource = dept;
              //  cboDepartment.SelectedValue = DeptId;
               
            }
            else
            {
                List<Department> dept = atms.GetAssetDept().ToList();
              //  cboDepartment.ValueMember = "DepartmentID";
             //   cboDepartment.DisplayMember = "DepartmentTitle";
              //  cboDepartment.DataSource = dept;
            }
            Load_from_floor();
            Load_to_floor();

            
        }
        private void FormatGrid()
        {
            
            lvStoreLocation.CheckBoxes = false;
            lvStoreLocation.Columns.Add("ID", 0, HorizontalAlignment.Left);
            lvStoreLocation.Columns.Add("Building", 500, HorizontalAlignment.Left);
            lvStoreLocation.Columns.Add("Floor", 300, HorizontalAlignment.Left);
           // lvStoreLocation.Columns.Add("Floor", 100, HorizontalAlignment.Left);
            lvStoreLocation.Columns.Add("Active", 100, HorizontalAlignment.Left);
            //lvStoreLocation.Columns.Add("ContactPerson", 150, HorizontalAlignment.Left);
            //lvStoreLocation.Columns.Add("Remarks", 0, HorizontalAlignment.Left);
        }
        private void LoadListView()
        {
            lvStoreLocation.Items.Clear();

            DataTable dt = new DataTable();
            dt = new DataTable();
            dt = new AH.ModuleController.UI.INVMS.MyClass().GetTable(new Dictionary<string, string> { { "tag", "423" }, { "p_build_id", cboBuilding.SelectedValue.ToString() } });
            //dt = new MyClass().GetTable(new Dictionary<string, string> { { "tag", "250" }, { "p_tag", tag_no } });
            if (dt.Rows.Count == 0) { return; }



          //  dg_search.Enabled = false;
            int k = 0;
           
            double stockQty = 0;
            foreach (DataRow r in dt.Rows)
            {

                ListViewItem itm = new ListViewItem(r["id"].ToString());
                itm.SubItems.Add(r["B_NAME"].ToString());
                itm.SubItems.Add(r["floor_name"].ToString());
                // itm.SubItems.Add(loc.Floors.ToString());
                itm.SubItems.Add(r["is_active"].ToString());

                lvStoreLocation.Items.Add(itm);




                k++;

            }

            ///////////////////////////////////




            //lvStoreLocation.Items.Clear();
            ////List<PhysicalStoreLocation> phloc = atms.GetPhysicalStoreLoc().ToList();
            //List<PhysicalStoreLocation> phloc = atms.GetAssetMastLoc().ToList();
            

            //foreach (PhysicalStoreLocation loc in phloc)
            //{
            //    ListViewItem itm = new ListViewItem(loc.ID);
            //    itm.SubItems.Add(loc.Name.ToString());
            //    itm.SubItems.Add(loc.BuildingID.ToString());
            //   // itm.SubItems.Add(loc.Floors.ToString());
            //    itm.SubItems.Add(loc.Phone.ToString());
              
            //    lvStoreLocation.Items.Add(itm);
            //}
        }
        private void LoadListViewByStoreType(string strtype)
        {
            
        }
        private void RefreshGrid()
        {
            LoadListView();
        }

        private void lvStoreLocation_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lvStoreLocation.SelectedItems.Count > 0)
            {
                ListViewItem itm = lvStoreLocation.SelectedItems[0];
                txtBuildingId.Text = itm.SubItems[0].Text;
                //txtBuildingName.Text = itm.SubItems[1].Text;
               // txtBuildingNameBang.Text = itm.SubItems[2].Text;
                int index = 0;
                if (itm.SubItems[3].Text.ToString().Trim() == "Active")
                {
                    index = 0;
                }
                else
                {
                    index = 1;
                }
               // cboActive.SelectedIndex = index;
              //  txtBlockNo.Text = itm.SubItems[3].Text;
               // cboStoreType.Text = itm.SubItems[4].Text;
               // cboFloorNo.Text = itm.SubItems[3].Text;
               // txtPhoneNo.Text = itm.SubItems[3].Text;
               // txtContactPerson.Text = itm.SubItems[4].Text;
                //txtPriority.Text = itm.SubItems[8].Text;
               // txtRemarks.Text = itm.SubItems[5].Text;
            }
            btnEdit.Enabled = true;
            btnSave.Enabled = false;
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            try
            {
                int is_act = 0;
                //if (cboActive.SelectedIndex == 0)
                //{
                //    is_act = 1;
                //}
                //else
                //{
                //    is_act = 0;
                //}

                var k = new AH.ModuleController.UI.INVMS.MyClass().GetStatus(new
                    INVMSSR.INVMSWSClient().set(new AH.ModuleController.UI.INVMS.MyClass().MakeJson(new Dictionary<string, string>{{"tag","419"},
       
       {"p_build_id",txtBuildingId.Text}, {"p_name",""}
        ,{"p_name_bangla",""},{"is_active",is_act.ToString()},
       {"p_entry_by",Utility.UserId},{"p_comp_id",Utility.CompanyID},{"p_loc_id",Utility.LocationID},{"p_mac_id",Utility.LocationID}
        })));


                ClearAll();
                txtBuildingId.Text = k;
                LoadListView();




               // PhysicalStoreLocation ostore = this.populateStoreLoc();
               // short i = atms.ModifyPhysicalStoreLoc(ostore);

                //if (i == 0)
                //{
                //    MessageBox.Show(Utility.UpdateMsg, Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                //}
                //else if (i > 0)
                //{
                //    MessageBox.Show(Utility.UpdateMsg, Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Information);
                //    //btnNew.PerformClick();
                //    txtBuildingName.Select();
                //    //RefreshGrid();
                //    //LoadListViewByStoreType(cboStoreType.SelectedValue.ToString());
                //}
            }
           
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            btnEdit.Enabled = false;
            btnSave.Enabled = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmTagMaster oserch = new frmTagMaster();
            oserch.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            frmRegistration ofrmReg = new frmRegistration();
            ofrmReg.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            frmRegistrationSearch ofrmReg = new frmRegistrationSearch();
            ofrmReg.ShowDialog();
        }

        private void btnWriteOff_Click(object sender, EventArgs e)
        {
            frmDiscard ofrmdis = new frmDiscard("W");
            ofrmdis.ShowDialog();
        }

        private void btnSalesTo_Click(object sender, EventArgs e)
        {
            frmDiscard ofrmdis1 = new frmDiscard("S");
            ofrmdis1.ShowDialog();
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            frmGroupAssign fdgfd = new frmGroupAssign();
            fdgfd.ShowDialog();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            frmDepreciationCalcultion ofDepCalc = new frmDepreciationCalcultion();
            ofDepCalc.ShowDialog();
        }

        private void cboBuilding_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadListView();
        }
    }
}
