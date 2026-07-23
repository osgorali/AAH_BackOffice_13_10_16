using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AH.UNI.Model
{
    public class TRIssueReportUNIRO
    {
        public string TrrId { set; get; }
        public string FromStoreID { set; get; }
        public string FromStoreTitle { set; get; }
        public string ToStoreID { set; get; }
        public string ToStoreName { set; get; }
        public string TRID { set; get; }   
        public string ItemGroup { set; get; }
        public string ItemType { set; get; }
        public string ItemUnit { set; get; }
        public string ItemName { set; get; }
        public string ItemCompany { set; get; }
        public string ItemBrand { set; get; }
        public string ItemModel { set; get; }
        public float ReqQty { set; get; }
        public float TRRQty { set; get; }
        public float Qty_Over_Pres { set; get; }
        public float Urate { set; get; }
        public float SalesRate { set; get; }
        public float Vat { set; get; }
        public float Disc { set; get; }
        public string EntryBy { set; get; }
        public string ENTRY_BY_NAME { set; get; }
        public string Remarks { set; get; }
        public DateTime EntryDate { set; get; }
    }
}
