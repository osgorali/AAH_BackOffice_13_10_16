using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using AH.ModuleController.UI.IPD.Reports.Viewer;
using AH.DUtility;
using AH.ModuleController.IPDSR;

namespace AH.ModuleController.UI.IPD.Reports.ParameterForms
{
    public partial class frmIPDReportManagerForOtherModule : AH.Shared.UI.frmSmartFormReportStandard
    {
        IPDSR.IPDWSClient ipdSc = new IPDSR.IPDWSClient();
       // string doctorId = "
        public frmIPDReportManagerForOtherModule()
        {
            InitializeComponent();
        }  

        private void frmIPDReportManager_Load(object sender, EventArgs e)
        {           
            txtUserId.Text = Utility.UserId;     
        }

        public void AllCollReport()
        {
            frmReportViewer ofrmReportViewer = new frmReportViewer();
            ofrmReportViewer.selector = ViewerSelector.AllCollDetails;
            ofrmReportViewer.UserID = txtUserId.Text;
            ofrmReportViewer.StartDate = Convert.ToDateTime(dtpFromDate.Value);
            ofrmReportViewer.EndDate = Convert.ToDateTime(dtpFromDate.Value);
            ofrmReportViewer.ReportSecondParameter = ofrmReportViewer.GetDateRange();
            ofrmReportViewer.ViewReport();
        }
      
      
        private void btnPrint_Click(object sender, EventArgs e)
        {
                    
           AllCollReport();
          
        }    

      
    }
}
