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
    public class RevenueSetupBLL
    {
        public short SaveRevenueHeadGr(RevenueHeadGroup rvgr)
        {
            return new RevenueSetupDAL().SaveRevenueHeadGr(rvgr);
        }
        public short UpdateRevHdGr(RevenueHeadGroup urvgr)
        {
            return new RevenueSetupDAL().UpdateRevHdGr(urvgr);
        }
        public short SaveRevenueHead(RevenueHead rvihd)
        {
            return new RevenueSetupDAL().SaveRevenueHead(rvihd);
        }
        public short UpdateRevHead(RevenueHead urvshd)
        {
            return new RevenueSetupDAL().UpdateRevHead(urvshd);
        }
        public List<RevenueHeadGroup> GetRevHdGrps()
        {
            return new RevenueSetupDAL().GetRevHdGrps();
        }
        public int VerifyRevHdGr(string groupid)
        {
            return new RevenueSetupDAL().VerifyRevHdGr(groupid);
        }
        public Dictionary<string, string> GetRevHdGrps(string type)
        {
            Dictionary<string, string> rvgr = new Dictionary<string, string>();
            foreach (RevenueHeadGroup rvh in new RevenueSetupDAL().GetRevHdGrps())
            {
                rvgr.Add(rvh.ID, rvh.Title);
            }
            return rvgr;
        }

        public List<RevenueHead> GetRevenueHead()
        {
            return new RevenueSetupDAL().GetRevenueHead();
        }
        public List<RevenueHead> GetRevenueHeads(string headgr)
        {
            return new RevenueSetupDAL().GetRevenueHeads(headgr);
        }
        public Dictionary<string, string> GetRevenueHead(string type)
        {
            Dictionary<string, string> rvhd = new Dictionary<string, string>();

            foreach (RevenueHead rvh in new RevenueSetupDAL().GetRevenueHead())
            {
                rvhd.Add(rvh.ID, rvh.Title);
            }
            return rvhd;
        }
        public int VerifyRevHead(string headid)
        {
            return new RevenueSetupDAL().VerifyRevHead(headid);
        }
        public Dictionary<string, string> GetRevenueHeads(string type, string headgr)
        {
            Dictionary<string, string> revhd = new Dictionary<string, string>();
            foreach (RevenueHead rvhd in new RevenueSetupDAL().GetRevenueHeads(headgr))
            {
                revhd.Add(rvhd.ID, rvhd.Title);
            }
            return revhd;
        }

        public short SaveHeadAssign(DepartmentRevenueHead hdas)
        {
            return new RevenueSetupDAL().SaveHeadAssign(hdas);
        }
        public short UpdateHdAss(DepartmentRevenueHead uhdas)
        {
            return new RevenueSetupDAL().UpdateHdAss(uhdas);
        }
        public List<DepartmentRevenueHead> GetHeadAssign()
        {
            return new RevenueSetupDAL().GetHeadAssign();
        }
        public List<DepartmentRevenueHead> GetHeadAssign(string departmentID)
        {
            return new RevenueSetupDAL().GetHeadAssign(departmentID);
        }

        public Dictionary<string, string> GetRevenueGroup()
        {
            Dictionary<string, string> obgcGrp = new Dictionary<string, string>();
            foreach (RevenueHeadGroup objcat in new RevenueSetupDAL().GetRevenueGroup())
            {
                obgcGrp.Add(objcat.ID, objcat.Title);
            }
            return obgcGrp;

        }


        //******************Common*****************
        public Dictionary<string, string> GetDeptGroupDicByTypeHRM(string type)
        {
            Dictionary<string, string> deptDic = new Dictionary<string, string>();
            foreach (DepHRM deptGrp in new CommonDAL().GetDeptGroupDicByTypeHRM(type))
            {
                deptDic.Add(deptGrp.DepartmentGroupID, deptGrp.DepartmentGroupTitle);
            }

            return deptDic;
        }


    


        public Dictionary<string, string> GetDeptSetup(string type)
        {
            Dictionary<string, string> deptDic = new Dictionary<string, string>();
            foreach (DepHRM deptGrp in new CommonDAL().GetDeptSetup(type))
            {
                deptDic.Add(deptGrp.DepartmentID, deptGrp.DepartmentTitle);
            }

            return deptDic;
        }


        public List<CollectionRO> GetRevenueHeadDept(string fDate, string Tdate)
        {
            return new CollectionSummaryDAL().GetRevenueHeadDept(fDate, Tdate);
        }

        #region ---------- Added by Aloke
        public string Update_Rev_Header_Setup(string userid, string str)
        {
            return new RevenueSetupDAL().Update_Rev_Header_Setup(userid, str);
        
        }

        public string Get_Process_Journal_voucher(string fdate, string tdate, int vtype)
        {
            return new RevenueSetupDAL().Get_Process_Journal_voucher(fdate, tdate, vtype);
        }

        public string Save_Rev_Journal(string date, string userid, string cid, string locid, string macid)
        {
            return new RevenueSetupDAL().Save_Rev_Journal(date, userid, cid, locid, macid);
        }

        public string Delete_Rev_Journal(string refno, Int32 vtype)
        {
            return new RevenueSetupDAL().Delete_Rev_Journal(refno, vtype);
        }

        public short SaveChequePrint(ChequePrint s)
        {
            return new RevenueSetupDAL().SaveChequePrint(s);
        }


        public List<ChequePrint> GetChequePrint(string C_Amount, string C_CheqNo, string C_Bank_Name,string C_Payment_Type)
        {
            // return new CollectionSummaryDAL().GetChequePrint(fDate, Tdate);

            return new RevenueSetupDAL().GetChequePrint(C_Amount, C_CheqNo, C_Bank_Name, C_Payment_Type);

        }

        public List<ChequePrint> GetChequePrintReport(int Where, string cp_ChequeNo)
        {
            return new RevenueSetupDAL().GetChequePrintReport(Where, cp_ChequeNo);
        }

        #endregion

    }
}
