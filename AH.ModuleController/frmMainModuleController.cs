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
using AH.ModuleController;
using System.Net;


namespace AH.ModuleController
{
    public partial class frmMainModuleController : Form
    {
        private int i = 0;
        public frmMainModuleController()
        {
               InitializeComponent();
        }

        private void frmMainModuleController_Load(object sender, EventArgs e)
        {
            timer1.Start();

            pnlModuleContainer.Visible = false;
            Utility.CenterObject(pnlModuleContainer);
            pnlModuleContainer.Top = frmLabel.Top +70;
            pnlModuleContainer.Left = 520;
            frmLabel.Left = pnlModuleContainer.Left + pnlModuleContainer.Width / 3;
            pnlModuleContainer.Visible = true;
            string hostName = Dns.GetHostName(); // Retrive the Name of HOST
            // Get the IP
            string myIP = Dns.GetHostByName(hostName).AddressList[0].ToString();
            lblIpAddress.Text = "IP Address:" + myIP.ToString();
            lblIpAddress.Location = new Point(1600, 2);
            panel5.Location = new Point(1400, 1);
            lblServerName.Top = frmLabel.Top + 64;
            lblServerName.Left = pnlModuleContainer.Right + 20;
        }

        private void btnTopClose_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void btnPatientRegistrationModule_Click(object sender, EventArgs e)
        {
            populateLogIn(Utility.Module.RegMIS.ToString());
        }

        private void btnOutPatientModule_Click(object sender, EventArgs e)
        {
            populateLogIn(Utility.Module.OPDMIS.ToString());
        }

        private void btnReceiptionModule_Click(object sender, EventArgs e)
        {
            populateLogIn("Receiption");
        }

        private void populateLogIn(string moduleName)
        {
            try
            {
            frmLogIn login = new frmLogIn(moduleName);
            
            login.atiqsLogInUserControl1.ModuleName = moduleName;
            login.atiqsLogInUserControl1.IsPrefilled = true;
            if (Utility.isAuthenticated == 0)
            {
               
                login.Show();
                
            }
            else
            {
               
            }
            login.atiqsLogInUserControl1.Left = login.Width / 2 - login.atiqsLogInUserControl1.Width/2;
            }
            //catch (System.ServiceModel.CommunicationException commp)
            //{
            //    MessageBox.Show(Utility.CommunicationErrorMsg, Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    this.Dispose();
            //}
            catch (Exception ex)
            {
                //MessageBox.Show(ex.ToString(), Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                //this.Dispose();
            }
            
       }

        private void btnInPatientModule_Click(object sender, EventArgs e)
        {
            populateLogIn(Utility.Module.IPDMIS.ToString());
        }

        private void btnPathologyModule_Click(object sender, EventArgs e)
        {
            populateLogIn(Utility.Module.DMSMIS.ToString());
        }

        private void btnDRS_Click(object sender, EventArgs e)
        {
            populateLogIn(Utility.Module.DRSMIS.ToString());
        }

        private void btnPRMSModule_Click(object sender, EventArgs e)
        {
            populateLogIn(Utility.Module.PRMIS.ToString());
        }

        private void btnMISReports_Click(object sender, EventArgs e)
        {
            bool blngCheck = ExeFile.Fire("MIS");
                //OthersEXE.Call.Fire("MIS");
            if (blngCheck == false)
            {
                MessageBox.Show("No Exe Found");
                return;
            }
            this.Dispose();
        }

        private void btnACCMS_Click(object sender, EventArgs e)
        {
            populateLogIn(Utility.Module.ACCMS.ToString());
        }

        private void frmMainModuleController_Activated(object sender, EventArgs e)
        {
            //List<DUtility.AccessList> moduels = Utility.AccessLists.GroupBy(x => x.ModuleID).Select(y => y.First()).ToList();

            //foreach (string m in Utility.Modules)
            //{
            //    this.Controls.Find(m, true)[0].Enabled = false;

            //}
        }

        private void btnSystemAdmin_Click(object sender, EventArgs e)
        {
            //populateLogIn(Utility.Module.ACMS.ToString());
        }

        private void btnAdminisrationModule_Click(object sender, EventArgs e)
        {
            //populateLogIn(Utility.Module.ADMIS.ToString());
        }


        private void btnAppointmentModule_Click(object sender, EventArgs e)
        {
            populateLogIn(Utility.Module.APMS.ToString());
        }

        private void frmMainModuleController_Click(object sender, EventArgs e)
        {
           // MenuEnableDisable();
        }


        private void MenuEnableDisable() {
            foreach (string module in Utility.modulesList)
            {
                this.Controls.Find(Utility.GetModuleMapping(module), true)[0].Enabled = false;
            }
            List<string> moduels = Utility.AccessLists.Select(x => x.ModuleID).Distinct().ToList();
            if (moduels.Count > 0)
            {

                foreach (string m in moduels)
                {
                    this.Controls.Find(Utility.GetModuleMapping(m), true)[0].Enabled = true;

                }
            }
        
        }

        private void btnOperationTheatreModule_Click(object sender, EventArgs e)
        {
            populateLogIn(Utility.Module.OPRMIS.ToString());
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void btnNursingWorkbenchModule_Click(object sender, EventArgs e)
        {
            populateLogIn(Utility.Module.NWMS.ToString());
        }

        private void btnCanteenModule_Click(object sender, EventArgs e)
        {
            populateLogIn(Utility.Module.FnBMS.ToString());
        }

        private void btnDIETModule_Click(object sender, EventArgs e)
        {
            populateLogIn(Utility.Module.DIETMIS.ToString());
        }

        private void btnEPMSModule_Click(object sender, EventArgs e)
        {
            populateLogIn(Utility.Module.EPMS.ToString());
        }

        private void btnLaundryManagementModule_Click(object sender, EventArgs e)
        {
            populateLogIn(Utility.Module.HKMS.ToString());
        }

        private void btnFrontOffice_Click(object sender, EventArgs e)
        {

            bool blngCheck = ExeFile.Fire("MedicalPart");
               // OthersEXE.Call.Fire("MedicalPart");
            if (blngCheck == false)
            {
                MessageBox.Show("No Exe Found");
                return;
            }
            this.Dispose();
        }

        private void btnHCMModule_Click(object sender, EventArgs e)
        {
            bool blngCheck = ExeFile.Fire("HRM");
            //OthersEXE.Call.Fire("HRM");
            if (blngCheck == false)
            {
                MessageBox.Show("No Exe Found");
                return;
            }
        }

        private void btnSupplyChain_Click(object sender, EventArgs e)
        {
            bool blngCheck = ExeFile.Fire("INVMS");
                //OthersEXE.Call.Fire("INVMS");
            if (blngCheck == false)
            {
                MessageBox.Show("No Exe Found");
                return;
            }
        }

        private void btnPharmacyModuleNew_Click(object sender, EventArgs e)
        {
            bool blngCheck = ExeFile.Fire("PHRMS");
                 //OthersEXE.Call.Fire("PHRMS");
            if (blngCheck == false)
            {
                MessageBox.Show("No Exe Found");
                return;
            }
        }

        private void btnAdminisrationModuleNew_Click(object sender, EventArgs e)
        {
            bool blngCheck = ExeFile.Fire("ADMS");
                 //OthersEXE.Call.Fire("ADMS");
            if (blngCheck == false)
            {
                MessageBox.Show("No Exe Found");
                return;
            }
        }

        private void btnATMSModuleNew_Click(object sender, EventArgs e)
        {
            //bool blngCheck = OthersEXE.Call.Fire("ATMS");
            //if (blngCheck == false)
            //{
            //    MessageBox.Show("No Exe Found");
            //    return;
            //}
        //    MessageBox.Show("No Exe Found");
          //  return;
            bool blngCheck = ExeFile.Fire("ATMS");
            //OthersEXE.Call.Fire("ADMS");
            if (blngCheck == false)
            {
                MessageBox.Show("No Exe Found");
                return;
            }
        }

        private void btnSystemAdminModuleNew_Click(object sender, EventArgs e)
        {
           // populateLogIn(Utility.Module.ACMS.ToString());
            bool blngCheck = ExeFile.Fire("ACMS");
                //OthersEXE.Call.Fire("ACMS");
            if (blngCheck == false)
            {
                MessageBox.Show("No Exe Found");
                return;
            }
        }

        private void btnACCMSModule_MouseHover(object sender, EventArgs e)
        {
            btnACCMSModule.BackColor = Color.Red ;
        }

        private void btnACCMSModule_MouseLeave(object sender, EventArgs e)
        {
            btnACCMSModule.BackColor = Color.LemonChiffon;
        }

        private void btnHCMModule_MouseHover(object sender, EventArgs e)
        {
            btnHCMModule.BackColor = Color.Red;
        }
        private void btnSupplyChain_MouseHover(object sender, EventArgs e)
        {
            btnSupplyChain.BackColor = Color.Red;
        }
        private void btnSupplyChain_MouseLeave(object sender, EventArgs e)
        {
            btnSupplyChain.BackColor = Color.LemonChiffon;
        }
        private void btnPharmacyModuleNew_MouseHover(object sender, EventArgs e)
        {
            btnPharmacyModuleNew.BackColor = Color.Red;
        }
    
        private void btnAdminisrationModuleNew_MouseHover(object sender, EventArgs e)
        {
            btnAdminisrationModuleNew.BackColor = Color.Red;
        }

        private void btnAdminisrationModuleNew_MouseLeave(object sender, EventArgs e)
        {
            btnAdminisrationModuleNew.BackColor = Color.LemonChiffon;
        }
        private void btnATMSModuleNew_MouseHover(object sender, EventArgs e)
        {
            btnATMSModuleNew.BackColor = Color.Red;
        }
        private void btnATMSModuleNew_MouseLeave(object sender, EventArgs e)
        {
            btnATMSModuleNew.BackColor = Color.LemonChiffon;
        }
        private void btnFNBModuleNew_MouseHover(object sender, EventArgs e)
        {
            btnFNBModuleNew.BackColor = Color.Red;
        }

        private void btnFNBModuleNew_MouseLeave(object sender, EventArgs e)
        {
            btnFNBModuleNew.BackColor = Color.LemonChiffon;
        }
        private void btnSystemAdminModuleNew_MouseHover(object sender, EventArgs e)
        {
            btnSystemAdminModuleNew.BackColor = Color.Red;
        }
        private void btnSystemAdminModuleNew_MouseLeave(object sender, EventArgs e)
        {
            btnSystemAdminModuleNew.BackColor = Color.LemonChiffon;
        }
        private void btnMISReportsModule_MouseHover(object sender, EventArgs e)
        {
            btnMISReportsModule.BackColor = Color.Red;
        }
        private void btnMISReportsModule_MouseLeave(object sender, EventArgs e)
        {
            btnMISReportsModule.BackColor = Color.LemonChiffon;
        }

        private void btnFrontOffice_MouseHover(object sender, EventArgs e)
        {
            btnFrontOffice.BackColor = Color.Red;
        }

        private void btnFrontOffice_MouseLeave(object sender, EventArgs e)
        {
            btnFrontOffice.BackColor = Color.LemonChiffon;
        }

        private void btnClose_MouseHover(object sender, EventArgs e)
        {
            btnClose.BackColor = Color.Red;
        }
        private void btnClose_MouseLeave(object sender, EventArgs e)
        {
            btnClose.BackColor = Color.LemonChiffon;
        }

        private void btnFNBModuleNew_Click(object sender, EventArgs e)
        {
            bool blngCheck = ExeFile.Fire("FNBMS");
                //OthersEXE.Call.Fire("FNBMS");
            if (blngCheck == false)
            {
                MessageBox.Show("No Exe Found");
                return;
            }
        }

        private void btnPharmacyModuleNew_MouseLeave(object sender, EventArgs e)
        {
            btnPharmacyModuleNew.BackColor = Color.LemonChiffon;
        }

        private void btnHCMModule_MouseLeave(object sender, EventArgs e)
        {
            btnHCMModule.BackColor = Color.LemonChiffon;
        }

        private void btnGiftShop_Click(object sender, EventArgs e)
        {
            bool blngCheck = ExeFile.Fire("GIFT");
                //OthersEXE.Call.Fire("GIFT");
            if (blngCheck == false)
            {
                MessageBox.Show("No Exe Found");
                return;
            }
        }

        private void btnGiftShop_MouseHover(object sender, EventArgs e)
        {
            btnGiftShop.BackColor = Color.Red;
        }

        private void btnGiftShop_MouseLeave(object sender, EventArgs e)
        {
            btnGiftShop.BackColor = Color.LemonChiffon;
        }

        private void btnBillTracking_Click(object sender, EventArgs e)
        {
            populateLogIn(Utility.Module.PBS.ToString());
        }

        private void btnEmployeePortal_Click(object sender, EventArgs e)
        {
            bool blngCheck = ExeFile.Fire("EP");
                //OthersEXE.Call.Fire("EP");
            if (blngCheck == false)
            {
                MessageBox.Show("No Exe Found");
                return;
            }
        }

        private void btnEmployeePortal_MouseHover(object sender, EventArgs e)
        {
            btnEmployeePortal.BackColor = Color.Red;
        }

        private void btnBillTracking_MouseHover(object sender, EventArgs e)
        {
            btnBillTracking.BackColor = Color.Red;
        }

        private void btnEmployeePortal_MouseLeave(object sender, EventArgs e)
        {
            btnEmployeePortal.BackColor = Color.LemonChiffon;
        }

        private void btnBillTracking_MouseLeave(object sender, EventArgs e)
        {
            btnBillTracking.BackColor = Color.LemonChiffon;
        }

        private void btnBloodBank_Click(object sender, EventArgs e)
        {
            bool blngCheck = ExeFile.Fire("BB");
                //OthersEXE.Call.Fire("BB");
            if (blngCheck == false)
            {
                MessageBox.Show("No Exe Found");
                return;
            }
        }

        private void btnMrd_Click(object sender, EventArgs e)
        {
            bool blngCheck = ExeFile.Fire("MRD");
                //OthersEXE.Call.Fire("MRD");
            if (blngCheck == false)
            {
                MessageBox.Show("No Exe Found");
                return;
            }
        }

        private void btnBloodBank_MouseHover(object sender, EventArgs e)
        {
            btnBloodBank.BackColor = Color.Red;
        }

        private void btnBloodBank_MouseLeave(object sender, EventArgs e)
        {
            btnBloodBank.BackColor = Color.LemonChiffon;
        }

        private void btnMrd_MouseHover(object sender, EventArgs e)
        {
            btnMrd.BackColor = Color.Red;
        }

        private void btnMrd_MouseLeave(object sender, EventArgs e)
        {
            btnMrd.BackColor = Color.LemonChiffon;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (piBox1.Visible == true && i == 0)
            {
                pictureBox2.Visible = true;
                i += 1;
            }

            else if (pictureBox2.Visible == true && i == 1)
            {
                pictureBox3.Visible = true;
                i += 1;
            }
            else if (pictureBox3.Visible == true && i == 2)
            {
                pictureBox4.Visible = true;
                i += 1;
            }
            else if (pictureBox4.Visible == true && i == 3)
            {
                pictureBox5.Visible = true;
                i += 1;
            }
            else if (pictureBox5.Visible == true)
            {
                i = 0;
                piBox1.Visible = true;
                pictureBox2.Visible = false;
                pictureBox3.Visible = false;
                pictureBox4.Visible = false;
                pictureBox5.Visible = false;
            }

        }

        private void btnEms_Click(object sender, EventArgs e)
        {
            bool blngCheck = ExeFile.Fire("EMS");
                //OthersEXE.Call.Fire("EMS");
            if (blngCheck == false)
            {
                MessageBox.Show("No Exe Found");
                return;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {

            populateLogIn(Utility.Module.INVMS.ToString());
        }

        private void btnUniform_MouseHover(object sender, EventArgs e)
        {
            btnUniform.BackColor = Color.Red;
        }

        private void btnUniform_MouseLeave(object sender, EventArgs e)
        {
            btnUniform.BackColor = Color.LemonChiffon;
        }

        private void btnOptics_Click(object sender, EventArgs e)
        {
            bool blngCheck = ExeFile.Fire("OPTICS");
                //OthersEXE.Call.Fire("OPTICS");
            if (blngCheck == false)
            {
                MessageBox.Show("No Exe Found");
                return;
            }
        }

        private void btnOptics_MouseHover(object sender, EventArgs e)
        {
            btnOptics.BackColor = Color.Red;
        }

        private void btnOptics_MouseLeave(object sender, EventArgs e)
        {
            btnOptics.BackColor = Color.LemonChiffon;
        }

        private void btnVaccinationModule_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            //populateLogIn(Utility.Module.VACCINMS.ToString());
            bool blngCheck = ExeFile.Fire("VACCINMS");
            //OthersEXE.Call.Fire("PHRMS");
            if (blngCheck == false)
            {
                MessageBox.Show("No Exe Found");
                return;
            }
        }

       
       


      



       

    }
}
