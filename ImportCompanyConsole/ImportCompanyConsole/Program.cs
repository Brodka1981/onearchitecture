using ImportCompanyConsole.Entities;
using ImportCompanyConsole.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportCompanyConsole
{
    class Program
    {
        static void Main(string[] args)
        {            
            var excelFile = Configurations.ExcelFile;
            var startRow = Configurations.StartRow;
            var endRow = Configurations.EndRow;

            //Log Start
            var startExecution = DateTime.Now;
            var startMessage = String.Format("Import starting at: {0}", startExecution.ToString("dd/MM/yyyy HH:mm:ss"));
            Console.WriteLine(startMessage);
            Logger.Write("----------------------------------------------------------------");
            Logger.Write(startMessage, null);

            //Import data
            var importFile = new ImportFile();
            importFile.LoadExcel(excelFile, startRow, endRow);

            //Log End
            var endExecution = DateTime.Now;
            var endMessage = String.Format("Import finished at: {0}\r\nElapsed Time: {1}", endExecution, (endExecution - startExecution).ToString(@"dd\.hh\:mm\:ss"));
            Logger.Write(endMessage, null);
            Logger.Write("----------------------------------------------------------------");
            Console.WriteLine(endMessage);
        }
    }
}
