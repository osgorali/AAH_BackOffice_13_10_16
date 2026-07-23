
//using Oracle.ManagedDataAccess.Client;
//using Oracle.ManagedDataAccess.Types;

//using Oracle.DataAccess.Client;
//using Oracle.DataAccess.Types;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;


namespace AH.ModuleController.UI.ACCMS.MyClass
{
    public class oraDb
    {


        public string ConnectionString;
        // public oraDb();
        public oraDb(util.Module m)
        {
            this.ConnectionString = util.GetConnectionString(m);
        }


        public DataTable ExeDataTable(string _query, OracleParameter[] sqlparameter, CommandType ctype)
        {
            DataTable dt = new DataTable();
            //OracleDataAdapter ds = new OracleDataAdapter();
            OracleConnection cn = new OracleConnection(ConnectionString);
            OracleCommand cmd = cn.CreateCommand();


            cmd.CommandTimeout = 300;
            cmd.Connection = cn;
            cmd.CommandType = ctype;
            cmd.CommandText = _query;
            if (sqlparameter != null)
            {
                cmd.Parameters.AddRange(sqlparameter);
            }
            try
            {
                cn.Open();
                OracleDataAdapter da = new OracleDataAdapter(cmd);
                da.Fill(dt);

            }
            catch (Exception ex)
            {
                //  MessageBox.Show(ex.Message);
                return dt;
            }
            finally
            {
                cn.Close();
            }
            return dt;
        }


        public Boolean ExeInsertDeleteUpdate(string _query, OracleParameter[] sqlparameter, CommandType ctype)
        {

            Boolean b = false;
            OracleCommand cmd = new OracleCommand();
            OracleConnection cn = new OracleConnection(ConnectionString);

            cmd.Connection = cn;
            cmd.CommandType = ctype;
            cmd.CommandText = _query;
            cmd.CommandTimeout = 0;
            cmd.Parameters.AddRange(sqlparameter);
            try
            {
                cn.Open();
                OracleTransaction ts = cn.BeginTransaction();
                cmd.Transaction = ts;
                cmd.ExecuteNonQuery();
                cmd.Transaction.Commit();
                b = true;
            }
            catch //(Exception ex)
            {
                try { cmd.Transaction.Rollback(); }
                catch { }
                // MessageBox.Show(ex.Message);
                b = false;
            }
            finally
            {
                cn.Close();
            }
            return b;
        }


        public bool set(string package_proc, OracleParameter[] p)
        {
            //  OracleCommand   cmd = new OracleCommand();
            OracleConnection cn = new OracleConnection(ConnectionString);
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
            OracleConnection cn = new OracleConnection(ConnectionString);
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
            catch (Exception e)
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



        public string GetProcName_ACCMS(string tag)
        {
            OracleParameter[] p = new OracleParameter[2];
            p[0] = new OracleParameter("procname", OracleDbType.Varchar2, 300);
            p[0].Direction = ParameterDirection.Output;
            p[1] = new OracleParameter("tag", tag);
            bool b = set("AGH_ACCMS.PKG_ACCOUNTS_SETUP.get_procedure_name", p);   //AYUB
            if (!b) { return ""; }
            return p[0].Value == null ? "" : p[0].Value.ToString();
        }
    }
}
