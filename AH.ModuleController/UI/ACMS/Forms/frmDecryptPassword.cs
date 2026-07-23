using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using AH.ModuleController.ACMSSR;
using AH.DUtility;
using System.Security.Cryptography;
using System.IO;
using System.Web;

namespace AH.ModuleController.UI.ACMS.Forms
{
    public partial class frmDecryptPassword : AH.Shared.UI.frmSmartFormStandard
    {
        ACMSSR.ACMSWSClient clnt = new ACMSWSClient();
        public frmDecryptPassword()
        {
            InitializeComponent();
        }
        EntryParameter oEntryParameter = new EntryParameter();
        User oUserBO = new User();

        private void frmPasswordReset_Load(object sender, EventArgs e)
        {
            txtEmployeeID.Select(); 
        }
    
        /************************************************************************/
 
        private void btnCheck_Click(object sender, EventArgs e)
        {
            List<string> vf = new List<string>() { "txtEmployeeID"};
            Control control = Utility.ReqFieldValidator(this, vf);
            if (control != null)
            {
                MessageBox.Show(Utility.getFMS(control.Name) + Utility.Req, Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                control.Focus();
                return;
            }
            User oUser = clnt.GetUser(txtEmployeeID.Text);
            txtUserName.Text = oUser.NickName;
            string decryptpass = Utility.Decrypt(oUser.UserPassw,txtEmployeeID.Text);
            txtNewPassword.Text=decryptpass;
        }
      
    }
}
