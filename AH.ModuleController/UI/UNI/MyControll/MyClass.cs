using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AH.ModuleController.UI.INVMS
{
    class MyClass
    {


        public DataTable GetTable(Dictionary<string, string> col)
        {
            List<object> lst = new List<object>();
            lst.Add(col);
            var t = Newtonsoft.Json.JsonConvert.SerializeObject(lst);
            DataTable dt = new DataTable();
            dt = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(new UNISR.WUNIClient().get(t));
            return dt;
        }

        public void GenerateYear(ComboBox cmb_year)
        {
            int y = DateTime.Now.Year;
            for (int i = y; i >= 2014; i--)
            {
                cmb_year.Items.Add(i.ToString());
            }
            cmb_year.Text = DateTime.Now.ToString("yyyy");
        }


        public string GetStatus(string s)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(s);

                if (dt.Rows.Count == 0) { MessageBox.Show("Faillure to save data! \n" + " Connection Errror", "Warning!", MessageBoxButtons.OK, MessageBoxIcon.Warning); return string.Empty; }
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

        public string MakeJson(Dictionary<string, string> col)
        {
            List<object> lst = new List<object>();
            lst.Add(col);
            return Newtonsoft.Json.JsonConvert.SerializeObject(lst);
        }

       


        public string GetFormName(DataTable dt, int MenuID)
        {
            string s = null;
            try
            {
                DataRow[] dr = dt.Select("ID='" + MenuID + "'");
                s = dr[0]["FUNCTION"].ToString();
            }
            catch { }
            return s;
        }
        //AH.ModuleController.UI.INVMS


        public Form GenerateFormObject_invms(string strFormName, UUL.ControlFrame.Controls.TabControl tb)
        {
            // var k = Assembly.GetEntryAssembly().GetName();

            string formName = "AH.ModuleController.UI.INVMS.Forms" + "." + strFormName;
            Type type = Type.GetType(formName);
            Form form = (Form)Activator.CreateInstance(type, tb);
            return form;
        }

        public Form GenerateFormObject(string strFormName, UUL.ControlFrame.Controls.TabControl tb)
        {
           // var k = Assembly.GetEntryAssembly().GetName();
            
            string formName = "AH.ModuleController.UI.PHRMS.Forms" + "." + strFormName;
            Type type = Type.GetType(formName);
            Form form = (Form)Activator.CreateInstance(type, tb);
            return form;
        }





        public void Search_In_GridView_Two_Column(DataGridView dg, DataView dv, int SrcColIndex,int SrcColIndex1, string SearchString, bool IsLikeSearch)
        {
            try
            {

                DataView dv1 = new DataView(dv.Table);
                if (IsLikeSearch)
                {
                    dv1.RowFilter = dv1.Table.Columns[SrcColIndex].ColumnName + " LIKE '%" + SearchString + "%'" + " or " + dv1.Table.Columns[SrcColIndex1].ColumnName + " LIKE '%" + SearchString + "%'";
                }
                else
                {
                    dv1.RowFilter = dv1.Table.Columns[SrcColIndex].ColumnName + " LIKE '" + SearchString + "%'" + " or " + dv1.Table.Columns[SrcColIndex1].ColumnName + " LIKE '" + SearchString + "%'";
                }
                dg.DataSource = dv1;
                if (dg.Rows.Count == 0) { dg.CurrentCell = null; } else { dg.CurrentCell = dg.Rows[0].Cells[SrcColIndex]; }
            }
            catch { }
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

        public void Search_String_In_GridView(DataGridView dg, DataView dv, int SrcColIndex, string SearchString, bool IsLikeSearch)
        {
            try
            {
                string srcByColName = dg.Columns[SrcColIndex].Name.ToString().Trim();
                dv.Sort = srcByColName + " asc";
                string txt = SearchString.ToUpper();
                if (txt.Length == 0)
                {
                    dg.CurrentCell = null;
                    return;
                }
                if (IsLikeSearch)
                {
                    var x = (from DataGridViewRow r in dg.Rows
                             where r.Cells[srcByColName].EditedFormattedValue.ToString().ToUpper().Contains(txt)
                             select r).FirstOrDefault();
                    if (x != null)
                    {
                        int i = int.Parse(x.Index.ToString());
                        dg.FirstDisplayedScrollingRowIndex = i;
                        dg.CurrentCell = dg.Rows[i].Cells[srcByColName];
                        return;
                    }
                }
                else
                {
                    var x = (from DataGridViewRow r in dg.Rows
                             where r.Cells[srcByColName].EditedFormattedValue.ToString().TrimStart().ToUpper().StartsWith(txt)
                             select r).FirstOrDefault();
                    if (x != null)
                    {
                        int i = int.Parse(x.Index.ToString());
                        dg.FirstDisplayedScrollingRowIndex = i;
                        dg.CurrentCell = dg.Rows[i].Cells[srcByColName];
                        return;
                    }
                }

                dg.CurrentCell = null;

            }
            catch { }
        }







        public void Search_String_In_GridView(DataGridView dg, DataView dv, int SrcColIndex, int SrcColIndex1, string SearchString, bool IsLikeSearch)
        {
            try
            {
                string srcByColName = dg.Columns[SrcColIndex].Name.ToString().Trim();
                string srcByColName1 = dg.Columns[SrcColIndex1].Name.ToString().Trim();
                dv.Sort = srcByColName + " asc";
                string txt = SearchString.ToUpper();
                if (txt.Length == 0)
                {
                    dg.CurrentCell = null;
                    return;
                }
                if (IsLikeSearch)
                {
                    var x = (from DataGridViewRow r in dg.Rows
                             where r.Cells[srcByColName].EditedFormattedValue.ToString().ToUpper().Contains(txt) || r.Cells[srcByColName1].EditedFormattedValue.ToString().ToUpper().Contains(txt)
                             select r).FirstOrDefault();

                    if (x == null)
                    {
                        x = (from DataGridViewRow r in dg.Rows
                             where r.Cells[srcByColName1].EditedFormattedValue.ToString().ToUpper().Contains(txt)
                             select r).FirstOrDefault();

                    }

                    if (x != null)
                    {
                        int i = int.Parse(x.Index.ToString());
                        dg.FirstDisplayedScrollingRowIndex = i;
                        dg.CurrentCell = dg.Rows[i].Cells[srcByColName];
                        return;
                    }
                }
                else
                {
                    var x = (from DataGridViewRow r in dg.Rows
                             where r.Cells[srcByColName].EditedFormattedValue.ToString().TrimStart().ToUpper().StartsWith(txt) 
                             select r).FirstOrDefault();

                    if (x == null)
                    {
                        x = (from DataGridViewRow r in dg.Rows
                             where  r.Cells[srcByColName1].EditedFormattedValue.ToString().ToUpper().Contains(txt)
                             select r).FirstOrDefault();
                    }

                    if (x != null)
                    {
                        int i = int.Parse(x.Index.ToString());
                        dg.FirstDisplayedScrollingRowIndex = i;
                        dg.CurrentCell = dg.Rows[i].Cells[srcByColName];
                        return;
                    }
                }

                dg.CurrentCell = null;

            }
            catch { }
        }

















        public void GenerateTree(AtiqsControlLibrary.SmartTreeView treeView1,DataTable dt)
        {
            var source = dt.AsEnumerable();
            var nodes = GetTreeNodes(
                    source,
                    (r) => r.Field<string>("mid") == "0",
                    (r, s) => s.Where(x => r["id"].Equals(x["mid"])),
                    (r) => new TreeNode { Text = r.Field<string>("mname") }
            );
            treeView1.Nodes.AddRange(nodes.ToArray());
        }


        private IEnumerable<TreeNode> GetTreeNodes<T>(
    IEnumerable<T> source,
    Func<T, Boolean> isRoot,
    Func<T, IEnumerable<T>, IEnumerable<T>> getChilds,
    Func<T, TreeNode> getItem)
        {
            IEnumerable<T> roots = source.Where(x => isRoot(x));
            foreach (T root in roots)
                yield return ConvertEntityToTreeNode(root, source, getChilds, getItem); ;
        }

        private TreeNode ConvertEntityToTreeNode<T>(
            T entity,
            IEnumerable<T> source,
            Func<T, IEnumerable<T>, IEnumerable<T>> getChilds,
            Func<T, TreeNode> getItem)
        {
            TreeNode node = getItem(entity);
            var childs = getChilds(entity, source);
            foreach (T child in childs)
                node.Nodes.Add(ConvertEntityToTreeNode(child, source, getChilds, getItem));
            return node;
        }













        public void LoadTreeFromTable(AtiqsControlLibrary.SmartTreeView tvNode, DataTable dt1)
        {
            try
            {
                tvNode.Nodes.Clear();
            }
            catch { }

            PopulateTreeViewFromTable(tvNode.Nodes, "0", dt1);
        }






        private void PopulateTreeViewFromTable(TreeNodeCollection parentNode, string parentID, DataTable folders)
        {
            //old
            foreach (DataRow folder in folders.Rows)
            {
                if (folder["mid"].ToString() == parentID)
                {
                    //TreeNodeCollection newParentNode;
                    string key = folder["id"].ToString();// Identity key
                    string text = folder["mname"].ToString();
                    // int k = int.Parse(folder["Image_Index"].ToString());
                    TreeNodeCollection newParentNode = (parentNode.Add(key, text).Nodes);
                    //if (text == "HR Dash Board")
                    //{
                    //    newParentNode =( parentNode.Add(key, text, k).Nodes);

                    //}
                    //else
                    //{
                    //   newParentNode = parentNode.Add(key, text, k).Nodes;

                    //}
                    PopulateTreeViewFromTable(newParentNode, folder["id"].ToString(), folders);
                }

            }

        }








        public void LoadTree(AtiqsControlLibrary.SmartTreeView tvNode, DataTable dt1)
        {
            try
            {
                tvNode.Nodes.Clear();
            }
            catch { }
            
            PopulateTreeView(tvNode.Nodes, 0, dt1);
        }






        public void PopulateTreeView(TreeNodeCollection parentNode, int parentID, DataTable folders)
        {
            //old
            foreach (DataRow folder in folders.Rows)
            {
                if (Convert.ToInt32(folder["mid"]) == parentID)
                {
                    //TreeNodeCollection newParentNode;
                    string key = folder["id"].ToString();// Identity key
                    string text = folder["mname"].ToString();
                    // int k = int.Parse(folder["Image_Index"].ToString());
                    TreeNodeCollection newParentNode = (parentNode.Add(key, text).Nodes);
                    //if (text == "HR Dash Board")
                    //{
                    //    newParentNode =( parentNode.Add(key, text, k).Nodes);

                    //}
                    //else
                    //{
                    //   newParentNode = parentNode.Add(key, text, k).Nodes;

                    //}
                    PopulateTreeView(newParentNode, Convert.ToInt32(folder["id"]), folders);
                }

            }

        }











        //public DataView Load_Drug_Search_Grid(DataGridView dg_search, string store )
        //{
        //    DataView dv = new DataView();
        //    DataTable dt = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(new PHRMSSR.PHRMSWSClient().Get_Available_Drug_List(store));
        //    dv = new DataView(dt);
        //   // Load_Grid(_dv);   

        //    try { dg_search.Rows.Clear(); dg_search.Columns.Clear(); }
        //    catch { }
        //    //int i = 0;

        //    dg_search.DataSource = dv;

        //    for (int i = 0; i < dg_search.Columns.Count; i++)
        //    {
        //        if (dg_search.Columns[i].Name.ToUpper() == "DID") { dg_search.Columns[i].Visible = true; dg_search.Columns[i].HeaderText = "Code"; dg_search.Columns[i].Width = 50; continue; }
        //        if (dg_search.Columns[i].Name.ToUpper() == "CID") { dg_search.Columns[i].Visible = false; continue; }
        //        if (dg_search.Columns[i].Name.ToUpper() == "GID") { dg_search.Columns[i].Visible = false; continue; }
        //        if (dg_search.Columns[i].Name.ToUpper() == "UNID") { dg_search.Columns[i].Visible = false; continue; }
        //        if (dg_search.Columns[i].Name.ToUpper() == "TID") { dg_search.Columns[i].Visible = false; continue; }
        //        if (dg_search.Columns[i].Name.ToUpper() == "DNAME") { dg_search.Columns[i].Visible = true; dg_search.Columns[i].HeaderText = "Drug Name"; dg_search.Columns[i].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill; dg_search.Columns[i].MinimumWidth = 220; continue; }
        //        if (dg_search.Columns[i].Name.ToUpper() == "GNAME") { dg_search.Columns[i].Visible = true; dg_search.Columns[i].HeaderText = "Generic Name"; dg_search.Columns[i].Width = 180; continue; }
        //        if (dg_search.Columns[i].Name.ToUpper() == "UNAME") { dg_search.Columns[i].Visible = true; dg_search.Columns[i].HeaderText = "Unit"; dg_search.Columns[i].Width = 50; continue; }
        //        if (dg_search.Columns[i].Name.ToUpper() == "TNAME") { dg_search.Columns[i].Visible = true; dg_search.Columns[i].HeaderText = "Type"; dg_search.Columns[i].Width = 70; continue; }
        //        if (dg_search.Columns[i].Name.ToUpper() == "CNAME") { dg_search.Columns[i].Visible = true; dg_search.Columns[i].HeaderText = "Company Name"; dg_search.Columns[i].Width = 140; continue; }
        //        if (dg_search.Columns[i].Name.ToUpper() == "QTY") { dg_search.Columns[i].Visible = true; dg_search.Columns[i].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter; dg_search.Columns[i].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter; dg_search.Columns[i].HeaderText = "Available"; dg_search.Columns[i].Width = 90; continue; }
        //        if (dg_search.Columns[i].Name.ToUpper() == "SL_RATE") { dg_search.Columns[i].Visible = true; dg_search.Columns[i].HeaderText = "Rate"; dg_search.Columns[i].Width = 70; dg_search.Columns[i].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter; continue; }
        //        if (dg_search.Columns[i].Name.ToUpper() == "DISC") { dg_search.Columns[i].Visible = true; dg_search.Columns[i].HeaderText = "Disc"; dg_search.Columns[i].Width = 50; dg_search.Columns[i].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter; continue; }
        //    }

        //    return dv;

        //}


        //public DataView Load_Drug_Search_Grid_Store_Stock(DataGridView dg_search, string store)
        //{
        //    DataView dv = new DataView();
        //    DataTable dt = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(new PHRMSSR.PHRMSWSClient().get_all_drug_with_store_stock(store));
        //    dv = new DataView(dt);
        //    // Load_Grid(_dv);   

        //    try { dg_search.Rows.Clear(); dg_search.Columns.Clear(); }
        //    catch { }
        //    //int i = 0;

        //    dg_search.DataSource = dv;

        //    for (int i = 0; i < dg_search.Columns.Count; i++)
        //    {
        //        if (dg_search.Columns[i].Name.ToUpper() == "DID") { dg_search.Columns[i].Visible = true; dg_search.Columns[i].HeaderText = "Code"; dg_search.Columns[i].Width = 50; continue; }
        //        if (dg_search.Columns[i].Name.ToUpper() == "CID") { dg_search.Columns[i].Visible = false; continue; }
        //        if (dg_search.Columns[i].Name.ToUpper() == "GID") { dg_search.Columns[i].Visible = false; continue; }
        //        if (dg_search.Columns[i].Name.ToUpper() == "UNID") { dg_search.Columns[i].Visible = false; continue; }
        //        if (dg_search.Columns[i].Name.ToUpper() == "TID") { dg_search.Columns[i].Visible = false; continue; }
        //        if (dg_search.Columns[i].Name.ToUpper() == "DNAME") { dg_search.Columns[i].Visible = true; dg_search.Columns[i].HeaderText = "Drug Name"; dg_search.Columns[i].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill; dg_search.Columns[i].MinimumWidth = 220; continue; }
        //        if (dg_search.Columns[i].Name.ToUpper() == "GNAME") { dg_search.Columns[i].Visible = true; dg_search.Columns[i].HeaderText = "Generic Name"; dg_search.Columns[i].Width = 180; continue; }
        //        if (dg_search.Columns[i].Name.ToUpper() == "UNAME") { dg_search.Columns[i].Visible = true; dg_search.Columns[i].HeaderText = "Unit"; dg_search.Columns[i].Width = 50; continue; }
        //        if (dg_search.Columns[i].Name.ToUpper() == "TNAME") { dg_search.Columns[i].Visible = true; dg_search.Columns[i].HeaderText = "Type"; dg_search.Columns[i].Width = 70; continue; }
        //        if (dg_search.Columns[i].Name.ToUpper() == "CNAME") { dg_search.Columns[i].Visible = true; dg_search.Columns[i].HeaderText = "Company Name"; dg_search.Columns[i].Width = 140; continue; }
        //        if (dg_search.Columns[i].Name.ToUpper() == "QTY") { dg_search.Columns[i].Visible = true; dg_search.Columns[i].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter; dg_search.Columns[i].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter; dg_search.Columns[i].HeaderText = "Available"; dg_search.Columns[i].Width = 90; continue; }
        //        if (dg_search.Columns[i].Name.ToUpper() == "SL_RATE") { dg_search.Columns[i].Visible = true; dg_search.Columns[i].HeaderText = "Rate"; dg_search.Columns[i].Width = 70; dg_search.Columns[i].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter; continue; }
        //        if (dg_search.Columns[i].Name.ToUpper() == "DISC") { dg_search.Columns[i].Visible = true; dg_search.Columns[i].HeaderText = "Disc"; dg_search.Columns[i].Width = 50; dg_search.Columns[i].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter; continue; }
        //    }

        //    return dv;

        //}



    }


    public static class _Utility
    {
        public static string store_id { get; set; }
        public static string store_name { get; set; }
        public static string store_type_id { get; set; }
    }


}


