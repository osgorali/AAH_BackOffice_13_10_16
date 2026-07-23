using AH.DUtility;
using AH.ModuleController.UI.INVMS;
using AH.ModuleController.UNISR;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AH.ModuleController.UI.UNI.Forms
{
    public partial class frmUniformEmpConfig : AH.Shared.UI.frmSmartFormStandard
    {
        WUNIClient invSr = new WUNIClient();
        HRSR.HRWSClient hmsSC = new HRSR.HRWSClient();
      //  string ID = string.Empty;
        //string DEPT_ID = string.Empty;
       // string DEPT_GROUP = string.Empty;
      //  string DEPT_UNIT;
        string deg_id = string.Empty;
        public frmUniformEmpConfig()
        {
            InitializeComponent();
        }

        private void frmAlotmentTimeSetUp_Load(object sender, EventArgs e)
        {
            DG_LOAD.RowTemplate.Height = 25;
           GridLoad();
            ComboLoad();
            CboLoads();
            AllotGridLoad();
        }
        private void CboLoads()
        {
            var t = new MyClass().MakeJson(new Dictionary<string, string> { { "tag", "161" } });
            DataTable dt = new DataTable();
            dt = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(new UNISR.WUNIClient().get(t));
            cboUnit.DataSource = null;


            //  cboUnit.ValueMember = "UNIT_ID";
            cboUnit.ValueMember = "ID";
            cboUnit.DisplayMember = "unit_name";


            cboUnit.DataSource = new BindingSource(dt, null);

        }
        private void AllotGridLoad()
        {

          



            //cboGroup.DisplayMember = "Name";
            //cboGroup.ValueMember = "ID";
            //cboGroup.DataSource = invSr.GetGroupByMajorGrp("01", "60");
            var tp = new MyClass().MakeJson(new Dictionary<string, string> { { "tag", "160" }, { "p_str_type_id", "01" }, { "p_major_grp_id", "60" }, });
            DataTable dts = new DataTable();
            dts = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(new UNISR.WUNIClient().get(tp));
            int i = 0;
            if (dts.Rows.Count > 0)
            {
                DG_LOAD.Rows.Clear();
                foreach (DataRow r in dts.Rows)
                {


                    DG_LOAD.Rows.Add(1);
                    DG_LOAD.Rows[i].Cells["grp_code"].Value = r["grp_id"].ToString();
                    DG_LOAD.Rows[i].Cells["grp_name"].Value = r["name"].ToString();
                   // DG_LOAD.Rows[i].Cells["colAllotTime"].Value = r["dept_grp_id"].ToString();
                   // DG_LOAD.Rows[i].Cells["grp_qty"].Value = "";
                    //DG_LOAD.Rows[i].Cells["grp_chk"].Value = r["dept_id"].ToString();
                  

                    i++;
                }
                var tsp = new MyClass().MakeJson(new Dictionary<string, string> { { "tag", "154" } });
                DataTable dtss = new DataTable();
                dtss = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(new UNISR.WUNIClient().get(tsp));



                //cboAlotmentTime.ValueMember = "ID";
                //cboAlotmentTime.DisplayMember = "ALOTMENT_TIME";


                //cboAlotmentTime.DataSource = new BindingSource(dtss, null);

              //  DataGridViewComboBoxColumn col = new DataGridViewComboBoxColumn();

                //if (DG_LOAD.Columns[e.ColumnIndex].Name.Contains("colAllotTime"))
                //{
                //}
                colAllotTime.DataSource = dtss;
                colAllotTime.ValueMember = "ID";
                colAllotTime.DisplayMember = "ALOTMENT_TIME";
                colAllotTime.DataPropertyName = "colAllotTime";

                //Add your new combobox column to the gridview
                //DG_LOAD.Columns.Add(col);

                this.DG_LOAD.Focus();
            }
            else
            {
               // DG_LOAD.Visible = false;
              //  MessageBox.Show("There is no item in this store");
                return;
            }







            //var tsp = new MyClass().MakeJson(new Dictionary<string, string> { { "tag", "154" } });
            //DataTable dtss = new DataTable();
            //dtss = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(new UNISR.WUNIClient().get(tsp));



            //cboAlotmentTime.ValueMember = "ID";
            //cboAlotmentTime.DisplayMember = "ALOTMENT_TIME";


            //cboAlotmentTime.DataSource = new BindingSource(dtss, null);


        }

        private void ComboLoad()
        {
           // cboDepartmentType.DisplayMember = "Value";
         //   cboDepartmentType.ValueMember = "Key";
           // cboDepartmentType.DataSource = new BindingSource(Utility.GetDeptTypes(), null);

           // cboGroup.DisplayMember = "Name";
           // cboGroup.ValueMember = "ID";
           // cboGroup.DataSource = invSr.GetGroupByMajorGrp("01", "60");
            //var t = new MyClass().MakeJson(new Dictionary<string, string> { { "tag", "154" }});
            //DataTable dt = new DataTable();
            //dt = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(new UNISR.WUNIClient().get(t));



            //cboAlotmentTime.ValueMember = "ID";
            //cboAlotmentTime.DisplayMember = "ALOTMENT_TIME";
            //cboAlotmentTime.DataSource = new BindingSource(dt, null);




            //cboAlotmentTime.DisplayMember = "Value";
            //cboAlotmentTime.ValueMember = "Key";
            //cboAlotmentTime.DataSource = new BindingSource(Utility.GetDeptTypes(), null);
        }
        private void GridLoad() {
            DG.Rows.Clear();
            ///////////////////////////////////////////////////////////
            var t = new MyClass().MakeJson(new Dictionary<string, string> { { "tag", "156" } });
            DataTable dt = new DataTable();
            dt = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(new UNISR.WUNIClient().get(t));
            int i = 0;
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow r in dt.Rows)
                {


                    DG.Rows.Add(1);
                    DG.Rows[i].Cells["ID"].Value = r["ID"].ToString();
                    DG.Rows[i].Cells["dept_type_id"].Value = r["dept_type_id"].ToString();
                    DG.Rows[i].Cells["dept_grp_id"].Value = r["dept_grp_id"].ToString();
                    DG.Rows[i].Cells["dept_grp_name"].Value = r["dept_grp_name"].ToString();
                    DG.Rows[i].Cells["dept_id"].Value = r["dept_id"].ToString();
                    DG.Rows[i].Cells["dept_name"].Value = r["dept_name"].ToString();
                    DG.Rows[i].Cells["unit_id"].Value = r["unit_id"].ToString();
                    DG.Rows[i].Cells["unit_name"].Value = r["unit_name"].ToString();
                    DG.Rows[i].Cells["desig_id"].Value = r["desig_id"].ToString();
                    DG.Rows[i].Cells["desig_name"].Value = r["desig_name"].ToString();
                    DG.Rows[i].Cells["item_group_id"].Value = r["item_group_id"].ToString();
                    DG.Rows[i].Cells["item_group_name"].Value = r["item_group_name"].ToString();
                     DG.Rows[i].Cells["alotment_time_ID"].Value = r["alotment_time_ID"].ToString();
                     DG.Rows[i].Cells["alotment_time"].Value = r["alotment_time"].ToString();
                    DG.Rows[i].Cells["qty"].Value = r["qty"].ToString();

                    DG.Rows[i].Cells["active"].Value = r["active"].ToString();
                    DG.Rows[i].Cells["status"].Value = r["status"].ToString();








                    i++;




                }

              

                this.DG.Focus();
            }
            else
            {
                DG.Visible = false;
                MessageBox.Show("There is no item in this store");
                return;
            }
        
        }
        private void btnNew_Click(object sender, EventArgs e)
        {

        }
        private string GenerateString()
        {
            string s = string.Empty;
            for (int h = 0; h < DG_LOAD.Rows.Count; h++)
            {
                var dgr = DG_LOAD[4, h].Value == null ? "false" : DG_LOAD[4, h].Value;
                if (dgr != "false")
              //  if (DG_LOAD[4, h].Value.ToString() != "false")
                {
                    try
                    {
                        if (double.Parse(DG_LOAD[3, h].Value.ToString() == "" ? "0" : DG_LOAD[3, h].Value.ToString()) > 0)
                        {
                            s += DG_LOAD[0, h].Value.ToString() + "," + DG_LOAD[2, h].Value.ToString() + "," + DG_LOAD[3, h].Value.ToString() + ";";
                        }
                    }
                    catch { }

                    //ItemAttachTmsh objItemAttachTmsh = this.PopulateItemAttachTmsh();
                    //short t = bws.SaveItemAttachTmsh(objItemAttachTmsh);
                }
            }


            
           
            return s;
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            var ItemString = GenerateString();
            if (ItemString == string.Empty) { MessageBox.Show("No Item found for return!!", "warning!", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (cboUnit.SelectedValue == null) { MessageBox.Show("Please Select Unit!", "warning!", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (cboDepartmentGroup.SelectedValue == null) { MessageBox.Show("Please Select Departmet Group!", "warning!", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (cboDepartment.SelectedValue == null) { MessageBox.Show("Please Select Departmet!", "warning!", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (cboDesignation.SelectedValue == null) { MessageBox.Show("Please Select Designation!", "warning!", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
         



            //var ins = -1;
            //string isLifeTime = "0";
            //if (cboActive.SelectedItem == "Active")
            //{
            //    ins = 1;
            //}
            //if (cboActive.SelectedItem == "Inactive")
            //{
            //    ins = 0;
            //}
            
          
            var k = new MyClass().GetStatus(new UNISR.WUNIClient().set(new MyClass().MakeJson(
                //new Dictionary<string, string> { { "tag", "155" }, 
                 new Dictionary<string, string> { { "tag", "165" }, 
                 
                    {  "p_dept_group", cboDepartmentGroup.SelectedValue.ToString().Trim()},
                    {  "p_department", cboDepartment.SelectedValue.ToString().Trim()},
                    {  "p_unit", cboUnit.SelectedValue.ToString().Trim()},
                    {  "p_designation", cboDesignation.SelectedValue.ToString().Trim()},
                    {"p_item_string",ItemString},
                   
                    {  "p_active", "1"},
                    { "p_entry_by", DUtility.Utility.UserId },
                    { "p_mac_id", Utility.MachineID } 
                                                           
                }))
                );
            ClearAll();
           if (k == string.Empty) { return; }
            
           
        }

        private void ClearAll()
        {
            txtID.Text = string.Empty;
            txtQty.Text = "0";
           // cboDepartmentType.SelectedIndex=0;
           // cboDepartmentGroup.SelectedIndex=0;
           // cboDepartment.SelectedIndex=0;
          //  cboUnit.SelectedIndex=0;
          //  cboDesignation.SelectedIndex=0;
           // cboGroup.SelectedIndex=0;
           // cboAlotmentTime.SelectedIndex = 0;
          
           // cboActive.SelectedItem = "Active";
            AllotGridLoad();
            GridLoad();

        }

        private void DG_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                





//alotment_time
//qty
//active
//status
               


                string status = "";
                if (DG.Rows.Count == 0) return;

                var currentRow = DG.CurrentRow;
                if (currentRow == null) return;
                txtID.Text = currentRow.Cells["ID"].Value.ToString();
                 cboDepartmentType.SelectedValue = currentRow.Cells["dept_type_id"].Value.ToString();
                 cboDepartmentGroup.SelectedValue = currentRow.Cells["dept_grp_id"].Value.ToString();
                 cboDepartment.SelectedValue = currentRow.Cells["dept_id"].Value.ToString();
                 cboUnit.SelectedValue= currentRow.Cells["unit_id"].Value.ToString();
                 cboDesignation.SelectedValue = currentRow.Cells["desig_id"].Value.ToString();
                 cboGroup.SelectedValue = currentRow.Cells["item_group_id"].Value.ToString();
                 cboAlotmentTime.SelectedValue = currentRow.Cells["alotment_time_ID"].Value.ToString();
                 txtQty.Text = currentRow.Cells["qty"].Value.ToString();
                // cboActive.SelectedValue = currentRow.Cells["active"].Value.ToString();
                
                cboActive.Text = currentRow.Cells["STATUS"].Value.ToString();
               

                btnSave.Enabled = false;
                btnEdit.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format(ex.Message));
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            var ins = -1;
            string isLifeTime = "0";
            if (cboActive.SelectedItem == "Active")
            {
                ins = 1;
            }
            if (cboActive.SelectedItem == "Inactive")
            {
                ins = 0;
            }
           
            if (txtID.Text.Trim() == "") { MessageBox.Show("Refresh and try again."); return; }
            var k = new MyClass().GetStatus
                (new UNISR.WUNIClient().set(new MyClass().MakeJson(
                new Dictionary<string, string> { { "tag", "157" },{ "p_id", txtID.Text.Trim() } ,  {  "p_dept_type", cboDepartmentType.SelectedValue.ToString().Trim()},
                    {  "p_dept_group", cboDepartmentGroup.SelectedValue.ToString().Trim()},
                    {  "p_department", cboDepartment.SelectedValue.ToString().Trim()},
                    {  "p_unit", cboUnit.SelectedValue.ToString().Trim()},
                    {  "p_designation", cboDesignation.SelectedValue.ToString().Trim()},
                    {  "p_group", cboGroup.SelectedValue.ToString().Trim()},
                    {  "p_allotment_time", cboAlotmentTime.SelectedValue.ToString().Trim()},
                    {  "p_qty", txtQty.Text.Trim().ToString()},
                    {  "p_active", ins.ToString().Trim()},
                    { "p_entry_by", DUtility.Utility.UserId },
                    { "p_mac_id", Utility.MachineID }  }))
                );
            ClearAll();

            if (k == string.Empty) { return; }
           
        }

        private void smartLabel3_Click(object sender, EventArgs e)
        {

        }

        private void smartComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cboDepartmentType_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if (cboDepartmentType.SelectedValue != null)
            //{
            //    cboDepartmentGroup.DisplayMember = "Value";
            //    cboDepartmentGroup.ValueMember = "Key";
            //    cboDepartmentGroup.DataSource = new BindingSource(invSr.GetDeptGroupDicByType(cboDepartmentType.SelectedValue.ToString()), null);
            //}
           
        }

        private void cboDepartmentGroup_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if (cboDepartmentGroup.SelectedValue != null)
            //{
            //    cboDepartment.DisplayMember = "Value";
            //    cboDepartment.ValueMember = "Key";
            //    cboDepartment.DataSource = new BindingSource(invSr.GetDepartmentsetupDic(null, cboDepartmentGroup.SelectedValue.ToString()), null);
            //}
        }

        private void cboDepartment_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if (cboDepartment.SelectedValue != "")
            //{
            //    cboUnit.DisplayMember = "Value";
            //    cboUnit.ValueMember = "Key";
            //    cboUnit.DataSource = new BindingSource(Utility.VerifyDic(invSr.GetDeptUnitDic(cboDepartmentGroup.SelectedValue.ToString(), cboDepartment.SelectedValue.ToString())), null);
            //}
        }

        private void cboUnit_SelectedIndexChanged(object sender, EventArgs e)
        {
           


            if (cboUnit.SelectedValue != null)
            {
                var tt = new MyClass().MakeJson(new Dictionary<string, string> { { "tag", "163" }, { "p_unit", cboUnit.SelectedValue.ToString() } });
                DataTable dtt = new DataTable();
                dtt = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(new UNISR.WUNIClient().get(tt));
                cboDepartmentGroup.DataSource = null;


                cboDepartmentGroup.ValueMember = "GROUP_ID";
                cboDepartmentGroup.DisplayMember = "dept_group";


                cboDepartmentGroup.DataSource = new BindingSource(dtt, null);

            }


            if (cboUnit.SelectedValue != null)
            {
                var tr = new MyClass().MakeJson(new Dictionary<string, string> { { "tag", "162" }, { "p_unit", cboUnit.SelectedValue.ToString() } });
                DataTable dtr = new DataTable();
                dtr = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(new UNISR.WUNIClient().get(tr));
                cboDepartment.DataSource = null;


                cboDepartment.ValueMember = "DEPT_ID";
                cboDepartment.DisplayMember = "dept_name";


                cboDepartment.DataSource = new BindingSource(dtr, null);

            }










            if (cboUnit.SelectedValue != null )
            {
                var tr = new MyClass().MakeJson(new Dictionary<string, string> { { "tag", "164" }, { "p_id", cboUnit.SelectedValue.ToString() } });
                DataTable dtr = new DataTable();
                dtr = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(new UNISR.WUNIClient().get(tr));
                cboDesignation.DataSource = null;


                cboDesignation.ValueMember = "DESIG_ID";
                cboDesignation.DisplayMember = "DSIG_TITLE";


                cboDesignation.DataSource = new BindingSource(dtr, null);
                //cboDesignation.SelectedValue = deg_id;



                //cboDesignation.DisplayMember = "Value";
                //cboDesignation.ValueMember = "Key";
                //cboDesignation.DataSource = new BindingSource(hmsSC.GetOrganogramDesig(cboDepartmentGroup.SelectedValue.ToString(), cboDepartment.SelectedValue.ToString(), cboUnit.SelectedValue.ToString()), null);
            }
        }

        private void txtEmpIdForShow_KeyUp(object sender, KeyEventArgs e)
        {
            if (txtEmpIdForShow.TextLength == 4)
            {
                //  txtEmpID.Text = txtEmpIdForShow.Text.ToString();
                // pnlEmpAllotmentList.Visible = true;
                //  GridLoad();
                //  DG.Rows.Clear();
                ///////////////////////////////////////////////////////////
                var t = new MyClass().MakeJson(new Dictionary<string, string> { { "tag", "171" }, { "p_emp_id", txtEmpIdForShow.Text.Trim() } });
                DataTable dt = new DataTable();
                dt = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(new UNISR.WUNIClient().get(t));
                int i = 0;
                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow r in dt.Rows)
                    {



                        if (txtEmpIdForShow.Text.Trim() == r["EMP_ID"].ToString().Trim())
                        {
                            cboUnit.SelectedValue = r["ID"].ToString();
                            deg_id = r["DESIG_ID"].ToString();
                            //cboDepartmentGroup.SelectedValue = r["DEPT_GRP"].ToString();
                            //cboDepartment.SelectedValue = r["DEPT_ID"].ToString();
                            //cboDesignation.SelectedValue = r["DESIG_ID"].ToString();
                        }




                        i++;




                    }
                    cboDesignation.SelectedValue = deg_id;



                    //this.DG.Focus();
                }
                else
                {
                    //  DG.Visible = false;
                    MessageBox.Show("Please enter a valied employee ID.");
                    return;
                }

            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (DG.Rows.Count > 0)
            {
                Export_DataGridView_ToExcel(DG, 1);
            }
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
