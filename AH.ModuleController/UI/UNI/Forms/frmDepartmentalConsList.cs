using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Linq;
using System.Windows.Forms;
using AH.DUtility;
using AH.ModuleController.UNISR;
using AH.ModuleController.INVMSSR;


namespace AH.ModuleController.UI.UNI.Forms
{
    public partial class frmDepartmentalConsList : AH.Shared.UI.frmSmartFormStandard
    {
        INVMSWSClient invSr = new INVMSWSClient();
       
        public delegate void AddAllClick(List<ItemIssue> items, object sender, EventArgs e);

        public AddAllClick onAddAllButtonClicked;
        public frmDepartmentalConsList()
        {
            InitializeComponent();
        }

        private void frmDepartmentalConsList_Load(object sender, EventArgs e)
        {
            cboDepartment.DisplayMember = "Value";
            cboDepartment.ValueMember = "Key";
            cboDepartment.DataSource = new BindingSource(invSr.GetDepartmentsetupDic(null, Utility.UserDepartmentGroupID), null);

            cboDepartment.Text = Utility.UserDepartment;
            cboUnit.Text = Utility.UserUnitTitle;

            txtRequisitionBy.Text = Utility.UserId;

            cboDepartment.SelectedIndexChanged += new EventHandler(cboDepartment_SelectedIndexChanged_1);

            FormatGrid(dgvRequisitionList);

            PopulateDataToGrid(dgvRequisitionList,cboDepartment.SelectedValue.ToString(),cboUnit.SelectedValue.ToString());
        }

        private void cboDepartment_SelectedIndexChanged(object sender, EventArgs e)
        {
          
           
        }

        private void cboDepartment_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (cboDepartment.SelectedValue.ToString() != "")
            {
                cboUnit.DisplayMember = "Value";
                cboUnit.ValueMember = "Key";
                cboUnit.DataSource = new BindingSource(Utility.VerifyDic(invSr.GetDeptUnitDic(Utility.UserDepartmentGroupID, cboDepartment.SelectedValue.ToString())), null);
            }
        }
        private void FormatGrid(DataGridView dtv)
        {
            dtv.AutoGenerateColumns = false;
            //dtv.Location = new Point(txtItemID.Location.X, txtItemID.Location.Y);

            DataGridViewTextBoxColumn colreqno = new DataGridViewTextBoxColumn();
            colreqno.Name = "IssueNo";
            colreqno.DataPropertyName = "IssueNo";
            colreqno.Width = 120;
            colreqno.Visible = true;
            colreqno.ReadOnly = true;
            dtv.Columns.Add(colreqno);

            DataGridViewTextBoxColumn colreqdate = new DataGridViewTextBoxColumn();
            colreqdate.Name = "IssueDate";
            colreqdate.DataPropertyName = "IssueDate";
            colreqdate.Width = 100;
            colreqdate.Visible = true;
            colreqdate.ReadOnly = true;
            dtv.Columns.Add(colreqdate);

            DataGridViewTextBoxColumn colreqby = new DataGridViewTextBoxColumn();
            colreqby.Name = "IssueBy";
            colreqby.DataPropertyName = "IssueBy";
            colreqby.Width = 200;
            colreqby.Visible = true;
            colreqby.ReadOnly = true;
            dtv.Columns.Add(colreqby);

            DataGridViewTextBoxColumn colstoretype = new DataGridViewTextBoxColumn();
            colstoretype.Name = "Store";
            colstoretype.DataPropertyName = "Store";
            colstoretype.Width = 170;
            colstoretype.Visible = true;
            colstoretype.ReadOnly = true;
            dtv.Columns.Add(colstoretype);
        }
        private void PopulateDataToGrid(DataGridView dtv, string deptid, string unitid)
        {
            dtv.DefaultCellStyle.BackColor = Color.Bisque;
            short index = 0;

            dgvRequisitionList.Rows.Clear();
            List<ItemIssue> list = new List<ItemIssue>();
            list.Clear();
            list.AddRange(invSr.GetIssueDetDeptUnitWise(deptid, unitid).ToList());
            foreach (ItemIssue data in list)
            {
                string[] row = new string[] { data.ID,
                                              data.IssueDate.ToString("dd/MM/yyyy"),
                                              data.EntryByName,
                                              data.Warehouse.TypeName                                              
                                              };
                AddRowsToCollection(dgvRequisitionList, row, index);
                index++;

            }
        }
        private void AddRowsToCollection(DataGridView dtv, string[] row, short index)
        {
            dtv.Rows.Insert(index, row);
        }
        private List<ItemIssue> GetSelectedItem()
        {
            List<ItemIssue> items = new List<ItemIssue>();
            ItemIssue itm = new ItemIssue();
            itm.ID = dgvRequisitionList.CurrentRow.Cells[0].Value.ToString();
            items.Add(itm);            
            return items;
        }
        private void dgvRequisitionList_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void dgvRequisitionList_CellContentDoubleClick_1(object sender, DataGridViewCellEventArgs e)
        {
            
            if (onAddAllButtonClicked != null)
                onAddAllButtonClicked(GetSelectedItem(), sender, e);
            this.Dispose();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

    }
}
