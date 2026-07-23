using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AH.ModuleController.UI.INVMS.Reports.ReportUI;
using CrystalDecisions.CrystalReports.Engine;
using AH.ModuleController.INVMSSR;
using AH.DUtility;



namespace AH.ModuleController.UI.InvMS.Reports.Viewer
{
    public partial class frmReportViewer : Form
    {
        private Boolean isPrintDirect = false;
        private String reportTitle = "";
        private String secondParameter = "";
        public ViewerSelector selector;
        public String ReportTitle { set { reportTitle = value; } get { return reportTitle; } }
        public String ReportSecondParameter { set { secondParameter = value; } get { return secondParameter; } }
        public DateTime StartDate { set; get; }
        public DateTime EndDate { set; get; }
        public string PatientNo { set; get; }
        public string ItemList { set; get; }
        public string ParamDateFrom { set; get; }
        public string ParamDateTo { set; get; }
        public string Group { set; get; }
        public string Store { set; get; }
        public string issueid { set; get; }
        public string POID { set; get; }
        public string MrrID { set; get; }
        public string ProductID { set; get; }
        public string StoreType { set; get; }
        public string PRID { set; get; }
        public string DRID { set; get; }
        public string TRID { set; get; }
        public string TRRID { set; get; }
        public string RETID;
        

        INVMSSR.INVMSWSClient clnt = new INVMSSR.INVMSWSClient();

        public frmReportViewer()
        {
            InitializeComponent();
        }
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
            //((TextObject)rpt.ReportDefinition.ReportObjects["txtCompanyName1"]).Text = Utility.GetCompanyName;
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
            
            //TextObject txtItmsg = (TextObject)rpt.Section5.ReportObjects["txtITDvnMsg"];
            //txtItmsg.Text = Utility.GetITDvnMsg;
        }

        private void ShowReport(CrystalDecisions.CrystalReports.Engine.ReportDocument rpt, Boolean isDirectPrint)
        {
            if (isDirectPrint == true)
            {
                //PrintDocument pd = new PrintDocument();
                //pd.PrinterSettings.PrinterName=

                //rpt.PrintOptions.PrinterName = "";

                rpt.PrintOptions.PaperSize = CrystalDecisions.Shared.PaperSize.PaperA4;
                //rpt.PrintOptions.PaperSource = CrystalDecisions.Shared.PaperSource.Cassette;
                rpt.PrintToPrinter(1, false, 0, 0);
                //rpt.PrintToPrinter(1, false, 0, 0);

            }
            else
            {

                this.Show();
            }

        }

        public void ViewReport()
        {
            this.crystalReportViewer1.Cursor = Cursors.WaitCursor;
            ReportDocument rpt1;
            switch (selector)
            {


                case ViewerSelector.StockDetails:
                    rptItemStockDetails ostock = new rptItemStockDetails();
                    rpt1 = (ReportDocument)ostock;
                    InitialiseLabels(rpt1);
                    rpt1.SetDataSource(clnt.GetStockDetailsStoreWise(StoreType));
                    crystalReportViewer1.ReportSource = rpt1;
                    ShowReport(rpt1, this.isPrintDirect);
                    break;
                case ViewerSelector.InventoryStockAll:
                    rptInventoryStock oinvstk = new rptInventoryStock();
                    rpt1 = (ReportDocument)oinvstk;
                    InitialiseLabels(rpt1);
                    rpt1.SetDataSource(clnt.GetInventoryStockAll());
                    crystalReportViewer1.ReportSource = rpt1;
                    ShowReport(rpt1, this.isPrintDirect);
                    break;

                case ViewerSelector.SubstoreQty:
                    rptSubstoreStock osubstore = new rptSubstoreStock();
                    rpt1 = (ReportDocument)osubstore;
                    InitialiseLabels(rpt1);
                    rpt1.SetDataSource(clnt.GetStockDetSubStoreWise(Store));
                    crystalReportViewer1.ReportSource = rpt1;
                    ShowReport(rpt1, this.isPrintDirect);
                    break;
                case ViewerSelector.ProductLedger:
                    rptProductLedger oprod = new rptProductLedger();
                    rpt1 = (ReportDocument)oprod;
                    InitialiseLabels(rpt1);
                    rpt1.SetDataSource(clnt.GetProductLedger(StoreType, ProductID, ParamDateFrom, ParamDateTo));
                    crystalReportViewer1.ReportSource = rpt1;
                    ShowReport(rpt1, this.isPrintDirect);
                    break;

                case ViewerSelector.StoreLedgerReport:
                    rptStoreLedgerDetails ostoreLedger = new rptStoreLedgerDetails();
                    rpt1 = (ReportDocument)ostoreLedger;
                    InitialiseLabels(rpt1);
                    rpt1.SetDataSource(clnt.StoreLedgerReport(StoreType, ParamDateFrom, ParamDateTo));
                    crystalReportViewer1.ReportSource = rpt1;
                    ShowReport(rpt1, this.isPrintDirect);
                    break;
                case ViewerSelector.StoreLedgerSumReport:
                    rptStoreLedgerSummaryAll ostrLedsum = new rptStoreLedgerSummaryAll();
                    rpt1 = (ReportDocument)ostrLedsum;
                    InitialiseLabels(rpt1);
                    rpt1.SetDataSource(clnt.ConsumptionSumReport(StoreType, ParamDateFrom, ParamDateTo));
                    crystalReportViewer1.ReportSource = rpt1;
                    ShowReport(rpt1, this.isPrintDirect);
                    break;

                case ViewerSelector.StoreSumLedgerByItem:
                    rptStoreLedgerSummary ostrItmLed = new rptStoreLedgerSummary();
                    rpt1 = (ReportDocument)ostrItmLed;
                    InitialiseLabels(rpt1);
                    rpt1.SetDataSource(clnt.ConsumpSumByItemReport(StoreType, ProductID, ParamDateFrom, ParamDateTo));
                    crystalReportViewer1.ReportSource = rpt1;
                    ShowReport(rpt1, this.isPrintDirect);
                    break;

                case ViewerSelector.SubStoreDeptConsForAll:
                    rptSubstoreDeptConsAll osubconsall = new rptSubstoreDeptConsAll();
                    rpt1 = (ReportDocument)osubconsall;
                    InitialiseLabels(rpt1);
                    rpt1.SetDataSource(clnt.GetSubStoreConsForAll(Store, ParamDateFrom, ParamDateTo));
                    crystalReportViewer1.ReportSource = rpt1;
                    ShowReport(rpt1, this.isPrintDirect);
                    break;
                case ViewerSelector.StoreLedgerByGroup:
                    try
                    {
                        if (Group != "")
                        {
                            rptStoreLedgerSummary ostrLedsumgrp = new rptStoreLedgerSummary();
                            rpt1 = (ReportDocument)ostrLedsumgrp;
                            InitialiseLabels(rpt1);
                            rpt1.SetDataSource(clnt.ConsumpSumReportByGroup(Group, ParamDateFrom, ParamDateTo));
                            crystalReportViewer1.ReportSource = rpt1;
                            ShowReport(rpt1, this.isPrintDirect);
                        }
                    }
                    catch
                    {

                    }
                    break;
                case ViewerSelector.SubstoreSummary:
                    rptSubStoreSummary osubstoresum = new rptSubStoreSummary();
                    rpt1 = (ReportDocument)osubstoresum;
                    InitialiseLabels(rpt1);
                    rpt1.SetDataSource(clnt.SubstoreSumReport(StoreType, ParamDateFrom, ParamDateTo));
                    crystalReportViewer1.ReportSource = rpt1;
                    ShowReport(rpt1, this.isPrintDirect);
                    break;
                case ViewerSelector.PRPOTrack:
                    rptPRPOTrackreport oprpotrack = new rptPRPOTrackreport();
                    rpt1 = (ReportDocument)oprpotrack;
                    InitialiseLabels(rpt1);
                    rpt1.SetDataSource(clnt.ReqTrackReport(Group, ParamDateFrom, ParamDateTo));
                    crystalReportViewer1.ReportSource = rpt1;
                    ShowReport(rpt1, this.isPrintDirect);
                    break;


                case ViewerSelector.POReportDateWise:
                    rptPOReportDateWise oporpt = new rptPOReportDateWise();
                    rpt1 = (ReportDocument)oporpt;
                    InitialiseLabels(rpt1);
                    rpt1.SetDataSource(clnt.GetPOReportDateWise(ParamDateFrom, ParamDateTo));
                    crystalReportViewer1.ReportSource = rpt1;
                    ShowReport(rpt1, this.isPrintDirect);
                    break;






                case ViewerSelector.MonthlySalesReport:
                    rptMonthlySaleDatewise omonrpt = new rptMonthlySaleDatewise();
                    rpt1 = (ReportDocument)omonrpt;
                    InitialiseLabels(rpt1);
                    rpt1.SetDataSource(clnt.GetMonthlySalesReport(Store, ParamDateFrom, ParamDateTo));
                    crystalReportViewer1.ReportSource = rpt1;
                    ShowReport(rpt1, this.isPrintDirect);
                    break;

                case ViewerSelector.POReport:
                    rptPOReport oporeport = new rptPOReport();
                    try
                    {
                        if (POID != "")
                        {
                            rpt1 = (ReportDocument)oporeport;
                            InitialiseLabels(rpt1);
                            rpt1.SetDataSource(clnt.GetPOReport(POID));
                            rpt1.Subreports[0].SetDataSource(clnt.GetPOTermsConditions(POID));
                            crystalReportViewer1.ReportSource = rpt1;
                            ShowReport(rpt1, this.isPrintDirect);
                        }
                    }
                    catch
                    {

                    }
                    break;
                case ViewerSelector.MrrReport:
                    rptMrrReport omrreport = new rptMrrReport();
                    rpt1 = (ReportDocument)omrreport;
                    InitialiseLabels(rpt1);
                    rpt1.SetDataSource(clnt.GetMrrReport(MrrID));
                    crystalReportViewer1.ReportSource = rpt1;
                    ShowReport(rpt1, this.isPrintDirect);
                    break;
                case ViewerSelector.PurchaseRet:
                    rptPurchaseRet opurret = new rptPurchaseRet();
                    rpt1 = (ReportDocument)opurret;
                    InitialiseLabels(rpt1);
                    rpt1.SetDataSource(clnt.GetPurchaseRetReport(RETID));
                    crystalReportViewer1.ReportSource = rpt1;
                    ShowReport(rpt1, this.isPrintDirect);
                    break;

                case ViewerSelector.PrReport:
                    rptPRReport oprreport = new rptPRReport();
                    rpt1 = (ReportDocument)oprreport;
                    InitialiseLabels(rpt1);
                    rpt1.SetDataSource(clnt.GetPRreport(PRID));
                    crystalReportViewer1.ReportSource = rpt1;
                    ShowReport(rpt1, this.isPrintDirect);
                    break;

                case ViewerSelector.TRReport:
                    rptTRReport otrreport = new rptTRReport();
                    rpt1 = (ReportDocument)otrreport;
                    InitialiseLabels(rpt1);
                    rpt1.SetDataSource(clnt.GetTRreport(TRID));
                    crystalReportViewer1.ReportSource = rpt1;
                    ShowReport(rpt1, this.isPrintDirect);
                    break;




          
                case ViewerSelector.POTermsConditions:
                    rptPOTermsCondition oterm = new rptPOTermsCondition();
                    rpt1 = (ReportDocument)oterm;
                    InitialiseLabels(rpt1);
                    rpt1.SetDataSource(clnt.GetPOTermsConditions(POID));
                    crystalReportViewer1.ReportSource = rpt1;
                    ShowReport(rpt1, this.isPrintDirect);
                    break;

                case ViewerSelector.StockReportGroupwise:
                    rptStockReportGroupwise ostockreport = new rptStockReportGroupwise();
                    rpt1 = (ReportDocument)ostockreport;
                    InitialiseLabels(rpt1);
                    rpt1.SetDataSource(clnt.GetStockReportGroupwise(StoreType, ParamDateFrom, ParamDateTo));
                    crystalReportViewer1.ReportSource = rpt1;
                    ShowReport(rpt1, this.isPrintDirect);
                    break;
                case ViewerSelector.MrrDetailsReport:
                    rptMrrDetailsReport omrrdet = new rptMrrDetailsReport();
                    rpt1 = (ReportDocument)omrrdet;
                    InitialiseLabels(rpt1);
                    rpt1.SetDataSource(clnt.GetMrrReportDateWise(StoreType, ParamDateFrom, ParamDateTo));
                    crystalReportViewer1.ReportSource = rpt1;
                    ShowReport(rpt1, this.isPrintDirect);
                    break;
                case ViewerSelector.GRNDetailGroupwise:
                    rptMrrDetRepGrpwise ogrndtgrp = new rptMrrDetRepGrpwise();
                    rpt1 = (ReportDocument)ogrndtgrp;
                    InitialiseLabels(rpt1);
                    rpt1.SetDataSource(clnt.GetMrrReportDateWise(StoreType, ParamDateFrom, ParamDateTo));
                    crystalReportViewer1.ReportSource = rpt1;
                    ShowReport(rpt1, this.isPrintDirect);
                    break;


                    this.crystalReportViewer1.Cursor = Cursors.Arrow;
            }
        }

        private void crystalReportViewer1_Load(object sender, EventArgs e)
        {

        }
         

    }
}
