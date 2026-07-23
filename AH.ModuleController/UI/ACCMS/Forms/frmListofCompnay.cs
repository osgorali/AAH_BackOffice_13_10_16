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
using AH.ModuleController.UI.ACCMS.Reports.Viewer;
using System.IO;
using MayhediExportExcelToTree;

namespace AH.ModuleController.UI.ACCMS.Forms
{
    public partial class frmListofCompnay : AH.Shared.UI.frmSmartFormStandard
    {
        AccountsMSSR.ACCMSWSClient accmSc = new AccountsMSSR.ACCMSWSClient();

        public int intType;
        public frmListofCompnay()
        {
            InitializeComponent();
        }
        private void LoadListView()
        {
            LvwBranchList.Items.Clear();
            List<Branch> branch = accmSc.GetBranch().ToList();
            if (branch.Count > 0)
            {
                foreach (Branch bo in branch)
                {
                    int i;
                    i = bo.BranchFlag;
                    ListViewItem itm = new ListViewItem(bo.BranchID);
                    itm.SubItems.Add(bo.BranchName);
                    LvwBranchList.Items.Add(itm);
                }

            }
        }
        private void frmListofCompnay_Load(object sender, EventArgs e)
        {
            LoadListView();
        }

        private void LvwBranchList_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        }

        private void LvwBranchList_DoubleClick(object sender, EventArgs e)
        {
            if (LvwBranchList.SelectedItems.Count > 0)
            {
                if (intType == 0)
                {
                    frmTreeView objfrom = new frmTreeView();
                    objfrom.strBranchcode = LvwBranchList.FocusedItem.SubItems[0].Text;
                    objfrom.strBranchName = LvwBranchList.FocusedItem.SubItems[1].Text;
                    objfrom.ShowDialog();
                }
                else if (intType == 1)
                {
                    frmSubLedger objfrm = new frmSubLedger();
                    objfrm.strBranchcode = LvwBranchList.FocusedItem.SubItems[0].Text;
                    objfrm.strBranchName = LvwBranchList.FocusedItem.SubItems[1].Text;
                    objfrm.ShowDialog();
                }
                else if (intType == 2)
                {
                    frmSubLedgerTree objfrm = new frmSubLedgerTree();
                    objfrm.strBranchcode = LvwBranchList.FocusedItem.SubItems[0].Text;
                    objfrm.strBranchName = LvwBranchList.FocusedItem.SubItems[1].Text;
                    objfrm.ShowDialog();
                }


            }
        }
    }
}
