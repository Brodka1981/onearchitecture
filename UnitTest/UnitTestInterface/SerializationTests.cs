using Microsoft.VisualStudio.TestTools.UnitTesting;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitTestInterface
{
    [TestClass]
    public class SerializationTests
    {
        [TestMethod]
        public void Serialization() 
        {
            var myObj = new Aruba.Interfaces.Helpers.Classidra.RequestModels.BoxStorage.CreateBoxStorage()
            {
                AnagraphicID = 1,
                ArticleID = 2,
                CreationDateUTC = DateTime.Now,
                Duration_dd = 0,
                Duration_mm = 0,
                Duration_yy = 0,
                Login = "MyLogin",
                OrderDateUTC = DateTime.Now,
                OrderID = 1,
                RequestID = 1,
                ServiceID = "ziozio",
                Size = "zizi",
                SizeList = new List<int>() { 1,2,3 },
                Url ="myUrl"
            };

            string test = JsonConvert.SerializeObject(myObj);
            var testObj = JsonConvert.DeserializeObject<Aruba.Interfaces.Helpers.Classidra.RequestModels.BoxStorage.CreateBoxStorage>(test);
            Assert.IsTrue(!string.IsNullOrEmpty(test));
        }
    }
}
