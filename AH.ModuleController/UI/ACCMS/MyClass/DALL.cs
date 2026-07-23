using Oracle.ManagedDataAccess;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AH.ModuleController.UI.ACCMS.MyClass
{
    class DALL
    {
        public string get(string jstr)
        {
            DataTable dt = new DataTable();
            dt = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(jstr);
            if (dt.Rows.Count == 0) { return msg("3", "Invalid Parameter", ""); }
            string proc_name = new oraDb(util.Module.ACCMS).GetProcName_ACCMS(dt.Rows[0]["tag"].ToString());
            OracleParameter[] p = new OracleParameter[dt.Columns.Count];
            p[0] = new OracleParameter("p_cur", OracleDbType.RefCursor, DBNull.Value, ParameterDirection.Output);

            for (int i = 1; i < dt.Columns.Count; i++)
            {
                p[i] = new OracleParameter(dt.Columns[i].ColumnName.Trim(), dt.Rows[0][i].ToString());
            }
            dt = new DataTable();
            dt = new oraDb(util.Module.ACCMS).get(proc_name, p);

            return Newtonsoft.Json.JsonConvert.SerializeObject(dt);
        }



        public DataTable get_dt(string jstr)
        {
            DataTable dt = new DataTable();
            dt = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(jstr);
            if (dt.Rows.Count == 0) { return new DataTable(); }
            string proc_name = new oraDb(util.Module.ACCMS).GetProcName_ACCMS(dt.Rows[0]["tag"].ToString());
            OracleParameter[] p = new OracleParameter[dt.Columns.Count];
            p[0] = new OracleParameter("p_cur", OracleDbType.RefCursor, DBNull.Value, ParameterDirection.Output);

            for (int i = 1; i < dt.Columns.Count; i++)
            {
                p[i] = new OracleParameter(dt.Columns[i].ColumnName.Trim(), dt.Rows[0][i].ToString());
            }
            dt = new DataTable();
            dt = new oraDb(util.Module.ACCMS).get(proc_name, p);

            return dt;// Newtonsoft.Json.JsonConvert.SerializeObject(dt);
        }



        public string set(string jstr)
        {
            DataTable dt = new DataTable();
            dt = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(jstr);
            if (dt.Rows.Count == 0) { return msg("3", "Invalid Parameter", ""); }
            string proc_name = new oraDb(util.Module.ACCMS).GetProcName_ACCMS(dt.Rows[0]["tag"].ToString());
            OracleParameter[] p = new OracleParameter[dt.Columns.Count];
            p[0] = new OracleParameter("p_cur", OracleDbType.Varchar2, 3000, DBNull.Value, ParameterDirection.Output);

            for (int i = 1; i < dt.Columns.Count; i++)
            {
                p[i] = new OracleParameter(dt.Columns[i].ColumnName.Trim(), dt.Rows[0][i].ToString());
            }
            if (!new oraDb(util.Module.ACCMS).set(proc_name, p))
            {
                return "[{" + "'status':'3','msg':'Error for connection/paremeter','id':" + "' '" + "}]";
            }
            return p[0].Value == null ? "" : p[0].Value.ToString();
        }

        private string msg(string status, string msg, string id)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add(new DataColumn("status"));
            dt.Columns.Add(new DataColumn("msg"));
            dt.Columns.Add(new DataColumn("id"));
            DataRow d = dt.NewRow();
            d[0] = status;
            d[1] = msg;
            d[2] = id;
            dt.Rows.Add(d);
            dt.AcceptChanges();
            return Newtonsoft.Json.JsonConvert.SerializeObject(dt);
        }

       
    }
}
