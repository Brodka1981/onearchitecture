using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Interfaces.Cloud.XMLParameters;

namespace UnitTestInterface.Cloud.XML
{
    [TestClass]
    public class UnitTest_XMLParamenters
    {
        [TestMethod]
        public void Test_IPAddressCollection_OK()
        {
            StringCollection ips = new StringCollection();
            ips.Items = new List<string>();
            ips.Items.Add("127.0.0.1");
            ips.Items.Add("127.0.0.2");

            var xmlSerialized = ips.ToXml();
            Assert.IsNotNull(xmlSerialized);
            Assert.IsFalse(string.IsNullOrWhiteSpace(xmlSerialized));
        }

        [TestMethod]
        public void Test_UTF8_Serialization_OK()
        {
            StringCollection ips = new StringCollection();
            ips.Items = new List<string>();
            ips.Items.Add("€");            

            var xmlSerialized = ips.ToXml();
            Assert.IsNotNull(xmlSerialized);
            Assert.IsFalse(string.IsNullOrWhiteSpace(xmlSerialized));

            Assert.IsTrue(xmlSerialized.Contains("€"));
        }
    }
}
