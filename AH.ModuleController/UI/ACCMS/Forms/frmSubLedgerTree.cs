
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
using MayhediExportExcelToTree;


namespace AH.ModuleController.UI.ACCMS.Forms
{
    public partial class frmSubLedgerTree : AH.Shared.UI.frmSmartFormStandard
    {
        private System.Windows.Forms.TreeNode NodeX;
        private const string mcGROUP_PREFIX = "G_";
        private const string mcLEDGER_PREFIX = "L_";
        List<string> objLedger = new List<string>();


        AccountsMSSR.ACCMSWSClient accmsc = new AccountsMSSR.ACCMSWSClient();



        public frmSubLedgerTree()
        {
            InitializeComponent();
        }

        private void pnlMain_Paint(object sender, PaintEventArgs e)
        {

        }

        private void frmSubLedgerTree_Load(object sender, EventArgs e)
        {
            try
            {
                GetGroupsTreeView();
                //GetGroupsTreeView1();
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


        private void GetGroupsTreeView()
        {
            string strGroup;
            string strCodeAllo;
            int i = 0;
            System.Windows.Forms.TreeNode oNodex = null;
            this.tvwGroup.Nodes.Clear();
            //oNodex = tvwGroup.Nodes.Add(mcGROUP_PREFIX + "Assets", "Assets", "closed");
            //oNodex.Expand();
            //oNodex = tvwGroup.Nodes.Add(mcGROUP_PREFIX + "Liabilities", "Liabilities", "closed");
            //oNodex.Expand();
            //oNodex = tvwGroup.Nodes.Add(mcGROUP_PREFIX + "Income", "Income", "closed");
            //oNodex.Expand();
            //oNodex = tvwGroup.Nodes.Add(mcGROUP_PREFIX + "Expenses", "Expenses", "closed");
            //oNodex.Expand();
            List<GroupsConfig> grp = accmsc.GetSubledgerTreeview().ToList();
            try
            {
                foreach (GroupsConfig grps in grp)
                {
                    strGroup = grps.GrName.ToString();
                    strCodeAllo = grps.Grcode.ToString();
                    oNodex = tvwGroup.Nodes.Add(mcGROUP_PREFIX + grps.Grcode.ToString(), grps.GrCodeAllocation + '~' + strGroup, "closed");

                    //oNodex = tvwGroup.Nodes.Find(mcGROUP_PREFIX + grps.GrParent.ToString(), true)[0].Nodes.Add(mcGROUP_PREFIX + strGroup, strCodeAllo + '~' + strGroup, "closed");
                    tvwGroup.Nodes[i].Tag = grps.GrPrimaryType.ToString();
                    //int j= accmSc.SaveTree(mcGROUP_PREFIX + grps.GrParent.ToString(),mcGROUP_PREFIX + strGroup,strGroup);
                    oNodex.Expand();
                    oNodex.EnsureVisible();
                    GetLedgerItem(grps.Grcode );
                    ////oNodex.ImageIndex=imageList1.Images[0];
                    i = i + i;
                }
            }
            catch (Exception ex)
            {
                //MessageBox.Show(oNodex.ToString());
            }


        }

        private void GetLedgerItem(string vstrRoot)
        {
            string strChild;
            //objLedger.Clear();
            List<Ledgers> objLed = accmsc.GetLedgerTreeviewSubLedger (vstrRoot).ToList();
            foreach (Ledgers ldr in objLed)
            {
                strChild = ldr.strLedgerCode + '~' + ldr.strLedgerName.ToString();
                NodeX = tvwGroup.Nodes.Find(mcGROUP_PREFIX + vstrRoot, true)[0].Nodes.Add(mcLEDGER_PREFIX + strChild, strChild, "leaf");
                objLedger.Add(strChild);
                NodeX.ImageIndex = 1;
            }
        }

        private void pnlTop_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            string Chosen_File = "";

            SaveFileDialog optSave = new SaveFileDialog();
            optSave.ValidateNames = true;
            optSave.Title = "Browse Text Files";
            optSave.Filter = "xlsx (*.xlsx)|*.xlsx";
            optSave.FilterIndex = 2;
            optSave.RestoreDirectory = true;

            if (optSave.ShowDialog() == DialogResult.OK)
            {
                Chosen_File = optSave.FileName;
            }
            if (Chosen_File == String.Empty)
            {
                return;
            }
            Export.ExportToExcel(tvwGroup, Chosen_File);
            MessageBox.Show("Export Success");
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                GetGroupsTreeView1();
                var print = new TreeviewPrinting.PrintHelper();
                //print.PrintPreviewTree(this.treeviewprint, "Chart of Accounts of Ali Hospital");
                print.PrintTree(this.treeviewprint, "     Chart of Accounts of Ali Hospital");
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



        private void GetGroupsTreeView1()
        {
            string strGroup;
            string strCodeAllo;
            int i = 0;
            System.Windows.Forms.TreeNode oNodex = null;
            this.treeviewprint.Nodes.Clear();
            //oNodex = tvwGroup.Nodes.Add(mcGROUP_PREFIX + "Assets", "Assets", "closed");
            //oNodex.Expand();
            //oNodex = tvwGroup.Nodes.Add(mcGROUP_PREFIX + "Liabilities", "Liabilities", "closed");
            //oNodex.Expand();
            //oNodex = tvwGroup.Nodes.Add(mcGROUP_PREFIX + "Income", "Income", "closed");
            //oNodex.Expand();
            //oNodex = tvwGroup.Nodes.Add(mcGROUP_PREFIX + "Expenses", "Expenses", "closed");
            //oNodex.Expand();
            List<GroupsConfig> grp = accmsc.GetSubledgerTreeview().ToList();
            try
            {
                foreach (GroupsConfig grps in grp)
                {
                    strGroup = grps.GrName.ToString();
                    strCodeAllo = grps.Grcode.ToString();
                    oNodex = treeviewprint.Nodes.Add(mcGROUP_PREFIX + grps.Grcode.ToString(), grps.GrCodeAllocation + '~' + strGroup, "closed");

                    //oNodex = tvwGroup.Nodes.Find(mcGROUP_PREFIX + grps.GrParent.ToString(), true)[0].Nodes.Add(mcGROUP_PREFIX + strGroup, strCodeAllo + '~' + strGroup, "closed");
                    treeviewprint.Nodes[i].Tag = grps.GrPrimaryType.ToString();
                    //int j= accmSc.SaveTree(mcGROUP_PREFIX + grps.GrParent.ToString(),mcGROUP_PREFIX + strGroup,strGroup);
                    oNodex.Expand();
                    oNodex.EnsureVisible();
                    GetLedgerItem1(grps.Grcode);
                    ////oNodex.ImageIndex=imageList1.Images[0];
                    i = i + i;
                }
            }
            catch (Exception ex)
            {
                //MessageBox.Show(oNodex.ToString());
            }


        }




        private void GetLedgerItem1(string vstrRoot)
        {
            string strChild;
            //objLedger.Clear();
            List<Ledgers> objLed = accmsc.GetLedgerTreeviewSubLedger(vstrRoot).ToList();
            foreach (Ledgers ldr in objLed)
            {
                strChild = ldr.strLedgerCode + '~' + ldr.strLedgerName.ToString();
                NodeX = treeviewprint.Nodes.Find(mcGROUP_PREFIX + vstrRoot, true)[0].Nodes.Add(mcLEDGER_PREFIX + strChild, strChild, "leaf");
                objLedger.Add(strChild);
                NodeX.ImageIndex = 1;
            }
        }


    }
}
