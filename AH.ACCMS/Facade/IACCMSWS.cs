using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using AH.ACCMS.MODEL;
using AH.Shared.MODEL;
namespace AH.ACCMS.Facade
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the interface name "IACCMSWS" in both code and config file together.
    [ServiceContract]
    
    public interface IACCMSWS
    {
         [OperationContract]
        short UpdateBillCancelMasters(string strRefNo,
                     string user_id

                    );
        [OperationContract]
        short UpdateBillApprovedMasters(string strRefNo,
                       string user_id

                      );
        [OperationContract]
      short UpdateBillApprovedMaster(string strRefNo,
                         Billling objBill

                        );
        [OperationContract]
        short UpdateBillApproved(string strRefNo, string strgmrNo,
                             string strPoNo,
                             string strSupplierID,
                             string strDate,
                             string strBillNo,
                             string strBillDate,
                             double dblBillAmount,
                             string strRemarks,
                             string strHisberKath,
                             Billling objBill,
                            double dblTaxPer,
                            double dblTaxAmount,
                            double dblVatPer,
                            double dblVatAmount,
                            double dblNetAmount
                            );
             [OperationContract]
        List<Billling> GetBiiListChecked(string payment_no);
        [OperationContract]
        List<Billling> GetManualBillInformation(string strCall, string fDate, string tDate, string entry_by);
        [OperationContract]
        List<LedgerRO> get_phar_vendor_id(string strControl);
         [OperationContract]
        List<Billling> GetOthersBiiList(string strStoreType, string fDate, string tDate, string strCall);
        [OperationContract]
        List<LedgerRO> get_vendor_id(string strControl);
         [OperationContract]
        List<LedgerRO> GetDocName(string strControl);
        [OperationContract]
        string GetBanlancesheetReport(string strBranchId, string fDate, string tDate);
        [OperationContract]
        List<Billling> GetSuppWisePayment(string fDate, string tDate);
        [OperationContract]
        string GetSCMConsumptionCost(string StartDate, string EndDate);

        [OperationContract]
        short SaveSCMConsForAllNew(string strvDate, double dblOPDBillableIssue, double dblIPDBillableIssue,
                                    double dblEMRBillableIssue, double dblGiftBillableIssue,
                                    double dblOPDBillableIssueReturn, double dblIPDBillableIssueReturn, double dblEMRBillableIssueReturn,
                                   double dblGiftBillableIssueReturn, double dblOPDMsuBillableIssue, double dblIPDMsuBillableIssue,
                                   double dblEmrMsuBillableIssue, double dblGiftMsuBillableIssue, double dblOPDMsuBilblssueReturn,
                                     double dblIPDMsuBilblssueReturn, double dblEMRMsuBilblssueReturn, double dblGiftMsuBilblssueReturn,
                                      double dblOpdMedicine, double dblIpdMedicine, double dbEmrConsCost, double dbDeptConsCost,
                                    string strentryby, string strcomID, string strlocID, string strMachineID);
        [OperationContract]
        string GetGRN_Status_New();

        [OperationContract]
        string get_supplier_new();
        [OperationContract]
        string GetBiiList_New(string strStoreType, string fDate, string tDate, string strCall);
      
        [OperationContract]
        string GetBiiList_Supplier_New(string strStoreType, string fDate, string tDate, string strCall, string suppName);
        [OperationContract]
        string GetBiiList_SuppStatus_New(string strStoreType, string fDate, string tDate, string strCall, string suppName, string status);
        [OperationContract]
        short SaveAccesorMedcnForConsAll(string strvDate, double dblOpdMedicine, double dblIpdMedicine,
                                    double dblBillabl, double dblMsuBillable, double dbGiftShop, double dbDeptConsCost, double dbEmrConsCost,
                                    string strentryby, string strcomID, string strlocID, string strMachineID);
        [OperationContract]
        string GetEmarMedicine(string StartDate, string EndDate);

        [OperationContract]
        short SaveAccesorMedcnDeptConsAll_(string strvDate, double dblOpdMedicine, double dblIpdMedicine,
                                              double dblBillabl, double dblMsuBillable, double dbGiftShop, double dbDeptConsCost,
                                              string strentryby, string strcomID, string strlocID, string strMachineID);
        [OperationContract]
        string GetDeptConsumpMedicine(string StartDate, string EndDate);
        [OperationContract]
        short SaveAccessorMedcnConsAll(string strvDate, double dblOpdMedicine, double dblIpdMedicine,
                                                  double dblBillabl, double dblMsuBillable, double dbGiftShop,
                                                  string strentryby, string strcomID, string strlocID, string strMachineID);
        [OperationContract]
        List<GiftShopCost> GetGiftShopCost(string StartDate, string EndDate);
        [OperationContract]
        string Delete_Rev_Journal(string refno, Int32 vtype);
        [OperationContract]
        string Save_Rev_Journal(string date, string userid, string cid, string locid, string macid);
        [OperationContract]
        string Get_Process_Journal_voucher(string fdate, string tdate, int vtype);
        [OperationContract]
        string Update_Rev_Header_Setup(string userid, string str);

        [OperationContract]
        string Get_LEDGER_FOR_SETUP();
       
        [OperationContract]
        string Get_HIS_HEAD_SETUP();

        // Added By Zakir---------------------
        [OperationContract]
        List<Billling> GetBiiListForGrn(string strStoreType, string fDate, string tDate, string strCall);

        //********************Billing
        [OperationContract]
        List<Billling> GetPoDetailsforBill(string call, string fdate, string tdate);
        [OperationContract]
        short InsertPoReceipt(string strPONo,
                                      string strSuppliercode,
                                      string stReceiveddate,
                                      double dblBillAmount,
                                      int intType,
                                      string strRemarks,
                                      Billling objBill
                                     );
        [OperationContract]
        List<Billling> GetBillReceiptList(string call, string where, string fdate, string tDate);
        [OperationContract]
        short InsertBillReceipt(string strBillNo,
                                    string stReceivaeddate,
                                    string suppid,
                                    string strBillDate,
                                    string strPo,
                                    string strGrn,
                                    double dblgrnAmount,
                                    double dblCertifyAmount,
                                    string strRemarks,
                                    Billling objBill

                                   );
        [OperationContract]
        short UpdateSupplierStatus(string strBillNo, string strgmrNo, string strPoNo, Int32 intstatus);
        [OperationContract]
        List<Billling> GetStrotetYpe();
        [OperationContract]
        List<Billling> GetAllPoFromStroreType(string pwhere, string pYear);
        [OperationContract]
        List<Billling> GetBiiList(string strStoreType, string fDate, string tDate, string strCall);

        [OperationContract]
        List<Billling> GetPaymentDetails(string strStoreType, string fDate, string tDate, string strCall);

        //[OperationContract]
        //Dictionary<string, string> GetSupplier();

        [OperationContract]
        short InsertBillTracking(string strgmrNo,
                                      string strPoNo,
                                      string strSupplierID,
                                      string strDate,
                                      string strBillNo,
                                      string strBillDate,
                                      double dblBillAmount,
                                      string strRemarks,
                                      string strFwtoAc, Billling objbill, int intStatus, double dblCertiftAmount,
                                        string strReceiptKey);
        [OperationContract]
        short UpdateApproved(string strUniqueKey, string strgmrNo, string strPoNo, short intstatus,
                                       string strReceivedDate, string strReturnDate, double dbltaxPer,
                                       double dbltaxAmount, double dblvatPer, double dblVatAmount, double dblNetAmount,string strReturnRemarks,
                                       Billling objBill);
        [OperationContract]
        short InsertBillConfig(string strgmrNo,
                                      string strPoNo,
                                      string strSupplierID,
                                      int intinclusive,
                                      int intExclusive
                                     );
        [OperationContract]
        List<Billling> GetBillConfig(string pgmrNo, string poNo, string pSupplierCode);
        [OperationContract]
        List<Billling> GetBillInformation(string strCall, string fDate, string tDate);
        [OperationContract]
        short InserSupplierType(ContractorType obgContype);
        [OperationContract]
        short UpdateSupplierType(ContractorType obgContype);
        [OperationContract]
        Dictionary<string, string> GetBiilingContractorType();
        [OperationContract]
        List<Billling> GetBiilingSupplier(int inttype);
        [OperationContract]
        List<ContractorType> DisplayContractorType(string call, string where,int module);

        [OperationContract]
        short InserContMapping(ContractorType obgContype);
        [OperationContract]
        short UpdateSupplirBangla(string strCode, string strSuuplierBangla, string strSupplierType);
        [OperationContract]
        string InsertBillApprovedMaster(Billling objBill);


        [OperationContract]
        short InsertBillApproved(string strRefNo, string strgmrNo,
                            string strPoNo,
                            string strSupplierID,
                            string strDate,
                            string strBillNo,
                            string strBillDate,
                            double dblBillAmount,
                            string strRemarks,
                            string strHisberKath,
                            Billling objBill,
                            double dblTaxPer,
                            double dblTaxAmount,
                            double dblVatPer,
                            double dblVatAmount,
                            double dblNetAmount
                        );

        [OperationContract]
        List<Billling> GetSupplierDueList(string call, string fdate, string tdate);
       
        //***************End





        [OperationContract]
        short UpdateVoucherPost(string stRefNO, string strEntryBy, string strStatus, int Mode);

        [OperationContract]
        List<LedgerRO> GetGroupCrossTab(string pfdate, string pTdate, string pGrCode);
        [OperationContract]
        List<ProfitlossRO> GetProfitLossDailyBasis(string pfdate, string pTdate);
        [OperationContract]
        short SavePurposeSetup(Purpose prs);
        [OperationContract]
        short UpdatePurpose(Purpose uprs);
        [OperationContract]
        List<Purpose> GetPurpose();
        [OperationContract]
        int VerifyPurpose(string purposeid);
        [OperationContract]
        List<CollectionSummaryRO> GetCollectionDetails(string wherecondition);
        [OperationContract]
        List<CollectionSummaryRO> GetsSummary(string wherecondition);
        [OperationContract]
        short SaveBranchSetup(Branch Branch);
        [OperationContract]
        List<Branch> GetBranch();
        [OperationContract]
        Dictionary<string, string> GetGroups(string type);
        [OperationContract]
        short SaveGroupSetup(GroupsConfig grp);
        [OperationContract]
        List<GroupsConfig> GetGroupsConfiguration();
        [OperationContract]
        List<GroupsConfig> GetGroupTreeview();
        [OperationContract]
        List<Ledgers> GetLegerTreeview(string strGroups);
        [OperationContract]
        Dictionary<string, string> GetLedgerUnder(string type);
        [OperationContract]
        short SaveLedgerSetup(Ledgers Ledger);
        [OperationContract]
        List<Ledgers> GetDebitTotal();
        [OperationContract]
        List<Ledgers> GetCreditTotal();
        [OperationContract]
        List<Ledgers> GetLedgersNameDr();
        [OperationContract]
        List<Ledgers> GetLedgersNameCr();
        [OperationContract]
        List<Ledgers> CheckBankLedger(string  strLedgerName);
        [OperationContract]
        List<Ledgers> GetAllLedgers();
        [OperationContract]
        List<VoucherTransaction> GetVoucherNo(int  lngVoucherType);
        [OperationContract]
        string SaveVoucherSetup(string strRefNo, VoucherTransaction objVoucher);
        [OperationContract]
        short SaveVoucheChildrSetup(string strRefNo,VoucherTransaction objVoucher);
        [OperationContract]
        //List<VoucherTransaction> GetVoucherTransactionDetails(int lngVoucherType, string fdate, string tdate);
        List<VoucherTransaction> GetVoucherTransactionDetails(int lngVoucherType, string fdate, string tdate, string Poststatus);
        [OperationContract]
        short UpdateBranchSetup(Branch Branch);
        [OperationContract]
        short DeleteBranch(Branch Branch);
        [OperationContract]
        short UpdateGroupSetup(GroupsConfig groups);
        [OperationContract]
        short DeleteGroupSetup(GroupsConfig groups);
        [OperationContract]
        List<Ledgers> GetLedgersDetails();
        [OperationContract]
        short DeleteLedger(long lngSlNo);
        [OperationContract]
        List<Ledgers> GetDisplayLedgers(long lngSlNo);
        [OperationContract]
        short UpdateLedgerSetup(Ledgers ldr);
        [OperationContract]
        List<Ledgers> GetLedegrCode(string strLedgerName);
        [OperationContract]
        List<Ledgers> GetLederName(string strLedgerCode);
        [OperationContract]
        short DeleteVoucher(string strVoucherNo, int vintVoucherType);
        [OperationContract]
        short SaveFixedAssetsSetup(FixedAssets fassets);
        [OperationContract]
        List<FixedAssets> GetFixedAssetsLedger();
        [OperationContract]
        List<VoucherTransaction> GetdisplayvoucherDetails(string  strRefNo, int vType);
        [OperationContract]
        List<LedgerRO> GetLedgerReports(string strRefNo);
        [OperationContract]
        Dictionary<string, string> GetBranchConfig(string type);
        [OperationContract]
        List<TrailBalanceRO> GetTraiBalanceReports(string f_date, string t_date, string strBranchID, string strCall);
        [OperationContract]
        List<TrailBalanceRO> DisplayTrailBalance(string strDiffName, double dblDiffAmount);
        [OperationContract]
        Dictionary<string, string> GetIndividualVoucherNo(int intvouchertype);
        [OperationContract]
        List<VoucherRO> GetIndividualVoucherReports(string F_Date, string T_date, string strBranchID, int intVType, string strControlsName, string strVoucherNo = "", string PostStatus = "");
        [OperationContract]
        Dictionary<string, string> GetLedgerInformation(string strControl);
        [OperationContract]
        List<GRP_1036> GetLedgerDetailsReport_1036(string strLedgerCode, string fDate, string tDate);

        [OperationContract]
        List<LedgerRO> GetLedgerDetailsReport(string strLedgerCode, string strBranchId, string fDate, string tDate, string strControl, int inttype);
        //List<LedgerRO> GetLedgerDetailsReport(string strLedgercode, string strBranchId, string fDate, string tDate, string strControl);
        [OperationContract]
        List<VoucherTransaction> GetVoucherSearch(string strVoucherNo, int intvtype);
        [OperationContract]
        short InsertLedgerOpening(LedgerOpening objTran);
        [OperationContract]
        short UpdateLedgerOpening(LedgerOpening objTran);
        [OperationContract]
        List<LedgerOpening> GetLedgerOpn();
        [OperationContract]
        Dictionary<string, string> GetLedgersNameDrNew(string type);
        [OperationContract]
        Dictionary<string, string> GetBraNewConfig(string type);
        [OperationContract]
        List<BalanceSheetRO> DisplayBalanceSheet(string strbranchId, string strFDate, string strTdate, string strDiff, int intPrimaryType, double dblAmount);
        [OperationContract]
        List<BalanceSheetRO> GetBalanceSheetReports(string f_Date, string t_Date, string strBarnchId);
        [OperationContract]
        List<InccomeExpensesRO> GetIncomeExpensesReports(string Control, string strBranchId, string F_Date, string T_Date, int primarytype);
        [OperationContract]
        List<ProfitlossRO> GetProfitLossReports(string Control, string strBranchId, string F_Date, string T_Date, int primarytype);
        [OperationContract]
        List<FixedAssets> LoadFixedAssetsLedger();
        [OperationContract]
        short UpdateFixedAssetsSetup(FixedAssets objTran);
        [OperationContract]
        short DeleteFixedAssetsSetup(FixedAssets objTran);
        [OperationContract]
        List<TreeviewRO> GetTreeview(string strRefNo);
        [OperationContract]
        List<GroupsConfig> GetgroupDetails(string strGroupName);
        [OperationContract]
        short SaveCategorySetup(CostCategory cat);
        [OperationContract]
        short UpdateCategorySetup(CostCategory cat);
        [OperationContract]
        short DeleteCategorySetup(string strCatCode, CostCategory cat);
        [OperationContract]
        List<CostCategory> GetCostCategory();
        [OperationContract]
        Dictionary<string, string> LoadCategory();
        [OperationContract]
        short SaveRevenueHeadGr(RevenueHeadGroup rvgr);
        [OperationContract]
        short UpdateRevHdGr(RevenueHeadGroup urvgr);
        [OperationContract]
        short SaveRevenueHead(RevenueHead rvihd);
        [OperationContract]
        short UpdateRevHead(RevenueHead urvshd);
        [OperationContract]
        List<RevenueHeadGroup> GetRevHdGrps();
        [OperationContract]
        int VerifyRevHdGr(string groupid);
        //[OperationContract]
        //Dictionary<string, string> GetRevHdGrps(string type);
        [OperationContract]
        
        List<RevenueHead> GetRevenueHead();
        [OperationContract]
        List<RevenueHead> GetRevenueHeads(string headgr);
        [OperationContract]
        int VerifyRevHead(string headid);
        [OperationContract]
        short SaveHeadAssign(DepartmentRevenueHead hdas);
        [OperationContract]
        short UpdateHdAss(DepartmentRevenueHead uhdas);
        [OperationContract]
        List<DepartmentRevenueHead> GetHeadAssign();
        [OperationContract]
        Dictionary<string, string> GetRevenueGroup();
        [OperationContract]
        Dictionary<string, string> GetLedgerCodeAllocation();
        [OperationContract]
        List<CostCenterTransation> GetCostCenterTransaction(string Control, string Where,string Where1);
        [OperationContract]
        List<CostCenterTransation> DisplayCostcenterTransaction(string Control, string Where, string Where1);
        [OperationContract]
        short SaveCostCentertransaction(string strRefNo, string strCategoryCode, string stDate, string strCostCenterCode, string strLedgerCode, double Amount,CostCenterTransation oct);
        [OperationContract]

        short UpdateCostCenterTran(string strRefNo, string strCategoryCode, string stDate, string strCostCenterCode, string strLedgerCode, double Amount,CostCenterTransation oct);
        [OperationContract]
        List<CostCategoryRO> GetCostCategoryReport(string control, string Where, string Branchid, string fDate, string tDate);
        [OperationContract]
        List<CashflowRO> GetCashflowReport(string control, string Where, string Branchid, string fDate, string tDate);
        [OperationContract]
        short SaveTree(string strparent, string strgroup, string strgroup1);
        [OperationContract]
        List<CostCategoryTreeview> GetCostcategoryTreeview(string control, string Where, string Where1);
        [OperationContract]
        List<CostCategoryTreeview> GetCostcenterTreeview(string control, string Where, string Where1);
        [OperationContract]
        List<CollectionRO> GetCollectionHospital(int Where, string F_Date, string T_Date, string strBranchId);
        [OperationContract]
        List<GroupsConfig> GetGroupTreeviewSelection(string strSelection);
        [OperationContract]
        List<VoucherTransaction> GetArchieve(string Control, string strWhere, int intWhere1, string Fdate, string Tdate, string PostStatus);
        [OperationContract]
        List<BankReconcilation> GetBankReconcilation(string Contol, string where, string Fdate, string Tdate);
        [OperationContract]
        List<BankReconcilation> GetParticulars(string Contol, string where, string where1);
        [OperationContract]
        Dictionary<string, string> GetLedgerNameBank();
        [OperationContract]
        short SaveBankReconcilationSetup(string strRefNo, string strBID, int intVtype, string strDate, string strBrLcode, string strLcode, double dblDr, double dblCr,
                                               double dblChildAmount, string strtoby, string strChequeNo, string strchequeDate, string strBankDate, string strBkChargePer,
                                               double dblBkAmount, double dblNetAmount, string sstrPostStatus, BankReconcilation Br);
        [OperationContract]
        List<BankReconcilationRO> GetBankReconcilationRpt(string Where, string F_Date, string T_Date, string strBranchId);
        [OperationContract]
        List<FixedAssets> GetLocation();
        [OperationContract]
        List<FixedAssets> Getsupplier();
        [OperationContract]
        short SaveAdjustment(FixedAssetsAdjustment FaAdj);
        [OperationContract]
        short UpdateAdjustment(FixedAssetsAdjustment FaAdj);
        [OperationContract]
        short DeleteAdjustment(FixedAssetsAdjustment FaAdj);
        [OperationContract]
        List<FixedAssetsAdjustment> GetFixedAssetsAdjustment();
        [OperationContract]
        List<FixedAssetsRO> GetFixedAssetsRo(string F_Date, string T_Date, string strWhere);
        [OperationContract]
        List<FixedAssets> GetFxdDepreciationLedger();
        [OperationContract]
        Dictionary<string, string> GetSupplierLedger(string Ledgergroup);
        [OperationContract]
        Dictionary<string, string> GetManufacturerName();
        [OperationContract]
        List<FixedAssetsDetailsRO> GetFixedAssetsDetailsRo(string F_Date, string T_Date);
        [OperationContract]
        short SaveWrittenDownValue(string F_Date, string T_Date, string strWhere);
        [OperationContract]
        List<TrailBalanceRO> GetTraiBalanceReportsLedger(string F_Date, string T_Date, string strBranchId);
        [OperationContract]
        List<CashflowRO> GetCashOpening(string fDate, string tDate);
        [OperationContract]
        short UpdateScript(string strLedgercode, string grcode);

        [OperationContract]
        short InsertFiscalYear(FinancialYear fy);
        [OperationContract]
        short UpdateFiscalYear(FinancialYear fy);
        [OperationContract]
        List<FinancialYear> GetFiscalYear();

        [OperationContract]
        List<FinancialYear> GetActiveFiscalYear();
        [OperationContract]
        short DeleteLedgerTreeview(string strLedgerName, Ledgers fy);

        [OperationContract]
        short DeleteGroupTreeview(string strGrName, GroupsConfig fy);
        [OperationContract]
        List<LedgerRO> GetLedgerInformationGrid(string strControl);
        [OperationContract]
        List<OPDPayment> GetCollectionSummary(string StartDate, string EndDate);
        [OperationContract]
        List<BankReconcilation> GetBankReconPost(string pwhere);
        [OperationContract]
        short InsertIntegretedBr(string MofuleRefNo, double dblTotalAmount, int voucheras, string strdate, string LedgerName, string ReverseLEdger, string Narration, int intModule, BankReconcilation fy);

        //[OperationContract]
        //Dictionary<string, string> GetDeptGroupDicByType(string type);

        //[OperationContract]
        //Dictionary<string, string> GetDepartmentsetupDic(string type, string deptgr);

        //[OperationContract]
        //Dictionary<string, string> GetDeptUnitDic(string deptgrp, string deptid);
        [OperationContract]
        List<VoucherTransaction> GetAgnstRefNoFromLedger(string strLedgerName);

        [OperationContract]
        List<Ledgers> GetLedgerNameJVDr();
        [OperationContract]
        List<Ledgers> GetLedgerNameJVCr();
        [OperationContract]
        List<VoucherTransaction> GetAmountFRefNo(string where);

        [OperationContract]
        string SaveVoucherSetupSupp(string strRefNo, string strissueNo, VoucherTransaction objTran);
        [OperationContract]
        short SaveVoucheChildrSetupSupp(string strRefNo, VoucherTransaction objTran);
        [OperationContract]
        List<LedgerRO> GetvoucherPaymentStatus(string where, string strBranchId, string F_Date, string T_Date);
        [OperationContract]
        List<CollectionRO> GetIPDTestFeeByMRNo(string MR_No);
        [OperationContract]
        short SaveDumpSuppRefNo(string paymentstring);
        [OperationContract]
        List<VoucherTransaction> GetSuppJvfromDump(string strledgerName);
        [OperationContract]
        List<Ledgers> GetLedgerNamefromRef(string pwhere);

        [OperationContract]
        List<CollectionRO> GetUserWiseCollection(string where, string branchid, string fDate, string Tdate);

        [OperationContract]

        List<GRP_1036> GetLedgerDetailsReportNew_1036(string strLedgerCode, string fDate, string tDate);

        [OperationContract]
        List<LedgerRO> GetLedgerDetailsReportNew(string strLedgerCode, string strBranchId, string fDate, string tDate, string strControl);

        [OperationContract]
        List<CollectionRO> GetOPDIPDDiagnosticService(string fDate, string Tdate);

        [OperationContract]
        short SaveInventoryCosting(string Pfdate, string PTdate);

        [OperationContract]
        List<Ledgers> GetInventoryCosting(string Pfdate, string PTdate, int status);

        [OperationContract]
        short SaveVoucherIntegretedCosting(string modulerefNo, double dblNetAmount, int intvtype, string strDate, string strLedger,
                                               string strReveseLedegr, string strNarration, int intModule, VoucherTransaction objTran);

        //***************Common
        [OperationContract]
        Dictionary<string, string> GetDeptGroupDicByTypeHRM(string type);
        [OperationContract]
        Dictionary<string, string> GetDeptSetup(string type);

        [OperationContract]
        short SaveGroupSetupNew(string strGRName, string strUnder,
                                  string strNature, string strCashFlow, long lngSlNo, GroupsConfig grp);


        [OperationContract]
        short UpdateLedgerSetupNew(Ledgers objTran);

        [OperationContract]
        short UpdateGroupSetupNew(GroupsConfig grp);
        [OperationContract]
        short SaveLedgerSetupNew(string strLedgerName, string strGrpUnder,
                                            string status, string Currencysymbol, int intCostCenter
                                            , string groupCodeAllocation, Ledgers objldr);


        [OperationContract]
        List<GroupsConfig> GetGroupConfigNew();

        [OperationContract]
        List<GroupsConfig> GetgroupSubLedger(string strName);

       [OperationContract]
        List<Ledgers> GetLedgerTreeviewSubLedger(string vstrRoot);
       [OperationContract]
       short UpdateSubledgerGroup(string strGrCode, int intstatus, GroupsConfig grp);

       [OperationContract]
       List<GroupsConfig> GetSubledgerTreeview();
       [OperationContract]
       List<CollectionRO> GetRevenueHeadDept(string fDate, string Tdate);

       [OperationContract]
       List<ProfitlossRO> GetComprehensiveIncome(string Control, string strBranchId, string CF_Date, string CT_Date, string PF_Date, string PT_Date, int primarytype);

       [OperationContract]
       List<ReceiptPaymentRO> GetReciptPaymentNew(string call, string fDate, string Tdate);
       [OperationContract]
       List<Billling> GetbangnaNameafterPpayment(string call, string where);
       [OperationContract]

       short UpdateBanglaAfterPayment(string strRemarks,
                               string strWhere);

       [OperationContract]
       List<Medicine> GetIPDMedicine(string StartDate, string EndDate);

       [OperationContract]
       List<Medicine> GetOPDMedicine(string StartDate, string EndDate);

       [OperationContract]
       List<Medicine> GetAccesories(string StartDate, string EndDate);

       [OperationContract]
       List<Medicine> GetMSUIPDAccesories(string StartDate, string EndDate);

       [OperationContract]
       short SaveAccessoriesMedicineConsumption(string strvDate, double dblOpdMedicine, double dblIpdMedicine,
                                                         double dblBillabl, double dblMsuBillable,
                                                         string strentryby, string strcomID, string strlocID, string strMachineID);


       [OperationContract]
       string checkConsuomption(string StartDate);
       [OperationContract]
       List<Billling> GetPaymentVoucherfromUniq(string where);
       [OperationContract]
       List<Billling> GetDebitvoucherNo(string call, string where);


         [OperationContract]
       short SaveChequePrint(ChequePrint rvgr);
         [OperationContract]
         List<ChequePrint> GetChequePrint(string C_Amount, string C_CheqNo, string C_Bank_Name, string C_Payment_Type);

         [OperationContract]
         Dictionary<string, string> GetBankDropDown();

         [OperationContract]
         List<Bank> GetBank();

         [OperationContract]
         short GenerateChequeSetup(Bank bk, string fromCheq, string toCheq,string PreFix ,string EntryBy, string CompanyID, string LocationID, string MachineID);
         [OperationContract]
         List<ChequePrint> GetChequeInformation(string strControl);
         [OperationContract]
         short SaveChequeAllotment(string LCode, string Lname, string ChqNo, string Amount, string Chqdate, string ValidDate, string Payment_Type, string Remarks, string EntryBy, string CompanyID, string LocationID, string MachineID);

         [OperationContract]
         List<LedgerRO> GetLedgerInformationGridByGroupCode(string strControl);

         [OperationContract]
         List<LCheque> GetLedgerInformationGridByGroupCodeLL(string strControl);

        [OperationContract]
         List<ChequePrint> GetChequePrintReport(int Where, string cp_ChequeNo);

          [OperationContract]
        List<ChequeRegisterDetailsPrint> GetChequeRegisterPrintReport(int Where, string cp_ChequeNo);


           [OperationContract]
          List<ChequeBankAdvice> GetPaymentBankAdvice(int Where, string cp_ChequeNo);


        
          [OperationContract]
          string Delete_Cheque(string Cheque);


          [OperationContract]
          short SaveChequeNote(string chequeNo, string Note, string EntryBy, string CompanyID, string LocationID, string MachineID);


    }
}
