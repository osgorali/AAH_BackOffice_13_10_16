using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AH.Shared.MODEL;



namespace AH.Common.Model
{
    public class InvItemOrderMethod
    {
        public string Batch { set; get; }
        public string MRRID { set; get; }
        public string Itemid { set; get; }
        public string ItemName { set; get; }
        public double Urate { set; get; }
        public double VAT { set; get; }
        public double Discount { set; get; }
        public double StockQty { set; get; }
        public string UnitId { set; get; }
        public string CompID { set; get; }
        public string CompName { set; get; }
        public string GroupID { set; get; }
        public string PTypeID { set; get; }
        public string PTypeName { set; get; }
        public string BrandID { set; get; }
        public string BrandIDName { set; get; }
        public string ModelId { set; get; }
        public string ModelName { set; get; }
        public string MajorgrpID { set; get; }
        public string MajorgrpName { set; get; }
        public string strTypeID { set; get; }
        public string strTypeTitle { set; get; }
        public string WTypeID { set; get; }
        public string WTypeTitle { set; get; }
        public string GroupName { set; get; }
        public string UnitID { set; get; }
        public string UnitName { set; get; }
        public string BedTypeId { set; get; }
        public string BedID { set; get; }
        public string IssueDetails { set; get; }
        public double dblnetAmount { set; get; }
        public EntryParameter EntryParameter { get; set; }

    }

    public class InvItemIssueMethod
    {

        public string WarehouseTypeID { set; get; }
        public string RegID { set; get; }
        public DateTime IssueDate { set; get; }
        public string HCN { set; get; }
        public string DepartmentID { set; get; }
        public string UnitId { set; get; }
        public string WardID { set; get; }
        public string RoomID { set; get; }
        public string BedType { set; get; }

        public string BedID { set; get; }
        public string IssueDetails { set; get; }
        public double dblnetAmount { set; get; }
        public EntryParameter EntryParameter { get; set; }


    }
    
    public class InvWarehouseConfig
    {
        public string Whid { set; get; }
        public string WhName { set; get; }
        public EntryParameter EntryParameter { get; set; }

    }

    public class CurrentPatient
    {
        public string RegNo { set; get; }
        public string Name { set; get; }
        public string HCNNO { set; get; }
        public EntryParameter EntryParameter { get; set; }

    }

    public class InvDrugIssueMethod
    {

        public string ID { set; get; }
        public string BatchID { set; get; }
        public string ConsumptionID { set; get; }
        public string ConsumptionHeadID { set; get; }
        public string RegID { set; get; }
        public string DRID { set; get; }
        public string NurseDemandRequisition { set; get; }
        // public CostCategoryTreeview CostCategoryTreeview { set; get; }
        public string CategoryID { set; get; }
        public string CostCenterID { set; get; }
        public string TransactionType { set; get; }
        public string DepartmentID { set; get; }

        public string IssueType { set; get; }
        public string ReceivedBy { set; get; }
        public string Remarks { set; get; }
        public string HCN { set; get; }
        public string TicketNo { set; get; }
        public string IssueString { set; get; }
        public string Staff { set; get; }
        public string Doctor { set; get; }
        public string DrugMaster { set; get; }
        public double IssueQty { set; get; }
        public double ReturnQty { set; get; }
        public double CompareQty { set; get; }
        public OPDPayment PharmacyPayment { set; get; }
        //public Department Department { set; get; }
        //public DepartmentUnit DepartmentUnit { set; get; }
        //public EmployeeMaster EmployeeMaster { set; get; }
        public string EmployeeID { set; get; }
        public DateTime IssueDate { set; get; }
        public string Warehouse { set; get; }
        public string Pharmacy { set; get; }
        public string PurchaseOrder { set; get; }
        public string UnitId { set; get; }
        public string UnitName { set; get; }
        public string WarehouseId { set; get; }

        public string BedID { set; get; }

        public string WardID { set; get; }
        public string RoomID { set; get; }
        public string BedType { set; get; }
        public string IssueDetails { set; get; }

        //public string UnitId { set; get; }
        public string PurposeID { set; get; }
        public double DeptAmount { set; get; }
        public double Discount { set; get; }
        public double NetAmount { set; get; }
        public string PaymentType { set; get; }
        public string PaymentString { set; get; }
        public string UnitsId { set; get; }
        public double VAT { set; get; }


        public EntryParameter EntryParameter { set; get; }

    }


    public class InvDrugMasterMethod
    {


        public double CalculatedQty { get; set; }
        public double Discount { get; set; }
        public string DrugCompanyId { get; set; }
        public string DrugCompanyName { get; set; }
        public string DrugDoseString { get; set; }
        public string DrugGroupID { get; set; }
        public string DrugGroupName { set; get; }
        public string DrugGroupNameBangla { set; get; }
        public string DrugPackTypeId { get; set; }
        public string DrugPackTypeName { get; set; }
        public string DrugPackTypeNameBangla { get; set; }
        public string DrugUnitID { get; set; }
        public string DrugUnitsName { get; set; }
        public EntryParameter EntryParameter { get; set; }
        public string ID { get; set; }
        public string Name { get; set; }
        public string NameBeng { get; set; }
        public double NetAmount { get; set; }
        public string PharmacyName { get; set; }
        public int Priority { get; set; }
        public string PropertiesString { get; set; }
        public double Rackrate { get; set; }
        public double RemainingQty { get; set; }
        public string Remarks { get; set; }
        public int ReorderQty { get; set; }
        public string ReorderQuantity { get; set; }
        public int SerialPriority { get; set; }
        public double Slrate { get; set; }
        public double StockQty { get; set; }
        public double TotalQty { get; set; }
        public double Urate { get; set; }
        public double VAT { get; set; }
        public string UnitsNameBangla { get; set; }


    }


    public class DepHRM
    {


        public string DepartmentGroupTitle { get; set; }
        public string DepartmentGroupID { get; set; }
        public string DepartmentID { get; set; }
        public string DepartmentTitle { get; set; }
        public EntryParameter EntryParameter { get; set; }



    }

  


    


}
