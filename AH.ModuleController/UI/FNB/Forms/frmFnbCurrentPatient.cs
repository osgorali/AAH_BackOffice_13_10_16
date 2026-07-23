using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AH.ModuleController.FNBSR;
using AH.DUtility;
using System.Globalization;



namespace AH.ModuleController.UI.FNB.Forms
{
    public partial class frmFnbCurrentPatient : AH.Shared.UI.frmSmartFormStandard
    {

        FNBSR.FNBWSClient fnbs = new FNBSR.FNBWSClient();

        public delegate void AddAllClick(List<InPatient > items, object sender, EventArgs e);
        public AddAllClick onAddAllButtonClicked;
        List<InPatient> inpat;
        public frmFnbCurrentPatient()
        {
            InitializeComponent();
        }

        private void GetPatient()
        {
            int i, j=0;
            //InPatient objPat = fnbs.GetAdmittedPatient("0");
            inpat = fnbs.GetAdmittedAllPatList("0","").ToList();
            if(inpat.Count > 0)
            {
                i =   Convert.ToInt16(inpat.Count());
                DG.Rows.Add(i);
                foreach(InPatient pat in inpat)
                {
                    
                    DG.Rows[j].Cells[0].Value = pat.RegistrationNo;
                    DG.Rows[j].Cells[1].Value  = pat.Name;
                    DG.Rows[j].Cells[2].Value = pat.prms.RoomTitle;
                    DG.Rows[j].Cells[3].Value = pat.prms.BedTitle;
                    DG.Rows[j].Cells[4].Value = pat.CellPhone;
                    DG.Rows[j].Cells[5].Value = pat.Department.DepartmentUnitHead;
                    
                    if (j % 2 == 0)
                    {
                        DG.Rows[j].DefaultCellStyle.BackColor = Color.Beige ;
                    }
                    else
                    {
                        DG.Rows[j].DefaultCellStyle.BackColor = Color.White;
                    }
                    j = j + 1;
                }
            }



        }


        private void SearchListViewCode(IEnumerable<InPatient> tests, string searchString = "")
        {
            IEnumerable<InPatient> query;

            if (lblSearch.Text.ToString().Substring(0,1) =="A")
            {

             query = tests.Where(x => x.RegistrationNo.ToUpper().Trim().Contains(searchString.ToUpper().Trim()));
            }
            else if (lblSearch.Text.ToString().Substring(0, 1) == "N")
            {
                query = tests.Where(x => x.Name.Trim().Contains(searchString.Trim()));
            }
            else if (lblSearch.Text.ToString().Substring(0, 1) == "R")
            {
                query = tests.Where(x => x.prms.RoomTitle.Trim().Contains(searchString.Trim()));
            }
            else if (lblSearch.Text.ToString().Substring(0, 1) == "B")
            {
                query = tests.Where(x => x.prms.BedTitle.Trim().Contains(searchString.Trim()));
            }
            else if (lblSearch.Text.ToString().Substring(0, 1) == "D")
            {
                query = tests.Where(x => x.Department.DepartmentUnitHead.Trim().Contains(searchString.Trim()));
            }
            else if (lblSearch.Text.ToString().Substring(0, 1) == "C")
            {
                query = tests.Where(x => x.CellPhone.Trim().Contains(searchString.Trim()));
            }
            else
                
            {
                query = tests.Where(x => x.prms.BedTitle.Trim().Contains(searchString.Trim()));
            }


            DG.Rows.Clear();
            int i = 0;
            int j = 0;
            j = query.Count();
            if (j > 0)
            {


                DG.Rows.Add(j);
                foreach (InPatient ObjIo in query)
                {

                    DG.Rows[i].Cells[0].Value = ObjIo.RegistrationNo;
                    DG.Rows[i].Cells[1].Value = ObjIo.Name;
                    DG.Rows[i].Cells[2].Value = ObjIo.prms.RoomTitle;
                    DG.Rows[i].Cells[3].Value = ObjIo.prms.BedTitle;
                    DG.Rows[i].Cells[4].Value = ObjIo.CellPhone;
                    DG.Rows[i].Cells[5].Value = ObjIo.Department.DepartmentUnitHead;
                    if (i % 2 == 0)
                    {
                        DG.Rows[i].DefaultCellStyle.BackColor = Color.Beige;
                    }
                    else
                    {
                        DG.Rows[i].DefaultCellStyle.BackColor = Color.White;
                    }
                  
                  
                    i = i + 1;
                }
            }
        }

        private void frmCurrentPatient_Load(object sender, EventArgs e)
        {
            GetPatient();
        }

        private List<InPatient> GetSelectedItem()
        {
            List<InPatient> items = new List<InPatient>();
            InPatient itm = new InPatient();
            itm.RegistrationNo = DG.CurrentRow.Cells[0].Value.ToString();
            itm.Name = DG.CurrentRow.Cells[1].Value.ToString();
            items.Add(itm);
            return items;
        }

        private void DG_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {

           
        }

        private void txtSearch_KeyUp(object sender, KeyEventArgs e)
        {

            SearchListViewCode(inpat, txtSearch.Text);
           
        }

        private void DG_DoubleClick(object sender, EventArgs e)
        {
            if (onAddAllButtonClicked != null)
                onAddAllButtonClicked(GetSelectedItem(), sender, e);
            this.Dispose();
        }

        private void pnlTop_Paint(object sender, PaintEventArgs e)
        {

        }

        private void DG_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void DG_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.ColumnIndex==0)
            {
                lblSearch.Text = "Admission No:";
            }
            else if (e.ColumnIndex==1)
            {
                lblSearch.Text = "Name:";
            }
            else if (e.ColumnIndex == 2)
            {
                lblSearch.Text = "Room Title:";
            }
            else if (e.ColumnIndex == 4)
            {
                lblSearch.Text = "Cell No:";
            }
            else if (e.ColumnIndex == 5)
            {
                lblSearch.Text = "Doctors Name:";
            }

            else 
            {
                lblSearch.Text = "Bed Title:";
            }
            txtSearch.Focus();

        }













    }
}
