using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AH.Shared.MODEL;
namespace AH.ACCMS.MODEL
{
    public class ChequeBankAdvice
    {
      


        public string LEDGERNO { set; get; }
        public string PARTY_NAME { set; get; }
        public string CHQ_NO { set; get; }
        public DateTime CHEQ_DATE { set; get; }
        public Double CHEQ_AMOUNT { set; get; }
        public DateTime entry_Date { set; get; }
        public string SIGNBY { set; get; }
        public string ALLOTMENTBY { set; get; }
        public string REMARKS { set; get; }
        public string PAYMENTTYPE { set; get; }
        public string trnsNo { set; get; }
        public string Tns_Type { set; get; }
        public DateTime trns_Date { set; get; }
        public DateTime VALIDTILL { set; get; }
        public string BANK_ID { set; get; }
        public string BANK_NAME { set; get; }
        public string ROUTING_NO { set; get; }
        public string ACC_NO  { set; get; }
         public string COMP_BANK_ACC_NO  { set; get; }

        public string BEF_NAME { set; get; }
        public string BRANCH { set; get; }
        

        

    
    }
}
