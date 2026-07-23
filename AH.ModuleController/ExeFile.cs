using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AH.ModuleController
{
   



    class ExeFile
    {
        public static bool Fire(string File)
        {
            try
            {
                if (File == "MedicalPart")
                    Process.Start("\\\\HIS-MAIN\\ClientMedicalPart\\AAH-MedicalPart.application");
                if (File == "Backoffice")
                    Process.Start("\\\\HIS-MAIN\\ClientSetupBackOffice\\AAH_BACKOFFICE.application");
                if (File == "HRM")
                    Process.Start("\\\\HIS-MAIN\\ClientSetupHRM\\AAH-HRM.application");
                if (File == "MIS")
                    Process.Start("\\\\HIS-MAIN\\ERP MIS\\AH-MIS.application");
                if (File == "INVMS")
                    Process.Start("\\\\HIS-MAIN\\ClientSetupBackOffice\\Inventory\\AAH_INVMS.application");
                if (File == "PHRMS")
                    Process.Start("\\\\HIS-MAIN\\ClientSetupBackOffice\\Pharmacy\\AAH_PHRMS.application");
                if (File == "FNBMS")
                    
                         Process.Start("\\\\HIS-MAIN\\ClientSetupBackOffice\\Fnbms_Latest\\AAH_FNBMS_LATEST.application");
                   // Process.Start("\\\\HIS-MAIN\\ClientSetupBackOffice\\Fnbms\\AAH_FNBMS.application");
                if (File == "GIFT")
                    Process.Start("\\\\HIS-MAIN\\ClientSetupBackOffice\\Gift\\AAH_GIFT.application");
                if (File == "ADMS")
                    Process.Start("\\\\HIS-MAIN\\ClientSetupBackOffice\\DepartmentalActivities\\AAH_ADMS.application");
                if (File == "ATMS")
                    Process.Start("\\\\HIS-MAIN\\ClientSetupBackOffice\\FixedAssets\\AAH_FA.application");
                if (File == "MRD")
                    Process.Start("\\\\HIS-MAIN\\ClientSetupBackOffice\\MRD\\AH-MRD.application");
                if (File == "EP")
                    Process.Start("\\\\HIS-MAIN\\ClientSetupBackOffice\\EP\\AAH_EP.application");
                if (File == "OT")
                    Process.Start("\\\\HIS-MAIN\\ClientMedicalPart\\OT\\AAH-OT.application");
                if (File == "ACMS")
                    Process.Start("\\\\HIS-MAIN\\ClientMedicalPart\\ACMS\\AAH-ACMS.application");
                if (File == "EMS")
                    Process.Start("\\\\HIS-MAIN\\ClientSetupBackOffice\\TMSH\\AAH-TMSH.application");
                if (File == "BB")
                    Process.Start("\\\\HIS-MAIN\\ClientSetupBackOffice\\BB\\AAH-BB.application");
                if (File == "OPD")
                    Process.Start("\\\\HIS-MAIN\\ClientMedicalPart\\OPD\\AAH-OPD.application");
                if (File == "APMS")
                    Process.Start("\\\\HIS-MAIN\\ClientMedicalPart\\APMS\\AAH-APMS.application");
                if (File == "PRMS")
                    Process.Start("\\\\HIS-MAIN\\ClientMedicalPart\\PRMS\\AAH-PRMS.application");
                if (File == "OPTICS")
                    Process.Start("\\\\HIS-MAIN\\ClientSetupBackOffice\\OpticalShop\\AAH-Optics.application");
               
                if (File == "VACCINMS")
                    Process.Start("\\\\HIS-MAIN\\ClientSetupBackOffice\\Vaccination\\AAH_VACCINATION.application");
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        private static string GetPath(string file)
        {
            string path = Environment.CurrentDirectory + "\\" + file;
            if (!File.Exists(path))
                return "Path Not Found";
            using (StreamReader streamReader = new StreamReader(path))
                return streamReader.ReadLine();
        }
    }
    }

