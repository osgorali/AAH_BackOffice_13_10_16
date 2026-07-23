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
using AH.Common.Model;

namespace AH.ACCMS.DAL
{
    public class CommonDAL
    {

        private string connstring = Utility.GetConnectionString(Utility.Module.ACCMS);
        string packageName = string.Empty;


        public List<DepHRM> GetDeptGroupDicByTypeHRM(string dptType)
        {
            string packageName = "PKG_PURPOSE.GET_DEPT_GRP_BY_TYPE";
            OracleParameter[] parameterList = new OracleParameter[] { 
                new OracleParameter("ref", OracleDbType.RefCursor,DBNull.Value,ParameterDirection.Output),
                new OracleParameter("p_type_id",OracleDbType.Varchar2,4,dptType,ParameterDirection.Input)
           };

            return GetDeptGroupDicByTypeHRM(packageName, parameterList);
        }
        private List<DepHRM> GetDeptGroupDicByTypeHRM(string packageName, OracleParameter[] parameterList)
        {
            List<DepHRM> deptGrps = new List<DepHRM>();
            OracleDataReader rdr;
            rdr = DALHelper.ExecuteProcedure(connstring, packageName, parameterList);
            while (rdr.Read())
            {
                DepHRM deptObj = new DepHRM();
                deptObj.DepartmentGroupID = (String)rdr["GROUP_ID"].ToString();
                deptObj.DepartmentGroupTitle = (String)rdr["GROUP_TITLE"].ToString();
                deptGrps.Add(deptObj);
            }
            rdr.Close();
            return deptGrps;
        }




        public List<DepHRM> GetDeptSetup(string deptgr)
        {
            string packageName = "PKG_PURPOSE.GET_DEPT_BY_GROUP_WISE";
            OracleParameter[] parameterList = new OracleParameter[]{
                new OracleParameter("ref",OracleDbType.RefCursor,DBNull.Value,ParameterDirection.Output),
                new OracleParameter("DeptGroup",OracleDbType.Varchar2,4,deptgr,ParameterDirection.Input)
            };
            return GetDeptDetails(packageName, parameterList);

        }

        private List<DepHRM> GetDeptDetails(string packageName, OracleParameter[] parameterList)
        {
            List<DepHRM> depts = new List<DepHRM>();
            OracleDataReader rdr;
            rdr = DALHelper.ExecuteProcedure(connstring, packageName, parameterList);

            while (rdr.Read())
            {
                DepHRM deptobj = new DepHRM();
                deptobj.DepartmentID = (string)rdr["DEPT_ID"].ToString();
                deptobj.DepartmentTitle = rdr["DEPT_TITLE"] != DBNull.Value ? (string)rdr["DEPT_TITLE"] : "";
                //deptobj.DepartmentTitleBeng = rdr["DEPT_TITLE_BENG"] != DBNull.Value ? (string)rdr["DEPT_TITLE_BENG"] : "";
                //deptobj.Serial = Convert.ToInt32(rdr["SERIAL"]);
                //deptobj.Remarks  = rdr["REMARKS"] != DBNull.Value ? (string)rdr["REMARKS"] : "";
                depts.Add(deptobj);

            }
            rdr.Close();
            return depts;

        }











    }
}
