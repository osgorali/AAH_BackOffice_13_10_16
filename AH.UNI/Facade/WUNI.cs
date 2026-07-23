using AH.INVMS.MODEL;
using AH.ORGMS.BLL;
using AH.UNI.BLL;
using AH.UNI.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;

namespace AH.UNI.Facade
{
    
    public class WUNI : IWUNI
    {
        public List<ConsumerInfoRO> GetConsRptSuBSTOREWISENew(string substore, string fromDate, string toDate)
        {
            return new UNIBLL().GetConsRptSuBSTOREWISENew(substore, fromDate, toDate);
        }
        public string get(string jStr) { return new BLL.BLL().get(jStr); }
        public string set(string jStr) { return new BLL.BLL().set(jStr); }
        public List<Substore> GetSubStoreStockUNI(string substore)
        {
            return new UNIBLL().GetSubStoreStockUNI(substore);
        }
        public Dictionary<string, string> GetDeptUnitDic(string DeptGrp, string deptid)
        {
            return new AdministrationSetupBLL().GetDeptUnitDic(DeptGrp, deptid);
        }
        public Dictionary<string, string> GetDepartmentsetupDic(string type, string deptgr)
        {
            return new AdministrationSetupBLL().GetDepartmentsetupDic(type, deptgr);
        }
        public Dictionary<string, string> GetDeptGroupDicByType(string type)
        {
            return new AdministrationSetupBLL().GetDeptGroupDicByType(type);
        }
        public Dictionary<string, string> GetWhAssDeptUnit(string deptgrp, string deptid, string unitid)
        {
            return new UNIBLL().GetWhAssDeptUnit(deptgrp, deptid, unitid);
        }
        public Dictionary<string, string> GetWhtypewise(string phr, string str)
        {
            return new UNIBLL().GetWhtypewise(phr, str);
        }
        public string SaveTransferRequisition(TransferRequisitionUNI otr)
        {
            return new UNIBLL().SaveTransferRequisition(otr);
        }
        public List<ItemIssueUNI> GetIssueDetDeptUnitWise(string deptid, string unitid)
        {
            return new UNIBLL().GetIssueDetDeptUnitWise(deptid, unitid);
        }
        public string SaveItemIssue(ItemIssueUNI oitems)
        {
            return new UNIBLL().SaveItemIssue(oitems);
        }
        public List<WarehouseDeptAssign> GetWhDeptAssign()
        {
            return new UNIBLL().GetWhDeptAssign();
        }
        public HrEmployeeMaster GetEmpMaster(string ID)
        {
            return new UNIBLL().GetEmpMaster(ID);
        }
        public List<CostCenter> GetCostCenterByIssueType(string issuetype)
        {
            return new UNIBLL().GetCostCenterByIssueType(issuetype);
        }
        public List<AccmsCostCategoryTreeview> GetAccmsCostcenterTreeview(string control, string Where, string Where1)
        {
            return new UNIBLL().GetAccmsCostcenterTreeview(control, Where, Where1);
        }
        public List<AssetTrackerMasterUNI> GetAssetTrackerSerialNo(string itemid)
        {
            return new UNIBLL().GetAssetTrackerSerialNo(itemid);
        }
        public List<ItemOrderUNI> GetItemDetailsBatch(string itemid, string drid, string substore)
        {
            return new UNIBLL().GetItemDetailsBatch(itemid, drid, substore);
        }
        public List<AccmsCostCategoryTreeview> GetAccmsCostcategoryTree(string control, string Where, string Where1)
        {
            return new UNIBLL().GetAccmsCostcategoryTree(control, Where, Where1);
        }
        public List<Majorgroup> GetStoreTypeofGroup()
        {
            return new UNIBLL().GetStoreTypeofGroup();
        }
        public List<IssueType> GetIssueType()
        {
            return new UNIBLL().GetIssueType();
        }
        public List<ItemIssueUNI> GetOPDIssueTrans(string issueid)
        {
            return new UNIBLL().GetOPDIssueTrans(issueid);
        }
        public string SaveItemIssueDept(ItemIssueUNI oitems)
        {
            return new UNIBLL().SaveItemIssueDept(oitems);
        }
        public List<ItemMasterUNI> GetItemStockBatchForCons(string storetype, string strid, string searchname, Int16 searchtype)
        {
            return new UNIBLL().GetItemStockBatchForCons(storetype, strid, searchname, searchtype);
        }
        public List<StoreTypeSCM> GetStoreType()
        {
            return new UNIBLL().GetStoreType();
        }
        public List<TransferRequisitionUNI> GetTRID(string store, string date)
        {
            return new UNIBLL().GetTRID(store, date);
        }
        public List<TransferRequisitionUNI> GetTRDetails(string trid)
        {
            return new UNIBLL().GetTRDetails(trid);
        }
        public List<MaterialReceiveUNI> GetItemDetBatchTransfer(string trid, string itemid, string storeid, string emp_id)
        {
            return new UNIBLL().GetItemDetBatchTransfer(trid, itemid, storeid, emp_id);
        }
        public string SaveTransferReceive(TransferReceiveUNI otr)
        {
            return new UNIBLL().SaveTransferReceive(otr);
        }
        public List<TransferRequisitionUNI> GetTRDetSearchStorewise(string strid)
        {
            return new UNIBLL().GetTRDetSearchStorewise(strid);
        }
        public List<StoreTypeSCM> GetStoreTypeTransferReqGMTQ()
        {
            return new UNIBLL().GetStoreTypeTransferReqGMTQ();
        }
        public List<PriorityTypeSCM> GetPriorityType()
        {
            return new UNIBLL().GetPriorityType();
        }
        public List<ItemMasterUNI> GetSubStoreForTransfer(string storeid, string searchname, Int16 searchtype)
        {
            return new UNIBLL().GetSubStoreForTransfer(storeid, searchname, searchtype);
        }
        public List<WarehouseConfig> GetLoadStoreByType(string type)
        {
            return new UNIBLL().GetLoadStoreByType(type);
        }
        public List<WarehouseConfig> GetWarehouseTypewise(string phr, string str)
        {
            return new UNIBLL().GetWarehouseTypewise(phr, str);
        }
        public List<StoreTypeSCM> GetStoreTypeGMAM()
        {
            return new UNIBLL().GetStoreTypeGMAM();
        }
        public List<ItemIssueUNI> GetIssueDetails(string issueid)
        {
            return new UNIBLL().GetIssueDetails(issueid);
        }
        public List<ItemMasterUNI> GetItemStockBatchSubstore(string storetype, string strid, string searchname, Int16 searchtype)
        {
            return new UNIBLL().GetItemStockBatchSubstore(storetype, strid, searchname, searchtype);
        }
        public List<TRReportUNIRO> GetTRreport(string trid)
        {
            return new UNIBLL().GetTRreport(trid);
        }
        public List<SalesReportUNIRO> GetSalesReport(string issueid)
        {
            return new UNIBLL().GetSalesReport(issueid);
        }
        public List<TRIssueReportUNIRO> GetTransferIssueReport(string trrid)
        {
            return new UNIBLL().GetTransferIssueReport(trrid);
        }
        public List<ConsumerInfo> GetConsumerEmpInfoUNI(string emp_id)
        {
            return new UNIBLL().GetConsumerEmpInfoUNI(emp_id);
        }
        public List<GroupDetails> GetGroupByMajorGrp(string strtype, string majorgrp)
        {
            return new UNIBLL().GetGroupByMajorGrp(strtype, majorgrp);
        }
        public List<Majorgroup> GetMajorGrpByStrtype(string strtype)
        {
            return new UNIBLL().GetMajorGrpByStrtype(strtype);
        }
        public List<Substore> GetSubStoreStock(string substore)
        {
            return new UNIBLL().GetSubStoreStock(substore);
        }
        public List<StockListRO> GetStockDetSubStoreWise(string substore)
        {
            return new UNIBLL().GetStockDetSubStoreWise(substore);
        }
        public List<ConsumerInfoRO> GetConsumRptSuBSTOREWISE(string substore, string fromDate, string toDate)
        {
            return new UNIBLL().GetConsumRptSuBSTOREWISE(substore, fromDate, toDate);
        }
        public List<TransferRequisitionUNI> GetTRDATE(string store)
        {
            return new UNIBLL().GetTRDATE(store);
        }
        public List<ItemMasterUNI> GetStockBatchForConsOLD(string storetype, string strid, string searchname, Int16 searchtype)
        {
            return new UNIBLL().GetStockBatchForConsOLD(storetype, strid, searchname, searchtype);
        }
        public List<TRIssueReportUNIRO> GetTRInTreeUNI()
        {
            return new UNIBLL().GetTRInTreeUNI();
        }
    }
}
