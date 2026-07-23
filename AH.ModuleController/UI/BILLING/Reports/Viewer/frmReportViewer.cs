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
using CrystalDecisions.CrystalReports.Engine;
using AH.ModuleController.AccountsMSSR;
using AH.ModuleController.UI.BILLING.Reports.ReportsUI;
using MayhediInword;
using AH.ModuleController.UI.DMS;
using AH.ModuleController.UI.FNB;
using AH.ModuleController.UI.INVMS;
using AH.ModuleController.UI.INVMS.Reports.ReportUI;
namespace AH.ModuleController.UI.BILLING.Reports.Viewer
{
    public partial class frmReportViewer : Form
    {
        AccountsMSSR.ACCMSWSClient accmSc = new AccountsMSSR.ACCMSWSClient();
        private String reportTitle = "";
        public ViewerSelector selector;
        public String ReportTitle { set { reportTitle = value; } get { return reportTitle; } }
        private String secondParameter = "";
        public int intSelection;
        public String ReportSecondParameter { set { secondParameter = value; } get { return secondParameter; } }
        public int intAll, intsuppress,intProcess;
        public string strFromDate { set; get; }
        public string strBanglaHeding { set; get; }
        public string strSupplierCode { set; get; }
        public string strToDate { set; get; }
        public int intBE;
        public string Where { set; get; }
        public string strCall { set; get; }
        public string vendor_id { set; get; }
        public string bill_id { set; get; }
        public string grn_id { set; get; }
        public string pay_mode { set; get; }
        public string strStore { set; get; }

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

        private void frmReportViewer_Load(object sender, EventArgs e)
        {
            ReportDocument rpt1;
            switch (selector)
            {
                case ViewerSelector.All:
                    List<Billling> objBill = accmSc.GetBillInformation("All", strFromDate, strToDate).ToList();
                    if (objBill.Count > 0)
                    {
                        rptBillInformation rptBill = new rptBillInformation();
                        rpt1 = (ReportDocument)rptBill;
                        this.reportTitle = "Pending Bill Information";
                        this.secondParameter = strFromDate + " to" + strToDate;
                        InitialiseLabels(rpt1);
                        //InitialiseParameterLabels(rpt1, "Food Item List");
                        rpt1.SetDataSource(accmSc.GetBillInformation("All", strFromDate, strToDate).ToList());
                        crystalReportViewer1.ReportSource = rpt1;
                        ShowReport(rpt1, false, "Pending Bill Information" + "");
                    }
                    break;
                case ViewerSelector.ManualBillRepoer:
                    rptMrrReport_Latest om = new rptMrrReport_Latest();
                    //if (TRRID != "")
                    //{
                    rpt1 = (ReportDocument)om;
                    this.reportTitle = "Invoice";
                  //  this.secondParameter = strFromDate + " to " + strToDate;
                    InitialiseLabels(rpt1);
                    // var ts = new MyClass().MakeJson(new Dictionary<string, string> { { "tag", "358" } });
                    var tsb = new MyClass().MakeJson(new Dictionary<string, string> { { "tag", "388" }, { "p_bill_id", bill_id } });
                    DataTable dtspb = new DataTable();
                    dtspb = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(new UNISR.WUNIClient().get(tsb));
                    if (dtspb.Rows.Count == 0) { MessageBox.Show("No Record found!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                    rpt1.SetDataSource(dtspb);
                    crystalReportViewer1.ReportSource = rpt1;
                    ShowReport(rpt1, false, "Invoice");
                    // }

                    break;
                case ViewerSelector.AgeingReport:
                    rptAgeingAll omrreportssss = new rptAgeingAll();
                    //if (TRRID != "")
                    //{
                        rpt1 = (ReportDocument)omrreportssss;
                        this.reportTitle = "Ageing Report";
                        this.secondParameter = strFromDate + " to " + strToDate;
                        InitialiseLabels(rpt1);
                       // var ts = new MyClass().MakeJson(new Dictionary<string, string> { { "tag", "358" } });
                        var ts = new MyClass().MakeJson(new Dictionary<string, string> { { "tag", "358" }, { "pfdate", strFromDate }, { "ptdate", strToDate } });
                        DataTable dtsp = new DataTable();
                        dtsp = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(new UNISR.WUNIClient().get(ts));
                        if (dtsp.Rows.Count == 0) { MessageBox.Show("No Record found!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                        rpt1.SetDataSource(dtsp);
                        crystalReportViewer1.ReportSource = rpt1;
                        ShowReport(rpt1,false, "Ageing Report");
                   // }

                    break;
                case ViewerSelector.AgeingReportVendorWise:
                    rptAgeingAll orr = new rptAgeingAll();
                    //if (TRRID != "")
                    //{
                    rpt1 = (ReportDocument)orr;
                    this.reportTitle = "Ageing Report";
                    this.secondParameter = strFromDate + " to " + strToDate;
                    InitialiseLabels(rpt1);
                    // var ts = new MyClass().MakeJson(new Dictionary<string, string> { { "tag", "358" } });
                    var tsg = new MyClass().MakeJson(new Dictionary<string, string> { { "tag", "361" },{ "pvend_id", vendor_id }, { "pfdate", strFromDate }, { "ptdate", strToDate } });
                    DataTable dtspg = new DataTable();
                    dtspg = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(new UNISR.WUNIClient().get(tsg));
                    if (dtspg.Rows.Count == 0) { MessageBox.Show("No Record found!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                    rpt1.SetDataSource(dtspg);
                    crystalReportViewer1.ReportSource = rpt1;
                    ShowReport(rpt1, false, "Ageing Report");
                    // }

                    break;
                case ViewerSelector.AgeingReportStoreWise:
                    rptAgeingAll orrb = new rptAgeingAll();
                    //if (TRRID != "")
                    //{
                    rpt1 = (ReportDocument)orrb;
                    this.reportTitle = "Ageing Report";
                    this.secondParameter = strFromDate + " to " + strToDate;
                    InitialiseLabels(rpt1);
                    // var ts = new MyClass().MakeJson(new Dictionary<string, string> { { "tag", "358" } });
                    var tsgb = new MyClass().MakeJson(new Dictionary<string, string> { { "tag", "373" }, { "pstore_type_id", vendor_id }, { "pfdate", strFromDate }, { "ptdate", strToDate } });
                    DataTable dtspgb = new DataTable();
                    dtspgb = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(new UNISR.WUNIClient().get(tsgb));
                    if (dtspgb.Rows.Count == 0) { MessageBox.Show("No Record found!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                    rpt1.SetDataSource(dtspgb);
                    crystalReportViewer1.ReportSource = rpt1;
                    ShowReport(rpt1, false, "Ageing Report");
                    // }

                    break;
                case ViewerSelector.AgeingPayModeReport:
                    rptAgeingAll ov = new rptAgeingAll();
                    //if (TRRID != "")
                    //{
                    rpt1 = (ReportDocument)ov;
                    this.reportTitle = "Ageing Report";
                    this.secondParameter = strFromDate + " to " + strToDate;
                    InitialiseLabels(rpt1);
                    // var ts = new MyClass().MakeJson(new Dictionary<string, string> { { "tag", "358" } });
                    var tsv = new MyClass().MakeJson(new Dictionary<string, string> { { "tag", "368" }, { "pwhere", pay_mode }, { "pfdate", strFromDate }, { "ptdate", strToDate } });
                    DataTable dtspv = new DataTable();
                    dtspv = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(new UNISR.WUNIClient().get(tsv));
                    if (dtspv.Rows.Count == 0) { MessageBox.Show("No Record found!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                    rpt1.SetDataSource(dtspv);
                    crystalReportViewer1.ReportSource = rpt1;
                    ShowReport(rpt1, false, "Ageing Report");
                    // }

                    break;
                case ViewerSelector.AgeingPayModeVendWise:
                    rptAgeingAll ovv = new rptAgeingAll();
                    //if (TRRID != "")
                    //{
                    rpt1 = (ReportDocument)ovv;
                    this.reportTitle = "Ageing Report";
                    this.secondParameter = strFromDate + " to " + strToDate;
                    InitialiseLabels(rpt1);
                    // var ts = new MyClass().MakeJson(new Dictionary<string, string> { { "tag", "358" } });
                    var tsgvv = new MyClass().MakeJson(new Dictionary<string, string> { { "tag", "369" }, { "pwhere", pay_mode }, { "pvend_id", vendor_id }, { "pfdate", strFromDate }, { "ptdate", strToDate } });
                    DataTable dtspgvv = new DataTable();
                    dtspgvv = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(new UNISR.WUNIClient().get(tsgvv));
                    if (dtspgvv.Rows.Count == 0) { MessageBox.Show("No Record found!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                    rpt1.SetDataSource(dtspgvv);
                    crystalReportViewer1.ReportSource = rpt1;
                    ShowReport(rpt1, false, "Ageing Report");
                    // }

                    break;
                case ViewerSelector.AgeingPayModeStoreWise:
                    rptAgeingAll ovvf = new rptAgeingAll();
                    //if (TRRID != "")
                    //{
                    rpt1 = (ReportDocument)ovvf;
                    this.reportTitle = "Ageing Report";
                    this.secondParameter = strFromDate + " to " + strToDate;
                    InitialiseLabels(rpt1);
                    // var ts = new MyClass().MakeJson(new Dictionary<string, string> { { "tag", "358" } });
                    var tsgvvf = new MyClass().MakeJson(new Dictionary<string, string> { { "tag", "374" }, { "pwhere", pay_mode }, { "pvend_id", vendor_id }, { "pfdate", strFromDate }, { "ptdate", strToDate } });
                    DataTable dtspgvvf = new DataTable();
                    dtspgvvf = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(new UNISR.WUNIClient().get(tsgvvf));
                    if (dtspgvvf.Rows.Count == 0) { MessageBox.Show("No Record found!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                    rpt1.SetDataSource(dtspgvvf);
                    crystalReportViewer1.ReportSource = rpt1;
                    ShowReport(rpt1, false, "Ageing Report");
                    // }

                    break;
                case ViewerSelector.AgeingPayModeGrnReport:
                    rptAgeingAll on = new rptAgeingAll();
                    //if (TRRID != "")
                    //{
                    rpt1 = (ReportDocument)on;
                    this.reportTitle = "Ageing Report";
                    this.secondParameter = strFromDate + " to " + strToDate;
                    InitialiseLabels(rpt1);
                    var tsvn = new MyClass().MakeJson(new Dictionary<string, string> { { "tag", "385" }, { "pwhere", pay_mode }, { "pfdate", strFromDate }, { "ptdate", strToDate } });
                    // var ts = new MyClass().MakeJson(new Dictionary<string, string> { { "tag", "358" } });
                    //var tsvn = new MyClass().MakeJson(new Dictionary<string, string> { { "tag", "370" }, { "pwhere", pay_mode }, { "pfdate", strFromDate }, { "ptdate", strToDate } });
                    DataTable dtspvn = new DataTable();
                    dtspvn = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(new UNISR.WUNIClient().get(tsvn));
                    if (dtspvn.Rows.Count == 0) { MessageBox.Show("No Record found!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                    rpt1.SetDataSource(dtspvn);
                    crystalReportViewer1.ReportSource = rpt1;
                    ShowReport(rpt1, false, "Ageing Report");
                    // }

                    break;
                case ViewerSelector.AgeingPayModeGrnVendWise:
                    rptAgeingAll ovn = new rptAgeingAll();
                    //if (TRRID != "")
                    //{
                    rpt1 = (ReportDocument)ovn;
                    this.reportTitle = "Ageing Report";
                    this.secondParameter = strFromDate + " to " + strToDate;
                    InitialiseLabels(rpt1);
                    var tsgvvn = new MyClass().MakeJson(new Dictionary<string, string> { { "tag", "383" }, { "pwhere", pay_mode }, { "pvend_id", vendor_id }, { "pfdate", strFromDate }, { "ptdate", strToDate } });
                    // var ts = new MyClass().MakeJson(new Dictionary<string, string> { { "tag", "358" } });
                   // var tsgvvn = new MyClass().MakeJson(new Dictionary<string, string> { { "tag", "371" }, { "pwhere", pay_mode }, { "pvend_id", vendor_id }, { "pfdate", strFromDate }, { "ptdate", strToDate } });
                    DataTable dtspgvvn = new DataTable();
                    dtspgvvn = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(new UNISR.WUNIClient().get(tsgvvn));
                    if (dtspgvvn.Rows.Count == 0) { MessageBox.Show("No Record found!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                    rpt1.SetDataSource(dtspgvvn);
                    crystalReportViewer1.ReportSource = rpt1;
                    ShowReport(rpt1, false, "Ageing Report");
                    // }

                    break;
                case ViewerSelector.AgeingReportGrn:
                    rptAgeingAll org = new rptAgeingAll();
                    //if (TRRID != "")
                    //{
                    rpt1 = (ReportDocument)org;
                    this.reportTitle = "Ageing Report";
                    this.secondParameter = strFromDate + " to " + strToDate;
                    InitialiseLabels(rpt1);
                    // var ts = new MyClass().MakeJson(new Dictionary<string, string> { { "tag", "358" } });
                   // var tsh = new MyClass().MakeJson(new Dictionary<string, string> { { "tag", "363" }, { "pfdate", strFromDate }, { "ptdate", strToDate } });
                    var tsh = new MyClass().MakeJson(new Dictionary<string, string> { { "tag", "382" }, { "pfdate", strFromDate }, { "ptdate", strToDate } });
                    DataTable dtsph = new DataTable();
                    dtsph = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(new UNISR.WUNIClient().get(tsh));
                    if (dtsph.Rows.Count == 0) { MessageBox.Show("No Record found!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                    rpt1.SetDataSource(dtsph);
                    crystalReportViewer1.ReportSource = rpt1;
                    ShowReport(rpt1, false, "Ageing Report");
                    // }

                    break;
                case ViewerSelector.AgeingReportVendorWiseGrn:
                    rptAgeingAll orrgv = new rptAgeingAll();
                    //if (TRRID != "")
                    //{
                    rpt1 = (ReportDocument)orrgv;
                    this.reportTitle = "Ageing Report";
                    this.secondParameter = strFromDate + " to " + strToDate;
                    InitialiseLabels(rpt1);
                    var tsgv = new MyClass().MakeJson(new Dictionary<string, string> { { "tag", "381" }, { "pvend_id", vendor_id }, { "pfdate", strFromDate }, { "ptdate", strToDate } });
                    // var ts = new MyClass().MakeJson(new Dictionary<string, string> { { "tag", "358" } });
                    //var tsgv = new MyClass().MakeJson(new Dictionary<string, string> { { "tag", "362" }, { "pvend_id", vendor_id }, { "pfdate", strFromDate }, { "ptdate", strToDate } });
                    DataTable dtspgv = new DataTable();
                    dtspgv = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(new UNISR.WUNIClient().get(tsgv));
                    if (dtspgv.Rows.Count == 0) { MessageBox.Show("No Record found!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                    rpt1.SetDataSource(dtspgv);
                    crystalReportViewer1.ReportSource = rpt1;
                    ShowReport(rpt1, false, "Ageing Report");
                    // }

                    break;
                case ViewerSelector.AgeingGrnWise:
                    rptAgeingAll og = new rptAgeingAll();
                    //if (TRRID != "")
                    //{
                    rpt1 = (ReportDocument)og;
                    this.reportTitle = "Ageing Report";
                    this.secondParameter = strFromDate + " to " + strToDate;
                    InitialiseLabels(rpt1);
                    // var ts = new MyClass().MakeJson(new Dictionary<string, string> { { "tag", "358" } });
                    var tgg = new MyClass().MakeJson(new Dictionary<string, string> { { "tag", "364" }, { "p_grn_id", grn_id } });
                    DataTable dg = new DataTable();
                    dg = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(new UNISR.WUNIClient().get(tgg));
                    if (dg.Rows.Count == 0) { MessageBox.Show("No Record found!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                    rpt1.SetDataSource(dg);
                    crystalReportViewer1.ReportSource = rpt1;
                    ShowReport(rpt1, false, "Ageing Report");
                    // }

                    break;
                case ViewerSelector.AgeingBillWise:
                    rptAgeingAll ob = new rptAgeingAll();
                    //if (TRRID != "")
                    //{
                    rpt1 = (ReportDocument)ob;
                    this.reportTitle = "Ageing Report";
                    this.secondParameter = strFromDate + " to " + strToDate;
                    InitialiseLabels(rpt1);
                    // var ts = new MyClass().MakeJson(new Dictionary<string, string> { { "tag", "358" } });
                    var tb = new MyClass().MakeJson(new Dictionary<string, string> { { "tag", "365" }, { "p_bill_id", bill_id } });
                    DataTable db = new DataTable();
                    db = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(new UNISR.WUNIClient().get(tb));
                    if (db.Rows.Count == 0) { MessageBox.Show("No Record found!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                    rpt1.SetDataSource(db);
                    crystalReportViewer1.ReportSource = rpt1;
                    ShowReport(rpt1, false, "Ageing Report");
                    // }

                    break;
                case ViewerSelector.vreceipt:
                    List<Billling> objReceipt = accmSc.GetBillInformation("Receipt", strFromDate, strToDate).ToList();
                    if (objReceipt.Count > 0)
                    {
                        rptBillReceipt rptBill = new rptBillReceipt();
                        rpt1 = (ReportDocument)rptBill;
                        this.reportTitle = "Receipt Bill Information";
                        this.secondParameter = strFromDate + " to" +  strToDate ;
                        InitialiseLabels(rpt1);
                        //InitialiseParameterLabels(rpt1, "Food Item List");
                        rpt1.SetDataSource(accmSc.GetBillInformation("Receipt", strFromDate, strToDate).ToList());
                        crystalReportViewer1.ReportSource = rpt1;
                        ShowReport(rpt1, false, "Receipt Bill Information" + "");
                    }
                    break;
                case ViewerSelector.BillPharmacy:
                    List<Billling> objPhar = accmSc.GetBillInformation("ReceiptPharmacy", strFromDate, strToDate).ToList();
                    if (objPhar.Count > 0)
                    {
                        rptBillReceipt rptBill = new rptBillReceipt();
                        rpt1 = (ReportDocument)rptBill;
                        this.reportTitle = "Receipt Bill Information";
                        this.secondParameter = strFromDate + " to" + strToDate;
                        InitialiseLabels(rpt1);
                        //InitialiseParameterLabels(rpt1, "Food Item List");
                        rpt1.SetDataSource(accmSc.GetBillInformation("ReceiptPharmacy", strFromDate, strToDate).ToList());
                        crystalReportViewer1.ReportSource = rpt1;
                        ShowReport(rpt1, false, "Receipt Bill Information" + "");
                    }
                    break;

                case ViewerSelector.ReceiptAc:
                    List<Billling> objReceiptAc = accmSc.GetBillInformation("ReceiptAc", strFromDate, strToDate).ToList();
                    if (objReceiptAc.Count > 0)
                    {
                        rptAccountsReceipt rptBill = new rptAccountsReceipt();
                        rpt1 = (ReportDocument)rptBill;
                        this.reportTitle = " Accounts Receipt";
                        this.secondParameter = strFromDate + " to" + strToDate;
                        InitialiseLabels(rpt1);
                        //InitialiseParameterLabels(rpt1, "Food Item List");
                        rpt1.SetDataSource(accmSc.GetBillInformation("ReceiptAc", strFromDate, strToDate).ToList());
                        crystalReportViewer1.ReportSource = rpt1;
                        ShowReport(rpt1, false, "Accounts Receipt" + "");
                    }
                    break;
                case ViewerSelector.ForwadedManualBill:
                    List<Billling> objForwadeds = accmSc.GetManualBillInformation("Forwaded", strFromDate, strToDate, Utility.UserId.ToString()).ToList();
                    if (objForwadeds.Count > 0)
                    {
                        rptBillForwaded rptBill = new rptBillForwaded();
                        rpt1 = (ReportDocument)rptBill;
                        this.reportTitle = "Forwaded Bill Information";
                        this.secondParameter = strFromDate + " to" + strToDate;
                        InitialiseLabels(rpt1);
                        //InitialiseParameterLabels(rpt1, "Food Item List");
                        rpt1.SetDataSource(accmSc.GetManualBillInformation("Forwaded", strFromDate, strToDate, Utility.UserId.ToString()).ToList());
                        crystalReportViewer1.ReportSource = rpt1;
                        ShowReport(rpt1, false, "Forwaded Bill Information" + "");
                    }
                    break;

                case ViewerSelector.PaymentStatus: //strStoreType, string fDate, string tDate, string strCall
                    List<Billling> objPaymentStatus = accmSc.GetPaymentDetails(strStore, strFromDate, strToDate, strCall).ToList();
                    if (objPaymentStatus.Count > 0)
                    {
                        rptPaymentStatus rptBill = new rptPaymentStatus();
                        rpt1 = (ReportDocument)rptBill;
                        this.reportTitle = "Payment GRN Wise Status ";
                        this.secondParameter = strFromDate + " to" + strToDate;
                        InitialiseLabels(rpt1);
                        //InitialiseParameterLabels(rpt1, "Food Item List");
                        rpt1.SetDataSource(accmSc.GetPaymentDetails(strStore, strFromDate, strToDate, strCall).ToList());
                        crystalReportViewer1.ReportSource = rpt1;
                        ShowReport(rpt1, false, "Payment GRN Wise Status" + "");
                    }
                    break;

                case ViewerSelector.ForwadedPharManualBill:
                    List<Billling> objForwadedphars = accmSc.GetManualBillInformation("ForwadedPhar", strFromDate, strToDate, Utility.UserId.ToString()).ToList();
                    if (objForwadedphars.Count > 0)
                    {
                        rptBillForwaded rptBill = new rptBillForwaded();
                        rpt1 = (ReportDocument)rptBill;
                        this.reportTitle = "Forwaded Pharmacy Bill Information";
                        this.secondParameter = strFromDate + " to" + strToDate;
                        InitialiseLabels(rpt1);
                        //InitialiseParameterLabels(rpt1, "Food Item List");
                        rpt1.SetDataSource(accmSc.GetManualBillInformation("ForwadedPhar", strFromDate, strToDate, Utility.UserId.ToString()).ToList());
                        crystalReportViewer1.ReportSource = rpt1;
                        ShowReport(rpt1, false, "Forwaded Pharmacy Bill Information" + "");
                    }
                    break;


                case ViewerSelector.Forwaded:
                    List<Billling> objForwaded = accmSc.GetBillInformation("Forwaded", strFromDate, strToDate).ToList();
                    if (objForwaded.Count > 0)
                    {
                        rptBillForwaded rptBill = new rptBillForwaded();
                        rpt1 = (ReportDocument)rptBill;
                        this.reportTitle = "Forwaded Bill Information";
                        this.secondParameter = strFromDate + " to" + strToDate;
                        InitialiseLabels(rpt1);
                        //InitialiseParameterLabels(rpt1, "Food Item List");
                        rpt1.SetDataSource(accmSc.GetBillInformation("Forwaded", strFromDate, strToDate).ToList());
                        crystalReportViewer1.ReportSource = rpt1;
                        ShowReport(rpt1, false, "Forwaded Bill Information" + "");
                    }
                    break;

                case ViewerSelector.ForwadedPhar:
                    List<Billling> objForwadedphar = accmSc.GetBillInformation("ForwadedPhar", strFromDate, strToDate).ToList();
                    if (objForwadedphar.Count > 0)
                    {
                        rptBillForwaded rptBill = new rptBillForwaded();
                        rpt1 = (ReportDocument)rptBill;
                        this.reportTitle = "Forwaded Pharmacy Bill Information";
                        this.secondParameter = strFromDate + " to" + strToDate;
                        InitialiseLabels(rpt1);
                        //InitialiseParameterLabels(rpt1, "Food Item List");
                        rpt1.SetDataSource(accmSc.GetBillInformation("ForwadedPhar", strFromDate, strToDate).ToList());
                        crystalReportViewer1.ReportSource = rpt1;
                        ShowReport(rpt1, false, "Forwaded Pharmacy Bill Information" + "");
                    }
                    break;


                case ViewerSelector.vReturn:
                    List<Billling> objReturn = accmSc.GetBillInformation("Return", strFromDate, strToDate).ToList();
                    if (objReturn.Count > 0)
                    {
                        rptBillReturn rptBill = new rptBillReturn();
                        rpt1 = (ReportDocument)rptBill;
                        this.reportTitle = "Return Bill Information";
                        this.secondParameter = strFromDate + " to" + strToDate;
                        InitialiseLabels(rpt1);
                        //InitialiseParameterLabels(rpt1, "Food Item List");
                        rpt1.SetDataSource(accmSc.GetBillInformation("Return", strFromDate, strToDate).ToList());
                        crystalReportViewer1.ReportSource = rpt1;
                        ShowReport(rpt1, false, "Return Bill Information" + "");
                    }
                    break;
                case ViewerSelector.vReturnPha:
                    List<Billling> objReturnPha = accmSc.GetBillInformation("ReturnPha", strFromDate, strToDate).ToList();
                    if (objReturnPha.Count > 0)
                    {
                        rptBillReturn rptBill = new rptBillReturn();
                        rpt1 = (ReportDocument)rptBill;
                        this.reportTitle = "Return Bill Information";
                        this.secondParameter = strFromDate + " to" + strToDate;
                        InitialiseLabels(rpt1);
                        //InitialiseParameterLabels(rpt1, "Food Item List");
                        rpt1.SetDataSource(accmSc.GetBillInformation("ReturnPha", strFromDate, strToDate).ToList());
                        crystalReportViewer1.ReportSource = rpt1;
                        ShowReport(rpt1, false, "Return Bill Information" + "");
                    }
                    break;
                case ViewerSelector.SupplierDueList:
                    List<Billling> objSupplier = accmSc.GetSupplierDueList("Due", strFromDate, strToDate).ToList();
                    if (objSupplier.Count > 0)
                    {
                        if (intBE == 1)
                        {
                            rptSupplierDueBangla rptBill = new rptSupplierDueBangla();
                            rpt1 = (ReportDocument)rptBill;
                            this.reportTitle = strBanglaHeding;
                        }
                        else
                        {
                            rptSupplierDueEnglish rptBill = new rptSupplierDueEnglish();
                            rpt1 = (ReportDocument)rptBill;
                            this.reportTitle = "Supplier Due List";
                        }
                       
                        this.secondParameter = strFromDate + " to " + strToDate ;
                        InitialiseLabels(rpt1);
                        //InitialiseParameterLabels(rpt1, "Food Item List");
                        rpt1.SetDataSource(accmSc.GetSupplierDueList("Due", strFromDate, strToDate).ToList());
                        crystalReportViewer1.ReportSource = rpt1;
                        ShowReport(rpt1, false, "" + "");
                    }
                    break;

                case ViewerSelector.DebitVoucher:
                    List<Billling> objDebit = accmSc.GetSupplierDueList(strCall, Where, "").ToList();
                    if (objDebit.Count > 0)
                    {
                        long lngAmount = 0;
                        foreach(Billling objbill in objDebit)
                        {
                            lngAmount = Convert.ToInt64(objbill.BillAmount);
                        }

                        rptDebitVoucher rptBill = new rptDebitVoucher();
                        rpt1 = (ReportDocument)rptBill;
                        this.reportTitle = "";

                        this.secondParameter = strFromDate + " to " + strToDate;
                        InitialiseLabels(rpt1);
                        //InitialiseParameterLabels(rpt1, "Food Item List");
                        string inwords = "";
                        inwords = InwordBangla.NumberToBangla(lngAmount);
                        rpt1.SetDataSource(accmSc.GetSupplierDueList(strCall, Where, "").ToList());
                        crystalReportViewer1.ReportSource = rpt1;
                        rpt1.SetParameterValue("Inword", inwords);
                        ShowReport(rpt1, false, "" + "");
                    }
                    break;

                case ViewerSelector.Bill:
                    List<Billling> objBillVoucher = accmSc.GetSupplierDueList("Bill", strFromDate , strToDate).ToList();
                    if (objBillVoucher.Count > 0)
                    {

                        rptSupplyBillReceipt rptBill = new rptSupplyBillReceipt();
                        rpt1 = (ReportDocument)rptBill;
                        this.reportTitle = "";

                        this.secondParameter = strFromDate + " to " + strToDate;
                        InitialiseLabels(rpt1);
                        //InitialiseParameterLabels(rpt1, "Food Item List");
                        //string inwords = "";
                        //inwords = InwordBangla.NumberToBangla(lngAmount);
                        rpt1.SetDataSource(accmSc.GetSupplierDueList("Bill", strFromDate, strToDate).ToList());
                        crystalReportViewer1.ReportSource = rpt1;
                        //rpt1.SetParameterValue("Inword", inwords);
                        ShowReport(rpt1, false, "" + "");
                    }
                    break;


                case ViewerSelector.SupplierDetails:
                    if (intProcess == 0)
                    {
                        if (intSelection == 0)
                        {
                            List<Billling> objDetails = accmSc.GetBiiList(strSupplierCode, strFromDate, strToDate, "9").ToList();
                            if (objDetails.Count > 0)
                            {
                                rptSupplierDetails rptBill = new rptSupplierDetails();
                                rpt1 = (ReportDocument)rptBill;
                                this.reportTitle = "Payment Slip";
                                //this.secondParameter = strFromDate + " to " + strToDate;
                                this.secondParameter = "";
                                InitialiseLabels(rpt1);
                                //InitialiseParameterLabels(rpt1, "Food Item List");
                                rpt1.SetDataSource(accmSc.GetBiiList(strSupplierCode, strFromDate, strToDate, "9").ToList());
                                crystalReportViewer1.ReportSource = rpt1;
                                ShowReport(rpt1, false, "Payment Slip" + "");
                            }
                        }
                        else
                        {
                            List<Billling> objDetails = accmSc.GetBiiList(strSupplierCode, strFromDate, strToDate, "9.1").ToList();
                            if (objDetails.Count > 0)
                            {
                                rptSupplierDetails rptBill = new rptSupplierDetails();
                                rpt1 = (ReportDocument)rptBill;
                                this.reportTitle = "Payment Slip";
                                //this.secondParameter = strFromDate + " to " + strToDate;
                                this.secondParameter = "";
                                InitialiseLabels(rpt1);
                                //InitialiseParameterLabels(rpt1, "Food Item List");
                                rpt1.SetDataSource(accmSc.GetBiiList(strSupplierCode, strFromDate, strToDate, "9.1").ToList());
                                crystalReportViewer1.ReportSource = rpt1;
                                ShowReport(rpt1, false, "Payment Slip" + "");
                            }
                        }
                    }
                    else
                    {
                        if (intSelection == 0)
                        {
                            List<Billling> objDetails = accmSc.GetBiiList(Where, strFromDate, strToDate, "23").ToList();
                            if (objDetails.Count > 0)
                            {
                                rptSupplierDetails rptBill = new rptSupplierDetails();
                                rpt1 = (ReportDocument)rptBill;
                                this.reportTitle = "Payment Slip";
                                //this.secondParameter = strFromDate + " to " + strToDate;
                                this.secondParameter = "";
                                InitialiseLabels(rpt1);
                                //InitialiseParameterLabels(rpt1, "Food Item List");
                                rpt1.SetDataSource(accmSc.GetBiiList(Where, strFromDate, strToDate, "23").ToList());
                                crystalReportViewer1.ReportSource = rpt1;
                                ShowReport(rpt1, false, "Payment Slip" + "");
                            }
                        }
                        else
                        {
                            List<Billling> objDetails = accmSc.GetBiiList(Where, strFromDate, strToDate, "24").ToList();
                            if (objDetails.Count > 0)
                            {
                                rptSupplierDetails rptBill = new rptSupplierDetails();
                                rpt1 = (ReportDocument)rptBill;
                                this.reportTitle = "Payment Slip";
                                //this.secondParameter = strFromDate + " to " + strToDate;
                                this.secondParameter = "";
                                InitialiseLabels(rpt1);
                                //InitialiseParameterLabels(rpt1, "Food Item List");
                                rpt1.SetDataSource(accmSc.GetBiiList(Where, strFromDate, strToDate, "24").ToList());
                                crystalReportViewer1.ReportSource = rpt1;
                                ShowReport(rpt1, false, "Payment Slip" + "");
                            }
                        }


                    }



                    break;







                case ViewerSelector.BillReceiptList:
                    List<Billling> objDBiilReceipt = accmSc.GetBillReceiptList("2", Where,"","").ToList();
                    if (objDBiilReceipt.Count > 0)
                    {
                        rptBillReceiptList rptBill = new rptBillReceiptList();
                        rpt1 = (ReportDocument)rptBill;
                        this.reportTitle = "Bill  Receipt List";
                        this.secondParameter = "";
                        InitialiseLabels(rpt1);
                        //InitialiseParameterLabels(rpt1, "Food Item List");
                        rpt1.SetDataSource(accmSc.GetBillReceiptList("2", Where,"","").ToList());
                        crystalReportViewer1.ReportSource = rpt1;
                        ShowReport(rpt1, false, "Bill  Receipt List" + "");
                    }
                    break;

                case ViewerSelector.PoBillReceiptList:
                    List<Billling> objDBiill;
                    if (intSelection ==0)
                    {

                        objDBiill = accmSc.GetPoDetailsforBill("Inv",strFromDate, strToDate).ToList();
                    }
                    else
                    {
                        objDBiill = accmSc.GetPoDetailsforBill("Pha",strFromDate, strToDate).ToList();
                    }

                    if (objDBiill.Count > 0)
                    {
                        rptPoRceiptList rptBill = new rptPoRceiptList();
                        rpt1 = (ReportDocument)rptBill;
                        this.reportTitle = "Po Receipt List";
                        this.secondParameter = "";
                        InitialiseLabels(rpt1);
                        //InitialiseParameterLabels(rpt1, "Food Item List");
                        //rpt1.SetDataSource(accmSc.GetBillReceiptList("2", Where, "", "").ToList());

                        if (intSelection == 0)
                        {
                            
                            rpt1.SetDataSource(accmSc.GetPoDetailsforBill("Inv",strFromDate, strToDate).ToList());
                        }
                        else
                        {
                            rpt1.SetDataSource(accmSc.GetPoDetailsforBill("Pha",strFromDate, strToDate).ToList());
                        }


                        crystalReportViewer1.ReportSource = rpt1;
                        ShowReport(rpt1, false, "Po Receipt List" + "");
                    }
                    break;
                    
            }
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













    }
}
