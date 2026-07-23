using AH.Shared.MODEL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AH.ATMS.MODEL
{
    public class CommonProperty
    {

        public string Categorycode { get; set; }
        public string Categoryname { get; set; }
        public string CostCenterID { get; set; }
        public string CostcenterName { get; set; }
        public string DepartmentID { get;set; }
        public string DepartmentTitle { get; set; }
        public string NurseStationID { get; set; }
        public string NurseStationTitle { get; set; }


        public EntryParameter EntryParameter { get; set; }

    }
}
