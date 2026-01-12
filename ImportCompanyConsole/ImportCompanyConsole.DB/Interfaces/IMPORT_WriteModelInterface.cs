using ImportCompanyConsole.DB.Commons;
using ImportCompanyConsole.DB.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportCompanyConsole.DB.Interfaces
{
    public class IMPORT_WriteModelInterface : ModelInterfaceBase
    {
        public int? BrandID { get; set; }
        public ArubaCommSysImportEntities dalCommSysImport = new ArubaCommSysImportEntities();

        public IMPORT_WriteModelInterface(int companyID, int? brandID)
            : base(companyID)
        {
            BrandID = brandID;
        }

        /// <summary>
        /// Insert new log line in ImportLog table
        /// </summary>
        /// <param name="username">Processing user username</param>
        /// <param name="excelRow">Processing user excel row</param>
        /// <param name="isImported">Processing user status</param>
        /// <param name="message">Processing user error message</param>
        public void WriteImportLogLine(string actionCode, string username, int excelRow, bool isImported, string message)
        {
            var item = new ImportLog()
            {
                LogDate = DateTime.UtcNow,
                ActionCode = actionCode,
                CompanyId = (int)this.CompanyID,
                BrandId = (int)this.BrandID,
                Username = username,
                ExcelRow = excelRow,
                IsImported = isImported,
                Message = message
            };

            dalCommSysImport.ImportLogs.Add(item);
            dalCommSysImport.SaveChanges();
        }
    }
}
