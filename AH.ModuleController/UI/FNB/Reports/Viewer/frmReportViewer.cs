using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AH.ModuleController.UI.FNB.Reports.ReportsUI;
using AH.DUtility;
using CrystalDecisions.CrystalReports.Engine;
using AH.ModuleController.FNBSR;


namespace AH.ModuleController.UI.FNB.Reports.Viewer
{
    public partial class frmReportViewer : Form
    {
        FNBSR.FNBWSClient fnbs = new FNBSR.FNBWSClient();
        public ViewerSelector selector;
        private Boolean isPrintDirect = false;
        public string strFromDate { set; get; }
        public string strToDate { set; get; }
        public string Where,CallName,where1;
        public string strParam;

        private String reportTitle = "";
        public String ReportTitle { set { reportTitle = value; } get { return reportTitle; } }
        private String secondParameter = "";
        public  int intSelection;
        public String ReportSecondParameter { set { secondParameter = value; } get { return secondParameter; } }
        public frmReportViewer()
        {
            InitializeComponent();
        }
        private void InitialiseLabels(ReportDocument rpt)
        {

            ((TextObject)rpt.ReportDefinition.ReportObjects["txtCompanyName"]).Text = Utility.GetCompanyName;
            ((TextObject)rpt.ReportDefinition.ReportObjects["txtCompanyAddress"]).Text = Utility.GetCompanyAddress;
            ((TextObject)rpt.ReportDefinition.ReportObjects["txtCompanyEmail"]).Text = Utility.GetCompanyEmail;
            ((TextObject)rpt.ReportDefinition.ReportObjects["txtCompanyPhone"]).Text = Utility.GetCompanyPhone;
            ((TextObject)rpt.ReportDefinition.ReportObjects["txtIT"]).Text = Utility.GetITDvnMsg;
            ((TextObject)rpt.ReportDefinition.ReportObjects["txtCompanyWeb"]).Text = Utility.GetCompanyWeb;
            if (ReportTitle != "")
            {
                ((TextObject)rpt.ReportDefinition.ReportObjects["txtReportTitle"]).Text = this.ReportTitle;
            }
            if (ReportSecondParameter != "")
            {
                ((TextObject)rpt.ReportDefinition.ReportObjects["txtSecondParameter"]).Text = this.secondParameter;
            }
            else
            {
                rpt.ReportDefinition.ReportObjects["txtSecondParameter"].ObjectFormat.EnableSuppress = true;
            }

        }
        private void InitialiseParameterLabels(ReportDocument rpt, string strReportTitle)
        {
            rpt.SetParameterValue("txtCompanyName", Utility.GetCompanyName);
            rpt.SetParameterValue("txtCompanyAddress", Utility.GetCompanyAddress);
            rpt.SetParameterValue("txtCompanyEmail", Utility.GetCompanyEmail);
            rpt.SetParameterValue("txtCompanyPhone", Utility.GetCompanyPhone);
            rpt.SetParameterValue("txtCompanyWeb", Utility.GetCompanyWeb);
            rpt.SetParameterValue("txtReportTitle", strReportTitle);
        }
        private void ShowReport(CrystalDecisions.CrystalReports.Engine.ReportDocument rpt, Boolean isDirectPrint, string strReportTitle = "")
        {
            if (isDirectPrint == true)
            {
                rpt.PrintOptions.PaperSize = CrystalDecisions.Shared.PaperSize.PaperA4;
                rpt.PrintToPrinter(1, false, 0, 0);
            }
            //else
            //{
            //    InitialiseParameterLabels(rpt, strReportTitle);
            //    this.Show();
            //}

        }
        private void frmReportViewer_Load(object sender, EventArgs e)
        {
            ReportDocument rpt1;
            switch (selector)
            {
                case ViewerSelector.MealDetails:
                    List<MonthwiseMealRegisterRO> objmr = fnbs.GetMealRegisterDetails("Indiviual", Where, strFromDate, strToDate, 0).ToList();
                    if (objmr.Count > 0)
                    {
                        rptMealDetails oprreport = new rptMealDetails();
                        rpt1 = (ReportDocument)oprreport;
                        this.reportTitle = "Individual Meal Details";
                        this.ReportSecondParameter = strFromDate + " to " + strToDate;
                        InitialiseLabels(rpt1);
                        //rpt1.SetDataSource(clnt.GetPRreport(Where));
                        rpt1.SetDataSource(fnbs.GetMealRegisterDetails("Indiviual", Where, strFromDate, strToDate, 0).ToList());
                        crystalReportViewer1.ReportSource = rpt1;
                        ShowReport(rpt1, this.isPrintDirect);
                    }
                   
                    break;



            }
        }





    }
}
