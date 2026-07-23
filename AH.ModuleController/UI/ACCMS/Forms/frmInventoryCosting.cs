using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AH.ModuleController.AccountsMSSR;
using AH.DUtility;


namespace AH.ModuleController.UI.ACCMS.Forms
{
    public partial class frmInventoryCosting : AH.Shared.UI.frmSmartFormStandard
    {
        AccountsMSSR.ACCMSWSClient accmSc = new AccountsMSSR.ACCMSWSClient();

        public frmInventoryCosting()
        {
            InitializeComponent();
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            int i = 0;
            txtmedicine.Text = "0";
            txtAccessories.Text = "0";
             List<Ledgers> objdr = accmSc.GetInventoryCosting(dteFDate.Value.ToString("dd/MM/yyyy"), dteFDate.Value.ToString("dd/MM/yyyy"),0).ToList();
             if (objdr.Count > 0)
             {
                  i = accmSc.SaveInventoryCosting(dteFDate.Value.ToString("dd/MM/yyyy"), dteFDate.Value.ToString("dd/MM/yyyy"));
             }
             //else
             //{
             //    MessageBox.Show("Already Saved");
             //    return;
             //}
            if (i==1)
            {
                int j = 0;
               List<Ledgers> objldr = accmSc.GetInventoryCosting(dteFDate.Value.ToString("dd/MM/yyyy"), dteFDate.Value.ToString("dd/MM/yyyy"),0).ToList();
               if (objldr.Count > 0)
               {
                   foreach (Ledgers ldr in objldr)
                   {
                       if (j == 0)
                       {
                           txtmedicine.Text = Math.Abs(ldr.dblopeningBalance).ToString();
                       }
                       else
                       {
                           txtAccessories.Text = Math.Abs(ldr.dblopeningBalance).ToString();
                       }
                       j = j + 1;
                   }
               }

            }



            
        }


        private VoucherTransaction PopulateInventoryVc()
        {

            VoucherTransaction objVt = new VoucherTransaction();
            EntryParameter ep = new EntryParameter();
            ep.EntryBy = Utility.UserId;
            ep.CompanyID = Utility.CompanyID;
            ep.LocationID = Utility.LocationID;
            ep.MachineID = Utility.MachineID;
            objVt.EntryParameter = ep;
            return objVt;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                short i=0;

                var strResponse = MessageBox.Show("Do You  want to Save?", "Save Button", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (strResponse == DialogResult.Yes)
                {

                    VoucherTransaction objFxd = this.PopulateInventoryVc();
                    for (int j = 0; j < 2; j++)
                    {
                        if (j == 0)
                        {
                            if (txtmedicine.Text != "0")
                            {
                                i = accmSc.SaveVoucherIntegretedCosting("Medicine", Convert.ToDouble(txtmedicine.Text), 3, dteFDate.Value.ToString("dd/MM/yyyy"), "0000385", "0000019", "", 9, objFxd);
                            }
                        }
                        else
                        {
                            if (txtAccessories.Text != "0")
                            {
                                i = accmSc.SaveVoucherIntegretedCosting("Accessories", Convert.ToDouble(txtAccessories.Text), 3, dteFDate.Value.ToString("dd/MM/yyyy"), "0000020", "0000796", "", 9, objFxd);
                            }
                        }

                    }
                    if (i == 0)
                    {
                        MessageBox.Show(Utility.InsertMsg, Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    else if (i > 0)
                    {
                        MessageBox.Show(Utility.InsertMsg, Utility.MessageSuccessCaption, MessageBoxButtons.OK, MessageBoxIcon.Information);
                        btnNew.PerformClick();
                        //LoadListView();

                    }
                }
            }

            //catch (System.ServiceModel.CommunicationException commp)
            //{
            //    MessageBox.Show(Utility.CommunicationErrorMsg, Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //}
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), Utility.MessageCaptionMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }














    }
}
