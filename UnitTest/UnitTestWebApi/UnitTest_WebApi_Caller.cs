using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NTF = Aruba.WebApi.Client.Notifications;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_Caller
    {
        [TestMethod]
        public void TestParameter()
        {
            string stringValue = "Sample value";
            int intValue = 500;
            long longValue = 7000;
            decimal decValue = 400.22m;
            double dblValue = 400.22;
            DateTime dateValue = DateTime.Now;
            Guid guidValue = Guid.NewGuid();

            var par = new NTF.Parameter("VALORE", "ciao");
            var result = Newtonsoft.Json.JsonConvert.SerializeObject(par);
            Assert.IsNotNull(result);

            par = new NTF.Parameter("VALORE", stringValue);
            result = Newtonsoft.Json.JsonConvert.SerializeObject(par);
            Assert.IsNotNull(result);

            par = new NTF.Parameter("VALORE", intValue);
            result = Newtonsoft.Json.JsonConvert.SerializeObject(par);
            Assert.IsNotNull(result);

            par = new NTF.Parameter("VALORE", longValue);
            result = Newtonsoft.Json.JsonConvert.SerializeObject(par);
            Assert.IsNotNull(result);

            par = new NTF.Parameter("VALORE", decValue);
            result = Newtonsoft.Json.JsonConvert.SerializeObject(par);
            Assert.IsNotNull(result);

            par = new NTF.Parameter("VALORE", dblValue);
            result = Newtonsoft.Json.JsonConvert.SerializeObject(par);
            Assert.IsNotNull(result);

            par = new NTF.Parameter("VALORE", dateValue);
            result = Newtonsoft.Json.JsonConvert.SerializeObject(par);
            Assert.IsNotNull(result);

            par = new NTF.Parameter("VALORE", guidValue);
            result = Newtonsoft.Json.JsonConvert.SerializeObject(par);
            Assert.IsNotNull(result);
        }

        [TestMethod]
        public void TestArrayParameter()
        {
            var value = new[]
            {
                new
                {
                    DESCRIZIONE = "Art. 1",
                    SCADENZA = DateTime.Now.AddYears(1),
                    TOTALE = 500.22,
                    ID = Guid.NewGuid()
                },
                new
                {
                    DESCRIZIONE = "Art. 2",
                    SCADENZA = DateTime.Now.AddYears(2),
                    TOTALE = 1700.45,
                    ID = Guid.NewGuid()
                }
            };
            var par = new NTF.Parameter("DETTAGLI", value);

            var result = Newtonsoft.Json.JsonConvert.SerializeObject(par);
            Assert.IsNotNull(result);

            var obj = Newtonsoft.Json.JsonConvert.DeserializeObject(par.ParameterValue);
            Assert.IsNotNull(obj);
        }
    }
}
