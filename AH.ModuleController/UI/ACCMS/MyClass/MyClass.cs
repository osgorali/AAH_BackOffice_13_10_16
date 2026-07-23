using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlTypes;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AH.ModuleController.UI.ACCMS.MyClass
{
    class MyClass
    {

        public DataTable GetTable(Dictionary<string, string> col)
        {
            List<object> lst = new List<object>();
            lst.Add(col);
            var t = Newtonsoft.Json.JsonConvert.SerializeObject(lst);
            DataTable dt = new DataTable();
           dt = new DALL().get_dt(t);


          //dt=Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(new DALL().get(t));
            return dt;
        }


        //public DataTable GetTable(Dictionary<string, string> col)
        //{
        //    List<object> lst = new List<object>();
        //    lst.Add(col);
        //    var t = Newtonsoft.Json.JsonConvert.SerializeObject(lst);
        //    DataTable dt = new DataTable();
        //    dt = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(new UNISR.WUNIClient().get(t));
        //    return dt;
        //}

        //public void Search_In_GridView(DataGridView dg, DataView dv, int SrcColIndex, string SearchString, bool IsLikeSearch)
        //{
        //    try
        //    {

        //        DataView dv1 = new DataView(dv.Table);
        //        if (IsLikeSearch)
        //        {
        //            dv1.RowFilter = dv1.Table.Columns[SrcColIndex].ColumnName + " LIKE '%" + SearchString + "%'";
        //        }
        //        else
        //        {
        //            dv1.RowFilter = dv1.Table.Columns[SrcColIndex].ColumnName + " LIKE '" + SearchString + "%'";
        //        }
        //        dg.DataSource = dv1;
        //        if (dg.Rows.Count == 0) { dg.CurrentCell = null; } else { dg.CurrentCell = dg.Rows[0].Cells[SrcColIndex]; }
        //    }
        //    catch { }
        //}
        public string MakeJson(Dictionary<string, string> col)
        {
            List<object> lst = new List<object>();
            lst.Add(col);
            return Newtonsoft.Json.JsonConvert.SerializeObject(lst);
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
        public void Search_In_GridView(DataGridView dg, DataView dv, int SrcColIndex, string SearchString, bool IsLikeSearch)
        {
            try
            {

                DataView dv1 = new DataView(dv.Table);
                if (IsLikeSearch)
                {
                    dv1.RowFilter = dv1.Table.Columns[SrcColIndex].ColumnName + " LIKE '%" + SearchString + "%'";
                }
                else
                {
                    dv1.RowFilter = dv1.Table.Columns[SrcColIndex].ColumnName + " LIKE '" + SearchString + "%'";
                }
                dg.DataSource = dv1;
                if (dg.Rows.Count == 0) { dg.CurrentCell = null; } else { dg.CurrentCell = dg.Rows[0].Cells[SrcColIndex]; }
            }
            catch { }
        }

        //public void Search_In_GridView(DataGridView dg, DataView dv, int SrcColIndex, string SearchString, bool IsLikeSearch)
        //{
        //    try
        //    {

        //        DataView dv1 = new DataView(dv.Table);
        //        if (IsLikeSearch)
        //        {
        //            dv1.RowFilter = dv1.Table.Columns[SrcColIndex].ColumnName + " LIKE '%" + SearchString + "%'";
        //        }
        //        else
        //        {
        //            dv1.RowFilter = dv1.Table.Columns[SrcColIndex].ColumnName + " LIKE '" + SearchString + "%'";
        //        }
        //        dg.DataSource = dv1;
        //        if (dg.Rows.Count == 0) { dg.CurrentCell = null; } else { dg.CurrentCell = dg.Rows[0].Cells[SrcColIndex]; }
        //    }
        //    catch { }
        //}




        public SqlDateTime SqlFormatDate(string dt)
        {
            try
            {

                return SqlDateTime.Parse(dt);
            }
            catch
            {
                return SqlDateTime.Null;
            }
        }
        public SqlDateTime SqlFormatedValidDate(string dt)
        {
            try
            {
                string dt1 = GetFormatDate(dt);
                return SqlDateTime.Parse(dt1);
            }
            catch
            {
                return SqlDateTime.Null;
            }
        }
        public string RetrieveDateString(string st)
        {
            try
            {
                return string.Format("{0:dd/MM/yyyy}", DateTime.Parse(st));
            }
            catch
            {
                return null;
            }
        }
        public string GetFormatDate(string st)
        {
            try
            {
                string[] dts = st.Split('/');
                if (dts.Length > 0)
                {
                    string d = dts[0];
                    string m = dts[1];
                    string y = dts[2];
                    if (d.Length == 2)
                    {
                        return y + "-" + m + "-" + d;
                    }
                    else
                    {
                        return d + "-" + m + "-" + y;
                    }
                }
                else
                {
                    dts = st.Split('-');
                    string d = dts[0];
                    string m = dts[1];
                    string y = dts[2];
                    if (d.Length == 2)
                    {
                        return y + "-" + m + "-" + d;
                    }
                    else
                    {
                        return d + "-" + m + "-" + y;
                    }
                }

            }
            catch { return st; }
        }
        public void SetDefaultDateTime()
        {
            CultureInfo cInfo = new CultureInfo("en-US");
            DateTimeFormatInfo f = new DateTimeFormatInfo();
            f.ShortDatePattern = "yyyy-MM-dd";
            f.FullDateTimePattern = "yyyy-MM-dd hh:mm:ss tt";
            f.LongTimePattern = "hh:mm:ss tt";
            cInfo.DateTimeFormat = f;
            Thread.CurrentThread.CurrentCulture = cInfo;
        }

        public void Export_DataGridView_ToExcel(DataGridView dg, int Option)
        {
            //Option 1 for visible, 2 for All

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Excel Documents (*.xls)|*.xls";
            sfd.FileName = sfd.FileName + "Export.xls";
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string stOutput = "";
                    string sHeaders = "";

                    for (int j = 0; j < dg.Columns.Count; j++)
                    {
                        if (Option == 1)
                        {
                            if (dg.Columns[j].Visible == true)
                            {
                                sHeaders = sHeaders.ToString() + Convert.ToString(dg.Columns[j].HeaderText) + "\t";
                            }
                        }
                        else
                        {
                            sHeaders = sHeaders.ToString() + Convert.ToString(dg.Columns[j].HeaderText) + "\t";
                        }
                    }

                    stOutput += sHeaders + "\r\n";

                    // Export data.
                    for (int i = 0; i < dg.RowCount; i++)
                    {
                        string stLine = "";
                        for (int j = 0; j < dg.Rows[i].Cells.Count; j++)
                        {
                            if (Option == 1)
                            {
                                if (dg.Columns[j].Visible == true)
                                {
                                    stLine = stLine.ToString() + Convert.ToString(dg.Rows[i].Cells[j].Value) + "\t";
                                }
                            }
                            else
                            {
                                stLine = stLine.ToString() + Convert.ToString(dg.Rows[i].Cells[j].Value) + "\t";
                            }
                        }
                        stOutput += stLine + "\r\n";
                    }
                    Encoding utf16 = Encoding.GetEncoding(1254);
                    byte[] output = utf16.GetBytes(stOutput);
                    FileStream fs = new FileStream(sfd.FileName, FileMode.Create);
                    BinaryWriter bw = new BinaryWriter(fs);
                    bw.Write(output, 0, output.Length); //write the encoded file
                    bw.Flush();
                    bw.Close();
                    fs.Close();
                }
                catch { }

                #region for Open File
                try
                {
                    ProcessStartInfo pinfo = new ProcessStartInfo();
                    pinfo.FileName = sfd.FileName;
                    Process p = new Process();
                    p.StartInfo = pinfo;
                    p.Start();

                }
                catch { }
                #endregion
            }

        }

    
    }
}
