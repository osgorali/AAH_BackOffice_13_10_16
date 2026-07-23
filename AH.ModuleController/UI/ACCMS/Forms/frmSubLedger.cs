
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
    public partial class frmSubLedger : AH.Shared.UI.frmSmartFormStandard
    {
        AccountsMSSR.ACCMSWSClient accmsc = new AccountsMSSR.ACCMSWSClient();
        List<GroupsConfig> objGroup = new List<GroupsConfig>();



        public frmSubLedger()
        {
            InitializeComponent();
        }
        private void GetGroupWithoutSubledger()
        {

            //List<GroupsConfig> GloGroup = new List<GroupsConfig>();
            DGleft.AllowUserToAddRows = true;
            DGleft.Rows.Clear();
          
            int j, i = 0;
            objGroup = accmsc.GetgroupSubLedger("WithoutSubLedger").ToList();
            j = objGroup.Count;

            if (j > 0)
            {
                try
                {
                    DGleft.Rows.Add(j);
              
                    foreach (GroupsConfig con in objGroup)
                    {
                        //dataGridView1.Rows.Add(1);
                        //string unit = odal.GetProductUnit(ds.Tables[0].Rows[i]["product_id"].ToString());
                        DGleft[0, i].Value = con.Grcode;
                        DGleft[1, i].Value = con.GrCodeAllocation;
                        DGleft[2, i].Value = con.GrName;
                        if (i % 2 == 0)
                        {
                            DGleft.Rows[i].DefaultCellStyle.BackColor = Color.Bisque ;
                        }
                        else
                        {
                            DGleft.Rows[i].DefaultCellStyle.BackColor = Color.White;
                        }
                        i = i + 1;

                    }
                    DGleft.AllowUserToAddRows = false;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }

            }
        }
        private void GetGroupWithSubledger()
        {

            //List<GroupsConfig> GloGroup = new List<GroupsConfig>();
            DGRight.AllowUserToAddRows = false;
            DGRight.Rows.Clear();

            int j, i = 0;
            List<GroupsConfig> GloGroup = accmsc.GetgroupSubLedger("WithSubLedger").ToList();
            j = GloGroup.Count;

            if (j > 0)
            {
                try
                {
                    DGRight.Rows.Add(j);

                    foreach (GroupsConfig con in GloGroup)
                    {
                        //dataGridView1.Rows.Add(1);
                        //string unit = odal.GetProductUnit(ds.Tables[0].Rows[i]["product_id"].ToString());
                        DGRight[0, i].Value = con.Grcode;
                        DGRight[1, i].Value = con.GrCodeAllocation;
                        DGRight[2, i].Value = con.GrName;
                        if (i % 2 == 0)
                        {
                            DGRight.Rows[i].DefaultCellStyle.BackColor = Color.Beige ;
                        }
                        else
                        {
                            DGRight.Rows[i].DefaultCellStyle.BackColor = Color.White;
                        }
                        i = i + 1;

                    }
                    DGRight.AllowUserToAddRows = false;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }

            }
        }
        private void frmSubLedger_Load(object sender, EventArgs e)
        {
            GetGroupWithoutSubledger();
            GetGroupWithSubledger();
        }

        private void txtSerach_KeyUp(object sender, KeyEventArgs e)
        {
            try
            {
                long result;
                int intCheck;
                if (long.TryParse(txtSerach.Text, out result))
                {
                    intCheck = 0;
                }
                else
                {
                    intCheck = 1;
                }

                SearchListView(objGroup, intCheck, txtSerach.Text);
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

            DGleft.Rows.Clear();
            try
            {

                int i = query.Count();
                int j = 0;
                if (i > 0)
                {
                    DGleft.Rows.Add(i);
                    foreach (GroupsConfig ldr in query)
                    {
                        //lstLedger.Items.Add(ldr.strLedgerName);
                        DGleft[0, j].Value = ldr.Grcode;
                        DGleft[1, j].Value = ldr.GrCodeAllocation;
                        DGleft[2, j].Value = ldr.GrName;
                        if (j % 2 == 0)
                        {
                            DGleft.Rows[j].DefaultCellStyle.BackColor = Color.Bisque;
                        }
                        else
                        {
                            DGleft.Rows[j].DefaultCellStyle.BackColor = Color.White;
                        }
                        j = j + 1;
                    }
                    DGleft.AllowUserToAddRows = false;
                }

            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }

        private void btnLeft_Click(object sender, EventArgs e)
        {
            int selRaw;
            if (DGleft.SelectedRows != null)
            {
               
                int i = Convert.ToInt16(DGleft.CurrentRow.Index.ToString());

                DGRight.AllowUserToAddRows = true;
                selRaw = Convert.ToInt16(DGRight.RowCount.ToString());
                selRaw = selRaw - 1;
                DGRight.Rows.Add(1);
                DGRight[0, selRaw].Value = DGleft[0, i].Value; ;
                DGRight[1, selRaw].Value = DGleft[1, i].Value; ;
                DGRight[2, selRaw].Value = DGleft[2, i].Value;
                DGleft.Rows.RemoveAt(i);
                DGRight.AllowUserToAddRows = false ;
            }
        }

        private void pnlMain_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnRight_Click(object sender, EventArgs e)
        {
            int selRaw;
            if (DGRight.SelectedRows != null)
            {

                int i = Convert.ToInt16(DGRight.CurrentRow.Index.ToString());

                DGleft.AllowUserToAddRows = false ;
                selRaw = Convert.ToInt16(DGRight.RowCount.ToString());
                selRaw = selRaw - 1;
                DGleft.Rows.Add(1);
                DGleft[0, selRaw].Value = DGRight[0, i].Value; ;
                DGleft[1, selRaw].Value = DGRight[1, i].Value; ;
                DGleft[2, selRaw].Value = DGRight[2, i].Value;
                if (DGRight.Rows.Count> 1)
                {
                    DGRight.Rows.RemoveAt(i);
                }
                else
                {
                    DGRight.Rows.Clear();
                }
                RemoveemtyRows(DGleft);
                DGRight.AllowUserToAddRows = false;
            }
        }

        private void RemoveemtyRows(DataGridView  dg)
        {
            for (int i=0 ;i< dg.Rows.Count;i++)
            {
                if (dg[1,i].Value == null )
                {
                    dg.Rows.RemoveAt(i);
                    
                }
            }
        }
         private GroupsConfig PopulateGroups()
        {
             //string strGroupcode="";
            GroupsConfig objgroups = new GroupsConfig();
            //for (int i = 0; i < DGRight.Rows.Count ;i++ )
            //{
            //    if (i == 0)
            //    {
            //        strGroupcode = "('" + DGRight[0, i].Value.ToString() + "'" ;
            //    }
            //    else
            //    {
            //        strGroupcode = strGroupcode + "," + "'" + DGRight[0, i].Value.ToString() + "'";
            //    }
            //}
            //Int32 intlength = strGroupcode.Length;
            //strGroupcode = strGroupcode.Substring(0, intlength) + "";
            //strGroupcode += ")";
            //objgroups.Grcode = strGroupcode;
            EntryParameter ep = new EntryParameter();
            ep.EntryBy = Utility.UserId;
            ep.CompanyID = Utility.CompanyID;
            ep.LocationID = Utility.LocationID;
            ep.MachineID = Utility.MachineID;
            objgroups.EntryParameter = ep;
            return objgroups;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
             short intSave = 0;
             string strGroupcode;
            //if (ValidateFields() == false)
            //{
            //    return;
            //}
            try
            {
                var strResponse = MessageBox.Show("Do You  want to Save?", "Save Button", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (strResponse == DialogResult.Yes)
                {
                    GroupsConfig objGrp = this.PopulateGroups();

                    for (int i = 0; i < DGRight.Rows.Count; i++)
                    {
                        
                            strGroupcode = DGRight[0, i].Value.ToString() ;
                            intSave = accmsc.UpdateSubledgerGroup(strGroupcode,1,objGrp);
                      
                    }
                    for (int i = 0; i < DGleft.Rows.Count; i++)
                    {

                        strGroupcode = DGleft[0, i].Value.ToString();
                        intSave = accmsc.UpdateSubledgerGroup(strGroupcode, 0, objGrp);

                    }

                    if (intSave == 0)
                    {
                        MessageBox.Show(Utility.InsertMsg, Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    else if (intSave > 0)
                    {
                        //MessageBox.Show(Utility.InsertMsg, Utility.MessageSuccessCaption, MessageBoxButtons.OK, MessageBoxIcon.Information);
                        //txtGroupName.Text = "";
                        //txtUnder.Text = "";
                        //txtGroupName.Focus();
                        //DGRight.Rows.Clear();
                        //LoadListView();
                        //GetGroup();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void pnlTop_Paint(object sender, PaintEventArgs e)
        {

        }










    }
}
