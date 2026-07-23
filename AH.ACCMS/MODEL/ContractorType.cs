using AH.Shared.MODEL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AH.ACCMS.MODEL
{
    public class ContractorType
    {
       
        public string ContractorTypeCode { set; get; }
        public string TypeNameEng { set; get; }
        public string TypeNameBangla { set; get; }
        public string SupplierCode { set; get; }
        public string SupplierName { set; get; }
        public int intSuppType { set; get; }
        public double dblFrange { set; get; }
        public double dblTrange { set; get; }
        public double dblVatPercenatge { set; get; }
        public double dbTaxlPercenatge { set; get; }
        public int Module { set; get; }
        public EntryParameter EntryParameter { set; get; }
    }





}
