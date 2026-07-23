using AH.DUtility;
using AH.INVMS.MODEL;
using AH.OracleManager;
using AH.Shared.MODEL;
using AH.UNI.Model;
using Oracle.DataAccess.Client;
using Oracle.DataAccess.Types;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace AH.UNI.DAL
{
    public class UNIDAL
    {
        private string connString = Utility.GetConnectionString(Utility.Module.INVMS);
        private string connString4 = Utility.GetConnectionString(Utility.Module.HRMMIS);
        private string connString2 = Utility.GetConnectionString(Utility.Module.ACCMS);

        string packageName = string.Empty;
        #region GetConsumRptSuBSTOREWISENew
        public List<ConsumerInfoRO> GetConsRptSuBSTOREWISENew(string substore, string fromDate, string toDate)
        {
            string packageName = "PKG_UNIFORM.GETConsSuBSTrEWIS_UNINew";
            OracleParameter[] parameterList = new OracleParameter[] {
                new OracleParameter("Ref",OracleDbType.RefCursor,DBNull.Value,ParameterDirection.Output),
                new OracleParameter("SubStore",OracleDbType.Varchar2,5,substore,ParameterDirection.Input),
                new OracleParameter("fromDate",OracleDbType.Varchar2,10,fromDate,ParameterDirection.Input),
                new OracleParameter("toDate",OracleDbType.Varchar2,10,toDate,ParameterDirection.Input)
            };
            return GetConsRptSuBSTOREWISENew(packageName, parameterList);
        }
        private List<ConsumerInfoRO> GetConsRptSuBSTOREWISENew(string packageName, OracleParameter[] parameterList)
        {
            List<ConsumerInfoRO> ostock = new List<ConsumerInfoRO>();
            OracleDataReader rdr;
            rdr = DALHelper.ExecuteProcedure(connString, packageName, parameterList);
            while (rdr.Read())
            {
                ConsumerInfoRO oitm = new ConsumerInfoRO();
                oitm.WH_NAME = (string)rdr["WH_NAME"].ToString();
                oitm.TR_ID = (string)rdr["TR_ID"].ToString();
                oitm.TRR_ID = (string)rdr["TRR_ID"].ToString();
                oitm.EMP_ID = (string)rdr["EMP_ID"].ToString();
                oitm.EMP_Name = (string)rdr["EMP_NAME"].ToString();
                oitm.PROD_NAME = (string)rdr["item_name"].ToString();
                oitm.ISSUE_DATE = (string)rdr["ISSUE_DATE"].ToString();
                oitm.ISSUED_QUANTITY = (string)rdr["ISSUED_QUANTITY"].ToString();
                oitm.IS_CONSUMED = (string)rdr["IS_CONSUMED"].ToString();
                oitm.IS_REC_BY_EMP = (string)rdr["IS_REC_BY_EMP"].ToString();

                ostock.Add(oitm);
            }
            rdr.Close();
            return ostock;
        }
        #endregion


        #region GetSubStoreStockUni
        public List<Substore> GetSubStoreStockUNI(string substore)
        {
            string packageName = "PKG_INVENTORY_REPORT.GET_STKLST_SUBSTRE_UNI";
            OracleParameter[] parameterList = new OracleParameter[] {
                new OracleParameter("Ref",OracleDbType.RefCursor,DBNull.Value,ParameterDirection.Output),
                new OracleParameter("SubStore",OracleDbType.Varchar2,5,substore,ParameterDirection.Input)
            };
            return GetSubStoreStockUNI(packageName, parameterList);
        }

        private List<Substore> GetSubStoreStockUNI(string packageName, OracleParameter[] parameterList)
        {
            List<Substore> ostock = new List<Substore>();
            OracleDataReader rdr;
            rdr = DALHelper.ExecuteProcedure(connString, packageName, parameterList);
            while (rdr.Read())
            {
                Substore osub = new Substore();

                ItemMaster oitm = new ItemMaster();
                oitm.ID = (string)rdr["ItemID"];
                oitm.Name = (string)rdr["ItemName"];
                oitm.ConsUnitID = (string)rdr["ConsUnitID"];
                oitm.ConsUnitName = (string)rdr["ConsUnitName"];

                CompanySetup ocomp = new CompanySetup();
                ocomp.ID = (string)rdr["CompanyID"];
                ocomp.Name = (string)rdr["CompanyName"];
                oitm.Company = ocomp;

                GroupDetails ogrp = new GroupDetails();
                ogrp.ID = (string)rdr["GroupID"];
                ogrp.Name = (string)rdr["GroupName"];
                oitm.GroupDetails = ogrp;

                Units ounit = new Units();
                ounit.ID = (string)rdr["UnitID"];
                ounit.Name = (string)rdr["UnitName"];
                oitm.Units = ounit;

                PacketType opack = new PacketType();
                opack.ID = (string)rdr["TypeID"];
                opack.Name = (string)rdr["TypeName"];
                oitm.PacketType = opack;

                ModelSetup omodel = new ModelSetup();
                omodel.ID = (string)rdr["ModelID"];
                omodel.Name = (string)rdr["ModelName"];
                oitm.ModelSetup = omodel;

                BrandSetup obrand = new BrandSetup();
                obrand.ID = (string)rdr["BrandID"];
                obrand.Name = (string)rdr["BrandName"];
                oitm.BrandSetup = obrand;


                oitm.Urate = !rdr.IsDBNull(rdr.GetOrdinal("Rate")) ? Convert.ToSingle(rdr["Rate"]) : 0;
                oitm.VAT = !rdr.IsDBNull(rdr.GetOrdinal("Vat")) ? Convert.ToSingle(rdr["Vat"]) : 0;
                oitm.Discount = !rdr.IsDBNull(rdr.GetOrdinal("DISCOUNT")) ? Convert.ToSingle(rdr["DISCOUNT"]) : 0;
                oitm.purchaseStock = !rdr.IsDBNull(rdr.GetOrdinal("PurStock")) ? Convert.ToSingle(rdr["PurStock"]) : 0;
                oitm.ConsStock = !rdr.IsDBNull(rdr.GetOrdinal("CONSTOCK")) ? Convert.ToSingle(rdr["CONSTOCK"]) : 0;

                osub.ItemMaster = oitm;

                Warehouse owarehouse = new Warehouse();
                owarehouse.TypeID = (string)rdr["StoreID"];
                owarehouse.TypeName = (string)rdr["StoreName"];
                osub.Warehouse = owarehouse;


                StoreTypeSCM ostrtype = new StoreTypeSCM();
                ostrtype.strTypeID = (string)rdr["StoreTypeID"];
                ostrtype.TypeTitle = (string)rdr["StoreTypeName"];
                osub.StoreType = ostrtype;

                ostock.Add(osub);
            }
            rdr.Close();
            return ostock;
        }

        #endregion


        #region SaveTransferRequisition
        public string SaveTransferRequisition(TransferRequisitionUNI otr)
        {
            string packageName = "PKG_UNIFORM.SAVE_TR_UNI";
            OracleParameter[] parameterList = new OracleParameter[] {
                new OracleParameter("eRows",OracleDbType.Int32,5,null,ParameterDirection.Output),
                new OracleParameter("TRID",OracleDbType.Varchar2,15,otr.ID,ParameterDirection.Output),
                new OracleParameter("ToWareHouse",OracleDbType.Varchar2,6,otr.Warehouse.ToTypeID,ParameterDirection.Input),  
                new OracleParameter("WareHouse",OracleDbType.Varchar2,6,otr.Warehouse.TypeID,ParameterDirection.Input),                                             
                new OracleParameter("Department",OracleDbType.Varchar2,4,otr.Department.DepartmentID,ParameterDirection.Input),
                new OracleParameter("DepartmentUnit",OracleDbType.Varchar2,4,otr.DepartmentUnit.UnitId,ParameterDirection.Input),                
                new OracleParameter("RequisitionDate",OracleDbType.Date,otr.RequisitionDate,ParameterDirection.Input),                                
                new OracleParameter("Remarks",OracleDbType.Varchar2,200,otr.Remarks,ParameterDirection.Input),
                new OracleParameter("RequisitionDetails",OracleDbType.Varchar2,32000,otr.TrDetails,ParameterDirection.Input),
                new OracleParameter("EntryBy",OracleDbType.Varchar2,20,otr.EntryParameter.EntryBy,ParameterDirection.Input),
                new OracleParameter("CompanyID",OracleDbType.Varchar2,2,otr.EntryParameter.CompanyID,ParameterDirection.Input),
                new OracleParameter("LocationID",OracleDbType.Varchar2,2,otr.EntryParameter.LocationID,ParameterDirection.Input),
                new OracleParameter("MachineID",OracleDbType.Varchar2,20,otr.EntryParameter.MachineID,ParameterDirection.Input)
            };
            short i = DALHelper.Insert(connString, packageName, parameterList);
            OracleParameter prm = parameterList[1];
            string regno = (string)(OracleString)prm.Value;
            return regno;
        }
        #endregion

        #region GetIssueDetDeptUnitWise
        public List<ItemIssueUNI> GetIssueDetDeptUnitWise(string deptid, string unitid)
        {
            string packageName = "PKG_UNIFORM.GET_ISSUEDET_DEPTUNITWISE_UNI";
            OracleParameter[] paramterList = new OracleParameter[]{
                new OracleParameter("Ref",OracleDbType.RefCursor,DBNull.Value,ParameterDirection.Output),
                new OracleParameter("Department",OracleDbType.Varchar2,15,deptid,ParameterDirection.Input),
                new OracleParameter("Unit",OracleDbType.Varchar2,15,unitid,ParameterDirection.Input)
            };
            return GetIssueDetDeptUnit(packageName, paramterList);
        }
        private List<ItemIssueUNI> GetIssueDetDeptUnit(string packageName, OracleParameter[] paramterList)
        {
            List<ItemIssueUNI> odemand = new List<ItemIssueUNI>();
            OracleDataReader rdr;
            rdr = DALHelper.ExecuteProcedure(connString, packageName, paramterList);
            while (rdr.Read())
            {
                ItemIssueUNI dem = new ItemIssueUNI();
                dem.ID = (string)rdr["ISSUEID"];
                dem.IssueDate = DateTime.Parse(rdr["IssueDate"].ToString());
                dem.EntryBy = (string)rdr["RequisitionBy"];
                dem.EntryByName = !rdr.IsDBNull(rdr.GetOrdinal("RequisitionByName")) ? (string)rdr["RequisitionByName"] : "";
                //dem.VerifiedBy = !rdr.IsDBNull(rdr.GetOrdinal("VerifiedBy")) ? (string)rdr["VerifiedBy"] : "";

                Warehouse ostrloc = new Warehouse();
                ostrloc.TypeID = (string)rdr["StoreId"];
                ostrloc.TypeName = (string)rdr["STORENAME"];
                dem.Warehouse = ostrloc;

                odemand.Add(dem);
            }
            rdr.Close();
            return odemand;

        }
        #endregion

        #region SaveItemIssue
        public string SaveItemIssue(ItemIssueUNI oitems)
        {

            string packageName = "PKG_ISSUE.SAVE_ISSUE";
            OracleParameter[] parameterList = new OracleParameter[] {
                new OracleParameter("eRows",OracleDbType.Int32,5,null,ParameterDirection.Output),
                new OracleParameter("IssueID",OracleDbType.Varchar2,15,oitems.ID,ParameterDirection.Output),
                new OracleParameter("StackOverFlow",OracleDbType.Varchar2,100,oitems.StockOverFlow,ParameterDirection.Output),
                new OracleParameter("Store",OracleDbType.Varchar2,6,oitems.Warehouse.TypeID,ParameterDirection.Input),
                new OracleParameter("StoreType",OracleDbType.Varchar2,6,oitems.StoreTypeSCM.strTypeID,ParameterDirection.Input),
                new OracleParameter("DRID",OracleDbType.Varchar2,15,oitems.DemandRequisition.ID,ParameterDirection.Input),
                new OracleParameter("IssueType",OracleDbType.Varchar2,1,oitems.IssueType,ParameterDirection.Input),
                new OracleParameter("IssueDate",OracleDbType.Date,oitems.IssueDate,ParameterDirection.Input),
                new OracleParameter("CostCategory",OracleDbType.Varchar2,30,oitems.CostCategoryTreeview.CategoryID,ParameterDirection.Input),
                new OracleParameter("CostCenterID",OracleDbType.Varchar2,4,oitems.CostCategoryTreeview.CostCenterID,ParameterDirection.Input),
                new OracleParameter("WareHouseID",OracleDbType.Varchar2,6,oitems.Warehouse.ToTypeID,ParameterDirection.Input),
                new OracleParameter("HCN",OracleDbType.Varchar2,30,oitems.HCN,ParameterDirection.Input),
                new OracleParameter("Staff",OracleDbType.Varchar2,30,oitems.Staff,ParameterDirection.Input),
                new OracleParameter("DepartmentGroup",OracleDbType.Varchar2,4,oitems.DepartmentGroup.DepartmentGroupID,ParameterDirection.Input),
                new OracleParameter("Department",OracleDbType.Varchar2,10,oitems.Department.DepartmentID,ParameterDirection.Input),
                new OracleParameter("DepartmentUnit",OracleDbType.Varchar2,10,oitems.DepartmentUnit.UnitId,ParameterDirection.Input),
                new OracleParameter("DoctorID",OracleDbType.Varchar2,30,oitems.Doctor,ParameterDirection.Input),
                new OracleParameter("PrescriptionNo",OracleDbType.Varchar2,30,oitems.PrescriptionNo,ParameterDirection.Input),
                new OracleParameter("RegID",OracleDbType.Varchar2,30,oitems.RegID,ParameterDirection.Input),
                new OracleParameter("Room",OracleDbType.Varchar2,5,oitems.RoomID,ParameterDirection.Input),               
                new OracleParameter("BedID",OracleDbType.Varchar2,10,oitems.BedID,ParameterDirection.Input),                
                new OracleParameter("ConsumptionID",OracleDbType.Varchar2,15,oitems.ConsumptionID,ParameterDirection.Input),
                new OracleParameter("TransactionType",OracleDbType.Varchar2,15,oitems.TransactionType,ParameterDirection.Input),
                new OracleParameter("ReceivedBy",OracleDbType.Varchar2,30,oitems.ReceivedBy,ParameterDirection.Input),
                new OracleParameter("Remarks",OracleDbType.Varchar2,200,oitems.Remarks,ParameterDirection.Input),
                new OracleParameter("IssueDetails",OracleDbType.Varchar2,32000,oitems.IssueDetails,ParameterDirection.Input),
                new OracleParameter("AssetTrackerSerial",OracleDbType.Varchar2,3000,oitems.AssetTrackerSerialNo,ParameterDirection.Input),
                new OracleParameter("EntryBy",OracleDbType.Varchar2,20,oitems.EntryParameter.EntryBy,ParameterDirection.Input),
                new OracleParameter("CompanyID",OracleDbType.Varchar2,2,oitems.EntryParameter.CompanyID,ParameterDirection.Input),
                new OracleParameter("LocationID",OracleDbType.Varchar2,2,oitems.EntryParameter.LocationID,ParameterDirection.Input),
                new OracleParameter("MachineID",OracleDbType.Varchar2,20,oitems.EntryParameter.MachineID,ParameterDirection.Input)
            };
            short i = DALHelper.Insert(connString, packageName, parameterList);
            OracleParameter prm = parameterList[1];
            OracleParameter prm1 = parameterList[2];
            if ((OracleString)prm.Value != "")
                //return prm.Value.ToString() + "$" + (prm1.Value == null || prm1.Value==string.Empty ? "0" : prm1.Value.ToString());
                return prm.Value.ToString() + "$" + ((prm1.Value == null || prm1.Value == string.Empty) ? "0" : prm1.Value.ToString());
            else return "0";



        }
        #endregion

        #region GetWhDeptAssign
        public List<WarehouseDeptAssign> GetWhDeptAssign()
        {
            string packageName = "PKG_WAREHOUSE.GetWhDeptForAll";
            OracleParameter[] parameterList = new OracleParameter[]
                {
                    new OracleParameter("Cur_out",OracleDbType.RefCursor,DBNull.Value,ParameterDirection.Output)
                };
            return GetWhdeptAssignAll(packageName, parameterList);
        }
        public List<WarehouseDeptAssign> GetWhAssDeptUnitwise(string deptgrp, string deptid, string unitid)
        {
            string packageName = "PKG_WAREHOUSE.GetWhAssDeptUnitwise";
            OracleParameter[] parameterList = new OracleParameter[]
                {
                    new OracleParameter("Cur_out",OracleDbType.RefCursor,DBNull.Value,ParameterDirection.Output),
                    new OracleParameter("DeptGroup",OracleDbType.Varchar2,4,deptgrp,ParameterDirection.Input),
                    new OracleParameter("DeptID",OracleDbType.Varchar2,4,deptid,ParameterDirection.Input),
                    new OracleParameter("UnitID",OracleDbType.Varchar2,4,unitid,ParameterDirection.Input)
                };
            return GetWhdeptAssignAll(packageName, parameterList);
        }
        private List<WarehouseDeptAssign> GetWhdeptAssignAll(string packageName, OracleParameter[] parameterList)
        {
            List<WarehouseDeptAssign> objWH = new List<WarehouseDeptAssign>();
            OracleDataReader rdr;
            rdr = DALHelper.ExecuteProcedure(connString, packageName, parameterList);
            while (rdr.Read())
            {
                WarehouseDeptAssign wh = new WarehouseDeptAssign();

                WarehouseConfig owhconfig = new WarehouseConfig();
                owhconfig.Whid = (string)rdr["wh_id"];
                owhconfig.WhName = !rdr.IsDBNull(rdr.GetOrdinal("SubstoreName")) ? (string)rdr["SubstoreName"] : "";
                wh.WarehouseConfig = owhconfig;

                DepartmentGroup odeptgrp = new DepartmentGroup();
                odeptgrp.DepartmentGroupID = (string)rdr["dept_grp"];
                odeptgrp.DepartmentGroupTitle = !rdr.IsDBNull(rdr.GetOrdinal("DeptGroupName")) ? (string)rdr["DeptGroupName"] : "";
                wh.DepartmentGroup = odeptgrp;

                Department odept = new Department();
                odept.DepartmentID = (string)rdr["dept_id"];
                odept.DepartmentTitle = !rdr.IsDBNull(rdr.GetOrdinal("DeptName")) ? (string)rdr["DeptName"] : "";
                wh.Department = odept;

                DepartmentUnit odeptunit = new DepartmentUnit();
                odeptunit.UnitId = (string)rdr["unit_id"];
                odeptunit.UnitTitle = !rdr.IsDBNull(rdr.GetOrdinal("UnitName")) ? (string)rdr["UnitName"] : "";
                wh.DepartmentUnit = odeptunit;



                objWH.Add(wh);
            }
            rdr.Close();
            return objWH;
        }
        #endregion

        #region GetEmpMaster
        public HrEmployeeMaster GetEmpMaster(string ID)
        {
            string packagename = "PKG_EMP_INFO.GET_EMPLOYEE_MASTER";
            OracleParameter[] parameterList = new OracleParameter[] {
                new OracleParameter("p_test_cursor",OracleDbType.RefCursor,DBNull.Value,ParameterDirection.Output),
                new OracleParameter("p_id",OracleDbType.Varchar2,30,ID,ParameterDirection.Input),         
            };
            return GetEmpMaster(packagename, parameterList);
        }
        private HrEmployeeMaster GetEmpMaster(string packagename, OracleParameter[] parameterList)
        {
            HrEmployeeMaster oEmpMast = new HrEmployeeMaster();
            OracleDataReader rdr;
            rdr = DALHelper.ExecuteProcedure(connString4, packagename, parameterList);
            while (rdr.Read())
            {
                oEmpMast.EmpId = (string)rdr["EMP_ID"].ToString();
                oEmpMast.Email = (string)rdr["EMAIL_ID"].ToString();
                oEmpMast.FirstName = (string)rdr["EmployeeName"].ToString();
                oEmpMast.DOB = Convert.ToDateTime(rdr["DOB"]);
                oEmpMast.Sex = (string)rdr["Sex"].ToString();
                oEmpMast.FormatDept = (string)rdr["FormatDept"].ToString();
                oEmpMast.ConsolidateScaleFlag = (string)rdr["CONSOLIDATE_SCAL_FLAG"].ToString();
                Department oDept = new Department();
                oDept.DepartmentID = (string)rdr["dept_id"].ToString();
                oDept.DepartmentTitle = (string)rdr["dept_title"].ToString();
                oEmpMast.Department = oDept;

                DepartmentUnit oDUnit = new DepartmentUnit();
                oDUnit.UnitId = (string)rdr["Unit"].ToString();
                oEmpMast.DepartmentUnit = oDUnit;

                Designation oDsig = new Designation();
                oDsig.DesignationId = (string)rdr["Designation"].ToString();
                oEmpMast.Designation = oDsig;
                oEmpMast.PhotoPath = (string)rdr["PHOTO_PATH"].ToString();

                oEmpMast.IsSentToDropList = (string)rdr["IS_SENT_TO_DROP_LIST"].ToString();

                HrEmployeeJobInformation oEmpJobInfo = new HrEmployeeJobInformation();
                oEmpJobInfo.ReportingPerson = rdr["REPORTING_PERSON_ID"].ToString();
                oEmpJobInfo.ReportingPersonName = rdr["REPORTING_PERSON_NAME"].ToString();
                oEmpJobInfo.DeptHead = rdr["DEPT_HEAD_ID"].ToString();
                oEmpJobInfo.DeptHeadName = rdr["DEPT_HEAD_NAME"].ToString();
                oEmpJobInfo.Class = rdr["CLASS_ID"].ToString();
                oEmpJobInfo.FoodSubsidy = rdr["PERCENT"].ToString();
                oEmpMast.HrEmployeeJobInformation = oEmpJobInfo;

            }
            rdr.Close();
            return oEmpMast;

        }
        #endregion

        #region GetCostCenterByIssueType
        public List<CostCenter> GetCostCenterByIssueType(string issuetype)
        {
            string packageName = "PKG_ISSUE.GET_COST_CENTER";
            OracleParameter[] parameterList = new OracleParameter[] {
                new OracleParameter("Ref",OracleDbType.RefCursor,DBNull.Value,ParameterDirection.Output),
                new OracleParameter("IssueType",OracleDbType.Varchar2,2,issuetype,ParameterDirection.Input)
            };
            return GetCostCentersetup(packageName, parameterList);
        }
        private List<CostCenter> GetCostCentersetup(string packageName, OracleParameter[] parameterList)
        {
            List<CostCenter> ocost = new List<CostCenter>();
            OracleDataReader rdr;
            rdr = DALHelper.ExecuteProcedure(connString, packageName, parameterList);
            while (rdr.Read())
            {
                CostCenter oc = new CostCenter();
                oc.CostCenterID = (string)rdr["c_center_id"];
                oc.CostCenterTitle = (string)rdr["c_center_title"];
                oc.Remarks = !rdr.IsDBNull(rdr.GetOrdinal("remarks")) ? (string)rdr["remarks"] : "";

                IssueType otype = new IssueType();
                otype.Name = (string)rdr["IssueTypeName"];
                oc.IssueType = otype;

                ocost.Add(oc);
            }
            rdr.Close();
            return ocost;
        }
        #endregion

        #region GetItemStockBatchSubstore
        public List<ItemMasterUNI> GetItemStockBatchSubstore(string storetype, string strid, string searchname, Int16 searchtype)
        {
            string packageName = "PKG_INVENTORY_SETUP.GET_STOCKBATCH_SUBSTORE";
            OracleParameter[] parameterList = new OracleParameter[] {
                new OracleParameter("ref",OracleDbType.RefCursor,DBNull.Value,ParameterDirection.Output),
                new OracleParameter("StoreType",OracleDbType.Varchar2,2,storetype,ParameterDirection.Input),
                new OracleParameter("Store",OracleDbType.Varchar2,6,strid,ParameterDirection.Input),
                new OracleParameter("SearchName",OracleDbType.Varchar2,500,searchname,ParameterDirection.Input),
                new OracleParameter("SearchType",OracleDbType.Int16,searchtype,ParameterDirection.Input)
            };
            return GetItemStockBatchSubList(packageName, parameterList);
        }
        //public List<ItemMasterUNI> GetItemStockSubStorewise(string storetype, string strid, string searchname, Int16 searchtype)
        //{
        //    string packageName = "PKG_INVENTORY_SETUP.GET_SUBSTORESTOCKBATCH";
        //    OracleParameter[] parameterList = new OracleParameter[] {
        //         new OracleParameter("ref",OracleDbType.RefCursor,DBNull.Value,ParameterDirection.Output),
        //         new OracleParameter("StoreType",OracleDbType.Varchar2,2,storetype,ParameterDirection.Input),
        //         new OracleParameter("Store",OracleDbType.Varchar2,6,strid,ParameterDirection.Input),
        //         new OracleParameter("SearchName",OracleDbType.Varchar2,500,searchname,ParameterDirection.Input),
        //         new OracleParameter("SearchType",OracleDbType.Int16,searchtype,ParameterDirection.Input)
        //     };
        //    return GetItemStockBatchSubList(packageName, parameterList);
        //}
        private List<ItemMasterUNI> GetItemStockBatchSubList(string packageName, OracleParameter[] parameterList)
        {
            List<ItemMasterUNI> drls = new List<ItemMasterUNI>();
            OracleDataReader rdr;
            rdr = DALHelper.ExecuteProcedure(connString, packageName, parameterList);
            while (rdr.Read())
            {
                ItemMasterUNI dm = new ItemMasterUNI();
                dm.MRRID = (string)rdr["MRRID"];
                dm.ID = (string)rdr["itemid"];
                dm.Name = (string)rdr["itemname"];
                dm.NameBeng = (string)rdr["itemnamebengali"];
                dm.ReorderQty = int.Parse(rdr["ReorderQty"].ToString());
                dm.ReorderCycle = int.Parse(rdr["ReorderCycle"].ToString());
                dm.Priority = int.Parse(rdr["Priority"].ToString());
                dm.SerialPriority = int.Parse(rdr["SerialPriority"].ToString());
                dm.Day = DateTime.Parse(rdr["Day"].ToString());
                dm.Remarks = !rdr.IsDBNull(rdr.GetOrdinal("Remarks")) ? (string)rdr["Remarks"] : "";
                //dm.StoreType = (string)rdr["STORETYPE"];
                dm.IsExpDate = !rdr.IsDBNull(rdr.GetOrdinal("ISEXPREQ")) ? (string)rdr["ISEXPREQ"] : "";
                dm.IsSerial = !rdr.IsDBNull(rdr.GetOrdinal("IS_SERIAL_REQ")) ? (string)rdr["IS_SERIAL_REQ"] : "";
                dm.IsBillable = !rdr.IsDBNull(rdr.GetOrdinal("IS_BILLABLE")) ? (string)rdr["IS_BILLABLE"] : "";
                dm.IsWarranty = !rdr.IsDBNull(rdr.GetOrdinal("IS_WARRANTY_APP")) ? (string)rdr["IS_WARRANTY_APP"] : "";

                dm.Urate = !rdr.IsDBNull(rdr.GetOrdinal("Rate")) ? Convert.ToSingle(rdr["Rate"]) : 0;
                dm.VAT = !rdr.IsDBNull(rdr.GetOrdinal("Vat")) ? Convert.ToSingle(rdr["Vat"]) : 0;
                dm.Discount = !rdr.IsDBNull(rdr.GetOrdinal("DISCOUNT")) ? Convert.ToSingle(rdr["DISCOUNT"]) : 0;
                dm.BatchID = (string)rdr["BatchID"];
                dm.StockQty = !rdr.IsDBNull(rdr.GetOrdinal("Stock")) ? Convert.ToSingle(rdr["Stock"]) : 0;

                TransferReceiveUNI otrr = new TransferReceiveUNI();
                otrr.ID = !rdr.IsDBNull(rdr.GetOrdinal("TRRNO")) ? (string)rdr["TRRNO"] : "";
                otrr.Date = (rdr["TRRDATE"].ToString());
                if (rdr["TRRDATE"].ToString() != "01/01/1900")
                {
                    otrr.Date = (rdr["TRRDATE"].ToString());
                }
                else
                    otrr.Date = "";

                TransferRequisitionUNI otrreq = new TransferRequisitionUNI();
                otrreq.TrrQty = !rdr.IsDBNull(rdr.GetOrdinal("TRRQTY")) ? Convert.ToSingle(rdr["TRRQTY"]) : 0;
                otrreq.TrQty = !rdr.IsDBNull(rdr.GetOrdinal("REQQTY")) ? Convert.ToSingle(rdr["REQQTY"]) : 0;
                otrr.TransferRequisitionUNI = otrreq;
                dm.TransferReceiveUNI = otrr;

                StoreTypeSCM ostore = new StoreTypeSCM();
                ostore.strTypeID = !rdr.IsDBNull(rdr.GetOrdinal("STORETYPE")) ? (string)rdr["STORETYPE"] : "";
                ostore.TypeTitle = !rdr.IsDBNull(rdr.GetOrdinal("STORETYPENAME")) ? (string)rdr["STORETYPENAME"] : "";
                dm.StoreType = ostore;

                Majorgroup omajor = new Majorgroup();
                omajor.MajorgrpID = (string)rdr["MAJORGROUPID"];
                omajor.Name = (string)rdr["MAJORGROUPNAME"];
                dm.Majorgroup = omajor;

                CompanySetup dc = new CompanySetup();
                dc.ID = (string)rdr["companyid"];
                dc.Name = (string)rdr["companyname"];
                dm.Company = dc;

                GroupDetails dg = new GroupDetails();
                dg.ID = (string)rdr["groupid"];
                dg.Name = (string)rdr["groupname"];
                dg.NameBeng = (string)rdr["groupnamebengali"];
                dm.GroupDetails = dg;

                PacketType dpac = new PacketType();
                dpac.ID = (string)rdr["typeid"];
                dpac.Name = (string)rdr["typename"];
                dpac.NameBeng = (string)rdr["typenamebengali"];
                dm.PacketType = dpac;

                Units un = new Units();
                un.ID = (string)rdr["unitid"];
                un.Name = (string)rdr["unitname"];
                dm.Units = un;

                ModelSetup omodel = new ModelSetup();
                omodel.ID = (string)rdr["modelid"];
                omodel.Name = (string)rdr["modelname"];
                dm.ModelSetup = omodel;

                BrandSetup obrand = new BrandSetup();
                obrand.ID = (string)rdr["brandid"];
                obrand.Name = (string)rdr["brandname"];
                dm.BrandSetup = obrand;

                Warehouse oware = new Warehouse();
                oware.TypeID = !rdr.IsDBNull(rdr.GetOrdinal("StoreID")) ? (string)rdr["StoreID"] : "";
                oware.TypeName = !rdr.IsDBNull(rdr.GetOrdinal("StoreName")) ? (string)rdr["StoreName"] : "";
                dm.Warehouse = oware;

                drls.Add(dm);
            }
            rdr.Close();
            return drls;
        }
        #endregion

        #region GetAccmsCostcenterTreeview
        public List<AccmsCostCategoryTreeview> GetAccmsCostcenterTreeview(string control, string Where, string Where1)
        {
            string packageName = "PKG_ACCOUNTS_SETUP.Get_cost_center_Item";
            OracleParameter[] parameterList = new OracleParameter[]
                {
                    new OracleParameter("cur",OracleDbType.RefCursor,DBNull.Value,ParameterDirection.Output),
                    new OracleParameter("pcontrol",OracleDbType.Varchar2,control,ParameterDirection.Input),
                    new OracleParameter("pwhere",OracleDbType.Varchar2,Where,ParameterDirection.Input),
                    new OracleParameter("pwhere1",OracleDbType.Varchar2,Where1,ParameterDirection.Input),

                };
            return GetCostcenterTreelist(packageName, parameterList);
        }
        private List<AccmsCostCategoryTreeview> GetCostcenterTreelist(string packageName, OracleParameter[] parameterList)
        {
            List<AccmsCostCategoryTreeview> oblCostCategory = new List<AccmsCostCategoryTreeview>();
            OracleDataReader rdr;
            rdr = DALHelper.ExecuteProcedure(connString2, packageName, parameterList);
            while (rdr.Read())
            {
                AccmsCostCategoryTreeview objC = new AccmsCostCategoryTreeview();

                if (rdr["cost_center_id"].ToString() != "")
                {
                    objC.CostCenterID = rdr["cost_center_id"].ToString();
                }
                else
                {
                    objC.CostCenterID = "";
                }

                if (rdr["cost_center_title"].ToString() != "")
                {
                    objC.CostcenterName = rdr["cost_center_title"].ToString();
                }
                else
                {
                    objC.CostcenterName = "";
                }

                if (rdr["cost_category_code"].ToString() != "")
                {
                    objC.CostCenterCategory = rdr["cost_category_code"].ToString();
                }
                else
                {
                    objC.CostCenterCategory = "";
                }

                oblCostCategory.Add(objC);
            }
            rdr.Close();
            return oblCostCategory;
        }
        #endregion

        #region GetAssetTrackerSerialNo
        public List<AssetTrackerMasterUNI> GetAssetTrackerSerialNo(string itemid)
        {
            string packageName = "PKG_ISSUE.GET_ASSET_TRACKER_SERIALNO";
            OracleParameter[] parameterList = new OracleParameter[] {
               new OracleParameter("Ref",OracleDbType.RefCursor,DBNull.Value,ParameterDirection.Output),
               new OracleParameter("ItemId",OracleDbType.Varchar2,7,itemid,ParameterDirection.Input)
           };
            return GetAssetSerialNo(packageName, parameterList);
        }
        //public List<AssetTrackerMasterUNI> GetAssetSerialNoForIssueReturn(string issueid, string itemid)
        //{
        //    string packageName = "PKG_ISSUE_RETURN.GET_SERIALNO_FORISSUERET";
        //    OracleParameter[] parameterList = new OracleParameter[] {
        //        new OracleParameter("Ref",OracleDbType.RefCursor,DBNull.Value,ParameterDirection.Output),
        //        new OracleParameter("IssueID",OracleDbType.Varchar2,15,issueid,ParameterDirection.Input),
        //        new OracleParameter("ItemId",OracleDbType.Varchar2,7,itemid,ParameterDirection.Input)
        //    };
        //    return GetAssetSerialNo(packageName, parameterList);
        //}
        private List<AssetTrackerMasterUNI> GetAssetSerialNo(string packageName, OracleParameter[] parameterList)
        {
            List<AssetTrackerMasterUNI> omaster = new List<AssetTrackerMasterUNI>();
            OracleDataReader rdr;
            rdr = DALHelper.ExecuteProcedure(connString, packageName, parameterList);
            while (rdr.Read())
            {
                AssetTrackerMasterUNI oasset = new AssetTrackerMasterUNI();
                oasset.SerialNo = (string)rdr["prod_serial"];

                ItemMasterUNI oitem = new ItemMasterUNI();
                oitem.ID = (string)rdr["item_id"];
                oasset.ItemMasterUNI = oitem;

                omaster.Add(oasset);
            }
            rdr.Close();
            return omaster;
        }
        #endregion

        #region GetItemDetailsBatch
        public List<ItemOrderUNI> GetItemDetailsBatch(string itemid, string drid, string substore)
        {
            string packageName = "PKG_ISSUE.GET_ITEMDET_BATCH";
            OracleParameter[] parameterList = new OracleParameter[] {
                new OracleParameter("Ref",OracleDbType.RefCursor,DBNull.Value,ParameterDirection.Output),
                new OracleParameter("ItemID",OracleDbType.Varchar2,7,itemid,ParameterDirection.Input),
                new OracleParameter("DRID",OracleDbType.Varchar2,15,drid,ParameterDirection.Input),
                new OracleParameter("Substore",OracleDbType.Varchar2,6,substore,ParameterDirection.Input)
            };
            List<ItemOrderUNI> omaterialrec = new List<ItemOrderUNI>();
            OracleDataReader rdr;
            rdr = DALHelper.ExecuteProcedure(connString, packageName, parameterList);
            while (rdr.Read())
            {

                ItemOrderUNI oitmorder = new ItemOrderUNI();
                oitmorder.Batch = (string)rdr["BATCHNO"];
                oitmorder.MRRID = (string)rdr["GRNNO"];
                oitmorder.ExpireDate = DateTime.Parse(rdr["EXPIREDATE"].ToString());
                oitmorder.StockQty = float.Parse(rdr["STOCKQTY"].ToString());
                oitmorder.ReqQty = float.Parse(rdr["ReqQty"].ToString());
                oitmorder.RemQty = float.Parse(rdr["RemQty"].ToString());
                oitmorder.Rate = float.Parse(rdr["RATE"].ToString());
                oitmorder.VAT = float.Parse(rdr["VAT"].ToString());
                oitmorder.Discount = float.Parse(rdr["Disc"].ToString());

                ItemMasterUNI omaster = new ItemMasterUNI();
                omaster.ID = (string)rdr["itemid"];
                omaster.Name = (string)rdr["itemname"];

                CompanySetup ocompsetup = new CompanySetup();
                ocompsetup.ID = (string)rdr["CompanyID"];
                ocompsetup.Name = (string)rdr["CompanyName"];
                omaster.Company = ocompsetup;

                GroupDetails ogroup = new GroupDetails();
                ogroup.ID = (string)rdr["GroupID"];
                ogroup.Name = (string)rdr["GroupName"];
                omaster.GroupDetails = ogroup;

                Units ounit = new Units();
                ounit.ID = (string)rdr["UnitID"];
                ounit.Name = (string)rdr["UnitName"];
                omaster.Units = ounit;

                PacketType otype = new PacketType();
                otype.ID = (string)rdr["TypeID"];
                otype.Name = (string)rdr["TypeName"];
                omaster.PacketType = otype;

                BrandSetup obrand = new BrandSetup();
                obrand.ID = (string)rdr["BRANDID"];
                obrand.Name = (string)rdr["BrandName"];
                omaster.BrandSetup = obrand;

                ModelSetup omodel = new ModelSetup();
                omodel.ID = (string)rdr["MODELID"];
                omodel.Name = (string)rdr["ModelName"];
                omaster.ModelSetup = omodel;

                StoreTypeSCM ostrtype = new StoreTypeSCM();
                ostrtype.strTypeID = (string)rdr["STORETYPEID"];
                ostrtype.TypeTitle = (string)rdr["STORETYPENAME"];
                omaster.StoreType = ostrtype;

                Majorgroup omajor = new Majorgroup();
                omajor.MajorgrpID = (string)rdr["MAJORGROUPID"];
                omajor.Name = (string)rdr["MAJORGROUPNAME"];
                omaster.Majorgroup = omajor;

                oitmorder.ItemMasterUNI = omaster;

                omaterialrec.Add(oitmorder);

            }
            rdr.Close();
            return omaterialrec;
        }
        #endregion

        #region GetAccmsCostcategoryTree
        public List<AccmsCostCategoryTreeview> GetAccmsCostcategoryTree(string control, string Where, string Where1)
        {
            string packageName = "PKG_ACCOUNTS_SETUP.Get_cost_center_Item";
            OracleParameter[] parameterList = new OracleParameter[]
                {
                    new OracleParameter("cur",OracleDbType.RefCursor,DBNull.Value,ParameterDirection.Output),
                    new OracleParameter("pcontrol",OracleDbType.Varchar2,control,ParameterDirection.Input),
                    new OracleParameter("pwhere",OracleDbType.Varchar2,Where,ParameterDirection.Input),
                    new OracleParameter("pwhere1",OracleDbType.Varchar2,Where1,ParameterDirection.Input),

                };
            return GetCostcategoryTreelist(packageName, parameterList);
        }
        private List<AccmsCostCategoryTreeview> GetCostcategoryTreelist(string packageName, OracleParameter[] parameterList)
        {
            List<AccmsCostCategoryTreeview> oblCostCategory = new List<AccmsCostCategoryTreeview>();
            OracleDataReader rdr;
            rdr = DALHelper.ExecuteProcedure(connString2, packageName, parameterList);
            while (rdr.Read())
            {
                AccmsCostCategoryTreeview objC = new AccmsCostCategoryTreeview();
                if (rdr["category_code"].ToString() != "")
                {
                    objC.CategoryID = rdr["category_code"].ToString();
                }
                else
                {
                    objC.CategoryID = "";
                }

                if (rdr["category_name"].ToString() != "")
                {
                    objC.CategoryName = rdr["category_name"].ToString();
                }
                else
                {
                    objC.CategoryName = "";
                }


                //if (rdr["cost_center_id"].ToString() != "")
                //{
                //    objC.CostCenterID = rdr["cost_center_id"].ToString();
                //}
                //else
                //{
                //    objC.CostCenterID = "";
                //}

                //if (rdr["cost_center_title"].ToString() != "")
                //{
                //    objC.CostcenterName = rdr["cost_center_title"].ToString();
                //}
                //else
                //{
                //    objC.CostcenterName = "";
                //}

                //if (rdr["cost_category_code"].ToString() != "")
                //{
                //    objC.CostCenterCategory = rdr["cost_category_code"].ToString();
                //}
                //else
                //{
                //    objC.CostCenterCategory = "";
                //}

                oblCostCategory.Add(objC);
            }
            rdr.Close();
            return oblCostCategory;
        }
        #endregion

        #region GetStoreTypeofGroup

        public List<Majorgroup> GetStoreTypeofGroup()
        {
            string packageName = "PKG_MAJOR_GROUP.GetStoretype";
            OracleParameter[] parameterList = new OracleParameter[]
                {
                    new OracleParameter("Cur_out",OracleDbType.RefCursor,DBNull.Value,ParameterDirection.Output)
                };
            return GetStoreTypeofGroup(packageName, parameterList);
        }
        private List<Majorgroup> GetStoreTypeofGroup(string packageName, OracleParameter[] parameterList)
        {
            List<Majorgroup> objGroup = new List<Majorgroup>();
            OracleDataReader rdr;
            rdr = DALHelper.ExecuteProcedure(connString, packageName, parameterList);
            while (rdr.Read())
            {
                Majorgroup gp = new Majorgroup();
                //if (rdr["str_type_id"].ToString() != "")
                //{
                //    gp.storeTypeID = rdr["str_type_id"].ToString();
                //}
                //if (rdr["str_type_title"].ToString() != "")
                //{
                //    gp.Name  = rdr["str_type_title"].ToString();
                //}

                StoreTypeSCM ostore = new StoreTypeSCM();
                ostore.strTypeID = rdr["str_type_id"].ToString();
                ostore.TypeTitle = rdr["str_type_title"].ToString();
                gp.StoreType = ostore;

                objGroup.Add(gp);
            }
            rdr.Close();
            return objGroup;
        }
        #endregion

        #region GetIssueType
        public List<IssueType> GetIssueType()
        {
            string packageName = "AGH_INVMS.PKG_ISSUE.GET_ISSUE_TYPE";
            OracleParameter[] parameterList = new OracleParameter[] {
                new OracleParameter("p_test_cursor",OracleDbType.RefCursor,DBNull.Value,ParameterDirection.Output)
            };
            List<IssueType> otype = new List<IssueType>();
            OracleDataReader rdr;
            rdr = DALHelper.ExecuteProcedure(connString, packageName, parameterList);
            while (rdr.Read())
            {
                IssueType oissue = new IssueType();
                oissue.ID = (string)rdr["type_id"];
                oissue.Name = (string)rdr["type_title"];
                oissue.Remarks = !rdr.IsDBNull(rdr.GetOrdinal("remarks")) ? (string)rdr["remarks"] : "";
                otype.Add(oissue);
            }
            rdr.Close();
            return otype;

        }
        #endregion

        #region GetOPDIssueTrans
        public List<ItemIssueUNI> GetOPDIssueTrans(string issueid)
        {
            string packageName = "PKG_ISSUE.GET_ISSUE_DETAILS";
            OracleParameter[] parameterList = new OracleParameter[]{
                new OracleParameter("Ref",OracleDbType.RefCursor,DBNull.Value,ParameterDirection.Output),
                new OracleParameter("IssueID",OracleDbType.Varchar2,15,issueid,ParameterDirection.Input)
            };
            return GetIssueDetOpdTrans(packageName, parameterList);
        }
        private List<ItemIssueUNI> GetIssueDetOpdTrans(string packageName, OracleParameter[] parameterList)
        {
            List<ItemIssueUNI> oissue = new List<ItemIssueUNI>();
            OracleDataReader rdr;
            rdr = DALHelper.ExecuteProcedure(connString, packageName, parameterList);
            while (rdr.Read())
            {
                ItemIssueUNI it = new ItemIssueUNI();
                it.ID = (string)rdr["ISSUEID"];
                it.DRID = (string)rdr["DRID"];
                it.IssueQty = float.Parse(rdr["IssueQty"].ToString());
                it.ReturnQty = float.Parse(rdr["RETURNQTY"].ToString());
                it.CompareQty = float.Parse(rdr["COMPAREQTY"].ToString());
                it.IssueDate = DateTime.Parse(rdr["IssueDate"].ToString());
                it.IssueType = (string)rdr["ISSUETYPE"];
                it.BatchID = (string)rdr["BATCHNO"];
                it.ReqQty = float.Parse(rdr["RQQTY"].ToString());
                it.POQty = float.Parse(rdr["POQTY"].ToString());
                it.MrrQty = float.Parse(rdr["MRRQTY"].ToString());

                it.ExpDate = DateTime.Parse(rdr["EXPDATE"].ToString());

                Warehouse ostoreloc = new Warehouse();
                ostoreloc.TypeID = (string)rdr["STOREID"];
                ostoreloc.TypeName = (string)rdr["STORENAME"];
                it.Warehouse = ostoreloc;

                ItemOrderUNI oitmorder = new ItemOrderUNI();
                oitmorder.Rate = float.Parse(rdr["RATE"].ToString());
                oitmorder.VAT = float.Parse(rdr["VAT"].ToString());
                oitmorder.Discount = float.Parse(rdr["DISCOUNT"].ToString());
                oitmorder.StockQty = !rdr.IsDBNull(rdr.GetOrdinal("StockQty")) ? Convert.ToSingle(rdr["StockQty"]) : 0;

                ItemMasterUNI omaster = new ItemMasterUNI();
                omaster.ID = (string)rdr["ITEMID"];
                omaster.Name = (string)rdr["ItemName"];

                CompanySetup ocomp = new CompanySetup();
                ocomp.ID = (string)rdr["COMPANYID"];
                ocomp.Name = (string)rdr["ItemCompany"];
                omaster.Company = ocomp;

                GroupDetails ogrp = new GroupDetails();
                ogrp.ID = (string)rdr["PRODGRPID"];
                ogrp.Name = (string)rdr["ITEMGROUP"];
                omaster.GroupDetails = ogrp;

                Units ounit = new Units();
                ounit.ID = (string)rdr["PRODUNITID"];
                ounit.Name = (string)rdr["UNITNAME"];
                omaster.Units = ounit;

                PacketType otype = new PacketType();
                otype.ID = (string)rdr["PRODTYPEID"];
                otype.Name = (string)rdr["TYPENAME"];
                omaster.PacketType = otype;

                BrandSetup obrand = new BrandSetup();
                obrand.ID = (string)rdr["BRANDID"];
                obrand.Name = (string)rdr["BRANDNAME"];
                omaster.BrandSetup = obrand;

                ModelSetup omodel = new ModelSetup();
                omodel.ID = (string)rdr["MODELID"];
                omodel.Name = (string)rdr["MODELNAME"];
                omaster.ModelSetup = omodel;

                Majorgroup omajor = new Majorgroup();
                omajor.MajorgrpID = (string)rdr["MAJORGRPID"];
                omajor.Name = (string)rdr["MAJORGRPNAME"];
                omaster.Majorgroup = omajor;

                StoreTypeSCM ostrtype = new StoreTypeSCM();
                ostrtype.strTypeID = (string)rdr["STORETYPEID"];
                ostrtype.TypeTitle = (string)rdr["STORETYPENAME"];
                omaster.StoreType = ostrtype;

                oitmorder.ItemMasterUNI = omaster;
                it.ItemOrderUNI = oitmorder;

                oissue.Add(it);
            }
            rdr.Close();
            return oissue;
        }
        #endregion

        #region GetWarehouseTypewise
        public List<WarehouseConfig> GetWarehouseTypewise(string phr, string str)
        {
            string packageName = "PKG_WAREHOUSE.GetwarehouseTypewise";
            OracleParameter[] parameterList = new OracleParameter[]
                {
                    new OracleParameter("Cur_out",OracleDbType.RefCursor,DBNull.Value,ParameterDirection.Output),
                    new OracleParameter("Pharmacy",OracleDbType.Varchar2,1,phr,ParameterDirection.Input),
                    new OracleParameter("SCM",OracleDbType.Varchar2,1,str,ParameterDirection.Input)
                };
            return GetWarehouse(packageName, parameterList);
        }


        private List<WarehouseConfig> GetWarehouse(string packageName, OracleParameter[] parameterList)
        {
            List<WarehouseConfig> objWH = new List<WarehouseConfig>();
            OracleDataReader rdr;
            rdr = DALHelper.ExecuteProcedure(connString, packageName, parameterList);
            while (rdr.Read())
            {
                WarehouseConfig wh = new WarehouseConfig();

                if (rdr["build_id"].ToString() != "")
                {
                    wh.BuildID = rdr["build_id"].ToString();
                }
                else
                {
                    wh.BuildID = "";
                }
                if (rdr["floor_no"].ToString() != "")
                {
                    wh.FloorNo = rdr["floor_no"].ToString();
                }
                else
                {
                    wh.FloorNo = "";
                }
                if (rdr["dept_id"].ToString() != "")
                {
                    wh.DepID = rdr["dept_id"].ToString();
                }
                else
                {
                    wh.DepID = "";
                }
                if (rdr["unit_id"].ToString() != "")
                {
                    wh.UnitID = rdr["unit_id"].ToString();
                }
                else
                {
                    wh.UnitID = "";
                }
                if (rdr["ns_stn_id"].ToString() != "")
                {
                    wh.NurseStationID = rdr["ns_stn_id"].ToString();
                }
                else
                {
                    wh.NurseStationID = "";
                }
                if (rdr["cost_category_id"].ToString() != "")
                {
                    wh.CostCategoryID = rdr["cost_category_id"].ToString();
                }
                else
                {
                    wh.CostCategoryID = "";
                }
                if (rdr["cost_center_id"].ToString() != "")
                {
                    wh.CostCenterID = rdr["cost_center_id"].ToString();
                }
                else
                {
                    wh.CostCenterID = "";
                }
                if (rdr["phone_no"].ToString() != "")
                {
                    wh.phoneNo = rdr["phone_no"].ToString();
                }
                else
                {
                    wh.phoneNo = "";
                }
                if (rdr["cont_person"].ToString() != "")
                {
                    wh.Contactperson = rdr["cont_person"].ToString();
                }
                else
                {
                    wh.Contactperson = "";
                }
                if (rdr["is_ph_trn_allowed"].ToString() != "")
                {
                    wh.IsPharmacyTransferAllowed = rdr["is_ph_trn_allowed"].ToString();
                }
                else
                {
                    wh.IsPharmacyTransferAllowed = "";
                }
                if (rdr["is_scm_trn_allowd"].ToString() != "")
                {
                    wh.IsSCMTransferAllowed = rdr["is_scm_trn_allowd"].ToString();
                }
                else
                {
                    wh.IsSCMTransferAllowed = "";
                }

                if (rdr["type_id"].ToString() != "")
                {
                    wh.Typeid = rdr["type_id"].ToString();
                }
                else
                {
                    wh.Typeid = "";
                }
                if (rdr["wh_id"].ToString() != "")
                {
                    wh.Whid = rdr["wh_id"].ToString();
                }
                else
                {
                    wh.Whid = "";
                }

                if (rdr["wh_name"].ToString() != "")
                {
                    wh.WhName = rdr["wh_name"].ToString();
                }
                else
                {
                    wh.WhName = "";
                }

                if (rdr["remarks"].ToString() != "")
                {
                    wh.Remarks = rdr["remarks"].ToString();
                }
                else
                {
                    wh.Remarks = "";
                }
                if (rdr["active"].ToString() != "")
                {
                    wh.Active = Convert.ToChar(rdr["active"]);
                }
                objWH.Add(wh);
            }
            rdr.Close();
            return objWH;
        }
        #endregion

        #region SaveItemIssueDept
        public string SaveItemIssueDept(ItemIssueUNI oitems)
        {

            string packageName = "PKG_UNIFORM.SAVE_ISSUE_DEPT_UNI";
            OracleParameter[] parameterList = new OracleParameter[] {
                new OracleParameter("eRows",OracleDbType.Int32,5,null,ParameterDirection.Output),
                new OracleParameter("IssueID",OracleDbType.Varchar2,15,oitems.ID,ParameterDirection.Output),
                new OracleParameter("StackOverFlow",OracleDbType.Varchar2,100,oitems.StockOverFlow,ParameterDirection.Output),
                new OracleParameter("Store",OracleDbType.Varchar2,6,oitems.Warehouse.TypeID,ParameterDirection.Input),
                new OracleParameter("StoreType",OracleDbType.Varchar2,6,oitems.StoreTypeSCM.strTypeID,ParameterDirection.Input),
                new OracleParameter("DRID",OracleDbType.Varchar2,15,oitems.DemandRequisition.ID,ParameterDirection.Input),
                new OracleParameter("IssueType",OracleDbType.Varchar2,1,oitems.IssueType,ParameterDirection.Input),
                new OracleParameter("IssueDate",OracleDbType.Date,oitems.IssueDate,ParameterDirection.Input),
                new OracleParameter("CostCategory",OracleDbType.Varchar2,30,oitems.CostCategoryTreeview.CategoryID,ParameterDirection.Input),
                new OracleParameter("CostCenterID",OracleDbType.Varchar2,4,oitems.CostCategoryTreeview.CostCenterID,ParameterDirection.Input),
                new OracleParameter("WareHouseID",OracleDbType.Varchar2,6,oitems.Warehouse.ToTypeID,ParameterDirection.Input),
                new OracleParameter("HCN",OracleDbType.Varchar2,30,oitems.HCN,ParameterDirection.Input),
                new OracleParameter("Staff",OracleDbType.Varchar2,30,oitems.Staff,ParameterDirection.Input),
                new OracleParameter("DepartmentGroup",OracleDbType.Varchar2,4,oitems.DepartmentGroup.DepartmentGroupID,ParameterDirection.Input),
                new OracleParameter("Department",OracleDbType.Varchar2,10,oitems.Department.DepartmentID,ParameterDirection.Input),
                new OracleParameter("DepartmentUnit",OracleDbType.Varchar2,10,oitems.DepartmentUnit.UnitId,ParameterDirection.Input),
                new OracleParameter("DoctorID",OracleDbType.Varchar2,30,oitems.Doctor,ParameterDirection.Input),
                new OracleParameter("PrescriptionNo",OracleDbType.Varchar2,30,oitems.PrescriptionNo,ParameterDirection.Input),
                new OracleParameter("RegID",OracleDbType.Varchar2,30,oitems.RegID,ParameterDirection.Input),
                new OracleParameter("Room",OracleDbType.Varchar2,5,oitems.RoomID,ParameterDirection.Input),               
                new OracleParameter("BedID",OracleDbType.Varchar2,10,oitems.BedID,ParameterDirection.Input),                
                new OracleParameter("ConsumptionID",OracleDbType.Varchar2,15,oitems.ConsumptionID,ParameterDirection.Input),
                new OracleParameter("TransactionType",OracleDbType.Varchar2,15,oitems.TransactionType,ParameterDirection.Input),
                new OracleParameter("ReceivedBy",OracleDbType.Varchar2,30,oitems.ReceivedBy,ParameterDirection.Input),
                new OracleParameter("Remarks",OracleDbType.Varchar2,200,oitems.Remarks,ParameterDirection.Input),
                new OracleParameter("IssueDetails",OracleDbType.Varchar2,32000,oitems.IssueDetails,ParameterDirection.Input),
                new OracleParameter("AssetTrackerSerial",OracleDbType.Varchar2,3000,oitems.AssetTrackerSerialNo,ParameterDirection.Input),
                new OracleParameter("EntryBy",OracleDbType.Varchar2,20,oitems.EntryParameter.EntryBy,ParameterDirection.Input),
                new OracleParameter("CompanyID",OracleDbType.Varchar2,2,oitems.EntryParameter.CompanyID,ParameterDirection.Input),
                new OracleParameter("LocationID",OracleDbType.Varchar2,2,oitems.EntryParameter.LocationID,ParameterDirection.Input),
                new OracleParameter("MachineID",OracleDbType.Varchar2,20,oitems.EntryParameter.MachineID,ParameterDirection.Input),
                new OracleParameter("trr_id",OracleDbType.Varchar2,30,oitems.TRRID,ParameterDirection.Input),
            };
            short i = DALHelper.Insert(connString, packageName, parameterList);
            OracleParameter prm = parameterList[1];
            OracleParameter prm1 = parameterList[2];
            if ((OracleString)prm.Value != "")
                //return prm.Value.ToString() + "$" + (prm1.Value == null || prm1.Value==string.Empty ? "0" : prm1.Value.ToString());
                return prm.Value.ToString() + "$" + ((prm1.Value == null || prm1.Value == string.Empty) ? "0" : prm1.Value.ToString());
            else return "0";

        }
        #endregion

        #region GetItemStockBatchForCons
        public List<ItemMasterUNI> GetItemStockBatchForCons(string storetype, string strid, string searchname, Int16 searchtype)
        {
            string packageName = "PKG_UNIFORM.GET_STOCKBATCH_FORCONS_UNI";
            OracleParameter[] parameterList = new OracleParameter[] {
                new OracleParameter("ref",OracleDbType.RefCursor,DBNull.Value,ParameterDirection.Output),
                new OracleParameter("StoreType",OracleDbType.Varchar2,2,storetype,ParameterDirection.Input),
                new OracleParameter("Store",OracleDbType.Varchar2,6,strid,ParameterDirection.Input),
                new OracleParameter("SearchName",OracleDbType.Varchar2,500,searchname,ParameterDirection.Input),
                new OracleParameter("SearchType",OracleDbType.Int16,searchtype,ParameterDirection.Input)
            };
            return GetItemStockCons(packageName, parameterList);
        }
        public List<ItemMasterUNI> GetStockBatchForConsOLD(string storetype, string strid, string searchname, Int16 searchtype)
        {
            string packageName = "PKG_UNIFORM.GET_STOCKBATCH_FORCONS_UNI_OLD";
            OracleParameter[] parameterList = new OracleParameter[] {
                new OracleParameter("ref",OracleDbType.RefCursor,DBNull.Value,ParameterDirection.Output),
                new OracleParameter("StoreType",OracleDbType.Varchar2,2,storetype,ParameterDirection.Input),
                new OracleParameter("Store",OracleDbType.Varchar2,6,strid,ParameterDirection.Input),
                new OracleParameter("SearchName",OracleDbType.Varchar2,500,searchname,ParameterDirection.Input),
                new OracleParameter("SearchType",OracleDbType.Int16,searchtype,ParameterDirection.Input)
            };
            return GetItemStockCons(packageName, parameterList);
        }



        private List<ItemMasterUNI> GetItemStockCons(string packageName, OracleParameter[] parameterList)
        {
            List<ItemMasterUNI> drls = new List<ItemMasterUNI>();
            OracleDataReader rdr;
            rdr = DALHelper.ExecuteProcedure(connString, packageName, parameterList);
            while (rdr.Read())
            {
                ItemMasterUNI dm = new ItemMasterUNI();
                dm.MRRID = (string)rdr["MRRID"];
                dm.ID = (string)rdr["itemid"];
                dm.Name = (string)rdr["itemname"];
                dm.NameBeng = (string)rdr["itemnamebengali"];
                dm.ReorderQty = int.Parse(rdr["ReorderQty"].ToString());
                dm.ReorderCycle = int.Parse(rdr["ReorderCycle"].ToString());
                dm.Priority = int.Parse(rdr["Priority"].ToString());
                dm.SerialPriority = int.Parse(rdr["SerialPriority"].ToString());
                dm.Day = DateTime.Parse(rdr["Day"].ToString());
                dm.Remarks = !rdr.IsDBNull(rdr.GetOrdinal("Remarks")) ? (string)rdr["Remarks"] : "";
                //dm.StoreType = (string)rdr["STORETYPE"];
                dm.IsExpDate = !rdr.IsDBNull(rdr.GetOrdinal("ISEXPREQ")) ? (string)rdr["ISEXPREQ"] : "";
                dm.IsSerial = !rdr.IsDBNull(rdr.GetOrdinal("IS_SERIAL_REQ")) ? (string)rdr["IS_SERIAL_REQ"] : "";
                dm.IsBillable = !rdr.IsDBNull(rdr.GetOrdinal("IS_BILLABLE")) ? (string)rdr["IS_BILLABLE"] : "";
                dm.IsWarranty = !rdr.IsDBNull(rdr.GetOrdinal("IS_WARRANTY_APP")) ? (string)rdr["IS_WARRANTY_APP"] : "";
                dm.PurRate = !rdr.IsDBNull(rdr.GetOrdinal("PurchaseRate")) ? Convert.ToSingle(rdr["PurchaseRate"]) : 0;
                dm.Urate = !rdr.IsDBNull(rdr.GetOrdinal("Rate")) ? Convert.ToSingle(rdr["Rate"]) : 0;
                dm.VAT = !rdr.IsDBNull(rdr.GetOrdinal("Vat")) ? Convert.ToSingle(rdr["Vat"]) : 0;
                dm.Discount = !rdr.IsDBNull(rdr.GetOrdinal("DISCOUNT")) ? Convert.ToSingle(rdr["DISCOUNT"]) : 0;
                dm.BatchID = (string)rdr["BatchID"];
                if (rdr["ExpireDate"].ToString() != "01/01/1900")
                {
                    dm.ExpDate = (rdr["ExpireDate"].ToString());
                }
                else
                    dm.ExpDate = "01/01/1900";
                //dm.ExpDate = (string)rdr["ExpireDate"]; 
                dm.ConsUnitQty = !rdr.IsDBNull(rdr.GetOrdinal("ConsUnitQty")) ? Convert.ToSingle(rdr["ConsUnitQty"]) : 0;
                dm.purchaseStock = !rdr.IsDBNull(rdr.GetOrdinal("purchaseStock")) ? Convert.ToSingle(rdr["purchaseStock"]) : 0;
                dm.ConsStock = !rdr.IsDBNull(rdr.GetOrdinal("ConsStock")) ? Convert.ToSingle(rdr["ConsStock"]) : 0;
                dm.ConsUnitName = !rdr.IsDBNull(rdr.GetOrdinal("ConsUnitName")) ? (string)rdr["ConsUnitName"] : "";
                //dm.StockQty = !rdr.IsDBNull(rdr.GetOrdinal("Stock")) ? Convert.ToSingle(rdr["Stock"]) : 0;
                dm.EmpID = rdr["emp_id"].ToString();

                TransferReceiveUNI otrr = new TransferReceiveUNI();
                otrr.ID = !rdr.IsDBNull(rdr.GetOrdinal("TRRNO")) ? (string)rdr["TRRNO"] : "";
                otrr.Date = (rdr["TRRDATE"].ToString());
                if (rdr["TRRDATE"].ToString() != "01/01/1900")
                {
                    otrr.Date = (rdr["TRRDATE"].ToString());
                }
                else
                    otrr.Date = "01/01/1900";

                TransferRequisitionUNI otrreq = new TransferRequisitionUNI();
                otrreq.TrrQty = !rdr.IsDBNull(rdr.GetOrdinal("TRRQTY")) ? Convert.ToSingle(rdr["TRRQTY"]) : 0;
                //otrreq.TrQty = !rdr.IsDBNull(rdr.GetOrdinal("REQQTY")) ? Convert.ToSingle(rdr["REQQTY"]) : 0;
                otrr.TransferRequisitionUNI = otrreq;
                dm.TransferReceiveUNI = otrr;

                StoreTypeSCM ostore = new StoreTypeSCM();
                ostore.strTypeID = !rdr.IsDBNull(rdr.GetOrdinal("STORETYPE")) ? (string)rdr["STORETYPE"] : "";
                ostore.TypeTitle = !rdr.IsDBNull(rdr.GetOrdinal("STORETYPENAME")) ? (string)rdr["STORETYPENAME"] : "";
                dm.StoreType = ostore;

                Majorgroup omajor = new Majorgroup();
                omajor.MajorgrpID = (string)rdr["MAJORGROUPID"];
                omajor.Name = (string)rdr["MAJORGROUPNAME"];
                dm.Majorgroup = omajor;

                CompanySetup dc = new CompanySetup();
                dc.ID = (string)rdr["companyid"];
                dc.Name = (string)rdr["companyname"];
                dm.Company = dc;

                GroupDetails dg = new GroupDetails();
                dg.ID = (string)rdr["groupid"];
                dg.Name = (string)rdr["groupname"];
                dg.NameBeng = (string)rdr["groupnamebengali"];
                dm.GroupDetails = dg;

                PacketType dpac = new PacketType();
                dpac.ID = (string)rdr["typeid"];
                dpac.Name = (string)rdr["typename"];
                dpac.NameBeng = (string)rdr["typenamebengali"];
                dm.PacketType = dpac;

                Units un = new Units();
                un.ID = (string)rdr["unitid"];
                un.Name = (string)rdr["unitname"];
                dm.Units = un;

                ModelSetup omodel = new ModelSetup();
                omodel.ID = (string)rdr["modelid"];
                omodel.Name = (string)rdr["modelname"];
                dm.ModelSetup = omodel;

                BrandSetup obrand = new BrandSetup();
                obrand.ID = (string)rdr["brandid"];
                obrand.Name = (string)rdr["brandname"];
                dm.BrandSetup = obrand;

                Warehouse oware = new Warehouse();
                oware.TypeID = !rdr.IsDBNull(rdr.GetOrdinal("StoreID")) ? (string)rdr["StoreID"] : "";
                oware.TypeName = !rdr.IsDBNull(rdr.GetOrdinal("StoreName")) ? (string)rdr["StoreName"] : "";
                dm.Warehouse = oware;

                drls.Add(dm);
            }
            rdr.Close();
            return drls;
        }
        #endregion

        #region GetStoreType
        public List<StoreTypeSCM> GetStoreType()
        {
            string packageName = "PKG_STORE_TYPE.GetStoreType";
            OracleParameter[] parameterList = new OracleParameter[]
                {
                    new OracleParameter("Cur_out",OracleDbType.RefCursor,DBNull.Value,ParameterDirection.Output)
                };
            return GetStoreType(packageName, parameterList);
        }

        private List<StoreTypeSCM> GetStoreType(string packageName, OracleParameter[] parameterList)
        {
            List<StoreTypeSCM> objStoretype = new List<StoreTypeSCM>();
            OracleDataReader rdr;
            rdr = DALHelper.ExecuteProcedure(connString, packageName, parameterList);
            while (rdr.Read())
            {
                StoreTypeSCM St = new StoreTypeSCM();
                St.strTypeID = rdr["str_type_id"].ToString();
                if (rdr["str_type_title"].ToString() != "")
                {
                    St.TypeTitle = rdr["str_type_title"].ToString();
                }
                else
                {
                    St.TypeTitle = "";
                }
                if (rdr["remarks"].ToString() != "")
                {
                    St.Remarks = rdr["remarks"].ToString();
                }
                else
                {
                    St.Remarks = "";
                }
                if (rdr["active"].ToString() != "")
                {
                    St.Active = Convert.ToChar(rdr["active"]);
                }
                objStoretype.Add(St);
            }
            rdr.Close();
            return objStoretype;
        }

        #endregion

        #region GetTRID
        public List<TransferRequisitionUNI> GetTRID(string store, string date)
        {
            string packageName = "PKG_UNIFORM.GET_TR_UNI";
            OracleParameter[] parameterList = new OracleParameter[] {
                new OracleParameter("Ref",OracleDbType.RefCursor,DBNull.Value,ParameterDirection.Output),
                new OracleParameter("Store",OracleDbType.Varchar2,6,store,ParameterDirection.Input),
                new OracleParameter("date",OracleDbType.Varchar2,20,date,ParameterDirection.Input)
            };
            List<TransferRequisitionUNI> oreq = new List<TransferRequisitionUNI>();
            OracleDataReader rdr;
            rdr = DALHelper.ExecuteProcedure(connString, packageName, parameterList);
            while (rdr.Read())
            {
                TransferRequisitionUNI po = new TransferRequisitionUNI();
                po.ID = (string)rdr["tr_id"];
                oreq.Add(po);
            }
            rdr.Close();
            return oreq;
        }
        #endregion

        #region GetTRDATE
        public List<TransferRequisitionUNI> GetTRDATE(string store)
        {
            string packageName = "PKG_UNIFORM.GET_TRDATE_UNI";
            OracleParameter[] parameterList = new OracleParameter[] {
                new OracleParameter("Ref",OracleDbType.RefCursor,DBNull.Value,ParameterDirection.Output),
                new OracleParameter("Store",OracleDbType.Varchar2,6,store,ParameterDirection.Input)
            };
            List<TransferRequisitionUNI> oreq = new List<TransferRequisitionUNI>();
            OracleDataReader rdr;
            rdr = DALHelper.ExecuteProcedure(connString, packageName, parameterList);
            while (rdr.Read())
            {
                TransferRequisitionUNI po = new TransferRequisitionUNI();
                po.RequisitionDate = Convert.ToDateTime(rdr["DT"].ToString());
                oreq.Add(po);
            }
            rdr.Close();
            return oreq;
        }


        #endregion

        #region GetTRDetails


        public List<TransferRequisitionUNI> GetTRDetails(string trid)
        {
            string packageName = "PKG_UNIFORM.GET_TR_DETAILS_UNI";
            OracleParameter[] parameterList = new OracleParameter[] {
                new OracleParameter("Ref",OracleDbType.RefCursor,DBNull.Value,ParameterDirection.Output),
                new OracleParameter("TRID",OracleDbType.Varchar2,15,trid,ParameterDirection.Input)
            };
            return GetTRList(packageName, parameterList);
        }
        private List<TransferRequisitionUNI> GetTRList(string packageName, OracleParameter[] parameterList)
        {
            List<TransferRequisitionUNI> oreq = new List<TransferRequisitionUNI>();
            OracleDataReader rdr;
            rdr = DALHelper.ExecuteProcedure(connString, packageName, parameterList);
            while (rdr.Read())
            {
                TransferRequisitionUNI po = new TransferRequisitionUNI();
                po.ID = (string)rdr["tr_id"];
                po.TrQty = float.Parse(rdr["RQ_QTY"].ToString());
                po.TrrQty = float.Parse(rdr["TRR_QTY"].ToString());
                po.StockQty = !rdr.IsDBNull(rdr.GetOrdinal("StockQty")) ? Convert.ToSingle(rdr["StockQty"]) : 0;
                po.EmpID = !rdr.IsDBNull(rdr.GetOrdinal("EMP_ID")) ? rdr["EMP_ID"].ToString() : "";//
                PriorityTypeSCM opriority = new PriorityTypeSCM();
                opriority.TypeID = (string)rdr["PRIORITY_TYPE"];
                opriority.TypeTitle = (string)rdr["PriorityName"];
                po.PriorityTypeSCM = opriority;

                Warehouse owh = new Warehouse();
                owh.TypeID = (string)rdr["str_id"];
                owh.TypeName = !rdr.IsDBNull(rdr.GetOrdinal("StoreName")) ? (string)rdr["StoreName"] : "";
                owh.ToTypeID = (string)rdr["TO_STR_ID"];
                owh.ToTypeName = !rdr.IsDBNull(rdr.GetOrdinal("ToStoreName")) ? (string)rdr["ToStoreName"] : "";
                po.Warehouse = owh;

                ItemMasterUNI omas = new ItemMasterUNI();
                omas.ID = (string)rdr["prod_id"];
                omas.Name = (string)rdr["ItemName"];

                PacketType opac = new PacketType();
                opac.ID = (string)rdr["prod_type_id"];
                opac.Name = (string)rdr["PacketType"];
                omas.PacketType = opac;

                GroupDetails ogrp = new GroupDetails();
                ogrp.ID = (string)rdr["prod_grp_id"];
                ogrp.Name = (string)rdr["ItemGroup"];
                omas.GroupDetails = ogrp;

                CompanySetup ocomp = new CompanySetup();
                ocomp.ID = (string)rdr["prod_comp_id"];
                ocomp.Name = (string)rdr["ItemCompany"];
                omas.Company = ocomp;

                Units ounit = new Units();
                ounit.ID = (string)rdr["prod_unit_id"];
                ounit.Name = (string)rdr["UnitName"];
                omas.Units = ounit;

                BrandSetup obrand = new BrandSetup();
                obrand.ID = (string)rdr["prod_brnd_id"];
                obrand.Name = (string)rdr["BrandName"];
                omas.BrandSetup = obrand;

                ModelSetup omodel = new ModelSetup();
                omodel.ID = (string)rdr["prod_model_id"];
                omodel.Name = (string)rdr["ModelName"];
                omas.ModelSetup = omodel;

                Majorgroup omajor = new Majorgroup();
                omajor.MajorgrpID = (string)rdr["PROD_MAJOR_GRP_ID"];
                omajor.Name = (string)rdr["MajorGroup"];
                omas.Majorgroup = omajor;

                StoreTypeSCM ostrtype = new StoreTypeSCM();
                ostrtype.strTypeID = (string)rdr["STR_TYPE_ID"];
                ostrtype.TypeTitle = (string)rdr["StoreType"];
                omas.StoreType = ostrtype;

                po.ItemMasterUNI = omas;




                oreq.Add(po);
            }
            rdr.Close();
            return oreq;
        }
        #endregion

        #region GetDrugDetailsBatch
        public List<MaterialReceiveUNI> GetItemDetBatchTransfer(string trid, string itemid, string storeid, string emp_id)
        {
            string packageName = "PKG_UNIFORM.GET_TR_ITEMDET_UNI";
            OracleParameter[] parameterList = new OracleParameter[] {
                new OracleParameter("Ref",OracleDbType.RefCursor,DBNull.Value,ParameterDirection.Output),
                new OracleParameter("TRID",OracleDbType.Varchar2,15,trid,ParameterDirection.Input),
                new OracleParameter("ItemID",OracleDbType.Varchar2,7,itemid,ParameterDirection.Input),
                new OracleParameter("StoreID",OracleDbType.Varchar2,6,storeid,ParameterDirection.Input),
                 new OracleParameter("emp_id",OracleDbType.Varchar2,6,emp_id,ParameterDirection.Input)
            };
            List<MaterialReceiveUNI> omaterialrec = new List<MaterialReceiveUNI>();
            OracleDataReader rdr;
            rdr = DALHelper.ExecuteProcedure(connString, packageName, parameterList);
            while (rdr.Read())
            {

                MaterialReceiveUNI oitmorder = new MaterialReceiveUNI();
                oitmorder.BatchID = (string)rdr["BATCH_ID"];
                oitmorder.ID = (string)rdr["MRRID"];
                oitmorder.ExpDate = DateTime.Parse(rdr["EXP_DATE"].ToString());
                oitmorder.TransactionType = (string)rdr["TransactionType"];
                oitmorder.ChallanNo = (string)rdr["ChallanNo"];
                oitmorder.ChallanDate = DateTime.Parse(rdr["ChallanDate"].ToString());
                oitmorder.VoucherNo = (string)rdr["VoucherNo"];
                oitmorder.StockQty = float.Parse(rdr["QTY"].ToString());
                oitmorder.EmpID = (string)rdr["Emp_id"];

                AH.INVMS.MODEL.PurchaseOrder opo = new AH.INVMS.MODEL.PurchaseOrder();
                opo.ID = (string)rdr["POID"];

                AH.INVMS.MODEL.PurchaseRequisition opr = new AH.INVMS.MODEL.PurchaseRequisition();
                opr.ID = (string)rdr["PRID"];
                opr.RequisitionQty = float.Parse(rdr["TrQty"].ToString());
                opo.PurchaseRequisition = opr;
                oitmorder.PurchaseOrder = opo;


                //Warehouse ophr = new Warehouse();
                //ophr.ToTypeID = (string)rdr["PHR_ID"];
                //ophr.ToTypeName = (string)rdr["PharmacyName"];
                //oitmorder.Warehouse = ophr;

                ItemOrderUNI oitm = new ItemOrderUNI();
                oitm.Rate = float.Parse(rdr["Rate"].ToString());
                oitm.SlRate = float.Parse(rdr["SlRate"].ToString());
                oitm.VAT = float.Parse(rdr["Vat"].ToString());
                oitm.Discount = float.Parse(rdr["Discount"].ToString());

                ItemMasterUNI omaster = new ItemMasterUNI();
                omaster.ID = (string)rdr["ITEM_ID"];
                omaster.Name = (string)rdr["ItemName"];

                CompanySetup ocompsetup = new CompanySetup();
                ocompsetup.ID = (string)rdr["COMP_ID"];
                ocompsetup.Name = (string)rdr["CompanyName"];
                omaster.Company = ocompsetup;

                GroupDetails ogroup = new GroupDetails();
                ogroup.ID = (string)rdr["GRP_ID"];
                ogroup.Name = (string)rdr["GroupName"];
                omaster.GroupDetails = ogroup;

                Units ounit = new Units();
                ounit.ID = (string)rdr["UNIT_ID"];
                ounit.Name = (string)rdr["UnitName"];
                omaster.Units = ounit;

                PacketType otype = new PacketType();
                otype.ID = (string)rdr["TYPE_ID"];
                otype.Name = (string)rdr["PacketType"];
                omaster.PacketType = otype;

                BrandSetup obrand = new BrandSetup();
                obrand.ID = (string)rdr["BrandID"];
                omaster.BrandSetup = obrand;

                ModelSetup omodel = new ModelSetup();
                omodel.ID = (string)rdr["ModelID"];
                omaster.ModelSetup = omodel;

                StoreTypeSCM ostrtype = new StoreTypeSCM();
                ostrtype.strTypeID = (string)rdr["str_type_id"];
                omaster.StoreType = ostrtype;

                Majorgroup omajor = new Majorgroup();
                omajor.MajorgrpID = (string)rdr["major_grp_id"];
                omaster.Majorgroup = omajor;

                oitm.ItemMasterUNI = omaster;
                oitmorder.ItemOrderUNI = oitm;

                omaterialrec.Add(oitmorder);

            }
            rdr.Close();
            return omaterialrec;
        }
        #endregion

        #region SaveTransferReceive
        public string SaveTransferReceive(TransferReceiveUNI otr)
        {
            string packageName = "PKG_UNIFORM.SAVE_TRR_UNI";
            OracleParameter[] parameterList = new OracleParameter[] {
                new OracleParameter("eRows",OracleDbType.Int32,5,null,ParameterDirection.Output),
                new OracleParameter("TRRID",OracleDbType.Varchar2,15,otr.ID,ParameterDirection.Output),
                new OracleParameter("FromStore",OracleDbType.Varchar2,6,otr.Warehouse.TypeID,ParameterDirection.Input),  
                new OracleParameter("ToStore",OracleDbType.Varchar2,6,otr.Warehouse.ToTypeID,ParameterDirection.Input), 
                new OracleParameter("POID",OracleDbType.Varchar2,15,otr.MaterialReceiveUNI.PurchaseOrder.ID,ParameterDirection.Input),           
                new OracleParameter("PRID",OracleDbType.Varchar2,15,otr.MaterialReceiveUNI.PurchaseOrder.PurchaseRequisition.ID,ParameterDirection.Input),
                new OracleParameter("MRRID",OracleDbType.Varchar2,15,otr.MaterialReceiveUNI.ID,ParameterDirection.Input),
                new OracleParameter("TRID",OracleDbType.Varchar2,15,otr.TransferRequisitionUNI.ID,ParameterDirection.Input),
                new OracleParameter("TransactionType",OracleDbType.Varchar2,2,otr.MaterialReceiveUNI.TransactionType,ParameterDirection.Input),                               
                new OracleParameter("TransactionDate",OracleDbType.Date,otr.TrrDate,ParameterDirection.Input),                                
                new OracleParameter("TrrType",OracleDbType.Varchar2,1,otr.TrrType,ParameterDirection.Input),
                new OracleParameter("ChallanNo",OracleDbType.Varchar2,30,otr.MaterialReceiveUNI.ChallanNo,ParameterDirection.Input),
                new OracleParameter("ChallanDate",OracleDbType.Date,otr.MaterialReceiveUNI.ChallanDate,ParameterDirection.Input),
                new OracleParameter("VoucherNo",OracleDbType.Varchar2,10,otr.MaterialReceiveUNI.VoucherNo,ParameterDirection.Input),
                new OracleParameter("Remarks",OracleDbType.Varchar2,200,otr.Remarks,ParameterDirection.Input),
                new OracleParameter("TrrDetails",OracleDbType.Varchar2,32000,otr.TrrDetails,ParameterDirection.Input),
                new OracleParameter("EntryBy",OracleDbType.Varchar2,20,otr.EntryParameter.EntryBy,ParameterDirection.Input),
                new OracleParameter("CompanyID",OracleDbType.Varchar2,2,otr.EntryParameter.CompanyID,ParameterDirection.Input),
                new OracleParameter("LocationID",OracleDbType.Varchar2,2,otr.EntryParameter.LocationID,ParameterDirection.Input),
                new OracleParameter("MachineID",OracleDbType.Varchar2,20,otr.EntryParameter.MachineID,ParameterDirection.Input)
            };
            short i = DALHelper.Insert(connString, packageName, parameterList);
            OracleParameter prm = parameterList[1];
            string regno = (string)(OracleString)prm.Value;
            return regno;
        }
        #endregion

        #region GetTRDetSearchStorewise
        public List<TransferRequisitionUNI> GetTRDetSearchStorewise(string strid)
        {
            string packageName = "PKG_UNIFORM.GET_TRNO_Substore_UNI";
            OracleParameter[] paramterList = new OracleParameter[]{
                new OracleParameter("Ref",OracleDbType.RefCursor,DBNull.Value,ParameterDirection.Output),
                new OracleParameter("StoreID",OracleDbType.Varchar2,4,strid,ParameterDirection.Input)
                //new OracleParameter("Unit",OracleDbType.Varchar2,15,unitid,ParameterDirection.Input)
            };
            return GetTRSearch(packageName, paramterList);
        }
        private List<TransferRequisitionUNI> GetTRSearch(string packageName, OracleParameter[] paramterList)
        {

            List<TransferRequisitionUNI> opurreq = new List<TransferRequisitionUNI>();
            OracleDataReader rdr;
            rdr = DALHelper.ExecuteProcedure(connString, packageName, paramterList);
            while (rdr.Read())
            {
                TransferRequisitionUNI dem = new TransferRequisitionUNI();
                dem.ID = (string)rdr["tr_id"];

                dem.RequisitionDate = DateTime.Parse(rdr["rq_date"].ToString());
                //dem.RequisitionBy = !rdr.IsDBNull(rdr.GetOrdinal("REQUISITIONBYNAME")) ? (string)rdr["REQUISITIONBYNAME"] : "";


                Warehouse ophr = new Warehouse();
                ophr.TypeID = (string)rdr["str_id"];
                ophr.TypeName = !rdr.IsDBNull(rdr.GetOrdinal("FromStore")) ? (string)rdr["FromStore"] : "";
                ophr.ToTypeID = (string)rdr["to_str_id"];
                ophr.ToTypeName = !rdr.IsDBNull(rdr.GetOrdinal("ToStore")) ? (string)rdr["ToStore"] : "";
                dem.Warehouse = ophr;
                opurreq.Add(dem);
            }
            rdr.Close();
            return opurreq;
        }
        #endregion

        #region GetStoreTypeTransferReqGMTQ
        public List<StoreTypeSCM> GetStoreTypeTransferReqGMTQ()
        {
            string packageName = "PKG_STORE_TYPE.GetStoreTypeGMAMTransferReq";
            OracleParameter[] parameterList = new OracleParameter[]
                {
                    new OracleParameter("Cur_out",OracleDbType.RefCursor,DBNull.Value,ParameterDirection.Output)
                };
            return GetStoreType(packageName, parameterList);
        }
        #endregion

        #region GetPriorityType
        public List<PriorityTypeSCM> GetPriorityType()
        {
            string packageName = "PKG_INVENTORY_SETUP.GetPriorityType";
            OracleParameter[] parameterList = new OracleParameter[]
                {
                    new OracleParameter("TestCursor",OracleDbType.RefCursor,DBNull.Value,ParameterDirection.Output)
                };
            return GetPriority(packageName, parameterList);
        }
        private List<PriorityTypeSCM> GetPriority(string packageName, OracleParameter[] parameterList)
        {
            List<PriorityTypeSCM> objprioritytype = new List<PriorityTypeSCM>();
            OracleDataReader rdr;
            rdr = DALHelper.ExecuteProcedure(connString, packageName, parameterList);
            while (rdr.Read())
            {
                PriorityTypeSCM St = new PriorityTypeSCM();
                St.TypeID = rdr["type_id"].ToString();
                if (rdr["type_title"].ToString() != "")
                {
                    St.TypeTitle = rdr["type_title"].ToString();
                }
                else
                {
                    St.TypeTitle = "";
                }
                if (rdr["remarks"].ToString() != "")
                {
                    St.Remarks = rdr["remarks"].ToString();
                }
                else
                {
                    St.Remarks = "";
                }


                if (rdr["active"].ToString() != "")
                {
                    St.Active = Convert.ToChar(rdr["active"]);
                }
                objprioritytype.Add(St);
            }
            rdr.Close();
            return objprioritytype;
        }

        #endregion

        #region GetSubStoreForTransfer

        public List<ItemMasterUNI> GetSubStoreForTransfer(string storeid, string searchname, Int16 searchtype)
        {
            string packageName = "PKG_UNIFORM.GET_SubStoreItemsTrans_UNI";
            OracleParameter[] parameterList = new OracleParameter[] {
                new OracleParameter("ref",OracleDbType.RefCursor,DBNull.Value,ParameterDirection.Output),
                new OracleParameter("Store",OracleDbType.Varchar2,2,storeid,ParameterDirection.Input),
                new OracleParameter("SearchName",OracleDbType.Varchar2,500,searchname,ParameterDirection.Input),
                new OracleParameter("SearchType",OracleDbType.Int16,searchtype,ParameterDirection.Input)
              
            };
            return GetItems(packageName, parameterList);
        }
        private List<ItemMasterUNI> GetItems(string packageName, OracleParameter[] parameterList)
        {
            List<ItemMasterUNI> drls = new List<ItemMasterUNI>();
            OracleDataReader rdr;
            rdr = DALHelper.ExecuteProcedure(connString, packageName, parameterList);
            while (rdr.Read())
            {
                ItemMasterUNI dm = new ItemMasterUNI();
                dm.ID = (string)rdr["itemid"];
                dm.Name = (string)rdr["itemname"];
                dm.NameBeng = (string)rdr["itemnamebengali"];
                dm.ReorderQty = int.Parse(rdr["ReorderQty"].ToString());
                dm.ReorderCycle = int.Parse(rdr["ReorderCycle"].ToString());
                dm.Priority = int.Parse(rdr["Priority"].ToString());
                dm.SerialPriority = int.Parse(rdr["SerialPriority"].ToString());
                dm.Day = DateTime.Parse(rdr["Day"].ToString());
                dm.Remarks = !rdr.IsDBNull(rdr.GetOrdinal("Remarks")) ? (string)rdr["Remarks"] : "";
                //dm.StoreType = (string)rdr["STORETYPE"];
                dm.IsExpDate = !rdr.IsDBNull(rdr.GetOrdinal("ISEXPREQ")) ? (string)rdr["ISEXPREQ"] : "";
                dm.IsSerial = !rdr.IsDBNull(rdr.GetOrdinal("IS_SERIAL_REQ")) ? (string)rdr["IS_SERIAL_REQ"] : "";
                dm.IsBillable = !rdr.IsDBNull(rdr.GetOrdinal("IS_BILLABLE")) ? (string)rdr["IS_BILLABLE"] : "";
                dm.IsWarranty = !rdr.IsDBNull(rdr.GetOrdinal("IS_WARRANTY_APP")) ? (string)rdr["IS_WARRANTY_APP"] : "";

                dm.Urate = !rdr.IsDBNull(rdr.GetOrdinal("Rate")) ? Convert.ToSingle(rdr["Rate"]) : 0;
                dm.VAT = !rdr.IsDBNull(rdr.GetOrdinal("Vat")) ? Convert.ToSingle(rdr["Vat"]) : 0;
                dm.Discount = !rdr.IsDBNull(rdr.GetOrdinal("DISCOUNT")) ? Convert.ToSingle(rdr["DISCOUNT"]) : 0;
                dm.Rackrate = !rdr.IsDBNull(rdr.GetOrdinal("Rackrate")) ? Convert.ToSingle(rdr["Rackrate"]) : 0;
                dm.Slrate = !rdr.IsDBNull(rdr.GetOrdinal("Slrate")) ? Convert.ToSingle(rdr["Slrate"]) : 0;
                dm.StockQty = !rdr.IsDBNull(rdr.GetOrdinal("Stock")) ? Convert.ToSingle(rdr["Stock"]) : 0;


                StoreTypeSCM ostore = new StoreTypeSCM();
                ostore.strTypeID = !rdr.IsDBNull(rdr.GetOrdinal("STORETYPE")) ? (string)rdr["STORETYPE"] : "";
                ostore.TypeTitle = !rdr.IsDBNull(rdr.GetOrdinal("STORETYPENAME")) ? (string)rdr["STORETYPENAME"] : "";
                dm.StoreType = ostore;

                Majorgroup omajor = new Majorgroup();
                omajor.MajorgrpID = (string)rdr["MAJORGROUPID"];
                omajor.Name = (string)rdr["MAJORGROUPNAME"];
                dm.Majorgroup = omajor;

                CompanySetup dc = new CompanySetup();
                dc.ID = (string)rdr["companyid"];
                dc.Name = (string)rdr["companyname"];
                dm.Company = dc;

                GroupDetails dg = new GroupDetails();
                dg.ID = (string)rdr["groupid"];
                dg.Name = (string)rdr["groupname"];
                dg.NameBeng = (string)rdr["groupnamebengali"];
                dm.GroupDetails = dg;

                PacketType dpac = new PacketType();
                dpac.ID = (string)rdr["typeid"];
                dpac.Name = (string)rdr["typename"];
                dpac.NameBeng = (string)rdr["typenamebengali"];
                dm.PacketType = dpac;

                Units un = new Units();
                un.ID = (string)rdr["unitid"];
                un.Name = (string)rdr["unitname"];
                dm.Units = un;

                ModelSetup omodel = new ModelSetup();
                omodel.ID = (string)rdr["modelid"];
                omodel.Name = (string)rdr["modelname"];
                dm.ModelSetup = omodel;

                BrandSetup obrand = new BrandSetup();
                obrand.ID = (string)rdr["brandid"];
                obrand.Name = (string)rdr["brandname"];
                dm.BrandSetup = obrand;

                Warehouse oware = new Warehouse();
                oware.TypeID = !rdr.IsDBNull(rdr.GetOrdinal("StoreID")) ? (string)rdr["StoreID"] : "";
                oware.TypeName = !rdr.IsDBNull(rdr.GetOrdinal("StoreName")) ? (string)rdr["StoreName"] : "";
                dm.Warehouse = oware;

                drls.Add(dm);
            }
            rdr.Close();
            return drls;
        }
        #endregion

        #region GetLoadStoreByType
        public List<WarehouseConfig> GetLoadStoreByType(string type)
        {
            string packageName = "PKG_WAREHOUSE.LoadwarehouseBytype";
            OracleParameter[] parameterList = new OracleParameter[]
                {
                    new OracleParameter("Cur_out",OracleDbType.RefCursor,DBNull.Value,ParameterDirection.Output),
                    new OracleParameter("Type",OracleDbType.Varchar2,4,type,ParameterDirection.Input)
                };
            return GetStoreByStrType(packageName, parameterList);
        }
        private List<WarehouseConfig> GetStoreByStrType(string packageName, OracleParameter[] parameterList)
        {
            List<WarehouseConfig> objWH = new List<WarehouseConfig>();
            OracleDataReader rdr;
            rdr = DALHelper.ExecuteProcedure(connString, packageName, parameterList);
            while (rdr.Read())
            {
                WarehouseConfig wh = new WarehouseConfig();
                wh.Whid = (string)rdr["StoreID"];
                wh.WhName = (string)rdr["StoreName"];
                wh.Typeid = (string)rdr["StoreTypeID"];
                wh.TypeName = (string)rdr["StoreTypeName"];

                objWH.Add(wh);
            }
            rdr.Close();
            return objWH;
        }
        #endregion

        #region GetStoreTypeGMAM
        public List<StoreTypeSCM> GetStoreTypeGMAM()
        {
            string packageName = "PKG_STORE_TYPE.GetStoreTypeGMAM";
            OracleParameter[] parameterList = new OracleParameter[]
                {
                    new OracleParameter("Cur_out",OracleDbType.RefCursor,DBNull.Value,ParameterDirection.Output)
                };
            return GetStoreType(packageName, parameterList);
        }
        #endregion

        #region GetIssueDetails
        public List<ItemIssueUNI> GetIssueDetails(string issueid)
        {
            string packageName = "PKG_UNIFORM.GET_ISSUE_DETAILS_UNI";
            OracleParameter[] parameterList = new OracleParameter[]{
                new OracleParameter("Ref",OracleDbType.RefCursor,DBNull.Value,ParameterDirection.Output),
                new OracleParameter("IssueID",OracleDbType.Varchar2,15,issueid,ParameterDirection.Input)
            };
            return GetIssueDetailsForAll(packageName, parameterList);
        }
        private List<ItemIssueUNI> GetIssueDetailsForAll(string packageName, OracleParameter[] parameterList)
        {
            List<ItemIssueUNI> oissue = new List<ItemIssueUNI>();
            OracleDataReader rdr;
            rdr = DALHelper.ExecuteProcedure(connString, packageName, parameterList);
            while (rdr.Read())
            {
                ItemIssueUNI it = new ItemIssueUNI();
                it.ID = (string)rdr["ISSUEID"];
                it.DRID = (string)rdr["DRID"];
                it.IssueQty = float.Parse(rdr["IssueQty"].ToString());
                it.ReturnQty = float.Parse(rdr["RETURNQTY"].ToString());
                it.CompareQty = float.Parse(rdr["COMPAREQTY"].ToString());
                it.IssueDate = DateTime.Parse(rdr["IssueDate"].ToString());
                it.IssueType = (string)rdr["ISSUETYPE"];
                it.BatchID = (string)rdr["BATCHNO"];
                it.ReqQty = float.Parse(rdr["RQQTY"].ToString());
                it.POQty = float.Parse(rdr["POQTY"].ToString());
                it.MrrQty = float.Parse(rdr["MRRQTY"].ToString());

                it.ExpDate = DateTime.Parse(rdr["EXPDATE"].ToString());

                Warehouse ostoreloc = new Warehouse();
                ostoreloc.TypeID = (string)rdr["STOREID"];
                ostoreloc.TypeName = (string)rdr["STORENAME"];
                it.Warehouse = ostoreloc;

                ItemOrderUNI oitmorder = new ItemOrderUNI();
                oitmorder.Rate = float.Parse(rdr["RATE"].ToString());
                oitmorder.VAT = float.Parse(rdr["VAT"].ToString());
                oitmorder.Discount = float.Parse(rdr["DISCOUNT"].ToString());
                oitmorder.StockQty = !rdr.IsDBNull(rdr.GetOrdinal("StockQty")) ? Convert.ToSingle(rdr["StockQty"]) : 0;

                ItemMasterUNI omaster = new ItemMasterUNI();
                omaster.ID = (string)rdr["ITEMID"];
                omaster.Name = (string)rdr["ItemName"];
                omaster.EmpID = (string)rdr["EMP_ID"].ToString();

                CompanySetup ocomp = new CompanySetup();
                ocomp.ID = (string)rdr["COMPANYID"];
                ocomp.Name = (string)rdr["ItemCompany"];
                omaster.Company = ocomp;

                GroupDetails ogrp = new GroupDetails();
                ogrp.ID = (string)rdr["PRODGRPID"];
                ogrp.Name = (string)rdr["ITEMGROUP"];
                omaster.GroupDetails = ogrp;

                Units ounit = new Units();
                ounit.ID = (string)rdr["PRODUNITID"];
                ounit.Name = (string)rdr["UNITNAME"];
                omaster.Units = ounit;

                PacketType otype = new PacketType();
                otype.ID = (string)rdr["PRODTYPEID"];
                otype.Name = (string)rdr["TYPENAME"];
                omaster.PacketType = otype;

                BrandSetup obrand = new BrandSetup();
                obrand.ID = (string)rdr["BRANDID"];
                obrand.Name = (string)rdr["BRANDNAME"];
                omaster.BrandSetup = obrand;

                ModelSetup omodel = new ModelSetup();
                omodel.ID = (string)rdr["MODELID"];
                omodel.Name = (string)rdr["MODELNAME"];
                omaster.ModelSetup = omodel;

                Majorgroup omajor = new Majorgroup();
                omajor.MajorgrpID = (string)rdr["MAJORGRPID"];
                omajor.Name = (string)rdr["MAJORGRPNAME"];
                omaster.Majorgroup = omajor;

                StoreTypeSCM ostrtype = new StoreTypeSCM();
                ostrtype.strTypeID = (string)rdr["STORETYPEID"];
                ostrtype.TypeTitle = (string)rdr["STORETYPENAME"];
                omaster.StoreType = ostrtype;

                oitmorder.ItemMasterUNI = omaster;
                it.ItemOrderUNI = oitmorder;

                oissue.Add(it);
            }
            rdr.Close();
            return oissue;
        }
        #endregion

        #region GetConsumerEmpInfoUNI
        public List<ConsumerInfo> GetConsumerEmpInfoUNI(string emp_id)
        {
            string packageName = "PKG_UNIFORM.GET_ConsumerEmpInfo_UNI";
            OracleParameter[] parameterList = new OracleParameter[] {
                new OracleParameter("Ref",OracleDbType.RefCursor,DBNull.Value,ParameterDirection.Output),
                new OracleParameter("emp_id",OracleDbType.Varchar2,10,emp_id,ParameterDirection.Input)
            };
            List<ConsumerInfo> oreq = new List<ConsumerInfo>();
            OracleDataReader rdr;
            rdr = DALHelper.ExecuteProcedure(connString, packageName, parameterList);
            while (rdr.Read())
            {
                ConsumerInfo po = new ConsumerInfo();
                po.TR_ID = (string)rdr["TR_ID"];
                po.TRR_ID = (string)rdr["TRR_ID"];
                po.PROD_NAME = (string)rdr["PROD_NAME"];
                po.ISSUED_QUANTITY = (string)rdr["ISSUED_QUANTITY"].ToString();
                po.ISSUE_DATE = (string)rdr["ISSUE_DATE"].ToString();
                po.IS_REC_BY_EMP = (string)rdr["IS_REC_BY_EMP"].ToString();
                po.IS_CONSUMED = (string)rdr["IS_CONSUMED"].ToString();

                oreq.Add(po);
            }
            rdr.Close();
            return oreq;
        }
        #endregion

        #region GetGroupByMajorGrp
        public List<GroupDetails> GetGroupByMajorGrp(string strtype, string majorgrp)
        {
            string packageName = "PKG_INVENTORY_SETUP.GET_GROUP_DETAILS";
            OracleParameter[] parameterList = new OracleParameter[]{
                new OracleParameter("ref",OracleDbType.RefCursor,DBNull.Value,ParameterDirection.Output),
                new OracleParameter("StoreType",OracleDbType.Varchar2,2,strtype,ParameterDirection.Input),
                new OracleParameter("MajorGroup",OracleDbType.Varchar2,2,majorgrp,ParameterDirection.Input)
              };
            return GetGroup(packageName, parameterList);
        }
        private List<GroupDetails> GetGroup(string packageName, OracleParameter[] parameterList)
        {
            List<GroupDetails> drgr = new List<GroupDetails>();
            OracleDataReader rdr;
            rdr = DALHelper.ExecuteProcedure(connString, packageName, parameterList);
            while (rdr.Read())
            {
                GroupDetails dg = new GroupDetails();
                dg.ID = (string)rdr["grp_id"].ToString();
                dg.Name = (string)rdr["Name"].ToString();
                dg.NameBeng = (string)rdr["name_beng"].ToString();
                dg.Remarks = !rdr.IsDBNull(rdr.GetOrdinal("Remarks")) ? (string)rdr["Remarks"] : "";

                StoreTypeSCM ostore = new StoreTypeSCM();
                ostore.strTypeID = (string)rdr["str_type_id"];
                ostore.TypeTitle = (string)rdr["STORETYPENAME"];
                dg.StoreType = ostore;

                Majorgroup omajor = new Majorgroup();
                omajor.MajorgrpID = (string)rdr["major_grp_id"];
                omajor.Name = (string)rdr["MAJORGROUPNAME"];
                dg.Majorgroup = omajor;

                drgr.Add(dg);
            }
            rdr.Close();
            return drgr;
        }
        #endregion

        #region GetMajorGrpByStrtype
        public List<Majorgroup> GetMajorGrpByStrtype(string strtype)
        {
            string packageName = "PKG_MAJOR_GROUP.GetMajorgroup";
            OracleParameter[] parameterList = new OracleParameter[]
            {
                new OracleParameter("Cur_out",OracleDbType.RefCursor,DBNull.Value,ParameterDirection.Output),
                new OracleParameter("StoreType",OracleDbType.Varchar2,2,strtype,ParameterDirection.Input)
            };
            return GetMajorGrp(packageName, parameterList);
        }
        private List<Majorgroup> GetMajorGrp(string packageName, OracleParameter[] parameterList)
        {
            List<Majorgroup> objStoretype = new List<Majorgroup>();
            OracleDataReader rdr;
            rdr = DALHelper.ExecuteProcedure(connString, packageName, parameterList);
            while (rdr.Read())
            {
                Majorgroup Mg = new Majorgroup();

                StoreTypeSCM ostore = new StoreTypeSCM();
                ostore.strTypeID = rdr["str_type_id"].ToString();
                Mg.StoreType = ostore;

                Mg.MajorgrpID = rdr["major_grp_id"].ToString();
                if (rdr["name"].ToString() != "")
                {
                    Mg.Name = rdr["name"].ToString();
                }
                else
                {
                    Mg.Name = "";
                }
                if (rdr["remarks"].ToString() != "")
                {
                    Mg.Remarks = rdr["remarks"].ToString();
                }
                else
                {
                    Mg.Remarks = "";
                }


                if (rdr["active"].ToString() != "")
                {
                    Mg.Active = Convert.ToChar(rdr["active"]);
                }
                objStoretype.Add(Mg);
            }
            rdr.Close();
            return objStoretype;
        }

        #endregion

        #region GetSubStoreStock
        public List<Substore> GetSubStoreStock(string substore)
        {
            string packageName = "PKG_UNIFORM.GET_STOCKLIST_SUBSTOREWISE_UNI";
            OracleParameter[] parameterList = new OracleParameter[] {
                new OracleParameter("Ref",OracleDbType.RefCursor,DBNull.Value,ParameterDirection.Output),
                new OracleParameter("SubStore",OracleDbType.Varchar2,5,substore,ParameterDirection.Input)
            };
            return GetSubStore(packageName, parameterList);
        }

        private List<Substore> GetSubStore(string packageName, OracleParameter[] parameterList)
        {
            List<Substore> ostock = new List<Substore>();
            OracleDataReader rdr;
            rdr = DALHelper.ExecuteProcedure(connString, packageName, parameterList);
            while (rdr.Read())
            {
                Substore osub = new Substore();

                ItemMaster oitm = new ItemMaster();
                oitm.ID = (string)rdr["ItemID"];
                oitm.Name = (string)rdr["ItemName"];
                oitm.ConsUnitID = (string)rdr["ConsUnitID"];
                oitm.ConsUnitName = (string)rdr["ConsUnitName"];

                CompanySetup ocomp = new CompanySetup();
                ocomp.ID = (string)rdr["CompanyID"];
                ocomp.Name = (string)rdr["CompanyName"];
                oitm.Company = ocomp;

                GroupDetails ogrp = new GroupDetails();
                ogrp.ID = (string)rdr["GroupID"];
                ogrp.Name = (string)rdr["GroupName"];
                oitm.GroupDetails = ogrp;

                Units ounit = new Units();
                ounit.ID = (string)rdr["UnitID"];
                ounit.Name = (string)rdr["UnitName"];
                oitm.Units = ounit;

                PacketType opack = new PacketType();
                opack.ID = (string)rdr["TypeID"];
                opack.Name = (string)rdr["TypeName"];
                oitm.PacketType = opack;

                ModelSetup omodel = new ModelSetup();
                omodel.ID = (string)rdr["ModelID"];
                omodel.Name = (string)rdr["ModelName"];
                oitm.ModelSetup = omodel;

                BrandSetup obrand = new BrandSetup();
                obrand.ID = (string)rdr["BrandID"];
                obrand.Name = (string)rdr["BrandName"];
                oitm.BrandSetup = obrand;


                oitm.Urate = !rdr.IsDBNull(rdr.GetOrdinal("Rate")) ? Convert.ToSingle(rdr["Rate"]) : 0;
                oitm.VAT = !rdr.IsDBNull(rdr.GetOrdinal("Vat")) ? Convert.ToSingle(rdr["Vat"]) : 0;
                oitm.Discount = !rdr.IsDBNull(rdr.GetOrdinal("DISCOUNT")) ? Convert.ToSingle(rdr["DISCOUNT"]) : 0;
                oitm.purchaseStock = !rdr.IsDBNull(rdr.GetOrdinal("PurStock")) ? Convert.ToSingle(rdr["PurStock"]) : 0;
                oitm.ConsStock = !rdr.IsDBNull(rdr.GetOrdinal("CONSTOCK")) ? Convert.ToSingle(rdr["CONSTOCK"]) : 0;

                osub.ItemMaster = oitm;

                Warehouse owarehouse = new Warehouse();
                owarehouse.TypeID = (string)rdr["StoreID"];
                owarehouse.TypeName = (string)rdr["StoreName"];
                osub.Warehouse = owarehouse;


                StoreTypeSCM ostrtype = new StoreTypeSCM();
                ostrtype.strTypeID = (string)rdr["StoreTypeID"];
                ostrtype.TypeTitle = (string)rdr["StoreTypeName"];
                osub.StoreType = ostrtype;

                ostock.Add(osub);
            }
            rdr.Close();
            return ostock;
        }

        #endregion


        //--------------testpurpose treeview-----------
        #region GetTRInTreeUNI
        public List<TRIssueReportUNIRO> GetTRInTreeUNI()
        {
            string packageName = "PKG_UNIFORM.GET_TR_InTree_UNI";
            OracleParameter[] parameterList = new OracleParameter[] {
                new OracleParameter("ref",OracleDbType.RefCursor,DBNull.Value,ParameterDirection.Output)
            };
            return GetTRInTreeUNI(packageName, parameterList);
        }
        private List<TRIssueReportUNIRO> GetTRInTreeUNI(string packageName, OracleParameter[] parameterList)
        {
            List<TRIssueReportUNIRO> osales = new List<TRIssueReportUNIRO>();
            OracleDataReader rdr;
            rdr = DALHelper.ExecuteProcedure(connString, packageName, parameterList);
            while (rdr.Read())
            {
                TRIssueReportUNIRO osal = new TRIssueReportUNIRO();
                osal.TRID = (string)rdr["TR_ID"];
                osal.ToStoreID = !rdr.IsDBNull(rdr.GetOrdinal("TO_STR_ID")) ? (string)rdr["TO_STR_ID"] : "";
                osal.ToStoreName = !rdr.IsDBNull(rdr.GetOrdinal("WH_NAME")) ? (string)rdr["WH_NAME"] : "";
                osal.EntryDate = Convert.ToDateTime(rdr["DT"]);
               

                osales.Add(osal);
            }
            rdr.Close();
            return osales;
        }
        #endregion

        //========================================Report============================================================================================================

        #region GetTRreport
        public List<TRReportUNIRO> GetTRreport(string trid)
        {
            string packageName = "PKG_UNIFORM.GET_TR_REPORT_UNI";
            OracleParameter[] parameterList = new OracleParameter[]{
                new OracleParameter("Ref",OracleDbType.RefCursor,DBNull.Value,ParameterDirection.Output),
                new OracleParameter("TRID",OracleDbType.Varchar2,15,trid,ParameterDirection.Input)
            };
            List<TRReportUNIRO> otrreport = new List<TRReportUNIRO>();
            OracleDataReader rdr;
            rdr = DALHelper.ExecuteProcedure(connString, packageName, parameterList);
            while (rdr.Read())
            {
                TRReportUNIRO ort = new TRReportUNIRO();
                ort.TRID = (string)rdr["TRID"];
                ort.RequisitionDate = DateTime.Parse(rdr["RequisitionDate"].ToString());
                ort.DepartmentID = (string)rdr["DepartmentID"];
                ort.DEPARTMENTNAME = !rdr.IsDBNull(rdr.GetOrdinal("DEPARTMENTNAME")) ? (string)rdr["DEPARTMENTNAME"] : "";
                ort.DEPTUNITID = !rdr.IsDBNull(rdr.GetOrdinal("DEPTUNITID")) ? (string)rdr["DEPTUNITID"] : "";
                ort.DEPTUNITNAME = !rdr.IsDBNull(rdr.GetOrdinal("DEPTUNITNAME")) ? (string)rdr["DEPTUNITNAME"] : "";
                ort.PRIORITY_TYPE = (string)rdr["PRIORITY_TYPE"];
                ort.PriorityName = (string)rdr["PriorityName"];
                ort.ItemID = (string)rdr["ItemID"];
                ort.ItemName = (string)rdr["ItemName"];
                ort.UnitID = (string)rdr["UnitID"];
                ort.UnitName = (string)rdr["UnitName"];
                ort.CompanyID = (string)rdr["CompanyID"];
                ort.CompanyName = (string)rdr["CompanyName"];
                ort.GroupID = (string)rdr["GroupID"];
                ort.GroupName = (string)rdr["GroupName"];
                ort.BrandID = !rdr.IsDBNull(rdr.GetOrdinal("BrandID")) ? (string)rdr["BrandID"] : "";
                ort.BrandName = !rdr.IsDBNull(rdr.GetOrdinal("BrandName")) ? (string)rdr["BrandName"] : "";
                ort.ModelID = !rdr.IsDBNull(rdr.GetOrdinal("ModelID")) ? (string)rdr["ModelID"] : "";
                ort.ModelName = !rdr.IsDBNull(rdr.GetOrdinal("ModelName")) ? (string)rdr["ModelName"] : "";
                ort.Remarks = !rdr.IsDBNull(rdr.GetOrdinal("Remarks")) ? (string)rdr["Remarks"] : "";
                ort.ReqQty = !rdr.IsDBNull(rdr.GetOrdinal("RequisitionQty")) ? Convert.ToSingle(rdr["RequisitionQty"]) : 0;
                ort.STOCK = !rdr.IsDBNull(rdr.GetOrdinal("STOCK")) ? Convert.ToSingle(rdr["STOCK"]) : 0;
                ort.ReqByName = !rdr.IsDBNull(rdr.GetOrdinal("ReqByName")) ? (string)rdr["ReqByName"] : "";
                ort.FromstoreID = (string)rdr["FromStoreID"];
                ort.FromstoreName = (string)rdr["FromStoreName"];
                ort.ToStoreID = (string)rdr["ToStoreID"];
                ort.ToStoreName = (string)rdr["ToStoreName"];
                ort.EmpID = (string)rdr["emp_id"];
                otrreport.Add(ort);
            }
            rdr.Close();
            return otrreport;
        }
        #endregion

        #region SalesReport
        public List<SalesReportUNIRO> GetSalesReport(string issueid)
        {
            string packageName = "PKG_SALES_REPORT.Get_Sales";
            OracleParameter[] parameterList = new OracleParameter[] {
                new OracleParameter("ref",OracleDbType.RefCursor,DBNull.Value,ParameterDirection.Output),
                new OracleParameter("IssueID",OracleDbType.Varchar2,15,issueid,ParameterDirection.Input)
            };
            return GetSales(packageName, parameterList);
        }
        private List<SalesReportUNIRO> GetSales(string packageName, OracleParameter[] parameterList)
        {
            List<SalesReportUNIRO> osales = new List<SalesReportUNIRO>();
            OracleDataReader rdr;
            rdr = DALHelper.ExecuteProcedure(connString, packageName, parameterList);
            while (rdr.Read())
            {
                SalesReportUNIRO osal = new SalesReportUNIRO();
                osal.Issue_id = (string)rdr["Issue_id"];
                osal.Str_id = (string)rdr["Str_id"];
                osal.StoreTitle = (string)rdr["StoreName"];
                osal.SubStoreID = !rdr.IsDBNull(rdr.GetOrdinal("SUBSTOREID")) ? (string)rdr["SUBSTOREID"] : "";
                osal.SubStoreName = !rdr.IsDBNull(rdr.GetOrdinal("SUBSTORENAME")) ? (string)rdr["SUBSTORENAME"] : "";
                osal.DRID = (string)rdr["REQID"];
                osal.DeptID = (string)rdr["DeptID"];
                osal.DeptName = (string)rdr["DEPARTMENTNAME"];
                osal.PatientDetails = !rdr.IsDBNull(rdr.GetOrdinal("DEPTUNITNAME")) ? (string)rdr["DEPTUNITNAME"] : "";
                osal.UnitID = (string)rdr["UNITID"];
                osal.UnitName = (string)rdr["DEPTUNITNAME"];
                osal.ItemGroup = (string)rdr["GROUPNAME"];
                osal.ItemType = (string)rdr["TYPENAME"];
                osal.ItemUnit = (string)rdr["UNITNAME"];
                osal.ItemName = (string)rdr["ITEMNAME"];
                osal.ItemCompany = (string)rdr["COMPANYNAME"];
                osal.ItemBrand = (string)rdr["BRANDNAME"];
                osal.ItemModel = (string)rdr["MODELNAME"];
                osal.ReqQty = float.Parse(rdr["ReqQty"].ToString());
                osal.IssueQty = float.Parse(rdr["IssueQty"].ToString());
                osal.Urate = float.Parse(rdr["URATE"].ToString());
                osal.Vat = !rdr.IsDBNull(rdr.GetOrdinal("VAT")) ? Convert.ToSingle(rdr["VAT"]) : 0;
                osal.Disc = !rdr.IsDBNull(rdr.GetOrdinal("DISC")) ? Convert.ToSingle(rdr["DISC"]) : 0;
                osal.EntryBy = (string)rdr["EntryBy"];
                osal.EntryDate = DateTime.Parse(rdr["EntryDate"].ToString());
                osal.ENTRY_BY_NAME = (string)rdr["ENTRY_BY_NAME"];
                osal.BatchNo = (string)rdr["BATCHNO"];
                osal.IssueUnitName = (string)rdr["ISSUEUNITNAME"];
                osal.UnitRate = float.Parse(rdr["UnitUrate"].ToString());

                osales.Add(osal);
            }
            rdr.Close();
            return osales;
        }
        #endregion

        #region TransferIssueReport
        public List<TRIssueReportUNIRO> GetTransferIssueReport(string trrid)
        {
            string packageName = "PKG_TRR.Get_Transfer_Issue";
            OracleParameter[] parameterList = new OracleParameter[] {
                new OracleParameter("ref",OracleDbType.RefCursor,DBNull.Value,ParameterDirection.Output),
                new OracleParameter("TRRID",OracleDbType.Varchar2,15,trrid,ParameterDirection.Input)
            };
            return GetTransferIssue(packageName, parameterList);
        }
        private List<TRIssueReportUNIRO> GetTransferIssue(string packageName, OracleParameter[] parameterList)
        {
            List<TRIssueReportUNIRO> osales = new List<TRIssueReportUNIRO>();
            OracleDataReader rdr;
            rdr = DALHelper.ExecuteProcedure(connString, packageName, parameterList);
            while (rdr.Read())
            {
                TRIssueReportUNIRO osal = new TRIssueReportUNIRO();
                osal.TrrId = (string)rdr["TRRID"];
                osal.FromStoreID = (string)rdr["FROMSTOREID"];
                osal.FromStoreTitle = (string)rdr["FROMSTORENAME"];
                osal.ToStoreID = !rdr.IsDBNull(rdr.GetOrdinal("TOSTOREID")) ? (string)rdr["TOSTOREID"] : "";
                osal.ToStoreName = !rdr.IsDBNull(rdr.GetOrdinal("TOSTORENAME")) ? (string)rdr["TOSTORENAME"] : "";
                osal.Remarks = !rdr.IsDBNull(rdr.GetOrdinal("REMARKS")) ? (string)rdr["REMARKS"] : "";
                osal.TRID = (string)rdr["REQID"];
                osal.ItemGroup = (string)rdr["GROUPNAME"];
                osal.ItemType = (string)rdr["TYPENAME"];
                osal.ItemUnit = (string)rdr["UNITNAME"];
                osal.ItemName = (string)rdr["ITEMNAME"];
                osal.ItemCompany = (string)rdr["COMPANYNAME"];
                osal.ItemBrand = (string)rdr["BRANDNAME"];
                osal.ItemModel = (string)rdr["MODELNAME"];
                osal.ReqQty = float.Parse(rdr["ReqQty"].ToString());
                osal.TRRQty = float.Parse(rdr["IssueQty"].ToString());
                osal.Urate = float.Parse(rdr["URATE"].ToString());
                osal.SalesRate = float.Parse(rdr["SalesRate"].ToString());
                osal.Vat = !rdr.IsDBNull(rdr.GetOrdinal("VAT")) ? Convert.ToSingle(rdr["VAT"]) : 0;
                osal.Disc = !rdr.IsDBNull(rdr.GetOrdinal("DISC")) ? Convert.ToSingle(rdr["DISC"]) : 0;
                osal.EntryBy = (string)rdr["EntryBy"];
                osal.EntryDate = DateTime.Parse(rdr["EntryDate"].ToString());
                osal.ENTRY_BY_NAME = (string)rdr["ENTRY_BY_NAME"];

                osales.Add(osal);
            }
            rdr.Close();
            return osales;
        }
        #endregion

        #region GetStockDetSubStoreWise
        public List<StockListRO> GetStockDetSubStoreWise(string substore)
        {
            string packageName = "PKG_UNIFORM.GET_STOCKLIST_SUBSTOREWISE_UNI";  //GET_STOCKLIST_SUBSTOREWISE
            OracleParameter[] parameterList = new OracleParameter[] {
                new OracleParameter("Ref",OracleDbType.RefCursor,DBNull.Value,ParameterDirection.Output),
                new OracleParameter("SubStore",OracleDbType.Varchar2,5,substore,ParameterDirection.Input)
            };
            return GetSubStock(packageName, parameterList);
        }
        private List<StockListRO> GetSubStock(string packageName, OracleParameter[] parameterList)
        {
            List<StockListRO> ostock = new List<StockListRO>();
            OracleDataReader rdr;
            rdr = DALHelper.ExecuteProcedure(connString, packageName, parameterList);
            while (rdr.Read())
            {
                StockListRO oitm = new StockListRO();
                oitm.ItemID = (string)rdr["ItemID"];
                oitm.ItemName = (string)rdr["ItemName"];

                oitm.CompanyID = (string)rdr["CompanyID"];
                oitm.CompanyName = (string)rdr["CompanyName"];
                oitm.GroupID = (string)rdr["GroupID"];
                oitm.GroupName = (string)rdr["GroupName"];

                oitm.UnitID = (string)rdr["UnitID"];
                oitm.UnitName = (string)rdr["UnitName"];
                oitm.ConsUnitID = (string)rdr["ConsUnitID"];
                oitm.ConsUnitName = (string)rdr["ConsUnitName"];
                oitm.TypeID = (string)rdr["TypeID"];
                oitm.TypeName = (string)rdr["TypeName"];

                oitm.ModelID = (string)rdr["ModelID"];
                oitm.ModelName = (string)rdr["ModelName"];
                oitm.BrandID = (string)rdr["BrandID"];
                oitm.BrandName = (string)rdr["BrandName"];

                oitm.STOREID = (string)rdr["StoreID"];
                oitm.StoreName = (string)rdr["StoreName"];
                oitm.StoreTypeID = (string)rdr["StoreTypeID"];
                oitm.StoreTypeName = (string)rdr["StoreTypeName"];

                oitm.Rate = !rdr.IsDBNull(rdr.GetOrdinal("Rate")) ? Convert.ToSingle(rdr["Rate"]) : 0;
                oitm.Vat = !rdr.IsDBNull(rdr.GetOrdinal("Vat")) ? Convert.ToSingle(rdr["Vat"]) : 0;
                oitm.DISCOUNT = !rdr.IsDBNull(rdr.GetOrdinal("DISCOUNT")) ? Convert.ToSingle(rdr["DISCOUNT"]) : 0;
                oitm.STOCK = !rdr.IsDBNull(rdr.GetOrdinal("PurStock")) ? Convert.ToSingle(rdr["PurStock"]) : 0;
                oitm.ConsStockQty = !rdr.IsDBNull(rdr.GetOrdinal("CONSTOCK")) ? Convert.ToSingle(rdr["CONSTOCK"]) : 0;


                ostock.Add(oitm);
            }
            rdr.Close();
            return ostock;
        }
        #endregion

        #region GetConsumRptSuBSTOREWISE
        public List<ConsumerInfoRO> GetConsumRptSuBSTOREWISE(string substore, string fromDate, string toDate)
        {
            string packageName = "PKG_UNIFORM.GET_ConsumRptSuBSTOREWISE_UNI";
            OracleParameter[] parameterList = new OracleParameter[] {
                new OracleParameter("Ref",OracleDbType.RefCursor,DBNull.Value,ParameterDirection.Output),
                new OracleParameter("SubStore",OracleDbType.Varchar2,5,substore,ParameterDirection.Input),
                new OracleParameter("fromDate",OracleDbType.Varchar2,10,fromDate,ParameterDirection.Input),
                new OracleParameter("toDate",OracleDbType.Varchar2,10,toDate,ParameterDirection.Input)
            };
            return GetConsumRptSuBSTOREWISE(packageName, parameterList);
        }
        private List<ConsumerInfoRO> GetConsumRptSuBSTOREWISE(string packageName, OracleParameter[] parameterList)
        {
            List<ConsumerInfoRO> ostock = new List<ConsumerInfoRO>();
            OracleDataReader rdr;
            rdr = DALHelper.ExecuteProcedure(connString, packageName, parameterList);
            while (rdr.Read())
            {
                ConsumerInfoRO oitm = new ConsumerInfoRO();
                oitm.WH_NAME = (string)rdr["WH_NAME"].ToString();
                oitm.TR_ID = (string)rdr["TR_ID"].ToString();
                oitm.TRR_ID = (string)rdr["TRR_ID"].ToString();
                oitm.EMP_ID = (string)rdr["EMP_ID"].ToString();
                oitm.EMP_Name = (string)rdr["EMP_NAME"].ToString();
                oitm.PROD_NAME = (string)rdr["item_name"].ToString();
                oitm.ISSUE_DATE = (string)rdr["ISSUE_DATE"].ToString();
                oitm.ISSUED_QUANTITY = (string)rdr["ISSUED_QUANTITY"].ToString();
                oitm.IS_CONSUMED = (string)rdr["IS_CONSUMED"].ToString();
                oitm.IS_REC_BY_EMP = (string)rdr["IS_REC_BY_EMP"].ToString();

                ostock.Add(oitm);
            }
            rdr.Close();
            return ostock;
        }
        #endregion
    }
}
