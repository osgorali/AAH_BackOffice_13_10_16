using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AH.Shared.MODEL;
namespace AH.ACCMS.MODEL
{
    public class ChequeRegisterDetailsPrint
    {
      


        public string cp_LedgerNo { set; get; }
        public string cp_Party_Name { set; get; }
        public string cp_ChequeNo { set; get; }
        public DateTime cp_ChequeDate { set; get; }
        public Double cp_Amount { set; get; }
        public DateTime cp_Entrydate { set; get; }
        public string cp_SignBy { set; get; }
        public string cp_AllotmentBy { set; get; }
        public string cp_Remarks { set; get; }
        public string PAYMENTTYPE { set; get; }
        public string cp_trnsNo { set; get; }
        public string cp_Tns_Type { set; get; }
        public DateTime cp_trns_Date { set; get; }
        public DateTime cp_ValidTill { set; get; }
        public string BankID { set; get; }
        public string BANK_NAME { set; get; }
        public string ROUTING_NO { set; get; }
        public string ACC_No { set; get; }

        public string Cheque_No { set; get; }

        public string BEF_NAME { set; get; }
        public string BRANCH { set; get; }
        

        

    
    }
}
