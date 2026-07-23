using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AH.ModuleController.UI.UNI.Reports.ReportsUI;
using CrystalDecisions.CrystalReports.Engine;
using AH.ModuleController.UNISR;
using AH.DUtility;
using AH.ModuleController.UI.INVMS;



namespace AH.ModuleController.UI.UNI.Reports.Viewer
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
        public string SDate { set; get; }
        public string EDate { set; get; }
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
        public string Month;

        WUNIClient clnt = new WUNIClient();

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

        public string GetStringDateRange()
        {

            return ReportSecondParameter= SDate + "    To    " + EDate;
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

                //case ViewerSelector.TRReport:
                //    rptTRReportUni otrreport = new rptTRReportUni();
                //    rpt1 = (ReportDocument)otrreport;
                //    InitialiseLabels(rpt1);
                //    rpt1.SetDataSource(clnt.GetTRreport(TRID));
                //    crystalReportViewer1.ReportSource = rpt1;
                //    ShowReport(rpt1, this.isPrintDirect);
                //    break;
                case ViewerSelector.TRReportConsump:
                    rptConsumpEmpWise otrreportsfff = new rptConsumpEmpWise();
                    rpt1 = (ReportDocument)otrreportsfff;
                    InitialiseLabels(rpt1);
                    var tff = new MyClass().MakeJson(new Dictionary<string, string> { { "tag", "168" }, { "p_emp_id", TRID } });
                    DataTable dtfff = new DataTable();
                    dtfff = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(new UNISR.WUNIClient().get(tff));
                    if (dtfff.Rows.Count == 0) { MessageBox.Show("No Record found!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }


                    rpt1.SetDataSource(dtfff);
                    // rpt1.SetDataSource(clnt.GetTRreport(TRID));
                    //  rpt1.SetDataSource(clnt.GetTRreport(TRID));
                    crystalReportViewer1.ReportSource = rpt1;
                    ShowReport(rpt1, this.isPrintDirect);
                    break;
                case ViewerSelector.UniEmpWiseITemReqStock:
                    rptEmpReqItems otsb = new rptEmpReqItems();
                    rpt1 = (ReportDocument)otsb;
                    InitialiseLabels(rpt1);
                    // var monthss = Convert.ToInt32(Month);
                    var tsdbb = new MyClass().MakeJson(new Dictionary<string, string> { { "tag", "415" }, { "p_start_date", SDate }, { "p_end_date", EDate } });
                    DataTable dtsbb = new DataTable();
                    dtsbb = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(new UNISR.WUNIClient().get(tsdbb));
                    if (dtsbb.Rows.Count == 0) { MessageBox.Show("No Record found!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }


                    rpt1.SetDataSource(dtsbb);
                    // rpt1.SetDataSource(clnt.GetTRreport(TRID));
                    //  rpt1.SetDataSource(clnt.GetTRreport(TRID));
                    crystalReportViewer1.ReportSource = rpt1;
                    ShowReport(rpt1, this.isPrintDirect);
                    break;
                case ViewerSelector.UniEmpWiseITem:
                    rptEmpWiseItems ots = new rptEmpWiseItems();
                    rpt1 = (ReportDocument)ots;
                    InitialiseLabels(rpt1);
                    // var monthss = Convert.ToInt32(Month);
                    var tsdb = new MyClass().MakeJson(new Dictionary<string, string> { { "tag", "391" }, { "p_start_date", SDate }, { "p_end_date", EDate } });
                    DataTable dtsb = new DataTable();
                    dtsb = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(new UNISR.WUNIClient().get(tsdb));
                    if (dtsb.Rows.Count == 0) { MessageBox.Show("No Record found!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }


                    rpt1.SetDataSource(dtsb);
                    // rpt1.SetDataSource(clnt.GetTRreport(TRID));
                    //  rpt1.SetDataSource(clnt.GetTRreport(TRID));
                    crystalReportViewer1.ReportSource = rpt1;
                    ShowReport(rpt1, this.isPrintDirect);
                    break;
                case ViewerSelector.TRReport:
                    rptTRReportUni otrreport = new rptTRReportUni();
                    rpt1 = (ReportDocument)otrreport;
                    InitialiseLabels(rpt1);
                    var tkt = new MyClass().MakeJson(new Dictionary<string, string> { { "tag", "89" }, { "p_tr_id", TRID } });
                    DataTable dt = new DataTable();
                    dt = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(new UNISR.WUNIClient().get(tkt));
                    if (dt.Rows.Count == 0) { MessageBox.Show("No Record found!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }


                    rpt1.SetDataSource(dt);
                    // rpt1.SetDataSource(clnt.GetTRreport(TRID));
                    //  rpt1.SetDataSource(clnt.GetTRreport(TRID));
                    crystalReportViewer1.ReportSource = rpt1;
                    ShowReport(rpt1, this.isPrintDirect);
                    break;
                case ViewerSelector.UniformReRequest:
                    rptUniformReRequest otrreports = new rptUniformReRequest();
                    rpt1 = (ReportDocument)otrreports;
                    InitialiseLabels(rpt1);
                    // var monthss = Convert.ToInt32(Month);
                    var tsd = new MyClass().MakeJson(new Dictionary<string, string> { { "tag", "149" }, { "p_month", Month }, { "p_start_date", SDate }, { "p_end_date", EDate } });
                    DataTable dts = new DataTable();
                    dts = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(new UNISR.WUNIClient().get(tsd));
                    if (dts.Rows.Count == 0) { MessageBox.Show("No Record found!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }


                    rpt1.SetDataSource(dts);
                    // rpt1.SetDataSource(clnt.GetTRreport(TRID));
                    //  rpt1.SetDataSource(clnt.GetTRreport(TRID));
                    crystalReportViewer1.ReportSource = rpt1;
                    ShowReport(rpt1, this.isPrintDirect);
                    break;



                //case ViewerSelector.IssueReport:
                //    rptSalesVoucherUni osales = new rptSalesVoucherUni();
                //    try
                //    {
                //        if (issueid != "")
                //        {
                //            rpt1 = (ReportDocument)osales;
                //            InitialiseLabels(rpt1);
                //            rpt1.SetDataSource(clnt.GetSalesReport(issueid));
                //            crystalReportViewer1.ReportSource = rpt1;
                //            ShowReport(rpt1, this.isPrintDirect);
                //        }
                //    }
                //    catch
                //    {

                //    }
                //    break;
                case ViewerSelector.IssueReport:
                    rptSalesVoucherUni omrresg = new rptSalesVoucherUni();
                    if (issueid != "")
                    {
                        rpt1 = (ReportDocument)omrresg;
                        InitialiseLabels(rpt1);
                        var ts = new MyClass().MakeJson(new Dictionary<string, string> { { "tag", "61" }, { "p_issue_id", issueid } });
                        DataTable dtsp = new DataTable();
                        dtsp = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(new UNISR.WUNIClient().get(ts));
                        if (dtsp.Rows.Count == 0) { MessageBox.Show("No Record found!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                        rpt1.SetDataSource(dtsp);
                        crystalReportViewer1.ReportSource = rpt1;
                        ShowReport(rpt1, this.isPrintDirect);
                    }

                    break;
                case ViewerSelector.SubstoreQty:
                    rptSubstoreStock osubstore = new rptSubstoreStock();
                    rpt1 = (ReportDocument)osubstore;
                    InitialiseLabels(rpt1);
                    rpt1.SetDataSource(clnt.GetStockDetSubStoreWise(Store));
                    crystalReportViewer1.ReportSource = rpt1;
                    ShowReport(rpt1, this.isPrintDirect);
                    break;
                case ViewerSelector.TRIssueReport:
                    rptTransferIssueUni omrreportssss = new rptTransferIssueUni();
                    if (TRRID != "")
                    {
                        rpt1 = (ReportDocument)omrreportssss;
                        InitialiseLabels(rpt1);
                        var ts = new MyClass().MakeJson(new Dictionary<string, string> { { "tag", "90" }, { "p_trr_id", TRRID } });
                        DataTable dtsp = new DataTable();
                        dtsp = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(new UNISR.WUNIClient ().get(ts));
                        if (dtsp.Rows.Count == 0) { MessageBox.Show("No Record found!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                        rpt1.SetDataSource(dtsp);
                        crystalReportViewer1.ReportSource = rpt1;
                        ShowReport(rpt1, this.isPrintDirect);
                    }

                    break;
                case ViewerSelector.TRIssueReportOld:
                    rptTransferIssueUni otrissueeport = new rptTransferIssueUni();
                    rpt1 = (ReportDocument)otrissueeport;
                    InitialiseLabels(rpt1);
                    rpt1.SetDataSource(clnt.GetTransferIssueReport(TRRID));
                    crystalReportViewer1.ReportSource = rpt1;
                    ShowReport(rpt1, this.isPrintDirect);
                    break;

                case ViewerSelector.ConsumpUniformNew:
                    rptConsumpSubstoreWise conSubs = new rptConsumpSubstoreWise();
                    rpt1 = (ReportDocument)conSubs;
                    GetStringDateRange();
                    InitialiseLabels(rpt1);
                    rpt1.SetDataSource(clnt.GetConsRptSuBSTOREWISENew(Store, SDate, EDate));
                    crystalReportViewer1.ReportSource = rpt1;
                    ShowReport(rpt1, this.isPrintDirect);
                    break;
                case ViewerSelector.ConsumpUniform:
                    rptConsumpSubstoreWise conSub = new rptConsumpSubstoreWise();
                    rpt1 = (ReportDocument)conSub;
                    GetStringDateRange();
                    InitialiseLabels(rpt1);
                    rpt1.SetDataSource(clnt.GetConsumRptSuBSTOREWISE(Store,SDate,EDate));
                    crystalReportViewer1.ReportSource = rpt1;
                    ShowReport(rpt1, this.isPrintDirect);
                    break;


                    this.crystalReportViewer1.Cursor = Cursors.Arrow;
            }
        }

        private void crystalReportViewer1_Load(object sender, EventArgs e)
        {

        }

        private void frmReportViewer_Load(object sender, EventArgs e)
        {

        }
         

    }
}
