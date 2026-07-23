using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AH.ACCMS.DAL;
using AH.Shared.MODEL;
using AH.ACCMS.MODEL;
using AH.Common.Model;

namespace AH.ACCMS.BLL
{
    public class CheqSetupBLL
    {

        public Dictionary<string, string> GetBankDropDown()
        {
            Dictionary<string, string> objled = new Dictionary<string, string>();
            foreach (Bank BANKS in new CheqSetupDAL().GetBankDropDown())
            {
                objled.Add(BANKS.BANK_ID.ToString(), BANKS.BANK_NAME);
            }
            return objled;
        }

        public List<Bank> GetBank()
        {
            return new CheqSetupDAL().GetBank();
        }

        public short GenerateChequeSetup(Bank bk,string fromCheq,string toCheq,string PreFix,string EntryBy, string CompanyID, string LocationID, string MachineID)
        {
            return new CheqSetupDAL().GenerateChequeSetup(bk, fromCheq, toCheq,PreFix, EntryBy,  CompanyID,  LocationID,  MachineID);
        }

        public List<ChequePrint> GetChequeInformation(string strControl)
        {
            return new CheqSetupDAL().GetChequeInformation(strControl);
        }


        public short SaveChequeAllotment(string LCode, string Lname, string ChqNo, string Amount, string Chqdate, string ValidDate, string Remarks, string Payment_Type, string EntryBy, string CompanyID, string LocationID, string MachineID)
        {
            return new CheqSetupDAL().SaveChequeAllotment(LCode, Lname, ChqNo, Amount, Chqdate, ValidDate, Remarks, Payment_Type,  EntryBy, CompanyID, LocationID, MachineID);
        }

        public List<LedgerRO> GetLedgerInformationGridByGroupCode(string strControl)
        {
            return new CheqSetupDAL().GetLedgerInformationGridByGroupCode(strControl);
        }

        public List<LCheque> GetLedgerInformationGridByGroupCodeLL(string strControl)
        {
            return new CheqSetupDAL().GetLedgerInformationGridByGroupCodeLL(strControl);
        }

        public List<ChequeRegisterDetailsPrint> GetChequeRegisterPrintReport(int Where, string cp_ChequeNo)
        {
            return new CheqSetupDAL().GetChequeRegisterPrintReport(Where, cp_ChequeNo);
        }


        public string Delete_Cheque(string Cheque)
        {
            return new CheqSetupDAL().Delete_Cheque(Cheque);
        }

        public short SaveChequeNote(string chequeNo, string Note, string EntryBy, string CompanyID, string LocationID, string MachineID)
        {
            return new CheqSetupDAL().SaveChequeNote(chequeNo, Note,  EntryBy, CompanyID, LocationID, MachineID);
        }



        public List<ChequeBankAdvice> GetPaymentBankAdvice(int Where, string cp_ChequeNo)
        {
            return new CheqSetupDAL().GetPaymentBankAdvice(Where, cp_ChequeNo);
        }
      
       
    }
}
