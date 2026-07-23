using AH.DUtility;
using AH.ModuleController.ACMSSR;
using AH.ModuleController.IPDSR;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AH.ModuleController.UI.ACMS.Forms
{
    public partial class frmVerifyLogin : AH.Shared.UI.frmSmartFormStandard
    {
        ACMSSR.ACMSWSClient clnt = new ACMSWSClient();

        public frmVerifyLogin()
        {
            InitializeComponent();
        }
        public string TheValue
        {
            get { return txtValue.Text; }
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
              User user = clnt.GetUser(txtUserID.Text);
                if (txtUserID.Text != user.EmpID)
                    {
                        MessageBox.Show("Invalid User ID!!  Please try again.");
                        txtUserID.Focus();
                        return;
                    }
                if (txtPassword.Text == Utility.Decrypt(user.UserPassw, user.EmpID))
                {
                    txtValue.Text = txtUserID.Text;
                    this.Dispose();
                }
                else
                {
                    txtValue.Text = "0";
                    MessageBox.Show("Wrong Password!");
                    return;
                }

         }

    }
}
