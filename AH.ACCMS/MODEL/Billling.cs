using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AH.Shared.MODEL;

namespace AH.ACCMS.MODEL
{
    public class Billling
    {
        public int AlotQty { get; set; }
        public int IssueQty { get; set; }
        public int ApronQty { get; set; }
        public int BlazerQty { get; set; }
        public int CapQty { get; set; }
        public int PantQty { get; set; }
        public int ScrubSuitQty { get; set; }
        public int ShirtQty { get; set; }
        public int ShoeQty { get; set; }
        public int ScoksQty { get; set; }
        public int TieQty { get; set; }

        public int WinterZaketQty { get; set; }
       
        public string stroreType { set; get; }
        public string stroreTypeTitle { set; get; }
        public string PoNo { set; get; }
        public string GmrNo { set; get; }
        public string bname { set; get; }
        public string suppType { set; get; }
        public string VendorName { set; get; }
        public string VendorId { set; get; }
        public string paymentno { set; get; }
        public string contactno { set; get; }
        public string hisaberkath { set; get; }
        public string strCommnets { set; get; }
        public string BillNumber { set; get; }
        public string BillDate { set; get; }
        public string GmrDate { set; get; }
        public string PoDate { set; get; }
        public string InvoiceDate { set; get; }
        public double BillAmount { set; get; }
        public double grand_total { set; get; }
        
        public string FwtoAc { set; get; }
        public string ForwardBy { set; get; }
        public string BillUniqueKey { set; get; }
        public int intApproved { set; get; }
        public int intstatus { set; get; }
        public int intReceivedStatus { set; get; }
        public string strReceivedStatus { set; get; }
        public string strReceiveddate { set; get; }
        public string strReturndate { set; get; }
        public string strReturnBackdate { set; get; }
        public int intVatInclusive { set; get; }
        public int intTaxInclusive { set; get; }
        public int intPaymentStatus { set; get; }

        public double dblTaxPer { set; get; }
        public double dblTaxAmount { set; get; }
        public double dblVatPer { set; get; }
        public double dblVatAmount { set; get; }
        public double dblNetAmount { set; get; }
        public double dblBillAmount { set; get; }
        public double dblPurchaseAmount { set; get; }
        public double dblCertifyAmnt { set; get; }
        public EntryParameter EntryParameter { set; get; }
         public double over_90 { set; get; }
         public double over_60 { set; get; }
         public double over_45 { set; get; }
        public double over_30 { set; get; }
        public double currents { set; get; }
        public string bill_status { set; get; }
        public string prepare_by { set; get; }
        public string checked_by { set; get; }
        public string gm_aprove_by { set; get; }
        public string hod_approve_by { set; get; }
        public string other_remarks { set; get; }
        public string PAYMENT_DATE { set; get; }
       

    }
}
