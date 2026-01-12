using System;

namespace Aruba.ImportTool.Importers.Excel
{
    public class InvalidRecordDataException : ImporterException
    {
        public InvalidRecordDataException(string sheetName, int recordNumber)
            : base(String.Format("Invalid data found in sheet \"{0}\" in row number \"{1}\"", sheetName, recordNumber), null)
        {
            SheetName = sheetName;
            RecordNumber = recordNumber;
        }

        public string SheetName { get; set; }
        public int RecordNumber { get; set; }
    }
}