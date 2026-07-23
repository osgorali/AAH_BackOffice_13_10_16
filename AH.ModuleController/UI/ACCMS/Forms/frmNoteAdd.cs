using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using AH.ModuleController.UI.ACCMS.Reports.Viewer;
using AH.DUtility;
using System.Collections;
using System.Data.OleDb;
using System.IO;
using System.Reflection;
using System.Xml;
using System.Net;
using AH.ModuleController.UI.ACCMS.MyClass;
using AH.ModuleController.AccountsMSSR;

namespace AH.ModuleController.UI.ACCMS.Forms
{
    public partial class frmNoteAdd : Form
    {

        AccountsMSSR.ACCMSWSClient accmsc = new AccountsMSSR.ACCMSWSClient();
        public frmNoteAdd()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {

            string chequeNo = txtCq.Text.ToString();
            string Note = txtNote.Text.ToString();

            EntryParameter ep = new EntryParameter();
            ep.EntryBy = Utility.UserId;
            ep.CompanyID = Utility.CompanyID;
            ep.LocationID = Utility.LocationID;
            ep.MachineID = Utility.MachineID;

            if(chequeNo!="")
            {
                short i = accmsc.SaveChequeNote(chequeNo, Note,  ep.EntryBy, ep.CompanyID, ep.LocationID, ep.MachineID);
                if (i == 0)
                {
                    MessageBox.Show(Utility.InsertMsg, Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else if (i > 0)
                {
                    MessageBox.Show(Utility.InsertMsg, Utility.MessageSuccessCaption, MessageBoxButtons.OK, MessageBoxIcon.Information);


                    txtCq.Text = "";
                    txtNote.Text = "";

                    this.Dispose();
                    this.Hide();


                }

            }



       

        }

        public string AddOwnedForm(string cp_ChequeNo)
        {
            txtCq.Text= cp_ChequeNo;
            return cp_ChequeNo;
        }
    }
}
