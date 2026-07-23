//using Oracle.DataAccess.Client;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AH.ModuleController.UI.ACCMS.MyClass
{
    class BLL
    {
        //public string save_attendance(string mid, string eid)
        //{
        //    try
        //    {
        //        OracleParameter[] x = new OracleParameter[]{
        //        new OracleParameter("p_err_msg", OracleDbType.Varchar2, 300, DBNull.Value, ParameterDirection.Output),
        //        new OracleParameter("v_emp_id", OracleDbType.Varchar2,  eid, ParameterDirection.Input),
        //        new OracleParameter("p_machine_id", OracleDbType.Varchar2,  mid, ParameterDirection.Input)
        //   };
        //        //Save_TRIAL ExeInsertDeleteUpdate
        //        bool b = new oraDb(util.Module.HRMMIS).ExeInsertDeleteUpdate("PKG_HRM.INSERT_PUNCH_DATA_new ", x, CommandType.StoredProcedure);
        //        if (b)
        //        {
        //            string v = x[0].Value == null ? "" : x[0].Value.ToString();
        //            return x[0].Value == null ? "" : x[0].Value.ToString();
        //        }
        //        else
        //        {
        //            return "fail";
        //        }
        //    }
        //    catch {return "fail"; }
        //}
        public DataSet Load_Excel_File_To_GrideView(string sFilePath)
        {
            DataSet dsOutput = new DataSet();
            string sConnection = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + sFilePath + ";Extended Properties=Excel 12.0 Xml;";
            OleDbConnection dbCon = new OleDbConnection(sConnection);
            try
            {
                dbCon.Open();

                // Get All Sheets Name
                DataTable dtSheetName = dbCon.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);
                // Retrive the Data by Sheetwise


                for (int nCount = 0; nCount < 1; nCount++) //dtSheetName.Rows.Count
                {
                    string sSheetName = dtSheetName.Rows[nCount]["TABLE_NAME"].ToString();
                    string sQuery = "Select distinct * From [" + sSheetName + "] where Emp_ID is not null order by Emp_ID";

                    //string sQuery = "Select distinct Emp_ID,Emp_Name,Amount From [" + sSheetName + "] where Emp_ID is not null order by Emp_ID";
                    //string sQuery = "Select Emp_ID,Head_Code,Amount From [" + sSheetName + "] order by Emp_ID";
                    OleDbCommand dbCmd = new OleDbCommand(sQuery, dbCon);
                    OleDbDataAdapter dbDa = new OleDbDataAdapter(dbCmd);
                    DataTable dtData = new DataTable();
                    dbDa.Fill(dtData);
                    dsOutput.Tables.Add(dtData);
                }
                dbCon.Close();
            }
            catch
            {
                Show_Invalid_Alert_MessageBox("Please check column name Emp_ID,\nHead_Code,Amount,Remark.");
                if (dbCon != null)
                {
                    dbCon.Close();
                }
            }
            return dsOutput;

        }
        public DataTable Get_Current_Records_From_GV(DataGridView dg, int V_Emp_ID)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add(new DataColumn("Emp_ID"));
            dt.Columns.Add(new DataColumn("Emp_Name"));
            dt.Columns.Add(new DataColumn("Month_Name"));
            dt.Columns.Add(new DataColumn("Head_code"));
            dt.Columns.Add(new DataColumn("Amount"));
            // dt.Columns.Add(new DataColumn("Remark"));
            //  dt.Columns.Add(new DataColumn("ID"));
            if (dg.Rows.Count > 0)
            {
                for (int i = 0; i < dg.Rows.Count; i++)
                {
                    try
                    {
                        dt.Rows.Add(1);
                        // dt.Rows[i]["ID"] = dg.Rows[i].Cells["id"].EditedFormattedValue.ToString();
                        dt.Rows[i]["Emp_ID"] = dg.Rows[i].Cells["Emp_id"].EditedFormattedValue.ToString();
                        dt.Rows[i]["Emp_Name"] = dg.Rows[i].Cells["Emp_Name"].EditedFormattedValue.ToString();
                        dt.Rows[i]["Month_Name"] = dg.Rows[i].Cells["Month_Name"].EditedFormattedValue.ToString();
                        dt.Rows[i]["Head_code"] = V_Emp_ID.ToString();
                        dt.Rows[i]["Amount"] = dg.Rows[i].Cells["Amount"].EditedFormattedValue.ToString();
                        // dt.Rows[i]["Remark"] = dg.Rows[i].Cells["Remark"].EditedFormattedValue.ToString();
                    }
                    catch
                    {
                    }
                }

            }
            return dt;
        }
        public void Show_Invalid_Alert_MessageBox(string display_string)
        {
            MessageBox.Show(display_string, "Alert!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        public void Show_NotFound_Message(string display_string)
        {
            MessageBox.Show(display_string, "Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        public string GetStatus(string s)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(s);

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Faillure to save data! \n" + " Connection Errror", "Warning!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return string.Empty;
                }
                var status = dt.Rows[0]["status"].ToString();
                var msg = dt.Rows[0]["msg"].ToString();
                var id = dt.Rows[0]["id"].ToString().Trim();
                if (status != "1")
                { MessageBox.Show("Faillure to save data! \n" + msg, "Warning!", MessageBoxButtons.OK, MessageBoxIcon.Warning); return string.Empty; }
                MessageBox.Show(msg, "success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return id;
            }
            catch
            {
                return string.Empty;
            }
        }

        public string get(string jStr) { return new DALL().get(jStr); }
        public string set(string jStr) { return new DALL().set(jStr); }
    }
}
