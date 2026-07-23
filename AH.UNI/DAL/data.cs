using Oracle.DataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AH.UNI.DAL
{
   public class db
    {
       public static string conn=DUtility.Utility.GetConnectionString(DUtility.Utility.Module.INVMS);
       //db(){this.conn=DUtility.Utility.GetConnectionString(DUtility.Utility.Module.INVMS); }
      
       public bool set(string package_proc , OracleParameter[] p){
      //  OracleCommand   cmd = new OracleCommand();
        OracleConnection cn = new OracleConnection(conn);
        OracleCommand cmd = cn.CreateCommand();
            cmd.Connection = cn;
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = package_proc;
            cmd.CommandTimeout = 300;
            if (p.Length > 0)
            {
                cmd.Parameters.AddRange(p);
            }
            try
            {
                cn.Open();
                
                cmd.ExecuteNonQuery();
              
                return true;
            }
            catch
            {
                

                return false;
            }
            finally
            {

                cn.Close();
                package_proc = null;
            }

       }


       public DataTable get(string package_proc, OracleParameter[] p)
       {

           //get_main_store
           DataTable dt = new DataTable();
          // OracleDataAdapter ds = new OracleDataAdapter();
           OracleCommand cmd = new OracleCommand();
           OracleConnection cn = new OracleConnection(conn);
           cmd.CommandTimeout = 300;
           cmd.Connection = cn;
           cmd.CommandType = CommandType.StoredProcedure;
           cmd.CommandText = package_proc;
           cmd.Parameters.AddRange(p);
           try
           {
               cn.Open();
               OracleDataAdapter da = new OracleDataAdapter(cmd);
               da.Fill(dt);

           }
           catch(Exception e)
           {
              
               return dt;
           }
           finally
           {
               cn.Close();
               package_proc = null;
           }
           return dt;
       }


       public string GetProcName(string tag)
       {
           OracleParameter[] p = new OracleParameter[2];
           p[0] = new OracleParameter("procname", OracleDbType.Varchar2, 300);
           p[0].Direction = ParameterDirection.Output;
           p[1] = new OracleParameter("tag", tag);
           bool b = new db().set("PKG_MASTER.get_procedure_name", p);
           if (!b) { return ""; }
           return p[0].Value == null ? "" : p[0].Value.ToString();
       }


    }
}
