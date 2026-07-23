using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AH.ModuleController.AccountsMSSR;
using AH.DUtility;
using AH.ModuleController.UI.ACCMS.Reports.ParameterForms;
using AH.ModuleController.UI.ACMS.Forms;
using TreeviewPrinting;
using System;
using AH.ModuleController.UI.BILLING.Reports.ParameterForms;
using AH.ModuleController.UI.INVMS.Forms;


namespace AH.ModuleController.UI.BILLING.Forms
{
    public partial class frmBillingMain : Form
    {
        public frmBillingMain()
        {
            InitializeComponent();
        }

        private void frmBillingMain_Load(object sender, EventArgs e)
        {
           Utility.InitialiseMainForm(this, pnlPatientRegistration, pnlModuleName, userWidgetMetro1, dateWidget1);
           Utility.EnforceSecurity("PBS", menuStrip1, pnlPatientRegistration);
           btnClose.Enabled = true;
          
        }

       

        private void userWidgetMetro1_btnLogout_Clicked(object sender, EventArgs e)
        {
            userWidgetMetro1.Parent.Dispose();
            Utility.isAuthenticated = 0;
            frmLogIn logIn = new frmLogIn("PBS");
            logIn.atiqsLogInUserControl1.IsPrefilled = false;
            logIn.ShowDialog();
            logIn.atiqsLogInUserControl1.txtUserID.Text = "";
            logIn.atiqsLogInUserControl1.txtPassword.Text = "";
        }

        private void btnBillEntry_Click(object sender, EventArgs e)
        {
            frmBillTracking objfrm = new frmBillTracking();
            objfrm.ShowDialog();
        }

        private void btnBillApproved_Click(object sender, EventArgs e)
        {
            frmApprovedBillEntry objfrm = new frmApprovedBillEntry();
         
            objfrm.ShowDialog();
        }

        private void btnReceipt_Click(object sender, EventArgs e)
        {
            frmBillReceipt objfrm = new frmBillReceipt();
            objfrm.ShowDialog();
        }

        private void btnBillingReports_Click(object sender, EventArgs e)
        {
            frmBillReport objfrm = new frmBillReport();
            objfrm.ShowDialog();
        }

        private void mnuSupplierType_Click(object sender, EventArgs e)
        {
            frmSupplierType objfrm = new frmSupplierType();
            objfrm.ShowDialog();
        }

        private void mnuSupplierTaxVAt_Click(object sender, EventArgs e)
        {
            frmTaxVatMapping objfrm = new frmTaxVatMapping();
            objfrm.ShowDialog();
        }

        private void mnuSupplierBangla_Click(object sender, EventArgs e)
        {
            frmSupplierUpdate objfrm = new frmSupplierUpdate();
            objfrm.ShowDialog();
        }

        private void mnuBillProcess_Click(object sender, EventArgs e)
        {
            frmBillProcessApproved objfrm = new frmBillProcessApproved();
            objfrm.ShowDialog();
        }

        private void mnuBillReceiptPo_Click(object sender, EventArgs e)
        {
            frmPoReceipt objfrm = new frmPoReceipt();
            objfrm.ShowDialog();

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void mnuPoReceipt_Click(object sender, EventArgs e)
        {
            frmPoReceiptforBill objfrm = new frmPoReceiptforBill();
            objfrm.ShowDialog();
        }

        private void chkDashboard_CheckedChanged(object sender, EventArgs e)
        {
            if (chkDashboard.Checked == true)
            {
                chkDashboard.Checked = false;
                frmDashBoard objfrm = new frmDashBoard();
                objfrm.Top = 0;
                objfrm.Left = 0;
                objfrm.ShowDialog();


            }
          
        }

        private void mnuBillAgeingInfo_Click(object sender, EventArgs e)
        {
            frmAgeingSearch_Latest obj = new frmAgeingSearch_Latest();
            obj.ShowDialog();
        }

        private void mnuManualBillEntry_Click(object sender, EventArgs e)
        {
            frmManualEnt_Latest obj = new frmManualEnt_Latest();
            obj.ShowDialog();
        }

        private void mnuSupplierDue_Click(object sender, EventArgs e)
        {
            frmSupplierDueList obj = new frmSupplierDueList();
            obj.ShowDialog();
        }

       

       



    }
}
