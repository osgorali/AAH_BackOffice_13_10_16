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


namespace AH.ModuleController.UI.UNI.Forms
{
    public partial class frmTransferReqNumListUNIF : AH.Shared.UI.frmSmartFormStandard
    {
        WUNIClient invSr = new WUNIClient();
       
        public delegate void AddAllClick(List<TransferRequisitionUNI> items, object sender, EventArgs e);
        public AddAllClick onAddAllButtonClicked;
        public frmTransferReqNumListUNIF()
        {
            InitializeComponent();
        }
        private void FormatGrid(DataGridView dtv)
        {
            dtv.AutoGenerateColumns = false;
            //dtv.Location = new Point(txtItemID.Location.X, txtItemID.Location.Y);

            DataGridViewTextBoxColumn colreqno = new DataGridViewTextBoxColumn();
            colreqno.Name = "RequisitionNo";
            colreqno.DataPropertyName = "RequisitionNo";
            colreqno.Width = 120;
            colreqno.Visible = true;
            colreqno.ReadOnly = true;
            dtv.Columns.Add(colreqno);

            DataGridViewTextBoxColumn colreqdate = new DataGridViewTextBoxColumn();
            colreqdate.Name = "RequisitionDate";
            colreqdate.DataPropertyName = "RequisitionDate";
            colreqdate.Width = 100;
            colreqdate.Visible = true;
            colreqdate.ReadOnly = true;
            dtv.Columns.Add(colreqdate);

            //DataGridViewTextBoxColumn colreqby = new DataGridViewTextBoxColumn();
            //colreqby.Name = "RequisitionBy";
            //colreqby.DataPropertyName = "RequisitionBy";
            //colreqby.Width = 200;
            //colreqby.Visible = true;
            //colreqby.ReadOnly = true;
            //dtv.Columns.Add(colreqby);

            DataGridViewTextBoxColumn colstoretype = new DataGridViewTextBoxColumn();
            colstoretype.Name = "FromPharmacy";
            colstoretype.DataPropertyName = "FromPharmacy";
            colstoretype.Width = 300;
            colstoretype.Visible = true;
            colstoretype.ReadOnly = true;
            dtv.Columns.Add(colstoretype);
        }
        private void PopulateDataToGrid(DataGridView dtv, string strid)
        {
            dtv.DefaultCellStyle.BackColor = Color.Bisque;
            short index = 0;

            dgvRequisitionList.Rows.Clear();
            List<TransferRequisitionUNI> list = new List<TransferRequisitionUNI>();
            list.Clear();
            list.AddRange(invSr.GetTRDetSearchStorewise(strid).ToList());
            foreach (TransferRequisitionUNI data in list)
            {
                string[] row = new string[] { data.ID,
                                              data.RequisitionDate.ToString("dd/MM/yyyy"),                                              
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

        private void frmPurchaseRequisitionList_Load(object sender, EventArgs e)
        {
            cboDepartmentType.Enabled = false;
            cboDepartmentGroup.Enabled = false;
            cboDepartment.Enabled = false;
            cboUnit.Enabled = false;
            //cboTransferStore.Enabled = false;
            cboDepartmentType.DisplayMember = "Value";
            cboDepartmentType.ValueMember = "Key";
            cboDepartmentType.DataSource = new BindingSource(Utility.GetDeptTypes(), null);
            //cboDepartment.DisplayMember = "Value";
            //cboDepartment.ValueMember = "Key";
            //cboDepartment.DataSource = new BindingSource(invSr.GetDepartmentsetupDic(null, Utility.UserDepartmentGroupID), null);

            //cboDepartment.Text = Utility.UserDepartment;
            //cboUnit.Text = Utility.UserUnitTitle;

            txtRequisitionBy.Text = Utility.UserId;

            cboDepartmentType.SelectedValue = Utility.UserDepartmentTypeID;
            ///Utility.user
            cboDepartmentGroup.SelectedValue = Utility.UserDepartmentGroupID;
            cboDepartment.SelectedValue = Utility.UserDepartID;
            cboUnit.SelectedValue = Utility.UserUnitID;
            FormatGrid(dgvRequisitionList);
            //PopulateDataToGrid(dgvRequisitionList, cboTransferStore.SelectedValue.ToString());
        }
        private List<TransferRequisitionUNI> GetSelectedItem()
        {
            List<TransferRequisitionUNI> items = new List<TransferRequisitionUNI>();


            TransferRequisitionUNI itm = new TransferRequisitionUNI();
            itm.ID = dgvRequisitionList.CurrentRow.Cells[0].Value.ToString();

            items.Add(itm);
            //}
            return items;
        }

        private void dgvRequisitionList_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (onAddAllButtonClicked != null)
                onAddAllButtonClicked(GetSelectedItem(), sender, e);

            this.Dispose();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cboDepartment_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if (cboDepartment.SelectedValue.ToString() != "")
            //{
            //    cboUnit.DisplayMember = "Value";
            //    cboUnit.ValueMember = "Key";
            //    cboUnit.DataSource = new BindingSource(Utility.VerifyDic(invSr.GetDeptUnitDic(Utility.UserDepartmentGroupID, cboDepartment.SelectedValue.ToString())), null);
            //}
            if (cboDepartment.SelectedValue != "")
            {
                cboUnit.DisplayMember = "Value";
                cboUnit.ValueMember = "Key";
                cboUnit.DataSource = new BindingSource(Utility.VerifyDic(invSr.GetDeptUnitDic(cboDepartmentGroup.SelectedValue.ToString(), cboDepartment.SelectedValue.ToString())), null);
            }
        }

        private void cboUnit_SelectedIndexChanged(object sender, EventArgs e)
        {
            //cboTransferStore.DisplayMember = "Value";
            //cboTransferStore.ValueMember = "Key";
            //cboTransferStore.DataSource = new BindingSource(invSr.GetWhAssDeptUnit(Utility.UserDepartmentGroupID, cboDepartment.SelectedValue.ToString(), cboUnit.SelectedValue.ToString()), null);
            cboTransferStore.DisplayMember = "Value";
            cboTransferStore.ValueMember = "Key";
            cboTransferStore.DataSource = new BindingSource(invSr.GetWhAssDeptUnit(cboDepartmentGroup.SelectedValue.ToString(), cboDepartment.SelectedValue.ToString(), cboUnit.SelectedValue.ToString()), null);
        }

        private void cboDepartmentType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboDepartmentType.SelectedValue != null)
            {
                cboDepartmentGroup.DisplayMember = "Value";
                cboDepartmentGroup.ValueMember = "Key";
                cboDepartmentGroup.DataSource = new BindingSource(invSr.GetDeptGroupDicByType(cboDepartmentType.SelectedValue.ToString()), null);
            }
        }

        private void cboDepartmentGroup_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboDepartmentGroup.SelectedValue != null)
            {
                cboDepartment.DisplayMember = "Value";
                cboDepartment.ValueMember = "Key";
                cboDepartment.DataSource = new BindingSource(invSr.GetDepartmentsetupDic(null, cboDepartmentGroup.SelectedValue.ToString()), null);
            }
        }

        private void cboTransferStore_SelectedIndexChanged(object sender, EventArgs e)
        {
            //PopulateDataToGrid(dgvRequisitionList, cboTransferStore.SelectedValue.ToString());
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            PopulateDataToGrid(dgvRequisitionList, cboTransferStore.SelectedValue.ToString());
        }
    }
}
