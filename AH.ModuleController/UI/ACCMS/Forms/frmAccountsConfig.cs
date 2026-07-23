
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
    public partial class frmAccountsConfig : AH.Shared.UI.frmSmartFormStandard
    {
        AccountsMSSR.ACCMSWSClient accmSc = new AccountsMSSR.ACCMSWSClient();
        List<GroupsConfig> objGroup = new List<GroupsConfig>();
        List<GroupsConfig> grp;

        Dictionary<string, string> comboSource = new Dictionary<string, string>();
        Dictionary<string, string> comboCashFlow = new Dictionary<string, string>();
        public frmAccountsConfig()
        {
            InitializeComponent();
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
        private void mLoadGroupsNature()
        {

            comboSource.Add("1", "Assets");
            comboSource.Add("2", "Liabilities");
            comboSource.Add("3", "Income");
            comboSource.Add("4", "Expenses");

            cboNature.DataSource = new BindingSource(comboSource, null);
            cboNature.DisplayMember = "Value";
            cboNature.ValueMember = "Key";

            comboCashFlow.Add("1", "End of List");
            comboCashFlow.Add("2", "Investing Activities");
            comboCashFlow.Add("3", "Financing Activities");
            //comboCashFlow.Add("4", "Expenses");

            cboCashFlowType.DataSource = new BindingSource(comboCashFlow, null);
            cboCashFlowType.DisplayMember = "Value";
            cboCashFlowType.ValueMember = "Key";
            cboCashFlowType.SelectedIndex = 0;
            



        }
        private void frmAccountsConfig_Load(object sender, EventArgs e)
        {
            //lstLedger.ValueMember = "Grcode";
            //lstLedger.DisplayMember = "GrName";
            //lstLedger.DataSource = new BindingSource(accmSc.Getgroup(), null);
            txtGroupName.Focus();
            txtGroupName.Select();
            mLoadGroupsNature();
            GetGroup();
            FormatGrid();
            FormatGridLedger();
            LoadListView();
            LoadListViewLedger();
            cboCostCenter.SelectedIndex = 0;
            cboStatus.SelectedIndex = 0;
            //Column1.va = "Grcode";
            //DG.DisplayMember = "GrName";
            //DG.DataSource = new BindingSource(accmSc.Getgroup(), null);

        }
        private void GetGroup()
        {

            //List<GroupsConfig> GloGroup = new List<GroupsConfig>();
            DG.AllowUserToAddRows = true;
            DG.Rows.Clear();
            DGLGUnder.AllowUserToAddRows = true;
            DGLGUnder.Rows.Clear();
            int j, i = 0;
            //objGroup = accmSc.GetGroupConfigNew.ToList();
            objGroup = accmSc.GetGroupConfigNew().ToList();
            j = objGroup.Count;

            if (j > 0)
            {
                try
                {
                    DG.Rows.Add(j);
                    DGLGUnder.Rows.Add(j);
                    foreach (GroupsConfig con in objGroup)
                    {
                        //dataGridView1.Rows.Add(1);
                        //string unit = odal.GetProductUnit(ds.Tables[0].Rows[i]["product_id"].ToString());
                        DG[0, i].Value = con.Grcode;
                        DG[1, i].Value = con.GrCodeAllocation;
                        DG[2, i].Value = con.GrName;
                        if (i % 2 == 0)
                        {
                            DG.Rows[i].DefaultCellStyle.BackColor = Color.Beige;
                        }
                        else
                        {
                            DG.Rows[i].DefaultCellStyle.BackColor = Color.White;
                        }
                        DGLGUnder[0, i].Value = con.Grcode;
                        DGLGUnder[1, i].Value = con.GrCodeAllocation;
                        DGLGUnder[2, i].Value = con.GrName;
                        if (i % 2 == 0)
                        {
                            DGLGUnder.Rows[i].DefaultCellStyle.BackColor = Color.Beige;
                        }
                        else
                        {
                            DGLGUnder.Rows[i].DefaultCellStyle.BackColor = Color.White;
                        }
                        i = i + 1;

                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }

            }
        }


        private void txtLedger_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Up)
            {
                if (DG.SelectedRows != null)
                {
                    DG.Focus();
                }
            }
            if (e.KeyCode == Keys.Down)
            {
                DG.Focus();
            }

            //DGLedger.Visible = true;
            //txtLedger.Text = "";
            //if (e.KeyCode == Keys.Up)
            //{
            //    DGLedger.Focus();
            //}
            //if (e.KeyCode == Keys.Down)
            //{
            //    DGLedger.Focus();
            //}
        }

        private void txtLedger_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Return)
            {
                if (DG.Rows.Count > 0)
                {
                    if (DG.SelectedRows != null)
                    {
                        int i = Convert.ToInt16(DG.CurrentRow.Index.ToString());
                        txtUnder.Text = DG.Rows[i].Cells[2].Value.ToString();
                    }
                    else
                    {
                        txtUnder.Text = DG.SelectedRows[1].ToString();
                    }
                    //cboUnder.SelectedValue = txtLedger.Text;
                    //MessageBox.Show(lstLedger.SelectedValue.ToString());
                    cboNature.Focus();
                    //lstLedger.Visible = false;
                    //grpSerach.Visible = false;
                }
            }


            //if (e.KeyChar ==(char)Keys.Return)
            //{
            //    if (txtLedgerCode.Text != "")
            //    {
            //        if (DGLedger.Rows.Count > 0)
            //        {
            //            DGLedger.Focus();
            //        }
            //        else
            //        {
            //            txtLedgerCode.Focus();
            //        }
            //    }
            //else
            //{
            //    DGLedger.Visible = false;
            //    txtNarration.Focus();

            //}



        }

        private void txtLedger_TextChanged(object sender, EventArgs e)
        {

            //lstLedger.Visible = true;
            //lstLedger.SelectedIndex = lstLedger.FindString(txtGroup.Text);

        }

        private void lstLedger_DoubleClick(object sender, EventArgs e)
        {
            //txtGroup.Text = lstLedger.Text;
            ////cboUnder.SelectedValue = txtLedger.Text;
            ////lstLedger.Visible = false;
            ////grpSerach.Visible = false;
            //cboNature.Focus();
        }

        private void DG_DoubleClick(object sender, EventArgs e)
        {
            if (DG.SelectedRows.Count > 0 )
            {
                int i = Convert.ToInt16(DG.CurrentRow.Index.ToString());
                //if (Dg.Rows[i].Cells[0].Value.ToString() != "0")
                //{
                //txtGroupCode.Text = DG.Rows[i].Cells[1].Value.ToString();
                if (txtUnder.Text != "Primary")
                {
                    txtUnder.Text = DG.Rows[i].Cells[2].Value.ToString();
                }
                btnRight.PerformClick();
                txtGroupName.Focus();
            }
        }

        private void DG_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Return && ChkPrimary.Checked ==false)
            {
                int i = Convert.ToInt16(DG.CurrentRow.Index.ToString());
                //txtGroupCode .Text = DG.Rows[i].Cells[1].Value.ToString();
                if (txtUnder.Text != "Primary")
                {
                    txtUnder.Text = DG.Rows[i].Cells[2].Value.ToString();
                }
                btnRight.PerformClick();
                txtGroupName.Focus();
                //DGLedger.Visible = false;

            }
        }




        private void SearchListView(IEnumerable<GroupsConfig> tests, int intcheck, string searchString = "")
        {
            IEnumerable<GroupsConfig> query;
            if (!(searchString.Length > 0))
            {
                query = tests;
            }
            else
            {
                if (intcheck == 1)
                {
                    query = (from test in tests
                             where test.GrName.StartsWith(searchString, StringComparison.OrdinalIgnoreCase)
                             select test);
                }
                else
                {
                    query = (from test in tests
                             where test.GrCodeAllocation.StartsWith(searchString, StringComparison.OrdinalIgnoreCase)
                             select test);
                }


            }

            DG.Rows.Clear();
            try
            {

                int i = query.Count();
                int j = 0;
                if (i > 0)
                {
                    DG.Rows.Add(i);
                    foreach (GroupsConfig ldr in query)
                    {
                        //lstLedger.Items.Add(ldr.strLedgerName);
                        DG[0, j].Value = ldr.Grcode;
                        DG[1, j].Value = ldr.GrCodeAllocation;
                        DG[2, j].Value = ldr.GrName;
                        if (j % 2 == 0)
                        {
                            DG.Rows[j].DefaultCellStyle.BackColor = Color.Beige;
                        }
                        else
                        {
                            DG.Rows[j].DefaultCellStyle.BackColor = Color.White;
                        }

                        j = j + 1;
                    }
                    DG.AllowUserToAddRows = false;
                }

            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }
        private void SearchListViewLedger(IEnumerable<GroupsConfig> tests, int intcheck, string searchString = "")
        {
            IEnumerable<GroupsConfig> query;
            if (!(searchString.Length > 0))
            {
                query = tests;
            }
            else
            {
                if (intcheck == 1)
                {
                    query = (from test in tests
                             where test.GrName.StartsWith(searchString, StringComparison.OrdinalIgnoreCase)
                             select test);
                }
                else
                {
                    query = (from test in tests
                             where test.GrCodeAllocation.StartsWith(searchString, StringComparison.OrdinalIgnoreCase)
                             select test);
                }


            }

            DGLGUnder.Rows.Clear();
            try
            {

                int i = query.Count();
                int j = 0;
                if (i > 0)
                {
                    DGLGUnder.Rows.Add(i);
                    foreach (GroupsConfig ldr in query)
                    {
                        //lstLedger.Items.Add(ldr.strLedgerName);
                        DGLGUnder[0, j].Value = ldr.Grcode;
                        DGLGUnder[1, j].Value = ldr.GrCodeAllocation;
                        DGLGUnder[2, j].Value = ldr.GrName;
                        if (j % 2 == 0)
                        {
                            DGLGUnder.Rows[j].DefaultCellStyle.BackColor = Color.Beige;
                        }
                        else
                        {
                            DGLGUnder.Rows[j].DefaultCellStyle.BackColor = Color.White;
                        }

                        j = j + 1;
                    }
                    DGLGUnder.AllowUserToAddRows = false;
                }

            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }
        private void txtGroup_KeyUp(object sender, KeyEventArgs e)
        {
            try
            {
                long result;
                int intCheck;
                if (long.TryParse(txtUnder.Text, out result))
                {
                    intCheck = 0;
                }
                else
                {
                    intCheck = 1;
                }

                SearchListView(objGroup, intCheck, txtUnder.Text);
            }

            //catch (System.ServiceModel.CommunicationException commp)
            //{
            //    MessageBox.Show(Utility.CommunicationErrorMsg, Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //}
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }

        private void txtGroupName_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Return)
            {
                if (txtUnder.Enabled == true)
                {
                    txtUnder.Focus();
                }
                else
                {
                    cboNature.Focus();
                }
            }
        }

        private void btnRight_Click(object sender, EventArgs e)
        {
            if (DG.SelectedRows != null)
            {
                string strNature = "";
                int i = Convert.ToInt16(DG.CurrentRow.Index.ToString());
                int index = Convert.ToInt16(DG[1, i].Value.ToString().Substring(0, 1).TrimStart());
                if (cboNature.Enabled == false )
                {
                    if (index == 1)
                    {
                        cboNature.Text = "Assets";
                    }
                    else if (index == 2)
                    {
                        cboNature.Text = "Liabilities";
                    }
                    else if (index == 3)
                    {
                        cboNature.Text = "Income";
                    }
                    else if (index == 4)
                    {
                        cboNature.Text = "Expenses";
                    }
                    if (DG[1, i].Value != null)
                    {
                        mAdditem(DG[0, i].Value.ToString(), DG[1, i].Value.ToString(),
                                    DG[2, i].Value.ToString(), txtGroupName.Text.ToString(), cboNature.Text,cboCashFlowType.Text );

                      
                    }
                }
                else
                {
                    mAdditem("", "",
                                   "Primary", txtGroupName.Text.ToString(), cboNature.Text,cboCashFlowType.Text );
                }

                txtGroupName.Text = "";
                txtUnder.Text = "";
                txtGroupName.Focus();
                ChkPrimary.Checked = false;

            }
        }

        private void mAdditem(string strGroupCode, string strCodeAllocation, string strUnder, string strGroupName, 
                                string strNature,string strCashFlow)
        {
            int selRaw;
            string strDown = "";
            Boolean blngCheck = false;
            for (int j = 0; j < DGRight.RowCount; j++)
            {
                if (DGRight[3, j].Value != null)
                {
                    strDown = DGRight[3, j].Value.ToString();
                }
                if (strGroupName == strDown.ToString())
                {
                    blngCheck = true;
                }

            }
            if (blngCheck == false)
            {

                DGRight.AllowUserToAddRows = true;
                selRaw = Convert.ToInt16(DGRight.RowCount.ToString());
                selRaw = selRaw - 1;
                DGRight.Rows.Add(1);
                for (int i = 1; i < DGRight.Rows.Count; i++)
                {
                    DGRight[0, selRaw].Value = strGroupCode;
                    DGRight[1, selRaw].Value = strCodeAllocation;
                    DGRight[2, selRaw].Value = strUnder;
                    DGRight[3, selRaw].Value = strGroupName;
                    DGRight[4, selRaw].Value = strNature;
                    DGRight[7, selRaw].Value = strCashFlow;
                }
            }
            DGRight.AllowUserToAddRows = false;
            //calculateTotal();

        }

        private void DGRight_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (DG.SelectedRows.Count > 0 && txtGroupName.Text != "" )
            {
                int i = Convert.ToInt16(DG.CurrentRow.Index.ToString());
                //if (Dg.Rows[i].Cells[0].Value.ToString() != "0")
                //{
                //txtGroupCode.Text = DG.Rows[i].Cells[1].Value.ToString();
                txtGroupName.Text = DGRight.Rows[i].Cells[3].Value.ToString();
                txtUnder.Text = DGRight.Rows[i].Cells[2].Value.ToString();

                txtGroupName.Focus();
            }
        }

        private void DGRight_MouseDown(object sender, MouseEventArgs e)
        {
            //if (DGRight.Columns[2].ce)
            //{

            //}
        }

        private void DGRight_CellMouseMove(object sender, DataGridViewCellMouseEventArgs e)
        {
            //if (DGRight.SelectedRows  == 2)
            //{
            //    groupBox2.Visible = true;
            //}
            //else
            //{
            //    groupBox2.Visible = false ;
            //}
        }

        private void DGRight_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            int selRowIndex=0;
            if (e.ColumnIndex == 5)
            {
                if (DGRight.SelectedRows.Count > 0)
                {
                    int i = Convert.ToInt16(DGRight.CurrentRow.Index.ToString());
                    groupBox2.Visible = true;
                    text1.Text = DGRight.Rows[i].Cells[3].Value.ToString();
                    text2.Text = DGRight.Rows[i].Cells[2].Value.ToString();
                    text3.Text = DGRight.Rows[i].Cells[4].Value.ToString();
                    //txtGroupName.Focus();
                }
            }
            else if (e.ColumnIndex == 6)
            {
                selRowIndex = e.RowIndex;
                if (DGRight.Rows[e.RowIndex].Cells[1].Value != null)
                {
                    DGRight.Rows.RemoveAt(selRowIndex);
                    groupBox2.Visible = false;
                    text1.Text = "";
                    text2.Text = "";
                    text3.Text = "";
                }

            }



    }

        private void btnHide_Click(object sender, EventArgs e)
        {
            groupBox2.Visible = false;
        }

        private void cboNature_SelectedIndexChanged(object sender, EventArgs e)
        {
            //MessageBox.Show(cboNature.SelectedValue.ToString());
        }

        private void ChkPrimary_CheckedChanged(object sender, EventArgs e)
        {
            if (ChkPrimary.Checked == true)
            {
                txtUnder.Text = null;
                txtUnder.Text = "Primary";
                txtUnder.Enabled = false;
                cboNature.Enabled = true;
            }
            else
            {
                txtUnder.Text = "";
                txtUnder.Enabled = true;
                cboNature.Enabled = false;
            }
        }

        private void DG_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private bool ValidateFields()
        {
            List<string> vf = new List<string>() { "txtGroupName" };
            //Control control = Utility.ReqFieldValidator(this, vf);
            //if (control != null)
            //{
            //    MessageBox.Show(Utility.getFMS(control.Name) + Utility.Req, Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    control.Focus();
            //    return false;
            //}
            //if (txtUnder.Text == "")
            //{
            //    MessageBox.Show(Utility.getFMS(txtUnder.Name) + Utility.Req, Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    txtUnder.Focus();
            //    return false;
            //}
            //if (cboNature.Text == "")
            //{
            //    MessageBox.Show(Utility.getFMS(cboNature.Name) + Utility.Req, Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    cboNature.Focus();
            //    return false;
            //}

            for (int i = 0; i < DGRight.Rows.Count ;i++ )
            {
                if (DGRight.Rows[i].Cells[3].Value != "" && DGRight.Rows[i].Cells[3].Value != null)
                {
                    string strGroupName = DGRight.Rows[i].Cells[3].Value.ToString();
                    if (Utility.IsDuplicateFoundInList(lvwGroupList, 1, strGroupName) == true)
                    {
                        MessageBox.Show("Cannot Inssert Duplicate Value", "AGH Accounts");
                        return false;
                    }
                }
            }
            for (int i = 0; i < DGLeftLedger.Rows.Count; i++)
            {
                if (DGLeftLedger.Rows[i].Cells[3].Value != "" && DGLeftLedger.Rows[i].Cells[3].Value != null)
                {
                    string strGroupName = DGLeftLedger.Rows[i].Cells[3].Value.ToString();
                    if (Utility.IsDuplicateFoundInList(lvwLedgerList, 1, txtLedgerName.Text) == true)
                    {
                        MessageBox.Show("Cannot Inssert Duplicate Value", "AGH Accounts");
                        return false;
                    }
                }
            }

           
                return true;
        }

        private void FormatGridLedger()
        {
            lvwLedgerList.CheckBoxes = false;
            lvwLedgerList.Columns.Add("Sl No", 0, HorizontalAlignment.Center);
            lvwLedgerList.Columns.Add("Ledger Name", 260, HorizontalAlignment.Left);
        }
        private void LoadListViewLedger()
        {
            lvwLedgerList.Items.Clear();

            List<Ledgers> ldr = accmSc.GetLedgersDetails().ToList();
            int i = 0;
            foreach (Ledgers ledgers in ldr)
            {
                ListViewItem itm = new ListViewItem(ledgers.lngSlNo.ToString());
                itm.SubItems.Add(ledgers.strLedgerName);
                lvwLedgerList.Items.Add(itm);
            }
        }
        private GroupsConfig PopulateGroups()
        {
            GroupsConfig objgroups = new GroupsConfig();
            //objgroups.GrName = strGRName;
            //objgroups.GrUnder = strUnder;
            //objgroups.GrNature = strNature;
            //objgroups.GrCashFlow = cboCashFlowType.Text;
            //if (lngSlNo > 0)
            //{
            //    objgroups.Lngsllno = lngSlNo;
            //}

            EntryParameter ep = new EntryParameter();
            //ep.EntryBy = Utility.UserId;
            //ep.CompanyID = Utility.CompanyID;
            //ep.LocationID = Utility.LocationID;
            //ep.MachineID = Utility.MachineID;
            //objgroups.EntryParameter = ep;

            ep.EntryBy = "01";
            ep.CompanyID = "01";
            ep.LocationID = "01";
            ep.MachineID = "01";
            objgroups.EntryParameter = ep;
            return objgroups;
        }
        private void btnSavenew_Click(object sender, EventArgs e)
        {
            short intSave = 0;
            string strGRName, strUnder, strNature, strCashFlow;
            if (ValidateFields() == false)
            {
                return;
            }
            try
            {
                var strResponse = MessageBox.Show("Do You  want to Save?", "Save Button", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (strResponse == DialogResult.Yes)
                {
                    GroupsConfig objGrp = this.PopulateGroups();

                    for (int i = 0; i < DGRight.Rows.Count ;i++ )
                    {
                        strGRName = DGRight[3, i].Value.ToString();
                        strUnder = DGRight[2, i].Value.ToString();
                        strNature = DGRight[4, i].Value.ToString();
                        strCashFlow = DGRight[7, i].Value.ToString();
                        intSave = accmSc.SaveGroupSetupNew(strGRName,strUnder,strNature,strCashFlow,0, objGrp);
                    }
                    if (intSave == 0)
                    {
                        MessageBox.Show(Utility.InsertMsg, Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    else if (intSave > 0)
                    {
                        //MessageBox.Show(Utility.InsertMsg, Utility.MessageSuccessCaption, MessageBoxButtons.OK, MessageBoxIcon.Information);
                        txtGroupName.Text = "";
                        txtUnder.Text = "";
                        txtGroupName.Focus();
                        DGRight.Rows.Clear();
                        LoadListView();
                        GetGroup();
                    }
                }
            }

            //catch (System.ServiceModel.CommunicationException commp)
            //{
            //    MessageBox.Show(Utility.CommunicationErrorMsg, Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //}
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            frmAccountsConfigEdit objfrm = new frmAccountsConfigEdit();
            objfrm.strFormName = "Group";
            objfrm.ShowDialog();
        }

        private void txtGrpUnder_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Up)
            {
                if (DGLGUnder.SelectedRows != null)
                {
                    DGLGUnder.Focus();
                }
            }
            if (e.KeyCode == Keys.Down)
            {
                DGLGUnder.Focus();
            }
        }

        private void txtGrpUnder_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Return)
            {
                if (DGLGUnder.Rows.Count > 0)
                {
                    if (DGLGUnder.SelectedRows != null)
                    {
                        int i = Convert.ToInt16(DGLGUnder.CurrentRow.Index.ToString());
                        txtUnder.Text = DGLGUnder.Rows[i].Cells[2].Value.ToString();
                    }
                    else
                    {
                        txtUnder.Text = DGLGUnder.SelectedRows[1].ToString();
                    }
                    //cboUnder.SelectedValue = txtLedger.Text;
                    //MessageBox.Show(lstLedger.SelectedValue.ToString());
                    cboCostCenter.Focus();
                    //lstLedger.Visible = false;
                    //grpSerach.Visible = false;
                }
            }
        }

        private void txtGrpUnder_KeyUp(object sender, KeyEventArgs e)
        {
            try
            {
                long result;
                int intCheck;
                if (long.TryParse(txtGrpUnder.Text, out result))
                {
                    intCheck = 0;
                }
                else
                {
                    intCheck = 1;
                }

                SearchListViewLedger(objGroup, intCheck, txtGrpUnder.Text);
            }

           //catch (System.ServiceModel.CommunicationException commp)
            //{
            //    MessageBox.Show(Utility.CommunicationErrorMsg, Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //}
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void txtLedgerName_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Return)
            {
                
                    txtGrpUnder.Focus();
            
            }
        }

        private void pnlTop_Paint(object sender, PaintEventArgs e)
        {

        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControl1.SelectedIndex==0)
            {
                txtGroupName.Focus();
            }
            else
            {
                txtLedgerName.Focus();
            }
        }

        private void btnLright_Click(object sender, EventArgs e)
        {
            if (DG.SelectedRows != null)
            {
                //string strNature = "";
                int i = Convert.ToInt16(DG.CurrentRow.Index.ToString());
                //int index = Convert.ToInt16(DG[1, i].Value.ToString().Substring(0, 1).TrimStart());
                int intCostcenter=0,intactive=0;
                if (cboCostCenter.Text=="Yes")
                {
                    intCostcenter = 1;
                }
                //if (cboStatus.Text == "No")
                //{
                //    intCostcenter = 1;
                //}

                if (DGLGUnder[1, i].Value != null)
                {
                    mAdditemLedger(DGLGUnder[0, i].Value.ToString(), DGLGUnder[1, i].Value.ToString(),
                                DGLGUnder[2, i].Value.ToString(), txtLedgerName.Text.ToString(),
                                txtCurrencySymbol.Text, intCostcenter, cboStatus.Text);


                }
              
                txtLedgerName.Text = "";
                txtGrpUnder.Text = "";
                txtLedgerName.Focus();
                //ChkPrimary.Checked = false;

            }
        }
        private void mAdditemLedger(string strGroupCode, string strCodeAllocation, string strUnder, string strLedger,
                                string strCurrency, int  intcostCenter,string  status)
        {
            int selRaw;
            string strDown = "";
            Boolean blngCheck = false;
            for (int j = 0; j < DGLeftLedger.RowCount; j++)
            {
                if (DGLeftLedger[3, j].Value != null)
                {
                    strDown = DGLeftLedger[3, j].Value.ToString();
                }
                if (strLedger == strDown.ToString())
                {
                    blngCheck = true;
                }

            }
            if (blngCheck == false)
            {

                DGLeftLedger.AllowUserToAddRows = true;
                selRaw = Convert.ToInt16(DGLeftLedger.RowCount.ToString());
                selRaw = selRaw - 1;
                DGLeftLedger.Rows.Add(1);
                for (int i = 1; i < DGLeftLedger.Rows.Count; i++)
                {
                    DGLeftLedger[0, selRaw].Value = strGroupCode;
                    DGLeftLedger[1, selRaw].Value = strCodeAllocation;
                    DGLeftLedger[2, selRaw].Value = strUnder;
                    DGLeftLedger[3, selRaw].Value = strLedger;
                    DGLeftLedger[4, selRaw].Value = strCurrency;
                    DGLeftLedger[7, selRaw].Value = intcostCenter;
                    DGLeftLedger[8, selRaw].Value = status;
                }
            }
            DGLeftLedger.AllowUserToAddRows = false;
            //calculateTotal();

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void btnGroup4Hide_Click(object sender, EventArgs e)
        {
            groupBox3.Visible = false;
        }

        private void DGLeftLedger_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            int selRowIndex = 0;
            if (e.ColumnIndex == 5)
            {
                if (DGLeftLedger.SelectedRows.Count > 0)
                {
                    int i = Convert.ToInt16(DGLeftLedger.CurrentRow.Index.ToString());
                    groupBox3.Visible = true;
                    text4.Text = DGLeftLedger.Rows[i].Cells[3].Value.ToString();
                    text5.Text = DGLeftLedger.Rows[i].Cells[2].Value.ToString();
                    text6.Text = DGLeftLedger.Rows[i].Cells[4].Value.ToString();
                    //txtGroupName.Focus();
                }
            }
            else if (e.ColumnIndex == 6)
            {
                selRowIndex = e.RowIndex;
                if (DGLeftLedger.Rows[e.RowIndex].Cells[1].Value != null)
                {
                    DGLeftLedger.Rows.RemoveAt(selRowIndex);
                    groupBox3.Visible = false;
                    text4.Text = "";
                    text5.Text = "";
                    text6.Text = "";
                }

            }

        }

        private void DGLGUnder_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Return )
            {
                int i = Convert.ToInt16(DGLGUnder.CurrentRow.Index.ToString());
                //txtGroupCode .Text = DG.Rows[i].Cells[1].Value.ToString();
                if (txtGrpUnder.Text != "Primary")
                {
                    txtGrpUnder.Text = DGLGUnder.Rows[i].Cells[2].Value.ToString();
                }
                btnLright.PerformClick();
                txtLedgerName.Focus();
                //DGLedger.Visible = false;

            }
        }

        private void DGLGUnder_DoubleClick(object sender, EventArgs e)
        {
            if (DGLGUnder.SelectedRows.Count > 0 && txtLedgerName.Text != "")
            {
                int i = Convert.ToInt16(DGLGUnder.CurrentRow.Index.ToString());
                //if (Dg.Rows[i].Cells[0].ValueDGLGUnderToString() != "0")
                //{
                //txtGroupCode.Text = DG.Rows[i].Cells[1].Value.ToString();
                //if (txtGrpUnder.Text != "Primary")
                //{
                txtGrpUnder.Text = DGLGUnder.Rows[i].Cells[2].Value.ToString();
                //}
                btnLright.PerformClick();
                txtLedgerName.Focus();
            }
        }
        private Ledgers PopulateLedgers()
        {
            int intCostCenter = 0;
            Ledgers objLedgers = new Ledgers();


            EntryParameter ep = new EntryParameter();
            //ep.EntryBy = Utility.UserId;
            //ep.CompanyID = Utility.CompanyID;
            //ep.LocationID = Utility.LocationID;
            //ep.MachineID = Utility.MachineID;
            //objLedgers.EntryParameter = ep;
            ep.EntryBy = "01";
            ep.CompanyID = "01";
            ep.LocationID = "01";
            ep.MachineID = "01";
            objLedgers.EntryParameter = ep;

            return objLedgers;
        }
        private void btnSaveLedger_Click(object sender, EventArgs e)
        {
            short intSave = 0;
            string strLdgerName, strGroupCodeAllocation,  strUnder,strCurrency,Status;
            int intCostCenter = 0;
            if (ValidateFields() == false)
            {
                return;
            }
           
            try
            {
                var strResponse = MessageBox.Show("Do You  want to Save?", "Save Button", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (strResponse == DialogResult.Yes)
                {
                    Ledgers objldr = this.PopulateLedgers();

                    for (int i = 0; i < DGLeftLedger.Rows.Count; i++)
                    {
                        strLdgerName = DGLeftLedger[3, i].Value.ToString();
                        strGroupCodeAllocation = DGLeftLedger[1, i].Value.ToString();
                        strUnder = DGLeftLedger[2, i].Value.ToString();
                        strCurrency = DGLeftLedger[4, i].Value.ToString();
                        intCostCenter = Convert.ToInt16(DGLeftLedger[7, i].Value);
                        Status = DGLeftLedger[8, i].Value.ToString();
                        intSave = accmSc.SaveLedgerSetupNew(strLdgerName, strUnder, Status, strCurrency,
                                                                intCostCenter, strGroupCodeAllocation, objldr);
                    }

                    // i= accmScNew.SaveLedgerSetup(objldr);
                    if (intSave == 0)
                    {
                        MessageBox.Show(Utility.InsertMsg, Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    else if (intSave > 0)
                    {
                        //MessageBox.Show(Utility.InsertMsg, Utility.MessageSuccessCaption, MessageBoxButtons.OK, MessageBoxIcon.Information);
                        txtLedgerName.Text = "";
                        txtGrpUnder.Text = "";
                        DGLeftLedger.Rows.Clear();
                        txtLedgerName.Focus();
                        LoadListViewLedger();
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

        private void btnLSerach_Click(object sender, EventArgs e)
        {
            frmAccountsConfigEdit objfrm = new frmAccountsConfigEdit();
            objfrm.strFormName = "Ledger";
            objfrm.ShowDialog();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            
            this.Dispose();
        }

        private void btnCloseLedger_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }





    }

}
