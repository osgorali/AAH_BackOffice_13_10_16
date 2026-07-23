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
using AH.ModuleController.UI.ACCMS.Forms;
using AH.ModuleController.UI.ACMS.Forms;
//using AH.ModuleController.UI.ATMS.Forms;
//using AH.ModuleController.UI.FNB.Forms;
using AH.ModuleController.ACMSSR;
using AH.ModuleController.UI.BILLING.Forms;
using AH.ModuleController.UI.UNI.Forms;

namespace AH.ModuleController
{
    public partial class frmLogIn : Form
    {
        private string moduleName;
        ACMSSR.ACMSWSClient clnt = new ACMSWSClient();
        public frmLogIn(string moduleName)
        {
            
            this.moduleName = moduleName;
            if (Utility.isAuthenticated == 1)
            {
                // atiq_s_User_LoginControl1.Parent.Dispose();

                loadForms();
            }
            InitializeComponent();

        }

        //protected override void OnCreateControl()
        //{
        //    //Rectangle screenRect = Screen.GetBounds(Bounds);
        //    //// get the Screen Boundy
        //    //ClientSize = new Size((int)(screenRect.Width / 2),

        //    //(int)(screenRect.Height / 2)); // set the size of the form
        //    //atiqsLogInUserControl1.Location = new
        //    //Point((screenRect.Width / 2 - ClientSize.Width / 2) + 50,

        //    //(screenRect.Height / 2 - ClientSize.Height / 2) + 50); // Center the Location of
        //    base.OnCreateControl();
        //}

        private void Form3_Load(object sender, EventArgs e)
        {



        }



        private void loadForms()
        {


            if (moduleName == Utility.Module.ACCMS.ToString())
            {
                frmACCMSMain frmMain = new frmACCMSMain();
                frmMain.ShowDialog();
            }
            if (moduleName == Utility.Module.ACMS.ToString())
            {
                frmACMSMain frmMain = new frmACMSMain();
                frmMain.ShowDialog();
            }
            if (moduleName == Utility.Module.PBS.ToString())
            {
                frmBillingMain frmMain = new frmBillingMain();
                frmMain.ShowDialog();
            }
            if (moduleName == Utility.Module.INVMS.ToString())
            {
                frmUNIMain objfrm = new frmUNIMain();
                objfrm.ShowDialog();
            }
        }

        private void atiqsLogInUserControl1_btnLonIn_Clicked(object sender, EventArgs e)
        {

        }

        private void atiqsLogInUserControl1_btnLogIn_Clicked(object sender, EventArgs e)
        {

        }

        private void atiqsLogInUserControl1_Load(object sender, EventArgs e)
        {

            if (moduleName == "INVMS")
            {
                atiqsLogInUserControl1.txtModuleName.Text = "UNI";
            }
            else
            {
                atiqsLogInUserControl1.txtModuleName.Text = moduleName;
            }
            Utility.CenterObject(atiqsLogInUserControl1);
        }

        static bool IsPasswordValid(string password)
        {
            // Check if the password length is at least 8 characters
            if (password.Length < 6)
            {
                return false;
            }

            // Check if the password contains at least one uppercase letter
            if (!password.Any(char.IsUpper))
            {
                return false;
            }

            // Check if the password contains at least one lowercase letter
            if (!password.Any(char.IsLower))
            {
                return false;
            }

            // Check if the password contains at least one digit
            if (!password.Any(char.IsDigit))
            {
                return false;
            }

            // Check if the password contains at least one special character
            if (!password.Any(ch => !char.IsLetterOrDigit(ch)))
            {
                return false;
            }

            // If all criteria are met, the password is valid
            return true;
        }

        private void atiqsLogInUserControl1_btnLogIn_Clicked_1(object sender, EventArgs e)
        {
            //opdS
            Utility.UserId = atiqsLogInUserControl1.UserID;
            string userId = atiqsLogInUserControl1.UserID;
            string password = atiqsLogInUserControl1.Password;
            atiqsLogInUserControl1.lblMismatch.Text = "Please wait while verifying password";
            try
            {
                User user = clnt.GetUser(userId);
                if (userId != user.EmpID)
                {
                    atiqsLogInUserControl1.lblMismatch.Text = "Invalid User ID!!  Please try again.";
                    atiqsLogInUserControl1.txtUserID.Focus();
                    return;
                }

                if (password != Utility.Decrypt(user.UserPassw, user.EmpID))
                {
                    atiqsLogInUserControl1.lblMismatch.Text = "Password mismatch!!  Please try again.";
                    atiqsLogInUserControl1.txtUserID.Focus();
                    return;
                }


                if (atiqsLogInUserControl1.Password.Length > 0)
                {
                    if (!IsPasswordValid(atiqsLogInUserControl1.Password))
                    {
                        MessageBox.Show("Please change your password! \n The password must contain at least one uppercase letter, one lowercase letter, one digit, and one special character to meet the required security criteria.!!!", Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        frmPasswordReset frmPasswordReset = new frmPasswordReset();
                        frmPasswordReset.ShowDialog();
                        return;
                    }
                }


                try
                {
                    var x = Int32.Parse(user.ActiveDate);

                    if (x > 89)
                    {
                        MessageBox.Show("Your password has expired. Please proceed to change your password for security.!!!", Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        frmPasswordReset frmPasswordReset = new frmPasswordReset();
                        frmPasswordReset.ShowDialog();
                        return;
                    }

                    if (x > 80)
                    {
                        DialogResult result = MessageBox.Show("Your password will be expaire witnin (" + (x - 80).ToString() + ") \n do you want to change password?", "Confirmation", MessageBoxButtons.YesNo);

                        if (result == DialogResult.Yes)
                        {
                            // The user clicked "Yes," perform the action here
                            frmPasswordReset frmPasswordReset = new frmPasswordReset();
                            frmPasswordReset.ShowDialog();
                            return;
                        }
                    }
                }
                catch { }



                if (password == Utility.Decrypt(user.UserPassw, user.EmpID))
                {
                    atiqsLogInUserControl1.lblMismatch.Text = "";
                    Utility.UserName = user.NickName;
                    Utility.UserImageID = user.PhotoPath;
                    Utility.EmployeePhoto = user.EmpPhoto;
                    Utility.UserDepartmentTypeID = user.Department.DepartmentGroup.DepartmentType.TypeID;
                    Utility.UserDepartmentTypeTitle = user.Department.DepartmentGroup.DepartmentType.TypeTitle;
                    Utility.UserDepartID = user.Department.DepartmentID;
                    Utility.UserDepartment = user.Department.DepartmentTitle;
                    Utility.UserDesignationID = user.Designation.DesignationId;
                    Utility.UserUnitID = user.DepartmentUnit.UnitId;
                    Utility.UserDesignation = user.Designation.DesignationTitle;
                    Utility.UserDepartmentGroupID = user.Department.DepartmentGroup.DepartmentGroupID;
                    Utility.UserDepartmentGroupTiitle = user.Department.DepartmentGroup.DepartmentGroupTitle;
                    Utility.CompanyID = "1";
                    Utility.LocationID = "1";
                    Utility.MachineID = Utility.TruncateLongString(Utility.GetMachineName(), 14);
                    Utility.UserUnitID = user.DepartmentUnit.UnitId;
                    Utility.UserUnitTitle = user.DepartmentUnit.UnitTitle;
                    //  Utility.LogInType=user.
                    Utility.isAuthenticated = 1;


                    List<ACMSSR.AccessList> accessList = clnt.GetUserObjectList(userId).ToList();
                    Utility.AccessLists.Clear();
                    foreach (ACMSSR.AccessList l in accessList)
                    {
                        DUtility.AccessList lst = new DUtility.AccessList();
                        lst.ModuleID = l.ModuleID;
                        lst.ObjID = l.ObjID;
                        lst.RoleID = l.RoleID;
                        lst.RoleName = l.RoleName;
                        Utility.AccessAdd(lst);

                    }


                    atiqsLogInUserControl1.Parent.Dispose();
                    //frmACCMSMain objfrm = new frmACCMSMain();
                    //objfrm.ShowDialog();
                    loadForms();
                }
                else
                {
                    //MessageBox.Show("User ID and Password mismatch!!" + Utility.CrLf + "            Please try again.", Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    atiqsLogInUserControl1.lblMismatch.Text = "Password mismatch!!  Please try again.";
                    atiqsLogInUserControl1.txtUserID.Focus();
                    return;
                }
            }
    
            catch (Exception ex)
            {
               //MessageBox.Show(ex.ToString(), Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
               
            }



        }

        private void frmLogIn_Load(object sender, EventArgs e)
        {
            // CheckDateFormat();
        }


    }

}