using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using AH.DUtility;
using System.Linq;
using AH.ModuleController.ACMSSR;
using AH.ModuleController.AccountsMSSR;


namespace AH.ModuleController.UI.ACMS.Forms
{
    public partial class frmSupplierDueList : AH.Shared.UI.frmSmartFormStandard
    {
         AccountsMSSR.ACCMSWSClient accmSc = new AccountsMSSR.ACCMSWSClient();

        private bool accecibility;
        private string VActive = "";
        public frmSupplierDueList()
        {
            InitializeComponent();
            this.accecibility = true;
        }
        public frmSupplierDueList(string x)
        {
            InitializeComponent();
            this.accecibility = false;

        }

        UserGroupAssign oUserGroupAssign = new UserGroupAssign();
        List<UserGroupAssign> oUserGroupAssigns = new List<UserGroupAssign>();
        AH.ModuleController.AccountsMSSR.EntryParameter oEntryParameter = new AH.ModuleController.AccountsMSSR.EntryParameter();
       

        private void LoadModule()
        {
           // cboModule.ValueMember = "Key";
          //  cboModule.DisplayMember = "Value";
          //  if (accecibility)
             //   cboModule.DataSource = new BindingSource(Utility.GetModuleNames(), null);
           // else {
               // cboModule.DataSource = new BindingSource(Utility.GetModuleNames("x"), null);
           // }
        }
        private void LoadUserGroupCombo()
        {
          //  List<UserGroup> oUserGroupBOs = new List<UserGroup>();
           // oUserGroupBOs = clnt.GetsUserGroupCbo().ToList();
            //cboUserGroup.DataSource = oUserGroupBOs;
           // cboUserGroup.DisplayMember = "GroupTitle";
           // cboUserGroup.ValueMember = "GroupID";
        }

        #region CreateGridAllUser
        public DataGridViewCheckBoxColumn Create_Grid_Column_chk(string pname, string htext, int cwidth, Boolean visibility, DataGridViewContentAlignment Algin, bool IsReadOnly, bool Isfrozen, string columnType)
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
        private DataGridViewTextBoxColumn CreateAllUserGrid(string pname, string htext, int cwidth, Boolean true_false, string font, int fontsize, DataGridViewContentAlignment Algin)
        {
            DataGridViewTextBoxColumn Deptcolumn = new DataGridViewTextBoxColumn();
            Deptcolumn.DataPropertyName = pname;
            Deptcolumn.HeaderText = htext;
            Deptcolumn.DefaultCellStyle.ForeColor = Color.Black;
            Deptcolumn.DefaultCellStyle.BackColor = Color.White;
            Deptcolumn.Visible = true_false;
            Deptcolumn.DefaultCellStyle.Alignment = Algin;
            Deptcolumn.Width = cwidth;
            Deptcolumn.ReadOnly = true;
            Deptcolumn.DefaultCellStyle.Font = new Font(font, fontsize, FontStyle.Regular);

            return Deptcolumn;
        }
        private void AllUser_Grid()
        {
            grdAllUser.Columns.Add(Create_Grid_Column_chk("CheckBox", "", 30, true, DataGridViewContentAlignment.BottomLeft, false, false, "checkbox"));
            grdAllUser.Columns.Add(CreateAllUserGrid("party_name", "Supplier Name", 360, true, "Microsoft Sans Serif", 8, DataGridViewContentAlignment.MiddleLeft));
            grdAllUser.Columns.Add(CreateAllUserGrid("produce_details", "Details for Due", 360, true, "Microsoft Sans Serif", 8, DataGridViewContentAlignment.TopLeft));
            grdAllUser.Columns.Add(CreateAllUserGrid("Amount", "Amount", 100, true, "Microsoft Sans Serif", 8, DataGridViewContentAlignment.MiddleLeft));
           // grdAllUser.Columns.Add(CreateAllUserGrid("remarks", "Remarks", 150, true, "Microsoft Sans Serif", 8, DataGridViewContentAlignment.MiddleCenter));
            grdAllUser.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.TopCenter;
        }
        #endregion

        #region CreateAssignUser
        private DataGridViewTextBoxColumn CreateAssignUser(string pname, string htext, int cwidth, Boolean true_false, string font, int fontsize, DataGridViewContentAlignment Algin)
        {
            DataGridViewTextBoxColumn Deptcolumn = new DataGridViewTextBoxColumn();
            Deptcolumn.DataPropertyName = pname;
            Deptcolumn.HeaderText = htext;
            Deptcolumn.DefaultCellStyle.ForeColor = Color.Black;
            Deptcolumn.DefaultCellStyle.BackColor = Color.White;
            Deptcolumn.Visible = true_false;
            Deptcolumn.DefaultCellStyle.Alignment = Algin;
            Deptcolumn.Width = cwidth;
            Deptcolumn.ReadOnly = true;
            Deptcolumn.DefaultCellStyle.Font = new Font(font, fontsize, FontStyle.Regular);

            return Deptcolumn;
        }
        private void AssignUser_Grid()
        {
          //  grdAssignUser.Columns.Add(Create_Grid_Column_chk("", "", 20, true, DataGridViewContentAlignment.BottomLeft, false, false, "checkbox"));
           // grdAssignUser.Columns.Add(CreateAllUserGrid("EmpID", "Emp ID", 70, true, "Microsoft Sans Serif", 8, DataGridViewContentAlignment.MiddleLeft));
           // grdAssignUser.Columns.Add(CreateAllUserGrid("NickName", "Nick Name", 200, true, "Microsoft Sans Serif", 8, DataGridViewContentAlignment.TopLeft));
            //grdAssignUser.Columns.Add(CreateAllUserGrid("Department", "Department Name", 200, true, "Microsoft Sans Serif", 8, DataGridViewContentAlignment.MiddleCenter));
          //  grdAssignUser.Columns.Add(CreateAllUserGrid("Designation", "Designation", 200, true, "Microsoft Sans Serif", 8, DataGridViewContentAlignment.MiddleLeft));
          //  grdAssignUser.Columns.Add(CreateAllUserGrid("unit", "Unit Name", 150, true, "Microsoft Sans Serif", 8, DataGridViewContentAlignment.MiddleCenter));
           // grdAssignUser.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.TopCenter;
        }
        #endregion

        private void grid_data_bind(string from_date, string to_date)
        {
            grdAllUser.Rows.Clear();
            grdAllUser.AllowUserToAddRows = true;
            // List<User> oUserBOs = new List<User>();
            List<Billling> oUserBOs = accmSc.GetSupplierDueList("Due", from_date, to_date).ToList();
            if (oUserBOs.Count > 0)
            {
                // oUserBOs = clnt.GetsUserNotAssigned(ModuleID, GroupID).ToList();
                for (int r = 0; r < oUserBOs.Count; r++)
                {
                    grdAllUser.Rows.Add();
                }
                int strdpt = 0;
                for (int rcont = 0; rcont < oUserBOs.Count; rcont++)
                {
                    grdAllUser[0, rcont].Value = false;


                    grdAllUser[1, strdpt].Value = oUserBOs[strdpt].VendorName.ToString();
                    grdAllUser[2, strdpt].Value = oUserBOs[strdpt].suppType.ToString();
                    grdAllUser[3, strdpt].Value = oUserBOs[strdpt].BillAmount.ToString();

                    //  grdAllUser[4, strdpt].Value = oUserBOs[strdpt].DepartmentUnit.UnitTitle.ToString();
                    strdpt++;

                }
                grdAllUser.AllowUserToAddRows = false;
            }

          //  List<Billling> oUserBOs = new List<Billling>();
        }

        private void grid_data_AssignedUser()
        {
            //if (cboModule.SelectedValue.ToString() == "")
            //{
            //    MessageBox.Show("Provide Module");
            //    return;
            //}
            //if (cboUserGroup.SelectedValue.ToString() == "")
            //{
            //    MessageBox.Show("Provide User Group");
            //    return;
            //}
            //grdAssignUser.Rows.Clear();
            //oUserBOs = clnt.GetsAssignedUser(cboModule.SelectedValue.ToString(), cboUserGroup.SelectedValue.ToString()).ToList();
            //for (int r = 0; r < oUserBOs.Count; r++)
            //{
            //    grdAssignUser.Rows.Add();
            //}

            //int strdpt = 0;
            //for (int rcont = 0; rcont < oUserBOs.Count; rcont++)
            //{            
            //    grdAssignUser[0, rcont].Value = false; 
            //    grdAssignUser[1, strdpt].Value = oUserBOs[strdpt].EmpID.ToString();
            //    grdAssignUser[2, strdpt].Value = oUserBOs[strdpt].NickName.ToString();
           
            //    grdAssignUser[3, strdpt].Value = oUserBOs[strdpt].Designation.DesignationTitle.ToString();
            //    grdAssignUser[4, strdpt].Value = oUserBOs[strdpt].DepartmentUnit.UnitTitle.ToString();
            //    strdpt++;
            //}
            grdAllUser.AllowUserToAddRows = false;
        }

        private void frmAssignUser_Load(object sender, EventArgs e)
        {
            AllUser_Grid();
            AssignUser_Grid();
            LoadModule();
            LoadUserGroupCombo();
            AddCheckBoxHeader();
            AddCheckBoxHeaderForUnassignGrid();
        }

        private void AddCheckBoxHeader()
        {
            Rectangle rect = grdAllUser.GetCellDisplayRectangle(0, -1, true);
            rect.X = rect.Location.X + (rect.Width / 4);
            rect.Y = 4;
            CheckBox checkboxHeader = new CheckBox();
            checkboxHeader.Name = "checkboxHeader";
            checkboxHeader.Size = new Size(13, 13);
            checkboxHeader.Location = rect.Location;
            checkboxHeader.CheckedChanged += new EventHandler(checkboxHeader_CheckedChanged);
            grdAllUser.Controls.Add(checkboxHeader);

        }
        private void checkboxHeader_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox headerBox = ((CheckBox)grdAllUser.Controls.Find("checkboxHeader", true)[0]);   
            for (int i = 0; i < grdAllUser.RowCount; i++)
            {
                grdAllUser.Rows[i].Cells[0].Value = headerBox.Checked;
            }
        }
        private void AddCheckBoxHeaderForUnassignGrid()
        {
            //Rectangle rect = grdAssignUser.GetCellDisplayRectangle(0, -1, true);
            //rect.X = rect.Location.X + (rect.Width / 4);
            //rect.Y = 4;
            //CheckBox checkboxHeader = new CheckBox();
            //checkboxHeader.Name = "checkboxHeader";
            //checkboxHeader.Size = new Size(13, 13);
            //checkboxHeader.Location = rect.Location;
            //checkboxHeader.CheckedChanged += new EventHandler(checkboxHeader_CheckedUnassign);
            //grdAssignUser.Controls.Add(checkboxHeader);

        }
        private void checkboxHeader_CheckedUnassign(object sender, EventArgs e)
        {
            //CheckBox headerBox = ((CheckBox)grdAssignUser.Controls.Find("checkboxHeader", true)[0]);
            //for (int i = 0; i < grdAssignUser.RowCount; i++)
            //{
            //    grdAssignUser.Rows[i].Cells[0].Value = headerBox.Checked;
            //}
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            List<string> vf = new List<string>() { "cboModule", "cboUserGroup" };
            Control control = Utility.ReqFieldValidator(this, vf);
            if (control != null)
            {
                MessageBox.Show(Utility.getFMS(control.Name) + Utility.Req, Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                control.Focus();
                return;
            }


            UserIDs = "";

          

            try
            {
                if (UserIDs == "" && grdAllUser.Rows.Count <= 0)
                {
                    MessageBox.Show("Provide Data First");
                    return;
                }
               
                if (UserIDs == "" && grdAllUser.Rows.Count > 0)
                {
                    for (int i = 0; i < grdAllUser.Rows.Count; i++)
                    {
                        if (Convert.ToBoolean(grdAllUser.Rows[i].Cells[0].Value) == true && grdAllUser.Rows[i].Cells[1].Value != null)
                        {
                          
                                    UserIDs = grdAllUser.Rows[i].Cells[1].Value.ToString() + ":" + UserIDs;
                               
                        
                        }
                    }

                }
                if (MessageBox.Show("Are You Sure to Assign?", "Close Application", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    VActive = "1";
                  // clnt.SaveLoginHistory(LoginHistory());
                  
                  //  short i = clnt.SaveUserGroupAssign(PopulateObject());
                   
                    //if (i == 1)
                    //{
                    //    MessageBox.Show(Utility.InsertMsg, Utility.MessageSuccessCaption, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    //    btnLoad.PerformClick();
                      
                    //}
                    //else if (i == 2)
                    //{
                    //    MessageBox.Show("Object Is not Assign Yet,Please check !!!", Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    //}
                    //else
                    //{
                    //    MessageBox.Show(Utility.MistakeMsg, Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    //}

                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }


          
       }

        List<int>rows = new List<int>();
        private void AddRemoveFromGrid(DataGridView fromGrid, DataGridView toGrid)
        {
            rows.Clear();
            for (int i = 0; i <fromGrid.Rows.Count; i++)
            {
                if (Convert.ToBoolean(fromGrid.Rows[i].Cells[0].Value) == true && fromGrid.Rows[i].Cells[1].Value!=null)
                {
                    string[] row = new string[] { fromGrid.Rows[i].Cells[0].Value.ToString(), fromGrid.Rows[i].Cells[1].Value.ToString(), fromGrid.Rows[i].Cells[2].Value.ToString(), fromGrid.Rows[i].Cells[3].Value.ToString(), fromGrid.Rows[i].Cells[4].Value.ToString() };
                    
                    AddRowsToCollection(toGrid, row);
                    rows.Add(i);
                }
            }

            ResetCheckBox(toGrid);
            for (int i = rows.Count-1; i >=0; i--)
            {
                fromGrid.Rows.RemoveAt(rows[i]);
            }
           
        }

        private void ResetCheckBox(DataGridView dtv)
        {
            foreach (DataGridViewRow row in dtv.Rows)
            {
                DataGridViewCheckBoxCell chk = (DataGridViewCheckBoxCell)row.Cells[0];
                chk.Value = CheckState.Unchecked;
            }
         
        }
        private void AddRowsToCollection(DataGridView dtv, string[] row)
        {
            DataGridViewRow rw = new DataGridViewRow();
            dtv.Rows.Insert(0, row);
        }


        private string UserIDs = "";

        private UserGroupAssign PopulateObject()
        {
           // EntryParameter oEntryParameter = new EntryParameter();
            UserGroup oUserGroup = new UserGroup();
           // Module oModule = new Module();

           // oModule.ModuleID = cboModule.SelectedValue.ToString();
          //  oUserGroupAssign.EmpIDs = UserIDs;
          
          ////  oUserGroup.GroupID = cboUserGroup.SelectedValue.ToString();
          //  oEntryParameter.Active = VActive;
          //  oEntryParameter.Version = "1";
          //  oEntryParameter.EntryBy = Utility.UserId;
          //  oEntryParameter.CompanyID = Utility.CompanyID;
          //  oEntryParameter.LocationID = Utility.LocationID;
          //  oEntryParameter.MachineID = Utility.MachineID;
          //  oUserGroupAssign.EntryParameter = oEntryParameter;
          //  oUserGroupAssign.UserGroup = oUserGroup;
          //  oUserGroupAssign.Module = oModule;

            return oUserGroupAssign;
        }
        private AccessControl LoginHistory()
        {
            AccessControl OAcc = new AccessControl();
            //EntryParameter oEntryParameter = new EntryParameter();
            //oEntryParameter.EntryBy = Utility.UserId;
            //oEntryParameter.CompanyID = Utility.CompanyID;
            //oEntryParameter.LocationID = Utility.LocationID;
            //oEntryParameter.MachineID = Utility.MachineID;
            //OAcc.EntryParameter = oEntryParameter;
       
            return OAcc;
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            List<string> vf = new List<string>() { "cboModule", "cboUserGroup"};
            Control control = Utility.ReqFieldValidator(this, vf);
            if (control != null)
            {
                MessageBox.Show(Utility.getFMS(control.Name) + Utility.Req, Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                control.Focus();
                return;
            }

           

            UserIDs = "";

            //for (int i = 0; i < grdAssignUser.Rows.Count; i++)
            //{
            //    if (grdAssignUser.Rows[i].Cells[1].Value != null)
            //    {
            //        if (UserIDs != "")
            //        {
            //            UserIDs = grdAssignUser.Rows[i].Cells[1].Value.ToString()+ ":" +  UserIDs;
            //        }
            //        if (UserIDs == "")
            //        {
            //            UserIDs = grdAssignUser.Rows[i].Cells[1].Value.ToString() + ":";
            //        }
                 
            //    }
            //}

            try
            {
                if (UserIDs == "" && grdAllUser.Rows.Count<=0)
                {
                    MessageBox.Show("Provide Data First");
                    return;
                }
                if (UserIDs == "" && grdAllUser.Rows.Count >0)
                {
                    //for (int i = 0; i < grdAssignUser.Rows.Count; i++)
                    //{
                    //    if (grdAllUser.Rows[i].Cells[1].Value != null)
                    //    {
                    //        if (UserIDs != "")
                    //        {
                    //            UserIDs = UserIDs + ":" + grdAllUser.Rows[i].Cells[1].Value.ToString();
                    //        }
                    //        if (UserIDs == "")
                    //        {
                    //            UserIDs = grdAllUser.Rows[i].Cells[1].Value.ToString();
                    //        }
                        
                    //    }
                    //}
                   
                }
                if (MessageBox.Show("Are You Sure to Assign?", "Close Application", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    //clnt.SaveLoginHistory(LoginHistory());
                  
                    //short i = clnt.SaveUserGroupAssign(PopulateObject());
                 
                    //if (i == 1)
                    //{
                    //    MessageBox.Show(Utility.InsertMsg, Utility.MessageSuccessCaption, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    //    btnNew.PerformClick();
                    //}
                    //else if(i==2)
                    //{
                    //    MessageBox.Show("Object Is not Assign Yet,Please check !!!", Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);                       
                    //}
                    //else
                    //{
                    //    MessageBox.Show(Utility.MistakeMsg, Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    //}

                }
                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

           
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            if (fdt.Value != null && tdt.Value != null)
            {
                //if (cboModule.SelectedValue.ToString() != "" && cboUserGroup.SelectedValue.ToString() != "")
              //  {
                grid_data_bind(fdt.Value.ToShortDateString(), tdt.Value.ToShortDateString());
               // }
            }

            grid_data_AssignedUser();
        }

        private void grdAssignUser_MouseDoubleClick_1(object sender, MouseEventArgs e)
        {
           

          

        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
           

            List<string> vf = new List<string>() { "cboModule", "cboUserGroup" };
            Control control = Utility.ReqFieldValidator(this, vf);
            if (control != null)
            {
                MessageBox.Show(Utility.getFMS(control.Name) + Utility.Req, Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                control.Focus();
                return;
            }
         
            UserIDs = "";
            try
            {
                //if (UserIDs == "" && grdAssignUser.Rows.Count <= 0)
                //{
                //    MessageBox.Show("Provide Data First");
                //    return;
                //}

                //if (UserIDs == "" && grdAssignUser.Rows.Count > 0)
                //{
                //    for (int i = 0; i < grdAssignUser.Rows.Count; i++)
                //    {
                //        if (Convert.ToBoolean(grdAssignUser.Rows[i].Cells[0].Value) == true && grdAssignUser.Rows[i].Cells[1].Value != null)
                //        {  
                //            UserIDs = grdAssignUser.Rows[i].Cells[1].Value.ToString() + ":" + UserIDs;
                //        }
                //    }

                //}
                if (MessageBox.Show("Are You Sure to UnAssign?", "Close Application", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    //VActive = "0";
                    //clnt.SaveLoginHistory(LoginHistory());
                    //short i = clnt.SaveUserGroupAssign(PopulateObject());
                    //if (i == 1)
                    //{
                    //    MessageBox.Show(Utility.UpdateMsg , Utility.MessageSuccessCaption, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    //    btnLoad.PerformClick();
                    
                    //}
                    //else if (i == 2)
                    //{
                    //    MessageBox.Show("Object Is not Assign Yet,Please check !!!", Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    //}
                    //else
                    //{
                    //    MessageBox.Show(Utility.MistakeMsg, Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    //}

                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }


        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            grdAllUser.Rows.Clear();
            //grdAssignUser.Rows.Clear();

        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            //if (cboModule.SelectedValue != null && cboUserGroup.SelectedValue != null)
            //{
            //    if (cboModule.SelectedValue.ToString() != "" && cboUserGroup.SelectedValue.ToString() != "")
            //    {
            if (txtSearch.Text.Length >= 4)
            {
                        for (int row = 0; row < grdAllUser.Rows.Count; row++)
                        {
                            if (grdAllUser.Rows[row].Cells[1].Value.ToString() == txtSearch.Text)
                                grdAllUser.Rows[row].Cells[1].Selected = true;
                        }

                //    }

                //}
                   }
        
        }

        private void txtSearchAssignUser_TextChanged(object sender, EventArgs e)
        {
            //if (cboModule.SelectedValue != null && cboUserGroup.SelectedValue != null)
            //{
            //    if (txtSearchAssignUser.Text.Length == 4)
            //    {
            //        for (int row = 0; row < grdAssignUser.Rows.Count; row++)
            //        {
            //            if (grdAssignUser.Rows[row].Cells[1].Value.ToString() == txtSearchAssignUser.Text)
            //                grdAssignUser.Rows[row].Cells[1].Selected = true;
            //        }

            //    }
        

            //}
        
        }

        private void cboUserGroup_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if (cboUserGroup.SelectedValue != null && cboModule.SelectedValue != null)
            //{
            //    if (cboUserGroup.SelectedValue.ToString() != "" && cboModule.SelectedValue.ToString() != "")
            //    {
            //        btnLoad.PerformClick();
            //    }
            //}
        }

    }
}

