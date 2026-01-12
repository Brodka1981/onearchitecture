using BenchmarkDotNet.Running;
using System;

namespace BenchmarkTests
{
    class Program
    {
        static void Main(string[] args)
        {
            //BenchmarkRunner.Run<ExcelReaderBenchmarks>();
            //BenchmarkRunner.Run<OF_AB_CPE_Benchmarks>();

            //BenchmarkRunner.Run<CsvReaderBenchmarks>();
            BenchmarkRunner.Run<FW_Benchmarks>();

            Console.ReadLine();
        }
    }
}
