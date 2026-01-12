namespace ConsoleSslCertificateTest
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Test test = new Test();
            
            test.TestGenerate_Certificate_OKv2();
            //test.TestOpenSslCSR();
        }
    }
}
