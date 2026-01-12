using System;

namespace Aruba.ImportTool.Importers.Excel
{
    public class SheetNotExistException : ImporterException
    {
        public SheetNotExistException(string sheetName)
            : base(String.Format("Sheet with name \"{0}\" does not exist", sheetName), null)
        {
            SheetName = sheetName;
        }

        public string SheetName { get; set; }
    }
}