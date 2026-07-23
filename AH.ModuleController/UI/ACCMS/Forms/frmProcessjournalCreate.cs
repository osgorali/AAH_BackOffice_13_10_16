using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AH.ModuleController.UI.ACCMS.Forms
{
    public partial class frmProcessjournalCreate : Form
    {
        AccountsMSSR.ACCMSWSClient accmSc = new AccountsMSSR.ACCMSWSClient();
        private readonly BackgroundWorker _bw = new BackgroundWorker();
       private static string s;
       
       public bool flag = false;
        public frmProcessjournalCreate()
        {
            InitializeComponent();
            pg.MarqueeAnimationSpeed = 30;
            pg.Style = ProgressBarStyle.Marquee;
            pg.Visible = false;

            _bw.DoWork += fun;
            _bw.RunWorkerCompleted += BwRunWorkerCompleted;

        }

        private void fun(object sender, DoWorkEventArgs e)
        {
            
            s = accmSc.Save_Rev_Journal(dpf.Value.ToString("dd/MM/yyyy"), DUtility.Utility.UserId, DUtility.Utility.CompanyID, DUtility.Utility.LocationID, DUtility.Utility.MachineID);
            // pg.Visible = false;
           
           
        }

        private void frmProcessjournalCreate_Load(object sender, EventArgs e)
        {
            dpf.Value = DateTime.Now;
            pg.Visible = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            button1.Enabled = false;
            if (cmb_type.Text.Trim() == "") { MessageBox.Show("Please Select Type!", "Warning!", MessageBoxButtons.OK, MessageBoxIcon.Warning); button1.Enabled = true; return; }
            pg.Visible = true;
            pg.Show();
            Cursor.Current = Cursors.WaitCursor;
            _bw.RunWorkerAsync();

      }

        private void BwRunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            // hide the progress bar when the long running process finishes
            pg.Hide();
            Cursor.Current = Cursors.Default;
            button1.Enabled = true;
            if (s.Trim() == "Success")
            {
                MessageBox.Show(s, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                flag = true;
            }
            else
            {
                MessageBox.Show(s, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }   
        }
     

    }
}
