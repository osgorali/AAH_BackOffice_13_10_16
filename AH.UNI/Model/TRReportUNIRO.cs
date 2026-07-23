using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AH.UNI.Model
{
    public class TRReportUNIRO
    {
        public string TRID { set; get; }
        public string DepartmentID { set; get; }
        public string DEPARTMENTNAME { set; get; }
        public string DEPTUNITID { set; get; }
        public string DEPTUNITNAME { set; get; }
        public string PRIORITY_TYPE { set; get; }
        public string PriorityName { set; get; }
        public string ItemID { set; get; }
        public string ItemName { set; get; }
        public string UnitID { set; get; }
        public string UnitName { set; get; }
        public string CompanyID { set; get; }
        public string CompanyName { set; get; }
        public string GroupID { set; get; }
        public string GroupName { set; get; }
        public string BrandID { set; get; }
        public string BrandName { set; get; }
        public string ModelID { set; get; }
        public string ModelName { set; get; }
        public string FromstoreID { set; get; }
        public string FromstoreName { set; get; }
        public string ToStoreID { set; get; }
        public string ToStoreName { set; get; }
        public DateTime RequisitionDate { set; get; }
        public float ReqQty { set; get; }
        public float RemQty { set; get; }
        public float STOCK { set; get; }
        public string ReqByName { set; get; }
        public string Remarks { set; get; }
        public string EmpID { get; set; }
    }
}
