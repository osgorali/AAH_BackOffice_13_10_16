using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Linq;
using System.Globalization;
using System.Windows.Forms;
using AH.DUtility;
using AH.ModuleController.UNISR;
using AH.ModuleController.UI.UNI.Reports.Viewer;


namespace AH.ModuleController.UI.UNI.Forms
{
    public partial class frmConsumptionOfEmp : AH.Shared.UI.frmSmartFormStandard
    {
        WUNIClient invSr = new WUNIClient();
        public frmConsumptionOfEmp()
        {
            InitializeComponent();
        }

      

        private void txtEmpID_TextChanged(object sender, EventArgs e)
        {
            if (txtEmpID.TextLength == 4)
            {
                lblInfo.Visible = true;
                lblInfo.Text = "";
                HrEmployeeMaster oEmpMas = new HrEmployeeMaster();
                oEmpMas = invSr.GetEmpMaster(txtEmpID.Text);
                lblInfo.Text = oEmpMas.FirstName + ' ' + ',' + ' ' + oEmpMas.Department.DepartmentTitle.ToString() + ',' +
                    Environment.NewLine + oEmpMas.DepartmentUnit.UnitId.ToString() + ',' + oEmpMas.Designation.DesignationId.ToString();

                EmpInfo();
            }
            else if (txtEmpID.TextLength == 0)
            {
                lblInfo.Text = "";
            }
        }

      
        private void EmpInfo()
        {
            if (txtEmpID.Text.Length == 4)
            {
                //lblEmpInfo.Visible = true;
                //lblEmpInfo.Text = "";
                HrEmployeeMaster oEmpMas = new HrEmployeeMaster();
                oEmpMas = invSr.GetEmpMaster(txtEmpID.Text);
                //lblEmpInfo.Text = oEmpMas.FirstName + ' ' + ',' + ' ' + oEmpMas.Department.DepartmentTitle.ToString() + ',' +
                   // Environment.NewLine + oEmpMas.DepartmentUnit.UnitId.ToString() + ',' + oEmpMas.Designation.DesignationId.ToString();

                var data = invSr.GetConsumerEmpInfoUNI(txtEmpID.Text).ToList();
                var dt = (from f in data select new { Requisition = f.TR_ID, Reciept = f.TRR_ID, Item = f.PROD_NAME, Quantity = f.ISSUED_QUANTITY, Date = f.ISSUE_DATE, Is_consumed = f.IS_CONSUMED, Is_Emp_Rec = f.IS_REC_BY_EMP }).ToList();
                dgvEmpConsumpInfo.DataSource = dt.ToList();
            }
        }

    }
}
