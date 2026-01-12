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
    public class CsvReaderBenchmarks
    {
        private const string Column_ResourceId = "ID E2E";
        private const string Column_StartActivation = "Da";
        private const string Column_EndActivation = "A";
        private const string Column_Subject = "Descrizione";
        private const string Column_UnitPrice = "Importo";

        private readonly byte[] buffer;
        private readonly List<string> columnNames;
        private readonly CsvReader reader;

        public CsvReaderBenchmarks()
        {
            columnNames = new List<string>
            {
                "Numero Fattura",
                "ID Logico",
                Column_ResourceId,
                "Codice Protocollo",
                "Codice Riga Ordine",
                "Codice Componente",
                "C/O Sede",
                "Sede A",
                "Sede B",
                "Sezione",
                Column_Subject,
                Column_StartActivation,
                Column_EndActivation,
                "Tipologia Spesa",
                Column_UnitPrice,
                "ID Macro Area",
                "Descrizione Macro Area",
                "Tipo Area",
                "Numero Clienti extra MCC",
                "Numero Clienti extra area LD",
                "Data attivazione linea",
                "ID Richiesta OLO"
            };

            buffer = File.ReadAllBytes(@"C:\Progetti\Aruba\zDocumenti e varie\FatturePerRiconciliazione\FW\0.0.0.2.LA01705731.000WS00001371.01042022.IOL.WLS.001.CSV");
            reader = new CsvReader(buffer, columnNames);
            reader.PrepareReader();
        }

        [Benchmark]
        public void Ctor()
        {
            var tmp = new CsvReader(buffer, columnNames);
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
