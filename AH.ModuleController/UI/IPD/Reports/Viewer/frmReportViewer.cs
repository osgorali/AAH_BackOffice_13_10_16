using System;
using System.Linq;
using System.Diagnostics;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using AH.DUtility;
using AH.ModuleController.IPDSR;

using AH.ModuleController.UI.IPD.Reports.ReportUI;

namespace AH.ModuleController.UI.IPD.Reports.Viewer
{
    public partial class frmReportViewer : Form
    {
        IPDSR.IPDWSClient ipdSc = new IPDSR.IPDWSClient();
        public frmReportViewer()
        {
            InitializeComponent();
        }
        #region Declaration

        private Boolean isPrintDirect = false;

        private String reportTitle = "";

        private String secondParameter = "";

        public ViewerSelector selector;
        public String ReportTitle { set { reportTitle = value; } get { return reportTitle; } }
        public String ReportSecondParameter { set { secondParameter = value; } get { return secondParameter; } }
        public DateTime StartDate { set; get; }
        public DateTime EndDate { set; get; }
        public string PatientNo { set; get; }
        public string MoneyReceiptNo { set; get; }
        public string TicketNo { set; get; }
        public string ReportFor { set; get; }
        public string GroupID { set; get; }
        public string DeptID { set; get; }
        public string MainID { set; get; }
        public string DetailsID { set; get; }
        public string TransactionNo { set; get; }
        public string UserID { set; get; }
        public string ReportParam { set; get; }
        public string Printed_By { set; get; }

        #endregion

        public frmReportViewer(Boolean isPrintDirect)
            : this()
        {
            this.isPrintDirect = isPrintDirect;
        }

        public string GetDateRange()
        {
            return StartDate.ToString("dd-MM-yyyy") + "    To    " + EndDate.ToString("dd-MM-yyyy");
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

        private void ShowReport(CrystalDecisions.CrystalReports.Engine.ReportDocument rpt, Boolean isDirectPrint)
        {
            if (isDirectPrint == true)
            {
                rpt.PrintOptions.PaperSize = CrystalDecisions.Shared.PaperSize.PaperA4;
             //   rpt.PrintOptions.PrinterName = "HP LaserJet Pro M402-M403 n-dn PCL 6 (Copy 1)";
                rpt.PrintToPrinter(1, false, 0, 0);   
          
            }
            else
            {
                this.Show();            
            }

        }
        private void OpenPdfFile()
        {
            try
            {

                Process.Start(@"C:\TFA.pdf");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Please install MicrosoftOffice/Pdf Reader to view files", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

        }

        public void ViewReport()
        {
            try
            {
                switch (selector)
                {


                    #region GetOthersMedicineReport
                    case ViewerSelector.OthersMedicineReport:
                        ReportDocument OThers;
                        rptIPDOthersMedicineSalesVoucher rrOthr = new rptIPDOthersMedicineSalesVoucher();
                        OThers = (ReportDocument)rrOthr;
                        InitialiseLabels(OThers);
                        OThers.SetDataSource(ipdSc.GetOthersMedicineReport(TransactionNo, Utility.UserName).ToList());
                        crystalReportViewer1.ReportSource = OThers;
                        ShowReport(OThers, this.isPrintDirect);
                        break;
                    #endregion

                  #region AllCollDetails
                    case ViewerSelector.AllCollDetails:
                        List<AccountsPayment> oAcc = ipdSc.GetAllCollectionReportDetails(StartDate, UserID).ToList();
                        if (oAcc.Count > 0)
                        {
                            ReportDocument objAllCollDet;
                            rptAllCollection rptAllColl = new rptAllCollection();
                            objAllCollDet = (ReportDocument)rptAllColl;
                            InitialiseLabels(objAllCollDet);
                            objAllCollDet.SetDataSource(ipdSc.GetAllCollectionReportDetails(StartDate, UserID).ToList());
                            crystalReportViewer1.ReportSource = objAllCollDet;
                            ShowReport(objAllCollDet, this.isPrintDirect);
                        }
                        else
                        {
                            MessageBox.Show("No record found");
                        }
                        break;
                    #endregion
					#region AddmissionCard
                    case ViewerSelector.AdmissionCard:
                        ReportDocument rAdmCard;
                        rptAdmissionCard rAdm = new rptAdmissionCard();
                        rAdmCard = (ReportDocument)rAdm;
                        /// InitialiseLabels(rAdmCard);
                        rAdmCard.SetDataSource(ipdSc.GetAdmissionCard(TransactionNo).ToList());
                        crystalReportViewer1.ReportSource = rAdmCard;
                        ShowReport(rAdmCard, this.isPrintDirect);
                        break;
                    #endregion
                }
               // this.crystalReportViewer1.RefreshReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }

    }
}
