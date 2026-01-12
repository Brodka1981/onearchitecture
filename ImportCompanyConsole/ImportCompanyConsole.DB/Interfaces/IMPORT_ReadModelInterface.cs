using ImportCompanyConsole.DB.Commons;
using ImportCompanyConsole.DB.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportCompanyConsole.DB.Interfaces
{
    public class IMPORT_ReadModelInterface : ModelInterfaceBase
    {
        public int? BrandID { get; set; }
        public ArubaCommSysImportEntities dalCommSysImport = new ArubaCommSysImportEntities();

        public IMPORT_ReadModelInterface(int companyID, int? brandID)
            : base(companyID)
        {
            BrandID = brandID;
        }

        /// <summary>
        /// Get all user already imported in all previous import process
        /// </summary>
        /// <returns>List of all imported users for a company brand</returns>
        public IEnumerable<string> GetImportedUsers()
        {
            return dalCommSysImport.ImportLogs.Where(x => x.CompanyId == this.CompanyID &&
                                                          x.BrandId == this.BrandID &&
                                                          x.IsImported)
                                               .Select(x => x.Username);

        }
    }
}
