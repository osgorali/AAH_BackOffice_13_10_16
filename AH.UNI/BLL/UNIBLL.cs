using AH.INVMS.MODEL;
using AH.UNI.DAL;
using AH.UNI.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AH.UNI.BLL
{
    public class UNIBLL
    {
        public List<ConsumerInfoRO> GetConsRptSuBSTOREWISENew(string substore, string fromDate, string toDate)
        {
            return new UNIDAL().GetConsRptSuBSTOREWISENew(substore, fromDate, toDate);
        }
        public List<Substore> GetSubStoreStockUNI(string substore)
        {
            return new UNIDAL().GetSubStoreStockUNI(substore);
        }
        public Dictionary<string, string> GetWhAssDeptUnit(string deptgrp, string deptid, string unitid)
        {
            Dictionary<string, string> dgcom = new Dictionary<string, string>();
            foreach (WarehouseDeptAssign dg in new UNIDAL().GetWhAssDeptUnitwise(deptgrp, deptid, unitid))
            {
                dgcom.Add(dg.WarehouseConfig.Whid, dg.WarehouseConfig.WhName);
            }
            return dgcom;
        }
        public Dictionary<string, string> GetWhtypewise(string phr, string str)
        {
            Dictionary<string, string> dgcom = new Dictionary<string, string>();
            foreach (WarehouseConfig dg in new UNIDAL().GetWarehouseTypewise(phr, str))
            {
                dgcom.Add(dg.Whid, dg.WhName);
            }
            return dgcom;
        }

        public List<WarehouseConfig> GetWarehouseTypewise(string phr, string str)
        {
            return new UNIDAL().GetWarehouseTypewise(phr, str);
        }

        public string SaveTransferRequisition(TransferRequisitionUNI otr)
        {
            return new UNIDAL().SaveTransferRequisition(otr);
        }
        public List<ItemIssueUNI> GetIssueDetDeptUnitWise(string deptid, string unitid)
        {
            return new UNIDAL().GetIssueDetDeptUnitWise(deptid, unitid);
        }
        public string SaveItemIssue(ItemIssueUNI oitems)
        {
            return new UNIDAL().SaveItemIssue(oitems);
        }
        public List<WarehouseDeptAssign> GetWhDeptAssign()
        {
            return new UNIDAL().GetWhDeptAssign();
        }
        public HrEmployeeMaster GetEmpMaster(string ID)
        {
            return new UNIDAL().GetEmpMaster(ID);
        }
        public List<CostCenter> GetCostCenterByIssueType(string issuetype)
        {
            return new UNIDAL().GetCostCenterByIssueType(issuetype);
        }
        public List<AccmsCostCategoryTreeview> GetAccmsCostcenterTreeview(string control, string Where, string Where1)
        {
            return new UNIDAL().GetAccmsCostcenterTreeview(control, Where, Where1);
        }
        public List<AssetTrackerMasterUNI> GetAssetTrackerSerialNo(string itemid)
        {
            return new UNIDAL().GetAssetTrackerSerialNo(itemid);
        }
        public List<ItemOrderUNI> GetItemDetailsBatch(string itemid, string drid, string substore)
        {
            return new UNIDAL().GetItemDetailsBatch(itemid, drid, substore);
        }
        public List<AccmsCostCategoryTreeview> GetAccmsCostcategoryTree(string control, string Where, string Where1)
        {
            return new UNIDAL().GetAccmsCostcategoryTree(control, Where, Where1);
        }
        public List<Majorgroup> GetStoreTypeofGroup()
        {
            return new UNIDAL().GetStoreTypeofGroup();
        }
        public List<IssueType> GetIssueType()
        {
            return new UNIDAL().GetIssueType();
        }
        public List<ItemIssueUNI> GetOPDIssueTrans(string issueid)
        {
            return new UNIDAL().GetOPDIssueTrans(issueid);
        }
        public string SaveItemIssueDept(ItemIssueUNI oitems)
        {
            return new UNIDAL().SaveItemIssueDept(oitems);
        }
        public List<ItemMasterUNI> GetItemStockBatchForCons(string storetype, string strid, string searchname, Int16 searchtype)
        {
            return new UNIDAL().GetItemStockBatchForCons(storetype, strid, searchname, searchtype);
        }
        public List<StoreTypeSCM> GetStoreType()
        {
            return new UNIDAL().GetStoreType();
        }
        public List<TransferRequisitionUNI> GetTRID(string store, string date)
        {
            return new UNIDAL().GetTRID(store, date);
        }
        public List<TransferRequisitionUNI> GetTRDetails(string trid)
        {
            return new UNIDAL().GetTRDetails(trid);
        }
        public List<MaterialReceiveUNI> GetItemDetBatchTransfer(string trid, string itemid, string storeid, string emp_id)
        {
            return new UNIDAL().GetItemDetBatchTransfer(trid, itemid, storeid, emp_id);
        }
        public string SaveTransferReceive(TransferReceiveUNI otr)
        {
            return new UNIDAL().SaveTransferReceive(otr);
        }
        public List<TransferRequisitionUNI> GetTRDetSearchStorewise(string strid)
        {
            return new UNIDAL().GetTRDetSearchStorewise(strid);
        }
        public List<StoreTypeSCM> GetStoreTypeTransferReqGMTQ()
        {
            return new UNIDAL().GetStoreTypeTransferReqGMTQ();
        }
        public List<PriorityTypeSCM> GetPriorityType()
        {
            return new UNIDAL().GetPriorityType();
        }
        public List<ItemMasterUNI> GetSubStoreForTransfer(string storeid, string searchname, Int16 searchtype)
        {
            return new UNIDAL().GetSubStoreForTransfer(storeid, searchname, searchtype);
        }
        public List<WarehouseConfig> GetLoadStoreByType(string type)
        {
            return new UNIDAL().GetLoadStoreByType(type);
        }
        public List<StoreTypeSCM> GetStoreTypeGMAM()
        {
            return new UNIDAL().GetStoreTypeGMAM();
        }
        public List<ItemIssueUNI> GetIssueDetails(string issueid)
        {
            return new UNIDAL().GetIssueDetails(issueid);
        }
        public List<ItemMasterUNI> GetItemStockBatchSubstore(string storetype, string strid, string searchname, Int16 searchtype)
        {
            return new UNIDAL().GetItemStockBatchSubstore(storetype, strid, searchname, searchtype);
        }
        public List<TRReportUNIRO> GetTRreport(string trid)
        {
            return new UNIDAL().GetTRreport(trid);
        }
        public List<SalesReportUNIRO> GetSalesReport(string issueid)
        {
            return new UNIDAL().GetSalesReport(issueid);
        }
        public List<TRIssueReportUNIRO> GetTransferIssueReport(string trrid)
        {
            return new UNIDAL().GetTransferIssueReport(trrid);
        }
        public List<ConsumerInfo> GetConsumerEmpInfoUNI(string emp_id)
        {
            return new UNIDAL().GetConsumerEmpInfoUNI(emp_id);
        }
        public List<GroupDetails> GetGroupByMajorGrp(string strtype, string majorgrp)
        {
            return new UNIDAL().GetGroupByMajorGrp(strtype, majorgrp);
        }
        public List<Majorgroup> GetMajorGrpByStrtype(string strtype)
        {
            return new UNIDAL().GetMajorGrpByStrtype(strtype);
        }
        public List<Substore> GetSubStoreStock(string substore)
        {
            return new UNIDAL().GetSubStoreStock(substore);
        }
        public List<StockListRO> GetStockDetSubStoreWise(string substore)
        {
            return new UNIDAL().GetStockDetSubStoreWise(substore);
        }
        public List<ConsumerInfoRO> GetConsumRptSuBSTOREWISE(string substore, string fromDate, string toDate)
        {
            return new UNIDAL().GetConsumRptSuBSTOREWISE(substore, fromDate, toDate);
        }
        public List<TransferRequisitionUNI> GetTRDATE(string store)
        {
            return new UNIDAL().GetTRDATE(store);
        }
        public List<ItemMasterUNI> GetStockBatchForConsOLD(string storetype, string strid, string searchname, Int16 searchtype)
        {
            return new UNIDAL().GetStockBatchForConsOLD(storetype, strid, searchname, searchtype);
        }
        public List<TRIssueReportUNIRO> GetTRInTreeUNI()
        {
            return new UNIDAL().GetTRInTreeUNI();
        }
    }
}
