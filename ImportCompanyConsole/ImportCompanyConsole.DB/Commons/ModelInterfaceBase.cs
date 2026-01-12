using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportCompanyConsole.DB.Commons
{
    public abstract class ModelInterfaceBase
    {
        public int? CompanyID { get; private set; }
        
        public ModelInterfaceBase(int? companyID)
        {
            CompanyID = companyID;
        }
    }
}
