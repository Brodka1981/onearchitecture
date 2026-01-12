using System.IO;

namespace UnitTestWorkflow.PassiveInvoice.Shared
{
    internal static class TestDataHelper
    {
        public static byte[] GetFileContent(string fileName)
        {
            var path = Path.Combine("..\\..\\PassiveInvoice\\TestData", fileName);
            return File.ReadAllBytes(path);
        }
    }
}
