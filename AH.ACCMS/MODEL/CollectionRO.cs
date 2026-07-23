using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AH.ACCMS.MODEL
{
   public class CollectionRO
    {
       public string Lname { set; get; }
       public string Lcode { set; get; }
       public string CodeAllocation { set; get; }
       public string RefNo { set; get; }
       public DateTime voucherdate { set; get; }
       public string moduleRefNo { set; get; }
       public int  voucherType { set; get; }
       public double NetAmount { set; get; }


       public string HCN { get; set; }
       public string Name { get; set; }
       public string MrNo { get; set; }
       public string TestMainTitle { get; set; }
       public string TestDetId { get; set; }
       public string TestDetTitle { get; set; }
       public string UserID { get; set; }
       public string UserName { get; set; }
       public double NoofMr { get; set; }

       public double opdAmnt { get; set; }
       public double MedAmnt { get; set; }
       public double pharAmnt { get; set; }
       public double Diagamnt { get; set; }
       public double Emeramnt { get; set; }
       public double FoodAmnt { get; set; }
       public double TestFee { get; set; }

       public double freequency { get; set; }

       public double IPDAmnt { get; set; }

       



    }
}
