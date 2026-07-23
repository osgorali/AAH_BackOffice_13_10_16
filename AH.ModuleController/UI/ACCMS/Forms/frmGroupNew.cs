using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AH.ModuleController.AccountsMSSR;
using AH.DUtility;


namespace AH.ModuleController.UI.ACCMS.Forms
{
    public partial class frmGroupNew : AH.Shared.UI.frmSmartFormStandard
    {

        AccountsMSSR.ACCMSWSClient accmSc = new AccountsMSSR.ACCMSWSClient();
        List<GroupsConfig> grp;
        public frmGroupNew()
        {
            InitializeComponent();
        }

        private void LoadModule()
        {
            //cboUnder.ValueMember = "Key";
            //cboUnder.DisplayMember = "Value";
            //cboUnder.DataSource = new BindingSource(accmSc.GetGroups("D"), null);
            lstLedger.ValueMember = "Key";
            lstLedger.DisplayMember = "Value";
            lstLedger.DataSource = new BindingSource(accmSc.GetGroups("D"), null);

        }

        private void txtLedger_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Up)
            {
                if (lstLedger.SelectedItem != null)
                {
                    lstLedger.SelectedIndex = lstLedger.SelectedIndex - 1;
                }
            }
            if (e.KeyCode == Keys.Down)
            {
                if (lstLedger.Items.Count - 1 > lstLedger.SelectedIndex)
                {
                    lstLedger.SelectedIndex = lstLedger.SelectedIndex + 1;
                }
            }
        }

        private void txtLedger_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Return)
            {
                if (lstLedger.Items.Count > 0)
                {
                    if (lstLedger.SelectedIndex == -1)
                    {
                        txtLedger.Text = lstLedger.Items[0].ToString();
                    }
                    else
                    {
                        txtLedger.Text = lstLedger.Text;
                    }
                    //cboUnder.SelectedValue = txtLedger.Text;
                    cboNature.Focus();
                    lstLedger.Visible = false;
                    //grpSerach.Visible = false;
                }
            }
        }

        private void txtLedger_TextChanged(object sender, EventArgs e)
        {
            lstLedger.Visible = true;
            lstLedger.SelectedIndex = lstLedger.FindString(txtLedger.Text);
        }

        private void lstLedger_DoubleClick(object sender, EventArgs e)
        {
            txtLedger.Text = lstLedger.Text;
            cboNature.Focus();
            lstLedger.Visible = false;

        }

        private void frmGroupNew_Load(object sender, EventArgs e)
        {
            LoadModule();
            FormatGrid();
            LoadListView();
          
        }

        private void FormatGrid()
        {
            lvwGroupList.CheckBoxes = false;
            lvwGroupList.Columns.Add("Serial No", 0, HorizontalAlignment.Center);
            lvwGroupList.Columns.Add("Group Name", 280, HorizontalAlignment.Left);
            lvwGroupList.Columns.Add("Group Parent", 290, HorizontalAlignment.Left);
            lvwGroupList.Columns.Add("Default Name", 290, HorizontalAlignment.Left);
            lvwGroupList.Columns.Add("Gr Level", 0, HorizontalAlignment.Left);
            lvwGroupList.Columns.Add("Default Group", 0, HorizontalAlignment.Left);
            lvwGroupList.Columns.Add("CashFlowType", 0, HorizontalAlignment.Left);
            lvwGroupList.Columns.Add("Primary Type", 0, HorizontalAlignment.Left);
        }
        private void LoadListView()
        {
            lvwGroupList.Items.Clear();

            grp = accmSc.GetGroupsConfiguration().ToList();
            int i = 0;
            foreach (GroupsConfig grps in grp)
            {
                ListViewItem itm = new ListViewItem(grps.Lngsllno.ToString());
                itm.SubItems.Add(grps.GrName);
                itm.SubItems.Add(grps.GrParent);
                if (grps.GrDefaultName != "")
                {
                    itm.SubItems.Add(grps.GrDefaultName);
                }
                else
                {
                    itm.SubItems.Add("");
                }
                if (grps.Grlevel.ToString() != "")
                {
                    itm.SubItems.Add(grps.Grlevel.ToString());
                }
                else
                {
                    itm.SubItems.Add("");
                }
                if (grps.GrDefaultgroup.ToString() != "")
                {
                    itm.SubItems.Add(grps.GrDefaultgroup.ToString());
                }
                else
                {
                    itm.SubItems.Add("");
                }
                if (grps.GrCashFlow.ToString() != "")
                {
                    itm.SubItems.Add(grps.GrCashFlow.ToString());
                }
                else
                {
                    itm.SubItems.Add("");
                }
                if (grps.GrPrimaryType.ToString() != "")
                {
                    itm.SubItems.Add(grps.GrPrimaryType.ToString());
                }
                else
                {
                    itm.SubItems.Add("");
                }
                lvwGroupList.Items.Add(itm);
            }
        }
        private void mDisplayGroup(string strUnderCode)
        {
            List<GroupsConfig> objgroup = new List<GroupsConfig>();
            objgroup = accmSc.GetgroupDetails(strUnderCode.ToString()).ToList();
            foreach (GroupsConfig grp in objgroup)
            {
                //cboUnder1.Text = strUnder.ToString();
                if (Convert.ToInt16(grp.GrPrimaryType) == 1)
                {
                    cboNature.Text = "Assets";
                }
                else if (Convert.ToInt16(grp.GrPrimaryType) == 2)
                {
                    cboNature.Text = "Liabilities";
                }
                else if (Convert.ToInt16(grp.GrPrimaryType) == 3)
                {
                    cboNature.Text = "Income";
                }
                else if (Convert.ToInt16(grp.GrPrimaryType) == 4)
                {
                    cboNature.Text = "Expenses";
                }
            }
        }

        private void lvwGroupList_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lvwGroupList.SelectedItems.Count > 0)
            {
                btnEdit.Enabled = true;
                btnSave.Enabled = false;
                ListViewItem itm = lvwGroupList.SelectedItems[0];
                lblUnder.Text = itm.SubItems[2].Text;
                txtSlNo.Text = itm.SubItems[0].Text;
                txtGroupName.Text = itm.SubItems[1].Text;
                if (Convert.ToInt32(itm.SubItems[4].Text) == 1)
                {
                    //cboUnder.Text = "";
                    //cboUnder.Text = "Primary";
                    //ChkPrimary.Checked = true;
                    //ChkPrimary.Enabled = false;
                    txtLedger.Text = "Primary";
                    cboNature.Text = itm.SubItems[2].Text;
                }
                else
                {
                    //ChkPrimary.Checked = false;
                    //ChkPrimary.Enabled = true;
                    //cboUnder.Text = "";
                    //cboUnder.Text = itm.SubItems[2].Text;
                    //txtLedger.Text = itm.SubItems[2].Text;
                    txtLedger.Text  = itm.SubItems[2].Text;
                }
                if (Convert.ToInt32(itm.SubItems[7].Text) == 1)
                {
                    cboNature.Text = "";
                    cboNature.Text = "Assets";
                }
                else if (Convert.ToInt32(itm.SubItems[7].Text) == 2)
                {
                    cboNature.Text = "";
                    cboNature.Text = "Liabilities";
                }
                else if (Convert.ToInt32(itm.SubItems[7].Text) == 3)
                {
                    cboNature.Text = "";
                    cboNature.Text = "Income";
                }
                else if (Convert.ToInt32(itm.SubItems[7].Text) == 4)
                {
                    cboNature.Text = "";
                    cboNature.Text = "Expenses";
                }

                //if (Convert.ToInt32(itm.SubItems[5].Text) == 1)
                //{
                //    //cboUnder.Enabled = false;
                //    txtLedger.Enabled = false;
                //    cboNature.Enabled = false;
                //}
                //else
                //{
                //    //cboUnder.Enabled = true;
                //    txtLedger.Enabled = false;
                //    cboNature.Enabled = true;
                //}

                switch (Convert.ToInt32(itm.SubItems[6].Text))
                {
                    case 1:
                        cboCashFlowType.Text = "Operating Activities";
                        break;
                    case 2:
                        cboCashFlowType.Text = "Investing Activities";
                        break;
                    case 3:
                        cboCashFlowType.Text = "Financing Activities";
                        break;
                    case 4:
                        cboCashFlowType.Text = "End of List";
                        break;
                }


            }
        }

        private void txtSearch_KeyUp(object sender, KeyEventArgs e)
        {
            SearchListView(grp, txtSearch.Text);
        }


        private void SearchListView(IEnumerable<GroupsConfig> tests, string searchString = "")
        {
            IEnumerable<GroupsConfig> query;
            if (!(searchString.Length > 0))
            {
                query = tests;
            }
            else
            {
                query = (from test in tests
                         where test.GrName.StartsWith(searchString, StringComparison.OrdinalIgnoreCase)
                         select test);

            }
            lvwGroupList.Items.Clear();
            foreach (GroupsConfig grps in query)
            {
                ListViewItem itm = new ListViewItem(grps.Lngsllno.ToString());
                itm.SubItems.Add(grps.GrName);
                itm.SubItems.Add(grps.GrParent);
                itm.SubItems.Add(grps.GrDefaultName);
                itm.SubItems.Add(grps.Grlevel.ToString());
                itm.SubItems.Add(grps.GrDefaultgroup.ToString());
                itm.SubItems.Add(grps.GrCashFlow.ToString());
                itm.SubItems.Add(grps.GrPrimaryType.ToString());
                lvwGroupList.Items.Add(itm);
            }
        }
         private bool ValidateFields()
        {
            List<string> vf = new List<string>() { "txtGroupName" };
            Control control = Utility.ReqFieldValidator(this, vf);
            if (control != null)
            {
                MessageBox.Show(Utility.getFMS(control.Name) + Utility.Req, Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                control.Focus();
                return false;
            }
            //if (cboUnder.Text == "")
            //{
            //    MessageBox.Show(Utility.getFMS(cboUnder.Name) + Utility.Req, Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    cboUnder.Focus();
            //    return false;
            //}
            if (cboNature.Text == "")
            {
                MessageBox.Show(Utility.getFMS(cboNature.Name) + Utility.Req, Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboNature.Focus();
                return false;
            }
            return true;
        }
        private GroupsConfig PopulateGroups()
        {
            GroupsConfig objgroups = new GroupsConfig();
            objgroups.GrName = txtGroupName.Text;
            objgroups.GrUnder = txtLedger.Text;
            objgroups.GrNature = cboNature.Text;
            objgroups.GrCashFlow = cboCashFlowType.Text;
            if (txtSlNo.Text != "")
            {
                objgroups.Lngsllno = long.Parse(txtSlNo.Text);
            }

            EntryParameter ep = new EntryParameter();
            ep.EntryBy = Utility.UserId;
            ep.CompanyID = Utility.CompanyID;
            ep.LocationID = Utility.LocationID;
            ep.MachineID = Utility.MachineID;
            objgroups.EntryParameter = ep;
            return objgroups;
        }
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (ValidateFields() == false)
            {
                return;
            }
            try
            {
                var strResponse = MessageBox.Show("Do You  want to Update?", "Update Button", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (strResponse == DialogResult.Yes)
                {
                    GroupsConfig objGrp = this.PopulateGroups();
                    short i = accmSc.UpdateGroupSetup(objGrp);

                    if (i == 0)
                    {
                        MessageBox.Show(Utility.UpdateMsg, Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    else if (i > 0)
                    {
                        //MessageBox.Show(Utility.UpdateMsg, Utility.MessageSuccessCaption, MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadListView();
                        //btnNew.PerformClick();
                        txtGroupName.Text = "";
                        txtGroupName.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString());
            }

        }






    }
}
