using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AH.DUtility;
using AH.ModuleController.UI.UNI.Reports.ParameterForms;
using AH.ModuleController.UI.ACMS.Forms;
using AH.ModuleController.UI.INVMS.Forms;




namespace AH.ModuleController.UI.UNI.Forms
{
    public partial class frmUNIMain : Form
    {
        public frmUNIMain()
        {
            InitializeComponent();
        }


        private void userWidgetMetro1_btnLogout_Clicked(object sender, EventArgs e)
        {

            userWidgetMetro1.Parent.Dispose();
            Utility.isAuthenticated = 0;
            frmLogIn logIn = new frmLogIn("UNI");
            logIn.atiqsLogInUserControl1.IsPrefilled = false;
            logIn.ShowDialog();
            logIn.atiqsLogInUserControl1.txtUserID.Text = "";
            logIn.atiqsLogInUserControl1.txtPassword.Text = "";
        }

        private void btnCloseModule_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void userWidgetMetro1_Load(object sender, EventArgs e)
        {
        }

        private void frmUNIMain_Load(object sender, EventArgs e)
        {
            pnlPatientRegistration.Visible = false;
            Utility.EnforceSecurity("SCMMS", menuStrip1, pnlPatientRegistration);
            Utility.InitialiseMainForm(this, pnlPatientRegistration, pnlModuleName, userWidgetMetro1, dateWidget1);
            pnlPatientRegistration.Visible = true;
            btnCloseModule.Enabled = true;
        }

        private void btnUniReq_Click(object sender, EventArgs e)
        {
            frmTransferRequisitionSCMUNIF frm = new frmTransferRequisitionSCMUNIF();
            frm.ShowDialog();
        }

        private void btnReqReceive_Click(object sender, EventArgs e)
        {
           //frmTransferReceiveUNIF frm = new frmTransferReceiveUNIF();
            frmSubStoreIssue_Latest frm = new frmSubStoreIssue_Latest();
            frm.ShowDialog();
        }

       

        private void mnuUnifrmReq_Click(object sender, EventArgs e)
        {
            frmTransferRequisitionSCMUNIF frm = new frmTransferRequisitionSCMUNIF();
            frm.ShowDialog();
        }

        private void mnuUniConsump_Click(object sender, EventArgs e)
        {
            //frmDeptConsumpUnitCon_Latest frm = new frmDeptConsumpUnitCon_Latest();
           frmDeptConsumpUnitConUNIF frm = new frmDeptConsumpUnitConUNIF();
            frm.ShowDialog();
        }

      

        private void mnuSubstoreUniformStock_Click(object sender, EventArgs e)
        {
            frmSubstoreStockUNI frm = new frmSubstoreStockUNI();
            frm.ShowDialog();
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            frmUNIReportManager frm = new frmUNIReportManager();
            frm.ShowDialog();
        }

        private void mnuRequestReceive_Click(object sender, EventArgs e)
        {
            //frmTransferReceiveUNIF frm = new frmTransferReceiveUNIF();
            //frm.ShowDialog();
            frmSubStoreIssue_Latest frm = new frmSubStoreIssue_Latest();
            frm.ShowDialog();
        }

        private void mnuPasswordChange_Click(object sender, EventArgs e)
        {
            frmPasswordReset frm = new frmPasswordReset();
            frm.ShowDialog();
        }

        private void mnuUniformConsumtionOld_Click(object sender, EventArgs e)
        {
            //frmDeptConsumpUnitCon frm = new frmDeptConsumpUnitCon();
           // frm.ShowDialog();
        }

        private void mnuConsumpEmp_Click(object sender, EventArgs e)
        {
            frmConsumptionOfEmp frm = new frmConsumptionOfEmp();
            frm.ShowDialog();
        }

        private void mmuEmpAlotmentTime_Click(object sender, EventArgs e)
        {
            frmAlotmentTimeSetUp obj = new frmAlotmentTimeSetUp();
            obj.ShowDialog();
        }

        private void mnuUniformAlotmentTimeConfig_Click(object sender, EventArgs e)
        {
            frmUniformEmpConfig obj = new frmUniformEmpConfig();
            obj.ShowDialog();
        }

        private void mmuUniReplacement_Click(object sender, EventArgs e)
        {
            frmReplacementSCMUNIF obj = new frmReplacementSCMUNIF();
            obj.ShowDialog();
        }

        private void mnuUniIssueReturn_Click(object sender, EventArgs e)
        {
            frmPurchaseReturn_Latest obj = new frmPurchaseReturn_Latest();
            obj.ShowDialog();
        }





    }
}
