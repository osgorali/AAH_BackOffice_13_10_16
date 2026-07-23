using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AH.Shared.MODEL;
using Oracle.DataAccess.Client;
using Oracle.DataAccess.Types;
using AH.OracleManager;
using AH.DUtility;
using AH.ACCMS.MODEL;
//using AH.HR.MODEL;

namespace AH.ACCMS.DAL
{
    public class CheqSetupDAL
    {
        //private string connstring = Utility.GetConnectionString(Utility.Module.IPDMIS);
       // private string connstring = Utility.GetConnectionString(Utility.Module.ACCMS);
        private string connstring = Utility.GetConnectionString(Utility.Module.ACCMS);
        string packageName = string.Empty;

        public List<Bank> GetBankDropDown()
        {
            string packageName = "AGH_ACCMS.PKG_ACCOUNT_CHEQUE.GetBank";
            OracleParameter[] parameterList = new OracleParameter[]{
                new OracleParameter("cur",OracleDbType.RefCursor,DBNull.Value,ParameterDirection.Output),
            };
            return GetBankDropDown(packageName, parameterList);
        }
        private List<Bank> GetBankDropDown(string packageName, OracleParameter[] parameterList)
        {
            List<Bank> grp = new List<Bank>();
            OracleDataReader rdr;
            rdr = DALHelper.ExecuteProcedure(connstring, packageName, parameterList);
            while (rdr.Read())
            {
                Bank objBR = new Bank();
                objBR.BANK_ID = Convert.ToInt32( rdr["BANK_ID"].ToString());
                objBR.BANK_NAME = rdr["BANK_NAME"].ToString();
                grp.Add(objBR);
            }
            rdr.Close();
            return grp;
        }
        public List<Bank> GetBank()
        {
            List<Bank> objbk = new List<Bank>();
            string packageName = "AGH_ACCMS.PKG_ACCOUNT_CHEQUE.GetBank";
            OracleParameter[] parameterList = new OracleParameter[]{
                new OracleParameter("Cur_Id_No",OracleDbType.RefCursor,DBNull.Value,ParameterDirection.Output)
            };
            OracleDataReader rdr;
            rdr = DALHelper.ExecuteProcedure(connstring, packageName, parameterList);

            while (rdr.Read())
            {
                Bank bk = new Bank();

                bk.BANK_ID = Convert.ToInt16(rdr["BANK_ID"].ToString());
                bk.BANK_NAME = rdr["BANK_NAME"].ToString();
                bk.ACC_NO = rdr["ACC_NO"].ToString();
                bk.BRANCH = rdr["BRANCH"].ToString();
                bk.ROUTING_NO = rdr["ROUTING_NO"].ToString();

                objbk.Add(bk);
            }
            rdr.Close();
            return objbk;
        }

        public short GenerateChequeSetup(Bank bk, string fromCheq, string toCheq,string PreFix, string EntryBy, string CompanyID, string LocationID, string MachineID)
        {


            //var p = "AGH_ACCMS.PKG_ACCOUNT_CHEQUE.SaveUpdateChkRegister";


            //OracleParameter[] lp = new OracleParameter[]
            //{
            //new OracleParameter("a",OracleDbType.Varchar2,10,"a",ParameterDirection.Input),
            //};

            // short j = DALHelper.Insert(connstring, p, lp);

            //return j;


            packageName = "AGH_ACCMS.PKG_ACCOUNT_CHEQUE.SaveUpdateChkRegister";

           string bankID = bk.BANK_ID.ToString();

            OracleParameter[] parameterList = new OracleParameter[]
            {
               
                    new OracleParameter("P_Bank_ID",OracleDbType.Varchar2,10,bankID,ParameterDirection.Input),
                    new OracleParameter("P_From_CheqNo",OracleDbType.Varchar2 ,25, fromCheq,ParameterDirection.Input),
                    new OracleParameter("P_To_Cheq_No",OracleDbType.Varchar2,25,toCheq,ParameterDirection.Input),  
                    new OracleParameter("P_PreFix",OracleDbType.Varchar2,25,PreFix,ParameterDirection.Input),     
                    new OracleParameter("PEntryby",OracleDbType.Varchar2,60,EntryBy,ParameterDirection.Input),
                    new OracleParameter("PcomID",OracleDbType.Varchar2,10,CompanyID,ParameterDirection.Input),
                    new OracleParameter("PlocID",OracleDbType.Varchar2,10,LocationID,ParameterDirection.Input),
                    new OracleParameter("PmacID",OracleDbType.Varchar2,30,MachineID,ParameterDirection.Input),
            };

            short i = DALHelper.Insert(connstring, packageName, parameterList);
            //OracleParameter prm = parameterList[0];
            //if ((OracleDecimal)prm.Value == -1)
            return 1;
            //return 1;
            //else return 0;
        }

        public List<ChequePrint> GetChequeInformation(string strControl)
        {
            string packageName = "AGH_ACCMS.PKG_ACCOUNT_CHEQUE.GetCheqInformationGrid";
            OracleParameter[] parameterList = new OracleParameter[]
                {
                    new OracleParameter("cur_01",OracleDbType.RefCursor,DBNull.Value,ParameterDirection.Output),
                    new OracleParameter("Pcontrol",OracleDbType.Varchar2,100,strControl,ParameterDirection.Input),
                };
            return GetChequeInformation(packageName, parameterList);
        }
        private List<ChequePrint> GetChequeInformation(string packageName, OracleParameter[] parameterList)
        {
            List<ChequePrint> objCq = new List<ChequePrint>();
            OracleDataReader rdr;
            rdr = DALHelper.ExecuteProcedure(connstring, packageName, parameterList);
            while (rdr.Read())
            {
                ChequePrint oCq = new ChequePrint();
                oCq.Bank_Name = rdr["BANK_NAME"].ToString();
                oCq.ACC_NO = rdr["ACC_NO"].ToString();
                oCq.Cheque_No = rdr["CHQ_NO"].ToString();
            

                objCq.Add(oCq);
            }
            rdr.Close();
            return objCq;
        }

        public short SaveChequeAllotment(string LCode, string Lname, string ChqNo, string Amount, string Chqdate, string ValidDate, string Payment_Type, string Remarks, string EntryBy, string CompanyID, string LocationID, string MachineID)
        {




            packageName = "AGH_ACCMS.PKG_ACCOUNT_CHEQUE.SaveChequeAllotment";

         

            OracleParameter[] parameterList = new OracleParameter[]
            {
               
                    new OracleParameter("P_LCode",OracleDbType.Varchar2,25,LCode,ParameterDirection.Input),
                    new OracleParameter("P_Lname",OracleDbType.Varchar2 ,1000, Lname,ParameterDirection.Input),
                    new OracleParameter("P_ChqNo",OracleDbType.Varchar2,25,ChqNo,ParameterDirection.Input),                   
                    new OracleParameter("P_Amount",OracleDbType.Varchar2,25,Amount,ParameterDirection.Input),
                    new OracleParameter("P_Chqdate",OracleDbType.Varchar2 ,25, Chqdate,ParameterDirection.Input),
                    new OracleParameter("P_ValidDate",OracleDbType.Varchar2,25,ValidDate,ParameterDirection.Input),                      
                    new OracleParameter("P_Remarks",OracleDbType.Varchar2,250,Remarks,ParameterDirection.Input),   
                    new OracleParameter("P_Payment_Type",OracleDbType.Varchar2,250,Payment_Type,ParameterDirection.Input),
                    new OracleParameter("PEntryby",OracleDbType.Varchar2,60,EntryBy,ParameterDirection.Input),
                    new OracleParameter("PcomID",OracleDbType.Varchar2,10,CompanyID,ParameterDirection.Input),
                    new OracleParameter("PlocID",OracleDbType.Varchar2,10,LocationID,ParameterDirection.Input),
                    new OracleParameter("PmacID",OracleDbType.Varchar2,30,MachineID,ParameterDirection.Input),
            };

            short i = DALHelper.Insert(connstring, packageName, parameterList);
            //OracleParameter prm = parameterList[0];
            //if ((OracleDecimal)prm.Value == -1)
            return 1;
            //return 1;
            //else return 0; messege box koi
        }

        public List<LedgerRO> GetLedgerInformationGridByGroupCode(string strControl)
        {
            string packageName = "AGH_ACCMS.PKG_ACCOUNT_CHEQUE.GetLedgerInformationGridByGroupCode";
            OracleParameter[] parameterList = new OracleParameter[]
                {
                    new OracleParameter("cur_01",OracleDbType.RefCursor,DBNull.Value,ParameterDirection.Output),
                    new OracleParameter("Pcontrol",OracleDbType.Varchar2,100,strControl,ParameterDirection.Input),
                };
            return GetLedgerInformationGridByGroupCode(packageName, parameterList);
        }
        private List<LedgerRO> GetLedgerInformationGridByGroupCode(string packageName, OracleParameter[] parameterList)
        {
            List<LedgerRO> objLedger = new List<LedgerRO>();
            OracleDataReader rdr;
            rdr = DALHelper.ExecuteProcedure(connstring, packageName, parameterList);
            while (rdr.Read())
            {
                LedgerRO oLedger = new LedgerRO();
                oLedger.strLedgerName = rdr["PartyName"].ToString();
                oLedger.strLedgerCode = rdr["l_code"].ToString();
                if (rdr["codeallocation"].ToString() != "")
                {
                    oLedger.codeAllocation = rdr["codeallocation"].ToString();
                }
                else
                {
                    oLedger.codeAllocation = "";
                }

                objLedger.Add(oLedger);
            }
            rdr.Close();
            return objLedger;
        }




        public List<LCheque> GetLedgerInformationGridByGroupCodeLL(string strControl)
        {
            string packageName = "AGH_ACCMS.PKG_ACCOUNT_CHEQUE.GetLedgerInformationGridByGroupCode";
            OracleParameter[] parameterList = new OracleParameter[]
                {
                    new OracleParameter("cur_01",OracleDbType.RefCursor,DBNull.Value,ParameterDirection.Output),
                    new OracleParameter("Pcontrol",OracleDbType.Varchar2,100,strControl,ParameterDirection.Input),
                };
            return GetLedgerInformationGridByGroupCodeLL(packageName, parameterList);
        }
        private List<LCheque> GetLedgerInformationGridByGroupCodeLL(string packageName, OracleParameter[] parameterList)
        {
            List<LCheque> objLedger = new List<LCheque>();
            OracleDataReader rdr;
            rdr = DALHelper.ExecuteProcedure(connstring, packageName, parameterList);
            while (rdr.Read())
            {
                LCheque oLedger = new LCheque();
                oLedger.strLedgerName = rdr["PartyName"].ToString();
                oLedger.strLedgerCode = rdr["l_code"].ToString();
                if (rdr["codeallocation"].ToString() != "")
                {
                    oLedger.codeAllocation = rdr["codeallocation"].ToString();
                }
                else
                {
                    oLedger.codeAllocation = "";
                }

                objLedger.Add(oLedger);
            }
            rdr.Close();
            return objLedger;
        }


        public List<ChequeRegisterDetailsPrint> GetChequeRegisterPrintReport(int Where, string cp_ChequeNo)
        {
            string packageName = "AGH_ACCMS.PKG_ACCOUNT_CHEQUE.GetChequePrintReport";
            OracleParameter[] parameterList = new OracleParameter[]
                {
                    new OracleParameter("cur_01",OracleDbType.RefCursor,DBNull.Value,ParameterDirection.Output),
                    new OracleParameter("pwhere",OracleDbType.Int16,2,Where,ParameterDirection.Input),
                    new OracleParameter("Pcp_ChequeNo",OracleDbType.Varchar2,60,cp_ChequeNo,ParameterDirection.Input),
                    //new OracleParameter("Pfdate",OracleDbType.Varchar2,60,F_Date,ParameterDirection.Input),
                    //new OracleParameter("PtDate",OracleDbType.Varchar2,60,T_Date,ParameterDirection.Input),
                    
                };
            return GetChequeRegisterPrintReport(packageName, parameterList);
        }
        private List<ChequeRegisterDetailsPrint> GetChequeRegisterPrintReport(string packageName, OracleParameter[] parameterList)
        {
            List<ChequeRegisterDetailsPrint> objCollection = new List<ChequeRegisterDetailsPrint>();
            OracleDataReader rdr;
            rdr = DALHelper.ExecuteProcedure(connstring, packageName, parameterList);
            while (rdr.Read())
            {




                ChequeRegisterDetailsPrint coll = new ChequeRegisterDetailsPrint();
                coll.cp_Party_Name = rdr["PARTY_NAME"].ToString();
                coll.cp_LedgerNo = rdr["LEDGERNO"].ToString();
                coll.Cheque_No = rdr["CHQ_NO"].ToString();
                coll.cp_ChequeDate = Convert.ToDateTime(rdr["CHEQ_DATE"].ToString());
                coll.cp_Amount = Convert.ToDouble(rdr["CHEQ_AMOUNT"].ToString());
                coll.cp_SignBy = rdr["SIGNBY"].ToString();
                coll.cp_AllotmentBy = rdr["ALLOTMENTBY"].ToString();
                coll.cp_ValidTill = Convert.ToDateTime(rdr["VALIDTILL"].ToString());
                coll.cp_Remarks = rdr["REMARKS"].ToString();
                coll.PAYMENTTYPE = rdr["PAYMENTTYPE"].ToString();
                coll.cp_Entrydate = Convert.ToDateTime(rdr["entry_Date"].ToString());
                coll.BankID = rdr["BANK_ID"].ToString();
                coll.BANK_NAME = rdr["BANK_NAME"].ToString();
                coll.ACC_No = rdr["ACC_No"].ToString();
                coll.ROUTING_NO = rdr["ROUTING_NO"].ToString();
                coll.BEF_NAME = rdr["BEF_NAME"].ToString();



                objCollection.Add(coll);
            }
            rdr.Close();
            return objCollection;
        }
      //  GetPaymentBankAdvice


        public List<ChequeBankAdvice> GetPaymentBankAdvice(int Where, string cp_ChequeNo)
        {
            string packageName = "AGH_ACCMS.PKG_ACCOUNT_CHEQUE.GetLoadPaymentBankAdvice";
            OracleParameter[] parameterList = new OracleParameter[]
                {
                    new OracleParameter("cur_01",OracleDbType.RefCursor,DBNull.Value,ParameterDirection.Output),
                    new OracleParameter("pwhere",OracleDbType.Int16,15,Where,ParameterDirection.Input),
                    new OracleParameter("Pcp_ChequeNo",OracleDbType.Varchar2,500,cp_ChequeNo,ParameterDirection.Input),
                    //new OracleParameter("Pfdate",OracleDbType.Varchar2,60,F_Date,ParameterDirection.Input),
                    //new OracleParameter("PtDate",OracleDbType.Varchar2,60,T_Date,ParameterDirection.Input),
                    
                };
            return GetPaymentBankAdviceReport(packageName, parameterList);
        }
        private List<ChequeBankAdvice> GetPaymentBankAdviceReport(string packageName, OracleParameter[] parameterList)
        {
            List<ChequeBankAdvice> objB = new List<ChequeBankAdvice>();
            OracleDataReader rdr;
            rdr = DALHelper.ExecuteProcedure(connstring, packageName, parameterList);
            while (rdr.Read())
            {

                ChequeBankAdvice coll = new ChequeBankAdvice();
                coll.PARTY_NAME = rdr["PARTY_NAME"].ToString();
                coll.LEDGERNO = rdr["LEDGERNO"].ToString();
                coll.CHQ_NO = rdr["CHQ_NO"].ToString();
                coll.CHEQ_DATE = Convert.ToDateTime(rdr["CHEQ_DATE"].ToString());
                coll.CHEQ_AMOUNT = Convert.ToDouble(rdr["CHEQ_AMOUNT"].ToString());
                coll.SIGNBY = rdr["SIGNBY"].ToString();
                coll.ALLOTMENTBY = rdr["ALLOTMENTBY"].ToString();
                coll.VALIDTILL = Convert.ToDateTime(rdr["VALIDTILL"].ToString());
                coll.REMARKS = rdr["REMARKS"].ToString();
                coll.PAYMENTTYPE = rdr["PAYMENTTYPE"].ToString();
                coll.entry_Date = Convert.ToDateTime(rdr["entry_Date"].ToString());
                coll.BANK_ID = rdr["BANK_ID"].ToString();
                coll.BANK_NAME = rdr["BANK_NAME"].ToString();
                coll.ACC_NO = rdr["ACC_No"].ToString();
                coll.ROUTING_NO = rdr["ROUTING_NO"].ToString();
                coll.BEF_NAME = rdr["BEF_NAME"].ToString();
                coll.BRANCH = rdr["BRANCH"].ToString();
                coll.COMP_BANK_ACC_NO = rdr["COMP_BANK_ACC_NO"].ToString();




                objB.Add(coll);
            }
            rdr.Close();

        

            return objB;
        }
        public string Delete_Cheque(string Cheque)
        {
            packageName = "AGH_ACCMS.PKG_ACCOUNT_CHEQUE.Delete_ChequeNo";
            OracleParameter[] parameterList = new OracleParameter[] {
                new OracleParameter("(Err ",OracleDbType.Varchar2,100,null,ParameterDirection.Output),
               new OracleParameter("ChequeNo",OracleDbType.Varchar2,50,Cheque,ParameterDirection.Input),
                
            };
            short i = DALHelper.Update(connstring, packageName, parameterList);
            return parameterList[0].Value.ToString();
        }


        public short SaveChequeNote(string chequeNo, string Note, string EntryBy, string CompanyID, string LocationID, string MachineID)
        {




            packageName = "AGH_ACCMS.PKG_ACCOUNT_CHEQUE.AddChequeNote";



            OracleParameter[] parameterList = new OracleParameter[]
            {
                    new OracleParameter("(Err ",OracleDbType.Varchar2,100,null,ParameterDirection.Output),
                    new OracleParameter("P_chequeNo",OracleDbType.Varchar2,25,chequeNo,ParameterDirection.Input),
                    new OracleParameter("P_Note",OracleDbType.Varchar2 ,250, Note,ParameterDirection.Input)
       
                    //new OracleParameter("PEntryby",OracleDbType.Varchar2,60,EntryBy,ParameterDirection.Input),
                    //new OracleParameter("PcomID",OracleDbType.Varchar2,10,CompanyID,ParameterDirection.Input),
                    //new OracleParameter("PlocID",OracleDbType.Varchar2,10,LocationID,ParameterDirection.Input),
                    //new OracleParameter("PmacID",OracleDbType.Varchar2,30,MachineID,ParameterDirection.Input),
            };

            short i = DALHelper.Insert(connstring, packageName, parameterList);
            //OracleParameter prm = parameterList[0];
            //if ((OracleDecimal)prm.Value == -1)
            return 1;
            //return 1;
            //else return 0; messege box koi
        }





    }
}
