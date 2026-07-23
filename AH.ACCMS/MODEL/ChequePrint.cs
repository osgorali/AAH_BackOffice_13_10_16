using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AH.Shared.MODEL;
namespace AH.ACCMS.MODEL
{
    public class ChequePrint
    {
        public string SL  {set; get; }
        public string Chdate {set; get; }
        public string Payee { set; get; }
        public string Cheque_Amount { set; get; }
        public string Cheque_No { set; get; }
        public string Taka {set; get; }
        public string Bank_Name { set; get; }
        public string Payment_Type {set; get; }
        public int Print_Status {set; get;}
        public string s { set; get; }
        public string ACC_NO { set; get; }


        public string cp_LedgerNo { set; get; }
        public string cp_Party_Name { set; get; }
      //  public string cp_ChequeNo { set; get; }
        public DateTime cp_ChequeDate { set; get; }
        public Double cp_Amount { set; get; }
        public DateTime cp_Entrydate { set; get; }
        public string cp_SignBy { set; get; }
        public string cp_AllotmentBy { set; get; }
        public string cp_Remarks { set; get; }
        public string cp_Payment_Type { set; get; }
        public string cp_trnsNo { set; get; }
        public string cp_Tns_Type { set; get; }
        public DateTime cp_trns_Date { set; get; }
        public DateTime cp_ValidTill { set; get; }
        public string BankID { set; get; }

        public string ROUTING_NO { set; get; }

        public string Note { set; get; }

    
    }
}
