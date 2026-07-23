using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AH.ModuleController.UI.ACCMS.Reports.ReportUI;
using AH.DUtility;
using CrystalDecisions.CrystalReports.Engine;
using AH.ModuleController.AccountsMSSR;


namespace AH.ModuleController.UI.ACCMS.Reports.Viewer
{
    public partial class frmReportViewer : Form
    {
        public string strRefNo { get; set; }
        public int intDetails { get; set; }
        public int intProftDaily { get; set; }
        public string strLeegrName { get; set; }
        public int intRptType { get; set; }
        public int intOldNew;
        public string strWhere2 { get; set; }

        ACCMSWSClient accClnt = new ACCMSWSClient();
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
        public string TransactionNo { set; get; }
        public int intVoucherType { set; get; }
        public string WhereCondition { set; get; }
        public string LedgerName { set; get; }
        public string strFromDate { set; get; }
        public string strToDate { set; get; }

        public string strPreFDate { set; get; }
        public string strPreTDate { set; get; }

        public string strBranchID { set; get; }
        public string strControls { set; get; }
        public int  Where1 { set; get; }
        public string Where2 { set; get; }



        #region ALIM ------Cheque print

        public string C_Amount { set; get; }
        public string C_CheqNo { set; get; }
        public string C_Bank_Name { set; get; }
        public string C_Payment_Type { set; get; }


        public string cp_LedgerNo { set; get; }
        public string cp_Party_Name { set; get; }
        public string cp_ChequeNo { set; get; }
        public DateTime cp_ChequeDate { set; get; }
        public int cp_Amount { set; get; }
        public DateTime cp_Entrydate { set; get; }
        public string cp_SignBy { set; get; }
        public string cp_AllotmentBy { set; get; }
        public string cp_Remarks { set; get; }
        public string cp_Payment_Type { set; get; }
        public string cp_trnsNo { set; get; }
        public string cp_Tns_Type { set; get; }
        public DateTime cp_trns_Date { set; get; }
        public DateTime cp_ValidTill { set; get; }

        
                 



        #endregion

        #endregion
        public frmReportViewer()
        {
            InitializeComponent();
        }

        public frmReportViewer(Boolean isPrintDirect)
            : this()
        {
            this.isPrintDirect = isPrintDirect;
        }


        #region "DateRange"
        public string GetDateRange()
        {
            return StartDate.ToString("dd-MM-yyyy") + "    To    " + EndDate.ToString("dd-MM-yyyy");
        }
        #endregion
        #region "Initialization"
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
        #endregion
        #region "ParameterLabels"
        private void InitialiseParameterLabels(ReportDocument rpt,string strReportTitle)
        {
            rpt.SetParameterValue("txtCompanyName", Utility.GetCompanyName);
            rpt.SetParameterValue("txtCompanyAddress", Utility.GetCompanyAddress);
            rpt.SetParameterValue("txtCompanyEmail", Utility.GetCompanyEmail);
            rpt.SetParameterValue("txtCompanyPhone", Utility.GetCompanyPhone);
            rpt.SetParameterValue("txtCompanyWeb", Utility.GetCompanyWeb);
            rpt.SetParameterValue("txtReportTitle", strReportTitle);
        }
        #endregion
        #region "ShowReport"
        private void ShowReport(CrystalDecisions.CrystalReports.Engine.ReportDocument rpt, Boolean isDirectPrint,string strReportTitle="")
        {
            if (isDirectPrint == true)
            {
                rpt.PrintOptions.PaperSize = CrystalDecisions.Shared.PaperSize.PaperA4;
                rpt.PrintToPrinter(1, false, 0, 0);
            }
            else
            {
                //InitialiseParameterLabels(rpt, strReportTitle);
                this.Show();
            }

        }
        #endregion
        #region "Viewreport"
        public void ViewReport()
        {
            switch (selector)
            {
                #region ACCMSCollDetails
                case ViewerSelector.CollectionDetails:
                    ReportDocument rpt2;
                    rptCollectionDetails rDC = new rptCollectionDetails();
                    rpt2 = (ReportDocument)rDC;
                    InitialiseLabels(rpt2);
                    rpt2.SetDataSource(accClnt.GetCollectionDetails(WhereCondition));
                    crystalReportViewer1.ReportSource = rpt2;
                    ShowReport(rpt2, this.isPrintDirect);
                    break;
                #endregion
                #region ACCMSCollSummary
                case ViewerSelector.CollectionSummary:
                    ReportDocument rptd;
                    rptCollectionSummary rCr = new rptCollectionSummary();
                    rpt2 = (ReportDocument)rCr;
                    InitialiseLabels(rpt2);
                    rpt2.SetDataSource(accClnt.GetsSummary(WhereCondition));
                    crystalReportViewer1.ReportSource = rpt2;
                    ShowReport(rpt2, this.isPrintDirect);
                    break;
                #endregion

            }
            this.crystalReportViewer1.RefreshReport();
        }
        #endregion
        #region "Load"
        private void frmReportViewer_Load(object sender, EventArgs e)
        {
            ReportDocument rpt1;
            double dbltotal = 0;
            double dblDr=0;
            double dblCr=0;
            string strVoucherName="";

            double dblIncome = 0, dblPreIncome = 0;
            double dblexpenses = 0, dblPreExpenses=0;
            double dblprofit = 0,dblPreProfit=0;
            try
            {
                switch (selector)
                {



                    case ViewerSelector.LedgerSingle:
                        rptLedgerIndividual rpt = new rptLedgerIndividual();
                        rpt1 = (ReportDocument)rpt;
                        InitialiseLabels(rpt1);
                        //InitialiseParameterLabels(rpt1);
                        this.reportTitle = "Individual Ledger Report";
                        rpt1.SetDataSource(accClnt.GetLedgerReports(strRefNo));
                        crystalReportViewer1.ReportSource = rpt1;
                        ShowReport(rpt1, this.isPrintDirect, "Individual Ledger Report");
                        break;
                    case ViewerSelector.TrailBalance:
                        if (Where1 == 1)
                        {
                            List<TrailBalanceRO> objTrail = accClnt.GetTraiBalanceReports(strFromDate, strToDate, WhereCondition,"S").ToList();
                            foreach (TrailBalanceRO trailBal in objTrail)
                            {
                                dbltotal = trailBal.dblOpening;
                                //+ trailBal.dblDebitAmount + trailBal.dblCreditAmount;
                                if (dbltotal < 0)
                                {
                                    dblDr = dblDr + dbltotal;
                                }
                                if (dbltotal > 0)
                                {
                                    dblCr = dblCr + dbltotal;
                                }
                            }
                            if (dblDr < dblCr)
                            {
                                dblDr = Math.Abs(dblDr) - dblCr;
                            }
                            else
                            {
                                dblDr = dblDr + dblCr;
                            }
                            if (objTrail.Count > 1)
                            {

                                if (intRptType == 1)
                                {
                                    rptAccTrailBalance rptTrail = new rptAccTrailBalance();
                                    rpt1 = (ReportDocument)rptTrail;
                                }
                                else
                                {
                                    rptAccTrailBalanceLanscape rptTrail = new rptAccTrailBalanceLanscape();
                                    rpt1 = (ReportDocument)rptTrail;
                                }
                               

                                this.reportTitle = "Trial Balance";
                                this.secondParameter = strFromDate + " to " + strToDate;
                                InitialiseLabels(rpt1);
                                //InitialiseParameterLabels(rpt1);
                                rpt1.SetDataSource(accClnt.DisplayTrailBalance("ZDiff in Opening Balances", dblDr));
                                crystalReportViewer1.ReportSource = rpt1;
                                ShowReport(rpt1, this.isPrintDirect, "Trial Balance - " + strFromDate + " to " + strToDate);
                            }
                            break;
                        }
                        else
                        {
                            List<TrailBalanceRO> objTrail = accClnt.GetTraiBalanceReportsLedger(strFromDate, strToDate, WhereCondition).ToList();
                            foreach (TrailBalanceRO trailBal in objTrail)
                            {
                                dbltotal = trailBal.dblOpening;
                                //+ trailBal.dblDebitAmount + trailBal.dblCreditAmount;
                                if (dbltotal < 0)
                                {
                                    dblDr = dblDr + dbltotal;
                                }
                                if (dbltotal > 0)
                                {
                                    dblCr = dblCr + dbltotal;
                                }
                            }
                            if (dblDr < dblCr)
                            {
                                dblDr = Math.Abs(dblDr) - dblCr;
                            }
                            else
                            {
                                dblDr = dblDr + dblCr;
                            }
                            if (objTrail.Count > 1)
                            {
                                rptAccTrailBalanceLedger rptTrail = new rptAccTrailBalanceLedger();
                                rpt1 = (ReportDocument)rptTrail;
                                this.reportTitle = "Trial Balance";
                                this.secondParameter = strFromDate + " to " + strToDate;
                                InitialiseLabels(rpt1);
                                //InitialiseParameterLabels(rpt1);
                                rpt1.SetDataSource(accClnt.DisplayTrailBalance("ZDiff in Opening Balances", dblDr));
                                crystalReportViewer1.ReportSource = rpt1;
                                ShowReport(rpt1, this.isPrintDirect, "Trial Balance - " + strFromDate + " to " + strToDate);
                            }
                            break;
                        }
                    case ViewerSelector.TrailBalanceLedger :
                       if (Where1 == 1)
                        {
                            List<TrailBalanceRO> objTrail = accClnt.GetTraiBalanceReports(strFromDate, strToDate, WhereCondition,"D").ToList();
                            foreach (TrailBalanceRO trailBal in objTrail)
                            {
                                dbltotal = trailBal.dblOpening;
                                //+ trailBal.dblDebitAmount + trailBal.dblCreditAmount;
                                if (dbltotal < 0)
                                {
                                    dblDr = dblDr + dbltotal;
                                }
                                if (dbltotal > 0)
                                {
                                    dblCr = dblCr + dbltotal;
                                }
                            }
                            if (dblDr < dblCr)
                            {
                                dblDr = Math.Abs(dblDr) - dblCr;
                            }
                            else
                            {
                                dblDr = dblDr + dblCr;
                            }
                            if (objTrail.Count > 1)
                            {

                                if (intRptType == 1)
                                {
                                    rptAccTrailBalance rptTrail = new rptAccTrailBalance();
                                    rpt1 = (ReportDocument)rptTrail;
                                }
                                else
                                {
                                    rptAccTrailBalanceLanscape rptTrail = new rptAccTrailBalanceLanscape();
                                    rpt1 = (ReportDocument)rptTrail;
                                }
                               

                                this.reportTitle = "Trial Balance";
                                this.secondParameter = strFromDate + " to " + strToDate;
                                InitialiseLabels(rpt1);
                                //InitialiseParameterLabels(rpt1);
                                rpt1.SetDataSource(accClnt.DisplayTrailBalance("ZDiff in Opening Balances", dblDr));
                                crystalReportViewer1.ReportSource = rpt1;
                                ShowReport(rpt1, this.isPrintDirect, "Trial Balance - " + strFromDate + " to " + strToDate);
                            }
                            break;
                        }
                        else
                        {
                            List<TrailBalanceRO> objTrail = accClnt.GetTraiBalanceReportsLedger(strFromDate, strToDate, WhereCondition).ToList();
                            foreach (TrailBalanceRO trailBal in objTrail)
                            {
                                dbltotal = trailBal.dblOpening;
                                //+ trailBal.dblDebitAmount + trailBal.dblCreditAmount;
                                if (dbltotal < 0)
                                {
                                    dblDr = dblDr + dbltotal;
                                }
                                if (dbltotal > 0)
                                {
                                    dblCr = dblCr + dbltotal;
                                }
                            }
                            if (dblDr < dblCr)
                            {
                                dblDr = Math.Abs(dblDr) - dblCr;
                            }
                            else
                            {
                                dblDr = dblDr + dblCr;
                            }
                            if (objTrail.Count > 1)
                            {
                                rptAccTrailBalanceLedger rptTrail = new rptAccTrailBalanceLedger();
                                rpt1 = (ReportDocument)rptTrail;
                                this.reportTitle = "Trial Balance";
                                this.secondParameter = strFromDate + " to " + strToDate;
                                InitialiseLabels(rpt1);
                                //InitialiseParameterLabels(rpt1);
                                rpt1.SetDataSource(accClnt.DisplayTrailBalance("ZDiff in Opening Balances", dblDr));
                                crystalReportViewer1.ReportSource = rpt1;
                                ShowReport(rpt1, this.isPrintDirect, "Trial Balance - " + strFromDate + " to " + strToDate);
                            }
                            break;
                        }

                    case ViewerSelector.VoucherReport:

                        List<VoucherRO> objv = accClnt.GetIndividualVoucherReports(strFromDate, strToDate, strBranchID, intVoucherType, strControls, WhereCondition, Where2).ToList();
                        if (objv.Count > 0)
                        {
                            rptIndividualVoucher rptVoucher = new rptIndividualVoucher();
                            rpt1 = (ReportDocument)rptVoucher;
                            if (intVoucherType == (int)Utility.VoucherType.vtPayment)
                            {
                                strVoucherName = "Payment Voucher";
                            }
                            else if (intVoucherType == (int)Utility.VoucherType.vtReceipt)
                            {
                                strVoucherName = "Receipt Voucher";
                            }
                            else if (intVoucherType == (int)Utility.VoucherType.vtJournal)
                            {
                                strVoucherName = "Journal Voucher";
                            }
                            else if (intVoucherType == (int)Utility.VoucherType.vtContra)
                            {
                                strVoucherName = "Contra Voucher";
                            }

                            this.reportTitle = strVoucherName.ToString();
                            this.secondParameter = "";
                            InitialiseLabels(rpt1);

                            rpt1.SetDataSource(accClnt.GetIndividualVoucherReports(strFromDate, strToDate, strBranchID, intVoucherType, strControls, WhereCondition, Where2).ToList());
                            crystalReportViewer1.ReportSource = rpt1;

                            ShowReport(rpt1, this.isPrintDirect, strVoucherName.ToString());
                        }
                        break;

                    case ViewerSelector.departmentwisRevenue:

                        List<CollectionRO> obcoll = accClnt.GetRevenueHeadDept(strFromDate, strToDate).ToList();
                        if (obcoll.Count > 0)
                        {
                            rptDepartmentwiseRevenue rptVoucher = new rptDepartmentwiseRevenue();
                            rpt1 = (ReportDocument)rptVoucher;
                          
                            this.reportTitle = strVoucherName.ToString();
                            this.secondParameter = "";
                            InitialiseLabels(rpt1);

                            rpt1.SetDataSource(accClnt.GetRevenueHeadDept(strFromDate, strToDate).ToList());
                            crystalReportViewer1.ReportSource = rpt1;

                            ShowReport(rpt1, this.isPrintDirect, strVoucherName.ToString());
                        }
                        break;

                    case ViewerSelector.RVPVSumm:
                        if (intDetails == 0)
                        {
                            List<ReceiptPaymentRO> obRvPv = accClnt.GetReciptPaymentNew("Summ", strFromDate, strToDate).ToList();
                            if (obRvPv.Count > 0)
                            {
                                rptReceiptPaymentNew rptVoucher = new rptReceiptPaymentNew();
                                rpt1 = (ReportDocument)rptVoucher;

                                this.reportTitle = "Receipt Payment Summary";
                                this.secondParameter = "Date from " + strFromDate + " to " + strToDate;
                                InitialiseLabels(rpt1);

                                rpt1.SetDataSource(accClnt.GetReciptPaymentNew("Summ", strFromDate, strToDate).ToList());
                                crystalReportViewer1.ReportSource = rpt1;

                                ShowReport(rpt1, this.isPrintDirect, strVoucherName.ToString());
                            }
                        }
                        else
                        {
                            List<ReceiptPaymentRO> obRvPv = accClnt.GetReciptPaymentNew("Det", strFromDate, strToDate).ToList();
                            if (obRvPv.Count > 0)
                            {
                                rptReceiptPaymentNew rptVoucher = new rptReceiptPaymentNew();
                                rpt1 = (ReportDocument)rptVoucher;

                                this.reportTitle = "Receipt Payment Details";
                                this.secondParameter = "Date from " + strFromDate + " to " + strToDate;
                                InitialiseLabels(rpt1);

                                rpt1.SetDataSource(accClnt.GetReciptPaymentNew("Det", strFromDate, strToDate).ToList());
                                crystalReportViewer1.ReportSource = rpt1;

                                ShowReport(rpt1, this.isPrintDirect, strVoucherName.ToString());
                            }
                        }
                        break;
                    case ViewerSelector.opddiagnosticservice :
                        List<CollectionRO> objcol = accClnt.GetOPDIPDDiagnosticService(strFromDate, strToDate).ToList();
                        if (objcol.Count > 0)
                        {
                            rptIPDOPDDmsService rptIpdopdService = new rptIPDOPDDmsService();
                            rpt1 = (ReportDocument)rptIpdopdService;
                            this.reportTitle = "Opd Diagnostic Service from " + strFromDate + "to" + strToDate ;
                            this.secondParameter = "";
                            InitialiseLabels(rpt1);
                            rpt1.SetDataSource(accClnt.GetOPDIPDDiagnosticService(strFromDate, strToDate).ToList());
                            crystalReportViewer1.ReportSource = rpt1;
                            ShowReport(rpt1, this.isPrintDirect, strVoucherName.ToString());
                        }
                        break;

                    case ViewerSelector.Pvoucher:

                        List<VoucherRO> obpv = accClnt.GetIndividualVoucherReports(strFromDate, strToDate, strBranchID, intVoucherType, strControls, WhereCondition, Where2).ToList();
                        if (obpv.Count > 0)
                        {
                            if (intVoucherType == (int)Utility.VoucherType.vtJournal)
                            {
                                rptIndividualVoucherPreviewJV rptVoucher = new rptIndividualVoucherPreviewJV();
                                rpt1 = (ReportDocument)rptVoucher;
                            }
                            else if   (intVoucherType == (int)Utility.VoucherType.vtPayment)
                            {
                                rptIndividualVoucherPreviewPV rptVoucher = new rptIndividualVoucherPreviewPV();
                                rpt1 = (ReportDocument)rptVoucher;
                            }
                            else
                            {
                                rptIndividualVoucherPreview rptVoucher = new rptIndividualVoucherPreview();
                                rpt1 = (ReportDocument)rptVoucher;
                            }

                            if (intVoucherType == (int)Utility.VoucherType.vtPayment)
                            {
                                strVoucherName = "Payment Voucher";
                            }
                            else if (intVoucherType == (int)Utility.VoucherType.vtReceipt)
                            {
                                strVoucherName = "Receipt Voucher";
                            }
                            else if (intVoucherType == (int)Utility.VoucherType.vtJournal)
                            {
                                strVoucherName = "Journal Voucher";
                            }
                            else if (intVoucherType == (int)Utility.VoucherType.vtContra )
                            {
                                strVoucherName = "Contra Voucher";
                            }
                            this.reportTitle = strVoucherName.ToString();
                            this.secondParameter = Where2 == "" ? "" : ("Status: " + (Where2 == "N" ? "Not Posted" : "Posted").ToString());
                            InitialiseLabels(rpt1);

                            rpt1.SetDataSource(obpv);
                            crystalReportViewer1.ReportSource = rpt1;

                            ShowReport(rpt1, this.isPrintDirect, strVoucherName.ToString());
                        }
                        break;


                    case ViewerSelector.LedgerReport:
                        if (intOldNew == 1)
                        {
                            List<LedgerRO> obgDetails1 = accClnt.GetLedgerDetailsReport(WhereCondition, strBranchID, strFromDate, strToDate, "Ledger",1).ToList();
                            if (obgDetails1.Count > 0)
                            {
                                rptLedgerDetials rptLedger = new rptLedgerDetials();
                                rpt1 = (ReportDocument)rptLedger;
                                //this.reportTitle = LedgerName;
                                this.reportTitle = "Ledger Report-" + strLeegrName;
                                this.secondParameter = strFromDate + " to " + strToDate;
                                InitialiseLabels(rpt1);
                                //InitialiseParameterLabels(rpt1);
                                rpt1.SetDataSource(accClnt.GetLedgerDetailsReport(WhereCondition, strBranchID, strFromDate, strToDate, "Ledger",1));
                                crystalReportViewer1.ReportSource = rpt1;
                                ShowReport(rpt1, this.isPrintDirect, LedgerName + strFromDate + " to " + strToDate);
                            }
                        }
                        else
                        {

                            if (DUtility.Utility.UserId.ToString() == "0999")
                            {
                                //Towhid_Ladger

                                List<GRP_1036> obgDetails2 = accClnt.GetLedgerDetailsReportNew_1036(WhereCondition, strFromDate, strToDate).ToList();
                                if (obgDetails2.Count > 0)
                                {
                                    rptGroupDetails_1036_Details rptLedger = new rptGroupDetails_1036_Details();
                                    rpt1 = (ReportDocument)rptLedger;
                                    //this.reportTitle = LedgerName;
                                    this.reportTitle = "Ledger Report Details -" + strLeegrName;
                                    this.secondParameter = strFromDate + " to " + strToDate;
                                    InitialiseLabels(rpt1);
                                    //InitialiseParameterLabels(rpt1);
                                    rpt1.SetDataSource(obgDetails2);
                                    crystalReportViewer1.ReportSource = rpt1;
                                    ShowReport(rpt1, this.isPrintDirect, LedgerName + strFromDate + " to " + strToDate);
                                }
                                return;
                            }


                            List<LedgerRO> obgDetails1 = accClnt.GetLedgerDetailsReportNew(WhereCondition, strBranchID, strFromDate, strToDate, "Ledger").ToList();
                            if (obgDetails1.Count > 0)
                            {
                                rptLedgerDetialsNew rptLedger = new rptLedgerDetialsNew();
                                rpt1 = (ReportDocument)rptLedger;
                                //this.reportTitle = LedgerName;
                                this.reportTitle = "Ledger Report-" + strLeegrName;
                                this.secondParameter = strFromDate + " to " + strToDate;
                                InitialiseLabels(rpt1);
                                //InitialiseParameterLabels(rpt1);
                                rpt1.SetDataSource(accClnt.GetLedgerDetailsReportNew(WhereCondition, strBranchID, strFromDate, strToDate, "Ledger"));
                                crystalReportViewer1.ReportSource = rpt1;
                                ShowReport(rpt1, this.isPrintDirect, LedgerName + strFromDate + " to " + strToDate);
                            }

                        }
                        break;

                    case ViewerSelector.IPDTest:
                        List<CollectionRO> IPD = accClnt.GetIPDTestFeeByMRNo(WhereCondition).ToList();
                        if (IPD.Count > 0)
                        {
                            rptIPDTestFee rptIpdTest = new rptIPDTestFee();
                            rpt1 = (ReportDocument)rptIpdTest;
                            //this.reportTitle = LedgerName;
                            this.reportTitle = "Investigation DMR Serach ";
                            //this.secondParameter = strFromDate + " to " + strToDate;
                            InitialiseLabels(rpt1);
                            //InitialiseParameterLabels(rpt1);
                            rpt1.SetDataSource(accClnt.GetIPDTestFeeByMRNo(WhereCondition).ToList());
                            crystalReportViewer1.ReportSource = rpt1;
                            ShowReport(rpt1, this.isPrintDirect, LedgerName + strFromDate + " to " + strToDate);
                        }
                        break;

                    case ViewerSelector.PartyPaymentStatus:
                        List<LedgerRO> objParty = accClnt.GetvoucherPaymentStatus(WhereCondition, strBranchID, strFromDate, strToDate).ToList();
                        if (objParty.Count > 0)
                        {
                            rptPartyPaymentStatus rptLedger = new rptPartyPaymentStatus();
                            rpt1 = (ReportDocument)rptLedger;
                            //this.reportTitle = LedgerName;
                            this.reportTitle = "Party Payment Status-" + strLeegrName;
                            this.secondParameter = strFromDate + " to " + strToDate;
                            InitialiseLabels(rpt1);
                            //InitialiseParameterLabels(rpt1);
                            rpt1.SetDataSource(accClnt.GetvoucherPaymentStatus(WhereCondition, strBranchID, strFromDate, strToDate).ToList());
                            crystalReportViewer1.ReportSource = rpt1;
                            ShowReport(rpt1, this.isPrintDirect, LedgerName + strFromDate + " to " + strToDate);
                        }
                        break;

                    case ViewerSelector.GroupCrossTab:
                        List<LedgerRO> objGrpCrTab = accClnt.GetGroupCrossTab(strFromDate, strToDate, WhereCondition).ToList();
                        if (objGrpCrTab.Count > 0)
                        {
                            rptGroupCrossTab rptLedger = new rptGroupCrossTab();
                            rpt1 = (ReportDocument)rptLedger;
                            this.reportTitle = "Group Cross Tab- from " + strFromDate + " to " + strToDate;
                            this.secondParameter = "";
                            InitialiseLabels(rpt1);
                            //InitialiseParameterLabels(rpt1);
                            rpt1.SetDataSource(accClnt.GetGroupCrossTab(strFromDate, strToDate, WhereCondition).ToList());
                            crystalReportViewer1.ReportSource = rpt1;
                            ShowReport(rpt1, this.isPrintDirect, LedgerName + strFromDate + " to " + strToDate);
                        }
                        break;

                    case ViewerSelector.GroupReport:

                        if (intOldNew == 2)
                        {

                            if (DUtility.Utility.UserId.ToString() == "0999")
                            {
                                List<GRP_1036> obgDetails1 = accClnt.GetLedgerDetailsReport_1036(WhereCondition, strFromDate, strToDate).ToList(); //accClnt.GetLedgerDetailsReport_1036(WhereCondition,strFromDate, strToDate).ToList();
                                if (obgDetails1.Count > 0)
                                {

                                    rptGroupDetails_1036 rptgroup = new rptGroupDetails_1036();
                                    rpt1 = (ReportDocument)rptgroup;
                                    this.reportTitle = LedgerName;
                                    this.secondParameter = strFromDate + " to " + strToDate;
                                    InitialiseLabels(rpt1);


                                    rpt1.SetDataSource(obgDetails1);
                                    crystalReportViewer1.ReportSource = rpt1;
                                    ShowReport(rpt1, this.isPrintDirect, LedgerName + strFromDate + " to " + strToDate);
                                }
                                return;
                            }


                            List<LedgerRO> obgDetails = accClnt.GetLedgerDetailsReport(WhereCondition, strBranchID, strFromDate, strToDate, "Group",1).ToList();
                            if (obgDetails.Count > 0)
                            {

                                rptGroupDetails rptgroup = new rptGroupDetails();
                                rpt1 = (ReportDocument)rptgroup;
                                this.reportTitle = LedgerName  ;
                                this.secondParameter = strFromDate + " to " + strToDate;
                                InitialiseLabels(rpt1);


                                rpt1.SetDataSource(accClnt.GetLedgerDetailsReport(WhereCondition, strBranchID, strFromDate, strToDate, "Group",1));
                                crystalReportViewer1.ReportSource = rpt1;
                                ShowReport(rpt1, this.isPrintDirect, LedgerName + strFromDate + " to " + strToDate);
                            }
                        }
                        else
                        {
                            List<LedgerRO> obgDetails = accClnt.GetLedgerDetailsReport(WhereCondition, strBranchID, strFromDate, strToDate, "Groupnew", 2).ToList();
                            if (obgDetails.Count > 0)
                            {
                                rptGroupDetailsNew rptgroup = new rptGroupDetailsNew();
                                rpt1 = (ReportDocument)rptgroup;
                                this.reportTitle = LedgerName;
                                this.secondParameter = strFromDate + " to " + strToDate;
                                InitialiseLabels(rpt1);


                                rpt1.SetDataSource(accClnt.GetLedgerDetailsReport(WhereCondition, strBranchID, strFromDate, strToDate, "Groupnew", 2));
                                crystalReportViewer1.ReportSource = rpt1;
                                ShowReport(rpt1, this.isPrintDirect, LedgerName + strFromDate + " to " + strToDate);
                            }
                        }

                        break;


                    case ViewerSelector.BalanceSheetNew:

                        //DateTime dtePreviousMonths;
                        //DateTime dteCurrentMonths;
                        //dtePreviousMonths = Convert.ToDateTime(strToDate);
                        //string strPreviousdates = (dtePreviousMonths.AddYears(-1).ToString("MMMM,dd yyyy")).ToString().ToUpper();
                        //dteCurrentMonths = Convert.ToDateTime(strToDate);
                        //string strCurrentDates = dteCurrentMonths.ToString("MMMM,dd yyyy").ToUpper().ToUpper();
                        //rptBalanceSheetLatest oitem1 = new rptBalanceSheetLatest();

                        //rpt1 = (ReportDocument)oitem1;
                        //DataTable dt00 = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(new AccountsMSSR.ACCMSWSClient().GetBanlancesheetReport("0001", strFromDate, strToDate));
                        //if (dt00.Rows.Count == 0) { MessageBox.Show("No data found!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                        //// ((TextObject)rpt1.ReportDefinition.ReportObjects["Text6"]).Text = this.reportTitle;
                        //this.reportTitle = "Balance Sheet Report";
                        //DateTime datedates = Convert.ToDateTime(strToDate);
                        //// this.secondParameter = "As at " + datedates.ToString("dd,MMMM, yyyy");
                        //this.secondParameter = strFromDate + " to " + strToDate;
                        //InitialiseLabels(rpt1);
                        //rpt1.SetDataSource(dt00);
                        //crystalReportViewer1.ReportSource = rpt1;
                        //rpt1.SetParameterValue("CurrentDate", strCurrentDates);
                        //rpt1.SetParameterValue("Previousmonth", strPreviousdates);
                        ////ShowReport(rpt1, this.isPrintDirect);

                        //ShowReport(rpt1, this.isPrintDirect, " Balance Sheet Report -" + strFromDate + " to " + strToDate);
                        //break;
                 


                    case ViewerSelector.BalanceSheet:

                        //List<BalanceSheetRO> objbal = accClnt.GetBalanceSheetReports(strFromDate, strToDate, WhereCondition).ToList();
                      

                        //if (objbal.Count > 0)
                        //{
                        //    DateTime dtePreviousMonth;
                        //    DateTime dteCurrentMonth;
                        //    dtePreviousMonth = Convert.ToDateTime(strToDate);
                        //    string strPreviousdate = (dtePreviousMonth.AddYears(-1).ToString("MMMM,dd yyyy")).ToString().ToUpper();
                        //    dteCurrentMonth = Convert.ToDateTime(strToDate);
                        //    string strCurrentDate = dteCurrentMonth.ToString("MMMM,dd yyyy").ToUpper().ToUpper();

                        //    rptBalanceSheetNew rptBal = new rptBalanceSheetNew();
                        //    rpt1 = (ReportDocument)rptBal;

                        //    this.reportTitle = "Balance Sheet Report";
                        //    //this.secondParameter = strFromDate + " to " + strToDate;
                        //    DateTime datedate = Convert.ToDateTime(strToDate);
                        //    this.secondParameter = "As at " + datedate.ToString("dd,MMMM, yyyy");
                        //    InitialiseLabels(rpt1);

                        //    rpt1.SetDataSource(accClnt.GetBalanceSheetReports(strFromDate, strToDate, WhereCondition));
                        //    //rpt1.SetDataSource(accClnt.DisplayBalanceSheet(WhereCondition, strFromDate, strToDate, "Profit+ Loss Accounts", intprimarytype, dbltotalAmount));
                        //    crystalReportViewer1.ReportSource = rpt1;
                        //    rpt1.SetParameterValue("CurrentDate", strCurrentDate);
                        //    rpt1.SetParameterValue("Previousmonth", strPreviousdate);
                        //    ShowReport(rpt1, this.isPrintDirect, " Balance Sheet Report -" + strFromDate + " to " + strToDate);
                        //}
                        //break;
                         DateTime dtePreviousMonths;
                        DateTime dteCurrentMonths;
                        dtePreviousMonths = Convert.ToDateTime(strToDate);
                        string strPreviousdates = (dtePreviousMonths.AddYears(-1).ToString("MMMM,dd yyyy")).ToString().ToUpper();
                        dteCurrentMonths = Convert.ToDateTime(strToDate);
                        string strCurrentDates = dteCurrentMonths.ToString("MMMM,dd yyyy").ToUpper().ToUpper();
                        rptBalanceSheetLatest oitem1 = new rptBalanceSheetLatest();

                        rpt1 = (ReportDocument)oitem1;
                        DataTable dt00 = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(new AccountsMSSR.ACCMSWSClient().GetBanlancesheetReport("0001", strFromDate, strToDate));
                        if (dt00.Rows.Count == 0) { MessageBox.Show("No data found!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                        // ((TextObject)rpt1.ReportDefinition.ReportObjects["Text6"]).Text = this.reportTitle;
                        this.reportTitle = "Balance Sheet";
                        DateTime datedates = Convert.ToDateTime(strToDate);
                        // this.secondParameter = "As at " + datedates.ToString("dd,MMMM, yyyy");
                        this.secondParameter = strFromDate + " to " + strToDate;
                        InitialiseLabels(rpt1);
                        rpt1.SetDataSource(dt00);
                        crystalReportViewer1.ReportSource = rpt1;
                        rpt1.SetParameterValue("CurrentDate", strCurrentDates);
                        rpt1.SetParameterValue("Previousmonth", strPreviousdates);
                        //ShowReport(rpt1, this.isPrintDirect);

                        ShowReport(rpt1, this.isPrintDirect, " Balance Sheet Report -" + strFromDate + " to " + strToDate);
                        break;
                 

                    case ViewerSelector.profitLossDaily:
                        List<ProfitlossRO> objProfitDaily = accClnt.GetProfitLossDailyBasis(strFromDate, strToDate).ToList();

                        if (objProfitDaily.Count > 0)
                        {
                          
                            rptProfitLossDetailsDaily rptProfit = new rptProfitLossDetailsDaily();
                            rpt1 = (ReportDocument)rptProfit;

                            this.reportTitle = "Profit & Loss from " + strFromDate + " to " + strToDate;
                            this.secondParameter ="" ;
                            InitialiseLabels(rpt1);


                            rpt1.SetDataSource(accClnt.GetProfitLossDailyBasis(strFromDate, strToDate).ToList());
                            crystalReportViewer1.ReportSource = rpt1;
                            ShowReport(rpt1, this.isPrintDirect, " Profit & Loss -" + strFromDate + " to " + strToDate);
                        }
                        break;

                    case ViewerSelector.ProfitLoss:
                        List<ProfitlossRO> objProfit = accClnt.GetProfitLossReports("", WhereCondition, strFromDate, strToDate, 0).ToList();
                        foreach (ProfitlossRO rptbal in objProfit)
                        {
                            if (rptbal.primaryType == 3)
                            {
                                dblIncome = dblIncome + Math.Abs(rptbal.amount);
                                dblPreIncome = dblPreIncome + Math.Abs(rptbal.Preamount);
                            }
                            else if (rptbal.primaryType == 4)
                            {
                                dblexpenses = dblexpenses + Math.Abs(rptbal.amount);
                                dblPreExpenses = dblPreExpenses + Math.Abs(rptbal.Preamount);
                            }

                            dblprofit = dblIncome - dblexpenses;
                            dblPreProfit = dblPreIncome - dblPreExpenses;
                        }

                        if (objProfit.Count > 0)
                        {
                            DateTime dtePreviousMonth;
                            DateTime dteCurrentMonth;
                            dtePreviousMonth = Convert.ToDateTime(strToDate);
                            string strPreviousdate = (dtePreviousMonth.AddYears(-1).ToString("MMMM,dd yyyy")).ToString().ToUpper();
                            dteCurrentMonth = Convert.ToDateTime(strToDate);
                            string strCurrentDate = dteCurrentMonth.ToString("MMMM,dd yyyy").ToUpper().ToUpper();

                            if (intDetails == 0)
                            {
                                rptProfitLossSumm rptProfit = new rptProfitLossSumm();
                                //rptIncomeExpense rptProfit = new rptIncomeExpense();
                                rpt1 = (ReportDocument)rptProfit;
                            }
                            else
                            {
                                rptProfitLossDetails rptProfit = new rptProfitLossDetails();
                                //rptIncomeExpense rptProfit = new rptIncomeExpense();
                                rpt1 = (ReportDocument)rptProfit;
                            }

                            this.reportTitle = "Profit & Loss";
                            this.secondParameter = strFromDate + " to " + strToDate;
                            InitialiseLabels(rpt1);


                            rpt1.SetDataSource(accClnt.GetProfitLossReports("", WhereCondition, strFromDate, strToDate, 0).ToList());
                            crystalReportViewer1.ReportSource = rpt1;
                            rpt1.SetParameterValue("INCOME", dblIncome);
                            rpt1.SetParameterValue("EXpenses", dblexpenses);
                            rpt1.SetParameterValue("ProfitLoss", dblprofit);
                            rpt1.SetParameterValue("PreIncome", dblPreIncome);
                            rpt1.SetParameterValue("PreExpenses", dblPreExpenses);
                            rpt1.SetParameterValue("PreNetProfit", dblPreProfit);

                            rpt1.SetParameterValue("CURRENTDATE", strCurrentDate);
                            rpt1.SetParameterValue("PREVIOUSDATE", strPreviousdate);
                            ShowReport(rpt1, this.isPrintDirect, " Profit & Loss -" + strFromDate + " to " + strToDate);
                        }
                        break;

                    case ViewerSelector.comprehensiveIncome:

                             DateTime dtedate;
                             string currentFDate, currentTDate, PreviusfDate, previousTdate;
                            dtedate = Convert.ToDateTime(strToDate);
                            var strFromDateCurrect = new DateTime(dtedate.Year, dtedate.Month, 1);
                            var strToDateCurrent = strFromDateCurrect.AddMonths(1).AddDays(-1);

                            currentFDate = strFromDateCurrect.ToString("dd/MM/yyyy");
                            currentTDate = strToDateCurrent.ToString("dd/MM/yyyy");
                                
                            string  dtepreviusMonth = (dtedate.AddMonths(-1).ToString("MMMM,dd yyyy")).ToString().ToUpper();
                            DateTime dtePreMonth = Convert.ToDateTime(dtepreviusMonth);
                            var strPreFDate = new DateTime(dtePreMonth.Year, dtePreMonth.Month, 1);
                            var strPreTDate = strPreFDate.AddMonths(1).AddDays(-1);

                            PreviusfDate = strPreFDate.ToString("dd/MM/yyyy");
                            previousTdate = strPreTDate.ToString("dd/MM/yyyy");


                            List<ProfitlossRO> objComIncome = accClnt.GetComprehensiveIncome("", "", currentFDate, currentTDate, PreviusfDate, previousTdate, 0).ToList();
                        foreach (ProfitlossRO rptbal in objComIncome)
                        {
                            if (rptbal.primaryType == 3)
                            {
                                dblIncome = dblIncome + Math.Abs(rptbal.amount);
                                dblPreIncome = dblPreIncome + Math.Abs(rptbal.Preamount);
                            }
                            else if (rptbal.primaryType == 4)
                            {
                                dblexpenses = dblexpenses + Math.Abs(rptbal.amount);
                                dblPreExpenses = dblPreExpenses + Math.Abs(rptbal.Preamount);
                            }

                            dblprofit = dblIncome - dblexpenses;
                            dblPreProfit = dblPreIncome - dblPreExpenses;
                        }

                        if (objComIncome.Count > 0)
                        {
                           

                           
                                rptIncomeStatement rptProfit = new rptIncomeStatement();
                                //rptIncomeExpense rptProfit = new rptIncomeExpense();
                                rpt1 = (ReportDocument)rptProfit;
                           
                            this.reportTitle = "Statement of Comprehensive Income";
                            this.secondParameter = " for the month ended on " + strToDate;
                            InitialiseLabels(rpt1);


                            rpt1.SetDataSource(accClnt.GetComprehensiveIncome("", "", currentFDate, currentTDate, PreviusfDate, previousTdate, 0).ToList());
                            crystalReportViewer1.ReportSource = rpt1;
                            rpt1.SetParameterValue("INCOME", dblIncome);
                            rpt1.SetParameterValue("EXpenses", dblexpenses);
                            rpt1.SetParameterValue("ProfitLoss", dblprofit);
                            rpt1.SetParameterValue("PreIncome", dblPreIncome);
                            rpt1.SetParameterValue("PreExpenses", dblPreExpenses);
                            rpt1.SetParameterValue("PreNetProfit", dblPreProfit);

                            rpt1.SetParameterValue("CURRENTDATE", strFromDateCurrect.ToString("MMMM-yy").ToUpper());
                            rpt1.SetParameterValue("PREVIOUSDATE", strPreFDate.ToString("MMMM-yy").ToUpper());
                            ShowReport(rpt1, this.isPrintDirect, " Profit & Loss -" + strFromDate + " to " + strToDate);
                        }
                        break;
                    case ViewerSelector.FixedAssetsReport:
                        List<FixedAssetsRO> objFxd = accClnt.GetFixedAssetsRo(strFromDate, strToDate, Where2).ToList();

                        if (objFxd.Count > 0)
                        {
                            rptFixedAssetSchedule rptProfit = new rptFixedAssetSchedule();
                            rpt1 = (ReportDocument)rptProfit;

                            this.reportTitle = "Fixed Asset Schedule";
                            this.secondParameter = strFromDate + " to " + strToDate;
                            InitialiseLabels(rpt1);


                            rpt1.SetDataSource(accClnt.GetFixedAssetsRo(strFromDate, strToDate, Where2).ToList());
                            crystalReportViewer1.ReportSource = rpt1;
                            rpt1.SetParameterValue("fromdate", strFromDate);
                            rpt1.SetParameterValue("ToDate", strToDate);
                            ShowReport(rpt1, this.isPrintDirect, " Fixed Asset Schedule " + strFromDate + " to " + strToDate);
                        }
                        break;

                    case ViewerSelector.userwisecollection:
                        List<CollectionRO> objUcoll = accClnt.GetUserWiseCollection("", "", strFromDate, strToDate).ToList();

                        if (objUcoll.Count > 0)
                        {
                            rptHospitalRevenue rptHospital = new rptHospitalRevenue();
                            rpt1 = (ReportDocument)rptHospital;

                            this.reportTitle = "User Wise collection Report";
                            this.secondParameter = strFromDate + " to " + strToDate;
                            InitialiseLabels(rpt1);


                            rpt1.SetDataSource(accClnt.GetUserWiseCollection("", "", strFromDate, strToDate).ToList());
                            crystalReportViewer1.ReportSource = rpt1;
                            //rpt1.SetParameterValue("fromdate", strFromDate);
                            //rpt1.SetParameterValue("ToDate", strToDate);
                            ShowReport(rpt1, this.isPrintDirect,  "User Wise collection Report" + strFromDate + " to " + strToDate);
                        }
                        break;


                    case ViewerSelector.Treeview:
                        List<TreeviewRO> objTreeview = accClnt.GetTreeview("").ToList();
                        if (objTreeview.Count > 0)
                        {
                            rptTreeview rptTreeview = new rptTreeview();
                            rpt1 = (ReportDocument)rptTreeview;
                            this.reportTitle = "Chart of Accounts";
                            this.secondParameter = "";
                            InitialiseLabels(rpt1);
                            rpt1.SetDataSource(accClnt.GetTreeview("").ToList());
                            crystalReportViewer1.ReportSource = rpt1;
                            ShowReport(rpt1, this.isPrintDirect, "Chart of Accounts");
                        }
                        break;
                    case ViewerSelector.CategoryReport:
                        List<CostCategoryRO> objCat = accClnt.GetCostCategoryReport("CostCategory", WhereCondition, strBranchID, strFromDate, strToDate).ToList();
                        if (objCat.Count > 0)
                        {
                            rptCostCategory rptCostCategoy = new rptCostCategory();
                            rpt1 = (ReportDocument)rptCostCategoy;
                            this.reportTitle = "Cost Category";
                            this.secondParameter = strFromDate + " to " + strToDate;
                            InitialiseLabels(rpt1);
                            rpt1.SetDataSource(accClnt.GetCostCategoryReport("CostCategory", WhereCondition, strBranchID, strFromDate, strToDate));
                            crystalReportViewer1.ReportSource = rpt1;
                            ShowReport(rpt1, this.isPrintDirect, "Cost Category up to: " + strFromDate + " to " + strToDate);
                        }
                        break;
                    case ViewerSelector.CategoryLedgerReport:
                        List<CostCategoryRO> objCatLedger = accClnt.GetCostCategoryReport("Ledger", WhereCondition, strBranchID, strFromDate, strToDate).ToList();
                        if (objCatLedger.Count > 0)
                        {
                            rptCostCategoryLedger rptCostCategoy = new rptCostCategoryLedger();
                            rpt1 = (ReportDocument)rptCostCategoy;
                            this.reportTitle = "Ledger Wise Cost Category";
                            this.secondParameter = strFromDate + " to " + strToDate;
                            InitialiseLabels(rpt1);

                            rpt1.SetDataSource(accClnt.GetCostCategoryReport("Ledger", WhereCondition, strBranchID, strFromDate, strToDate));
                            crystalReportViewer1.ReportSource = rpt1;
                            ShowReport(rpt1, this.isPrintDirect, "Ledger Wise Cost Category up to: " + strFromDate + " to " + strToDate);
                        }
                        break;

                    case ViewerSelector.Cashflow:
                        double dblOpening = 0;

                        List<CashflowRO> objCashflow = accClnt.GetCashflowReport("Cashflow", WhereCondition, strBranchID, strFromDate, strToDate).ToList();
                        if (objCashflow.Count > 0)
                        {
                            List<CashflowRO> objOpning = accClnt.GetCashOpening(strFromDate, strToDate).ToList();
                            if (objOpning.Count > 0)
                            {
                                foreach (CashflowRO ro in objOpning)
                                {
                                    dblOpening = dblOpening + Convert.ToDouble(ro.CashflowOpening);
                                }
                            }

                            DateTime dtePreviousMonth;
                            DateTime dteCurrentMonth;
                            dtePreviousMonth = Convert.ToDateTime(strToDate);
                            string strPreviousdate = (dtePreviousMonth.AddYears(-1).ToString("MMMM,dd yyyy")).ToString().ToUpper();
                            dteCurrentMonth = Convert.ToDateTime(strToDate);
                            string strCurrentDate = dteCurrentMonth.ToString("MMMM,dd yyyy").ToUpper().ToUpper();

                            rptCashflow rptCashflow = new rptCashflow();
                            rpt1 = (ReportDocument)rptCashflow;

                            this.reportTitle = "Cashflow";
                            this.secondParameter = strFromDate + " to " + strToDate;
                            InitialiseLabels(rpt1);

                            rpt1.SetDataSource(accClnt.GetCashflowReport("Cashflow", WhereCondition, strBranchID, strFromDate, strToDate));
                            crystalReportViewer1.ReportSource = rpt1;
                            rpt1.SetParameterValue("CurrentDate", strCurrentDate);
                            rpt1.SetParameterValue("PreviousPeriod", strPreviousdate);
                            rpt1.SetParameterValue("opening", dblOpening);
                            ShowReport(rpt1, this.isPrintDirect, "Cash Flow up to: " + strFromDate + " to " + strToDate);
                        }
                        break;
                    case ViewerSelector.BankReconcilation:
                        List<BankReconcilationRO> objBank = accClnt.GetBankReconcilationRpt(WhereCondition, strFromDate, strToDate, "").ToList();
                        if (objBank.Count > 0)
                        {
                            rptBankReconcilation rptBankRecon = new rptBankReconcilation();
                            rpt1 = (ReportDocument)rptBankRecon;
                            this.reportTitle = "Bank Reconcilation of " + Where2  ;
                            this.secondParameter = strFromDate + " to " + strToDate;
                            InitialiseLabels(rpt1);

                            rpt1.SetDataSource(accClnt.GetBankReconcilationRpt(WhereCondition, strFromDate, strToDate, "").ToList());
                            crystalReportViewer1.ReportSource = rpt1;
                            ShowReport(rpt1, this.isPrintDirect, "Bank Reconcilation " + strFromDate + " to " + strToDate);
                        }
                        break;

                    case ViewerSelector.FixedAssetsDetails:
                        List<FixedAssetsDetailsRO> objDet = accClnt.GetFixedAssetsDetailsRo(strFromDate, strToDate).ToList();
                        if (objDet.Count > 0)
                        {
                            rptFixedAssetsDetails rptFixedAssetsDetails = new rptFixedAssetsDetails();
                            rpt1 = (ReportDocument)rptFixedAssetsDetails;
                            this.reportTitle = "Fixed Assets Details";
                            this.secondParameter = strFromDate + " to " + strToDate;
                            InitialiseLabels(rpt1);

                            rpt1.SetDataSource(accClnt.GetFixedAssetsDetailsRo(strFromDate, strToDate).ToList());
                            crystalReportViewer1.ReportSource = rpt1;
                            ShowReport(rpt1, this.isPrintDirect, "Fixed Assets Details " + strFromDate + " to " + strToDate);
                        }
                        break;

                    case ViewerSelector.Payable:
                        List<LedgerRO> obgPayable = accClnt.GetLedgerDetailsReport(WhereCondition, strBranchID, strFromDate, strToDate, "Ledger",1).ToList();
                        if (obgPayable.Count > 0)
                        {
                            rptAccPayable rptLedger = new rptAccPayable();
                            rpt1 = (ReportDocument)rptLedger;
                            //this.reportTitle = LedgerName;
                            this.reportTitle = "Accounts Payable";
                            this.secondParameter = strFromDate + " to " + strToDate;
                            InitialiseLabels(rpt1);
                            //InitialiseParameterLabels(rpt1);
                            rpt1.SetDataSource(accClnt.GetLedgerDetailsReport(WhereCondition, strBranchID, strFromDate, strToDate, "Ledger",1));
                            crystalReportViewer1.ReportSource = rpt1;
                            ShowReport(rpt1, this.isPrintDirect, LedgerName + strFromDate + " to " + strToDate);
                        }
                        break;


                    case ViewerSelector.Revenue:
                        string strhead = "";
                        if (Where1 == 3)
                        {
                            strhead = "Accounts Payable ";
                        }
                        else
                        {
                            strhead = "Hospital Collection ";
                        }

                        if (WhereCondition == "Details")
                        {
                            List<CollectionRO> objcoll = accClnt.GetCollectionHospital(Where1, strFromDate, strToDate, strBranchID).ToList();
                            if (objcoll.Count > 0)
                            {
                                rptHospitalCollection rptCashflow = new rptHospitalCollection();
                                rpt1 = (ReportDocument)rptCashflow;

                                this.reportTitle = strhead;
                                this.secondParameter = strFromDate + " to " + strToDate;
                                InitialiseLabels(rpt1);


                                rpt1.SetDataSource(accClnt.GetCollectionHospital(Where1, strFromDate, strToDate, strBranchID).ToList());
                                crystalReportViewer1.ReportSource = rpt1;
                                ShowReport(rpt1, this.isPrintDirect, strhead + strFromDate + " to " + strToDate);
                            }
                            break;
                        }
                        else
                        {
                            if (WhereCondition == "Summarry")
                            {
                                List<CollectionRO> objcoll = accClnt.GetCollectionHospital(Where1, strFromDate, strToDate, strBranchID).ToList();
                                if (objcoll.Count > 0)
                                {
                                    rptHospitalCollectionSumm rptCashflow = new rptHospitalCollectionSumm();
                                    rpt1 = (ReportDocument)rptCashflow;
                                    this.reportTitle = strhead;
                                    this.secondParameter = strFromDate + " to " + strToDate;
                                    InitialiseLabels(rpt1);

                                    rpt1.SetDataSource(accClnt.GetCollectionHospital(Where1, strFromDate, strToDate, strBranchID).ToList());
                                    crystalReportViewer1.ReportSource = rpt1;
                                    ShowReport(rpt1, this.isPrintDirect, strhead + strFromDate + " to " + strToDate);
                                }
                                break;
                            }
                        }

                        break;

                    //case ViewerSelector.ChequePrintLebel:
                    //    List<ChequePrint> Cq =accClnt.GetChequePrintReport(Where1,cp_ChequeNo).ToList(); 
                       
                    //    if (Cq.Count > 0)
                    //    {
                    //        rptChequePrintMTBL rptChq = new rptChequePrintMTBL();
                    //        rpt1 = (ReportDocument)rptChq;
                    //        //this.reportTitle = LedgerName;
                    //        this.reportTitle = "Cheque Print ";
                    //      //  this.secondParameter = strFromDate + " to " + strToDate;
                    //        InitialiseLabels(rpt1);
                    //        //InitialiseParameterLabels(rpt1);
                    //        rpt1.SetDataSource(accClnt.GetChequePrintReport(Where1, cp_ChequeNo).ToList());
                    //        crystalReportViewer1.ReportSource = rpt1;
                    //      //  ShowReport(rpt1, this.isPrintDirect, strFromDate + " to " + strToDate);

                    //        ShowReport(rpt1, this.isPrintDirect, "Cheque Print");
                    //    }
                    //    break;



                    case ViewerSelector.ChequePrintLebel:
                        List<ChequeRegisterDetailsPrint> Cq = accClnt.GetChequeRegisterPrintReport(Where1, cp_ChequeNo).ToList();

                        var bankName=Cq[0].BANK_NAME;

                        if (bankName != "")
                        {
                            if (bankName == "Brac Bank Ltd")
                            {
                                if (Cq.Count > 0)
                                {


                                    rptChequeBrackBank rptChq = new rptChequeBrackBank();
                                    rpt1 = (ReportDocument)rptChq;
                                    //this.reportTitle = LedgerName;
                                    this.reportTitle = "Cheque Print ";
                                    this.secondParameter = cp_ChequeNo; //strFromDate + " to " + strToDate;
                                    //    InitialiseLabels(rpt1);
                                    //InitialiseParameterLabels(rpt1);
                                    rpt1.SetDataSource(accClnt.GetChequeRegisterPrintReport(Where1, cp_ChequeNo).ToList());
                                    crystalReportViewer1.ReportSource = rpt1;
                                    //  ShowReport(rpt1, this.isPrintDirect, strFromDate + " to " + strToDate);

                                    ShowReport(rpt1, this.isPrintDirect, "Cheque Print");
                                }
                            }

                            else if (bankName == "Dutch Bangla Bank Ltd.")
                            {
                            if (Cq.Count > 0)
                                {


                                    rptChequeDutchBanglaBank rptChq = new rptChequeDutchBanglaBank();
                                    rpt1 = (ReportDocument)rptChq;
                                    //this.reportTitle = LedgerName;
                                    this.reportTitle = "Cheque Print ";
                                    this.secondParameter = cp_ChequeNo; //strFromDate + " to " + strToDate;
                                    //    InitialiseLabels(rpt1);
                                    //InitialiseParameterLabels(rpt1);
                                    rpt1.SetDataSource(accClnt.GetChequeRegisterPrintReport(Where1, cp_ChequeNo).ToList());
                                    crystalReportViewer1.ReportSource = rpt1;
                                    //  ShowReport(rpt1, this.isPrintDirect, strFromDate + " to " + strToDate);

                                    ShowReport(rpt1, this.isPrintDirect, "Cheque Print");
                                }
                            
                            }

                            else if (bankName == "Pubali Bank Ltd.")
                            {
                                if (Cq.Count > 0)
                                {


                                    rptChequePubaliBankLtd rptChq = new rptChequePubaliBankLtd();
                                    rpt1 = (ReportDocument)rptChq;
                                    //this.reportTitle = LedgerName;
                                    this.reportTitle = "Cheque Print ";
                                    this.secondParameter = cp_ChequeNo; //strFromDate + " to " + strToDate;
                                    //    InitialiseLabels(rpt1);
                                    //InitialiseParameterLabels(rpt1);
                                    rpt1.SetDataSource(accClnt.GetChequeRegisterPrintReport(Where1, cp_ChequeNo).ToList());
                                    crystalReportViewer1.ReportSource = rpt1;
                                    //  ShowReport(rpt1, this.isPrintDirect, strFromDate + " to " + strToDate);

                                    ShowReport(rpt1, this.isPrintDirect, "Cheque Print");
                                }

                            }

                            else if (bankName == "Janata Bank Ltd.")
                            {
                                if (Cq.Count > 0)
                                {


                                    rptChequeJBL rptChq = new rptChequeJBL();
                                    rpt1 = (ReportDocument)rptChq;
                                    //this.reportTitle = LedgerName;
                                    this.reportTitle = "Cheque Print ";
                                    this.secondParameter = cp_ChequeNo; //strFromDate + " to " + strToDate;
                                    //    InitialiseLabels(rpt1);
                                    //InitialiseParameterLabels(rpt1);
                                    rpt1.SetDataSource(accClnt.GetChequePrintReport(Where1, cp_ChequeNo).ToList());
                                    crystalReportViewer1.ReportSource = rpt1;
                                    //  ShowReport(rpt1, this.isPrintDirect, strFromDate + " to " + strToDate);

                                    ShowReport(rpt1, this.isPrintDirect, "Cheque Print");
                                }

                            }


                            else if (bankName == "Mutual Trust Bank Ltd.")
                            {
                                if (Cq.Count > 0)
                                {


                                    rptChequeMTB rptChq = new rptChequeMTB();
                                    rpt1 = (ReportDocument)rptChq;
                                    //this.reportTitle = LedgerName;
                                    this.reportTitle = "Cheque Print ";
                                    this.secondParameter = cp_ChequeNo; //strFromDate + " to " + strToDate;
                                    //    InitialiseLabels(rpt1);
                                    //InitialiseParameterLabels(rpt1);
                                    rpt1.SetDataSource(accClnt.GetChequePrintReport(Where1, cp_ChequeNo).ToList());
                                    crystalReportViewer1.ReportSource = rpt1;
                                    //  ShowReport(rpt1, this.isPrintDirect, strFromDate + " to " + strToDate);

                                    ShowReport(rpt1, this.isPrintDirect, "Cheque Print");
                                }

                            }
                            else if (bankName == "Jamuna Bank Ltd.")
                            {
                                if (Cq.Count > 0)
                                {


                                    rptChequeJamunaBankLtd rptChq = new rptChequeJamunaBankLtd();
                                    rpt1 = (ReportDocument)rptChq;
                                    //this.reportTitle = LedgerName;
                                    this.reportTitle = "Cheque Print ";
                                    this.secondParameter = cp_ChequeNo; //strFromDate + " to " + strToDate;
                                    //    InitialiseLabels(rpt1);
                                    //InitialiseParameterLabels(rpt1);
                                    rpt1.SetDataSource(accClnt.GetChequePrintReport(Where1, cp_ChequeNo).ToList());
                                    crystalReportViewer1.ReportSource = rpt1;
                                    //  ShowReport(rpt1, this.isPrintDirect, strFromDate + " to " + strToDate);

                                    ShowReport(rpt1, this.isPrintDirect, "Cheque Print");
                                }

                            }

                            else if (bankName == "Uttara Bank Ltd.")
                            {
                                if (Cq.Count > 0)
                                {


                                    rptChequeUBL rptChq = new rptChequeUBL();
                                    rpt1 = (ReportDocument)rptChq;
                                    //this.reportTitle = LedgerName;
                                    this.reportTitle = "Cheque Print ";
                                    this.secondParameter = cp_ChequeNo; //strFromDate + " to " + strToDate;
                                    //    InitialiseLabels(rpt1);
                                    //InitialiseParameterLabels(rpt1);
                                    rpt1.SetDataSource(accClnt.GetChequePrintReport(Where1, cp_ChequeNo).ToList());
                                    crystalReportViewer1.ReportSource = rpt1;
                                    //  ShowReport(rpt1, this.isPrintDirect, strFromDate + " to " + strToDate);

                                    ShowReport(rpt1, this.isPrintDirect, "Cheque Print");
                                }

                            }

                        }





                       
                        break;

                    case ViewerSelector.PaymentBankAdvice:
                        List<ChequeBankAdvice> cqPaymentAdvice = accClnt.GetPaymentBankAdvice(Where1, cp_ChequeNo).ToList();
                        if (cqPaymentAdvice.Count > 0)
                        {
                            rptPaymentBankAdvice rptChq = new rptPaymentBankAdvice();
                            rpt1 = (ReportDocument)rptChq;
                            //this.reportTitle = LedgerName;
                            this.reportTitle = "Cheque Print ";
                            this.secondParameter = cp_ChequeNo; //strFromDate + " to " + strToDate;
                            //    InitialiseLabels(rpt1);
                            //InitialiseParameterLabels(rpt1);
                            rpt1.SetDataSource(accClnt.GetPaymentBankAdvice(Where1, cp_ChequeNo).ToList());
                            crystalReportViewer1.ReportSource = rpt1;
                            //  ShowReport(rpt1, this.isPrintDirect, strFromDate + " to " + strToDate);

                            ShowReport(rpt1, this.isPrintDirect, "Payment Bank Advice");
                        }
                        break;

                }
            }

            //catch (System.ServiceModel.CommunicationException commp)
            //{
            //    MessageBox.Show(Utility.CommunicationErrorMsg, Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //}
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }




        }
        #endregion
        #region "Keydown"
        private void frmReportViewer_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyData == (Keys.Control | Keys.P))
            {
              
                //ReportDocument rpt1;
                //rptIndividualVoucher rptVoucher = new rptIndividualVoucher();
                //rpt1 = (ReportDocument)rptVoucher;
                //rpt1.PrintToPrinter(1, false, 0, 0);
                // printDocument1.PrinterSettings
                PrintDialog printDialog = new PrintDialog();
                //printDialog.ShowDialog();
                // Allow the user to choose the page range he or she would
                // like to print.
                printDialog.AllowSomePages = true;
                // Show the help button.
               // printDialog.ShowHelp = true;
                // Set the Document property to the PrintDocument for 
                // which the PrintPage Event has been handled. To display the
                // dialog, either this property or the PrinterSettings property 
                // must be set 
                //printDialog.Document = docToPrint;
                //DialogResult result = printDialog.ShowDialog();
                //// If the result is OK then print the document.
                //if (result == DialogResult.OK)
                //{
                    // docToPrint.Print();
                    //crystalReportViewer1.PrintReport();
                    crystalReportViewer1.PrintReport();
                //}


            }
        }
        #endregion

        private void crystalReportViewer1_Load(object sender, EventArgs e)
        {

        }


    }
}
