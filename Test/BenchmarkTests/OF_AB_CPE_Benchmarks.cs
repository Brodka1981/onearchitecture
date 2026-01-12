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
    public class OF_AB_CPE_Benchmarks
    {
        private readonly OFOpenStreamABCPE etl;
        private readonly byte[] buffer;

        public OF_AB_CPE_Benchmarks()
        {
            etl = new OFOpenStreamABCPE(null);
            buffer = File.ReadAllBytes(@"C:\Progetti\Aruba\zDocumenti e varie\FatturePerRiconciliazione\OF\OpenStream - CPE\ARU_2022104030_20220430.xlsx");
        }

        [Benchmark]
        public void Validate()
        {
            etl.Validate(new ValidateModel
            {
                FileContent = buffer
            });
        }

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
