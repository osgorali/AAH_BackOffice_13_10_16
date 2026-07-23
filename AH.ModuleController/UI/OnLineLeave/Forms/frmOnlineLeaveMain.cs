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
using AH.ModuleController.UI.ACMS.Forms;
using AH.ModuleController.UI.FNB.Reports.ParameterForms;
using AH.ModuleController.UI.OnLineLeave.Forms;

namespace AH.ModuleController
{
    public partial class frmOnlineLeaveMain : Form
    {
        public frmOnlineLeaveMain()
        {
            InitializeComponent();
        }

        private void frmOnlineLeaveMain_Load(object sender, EventArgs e)
        {
            pnlPatientRegistration.Visible = false;
            Utility.EnforceSecurity("EP", menuStrip1, pnlPatientRegistration);
            Utility.InitialiseMainForm(this, pnlPatientRegistration, pnlModuleName, userWidgetMetro1, dateWidget1);
            pnlPatientRegistration.Visible = true;
            btnCloseModule.Enabled = true;
        }

        private void mnuSupervisorNHODAssign_Click(object sender, EventArgs e)
        {
            frmSupervisorNHODAssign fm = new frmSupervisorNHODAssign();
            fm.ShowDialog();
        }

        private void mnuLeaveRequest_Click(object sender, EventArgs e)
        {
            frmEmployee fm = new frmEmployee();
            fm.ShowDialog();
        }

        private void userWidgetMetro1_btnLogout_Clicked(object sender, EventArgs e)
        {
            userWidgetMetro1.Parent.Dispose();
            Utility.isAuthenticated = 0;
            frmLogIn logIn = new frmLogIn("EP");
            logIn.atiqsLogInUserControl1.IsPrefilled = false;
            logIn.ShowDialog();
            logIn.atiqsLogInUserControl1.txtUserID.Text = "";
            logIn.atiqsLogInUserControl1.txtPassword.Text = "";
        }

        private void userWidgetMetro1_Load(object sender, EventArgs e)
        {

        }

        private void mnuAttnReqAOrCancelHR_Click(object sender, EventArgs e)
        {
            frmLeaveReqApproveOrCancelHR lvapp = new frmLeaveReqApproveOrCancelHR("A");
            lvapp.ShowDialog();
        }

        private void mnuLvReqAOrCancelHR_Click(object sender, EventArgs e)
        {
            frmLeaveReqApproveOrCancelHR lvapp = new frmLeaveReqApproveOrCancelHR("L");
            lvapp.ShowDialog();
        }

        private void mnuAttnReqAOrCancelSupervisor_Click(object sender, EventArgs e)
        {
            frmLeaveNAttnApprove frm = new frmLeaveNAttnApprove("A");
            frm.ShowDialog();
        }

        private void mnuLvReqAOrCancelSupervisor_Click(object sender, EventArgs e)
        {
            frmLeaveNAttnApprove frm = new frmLeaveNAttnApprove("L");
            frm.ShowDialog();
        }

        private void mnuAttendanceRequest_Click(object sender, EventArgs e)
        {
            frmAttendanceApplication frm = new frmAttendanceApplication();
            frm.ShowDialog();
        }

        private void btnCloseModule_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void mnuSupervisorNHOD_Click(object sender, EventArgs e)
        {

        }

        private void btnLeaveRequest_Click(object sender, EventArgs e)
        {
            frmEmployee fm = new frmEmployee();
            fm.ShowDialog();
        }

        private void btnAttnRequest_Click(object sender, EventArgs e)
        {
            frmAttendanceApplication frm = new frmAttendanceApplication();
             frm.ShowDialog();
        }

        private void btnLVNAttnReqAccept_Click(object sender, EventArgs e)
        {
            frmLeaveNAttnApprove frm = new frmLeaveNAttnApprove("L");
            frm.ShowDialog();
        }
    }
}
