using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AH.Shared.MODEL;

namespace AH.ACCMS.MODEL
{
    public class Bank
    {
        public int BANK_ID { set; get; }
        public string BANK_NAME { set; get; }
        public string ACC_NO { set; get; }
        public int  ACTIVE { set; get; }        
        public string BRANCH { set; get; }
        public string ROUTING_NO { set; get; }

       
    }
}
