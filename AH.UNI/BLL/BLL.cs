using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AH.UNI.BLL
{
   public class BLL
    {

        public string get(string jStr)
        {
            return new DAL.DAL().get(jStr);
        }
        public string set(string jStr)
        {
            return new DAL.DAL().set(jStr);
        }
    }
}
