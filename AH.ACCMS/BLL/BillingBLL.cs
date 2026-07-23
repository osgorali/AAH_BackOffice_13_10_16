using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AH.ACCMS.MODEL;
using AH.ACCMS.DAL;

namespace AH.ACCMS.BLL
{
    public class BillingBLL
    {
        public short UpdateBillCancelMasters(string strRefNo,
                       string user_id

                      )
        {

            return new BillTracking().UpdateBillCancelMasters(strRefNo,
                                                           user_id
                                                           );



        }
        public short UpdateBillApprovedMasters(string strRefNo,
                          string user_id

                         )
        {

            return new BillTracking().UpdateBillApprovedMasters(strRefNo,
                                                           user_id
                                                           );



        }
        public short UpdateBillApprovedMaster(string strRefNo, 
                              Billling objBill
                            
                             )
        {

            return new BillTracking().UpdateBillApprovedMaster(strRefNo, 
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

            return new BillTracking().UpdateBillApproved(strRefNo, strgmrNo,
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
            return new BillTracking().GetBiiListChecked(payment_no);
        }
        public List<Billling> GetManualBillInformation(string strCall, string fDate, string tDate, string entry_by)
        {
            return new BillTracking().GetManualBillInformation(strCall, fDate, tDate, entry_by);
        }
        public List<Billling> GetSuppWisePayment(string fDate, string tDate)
        {
            return new BillTracking().GetSuppWisePayment(fDate, tDate);
        }
        internal string GetBiiList_SuppStatus_New(string strStoreType, string fDate, string tDate, string strCall, string suppName, string status)
        {
            return new BillTracking().GetBiiList_SuppStatus_New(strStoreType, fDate, tDate, strCall, suppName, status);
        }
        internal string GetBiiList_Supplier_New(string strStoreType, string fDate, string tDate, string strCall, string suppName)
        {
            return new BillTracking().GetBiiList_Supplier_New(strStoreType, fDate, tDate, strCall, suppName);
        }
        internal string GetBiiList_New(string strStoreType, string fDate, string tDate, string strCall)
        {
            return new BillTracking().GetBiiList_New(strStoreType, fDate, tDate, strCall);
        }
        internal string GetGRN_Status_New()
        {
            return new BillTracking().GetGRN_Status_New();
        }
        public List<Billling> GetBillReceiptList(string call, string where, string fdate, string tDate)
        {
            return new BillTracking().GetBillReceiptList(call, where, fdate, tDate);
        }
        public short UpdateSupplierStatus(string strBillNo, string strgmrNo, string strPoNo,Int32 intstatus)
        {
            return new BillTracking().UpdateSupplierStatus(strBillNo, strgmrNo, strPoNo,intstatus);
        }
        public List<Billling> GetStrotetYpe()
        {
            return new BillTracking().GetStrotetYpe();
        }

        public List<Billling> GetAllPoFromStroreType(string pwhere, string pYear)
        {
            return new BillTracking().GetAllPoFromStroreType(pwhere, pYear);
        }
        public List<Billling> GetBiiList(string strStoreType, string fDate, string tDate, string strCall)
        {
            return new BillTracking().GetBiiList(strStoreType, fDate, tDate, strCall);
        }

        public List<Billling> GetPaymentDetails(string strStoreType, string fDate, string tDate, string strCall)
        {
            return new BillTracking().GetPaymentDetails(strStoreType, fDate, tDate, strCall);
        }
        public List<Billling> GetOthersBiiList(string strStoreType, string fDate, string tDate, string strCall)
        {
            return new BillTracking().GetOthersBiiList(strStoreType, fDate, tDate, strCall);
        }
        public List<Billling> GetBiilingSupplier(int intType)
        {
            return new BillTracking().GetBiilingSupplier(intType);
        }

        public Dictionary<string, string> GetBiilingContractorType()
        {
            Dictionary<string, string> oprSupp = new Dictionary<string, string>();
            foreach (ContractorType  opr in new BillTracking().GetBiilingContractorType())
            {
                oprSupp.Add(opr.ContractorTypeCode, opr.TypeNameEng);
            }
            return oprSupp;
        }



        //public Dictionary<string, string> OperationType(string type)
        //{
        //    Dictionary<string, string> oprType = new Dictionary<string, string>();
        //    foreach (OperationType opr in new OPRCollectionSummary().GetOperationType())
        //    {
        //        oprType.Add(opr.ID, opr.Title);
        //    }
        //    return oprType;
        //}

          public short InsertBillTracking(string strgmrNo ,
                                        string strPoNo,
                                        string strSupplierID ,
                                        string strDate ,
                                        string strBillNo ,
                                        string strBillDate ,
                                        double  dblBillAmount ,
                                        string strRemarks ,
                                        string strFwtoAc ,
                                        Billling  objbill,
                                        int intStatus,
                                        double dblCertiftAmount,
                                        string strReceiptKey 
                                        )
        {
            return new BillTracking().InsertBillTracking(strgmrNo, strPoNo, strSupplierID, strDate, strBillNo, strBillDate, dblBillAmount, strRemarks, strFwtoAc, objbill, intStatus, dblCertiftAmount,strReceiptKey);
        }


          public short UpdateApproved(string strUniqueKey, string strgmrNo, string strPoNo, short intstatus,
                                       string strReceivedDate, string strReturnDate, double dbltaxPer,
                                       double dbltaxAmount, double dblvatPer, double dblVatAmount, double dblNetAmount,string strReturnRemarks,
                                       Billling objBill)
          {
              return new BillTracking().UpdateApproved(strUniqueKey, strgmrNo, strPoNo, intstatus, strReceivedDate, strReturnDate,  dbltaxPer,
                                        dbltaxAmount, dblvatPer, dblVatAmount, dblNetAmount, strReturnRemarks, objBill);
          }

         public short InsertBillConfig(string strgmrNo,
                                       string strPoNo,
                                       string strSupplierID,
                                       int intinclusive,
                                       int intExclusive
                                      )
        {
            return new BillTracking().InsertBillConfig(strgmrNo, strPoNo, strSupplierID, intinclusive, intExclusive);
        }

         public List<Billling> GetBillConfig(string pgmrNo, string poNo, string pSupplierCode)
         {
             return new BillTracking().GetBillConfig(pgmrNo, poNo, pSupplierCode);
         }

         public List<Billling> GetBillInformation(string strCall, string fDate, string tDate)
         {
             return new BillTracking().GetBillInformation(strCall, fDate, tDate);
         }

         public short InserSupplierType(ContractorType obgContype)
         {
             return new BillTracking().InserSupplierType(obgContype);
         }

         public short UpdateSupplierType(ContractorType obgContype)
         {
             return new BillTracking().UpdateSupplierType(obgContype);
         }

         public List<ContractorType> DisplayContractorType(string call, string where, int module)
         {
             return new BillTracking().DisplayContractorType( call, where,module);
         }

         public short InserContMapping(ContractorType obgContype)
         {
             return new BillTracking().InserContMapping(obgContype);
         
         }

         public short UpdateSupplirBangla(string strCode, string strSuuplierBangla, string strSupplierType)
         {
             return new BillTracking().UpdateSupplirBangla(strCode, strSuuplierBangla, strSupplierType);
         }

         public string InsertBillApprovedMaster(Billling objBill)
         {
             return new BillTracking().InsertBillApprovedMaster(objBill);
         }

          public short InsertBillApproved(string strRefNo,string strgmrNo,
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

             return new BillTracking().InsertBillApproved(strRefNo,strgmrNo,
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

          public List<Billling> GetSupplierDueList(string call, string fdate, string tdate)
          {
              return new BillTracking().GetSupplierDueList(call, fdate, tdate);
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
              return  new BillTracking().InsertBillReceipt( strBillNo, stReceivaeddate,suppid,strBillDate,strPo,strGrn, dblgrnAmount, dblCertifyAmount,strRemarks,objBill);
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
              return new BillTracking().InsertPoReceipt(strPONo,strSuppliercode,stReceiveddate,dblBillAmount,intType,strRemarks,objBill);
          }


          public List<Billling> GetPoDetailsforBill(string call, string fdate, string tdate)
          {
              return new BillTracking().GetPoDetailsforBill(call, fdate, tdate);
          }

          public List<Billling> GetbangnaNameafterPpayment(string call, string where)
          {
              return new BillTracking().GetbangnaNameafterPpayment(call, where);
          }

           public short UpdateBanglaAfterPayment(string strRemarks,
                                   string strWhere)
          {
              return new BillTracking().UpdateBanglaAfterPayment(strRemarks, strWhere);
          }


           public List<Billling> GetPaymentVoucherfromUniq(string where)
           {
               return new BillTracking().GetPaymentVoucherfromUniq(where);
           }


           public List<Billling> GetDebitvoucherNo(string call, string where)
           {
               return new BillTracking().GetDebitvoucherNo(call,where);
           }

    }
}
