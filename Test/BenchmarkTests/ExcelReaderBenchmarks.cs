using Aruba.Workflow.Connectivity.PassiveInvoice.Etl.Implementations;
using Aruba.Workflow.Connectivity.PassiveInvoice.Etl.Models;
using Aruba.Workflow.Connectivity.PassiveInvoice.Etl.Shared;
using BenchmarkDotNet.Attributes;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BenchmarkTests
{
    [MemoryDiagnoser(true)]
    public class ExcelReaderBenchmarks
    {
        private const string Column_ResourceId = "ID Risorsa";
        private const string Column_StartActivation = "Data Attivazione voce di fatturazione";
        private const string Column_EndActivation = "Data Cessazione voce di fatturazione";
        private const string Column_Subject = "Oggetto di fatturazione";
        private const string Column_Quantity = "Quantità";
        private const string Column_UnitPrice = "Importo (€)";

        private readonly byte[] buffer;
        private readonly List<string> columnNames;
        private readonly ExcelReader reader;

        public ExcelReaderBenchmarks()
        {
            columnNames = new List<string>
            {
                "Città",
                "Codice Ordine Operatore",
                "Codice ordine OF",
                Column_ResourceId,
                "Tipologia Servizio",
                "Data Attivazione del Servizio",
                Column_StartActivation,
                Column_EndActivation,
                "Data Cessazione del Servizio",
                "Tipologia apparato",
                "Vertical Operator",
                Column_Subject,
                "Tipo apparato",
                "Promozione",
                "Codice Progetto Speciale",
                "Cluster Promozione",
                Column_Quantity,
                Column_UnitPrice
            };

            buffer = File.ReadAllBytes(@"C:\Progetti\Aruba\zDocumenti e varie\FatturePerRiconciliazione\OF\OpenStream - CPE\ARU_2022104030_20220430.xlsx");
            reader = new ExcelReader(buffer, columnNames);
            reader.PrepareReader();
        }

        [Benchmark]
        public void Ctor()
        {
            var tmp = new ExcelReader(buffer, columnNames);
        }

        [Benchmark]
        public void PrepareReader()
        {
            reader.PrepareReader();
        }

        [Benchmark]
        public void ReadRow()
        {
            reader.ReadRow(5);
        }
    }
}
