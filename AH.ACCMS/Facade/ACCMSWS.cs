using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using AH.ACCMS.MODEL;
using AH.ACCMS.BLL;
using AH.Shared.MODEL;
//using AH.ORGMS.BLL;

namespace AH.ACCMS.Facade
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the class name "ACCMSWS" in both code and config file together.
    public class ACCMSWS : IACCMSWS
    {
        public short UpdateBillCancelMasters(string strRefNo,
                     string user_id

                    )
        {

            return new BillingBLL().UpdateBillCancelMasters(strRefNo,
                                                          user_id
                                                          );



        }
        public short UpdateBillApprovedMasters(string strRefNo,
                       string user_id

                      )
        {

            return new BillingBLL().UpdateBillApprovedMasters(strRefNo,
                                                          user_id
                                                          );



        }
        public short UpdateBillApprovedMaster(string strRefNo, 
                          Billling objBill
                        
                         )
        {

            return new BillingBLL().UpdateBillApprovedMaster(strRefNo,
                                                          objBill
                                                          );



        }
        public short UpdateBillApproved(string strRefNo, string strgmrNo,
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
                            )
        {

            return new BillingBLL().UpdateBillApproved(strRefNo, strgmrNo,
                                                          strPoNo,
                                                          strSupplierID,
                                                          strDate,
                                                          strBillNo,
                                                          strBillDate,
                                                          dblBillAmount,
                                                          strRemarks,
                                                          strHisberKath,
                                                          objBill,
                                                          dblTaxPer,
                                                          dblTaxAmount,
                                                          dblVatPer,
                                                          dblVatAmount,
                                                          dblNetAmount);



        }
        public List<Billling> GetBiiListChecked(string payment_no)
        {
            return new BillingBLL().GetBiiListChecked(payment_no);
        }
        public List<Billling> GetManualBillInformation(string strCall, string fDate, string tDate, string entry_by)
        {
            return new BillingBLL().GetManualBillInformation(strCall, fDate, tDate, entry_by);
        }
        public string GetBanlancesheetReport(string strBranchId, string fDate, string tDate)
        {
            return new CollectionSummaryBLL().GetBanlancesheetReport(strBranchId, fDate, tDate);
        }
        public List<Billling> GetSuppWisePayment(string fDate, string tDate)
        {
            return new BillingBLL().GetSuppWisePayment(fDate, tDate);
        }

        public string GetSCMConsumptionCost(string StartDate, string EndDate)
        {
            return new ACCMSSetupBLL().GetSCMConsumptionCost(StartDate, EndDate);
        }


        public short SaveSCMConsForAllNew(string strvDate, double dblOPDBillableIssue, double dblIPDBillableIssue,
                                          double dblEMRBillableIssue, double dblGiftBillableIssue,
                                          double dblOPDBillableIssueReturn, double dblIPDBillableIssueReturn, double dblEMRBillableIssueReturn,
                                         double dblGiftBillableIssueReturn, double dblOPDMsuBillableIssue, double dblIPDMsuBillableIssue,
                                         double dblEmrMsuBillableIssue, double dblGiftMsuBillableIssue, double dblOPDMsuBilblssueReturn,
                                           double dblIPDMsuBilblssueReturn, double dblEMRMsuBilblssueReturn, double dblGiftMsuBilblssueReturn,
                                            double dblOpdMedicine, double dblIpdMedicine, double dbEmrConsCost, double dbDeptConsCost,
                                          string strentryby, string strcomID, string strlocID, string strMachineID)
        {
            return new ACCMSSetupBLL().SaveSCMConsForAllNew(strvDate, dblOPDBillableIssue, dblIPDBillableIssue,
                                       dblEMRBillableIssue, dblGiftBillableIssue,
                                        dblOPDBillableIssueReturn, dblIPDBillableIssueReturn, dblEMRBillableIssueReturn,
                                       dblGiftBillableIssueReturn, dblOPDMsuBillableIssue, dblIPDMsuBillableIssue,
                                       dblEmrMsuBillableIssue, dblGiftMsuBillableIssue, dblOPDMsuBilblssueReturn,
                                         dblIPDMsuBilblssueReturn, dblEMRMsuBilblssueReturn, dblGiftMsuBilblssueReturn,
                                      dblOpdMedicine, dblIpdMedicine, dbEmrConsCost, dbDeptConsCost, strentryby, strcomID, strlocID, strMachineID);
        }


        #region zakir bill traking
        public string GetGRN_Status_New()
        {
            return new BillingBLL().GetGRN_Status_New();
        }
        public string get_supplier_new()
        {
            return new ACCMSSetupBLL().get_supplier_new();
        }
        public string GetBiiList_New(string strStoreType, string fDate, string tDate, string strCall)
        {
            return new BillingBLL().GetBiiList_New(strStoreType, fDate, tDate, strCall);
        }
       
        public string GetBiiList_Supplier_New(string strStoreType, string fDate, string tDate, string strCall, string suppName)
        {
            return new BillingBLL().GetBiiList_Supplier_New(strStoreType, fDate, tDate, strCall, suppName);
        }
        public string GetBiiList_SuppStatus_New(string strStoreType, string fDate, string tDate, string strCall, string suppName, string status)
        {
            return new BillingBLL().GetBiiList_SuppStatus_New(strStoreType, fDate, tDate, strCall, suppName, status);
        }
         #endregion
        public short SaveAccesorMedcnForConsAll(string strvDate, double dblOpdMedicine, double dblIpdMedicine,
                                    double dblBillabl, double dblMsuBillable, double dbGiftShop, double dbDeptConsCost, double dbEmrConsCost,
                                    string strentryby, string strcomID, string strlocID, string strMachineID)
        {
            return new ACCMSSetupBLL().SaveAccesorMedcnForConsAll(strvDate, dblOpdMedicine, dblIpdMedicine, dblBillabl, dblMsuBillable, dbGiftShop, dbDeptConsCost, dbEmrConsCost, strentryby, strcomID, strlocID, strMachineID);
        }
        public string GetEmarMedicine(string StartDate, string EndDate)
        {
            return new ACCMSSetupBLL().GetEmarMedicine(StartDate, EndDate);
        }
        public short SaveAccesorMedcnDeptConsAll_(string strvDate, double dblOpdMedicine, double dblIpdMedicine,
                                             double dblBillabl, double dblMsuBillable, double dbGiftShop, double dbDeptConsCost,
                                             string strentryby, string strcomID, string strlocID, string strMachineID)
        {

            return new ACCMSSetupBLL().SaveAccesorMedcnDeptConsAll_(strvDate, dblOpdMedicine, dblIpdMedicine, dblBillabl, dblMsuBillable, dbGiftShop, dbDeptConsCost, strentryby, strcomID, strlocID, strMachineID);

        }

        public string GetDeptConsumpMedicine(string StartDate, string EndDate)
        {
            return new ACCMSSetupBLL().GetDeptConsumpMedicine(StartDate, EndDate);
        }
        public short SaveAccessorMedcnConsAll(string strvDate, double dblOpdMedicine, double dblIpdMedicine,
                                                 double dblBillabl, double dblMsuBillable, double dbGiftShop,
                                                 string strentryby, string strcomID, string strlocID, string strMachineID)
        {
            return new ACCMSSetupBLL().SaveAccessorMedcnConsAll(strvDate, dblOpdMedicine, dblIpdMedicine, dblBillabl, dblMsuBillable, dbGiftShop, strentryby, strcomID, strlocID, strMachineID);
        }
        public List<GiftShopCost> GetGiftShopCost(string StartDate, string EndDate)
        {
            return new ACCMSSetupBLL().GetGiftShopCost(StartDate, EndDate);
        }
        public string Delete_Rev_Journal(string refno, Int32 vtype)
        {
            return new RevenueSetupBLL().Delete_Rev_Journal(refno, vtype);
        }
        public string Save_Rev_Journal(string date, string userid, string cid, string locid, string macid)
        {
            return new RevenueSetupBLL().Save_Rev_Journal( date,  userid,  cid,  locid,  macid);
        }
        public string Get_Process_Journal_voucher(string fdate, string tdate, int vtype)
        {
            return new RevenueSetupBLL().Get_Process_Journal_voucher(fdate, tdate, vtype);
        }
        public string Get_LEDGER_FOR_SETUP()
        {
            return new ACCMSSetupBLL().Get_LEDGER_FOR_SETUP();
        }
        public string Get_HIS_HEAD_SETUP()
        {
            return new ACCMSSetupBLL().Get_HIS_HEAD_SETUP();
        }
        public List<ReceiptPaymentRO> GetReciptPaymentNew(string call, string fDate, string Tdate)
        {
            return new ACCMSSetupBLL().GetReciptPaymentNew(call, fDate, Tdate);
        }

        //Added By Zakir
        public List<Billling> GetBiiListForGrn(string strStoreType, string fDate, string tDate, string strCall)
        {
            return new ACCMSSetupBLL().GetBiiListForGrn(strStoreType, fDate, tDate, strCall);
        }

        //********************Billing

        public List<Billling> GetPoDetailsforBill(string call, string fdate, string tdate)
        {
            return new BillingBLL().GetPoDetailsforBill(call, fdate, tdate);
        }
        public short InsertPoReceipt(string strPONo,
                                      string strSuppliercode,
                                      string stReceiveddate,
                                      double dblBillAmount,
                                      int intType,
                                      string strRemarks,
                                      Billling objBill
                                     )
        {
            return new BillingBLL().InsertPoReceipt(strPONo, strSuppliercode, stReceiveddate, dblBillAmount, intType, strRemarks, objBill);
        }
        public List<Billling> GetBillReceiptList(string call, string where, string fdate, string tDate)
        {
            return new BillingBLL().GetBillReceiptList(call, where, fdate, tDate);
        }
        public short InsertBillReceipt(string strBillNo,
                                    string stReceivaeddate,
                                    string suppid,
                                    string strBillDate,
                                    string strPo,
                                    string strGrn,
                                    double dblgrnAmount,
                                    double dblCertifyAmount,
                                    string strRemarks,
                                    Billling objBill

                                   )
        {
            return new BillingBLL().InsertBillReceipt(strBillNo, stReceivaeddate, suppid, strBillDate, strPo, strGrn, dblgrnAmount, dblCertifyAmount, strRemarks, objBill);
        }
        public short UpdateSupplierStatus(string strBillNo, string strgmrNo, string strPoNo, Int32 intstatus)
        {
            return new BillingBLL().UpdateSupplierStatus(strBillNo, strgmrNo, strPoNo, intstatus);
        }
        public List<Billling> GetStrotetYpe()
        {
            return new BillingBLL().GetStrotetYpe();
        }
        public List<Billling> GetAllPoFromStroreType(string pwhere, string pYear)
        {
            return new BillingBLL().GetAllPoFromStroreType(pwhere, pYear);
        }
        public List<Billling> GetBiiList(string strStoreType, string fDate, string tDate, string strCall)
        {
            return new BillingBLL().GetBiiList(strStoreType, fDate, tDate, strCall);
        }
        public List<Billling> GetPaymentDetails(string strStoreType, string fDate, string tDate, string strCall)
        {
            return new BillingBLL().GetPaymentDetails(strStoreType, fDate, tDate, strCall);
        }

        public List<Billling> GetOthersBiiList(string strStoreType, string fDate, string tDate, string strCall)
        {
            return new BillingBLL().GetOthersBiiList(strStoreType, fDate, tDate, strCall);
        }
        public Dictionary<string, string> GetBiilingContractorType()
        {
            return new BillingBLL().GetBiilingContractorType();
        }

        public List<Billling> GetBiilingSupplier(int intType)
        {
            return new BillingBLL().GetBiilingSupplier(intType);
        }


        public short InsertBillTracking(string strgmrNo,
                                      string strPoNo,
                                      string strSupplierID,
                                      string strDate,
                                      string strBillNo,
                                      string strBillDate,
                                      double dblBillAmount,
                                      string strRemarks,
                                      string strFwtoAc, Billling objbill, int intStatus, double dblCertiftAmount,
                                        string strReceiptKey)
        {
            return new BillingBLL().InsertBillTracking(strgmrNo, strPoNo, strSupplierID, strDate, strBillNo, strBillDate, dblBillAmount, strRemarks, strFwtoAc, objbill, intStatus, dblCertiftAmount, strReceiptKey);
        }

        public short UpdateApproved(string strUniqueKey, string strgmrNo, string strPoNo, short intstatus,
                                      string strReceivedDate, string strReturnDate, double dbltaxPer,
                                      double dbltaxAmount, double dblvatPer, double dblVatAmount, double dblNetAmount,string strReturnRemarks,
                                      Billling objBill)
        {
            return new BillingBLL().UpdateApproved(strUniqueKey, strgmrNo, strPoNo, intstatus, strReceivedDate, strReturnDate, dbltaxPer,
                                      dbltaxAmount, dblvatPer, dblVatAmount, dblNetAmount,strReturnRemarks, objBill);
        }

        public short InsertBillConfig(string strgmrNo,
                                      string strPoNo,
                                      string strSupplierID,
                                      int intinclusive,
                                      int intExclusive
                                     )
        {
            return new BillingBLL().InsertBillConfig(strgmrNo, strPoNo, strSupplierID, intinclusive, intExclusive);
        }
        public List<Billling> GetBillConfig(string pgmrNo, string poNo, string pSupplierCode)
        {
            return new BillingBLL().GetBillConfig(pgmrNo, poNo, pSupplierCode);
        }
        public List<Billling> GetBillInformation(string strCall, string fDate, string tDate)
        {
            return new BillingBLL().GetBillInformation(strCall, fDate, tDate);
        }
        public short InserSupplierType(ContractorType obgContype)
        {
            return new BillingBLL().InserSupplierType(obgContype);
        }

        public short UpdateSupplierType(ContractorType obgContype)
        {
            return new BillingBLL().UpdateSupplierType(obgContype);
        }
        public List<ContractorType> DisplayContractorType(string call, string where,int module)
        {
            return new BillingBLL().DisplayContractorType(call, where, module);
        }
        public short InserContMapping(ContractorType obgContype)
        {
            return new BillingBLL().InserContMapping(obgContype);

        }
        public short UpdateSupplirBangla(string strCode, string strSuuplierBangla, string strSupplierType)
        {
            return new BillingBLL().UpdateSupplirBangla(strCode, strSuuplierBangla, strSupplierType);
        }
        public List<Billling> GetSupplierDueList(string call, string fdate, string tdate)
        {
            return new BillingBLL().GetSupplierDueList(call, fdate, tdate);
        }
        public string InsertBillApprovedMaster(Billling objBill)
        {
            return new BillingBLL().InsertBillApprovedMaster(objBill);
        }
        public short InsertBillApproved(string strRefNo, string strgmrNo,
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
                                   )
        {

            return new BillingBLL().InsertBillApproved(strRefNo, strgmrNo,
                                                          strPoNo,
                                                          strSupplierID,
                                                          strDate,
                                                          strBillNo,
                                                          strBillDate,
                                                          dblBillAmount,
                                                          strRemarks,
                                                          strHisberKath,
                                                          objBill,
                                                          dblTaxPer,
                                                          dblTaxAmount,
                                                          dblVatPer,
                                                          dblVatAmount,
                                                          dblNetAmount);



        }

        //**********************End

        public short UpdateVoucherPost(string stRefNO, string strEntryBy, string strStatus, int Mode)
        {
            return new ACCMSSetupBLL().UpdateVoucherPost(stRefNO, strEntryBy, strStatus, Mode);
        }
        public List<LedgerRO> GetGroupCrossTab(string pfdate, string pTdate,string pGrCode)
        {
            return new ACCMSSetupBLL().GetGroupCrossTab(pfdate, pTdate, pGrCode);
        }
        public List<ProfitlossRO> GetProfitLossDailyBasis(string pfdate, string pTdate)
        {
            return new ACCMSSetupBLL().GetProfitLossDailyBasis(pfdate, pTdate);
        }
        public short SavePurposeSetup(Purpose prs)
        {
            return new ACCMSSetupBLL().SavePurposeSetup(prs);
        }
        public short UpdatePurpose(Purpose uprs)
        {
            return new ACCMSSetupBLL().UpdatePurpose(uprs);
        }
        public List<Purpose> GetPurpose()
        {
            return new ACCMSSetupBLL().GetPurpose();
        }
        public List<GroupsConfig> GetGroupsConfiguration()
        {
            return new ACCMSSetupBLL().GetGroupsConfiguration();
        }
        public List<Branch> GetBranch()
        {
            return new ACCMSSetupBLL().GetBranch();
        }
        public int VerifyPurpose(string purposeid)
        {
            return new ACCMSSetupBLL().VerifyPurpose(purposeid);
        }
        public List<CollectionSummaryRO> GetCollectionDetails(string wherecondition)
        {
            return new CollectionSummaryBLL().GetCollectionDetails(wherecondition);
        }
        public List<CollectionSummaryRO> GetsSummary(string wherecondition)
        {
            return new CollectionSummaryBLL().GetsSummary(wherecondition);
        }
        public short SaveBranchSetup(Branch branch)
        {
            return new ACCMSSetupBLL().SaveBranchSetup(branch);
        }
        public short SaveGroupSetup(GroupsConfig grp)
        {
            return new ACCMSSetupBLL().SaveGroupSetup(grp);
        }
        public Dictionary<string, string> GetGroups(string type)
        {
            return new ACCMSSetupBLL().GetGroups(type);
        }
        public List<GroupsConfig> GetGroupTreeview()
        {
            return new ACCMSSetupBLL().GetGroupTreeview();
        }
        public List<Ledgers> GetLegerTreeview(string strGroups)
        {
            return new ACCMSSetupBLL().GetLegerTreeview(strGroups);
        }
        public Dictionary<string, string> GetLedgerUnder(string type)
        {
            return new ACCMSSetupBLL().GetLedgerUnder(type);
        }
        public short SaveLedgerSetup(Ledgers  objLedger)
        {
            return new ACCMSSetupBLL().SaveLedgerSetup(objLedger);
        }
        public List<Ledgers> GetDebitTotal()
        {
            return new ACCMSSetupBLL().GetDebitTotal();
        }
        public List<Ledgers> GetCreditTotal()
        {
            return new ACCMSSetupBLL().GetCreditTotal();
        }
        public List<Ledgers> GetLedgersNameDr()
        {
            return new ACCMSSetupBLL().GetLedgersNameDr();
        }
        public List<Ledgers> GetLedgersNameCr()
        {
            return new ACCMSSetupBLL().GetLedgersNameCr();
        }
        public List<Ledgers> CheckBankLedger(string strLedgersName)
        {
            return new ACCMSSetupBLL().CheckBankLedger(strLedgersName);
        }
        public List<Ledgers> GetAllLedgers()
        {
            return new ACCMSSetupBLL().GetAllLedgers();
        }
        public List<VoucherTransaction> GetVoucherNo(int lngVoucherType)
        {
            return new ACCMSSetupBLL().GetVoucherNo(lngVoucherType);
        }
        public string SaveVoucherSetup(string strRefNo, VoucherTransaction objVoucher)
        {
            return new ACCMSSetupBLL().SaveVoucherSetup(strRefNo, objVoucher);
        }
        public short SaveVoucheChildrSetup(string strRefNo,VoucherTransaction objVoucher)
        {
            return new ACCMSSetupBLL().SaveVoucheChildrSetup(strRefNo, objVoucher);
        }
        public List<VoucherTransaction> GetVoucherTransactionDetails(int lngVoucherType, string fdate, string tdate, string Poststatus)
        {
            return new ACCMSSetupBLL().GetVoucherTransactionDetails(lngVoucherType,fdate,tdate,Poststatus);
        }
        public short UpdateBranchSetup(Branch branch)
        {
            return new ACCMSSetupBLL().UpdateBranchSetup(branch);
        }
        public short DeleteBranch(Branch branch)
        {
            return new ACCMSSetupBLL().DeleteBranch(branch);
        }
        public short UpdateGroupSetup(GroupsConfig groups)
        {
            return new ACCMSSetupBLL().UpdateGroupSetup(groups);
        }
        public short DeleteGroupSetup(GroupsConfig objGroups)
        {
            return new ACCMSSetupBLL().DeleteGroupSetup(objGroups);
        }
        public List<Ledgers> GetLedgersDetails()
        {
            return new ACCMSSetupBLL().GetLedgersDetails();
        }
        public short DeleteLedger(long lngSlNo)
        {
            return new ACCMSSetupBLL().DeleteLedger(lngSlNo);
        }
        public List<Ledgers> GetDisplayLedgers(long lngSlNo)
        {
            return new ACCMSSetupBLL().GetDisplayLedgers(lngSlNo);
        }
        public short UpdateLedgerSetup(Ledgers ldr)
        {
            return new ACCMSSetupBLL().UpdateLedgerSetup(ldr);
        }
        public List<Ledgers> GetLedegrCode(string strLedgerName)
        {
            return new ACCMSSetupBLL().GetLedegrCode(strLedgerName);
        }
        public List<Ledgers> GetLederName(string strLedgerCode)
        {
            return new ACCMSSetupBLL().GetLederName(strLedgerCode);
        }
        public short DeleteVoucher(string strVoucherNo,int vintVoucherType)
        {
            return new ACCMSSetupBLL().DeleteVoucher(strVoucherNo,vintVoucherType);
        }
        public short SaveFixedAssetsSetup(FixedAssets fassets)
        {
            return new ACCMSSetupBLL().SaveFixedAssetsSetup(fassets);
        }
        public List<FixedAssets> GetFixedAssetsLedger()
        {
            return new ACCMSSetupBLL().GetFixedAssetsLedger();
        }
        public List<VoucherTransaction> GetdisplayvoucherDetails(string strRefNo, int vType)
        {
            return new ACCMSSetupBLL().GetdisplayvoucherDetails(strRefNo, vType);
        }
        public List<LedgerRO> GetLedgerReports(string strVoucherNo)
        {
            return new ACCMSSetupBLL().GetLedgerReports(strVoucherNo);
        }
        public Dictionary<string, string> GetBranchConfig(string  strBranch)
        {
            return new ACCMSSetupBLL().GetBranchConfig(strBranch);
        }
        public List<TrailBalanceRO> GetTraiBalanceReports(string f_date,string t_date,string strBranchID,string strCall)
        {
            return new ACCMSSetupBLL().GetTraiBalanceReports(f_date, t_date, strBranchID,strCall);
        }
        public List<TrailBalanceRO> DisplayTrailBalance(string strDiffName, double dblDiffAmount)
        {
            return new ACCMSSetupBLL().DisplayTrailBalance(strDiffName, dblDiffAmount);
        }
        public Dictionary <string,string> GetIndividualVoucherNo(int intvouchertype)
        {
            return new CollectionSummaryBLL().GetIndividualVoucherNo(intvouchertype);
        }
        public List<VoucherRO> GetIndividualVoucherReports(string F_Date, string T_date, string strBranchID, int intVType, string strControlsName, string strVoucherNo = "",string PostStatus="")
        {
            return new CollectionSummaryBLL().GetIndividualVoucherReports(F_Date, T_date, strBranchID, intVType, strControlsName, strVoucherNo,PostStatus);
        }
        public Dictionary<string, string> GetLedgerInformation(string strControl)
        {
            return new CollectionSummaryBLL().GetLedgerName(strControl);
        }

        public List<GRP_1036> GetLedgerDetailsReport_1036(string strLedgerCode, string fDate, string tDate)
        {
            return new CollectionSummaryBLL().GetLedgerDetailsReport_1036(strLedgerCode, fDate, tDate);
        }

        public List<LedgerRO> GetLedgerDetailsReport(string strLedgerCode, string strBranchId, string fDate, string tDate, string strControl, int inttype)
        {
            return new CollectionSummaryBLL().GetLedgerDetailsReport(strLedgerCode, strBranchId, fDate, tDate, strControl, inttype);
        }
        public List<VoucherTransaction> GetVoucherSearch(string strVoucherNo, int intvtype)
        {
            return new ACCMSSetupBLL().GetVoucherSearch(strVoucherNo, intvtype);
        }
        public short InsertLedgerOpening(LedgerOpening objTran)
        {
            return new ACCMSSetupBLL().InsertLedgerOpening(objTran);
        }
        public short UpdateLedgerOpening(LedgerOpening objTran)
        {
            return new ACCMSSetupBLL().UpdateLedgerOpening(objTran);
        }
        public List<LedgerOpening> GetLedgerOpn()
        {
            return new ACCMSSetupBLL().GetLedgerOpn();
        }

        public Dictionary<string, string> GetLedgersNameDrNew(string type)
        {
            return new ACCMSSetupBLL().GetLedgersNameDrNew(type);
        }

        public Dictionary<string, string> GetBraNewConfig(string type)
        {
            return new ACCMSSetupBLL().GetBraNewConfig(type);
        }
        public List<BalanceSheetRO> DisplayBalanceSheet(string strbranchId, string strFDate, string strTdate, string strDiff, int intPrimaryType, double dblAmount)
        {
            //return new CollectionSummaryBLL().DisplayBalanceSheet(strbranchId, strFDate, strTdate, strDiff,intPrimaryType,dblAmount);
            return new CollectionSummaryBLL().DisplayBalanceSheet(strbranchId, strFDate, strTdate, strDiff, intPrimaryType, dblAmount);
        }
        
        public List<BalanceSheetRO> GetBalanceSheetReports(string f_Date, string t_Date, string strBarnchId)
        {
            return new CollectionSummaryBLL().GetBalanceSheetReports(f_Date, t_Date, strBarnchId);
        }

        public List<InccomeExpensesRO> GetIncomeExpensesReports(string Control, string strBranchId, string F_Date, string T_Date, int primarytype)
        {
            return new CollectionSummaryBLL().GetIncomeExpensesReports(Control, strBranchId, F_Date, T_Date, primarytype);
        }

        public List<ProfitlossRO> GetProfitLossReports(string Control, string strBranchId, string F_Date, string T_Date, int primarytype)
        {
            return new CollectionSummaryBLL().GetProfitLossReports(Control, strBranchId, F_Date, T_Date, primarytype);
        }

        public List<FixedAssets> LoadFixedAssetsLedger()
        {
            return new ACCMSSetupBLL().LoadFixedAssetsLedger();
        }
        public short UpdateFixedAssetsSetup(FixedAssets objTran)
        {
            return new ACCMSSetupBLL().UpdateFixedAssetsSetup(objTran);
        }
        public short DeleteFixedAssetsSetup(FixedAssets objTran)
        {
            return new ACCMSSetupBLL().DeleteFixedAssetsSetup(objTran);
        }
        public List<TreeviewRO> GetTreeview(string strRefNo)
        {
            return new CollectionSummaryBLL().GetTreeview(strRefNo);
        }

        public List<GroupsConfig> GetgroupDetails(string strGroupName)
        {
            return new ACCMSSetupBLL().GetgroupDetails(strGroupName);
        }


        public short SaveCategorySetup(CostCategory cat)
        {
            return new ACCMSSetupBLL().SaveCategorySetup(cat);
        }
        public short UpdateCategorySetup(CostCategory cat)
        {
            return new ACCMSSetupBLL().UpdateCategorySetup(cat);
        }

        public short DeleteCategorySetup(string strCatCode,CostCategory cat)
        {
            return new ACCMSSetupBLL().DeleteCategorySetup(strCatCode,cat);
        }

        public List<CostCategory> GetCostCategory()
        {
            return new ACCMSSetupBLL().GetCostCategory();
        }
        public Dictionary<string, string> LoadCategory()
        {
            return new CollectionSummaryBLL().LoadCategory();
        }

        public short SaveRevenueHeadGr(RevenueHeadGroup rvgr)
        {
            return new RevenueSetupBLL() .SaveRevenueHeadGr(rvgr);
        }
        public short UpdateRevHdGr(RevenueHeadGroup urvgr)
        {
            return new RevenueSetupBLL().UpdateRevHdGr(urvgr);
        }
        public short SaveRevenueHead(RevenueHead rvihd)
        {
            return new RevenueSetupBLL().SaveRevenueHead(rvihd);
        }
        public short UpdateRevHead(RevenueHead urvshd)
        {
            return new RevenueSetupBLL().UpdateRevHead(urvshd);
        }
        public List<RevenueHeadGroup> GetRevHdGrps()
        {
            return new RevenueSetupBLL().GetRevHdGrps();
        }
        public int VerifyRevHdGr(string groupid)
        {
            return new RevenueSetupBLL().VerifyRevHdGr(groupid);
        }
        public Dictionary<string, string> GetRevHdGrps(string type)
        {
            Dictionary<string, string> rvgr = new Dictionary<string, string>();
            foreach (RevenueHeadGroup rvh in new RevenueSetupBLL().GetRevHdGrps())
            {
                rvgr.Add(rvh.ID, rvh.Title);
            }
            return rvgr;
        }

        public List<RevenueHead> GetRevenueHead()
        {
            return new RevenueSetupBLL().GetRevenueHead();
        }
        public List<RevenueHead> GetRevenueHeads(string headgr)
        {
            return new RevenueSetupBLL().GetRevenueHeads(headgr);
        }
        public Dictionary<string, string> GetRevenueHead(string type)
        {
            Dictionary<string, string> rvhd = new Dictionary<string, string>();

            foreach (RevenueHead rvh in new RevenueSetupBLL().GetRevenueHead())
            {
                rvhd.Add(rvh.ID, rvh.Title);
            }
            return rvhd;
        }
        public int VerifyRevHead(string headid)
        {
            return new RevenueSetupBLL().VerifyRevHead(headid);
        }
        public Dictionary<string, string> GetRevenueHeads(string type, string headgr)
        {
            Dictionary<string, string> revhd = new Dictionary<string, string>();
            foreach (RevenueHead rvhd in new RevenueSetupBLL().GetRevenueHeads(headgr))
            {
                revhd.Add(rvhd.ID, rvhd.Title);
            }
            return revhd;
        }

        public short SaveHeadAssign(DepartmentRevenueHead hdas)
        {
            return new RevenueSetupBLL().SaveHeadAssign(hdas);
        }
        public short UpdateHdAss(DepartmentRevenueHead uhdas)
        {
            return new RevenueSetupBLL().UpdateHdAss(uhdas);
        }
        public List<DepartmentRevenueHead> GetHeadAssign()
        {
            return new RevenueSetupBLL().GetHeadAssign();
        }
        public List<DepartmentRevenueHead> GetHeadAssign(string departmentID)
        {
            return new RevenueSetupBLL().GetHeadAssign(departmentID);
        }

        public Dictionary<string, string> GetRevenueGroup()
        {
            return new RevenueSetupBLL().GetRevenueGroup();
        }
        public Dictionary<string, string> GetLedgerCodeAllocation()
        {
            return new CollectionSummaryBLL().GetLedgerCodeAllocation();
        }
        public List<CostCenterTransation> GetCostCenterTransaction(string Control, string Where, string Where1)
        {
            return new CollectionSummaryBLL().GetCostCenterTransaction(Control, Where, Where1);

        }
        public List<CostCenterTransation> DisplayCostcenterTransaction(string Control, string Where, string Where1)
        {
            return new CollectionSummaryBLL().DisplayCostcenterTransaction(Control, Where, Where1);

        }
        public short SaveCostCentertransaction(string strRefNo, string strCategoryCode, string stDate, string strCostCenterCode, string strLedgerCode, double Amount,CostCenterTransation oct)
        {
            return new ACCMSSetupBLL().SaveCostCentertransaction(strRefNo, strCategoryCode, stDate, strCostCenterCode, strLedgerCode, Amount, oct);
        }

        public short UpdateCostCenterTran(string strRefNo, string strCategoryCode, string stDate, string strCostCenterCode, string strLedgerCode, double Amount, CostCenterTransation oct)
        {
            return new ACCMSSetupBLL().UpdateCostCenterTran(strRefNo, strCategoryCode, stDate, strCostCenterCode, strLedgerCode, Amount,oct);
        }
        public List<CostCategoryRO> GetCostCategoryReport(string control, string Where, string Branchid, string fDate, string tDate)
        {
            return new CollectionSummaryBLL().GetCostCategoryReport(control, Where, Branchid, fDate, tDate);
        }
        public List<CashflowRO> GetCashflowReport(string control, string Where, string Branchid, string fDate, string tDate)
        {
            return new CollectionSummaryBLL().GetCashflowReport(control, Where, Branchid, fDate, tDate);
        }
        public short SaveTree(string strparent, string strgroup, string strgroup1)
        {
            return new ACCMSSetupBLL().SaveTree(strparent, strgroup, strgroup1);
        }
        public List<CostCategoryTreeview> GetCostcategoryTreeview(string control, string Where, string Where1)
        {
            return new CollectionSummaryBLL().GetCostcategoryTreeview(control, Where, Where1);
        }
        public List<CostCategoryTreeview> GetCostcenterTreeview(string control, string Where, string Where1)
        {
            return new CollectionSummaryBLL().GetCostcenterTreeview(control, Where, Where1);
        }
        public List<CollectionRO> GetCollectionHospital(int Where, string F_Date, string T_Date, string strBranchId)
        {
            return new CollectionSummaryBLL().GetCollectionHospital(Where,F_Date, T_Date, strBranchId);
        }
        public List<GroupsConfig> GetGroupTreeviewSelection(string strSelection)
        {
            return new ACCMSSetupBLL().GetGroupTreeviewSelection(strSelection);
        }
        public List<VoucherTransaction> GetArchieve(string Control, string strWhere, int intWhere1, string Fdate, string Tdate, string PostStatus)
        {
            return new ACCMSSetupBLL().GetArchieve(Control, strWhere, intWhere1, Fdate, Tdate,PostStatus);
        }


        public List<BankReconcilation> GetBankReconcilation(string Contol, string where, string Fdate, string Tdate)
        {
            return new ACCMSSetupBLL().GetBankReconcilation(Contol, where, Fdate, Tdate);
        }
        public List<BankReconcilation> GetParticulars(string Contol, string where, string where1)
        {
            return new ACCMSSetupBLL().GetParticulars(Contol, where, where1);
        }
        public Dictionary<string, string> GetLedgerNameBank()
        {
            return new ACCMSSetupBLL().GetLedgerNameBank();
        }
        public short SaveBankReconcilationSetup(string strRefNo, string strBID, int intVtype, string strDate, string strBrLcode, string strLcode, double dblDr, double dblCr,
                                                double dblChildAmount, string strtoby, string strChequeNo, string strchequeDate, string strBankDate, string strBkChargePer,
                                                double dblBkAmount, double dblNetAmount, string sstrPostStatus, BankReconcilation Br)
        {
            return new ACCMSSetupBLL().SaveBankReconcilationSetup(strRefNo, strBID, intVtype, strDate, strBrLcode, strLcode, dblDr, dblCr,
                                                      dblChildAmount, strtoby, strChequeNo, strchequeDate, strBankDate, strBkChargePer,
                                                    dblBkAmount, dblNetAmount, sstrPostStatus, Br);
        }
        public List<BankReconcilationRO> GetBankReconcilationRpt(string Where, string F_Date, string T_Date, string strBranchId)
        {
            return new CollectionSummaryBLL().GetBankReconcilationRpt(Where, F_Date, T_Date, strBranchId);
        }
        public List<FixedAssets> GetLocation()
        {
            return new CollectionSummaryBLL().GetLocation();
        }

        public List<FixedAssets> Getsupplier()
        {
            return new CollectionSummaryBLL().Getsupplier();
        }

        public short SaveAdjustment(FixedAssetsAdjustment FaAdj)
        {
            return new ACCMSSetupBLL().SaveAdjustment(FaAdj);
        }
        public short UpdateAdjustment(FixedAssetsAdjustment FaAdj)
        {
            return new ACCMSSetupBLL().UpdateAdjustment(FaAdj);
        }

        public short DeleteAdjustment(FixedAssetsAdjustment FaAdj)
        {
            return new ACCMSSetupBLL().DeleteAdjustment(FaAdj);
        }
        public List<FixedAssetsAdjustment> GetFixedAssetsAdjustment()
        {
            return new CollectionSummaryBLL().GetFixedAssetsAdjustment();

        }
        public List<FixedAssetsRO> GetFixedAssetsRo(string F_Date, string T_Date, string strWhere)
        {
            return new CollectionSummaryBLL().GetFixedAssetsRo(F_Date, T_Date,strWhere);
        }
        public List<FixedAssets> GetFxdDepreciationLedger()
        {
            return new ACCMSSetupBLL().GetFxdDepreciationLedger();
        }
        public Dictionary<string, string> GetSupplierLedger(string Ledgergroup)
        {
            return new CollectionSummaryBLL().GetSupplierLedger(Ledgergroup);
        }
        public Dictionary<string, string> GetManufacturerName()
        {
            return new CollectionSummaryBLL().GetManufacturerName();
        }
        public List<FixedAssetsDetailsRO> GetFixedAssetsDetailsRo(string F_Date, string T_Date)
        {
            return new CollectionSummaryBLL().GetFixedAssetsDetailsRo(F_Date, T_Date);
        }
        public short SaveWrittenDownValue(string F_Date, string T_Date, string strWhere)
        {
            return new ACCMSSetupBLL().SaveWrittenDownValue(F_Date, T_Date, strWhere);
        }
        public List<TrailBalanceRO> GetTraiBalanceReportsLedger(string F_Date, string T_Date, string strBranchId)
        {
            return new ACCMSSetupBLL().GetTraiBalanceReportsLedger(F_Date, T_Date, strBranchId);
        }
        public List<CashflowRO> GetCashOpening(string fDate, string tDate)
        {
            return new CollectionSummaryBLL().GetCashOpening(fDate, tDate);
        }


        public short UpdateScript(string strLedgercode, string grcode)
        {
            return new CollectionSummaryBLL().UpdateScript(strLedgercode, grcode);
        }


        public short InsertFiscalYear(FinancialYear fy)
        {
            return new ACCMSSetupBLL().InsertFiscalYear(fy);
        }

        public short UpdateFiscalYear(FinancialYear fy)
        {
            return new ACCMSSetupBLL().UpdateFiscalYear(fy);
        }


        public List<FinancialYear> GetFiscalYear()
        {
            return new ACCMSSetupBLL().GetFiscalYear();
        }
        public List<FinancialYear> GetActiveFiscalYear()
        {
            return new ACCMSSetupBLL().GetActiveFiscalYear();
        }

        public short DeleteLedgerTreeview(string strLedgerName, Ledgers fy)
        {
            return new ACCMSSetupBLL().DeleteLedgerTreeview(strLedgerName,fy);
        }

        public short DeleteGroupTreeview(string strGrName, GroupsConfig fy)
        {
            return new ACCMSSetupBLL().DeleteGroupTreeview(strGrName, fy);
        }
        public List<LedgerRO> get_vendor_id(string strControl)
        {
            return new CollectionSummaryBLL().get_vendor_id(strControl);
        }
        public List<LedgerRO> get_phar_vendor_id(string strControl)
        {
            return new CollectionSummaryBLL().get_phar_vendor_id(strControl);
        }
        public List<LedgerRO> GetDocName(string strControl)
        {
            return new CollectionSummaryBLL().GetDocName(strControl);
        }

        public List<LedgerRO> GetLedgerInformationGrid(string strControl)
        {
            return new CollectionSummaryBLL().GetLedgerInformationGrid(strControl);
        }

        public List<OPDPayment> GetCollectionSummary(string StartDate, string EndDate)
        {
            return new CollectionSummaryBLL().GetCollectionSummary(StartDate, EndDate);
        }

        public List<BankReconcilation> GetBankReconPost(string pwhere)
        {
            return new CollectionSummaryBLL().GetBankReconPost(pwhere);
        }

        public short InsertIntegretedBr(string MofuleRefNo, double dblTotalAmount, int voucheras, string strdate, string LedgerName, string ReverseLEdger, string Narration, int intModule, BankReconcilation fy)
        {
            return new ACCMSSetupBLL().InsertIntegretedBr(MofuleRefNo, dblTotalAmount, voucheras, strdate, LedgerName, ReverseLEdger, Narration, intModule, fy);
        }

        //public Dictionary<string, string> GetDeptGroupDicByType(string type)
        //{
        //    return new AdministrationSetupBLL().GetDeptGroupDicByType(type);
        //}

        //public Dictionary<string, string> GetDepartmentsetupDic(string type, string deptgr)
        //{
        //    return new AdministrationSetupBLL().GetDepartmentsetupDic(type, deptgr);
        //}


        //public Dictionary<string, string> GetDeptUnitDic(string deptgrp, string deptid)
        //{
        //    return new AdministrationSetupBLL().GetDeptUnitDic(deptgrp, deptid);
        //}






        public List<VoucherTransaction> GetAgnstRefNoFromLedger(string strLedgerName)
        {
            return new CollectionSummaryBLL().GetAgnstRefNoFromLedger(strLedgerName);
        }


        public List<Ledgers> GetLedgerNameJVDr()
        {
            return new CollectionSummaryBLL().GetLedgerNameJVDr();
        }

        public List<Ledgers> GetLedgerNameJVCr()
        {
            return new CollectionSummaryBLL().GetLedgerNameJVCr();
        }

        public List<VoucherTransaction> GetAmountFRefNo(string where)
        {
            return new CollectionSummaryBLL().GetAmountFRefNo(where);
        }


        public string SaveVoucherSetupSupp(string strRefNo, string strissueNo, VoucherTransaction objTran)
        {
            return new ACCMSSetupBLL().SaveVoucherSetupSupp(strRefNo, strissueNo, objTran);
        }


        public short SaveVoucheChildrSetupSupp(string strRefNo, VoucherTransaction objTran)
        {
            return new ACCMSSetupBLL().SaveVoucheChildrSetupSupp(strRefNo, objTran);
        }

       
        public List<LedgerRO> GetvoucherPaymentStatus(string where, string strBranchId, string F_Date, string T_Date)
        {
            return new CollectionSummaryBLL().GetvoucherPaymentStatus(where, strBranchId, F_Date, T_Date);
        }

        public List<CollectionRO> GetIPDTestFeeByMRNo(string MR_No)
        {
            return new CollectionSummaryBLL().GetIPDTestFeeByMRNo(MR_No);
        }

        public short SaveDumpSuppRefNo(string paymentstring)
        {
            return new ACCMSSetupBLL().SaveDumpSuppRefNo(paymentstring);
        }

        public List<VoucherTransaction> GetSuppJvfromDump(string strledgerName)
        {
            return new CollectionSummaryBLL().GetSuppJvfromDump(strledgerName);
        }

        public List<Ledgers> GetLedgerNamefromRef(string pwhere)
        {
            return new ACCMSSetupBLL().GetLedgerNamefromRef(pwhere);
        }

        public List<CollectionRO> GetUserWiseCollection(string where, string branchid, string fDate, string Tdate)
        {
            return new CollectionSummaryBLL().GetUserWiseCollection(where, branchid, fDate, Tdate);
        }

        public List<GRP_1036> GetLedgerDetailsReportNew_1036(string strLedgerCode, string fDate, string tDate)
        {
            return new CollectionSummaryBLL().GetLedgerDetailsReportNew_1036(strLedgerCode, fDate, tDate);
        }

        public List<LedgerRO> GetLedgerDetailsReportNew(string strLedgerCode, string strBranchId, string fDate, string tDate, string strControl)
        {
            return new CollectionSummaryBLL().GetLedgerDetailsReportNew(strLedgerCode, strBranchId, fDate, tDate, strControl);
        }

        public List<CollectionRO> GetOPDIPDDiagnosticService(string fDate, string Tdate)
        {
            return new CollectionSummaryBLL().GetOPDIPDDiagnosticService(fDate, Tdate);
        }


        public short SaveInventoryCosting(string Pfdate, string PTdate)
        {
            return new ACCMSSetupBLL().SaveInventoryCosting(Pfdate, PTdate);
        }


        public List<Ledgers> GetInventoryCosting(string Pfdate, string PTdate, int status)
        {
            return new ACCMSSetupBLL().GetInventoryCosting(Pfdate, PTdate,status);
        }


        public short SaveVoucherIntegretedCosting(string modulerefNo, double dblNetAmount, int intvtype, string strDate, string strLedger,
                                               string strReveseLedegr, string strNarration, int intModule, VoucherTransaction objTran)
        {
            return new ACCMSSetupBLL().SaveVoucherIntegretedCosting(modulerefNo, dblNetAmount, intvtype, strDate, strLedger,
                                                 strReveseLedegr, strNarration, intModule, objTran);
        }

        //**************************Co
        public Dictionary<string, string> GetDeptGroupDicByTypeHRM(string type)
        {
            return new RevenueSetupBLL().GetDeptGroupDicByTypeHRM(type);
        }

        public Dictionary<string, string> GetDeptSetup(string type)
        {
            return new RevenueSetupBLL().GetDeptSetup(type);
        }


        public short SaveGroupSetupNew(string strGRName, string strUnder,
                                                   string strNature, string strCashFlow, long lngSlNo, GroupsConfig grp)
        {
            return new ACCMSSetupBLL().SaveGroupSetupNew(strGRName, strUnder, strNature, strCashFlow, lngSlNo, grp);
        }


        public short UpdateGroupSetupNew(GroupsConfig grp)
        {
            return new ACCMSSetupBLL().UpdateGroupSetupNew(grp);
        }

        public short UpdateLedgerSetupNew(Ledgers objTran)
        {
            return new ACCMSSetupBLL().UpdateLedgerSetupNew(objTran);
        }

        public short SaveLedgerSetupNew(string strLedgerName, string strGrpUnder,
                                            string status, string Currencysymbol, int intCostCenter
                                            , string groupCodeAllocation, Ledgers objldr)
        {
            return new ACCMSSetupBLL().SaveLedgerSetupNew(strLedgerName, strGrpUnder,
                                           status, Currencysymbol, intCostCenter
                                           , groupCodeAllocation, objldr);
        }



        //public List<GroupsConfig> GetgroupNew()
        //{
        //    return new ACCMSSetupBLL().GetgroupNew();
        //}


        public List<GroupsConfig> GetGroupConfigNew()
        {
            return new ACCMSSetupBLL().GetGroupConfigNew();
        }


        public List<GroupsConfig> GetgroupSubLedger(string strName)
        {
            return new ACCMSSetupBLL().GetgroupSubLedger(strName);
        }

    
        public List<Ledgers> GetLedgerTreeviewSubLedger(string vstrRoot)
        {
            return new ACCMSSetupBLL().GetLedgerTreeviewSubLedger(vstrRoot);
        }

        public short UpdateSubledgerGroup(string strGrCode, int intstatus, GroupsConfig grp)
        {
            return new ACCMSSetupBLL().UpdateSubledgerGroup(strGrCode, intstatus, grp);
        }

        public List<GroupsConfig> GetSubledgerTreeview()
        {
            return new ACCMSSetupBLL().GetSubledgerTreeview();
        }

        public List<CollectionRO> GetRevenueHeadDept(string fDate, string Tdate)
        {
            return new RevenueSetupBLL().GetRevenueHeadDept(fDate, Tdate);
        }


        public List<ProfitlossRO> GetComprehensiveIncome(string Control, string strBranchId, string CF_Date, string CT_Date, string PF_Date, string PT_Date, int primarytype)
        {
            return new CollectionSummaryBLL().GetComprehensiveIncome(Control, strBranchId, CF_Date, CT_Date, PF_Date, PT_Date, primarytype);
        }

        public List<Billling> GetbangnaNameafterPpayment(string call, string where)
        {
            return new BillingBLL().GetbangnaNameafterPpayment(call, where);
        }

        public short UpdateBanglaAfterPayment(string strRemarks,
                                string strWhere)
        {
            return new BillingBLL().UpdateBanglaAfterPayment(strRemarks, strWhere);
        }

        public List<Medicine> GetIPDMedicine(string StartDate, string EndDate)
        {
            return new ACCMSSetupBLL().GetIPDMedicine(StartDate, EndDate);
        }
        public List<Medicine> GetOPDMedicine(string StartDate, string EndDate)
        {
            return new ACCMSSetupBLL().GetOPDMedicine(StartDate, EndDate);
        }
        public List<Medicine> GetAccesories(string StartDate, string EndDate)
        {
            return new ACCMSSetupBLL().GetAccesories(StartDate, EndDate);
        }

        public List<Medicine> GetMSUIPDAccesories(string StartDate, string EndDate)
        {
            return new ACCMSSetupBLL().GetMSUIPDAccesories(StartDate, EndDate);
        }


        public short SaveAccessoriesMedicineConsumption(string strvDate, double dblOpdMedicine, double dblIpdMedicine,
                                                         double dblBillabl, double dblMsuBillable,
                                                         string strentryby, string strcomID, string strlocID, string strMachineID)
        {
            return new ACCMSSetupBLL().SaveAccessoriesMedicineConsumption(strvDate, dblOpdMedicine, dblIpdMedicine, dblBillabl, dblMsuBillable, strentryby, strcomID, strlocID, strMachineID);
        }


        public string checkConsuomption(string StartDate)
        {
            return new ACCMSSetupBLL().checkConsuomption(StartDate);
        }
        public List<Billling> GetPaymentVoucherfromUniq(string where)
        {
            return new BillingBLL().GetPaymentVoucherfromUniq(where);
        }
        public List<Billling> GetDebitvoucherNo(string call, string where)
        {
            return new BillingBLL().GetDebitvoucherNo(call, where);
        }


        #region ---------- Added by Aloke
        public string Update_Rev_Header_Setup(string userid, string str)
        {
            return new RevenueSetupBLL().Update_Rev_Header_Setup(userid, str);

        }
        #endregion


        #region ALIM

        public short SaveChequePrint(ChequePrint rvgr)
        {
            return new RevenueSetupBLL().SaveChequePrint(rvgr);
        }

        public List<ChequePrint> GetChequePrint(string C_Amount, string C_CheqNo, string C_Bank_Name, string C_Payment_Type)
        {
            return new RevenueSetupBLL().GetChequePrint(C_Amount, C_CheqNo, C_Bank_Name, C_Payment_Type);
        }
        #endregion


        public Dictionary<string, string> GetBankDropDown()
        {
            return new CheqSetupBLL().GetBankDropDown();
        }

        public List<Bank> GetBank()
        {
           // return new ACCMSSetupBLL().GetBank();
            return new CheqSetupBLL().GetBank();
        }

        public short GenerateChequeSetup(Bank bk, string fromCheq, string toCheq,string PreFix ,string EntryBy, string CompanyID, string LocationID, string MachineID)
        {
            return new CheqSetupBLL().GenerateChequeSetup(bk, fromCheq, toCheq, PreFix, EntryBy, CompanyID, LocationID, MachineID);
        }

        public List<ChequePrint> GetChequeInformation(string strControl)
        {
            return new CheqSetupBLL().GetChequeInformation(strControl);
        }

        public short SaveChequeAllotment(string LCode, string Lname, string ChqNo, string Amount, string Chqdate, string ValidDate, string Payment_Type, string Remarks, string EntryBy, string CompanyID, string LocationID, string MachineID)
        {
            return new CheqSetupBLL().SaveChequeAllotment(LCode, Lname, ChqNo, Amount, Chqdate, ValidDate, Payment_Type, Remarks, EntryBy, CompanyID, LocationID, MachineID);
        }


        public List<LedgerRO> GetLedgerInformationGridByGroupCode(string strControl)
        {
            return new CheqSetupBLL().GetLedgerInformationGridByGroupCode(strControl);
        }

        public List<LCheque> GetLedgerInformationGridByGroupCodeLL(string strControl)
        {
            return new CheqSetupBLL().GetLedgerInformationGridByGroupCodeLL(strControl);
        }
        public List<ChequePrint> GetChequePrintReport(int Where, string cp_ChequeNo)
        {
            return new RevenueSetupBLL().GetChequePrintReport(Where, cp_ChequeNo);
        }


        public List<ChequeRegisterDetailsPrint> GetChequeRegisterPrintReport(int Where, string cp_ChequeNo)
        {
            return new CheqSetupBLL().GetChequeRegisterPrintReport(Where, cp_ChequeNo);
        }


        public List<ChequeBankAdvice> GetPaymentBankAdvice(int Where, string cp_ChequeNo)
        {
            return new CheqSetupBLL().GetPaymentBankAdvice(Where, cp_ChequeNo);
        }
        public string Delete_Cheque(string Cheque)
        {
            return new CheqSetupBLL().Delete_Cheque(Cheque);
        }

        public short SaveChequeNote(string chequeNo, string Note ,string EntryBy, string CompanyID, string LocationID, string MachineID)
        {
            return new CheqSetupBLL().SaveChequeNote(chequeNo, Note, EntryBy, CompanyID, LocationID, MachineID);
        }

    }
}
