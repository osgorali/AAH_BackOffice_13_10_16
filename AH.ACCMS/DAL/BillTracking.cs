using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Oracle.DataAccess.Client;
using Oracle.DataAccess.Types;
using AH.ACCMS.MODEL;
using AH.DUtility;
using AH.OracleManager;


namespace AH.ACCMS.DAL
{
    public class BillTracking
    {
        private string connstring = Utility.GetConnectionString(Utility.Module.ACCMS);
        string packageName = string.Empty;
        public short UpdateBillCancelMasters(string strRefNo,
                       string user_id

                      )
        {
            packageName = "PKG_BILLING.UpdateBillCancelMaster";
            OracleParameter[] parameterList = new OracleParameter[]
            {
                new OracleParameter("prefno",OracleDbType.Varchar2,60,strRefNo,ParameterDirection.Input),
                new OracleParameter("pentryBy",OracleDbType.Varchar2 ,60,user_id,ParameterDirection.Input),
               


            };

            short i = DALHelper.Insert(connstring, packageName, parameterList);
            return 1;

        }
        public short UpdateBillApprovedMasters(string strRefNo,
                            string user_id

                           )
        {
            packageName = "PKG_BILLING.UpdateBillApprovedMaster";
            OracleParameter[] parameterList = new OracleParameter[]
            {
                new OracleParameter("prefno",OracleDbType.Varchar2,60,strRefNo,ParameterDirection.Input),
                new OracleParameter("pentryBy",OracleDbType.Varchar2 ,60,user_id,ParameterDirection.Input),
               


            };

            short i = DALHelper.Insert(connstring, packageName, parameterList);
            return 1;

        }

        public short UpdateBillApprovedMaster(string strRefNo, 
                               Billling objBill
                              
                              )
        {
            packageName = "PKG_BILLING.UpdateBillApprovedMaster";
            OracleParameter[] parameterList = new OracleParameter[]
            {
                new OracleParameter("prefno",OracleDbType.Varchar2,60,strRefNo,ParameterDirection.Input),
                new OracleParameter("pentryBy",OracleDbType.Varchar2 ,60,objBill.EntryParameter.EntryBy,ParameterDirection.Input),
               


            };

            short i = DALHelper.Insert(connstring, packageName, parameterList);
            return 1;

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
            packageName = "PKG_BILLING.UpdateBillApproved";
            OracleParameter[] parameterList = new OracleParameter[]
            {
                new OracleParameter("prefno",OracleDbType.Varchar2,60,strRefNo,ParameterDirection.Input),
                new OracleParameter("pgmrNo",OracleDbType.Varchar2,60,strgmrNo,ParameterDirection.Input),
                new OracleParameter("ppoNo",OracleDbType.Varchar2 ,60,strPoNo,ParameterDirection.Input),
                new OracleParameter("pSupplierID",OracleDbType.Varchar2 ,60,strSupplierID ,ParameterDirection.Input),
                new OracleParameter("pgmrDate",OracleDbType.Varchar2 ,60,strDate,ParameterDirection.Input),
                new OracleParameter("pBillNo",OracleDbType.Varchar2 ,60,strBillNo,ParameterDirection.Input),
                new OracleParameter("pInvoiceDate",OracleDbType.Varchar2 ,60,strBillDate,ParameterDirection.Input),
                new OracleParameter("pBillAmount",OracleDbType.Double,dblBillAmount,ParameterDirection.Input),
                new OracleParameter("pRemarks",OracleDbType.Varchar2 ,500,strRemarks,ParameterDirection.Input),
                new OracleParameter("pHisberKath",OracleDbType.Varchar2 ,500,strHisberKath,ParameterDirection.Input),
                new OracleParameter("pentryBy",OracleDbType.Varchar2 ,60,objBill.EntryParameter.EntryBy,ParameterDirection.Input),
                new OracleParameter("pCompID",OracleDbType.Varchar2 ,60,objBill.EntryParameter.CompanyID, ParameterDirection.Input),
                new OracleParameter("pMacId",OracleDbType.Varchar2 ,60,objBill.EntryParameter.MachineID,ParameterDirection.Input),
                new OracleParameter("ptaxper",OracleDbType.Double ,dblTaxPer,ParameterDirection.Input),
                new OracleParameter("ptaxAmount",OracleDbType.Double ,dblTaxAmount,ParameterDirection.Input),
                new OracleParameter("pvatper",OracleDbType.Double ,dblVatPer,ParameterDirection.Input),
                new OracleParameter("pvatAmount",OracleDbType.Double ,dblVatAmount,ParameterDirection.Input),
                new OracleParameter("pNetAmount",OracleDbType.Double ,dblNetAmount,ParameterDirection.Input),


            };

            short i = DALHelper.Insert(connstring, packageName, parameterList);
            return 1;

        }


        public List<Billling> GetBiiListChecked(string payment_no)
        {

            string packageName = "AGH_ACCMS.PKG_BILLING.GetBillDetChecked";

            OracleParameter[] parameterList = new OracleParameter[]{
            new OracleParameter("ref",OracleDbType.RefCursor,DBNull.Value,ParameterDirection.Output),
            new OracleParameter("p_bill_no",OracleDbType.Varchar2,payment_no,ParameterDirection.Input)
           
            

            };
            return GetBiiList(packageName, parameterList);

        }
        public List<Billling> GetManualBillInformation(string strCall, string fDate, string tDate, string entry_by)
        {

            string packageName = "AGH_ACCMS.PKG_BILLING.GetManualBillInfo";

            OracleParameter[] parameterList = new OracleParameter[]{
            new OracleParameter("ref",OracleDbType.RefCursor,DBNull.Value,ParameterDirection.Output),
            new OracleParameter("pcalll",OracleDbType.Varchar2,strCall,ParameterDirection.Input),
            new OracleParameter("pfdate",OracleDbType.Varchar2,fDate,ParameterDirection.Input),
            new OracleParameter("ptdata",OracleDbType.Varchar2,tDate,ParameterDirection.Input),
            new OracleParameter("p_entry_by",OracleDbType.Varchar2,entry_by,ParameterDirection.Input)
            

            };
            return GetBillInformation(packageName, parameterList);

        }
        internal string GetGRN_Status_New()
        {
            string packageName = "PKG_BILLING.Get_GRN_Status_New";
            OracleParameter[] paramterList = new OracleParameter[]{
             new OracleParameter("ref",OracleDbType.RefCursor,DBNull.Value,ParameterDirection.Output),
                
            };
            return Newtonsoft.Json.JsonConvert.SerializeObject(DALHelper.ExecuteProcedureDataTable(connstring, packageName, paramterList));
        }
        internal string GetBiiList_New(string strStoreType, string fDate, string tDate, string strCall)
        {
            string packageName = "PKG_BILLING.GetAllGrDetails_new";
            OracleParameter[] paramterList = new OracleParameter[]{
             new OracleParameter("ref",OracleDbType.RefCursor,DBNull.Value,ParameterDirection.Output),
            new OracleParameter("pcall",OracleDbType.Varchar2,strCall,ParameterDirection.Input),
            new OracleParameter("pstoretype",OracleDbType.Varchar2,strStoreType,ParameterDirection.Input ),
            new OracleParameter("pfdate",OracleDbType.Varchar2,fDate,ParameterDirection.Input),
            new OracleParameter("ptdata",OracleDbType.Varchar2,tDate,ParameterDirection.Input),               
               
               
            };
            return Newtonsoft.Json.JsonConvert.SerializeObject(DALHelper.ExecuteProcedureDataTable(connstring, packageName, paramterList));
        }
        internal string GetBiiList_Supplier_New(string strStoreType, string fDate, string tDate, string strCall, string suppName)
        {
            string packageName = "PKG_BILLING.GetAllGrSuppDetails_new";
            OracleParameter[] paramterList = new OracleParameter[]{
             new OracleParameter("ref",OracleDbType.RefCursor,DBNull.Value,ParameterDirection.Output),
            new OracleParameter("pcall",OracleDbType.Varchar2,strCall,ParameterDirection.Input),
            new OracleParameter("pstoretype",OracleDbType.Varchar2,strStoreType,ParameterDirection.Input ),
            new OracleParameter("psuppname",OracleDbType.Varchar2,suppName,ParameterDirection.Input ),
            new OracleParameter("pfdate",OracleDbType.Varchar2,fDate,ParameterDirection.Input),
            new OracleParameter("ptdata",OracleDbType.Varchar2,tDate,ParameterDirection.Input),               
               
               
            };
            return Newtonsoft.Json.JsonConvert.SerializeObject(DALHelper.ExecuteProcedureDataTable(connstring, packageName, paramterList));
        }
        internal string GetBiiList_SuppStatus_New(string strStoreType, string fDate, string tDate, string strCall, string suppName, string status)
        {
            string packageName = "PKG_BILLING.GetGrSuStatus_new";
            OracleParameter[] paramterList = new OracleParameter[]{
             new OracleParameter("ref",OracleDbType.RefCursor,DBNull.Value,ParameterDirection.Output),
            new OracleParameter("pcall",OracleDbType.Varchar2,strCall,ParameterDirection.Input),
            new OracleParameter("pstoretype",OracleDbType.Varchar2,strStoreType,ParameterDirection.Input ),
           
            new OracleParameter("psuppname",OracleDbType.Varchar2,suppName,ParameterDirection.Input ),
             new OracleParameter("pstatus",OracleDbType.Varchar2,status,ParameterDirection.Input ),
            new OracleParameter("pfdate",OracleDbType.Varchar2,fDate,ParameterDirection.Input),
            new OracleParameter("ptdata",OracleDbType.Varchar2,tDate,ParameterDirection.Input)             
               
               
            };
            return Newtonsoft.Json.JsonConvert.SerializeObject(DALHelper.ExecuteProcedureDataTable(connstring, packageName, paramterList));
        }

        public List<Billling> GetSuppWisePayment(string fDate, string tDate)
        {

            string packageName = "PKG_BILLING.GetSuppWiseReport";

            OracleParameter[] parameterList = new OracleParameter[]{
            new OracleParameter("ref",OracleDbType.RefCursor,DBNull.Value,ParameterDirection.Output),
            new OracleParameter("pfdate",OracleDbType.Varchar2,fDate,ParameterDirection.Input),
            new OracleParameter("ptdata",OracleDbType.Varchar2,tDate,ParameterDirection.Input),
            };
            return GetSuppWisePayment(packageName, parameterList);

        }

        private List<Billling> GetSuppWisePayment(string packageName, OracleParameter[] parameterList)
        {
            List<Billling> Bill = new List<Billling>();
            OracleDataReader rdr;
            rdr = DALHelper.ExecuteProcedure(connstring, packageName, parameterList);
            while (rdr.Read())
            {
                Billling objBill = new Billling();
                if (rdr["SuppId"].ToString() != "")
                {
                    objBill.VendorId = (string)rdr["SuppId"];
                }
                else
                {
                    objBill.VendorId = "";
                }
                if (rdr["SuppName"].ToString() != "")
                {
                    objBill.VendorName = (string)rdr["SuppName"];
                }
                else
                {
                    objBill.VendorName = "";
                }
                if (rdr["Phone"].ToString() != "")
                {
                    objBill.contactno = (string)rdr["Phone"];
                }
                else
                {
                    objBill.contactno = "";
                }
                if (rdr["PurchaseAmt"].ToString() != "")
                {
                    objBill.dblPurchaseAmount = Convert.ToDouble(rdr["PurchaseAmt"]);
                }
                else
                {
                    objBill.dblPurchaseAmount = 0;
                }
                if (rdr["CertifyAmt"].ToString() != "")
                {
                    objBill.dblCertifyAmnt = Convert.ToDouble(rdr["CertifyAmt"]);
                }
                else
                {
                    objBill.dblCertifyAmnt = 0;
                }
                if (rdr["BillAmount"].ToString() != "")
                {
                    objBill.BillAmount = Convert.ToDouble(rdr["BillAmount"]);
                }
                else
                {
                    objBill.BillAmount = 0;
                }
                if (rdr["TAXAMOUNT"].ToString() != "")
                {
                    objBill.dblTaxAmount = Convert.ToDouble(rdr["TAXAMOUNT"]);
                }
                else
                {
                    objBill.dblTaxAmount = 0;
                }
                if (rdr["VATAMOUNT"].ToString() != "")
                {
                    objBill.dblVatAmount = Convert.ToDouble(rdr["VATAMOUNT"]);
                }
                else
                {
                    objBill.dblVatAmount = 0;
                }
                if (rdr["NETAMOUNT"].ToString() != "")
                {
                    objBill.dblNetAmount = Convert.ToDouble(rdr["NETAMOUNT"]);
                }
                else
                {
                    objBill.dblNetAmount = 0;
                }

                Bill.Add(objBill);
            }
            rdr.Close();
            return Bill;

        }
        public List<Billling> GetBillReceiptList(string call, string where,string fdate,string tDate)
        {
            string packageName = "PKG_BILLING.GetBillReceiptList";
            OracleParameter[] parameterList = new OracleParameter[]{
            new OracleParameter("ref",OracleDbType.RefCursor,DBNull.Value,ParameterDirection.Output),
            new OracleParameter("pcall",OracleDbType.Varchar2,call,ParameterDirection.Input),
            new OracleParameter("pwhere",OracleDbType.Varchar2,where ,ParameterDirection.Input),
            new OracleParameter("pfdate",OracleDbType.Varchar2,fdate ,ParameterDirection.Input),
            new OracleParameter("pTdate",OracleDbType.Varchar2,tDate ,ParameterDirection.Input),
            };
            return GetBillReceiptList(packageName, parameterList);

        }

        private List<Billling> GetBillReceiptList(string packageName, OracleParameter[] parameterList)
        {
            List<Billling> Bill = new List<Billling>();
            OracleDataReader rdr;
            rdr = DALHelper.ExecuteProcedure(connstring, packageName, parameterList);
            while (rdr.Read())
            {
                Billling objBill = new Billling();
                if (rdr["billno"].ToString() != "")
                {
                    objBill.BillNumber = rdr["billno"].ToString();
                }
                else
                {
                    objBill.BillNumber = "";
                }
                if (rdr["billreceiveddate"].ToString() != "")
                {
                    objBill.strReceiveddate = rdr["billreceiveddate"].ToString();
                }
                else
                {
                    objBill.strReceiveddate = "";
                }
                if (rdr["grnamount"].ToString() != "")
                {
                    objBill.dblNetAmount = Convert.ToDouble(rdr["grnamount"]);
                }
                else
                {
                    objBill.dblNetAmount = 0;
                }

                if (rdr["certifyamount"].ToString() != "")
                {
                    objBill.dblCertifyAmnt = Convert.ToDouble(rdr["certifyamount"]);
                }
                else
                {
                    objBill.dblCertifyAmnt = 0;
                }
                if (rdr["PONO"].ToString() != "")
                {
                    objBill.PoNo = rdr["PONO"].ToString();
                }
                else
                {
                    objBill.PoNo = "";
                }
                if (rdr["GRNNO"].ToString() != "")
                {
                    objBill.GmrNo = rdr["GRNNO"].ToString();
                }
                else
                {
                    objBill.GmrNo = "";
                }



                Bill.Add(objBill);
            }
            rdr.Close();
            return Bill;

        }

        public List<Billling> GetStrotetYpe()
        {
            string packageName = "PKG_BILLING.GetAllStoreType";
            OracleParameter[] parameterList = new OracleParameter[]{
            new OracleParameter("ref",OracleDbType.RefCursor,DBNull.Value,ParameterDirection.Output)
            };
            return GetStrotetYpe(packageName, parameterList);

        }

        private List<Billling> GetStrotetYpe(string packageName, OracleParameter[] parameterList)
        {
            List<Billling> Bill = new List<Billling>();
            OracleDataReader rdr;
            rdr = DALHelper.ExecuteProcedure(connstring, packageName, parameterList);
            while (rdr.Read())
            {
                Billling objBill = new Billling();
                if (rdr["str_type_id"].ToString() != "")
                {
                    objBill.stroreType = rdr["str_type_id"].ToString();
                }
                else
                {
                    objBill.stroreType = "";
                }
                if (rdr["str_type_title"].ToString() != "")
                {
                    objBill.stroreTypeTitle = (string)rdr["str_type_title"];
                }
                else
                {
                    objBill.stroreTypeTitle = "";
                }

                Bill.Add(objBill);
            }
            rdr.Close();
            return Bill;

        }

        public List<Billling> GetBiilingSupplier(int intType)
        {
            string packageName = "PKG_BILLING.GetSupplier";
            OracleParameter[] parameterList = new OracleParameter[]{
            new OracleParameter("ref",OracleDbType.RefCursor,DBNull.Value,ParameterDirection.Output),
            new OracleParameter("pcall",OracleDbType.Int16,intType,ParameterDirection.Input),
            };
            return GetBiilingSupplier(packageName, parameterList);

        }

        private List<Billling> GetBiilingSupplier(string packageName, OracleParameter[] parameterList)
        {
            List<Billling> Bill = new List<Billling>();
            OracleDataReader rdr;
            rdr = DALHelper.ExecuteProcedure(connstring, packageName, parameterList);
            while (rdr.Read())
            {
                Billling objBill = new Billling();
                if (rdr["ID"].ToString() != "")
                {
                    objBill.VendorId = rdr["ID"].ToString();
                }
                else
                {
                    objBill.VendorId = "";
                }
                if (rdr["NAME"].ToString() != "")
                {
                    objBill.VendorName = (string)rdr["NAME"];
                }
                else
                {
                    objBill.VendorName = "";
                }

                Bill.Add(objBill);
            }
            rdr.Close();
            return Bill;

        }
        public List<Billling> GetBiiList(string strStoreType,string fDate,string tDate,string strCall)
        {
            
            string packageName = "PKG_BILLING.GetAllGrDetails";

            OracleParameter[] parameterList = new OracleParameter[]{
            new OracleParameter("ref",OracleDbType.RefCursor,DBNull.Value,ParameterDirection.Output),
            new OracleParameter("pcall",OracleDbType.Varchar2,strCall,ParameterDirection.Input),
            new OracleParameter("pstoretype",OracleDbType.Varchar2,strStoreType,ParameterDirection.Input ),
            new OracleParameter("pfdate",OracleDbType.Varchar2,fDate,ParameterDirection.Input),
            new OracleParameter("ptdata",OracleDbType.Varchar2,tDate,ParameterDirection.Input),
            

            };
            return GetBiiList(packageName, parameterList);

        }

        public List<Billling> GetPaymentDetails(string strStoreType, string fDate, string tDate, string strCall)
        {

            string packageName = "PKG_BILLING.GetGrnPaymentStatus";

            OracleParameter[] parameterList = new OracleParameter[]{
            new OracleParameter("ref",OracleDbType.RefCursor,DBNull.Value,ParameterDirection.Output),
            new OracleParameter("pcall",OracleDbType.Varchar2,strCall,ParameterDirection.Input),
            new OracleParameter("pstoretype",OracleDbType.Varchar2,strStoreType,ParameterDirection.Input ),
            new OracleParameter("pfdate",OracleDbType.Varchar2,fDate,ParameterDirection.Input),
            new OracleParameter("ptdata",OracleDbType.Varchar2,tDate,ParameterDirection.Input),
            

            };
            return GetBiiList(packageName, parameterList);

        }
        public List<Billling> GetOthersBiiList(string strStoreType, string fDate, string tDate, string strCall)
        {

            string packageName = "AGH_ACCMS.PKG_BILLING.GetOthersDetails";

            OracleParameter[] parameterList = new OracleParameter[]{
            new OracleParameter("ref",OracleDbType.RefCursor,DBNull.Value,ParameterDirection.Output),
            new OracleParameter("pcall",OracleDbType.Varchar2,strCall,ParameterDirection.Input),
            new OracleParameter("pstoretype",OracleDbType.Varchar2,strStoreType,ParameterDirection.Input ),
            new OracleParameter("pfdate",OracleDbType.Varchar2,fDate,ParameterDirection.Input),
            new OracleParameter("ptdata",OracleDbType.Varchar2,tDate,ParameterDirection.Input),
            

            };
            return GetBiiList(packageName, parameterList);

        }
        private List<Billling> GetBiiList(string packageName, OracleParameter[] parameterList)
        {
            List<Billling> Bill = new List<Billling>();
            OracleDataReader rdr;
            rdr = DALHelper.ExecuteProcedure(connstring, packageName, parameterList);
            while (rdr.Read())
            {
                Billling objBill = new Billling();
                if (rdr["STR_TYPE_ID"].ToString() != "")
                {
                    objBill.stroreType = rdr["STR_TYPE_ID"].ToString();
                }
                else
                {
                    objBill.stroreType = "";
                }
                if (rdr["mrr_id"].ToString() != "")
                {
                    objBill.GmrNo = (string)rdr["mrr_id"];
                }
                else
                {
                    objBill.GmrNo = "";
                }
                if (rdr["po_id"].ToString() != "")
                {
                    objBill.PoNo = (string)rdr["po_id"];
                }
                else
                {
                    objBill.PoNo = "";
                }

                if (rdr["supp_id"].ToString() != "")
                {
                    objBill.VendorId = (string)rdr["supp_id"];
                }
                else
                {
                    objBill.VendorId = "";
                }

                if (rdr["suppname"].ToString() != "")
                {
                    objBill.VendorName = (string)rdr["suppname"];
                }
                else
                {
                    objBill.VendorName = "";
                }
                if (rdr["NAME_BENG"].ToString() != "")
                {
                    objBill.bname = (string)rdr["NAME_BENG"];
                }
                else
                {
                    objBill.bname = "";
                }

                if (rdr["dt"].ToString() != "")
                {
                    objBill.PoDate = (string)rdr["dt"];
                }
                else
                {
                    objBill.PoDate = "";
                }
                if (rdr["invoicedate"].ToString() != "")
                {
                    objBill.InvoiceDate = (string)rdr["invoicedate"];
                }
                else
                {
                    objBill.InvoiceDate = "";
                }
                if (rdr["billrefno"].ToString() != "")
                {
                    objBill.BillUniqueKey = (string)rdr["billrefno"];
                }
                else
                {
                    objBill.BillUniqueKey = "";
                }

              //  objBill.dblCertifyAmnt =Convert.ToDouble( !rdr.IsDBNull(rdr.GetOrdinal("CERTIFYAMNT")) ? (string)rdr["CERTIFYAMNT"] : "0");
                    
                //    Convert.ToDouble(rdr["CERTIFYAMNT"]);

                objBill.dblCertifyAmnt = Convert.ToDouble(rdr["CERTIFYAMNT"]);
                objBill.BillAmount = Convert.ToDouble(rdr["billamnt"]);
                objBill.dblNetAmount = Convert.ToDouble(rdr["netamnt"]);
                objBill.intstatus = Convert.ToInt16(rdr["BILL_TRACK"]);

                objBill.intVatInclusive = Convert.ToInt16(rdr["vatinclusive"]);
                objBill.intTaxInclusive = Convert.ToInt16(rdr["taxinclusive"]);

                if (Convert.ToInt16(rdr["STATUS"]) == 1)
                {
                    objBill.strReceivedStatus = "Received";
                }
                else if (Convert.ToInt16(rdr["STATUS"]) == 2)
                {
                    objBill.strReceivedStatus = "Return";
                }
                else
                {
                    objBill.strReceivedStatus = "Not Received";
                }

                objBill.intPaymentStatus=Convert.ToInt16(rdr["paymentmode"]);


                if (rdr["receiveddate"].ToString() != "")
                {
                    objBill.strReceiveddate = (string)rdr["receiveddate"];
                }
                else
                {
                    objBill.strReceiveddate = "";
                }
                if (rdr["returndate"].ToString() != "")
                {
                    objBill.strReturndate = (string)rdr["returndate"];
                }
                else
                {
                    objBill.strReturndate = "";
                }

                if (rdr["returnbackdate"].ToString() != "")
                {
                    objBill.strReturnBackdate = (string)rdr["returnbackdate"];
                }
                else
                {
                    objBill.strReturnBackdate = "";
                }

                objBill.dblTaxPer = Convert.ToDouble(rdr["taxper"]);
                objBill.dblTaxAmount = Convert.ToDouble(rdr["taxamount"]);
                objBill.dblVatPer = Convert.ToDouble(rdr["vatper"]);
                objBill.dblVatAmount = Convert.ToDouble(rdr["vatamount"]);
               // objBill.dblNetAmount = Convert.ToDouble(rdr["netamount"]);
                if (rdr["billno"].ToString() != "")
                {
                    objBill.BillNumber = (string)rdr["billno"];
                }
                else
                {
                    objBill.BillNumber = "";
                }

                if (rdr["billdate"].ToString() != "")
                {
                    objBill.BillDate = (string)rdr["billdate"];
                }
                else
                {
                    objBill.BillDate = "";
                }

                if (rdr["PAYMENT_DATE"].ToString() != "")
                {
                    objBill.PAYMENT_DATE = (string)rdr["PAYMENT_DATE"];
                }
                else
                {
                    objBill.PAYMENT_DATE = "";
                }
                
                Bill.Add(objBill);
            }
            rdr.Close();
            return Bill;

        }

        public List<Billling> GetAllPoFromStroreType(string pwhere,string pYear)
        {
            string packageName = "PKG_BILLING.GetAllPoFromStroreType";
            OracleParameter[] parameterList = new OracleParameter[]{
            new OracleParameter("ref",OracleDbType.RefCursor,DBNull.Value,ParameterDirection.Output),
            new OracleParameter("pStoteType",OracleDbType.Varchar2,pwhere,ParameterDirection.Input),
            new OracleParameter("pYear",OracleDbType.Varchar2,pYear,ParameterDirection.Input)

            };
            return GetAllPoFromStroreType(packageName, parameterList);

        }

        private List<Billling> GetAllPoFromStroreType(string packageName, OracleParameter[] parameterList)
        {
            List<Billling> Bill = new List<Billling>();
            OracleDataReader rdr;
            rdr = DALHelper.ExecuteProcedure(connstring, packageName, parameterList);
            while (rdr.Read())
            {
                Billling objBill = new Billling();
                if (rdr["po_id"].ToString() != "")
                {
                    objBill.PoNo = rdr["po_id"].ToString();
                }
                else
                {
                    objBill.PoNo = "";
                }
                if (rdr["po_date"].ToString() != "")
                {
                    objBill.PoDate = rdr["po_date"].ToString();
                }
                if (rdr["PR_ID"].ToString() != "")
                {
                    objBill.GmrNo = rdr["PR_ID"].ToString();
                }
                else
                {
                    objBill.GmrNo = "";
                }
                
                Bill.Add(objBill);
            }
            rdr.Close();
            return Bill;

        }

        public short InsertBillTracking(string strgmrNo ,
                                        string strPoNo,
                                        string strSupplierID ,
                                        string strDate ,
                                        string strBillNo ,
                                        string strBillDate ,
                                        double  dblBillAmount ,
                                        string strRemarks ,
                                        string strFwtoAc ,
                                        Billling objBill,
                                        int intstatus,
                                        double  dblCertiftAmount ,
                                        string strReceiptKey 
                                       )
        {
            packageName = "PKG_BILLING.InsertBillTracking";
            OracleParameter[] parameterList = new OracleParameter[]
            {
                new OracleParameter("pgmrNo",OracleDbType.Varchar2,60,strgmrNo,ParameterDirection.Input),
                new OracleParameter("ppoNo",OracleDbType.Varchar2 ,60,strPoNo,ParameterDirection.Input),
                new OracleParameter("pSupplierID",OracleDbType.Varchar2 ,60,strSupplierID ,ParameterDirection.Input),
                new OracleParameter("pgmrDate",OracleDbType.Varchar2 ,60,strDate,ParameterDirection.Input),
                new OracleParameter("pBillNo",OracleDbType.Varchar2 ,60,strBillNo,ParameterDirection.Input),
                new OracleParameter("pBillDate",OracleDbType.Varchar2 ,60,strBillDate,ParameterDirection.Input),
                new OracleParameter("pBillAmount",OracleDbType.Double,dblBillAmount,ParameterDirection.Input),
                new OracleParameter("pRemarks",OracleDbType.Varchar2 ,60,strRemarks,ParameterDirection.Input),
                new OracleParameter("pFwtoAc",OracleDbType.Varchar2 ,60,strFwtoAc,ParameterDirection.Input),
                new OracleParameter("pentryBy",OracleDbType.Varchar2 ,60,objBill.EntryParameter.EntryBy,ParameterDirection.Input),
                new OracleParameter("pCompID",OracleDbType.Varchar2 ,60,objBill.EntryParameter.CompanyID, ParameterDirection.Input),
                new OracleParameter("pMacId",OracleDbType.Varchar2 ,60,objBill.EntryParameter.MachineID,ParameterDirection.Input),
                new OracleParameter("pintstatus",OracleDbType.Int16 ,2,intstatus,ParameterDirection.Input),
                 new OracleParameter("pcertifyAmnt",OracleDbType.Double ,dblCertiftAmount,ParameterDirection.Input),
                  new OracleParameter("preceiptKey",OracleDbType.Varchar2 ,strReceiptKey,ParameterDirection.Input),

            };

            short i = DALHelper.Insert(connstring, packageName, parameterList);
            return 1;
          
        }
        public short InsertBillConfig(string strgmrNo,
                                       string strPoNo,
                                       string strSupplierID,
                                       int intinclusive,
                                       int intExclusive
                                      )
        {
            packageName = "PKG_BILLING.InsertConfig";
            OracleParameter[] parameterList = new OracleParameter[]
            {
                new OracleParameter("pgmrNo",OracleDbType.Varchar2,60,strgmrNo,ParameterDirection.Input),
                new OracleParameter("ppoNo",OracleDbType.Varchar2 ,60,strPoNo,ParameterDirection.Input),
                new OracleParameter("pSupplierID",OracleDbType.Varchar2 ,60,strSupplierID ,ParameterDirection.Input),
                new OracleParameter("pinclusive",OracleDbType.Int16 ,2,intinclusive,ParameterDirection.Input),
                new OracleParameter("pinclusive",OracleDbType.Int16 ,2,intExclusive,ParameterDirection.Input),
            };

            short i = DALHelper.Insert(connstring, packageName, parameterList);
            return 1;

        }


        public short UpdateApproved(string strUniqueKey, string strgmrNo, string strPoNo, short intstatus, 
                                        string strReceivedDate, string strReturnDate, double  dbltaxPer ,
                                        double dbltaxAmount ,double dblvatPer,double dblVatAmount,double dblNetAmount,string strReturnRemarks,
                                        Billling objBill)
                                      
        {
            packageName = "PKG_BILLING.UpdateBillTracking";
            OracleParameter[] parameterList = new OracleParameter[]
            {
                new OracleParameter("puniqueKey",OracleDbType.Varchar2,60,strUniqueKey,ParameterDirection.Input),
                new OracleParameter("pgmrno",OracleDbType.Varchar2,60,strgmrNo,ParameterDirection.Input),
                new OracleParameter("ppono",OracleDbType.Varchar2,60,strPoNo,ParameterDirection.Input),
                new OracleParameter("pbillStatus",OracleDbType.Int16,2,intstatus,ParameterDirection.Input),
                new OracleParameter("pentryBy",OracleDbType.Varchar2 ,60,objBill.EntryParameter.EntryBy,ParameterDirection.Input),
                new OracleParameter("pReceivedvedDate",OracleDbType.Varchar2 ,60,strReceivedDate, ParameterDirection.Input),
                new OracleParameter("pReturnBy",OracleDbType.Varchar2 ,60,objBill.EntryParameter.EntryBy,ParameterDirection.Input),
                new OracleParameter("preturndate",OracleDbType.Varchar2 ,60,strReturnDate,ParameterDirection.Input),
                new OracleParameter("ptaxper",OracleDbType.Double ,dbltaxPer,ParameterDirection.Input),
                new OracleParameter("ptaxAmount",OracleDbType.Double ,dbltaxAmount,ParameterDirection.Input),
                new OracleParameter("pvatper",OracleDbType.Double ,dblvatPer,ParameterDirection.Input),
                new OracleParameter("pvatAmount",OracleDbType.Double ,dblVatAmount,ParameterDirection.Input),
                new OracleParameter("pnetamount",OracleDbType.Double ,dblNetAmount,ParameterDirection.Input),
                new OracleParameter("preturnremarks",OracleDbType.Varchar2 ,strReturnRemarks,ParameterDirection.Input),



            };

            short i = DALHelper.Insert(connstring, packageName, parameterList);
            return 1;

        }



        public List<Billling> GetBillConfig(string pgmrNo, string poNo,string pSupplierCode)
        {
            string packageName = "PKG_BILLING.GetBillConfig";
            OracleParameter[] parameterList = new OracleParameter[]{
            new OracleParameter("Cur_Id_No",OracleDbType.RefCursor,DBNull.Value,ParameterDirection.Output),
            new OracleParameter("pgmrNo",OracleDbType.Varchar2,pgmrNo,ParameterDirection.Input),
            new OracleParameter("ppoNo",OracleDbType.Varchar2,poNo,ParameterDirection.Input),
            new OracleParameter("pSupplierID",OracleDbType.Varchar2,pSupplierCode,ParameterDirection.Input)

            };
            return GetBillConfig(packageName, parameterList);

        }

        private List<Billling> GetBillConfig(string packageName, OracleParameter[] parameterList)
        {
            List<Billling> Bill = new List<Billling>();
            OracleDataReader rdr;
            rdr = DALHelper.ExecuteProcedure(connstring, packageName, parameterList);
            while (rdr.Read())
            {
                Billling objBill = new Billling();
                if (rdr["poNo"].ToString() != "")
                {
                    objBill.PoNo = rdr["poNo"].ToString();
                }
                else
                {
                    objBill.PoNo = "";
                }
                if (rdr["vendorID"].ToString() != "")
                {
                    objBill.VendorId = rdr["vendorID"].ToString();
                    objBill.VendorName = rdr["NAME"].ToString();
                }
                if (rdr["MrNo"].ToString() != "")
                {
                    objBill.GmrNo = rdr["MrNo"].ToString();
                }
                else
                {
                    objBill.GmrNo = "";
                }

                objBill.intVatInclusive= Convert.ToInt16(rdr["vatInclusive"]);
                objBill.intTaxInclusive = Convert.ToInt16(rdr["TaxInclusive"]);

                Bill.Add(objBill);
            }
            rdr.Close();
            return Bill;

        }



        public List<Billling> GetBillInformation(string strCall, string fDate, string tDate )
        {

            string packageName = "PKG_BILLING.GetrptBillInformation";

            OracleParameter[] parameterList = new OracleParameter[]{
            new OracleParameter("ref",OracleDbType.RefCursor,DBNull.Value,ParameterDirection.Output),
            new OracleParameter("pcalll",OracleDbType.Varchar2,strCall,ParameterDirection.Input),
            new OracleParameter("pfdate",OracleDbType.Varchar2,fDate,ParameterDirection.Input),
            new OracleParameter("ptdata",OracleDbType.Varchar2,tDate,ParameterDirection.Input),
            

            };
            return GetBillInformation(packageName, parameterList);

        }

        private List<Billling> GetBillInformation(string packageName, OracleParameter[] parameterList)
        {
            List<Billling> Bill = new List<Billling>();
            OracleDataReader rdr;
            rdr = DALHelper.ExecuteProcedure(connstring, packageName, parameterList);
            while (rdr.Read())
            {
                Billling objBill = new Billling();
                if (rdr["STR_TYPE_ID"].ToString() != "")
                {
                    objBill.stroreType = rdr["STR_TYPE_ID"].ToString();
                }
                else
                {
                    objBill.stroreType = "";
                }
                if (rdr["gmrno"].ToString() != "")
                {
                    objBill.GmrNo = (string)rdr["gmrno"];
                }
                else
                {
                    objBill.GmrNo = "";
                }
                if (rdr["po_id"].ToString() != "")
                {
                    objBill.PoNo = (string)rdr["po_id"];
                }
                else
                {
                    objBill.PoNo = "";
                }

                if (rdr["supp_id"].ToString() != "")
                {
                    objBill.VendorId = (string)rdr["supp_id"];
                }
                else
                {
                    objBill.VendorId = "";
                }

                if (rdr["suppname"].ToString() != "")
                {
                    objBill.VendorName = (string)rdr["suppname"];
                }
                else
                {
                    objBill.VendorName = "";
                }
                if (rdr["gmarDate"].ToString() != "")
                {
                    objBill.GmrDate = (string)rdr["gmarDate"];
                }
                else
                {
                    objBill.GmrDate = "";
                }

                if (rdr["billdate"].ToString() != "")
                {
                    objBill.BillDate = (string)rdr["billdate"];
                }
                else
                {
                    objBill.BillDate = "";
                }

                if (rdr["netamnt"].ToString() != "")
                {
                    objBill.BillAmount = Convert.ToDouble(rdr["netamnt"]);
                }
                else
                {
                    objBill.BillAmount = 0;
                }

                if (rdr["BILLNO"].ToString() != "")
                {
                    objBill.BillNumber = rdr["BILLNO"].ToString();
                }
                else
                {
                    objBill.BillNumber = "";
                }
                

                //****************************

                //if (rdr["billrefno"].ToString() != "")
                //{
                //    objBill.BillUniqueKey = (string)rdr["billrefno"];
                //}
                //else
                //{
                //    objBill.BillUniqueKey = "";
                //}



              
                    objBill.intstatus =Convert.ToInt16(rdr["STATUS"]);
                //else if (Convert.ToInt16(rdr["STATUS"]) == 2)
                //{
                //    objBill.strReceivedStatus = "Return";
                //}
                //else
                //{
                //    objBill.strReceivedStatus = "Not Received";
                //}
                if (rdr["receiveddate"].ToString() != "")
                {
                    objBill.strReceiveddate = (string)rdr["receiveddate"];
                }
                else
                {
                    objBill.strReceiveddate = "";
                }
                if (rdr["returndate"].ToString() != "")
                {
                    objBill.strReturndate = (string)rdr["returndate"];
                }
                else
                {
                    objBill.strReturndate = "";
                }

                //if (rdr["returnbackdate"].ToString() != "")
                //{
                //    objBill.strReturnBackdate = (string)rdr["returnbackdate"];
                //}
                //else
                //{
                //    objBill.strReturnBackdate = "";
                //}
                if (rdr["FORWARDAC"].ToString() != "")
                {
                    objBill.FwtoAc = (string)rdr["FORWARDAC"];
                }
                else
                {
                    objBill.FwtoAc = "";
                }


                if (rdr["RETURNREMARKS"].ToString() != "")
                {
                    objBill.other_remarks = (string)rdr["RETURNREMARKS"];
                }
                else
                {
                    objBill.other_remarks = "";
                }

              //  other_remarks

                Bill.Add(objBill);
            }
            rdr.Close();
            return Bill;

        }



        public short InserSupplierType(ContractorType obgContype)
                                    
        {
            packageName = "PKG_BILLING.InsertSupplierType";
            OracleParameter[] parameterList = new OracleParameter[]
            {
                new OracleParameter("ptypeName",OracleDbType.Varchar2,60,obgContype.TypeNameEng,ParameterDirection.Input),
                new OracleParameter("ptypeNameBangla",OracleDbType.Varchar2 ,60,obgContype.TypeNameBangla,ParameterDirection.Input),
                new OracleParameter("pendtryby",OracleDbType.Varchar2 ,60,obgContype.EntryParameter.EntryBy ,ParameterDirection.Input),
                new OracleParameter("pcomId",OracleDbType.Varchar2 ,60,obgContype.EntryParameter.CompanyID,ParameterDirection.Input),
                new OracleParameter("pmacId",OracleDbType.Varchar2 ,60,obgContype.EntryParameter.MachineID,ParameterDirection.Input),
                new OracleParameter("pfrange",OracleDbType.Double ,obgContype.dblFrange,ParameterDirection.Input),
                new OracleParameter("trange",OracleDbType.Double ,obgContype.dblTrange,ParameterDirection.Input),
                new OracleParameter("percentage",OracleDbType.Double ,obgContype.dbTaxlPercenatge,ParameterDirection.Input),
                new OracleParameter("vat",OracleDbType.Double ,obgContype.dblVatPercenatge,ParameterDirection.Input),
                new OracleParameter("psupptype",OracleDbType.Int16 ,obgContype.intSuppType,ParameterDirection.Input),
            };

            short i = DALHelper.Insert(connstring, packageName, parameterList);
            return 1;

        }

        public short UpdateSupplierType(ContractorType obgContype)
        {
            packageName = "PKG_BILLING.UpdateSupplierType";
            OracleParameter[] parameterList = new OracleParameter[]
            {
                 new OracleParameter("pcode",OracleDbType.Varchar2,60,obgContype.ContractorTypeCode,ParameterDirection.Input),
                new OracleParameter("ptypeName",OracleDbType.Varchar2,60,obgContype.TypeNameEng,ParameterDirection.Input),
                new OracleParameter("ptypeNameBangla",OracleDbType.Varchar2 ,60,obgContype.TypeNameBangla,ParameterDirection.Input),
                new OracleParameter("pendtryby",OracleDbType.Varchar2 ,60,obgContype.EntryParameter.EntryBy ,ParameterDirection.Input),
                new OracleParameter("pcomId",OracleDbType.Varchar2 ,60,obgContype.EntryParameter.CompanyID,ParameterDirection.Input),
                new OracleParameter("pmacId",OracleDbType.Varchar2 ,60,obgContype.EntryParameter.MachineID,ParameterDirection.Input),
                new OracleParameter("pfrange",OracleDbType.Double ,obgContype.dblFrange,ParameterDirection.Input),
                new OracleParameter("trange",OracleDbType.Double ,obgContype.dblTrange,ParameterDirection.Input),
                new OracleParameter("percentage",OracleDbType.Double ,obgContype.dbTaxlPercenatge,ParameterDirection.Input),
                new OracleParameter("vat",OracleDbType.Double ,obgContype.dblVatPercenatge,ParameterDirection.Input),
                new OracleParameter("psupptype",OracleDbType.Int16 ,obgContype.intSuppType,ParameterDirection.Input),
            };

            short i = DALHelper.Insert(connstring, packageName, parameterList);
            return 1;

        }

        public List<ContractorType> DisplayContractorType(string call,string where,int module)
        {

            string packageName = "PKG_BILLING.GetContratcorTyprDetails";

            OracleParameter[] parameterList = new OracleParameter[]{
            new OracleParameter("Cur_Id_No",OracleDbType.RefCursor,DBNull.Value,ParameterDirection.Output),
            new OracleParameter("pcall",OracleDbType.Varchar2,60,call,ParameterDirection.Input),
            new OracleParameter("pwhere",OracleDbType.Varchar2,60,where,ParameterDirection.Input),
            new OracleParameter("ptype",OracleDbType.Int16,2,module,ParameterDirection.Input),
            };
            return DisplayContractorType(packageName, parameterList);

        }
        private List<ContractorType> DisplayContractorType(string packageName, OracleParameter[] parameterList)
        {
            List<ContractorType> Con = new List<ContractorType>();
            OracleDataReader rdr;
            rdr = DALHelper.ExecuteProcedure(connstring, packageName, parameterList);
            while (rdr.Read())
            {
                ContractorType objCon = new ContractorType();
                if (rdr["ctypecode"].ToString() != "")
                {
                    objCon.ContractorTypeCode = rdr["ctypecode"].ToString();
                }
                else
                {
                    objCon.ContractorTypeCode = "";
                }
                if (rdr["typename"].ToString() != "")
                {
                    objCon.TypeNameEng = rdr["typename"].ToString();
                }
                else
                {
                    objCon.TypeNameEng = "";
                }
                if (rdr["vendorid"].ToString() != "")
                {
                    objCon.SupplierCode = rdr["vendorid"].ToString();
                }
                else
                {
                    objCon.SupplierCode = "";
                }


                if (rdr["suppname"].ToString() != "")
                {
                    objCon.SupplierName = rdr["suppname"].ToString();
                }
                else
                {
                    objCon.SupplierName = "";
                }

                if (rdr["banglaname"].ToString() != "")
                {
                    objCon.TypeNameBangla = rdr["banglaname"].ToString();
                }
                else
                {
                    objCon.TypeNameBangla = "";
                }

                objCon.dblFrange = Convert.ToDouble( rdr["Frange"].ToString());
                objCon.dblTrange = Convert.ToDouble( rdr["trange"].ToString());
                objCon.dbTaxlPercenatge = Convert.ToDouble(rdr["taxPercent"].ToString());
                objCon.dblVatPercenatge = Convert.ToDouble(rdr["vat"].ToString());
                objCon.intSuppType = Convert.ToInt16(rdr["TYPESTATUS"].ToString());


                Con.Add(objCon);
            }
            rdr.Close();
            return Con;

        }

        public List<ContractorType> GetBiilingContractorType()
        {
            string packageName = "PKG_BILLING.GetsupplierType";
            OracleParameter[] parameterList = new OracleParameter[]{
            new OracleParameter("ref",OracleDbType.RefCursor,DBNull.Value,ParameterDirection.Output)
            };
            return GetBiilingContractorType(packageName, parameterList);

        }

        private List<ContractorType> GetBiilingContractorType(string packageName, OracleParameter[] parameterList)
        {
            List<ContractorType> Bill = new List<ContractorType>();
            OracleDataReader rdr;
            rdr = DALHelper.ExecuteProcedure(connstring, packageName, parameterList);
            while (rdr.Read())
            {
                ContractorType objBill = new ContractorType();
                if (rdr["ctypeCode"].ToString() != "")
                {
                    objBill.ContractorTypeCode = rdr["ctypeCode"].ToString();
                }
                else
                {
                    objBill.ContractorTypeCode = "";
                }
                if (rdr["typeName"].ToString() != "")
                {
                    objBill.TypeNameEng = (string)rdr["typeName"];
                }
                else
                {
                    objBill.TypeNameEng = "";
                }

                Bill.Add(objBill);
            }
            rdr.Close();
            return Bill;

        }



        public short InserContMapping(ContractorType obgContype)
        {
            packageName = "PKG_BILLING.InsertvatTaxMapping";
            OracleParameter[] parameterList = new OracleParameter[]
            {
                new OracleParameter("pctypecode",OracleDbType.Varchar2,60,obgContype.ContractorTypeCode,ParameterDirection.Input),
                new OracleParameter("psuppcode",OracleDbType.Varchar2 ,60,obgContype.SupplierCode,ParameterDirection.Input),
                new OracleParameter("pfrange",OracleDbType.Double ,obgContype.dblFrange,ParameterDirection.Input),
                new OracleParameter("trange",OracleDbType.Double ,obgContype.dblTrange,ParameterDirection.Input),
                new OracleParameter("ptaxper",OracleDbType.Double ,obgContype.dbTaxlPercenatge,ParameterDirection.Input),
                new OracleParameter("pvat",OracleDbType.Double ,obgContype.dblVatPercenatge,ParameterDirection.Input),
                new OracleParameter("pintmodule",OracleDbType.Int16 ,obgContype.Module,ParameterDirection.Input),
                new OracleParameter("pendtryby",OracleDbType.Varchar2 ,60,obgContype.EntryParameter.EntryBy ,ParameterDirection.Input),
                new OracleParameter("pcomId",OracleDbType.Varchar2 ,60,obgContype.EntryParameter.CompanyID,ParameterDirection.Input),
                new OracleParameter("pmacId",OracleDbType.Varchar2 ,60,obgContype.EntryParameter.MachineID,ParameterDirection.Input),
               
            };

            short i = DALHelper.Insert(connstring, packageName, parameterList);
            return 1;

        }


        public short UpdateSupplirBangla(string strCode, string strSuuplierBangla,string strSupplierType)
        {
            packageName = "PKG_BILLING.UpdateSupplierBangla";
            OracleParameter[] parameterList = new OracleParameter[]
            {
                new OracleParameter("psuppcode",OracleDbType.Varchar2,60,strCode,ParameterDirection.Input),
                new OracleParameter("psupplierBangla",OracleDbType.Varchar2 ,100,strSuuplierBangla,ParameterDirection.Input),
                new OracleParameter("psupplierType",OracleDbType.Varchar2 ,100,strSupplierType,ParameterDirection.Input),
            };

            short i = DALHelper.Insert(connstring, packageName, parameterList);
            return 1;

        }

        public string InsertBillApprovedMaster(Billling objBill)
                                    
        {
            packageName = "PKG_BILLING.InsBillTrackAppMasNew";
            OracleParameter[] parameterList = new OracleParameter[]
            {
                new OracleParameter("prefNo",OracleDbType.Varchar2,60, null,ParameterDirection.Output),
                new OracleParameter("pentryBy",OracleDbType.Varchar2 ,60,objBill.EntryParameter.EntryBy,ParameterDirection.Input),
                new OracleParameter("pupdateBy",OracleDbType.Varchar2 ,60,objBill.EntryParameter.EntryBy,ParameterDirection.Input),
                new OracleParameter("pCompID",OracleDbType.Varchar2 ,60,objBill.EntryParameter.CompanyID, ParameterDirection.Input),
                new OracleParameter("pMacId",OracleDbType.Varchar2 ,60,objBill.EntryParameter.MachineID,ParameterDirection.Input),
                new OracleParameter("p_other_remarks",OracleDbType.Varchar2 ,500,objBill.other_remarks,ParameterDirection.Input)

            };
            short i = DALHelper.Insert(connstring, packageName, parameterList);
            OracleParameter prm = parameterList[0];
            if ((OracleString)prm.Value != "")
                return prm.Value.ToString();
            else return "0";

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
            packageName = "PKG_BILLING.InsertBillTrackingApproved";
            OracleParameter[] parameterList = new OracleParameter[]
            {
                new OracleParameter("prefno",OracleDbType.Varchar2,60,strRefNo,ParameterDirection.Input),
                new OracleParameter("pgmrNo",OracleDbType.Varchar2,60,strgmrNo,ParameterDirection.Input),
                new OracleParameter("ppoNo",OracleDbType.Varchar2 ,60,strPoNo,ParameterDirection.Input),
                new OracleParameter("pSupplierID",OracleDbType.Varchar2 ,60,strSupplierID ,ParameterDirection.Input),
                new OracleParameter("pgmrDate",OracleDbType.Varchar2 ,60,strDate,ParameterDirection.Input),
                new OracleParameter("pBillNo",OracleDbType.Varchar2 ,60,strBillNo,ParameterDirection.Input),
                new OracleParameter("pInvoiceDate",OracleDbType.Varchar2 ,60,strBillDate,ParameterDirection.Input),
                new OracleParameter("pBillAmount",OracleDbType.Double,dblBillAmount,ParameterDirection.Input),
                new OracleParameter("pRemarks",OracleDbType.Varchar2 ,500,strRemarks,ParameterDirection.Input),
                new OracleParameter("pHisberKath",OracleDbType.Varchar2 ,500,strHisberKath,ParameterDirection.Input),
                new OracleParameter("pentryBy",OracleDbType.Varchar2 ,60,objBill.EntryParameter.EntryBy,ParameterDirection.Input),
                new OracleParameter("pCompID",OracleDbType.Varchar2 ,60,objBill.EntryParameter.CompanyID, ParameterDirection.Input),
                new OracleParameter("pMacId",OracleDbType.Varchar2 ,60,objBill.EntryParameter.MachineID,ParameterDirection.Input),
                new OracleParameter("ptaxper",OracleDbType.Double ,dblTaxPer,ParameterDirection.Input),
                new OracleParameter("ptaxAmount",OracleDbType.Double ,dblTaxAmount,ParameterDirection.Input),
                new OracleParameter("pvatper",OracleDbType.Double ,dblVatPer,ParameterDirection.Input),
                new OracleParameter("pvatAmount",OracleDbType.Double ,dblVatAmount,ParameterDirection.Input),
                new OracleParameter("pNetAmount",OracleDbType.Double ,dblNetAmount,ParameterDirection.Input),


            };

            short i = DALHelper.Insert(connstring, packageName, parameterList);
            return 1;

        }




        public List<Billling> GetSupplierDueList(string call,string fdate,string tdate)
        {
            string packageName = "PKG_BILLING.GetRptSupplierDueList";
            OracleParameter[] parameterList = new OracleParameter[]{
            new OracleParameter("ref",OracleDbType.RefCursor,DBNull.Value,ParameterDirection.Output),
            new OracleParameter("pcall",OracleDbType.Varchar2,call,ParameterDirection.Input),
            new OracleParameter("pfate",OracleDbType.Varchar2,fdate,ParameterDirection.Input),
            new OracleParameter("tdate",OracleDbType.Varchar2,tdate,ParameterDirection.Input),
            };
            return GetSupplierDueList(packageName, parameterList);

        }

        private List<Billling> GetSupplierDueList(string packageName, OracleParameter[] parameterList)
        {
            List<Billling> Bill = new List<Billling>();
            OracleDataReader rdr;
            rdr = DALHelper.ExecuteProcedure(connstring, packageName, parameterList);
            while (rdr.Read())
            {
                Billling objBill = new Billling();

                if (rdr["PAYMENTNO"].ToString() != "")
                {
                    objBill.BillUniqueKey = rdr["PAYMENTNO"].ToString();
                }
                else
                {
                    objBill.BillUniqueKey = "";
                }
                if (rdr["suppid"].ToString() != "")
                {
                    objBill.VendorId = rdr["suppid"].ToString();
                }
                else
                {
                    objBill.VendorId = "";
                }
                if (rdr["suppname"].ToString() != "")
                {
                    objBill.VendorName = (string)rdr["suppname"];
                }
                else
                {
                    objBill.VendorName = "";
                }
                if (rdr["hisaberkhath"].ToString() != "")
                {
                    objBill.hisaberkath = (string)rdr["hisaberkhath"];
                }
                else
                {
                    objBill.hisaberkath = "";
                }
                if (rdr["INVOICEDATE"].ToString() != "")
                {
                    objBill.InvoiceDate = (string)rdr["INVOICEDATE"];
                }
                else
                {
                    objBill.InvoiceDate = "";
                }
                if (rdr["remarks"].ToString() != "")
                {
                    objBill.strCommnets = (string)rdr["remarks"];
                }
                else
                {
                    objBill.strCommnets = "";
                }

                if (rdr["paymentno"].ToString() != "")
                {
                    objBill.paymentno = (string)rdr["paymentno"];
                }
                else
                {
                    objBill.paymentno = "";
                }

                if (rdr["name_beng"].ToString() != "")
                {
                    objBill.bname = (string)rdr["name_beng"];
                }
                else
                {
                    objBill.bname = "";
                }

                if (rdr["supptype"].ToString() != "")
                {
                    objBill.suppType = (string)rdr["supptype"];
                }
                else
                {
                    objBill.suppType = "";
                }

                if (rdr["billuniqueno"].ToString() != "")
                {
                    objBill.BillUniqueKey = (string)rdr["billuniqueno"];
                }
                else
                {
                    objBill.BillUniqueKey = "";
                }
                if (rdr["billno"].ToString() != "")
                {
                    objBill.BillNumber = (string)rdr["billno"];
                }
                else
                {
                    objBill.BillNumber = "";
                }
                if (rdr["pono"].ToString() != "")
                {
                    objBill.PoNo = (string)rdr["pono"];
                }
                else
                {
                    objBill.PoNo = "";
                }
                if (rdr["grnno"].ToString() != "")
                {
                    objBill.GmrNo = (string)rdr["grnno"];
                }
                else
                {
                    objBill.GmrNo = "";
                }
                if (rdr["billreceiveddate"].ToString() != "")
                {
                    objBill.strReceiveddate  = (string)rdr["billreceiveddate"];
                }
                else
                {
                    objBill.strReceiveddate = "";
                }
                if (rdr["billdate"].ToString() != "")
                {
                    objBill.BillDate = (string)rdr["billdate"];
                }
                else
                {
                    objBill.BillDate = "";
                }
                if (rdr["certifyamount"].ToString() != "")
                {
                    objBill.dblCertifyAmnt  = Convert.ToDouble (rdr["certifyamount"]);
                }
                else
                {
                    objBill.dblCertifyAmnt = 0;
                }

                if (rdr["str_type_id"].ToString() != "")
                {
                    objBill.stroreType = rdr["str_type_id"].ToString();
                }
                else
                {
                    objBill.stroreType = "";
                }



                objBill.BillAmount = Convert.ToDouble(rdr["netamount"]);



                Bill.Add(objBill);
            }
            rdr.Close();
            return Bill;

        }


        public short UpdateSupplierStatus(string strBillNo,string strgmrNo,string strPoNo,Int32 intstatus)
        {
            if (intstatus != 0)
            {
                packageName = "PKG_BILLING.UpdatePayment";
                OracleParameter[] parameterList = new OracleParameter[]
            {
                new OracleParameter("pbillrefNo",OracleDbType.Varchar2 ,60,strBillNo,ParameterDirection.Input),
                new OracleParameter("pgmrno",OracleDbType.Varchar2 ,60,strgmrNo,ParameterDirection.Input),
                new OracleParameter("ppono",OracleDbType.Varchar2 ,60,strPoNo,ParameterDirection.Input),
                new OracleParameter("intstatus",OracleDbType.Int32,intstatus,ParameterDirection.Input),

            };
                short i = DALHelper.Insert(connstring, packageName, parameterList);
                return 1;
            }
            else
            {
                packageName = "PKG_BILLING.UpdateFlag";
                OracleParameter[] parameterList = new OracleParameter[]
            {
                new OracleParameter("pbillrefNo",OracleDbType.Varchar2 ,60,strBillNo,ParameterDirection.Input),
                new OracleParameter("pgmrno",OracleDbType.Varchar2 ,60,strgmrNo,ParameterDirection.Input),
                new OracleParameter("ppono",OracleDbType.Varchar2 ,60,strPoNo,ParameterDirection.Input),
                new OracleParameter("intstatus",OracleDbType.Int32,intstatus,ParameterDirection.Input),

            };
                short i = DALHelper.Insert(connstring, packageName, parameterList);
                return 1;
            }
           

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
            packageName = "PKG_BILLING.InsertBillReceipt";
            OracleParameter[] parameterList = new OracleParameter[]
            {
                new OracleParameter("pbillNo",OracleDbType.Varchar2,60,strBillNo,ParameterDirection.Input),
                new OracleParameter("pbillReceDate",OracleDbType.Varchar2,60,stReceivaeddate,ParameterDirection.Input),
                new OracleParameter("psuppid",OracleDbType.Varchar2,60,suppid,ParameterDirection.Input),
                new OracleParameter("pbillDate",OracleDbType.Varchar2 ,60,strBillDate,ParameterDirection.Input),
                new OracleParameter("ppurchaseeOrder",OracleDbType.Varchar2 ,60,strPo ,ParameterDirection.Input),
                new OracleParameter("pgrnumber",OracleDbType.Varchar2 ,60,strGrn,ParameterDirection.Input),
                new OracleParameter("pgrnAmount",OracleDbType.Double ,dblgrnAmount,ParameterDirection.Input),
                new OracleParameter("pcertifyAmount",OracleDbType.Double ,dblCertifyAmount,ParameterDirection.Input),
                new OracleParameter("premarks",OracleDbType.Varchar2,200,strRemarks,ParameterDirection.Input),
                new OracleParameter("pentryby",OracleDbType.Varchar2,objBill.EntryParameter.EntryBy ,ParameterDirection.Input),
                new OracleParameter("pcompid",OracleDbType.Varchar2 ,objBill.EntryParameter.CompanyID,ParameterDirection.Input),
                new OracleParameter("pmacid",OracleDbType.Varchar2 ,objBill.EntryParameter.MachineID,ParameterDirection.Input),
                new OracleParameter("pinttype",OracleDbType.Varchar2 ,objBill.intstatus,ParameterDirection.Input),

            };

            short i = DALHelper.Insert(connstring, packageName, parameterList);
            return 1;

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
            packageName = "PKG_BILLING.InsertpoReceopt";
            OracleParameter[] parameterList = new OracleParameter[]
            {
               new OracleParameter("pintout",OracleDbType.Int16,2 ,ParameterDirection.Output),
               new OracleParameter("pPoNo",OracleDbType.Varchar2,60,strPONo,ParameterDirection.Input),
               new OracleParameter("psupplietrCode",OracleDbType.Varchar2,60,strSuppliercode,ParameterDirection.Input),
               new OracleParameter("ppoReceDate",OracleDbType.Varchar2,60,stReceiveddate,ParameterDirection.Input),
               new OracleParameter("pbillamnt",OracleDbType.Double,dblBillAmount,ParameterDirection.Input),
               new OracleParameter("premarks",OracleDbType.Varchar2,200,strRemarks,ParameterDirection.Input),
               new OracleParameter("pintType",OracleDbType.Int16,2,intType,ParameterDirection.Input),
               new OracleParameter("pentryby",OracleDbType.Varchar2,objBill.EntryParameter.EntryBy ,ParameterDirection.Input),
               new OracleParameter("pcompid",OracleDbType.Varchar2 ,objBill.EntryParameter.CompanyID,ParameterDirection.Input),
               new OracleParameter("pmacid",OracleDbType.Varchar2 ,objBill.EntryParameter.MachineID,ParameterDirection.Input),
            };

            short i = DALHelper.Insert(connstring, packageName, parameterList);
            return 1;

            

        }


        public List<Billling> GetPoDetailsforBill(string call, string fdate, string tdate)
        {
            string packageName = "PKG_BILLING.GetRptSupplierDueList";
            OracleParameter[] parameterList = new OracleParameter[]{
            new OracleParameter("ref",OracleDbType.RefCursor,DBNull.Value,ParameterDirection.Output),
            new OracleParameter("pcall",OracleDbType.Varchar2,call,ParameterDirection.Input),
            new OracleParameter("pfate",OracleDbType.Varchar2,fdate,ParameterDirection.Input),
            new OracleParameter("tdate",OracleDbType.Varchar2,tdate,ParameterDirection.Input),
            };
            return GetPoDetailsforBill(packageName, parameterList);

        }

        private List<Billling> GetPoDetailsforBill(string packageName, OracleParameter[] parameterList)
        {
            List<Billling> Bill = new List<Billling>();
            OracleDataReader rdr;
            rdr = DALHelper.ExecuteProcedure(connstring, packageName, parameterList);
            while (rdr.Read())
            {
                Billling objBill = new Billling();

                if (rdr["PAYMENTNO"].ToString() != "")
                {
                    objBill.BillUniqueKey = rdr["PAYMENTNO"].ToString();
                }
                else
                {
                    objBill.BillUniqueKey = "";
                }
                if (rdr["suppid"].ToString() != "")
                {
                    objBill.VendorId = rdr["suppid"].ToString();
                }
                else
                {
                    objBill.VendorId = "";
                }
                if (rdr["suppname"].ToString() != "")
                {
                    objBill.VendorName = (string)rdr["suppname"];
                }
                else
                {
                    objBill.VendorName = "";
                }
                if (rdr["hisaberkhath"].ToString() != "")
                {
                    objBill.hisaberkath = (string)rdr["hisaberkhath"];
                }
                else
                {
                    objBill.hisaberkath = "";
                }
                if (rdr["INVOICEDATE"].ToString() != "")
                {
                    objBill.InvoiceDate = (string)rdr["INVOICEDATE"];
                }
                else
                {
                    objBill.InvoiceDate = "";
                }
                if (rdr["remarks"].ToString() != "")
                {
                    objBill.strCommnets = (string)rdr["remarks"];
                }
                else
                {
                    objBill.strCommnets = "";
                }

                if (rdr["paymentno"].ToString() != "")
                {
                    objBill.paymentno = (string)rdr["paymentno"];
                }
                else
                {
                    objBill.paymentno = "";
                }

                if (rdr["name_beng"].ToString() != "")
                {
                    objBill.bname = (string)rdr["name_beng"];
                }
                else
                {
                    objBill.bname = "";
                }

                if (rdr["supptype"].ToString() != "")
                {
                    objBill.suppType = (string)rdr["supptype"];
                }
                else
                {
                    objBill.suppType = "";
                }

                if (rdr["billuniqueno"].ToString() != "")
                {
                    objBill.BillUniqueKey = (string)rdr["billuniqueno"];
                }
                else
                {
                    objBill.BillUniqueKey = "";
                }
                if (rdr["billno"].ToString() != "")
                {
                    objBill.BillNumber = (string)rdr["billno"];
                }
                else
                {
                    objBill.BillNumber = "";
                }
                if (rdr["pono"].ToString() != "")
                {
                    objBill.PoNo = (string)rdr["pono"];
                }
                else
                {
                    objBill.PoNo = "";
                }
                if (rdr["grnno"].ToString() != "")
                {
                    objBill.GmrNo = (string)rdr["grnno"];
                }
                else
                {
                    objBill.GmrNo = "";
                }
                if (rdr["billreceiveddate"].ToString() != "")
                {
                    objBill.strReceiveddate = (string)rdr["billreceiveddate"];
                }
                else
                {
                    objBill.strReceiveddate = "";
                }
                if (rdr["billdate"].ToString() != "")
                {
                    objBill.BillDate = (string)rdr["billdate"];
                }
                else
                {
                    objBill.BillDate = "";
                }
                if (rdr["certifyamount"].ToString() != "")
                {
                    objBill.dblCertifyAmnt = Convert.ToDouble(rdr["certifyamount"]);
                }
                else
                {
                    objBill.dblCertifyAmnt = 0;
                }

                if (rdr["str_type_id"].ToString() != "")
                {
                    objBill.stroreType = rdr["str_type_id"].ToString();
                }
                else
                {
                    objBill.stroreType = "";
                }



                objBill.BillAmount = Convert.ToDouble(rdr["netamount"]);



                Bill.Add(objBill);
            }
            rdr.Close();
            return Bill;

        }



        public List<Billling> GetbangnaNameafterPpayment(string call,string where)
        {
            string packageName = "PKG_BILLING.GetbangnaNameafterPpayment";
            OracleParameter[] parameterList = new OracleParameter[]{
            new OracleParameter("ref",OracleDbType.RefCursor,DBNull.Value,ParameterDirection.Output),
             new OracleParameter("pcall",OracleDbType.Varchar2,call,ParameterDirection.Input),
              new OracleParameter("pwhere",OracleDbType.Varchar2,where,ParameterDirection.Input),

            };
            return GetbangnaNameafterPpayment(packageName, parameterList);

        }

        private List<Billling> GetbangnaNameafterPpayment(string packageName, OracleParameter[] parameterList)
        {
            List<Billling> Bill = new List<Billling>();
            OracleDataReader rdr;
            rdr = DALHelper.ExecuteProcedure(connstring, packageName, parameterList);
            while (rdr.Read())
            {
                Billling objBill = new Billling();
                if (rdr["NAME"].ToString() != "")
                {
                    objBill.VendorName = rdr["NAME"].ToString();
                }
                else
                {
                    objBill.VendorName = "";
                }
                if (rdr["NAME_BENG"].ToString() != "")
                {
                    objBill.bname = (string)rdr["NAME_BENG"];
                }
                else
                {
                    objBill.bname = "";
                }

                Bill.Add(objBill);
            }
            rdr.Close();
            return Bill;

        }


        public short UpdateBanglaAfterPayment(string strRemarks,
                                   string strWhere
                                   
                                  )
        {
            packageName = "PKG_BILLING.UpdateBanglaNameAfterPayment";
            OracleParameter[] parameterList = new OracleParameter[]
            {
               new OracleParameter("premarks",OracleDbType.Varchar2,200,strRemarks,ParameterDirection.Input),
               new OracleParameter("pwhere",OracleDbType.Varchar2,100,strWhere,ParameterDirection.Input),
            };

            short i = DALHelper.Update(connstring, packageName, parameterList);
            return 1;

        }


        public List<Billling> GetPaymentVoucherfromUniq(string where)
        {
            string packageName = "PKG_BILLING.Getvoucherfrompayment";
            OracleParameter[] parameterList = new OracleParameter[]{
            new OracleParameter("ref",OracleDbType.RefCursor,DBNull.Value,ParameterDirection.Output),
            new OracleParameter("pwhere",OracleDbType.Varchar2,where,ParameterDirection.Input),

            };
            return GetPaymentVoucherfromUniq(packageName, parameterList);

        }

        private List<Billling> GetPaymentVoucherfromUniq(string packageName, OracleParameter[] parameterList)
        {
            List<Billling> Bill = new List<Billling>();
            OracleDataReader rdr;
            rdr = DALHelper.ExecuteProcedure(connstring, packageName, parameterList);
            while (rdr.Read())
            {
                Billling objBill = new Billling();
                if (rdr["mrr_id"].ToString() != "")
                {
                    objBill.GmrNo = rdr["mrr_id"].ToString();
                }
                else
                {
                    objBill.GmrNo = "";
                }
                if (rdr["po_id"].ToString() != "")
                {
                    objBill.PoNo = (string)rdr["po_id"];
                }
                else
                {
                    objBill.PoNo = "";
                }

                Bill.Add(objBill);
            }
            rdr.Close();
            return Bill;

        }


        public List<Billling> GetDebitvoucherNo(string call, string where)
        {
            string packageName = "PKG_BILLING.mloadDebitvoucherNo";
            OracleParameter[] parameterList = new OracleParameter[]{
            new OracleParameter("ref",OracleDbType.RefCursor,DBNull.Value,ParameterDirection.Output),
            new OracleParameter("pcall",OracleDbType.Varchar2,call,ParameterDirection.Input),
            new OracleParameter("pwhere",OracleDbType.Varchar2,where,ParameterDirection.Input),

            };
            return GetDebitvoucherNo(packageName, parameterList);

        }

        private List<Billling> GetDebitvoucherNo(string packageName, OracleParameter[] parameterList)
        {
            List<Billling> Bill = new List<Billling>();
            OracleDataReader rdr;
            rdr = DALHelper.ExecuteProcedure(connstring, packageName, parameterList);
            while (rdr.Read())
            {
                Billling objBill = new Billling();
                if (rdr["paymentno"].ToString() != "")
                {
                    objBill.paymentno = rdr["paymentno"].ToString();
                }
                else
                {
                    objBill.paymentno = "";
                }
               

                Bill.Add(objBill);
            }
            rdr.Close();
            return Bill;

        }


        public List<Billling> GetBiiListForGrn(string strStoreType, string fDate, string tDate, string strCall)
        {

            string packageName = "PKG_BILLING.GetAllGrDetails";

            OracleParameter[] parameterList = new OracleParameter[]{
            new OracleParameter("ref",OracleDbType.RefCursor,DBNull.Value,ParameterDirection.Output),
            new OracleParameter("pcall",OracleDbType.Varchar2,strCall,ParameterDirection.Input),
            new OracleParameter("pstoretype",OracleDbType.Varchar2,strStoreType,ParameterDirection.Input ),
            new OracleParameter("pfdate",OracleDbType.Varchar2,fDate,ParameterDirection.Input),
            new OracleParameter("ptdata",OracleDbType.Varchar2,tDate,ParameterDirection.Input),
            

            };
            return GetBiiListForGrn(packageName, parameterList);

        }

        private List<Billling> GetBiiListForGrn(string packageName, OracleParameter[] parameterList)
        {
            List<Billling> Bill = new List<Billling>();
            OracleDataReader rdr;
            rdr = DALHelper.ExecuteProcedure(connstring, packageName, parameterList);
            while (rdr.Read())
            {
                Billling objBill = new Billling();
                if (rdr["STR_TYPE_ID"].ToString() != "")
                {
                    objBill.stroreType = rdr["STR_TYPE_ID"].ToString();
                }
                else
                {
                    objBill.stroreType = "";
                }
                if (rdr["mrr_id"].ToString() != "")
                {
                    objBill.GmrNo = (string)rdr["mrr_id"];
                }
                else
                {
                    objBill.GmrNo = "";
                }
                if (rdr["po_id"].ToString() != "")
                {
                    objBill.PoNo = (string)rdr["po_id"];
                }
                else
                {
                    objBill.PoNo = "";
                }

                if (rdr["supp_id"].ToString() != "")
                {
                    objBill.VendorId = (string)rdr["supp_id"];
                }
                else
                {
                    objBill.VendorId = "";
                }

                if (rdr["suppname"].ToString() != "")
                {
                    objBill.VendorName = (string)rdr["suppname"];
                }
                else
                {
                    objBill.VendorName = "";
                }
                if (rdr["NAME_BENG"].ToString() != "")
                {
                    objBill.bname = (string)rdr["NAME_BENG"];
                }
                else
                {
                    objBill.bname = "";
                }

                if (rdr["dt"].ToString() != "")
                {
                    objBill.PoDate = (string)rdr["dt"];
                }
                else
                {
                    objBill.PoDate = "";
                }
                if (rdr["invoicedate"].ToString() != "")
                {
                    objBill.InvoiceDate = (string)rdr["invoicedate"];
                }
                else
                {
                    objBill.InvoiceDate = "";
                }
                if (rdr["billrefno"].ToString() != "")
                {
                    objBill.BillUniqueKey = (string)rdr["billrefno"];
                }
                else
                {
                    objBill.BillUniqueKey = "";
                }



                objBill.dblCertifyAmnt = Convert.ToDouble(rdr["CERTIFYAMNT"]);
                objBill.BillAmount = Convert.ToDouble(rdr["billamnt"]);
                objBill.dblNetAmount = Convert.ToDouble(rdr["netamnt"]);
                objBill.intstatus = Convert.ToInt16(rdr["BILL_TRACK"]);

                objBill.intVatInclusive = Convert.ToInt16(rdr["vatinclusive"]);
                objBill.intTaxInclusive = Convert.ToInt16(rdr["taxinclusive"]);

                if (Convert.ToInt16(rdr["STATUS"]) == 1)
                {
                    objBill.strReceivedStatus = "Received";
                }
                else if (Convert.ToInt16(rdr["STATUS"]) == 2)
                {
                    objBill.strReceivedStatus = "Return";
                }
                else
                {
                    objBill.strReceivedStatus = "Not Received";
                }

                objBill.intPaymentStatus = Convert.ToInt16(rdr["paymentmode"]);


                if (rdr["receiveddate"].ToString() != "")
                {
                    objBill.strReceiveddate = (string)rdr["receiveddate"];
                }
                else
                {
                    objBill.strReceiveddate = "";
                }
                if (rdr["returndate"].ToString() != "")
                {
                    objBill.strReturndate = (string)rdr["returndate"];
                }
                else
                {
                    objBill.strReturndate = "";
                }

                if (rdr["returnbackdate"].ToString() != "")
                {
                    objBill.strReturnBackdate = (string)rdr["returnbackdate"];
                }
                else
                {
                    objBill.strReturnBackdate = "";
                }

                objBill.dblTaxPer = Convert.ToDouble(rdr["taxper"]);
                objBill.dblTaxAmount = Convert.ToDouble(rdr["taxamount"]);
                objBill.dblVatPer = Convert.ToDouble(rdr["vatper"]);
                objBill.dblVatAmount = Convert.ToDouble(rdr["vatamount"]);
                // objBill.dblNetAmount = Convert.ToDouble(rdr["netamount"]);
                if (rdr["billno"].ToString() != "")
                {
                    objBill.BillNumber = (string)rdr["billno"];
                }
                else
                {
                    objBill.BillNumber = "";
                }

                if (rdr["billdate"].ToString() != "")
                {
                    objBill.BillDate = (string)rdr["billdate"];
                }
                else
                {
                    objBill.BillDate = "";
                }
                Bill.Add(objBill);
            }
            rdr.Close();
            return Bill;

        }


    }
}
