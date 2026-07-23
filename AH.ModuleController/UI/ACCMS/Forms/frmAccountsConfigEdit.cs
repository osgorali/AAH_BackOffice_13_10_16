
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
using AH.ModuleController.UI.ACCMS.Reports.ParameterForms;


namespace AH.ModuleController.UI.ACCMS.Forms
{
    public partial class frmAccountsConfigEdit : AH.Shared.UI.frmSmartFormStandard
    {

        AccountsMSSR.ACCMSWSClient accmSc = new AccountsMSSR.ACCMSWSClient();
      
        List<GroupsConfig> grp;
        List<Ledgers> ldr;
        public string strFormName {set;get;}
        public frmAccountsConfigEdit()
        {
            InitializeComponent();
        }



        private void FormatGrid()
        {
            lvwGroupList.CheckBoxes = false;
            lvwGroupList.Columns.Add("Serial No", 0, HorizontalAlignment.Center);
            lvwGroupList.Columns.Add("Group Name", 280, HorizontalAlignment.Left);
            lvwGroupList.Columns.Add("Group Parent", 290, HorizontalAlignment.Left);
            lvwGroupList.Columns.Add("Default Name", 0, HorizontalAlignment.Left);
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
        private void FormatGrid1()
        {
            lvwGroupList.CheckBoxes = false;
            lvwGroupList.Columns.Add("Sl No", 0, HorizontalAlignment.Center);
            lvwGroupList.Columns.Add("Ledger Name", 350, HorizontalAlignment.Left);
            lvwGroupList.Columns.Add("Under", 370, HorizontalAlignment.Left);
            lvwGroupList.Columns.Add("Oepning Dr", 0, HorizontalAlignment.Left);
            lvwGroupList.Columns.Add("Opening Cr", 0, HorizontalAlignment.Left);
            lvwGroupList.Columns.Add("Default Ledger", 0, HorizontalAlignment.Left);
            lvwGroupList.Columns.Add("CostCenter", 0, HorizontalAlignment.Left);
        }
        private void frmAccountsConfigEdit_Load(object sender, EventArgs e)
        {
            if (strFormName == "Group")
            {
                FormatGrid();
                LoadListView();
            }
            else
            {
                FormatGrid1();
                LoadListViewDetails();
            }
        }
        private void LoadListViewDetails()
        {
            lvwGroupList.Items.Clear();

            ldr = accmSc.GetLedgersDetails().ToList();
            int i = 0;
            foreach (Ledgers ledgers in ldr)
            {
                ListViewItem itm = new ListViewItem(ledgers.lngSlNo.ToString());
                itm.SubItems.Add(ledgers.strLedgerName);
                itm.SubItems.Add(ledgers.strGrUnder);
                //itm.SubItems.Add(ledgers.);
                if (double.Parse(ledgers.dblopeningBalance.ToString()) < 0)
                {
                    itm.SubItems.Add(Math.Abs(double.Parse(ledgers.dblopeningBalance.ToString())) + "Dr");
                }
                else
                {
                    itm.SubItems.Add("0");
                }

                if (double.Parse(ledgers.dblopeningBalance.ToString()) > 0)
                {
                    itm.SubItems.Add(Math.Abs(double.Parse(ledgers.dblopeningBalance.ToString())) + "Cr");
                }
                else
                {
                    itm.SubItems.Add("0");
                }
                if (ledgers.lngDefaultLedger.ToString() != "")
                {
                    itm.SubItems.Add(ledgers.lngDefaultLedger.ToString());
                }
                else
                {
                    itm.SubItems.Add("");
                }
                if (ledgers.intCostCenter.ToString() != "")
                {
                    itm.SubItems.Add(ledgers.intCostCenter.ToString());
                }
                else
                {
                    itm.SubItems.Add("");
                }

                lvwGroupList.Items.Add(itm);
            }
        }
        private void txtSearch_KeyUp(object sender, KeyEventArgs e)
        {
            if (strFormName == "Group")
            {
                SearchListView(grp, txtSearch.Text);
            }
            else
            {
                SearchListViewLedger(ldr, txtSearch.Text);
            }
        }

        private void SearchListViewLedger(IEnumerable<Ledgers> tests, string searchString = "")
        {
            IEnumerable<Ledgers> query;

            if (!(searchString.Length > 0))
            {
                query = tests;
            }
            else
            {
                query = (from test in tests
                         where test.strLedgerName.StartsWith(searchString, StringComparison.OrdinalIgnoreCase)
                         select test);

            }

            lvwGroupList.Items.Clear();

            foreach (Ledgers ledgers in query)
            {
                ListViewItem itm = new ListViewItem(ledgers.lngSlNo.ToString());
                itm.SubItems.Add(ledgers.strLedgerName);
                itm.SubItems.Add(ledgers.strGrUnder);
                //itm.SubItems.Add(ledgers.);
                if (double.Parse(ledgers.dblopeningBalance.ToString()) < 0)
                {
                    itm.SubItems.Add(Math.Abs(double.Parse(ledgers.dblopeningBalance.ToString())) + "Dr");
                }
                else
                {
                    itm.SubItems.Add("0");
                }

                if (double.Parse(ledgers.dblopeningBalance.ToString()) > 0)
                {
                    itm.SubItems.Add(Math.Abs(double.Parse(ledgers.dblopeningBalance.ToString())) + "Cr");
                }
                else
                {
                    itm.SubItems.Add("0");
                }

                itm.SubItems.Add(ledgers.lngDefaultLedger.ToString());
                itm.SubItems.Add(ledgers.intCostCenter.ToString());
                lvwGroupList.Items.Add(itm);
            }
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

        private void lvwGroupList_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lvwGroupList.SelectedItems.Count > 0)
            {
                //btnEdit.Enabled = true;
                //btnSave.Enabled = false;
                ListViewItem itm = lvwGroupList.SelectedItems[0];
                //lblUnder.Text = itm.SubItems[2].Text;
                txtSlNo.Text = itm.SubItems[0].Text;
                txtGroupName.Text = itm.SubItems[1].Text;
                //if (Convert.ToInt32(itm.SubItems[4].Text) == 1)
                //{
                //    cboUnder.Text = "";
                //    cboUnder.Text = "Primary";
                //    ChkPrimary.Checked = true;
                //    ChkPrimary.Enabled = false;
                //    cboNature.Text = itm.SubItems[2].Text;
                //}
                //else
                //{
                //    ChkPrimary.Checked = false;
                //    ChkPrimary.Enabled = true;
                //    cboUnder.Text = "";
                //    cboUnder.Text = itm.SubItems[2].Text;
                //}
                //if (Convert.ToInt32(itm.SubItems[7].Text) == 1)
                //{
                //    cboNature.Text = "";
                //    cboNature.Text = "Assets";
                //}
                //else if (Convert.ToInt32(itm.SubItems[7].Text) == 2)
                //{
                //    cboNature.Text = "";
                //    cboNature.Text = "Liabilities";
                //}
                //else if (Convert.ToInt32(itm.SubItems[7].Text) == 3)
                //{
                //    cboNature.Text = "";
                //    cboNature.Text = "Income";
                //}
                //else if (Convert.ToInt32(itm.SubItems[7].Text) == 4)
                //{
                //    cboNature.Text = "";
                //    cboNature.Text = "Expenses";
                //}

                //if (Convert.ToInt32(itm.SubItems[5].Text) == 1)
                //{
                //    cboUnder.Enabled = false;
                //    cboNature.Enabled = false;
                //}
                //else
                //{
                //    cboUnder.Enabled = true;
                //    cboNature.Enabled = true;
                //}

                //switch (Convert.ToInt32(itm.SubItems[6].Text))
                //{
                //    case 1:
                //        cboCashFlowType.Text = "Operating Activities";
                //        break;
                //    case 2:
                //        cboCashFlowType.Text = "Investing Activities";
                //        break;
                //    case 3:
                //        cboCashFlowType.Text = "Financing Activities";
                //        break;
                //    case 4:
                //        cboCashFlowType.Text = "End of List";
                //        break;
                //}


            }
        }
        private Ledgers PopulateLedgers()
        {
            
            Ledgers objLedgers = new Ledgers();
          
            objLedgers.strLedgerName = txtGroupName.Text;
            objLedgers.lngSlNo  = long.Parse( txtSlNo.Text);
           
            
            EntryParameter ep = new EntryParameter();
            ep.EntryBy = Utility.UserId;
            ep.CompanyID = Utility.CompanyID;
            ep.LocationID = Utility.LocationID;
            ep.MachineID = Utility.MachineID;
            objLedgers.EntryParameter = ep;
            return objLedgers;
        }
        private GroupsConfig PopulateGroups()
        {
            GroupsConfig objgroups = new GroupsConfig();
            objgroups.GrName = txtGroupName.Text;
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
            short i;
            if (txtGroupName.Text=="")
            {
                return;
            }
            try
            {
                var strResponse = MessageBox.Show("Do You  want to Update?", "Update Button", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (strResponse == DialogResult.Yes)
                {
                   
                    if (strFormName == "Group")
                    {
                        GroupsConfig objGrp = this.PopulateGroups();
                        i = accmSc.UpdateGroupSetupNew(objGrp);
                    }
                    else
                    {
                        Ledgers objldr = this.PopulateLedgers();
                        i = accmSc.UpdateLedgerSetupNew(objldr);
                    }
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

            catch (System.ServiceModel.CommunicationException commp)
            {
                MessageBox.Show(Utility.CommunicationErrorMsg, Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }





    }
}
