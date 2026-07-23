using AH.INVMS.MODEL;
using AH.UNI.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;

namespace AH.UNI.Facade
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the interface name "IWUNI" in both code and config file together.
    [ServiceContract]
    public interface IWUNI
    {
        [OperationContract]
        List<ConsumerInfoRO> GetConsRptSuBSTOREWISENew(string substore, string fromDate, string toDate);
        [OperationContract]
        List<Substore> GetSubStoreStockUNI(string substore);
        [OperationContract]
        string get(string jStr);

        [OperationContract]
        string set(string jStr);
        [OperationContract]
        Dictionary<string, string> GetDeptUnitDic(string DeptGrp, string deptid);

        [OperationContract]
        Dictionary<string, string> GetDepartmentsetupDic(string type, string deptgr);

        [OperationContract]
        Dictionary<string, string> GetDeptGroupDicByType(string type);

        [OperationContract]
        Dictionary<string, string> GetWhAssDeptUnit(string deptgrp, string deptid, string unitid);

        [OperationContract]
        Dictionary<string, string> GetWhtypewise(string phr, string str);

        [OperationContract]
        string SaveTransferRequisition(TransferRequisitionUNI otr);

        [OperationContract]
        List<ItemIssueUNI> GetIssueDetDeptUnitWise(string deptid, string unitid);

        [OperationContract]
        string SaveItemIssue(ItemIssueUNI oitems);

        [OperationContract]
        List<WarehouseDeptAssign> GetWhDeptAssign();

        [OperationContract]
        HrEmployeeMaster GetEmpMaster(string ID);

        [OperationContract]
        List<CostCenter> GetCostCenterByIssueType(string issuetype);

        [OperationContract]
        List<AccmsCostCategoryTreeview> GetAccmsCostcenterTreeview(string control, string Where, string Where1);

        [OperationContract]
        List<AssetTrackerMasterUNI> GetAssetTrackerSerialNo(string itemid);

        [OperationContract]
        List<ItemOrderUNI> GetItemDetailsBatch(string itemid, string drid, string substore);

        [OperationContract]
        List<AccmsCostCategoryTreeview> GetAccmsCostcategoryTree(string control, string Where, string Where1);

        [OperationContract]
        List<Majorgroup> GetStoreTypeofGroup();

        [OperationContract]
        List<IssueType> GetIssueType();

        [OperationContract]
        List<ItemIssueUNI> GetOPDIssueTrans(string issueid);

        [OperationContract]
        string SaveItemIssueDept(ItemIssueUNI oitems);

        [OperationContract]
        List<ItemMasterUNI> GetItemStockBatchForCons(string storetype, string strid, string searchname, Int16 searchtype);

        [OperationContract]
        List<StoreTypeSCM> GetStoreType();

        [OperationContract]
        List<TransferRequisitionUNI> GetTRID(string store, string date);

        [OperationContract]
        List<TransferRequisitionUNI> GetTRDetails(string trid);

        [OperationContract]
        List<MaterialReceiveUNI> GetItemDetBatchTransfer(string trid, string itemid, string storeid, string emp_id);

        [OperationContract]
        string SaveTransferReceive(TransferReceiveUNI otr);

        [OperationContract]
        List<TransferRequisitionUNI> GetTRDetSearchStorewise(string strid);

        [OperationContract]
        List<StoreTypeSCM> GetStoreTypeTransferReqGMTQ();

        [OperationContract]
        List<PriorityTypeSCM> GetPriorityType();

        [OperationContract]
        List<ItemMasterUNI> GetSubStoreForTransfer(string storeid, string searchname, Int16 searchtype);

        [OperationContract]
        List<WarehouseConfig> GetLoadStoreByType(string type);

        [OperationContract]
        List<WarehouseConfig> GetWarehouseTypewise(string phr, string str);

        [OperationContract]
        List<StoreTypeSCM> GetStoreTypeGMAM();

        [OperationContract]
        List<ItemIssueUNI> GetIssueDetails(string issueid);

        [OperationContract]
        List<ItemMasterUNI> GetItemStockBatchSubstore(string storetype, string strid, string searchname, Int16 searchtype);

        [OperationContract]
        List<TRReportUNIRO> GetTRreport(string trid);

        [OperationContract]
        List<SalesReportUNIRO> GetSalesReport(string issueid);

        [OperationContract]
        List<TRIssueReportUNIRO> GetTransferIssueReport(string trrid);

        [OperationContract]
        List<ConsumerInfo> GetConsumerEmpInfoUNI(string emp_id);

        [OperationContract]
        List<GroupDetails> GetGroupByMajorGrp(string strtype, string majorgrp);

        [OperationContract]
        List<Majorgroup> GetMajorGrpByStrtype(string strtype);

        [OperationContract]
        List<Substore> GetSubStoreStock(string substore);

        [OperationContract]
        List<StockListRO> GetStockDetSubStoreWise(string substore);

        [OperationContract]
        List<ConsumerInfoRO> GetConsumRptSuBSTOREWISE(string substore, string fromDate, string toDate);

        [OperationContract]
        List<TransferRequisitionUNI> GetTRDATE(string store);

        [OperationContract]
        List<ItemMasterUNI> GetStockBatchForConsOLD(string storetype, string strid, string searchname, Int16 searchtype);

        [OperationContract]
        List<TRIssueReportUNIRO> GetTRInTreeUNI();
    }
}
