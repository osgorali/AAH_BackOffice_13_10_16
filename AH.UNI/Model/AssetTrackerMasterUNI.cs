using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AH.Shared.MODEL;
using AH.INVMS.MODEL;

namespace AH.UNI.Model
{
    public class AssetTrackerMasterUNI
    {
        public MaterialReceive MaterialReceive { set; get; }
        public ItemMasterUNI ItemMasterUNI { set; get; }
        public string SerialNo { set; get; }
        public string ServiceProviderID { set; get; }
        public string WarrantyUpto { set; get; }
        public string ExpireDate { set; get; }
        public EntryParameter EntryParameter { set; get; }
    }
}
