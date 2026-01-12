using Aruba.Workflow.Connectivity.PassiveInvoice.Etl.Implementations;
using Aruba.Workflow.Connectivity.PassiveInvoice.Etl.Models;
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
    public class FW_Benchmarks
    {
        private readonly FWFatturaUnica etl;
        private readonly byte[] buffer;

        public FW_Benchmarks()
        {
            etl = new FWFatturaUnica(null);
            buffer = File.ReadAllBytes(@"C:\Progetti\Aruba\zDocumenti e varie\FatturePerRiconciliazione\FW\0.0.0.2.LA01705731.000WS00001371.01042022.IOL.WLS.001.CSV");
        }

        //[Benchmark]
        //public void Validate()
        //{
        //    etl.Validate(new ValidateModel
        //    {
        //        FileContent = buffer
        //    });

        [Benchmark]
        public void Parse()
        {
            etl.Parse(new ParseModel
            {
                FileContent = buffer
            });
        }
    }
}
