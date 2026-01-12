using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Aruba.Interfaces.DnsProvider;
using Aruba.Interfaces.DnsProvider.Entities;

namespace UnitTestInterface
{
    [TestClass]
    public class UnitTest_Interface_DnsProider : UnitTest_Interface_Base
    {
        private IDnsProvider GetProvider()
        {
            return DnsProviderFactory.CreateDnsProvider();
        }

        [TestMethod]
        public void Test_GetReverseDns()
        {
            var provider = GetProvider();

            var result = provider.GetReverseDns("10.254.1.1", new string[] { "host{3}-{2}-{1}-{0}.serverdedicati.aruba.it." });

            Assert.IsNotNull(result);
        }

        [TestMethod]
        public void Test_CheckReverseDns()
        {
            var provider = GetProvider();

            var result = provider.CheckReverseDns(new ReverseDnsRecord("10.254.1.1", new string[] { "pippo.com" }));
            var result2 = provider.CheckReverseDns(new ReverseDnsRecord("10.254.1.1", new string[] { "pippo.aruba.it", "pluto.aruba.it" }));
            var result3 = provider.CheckReverseDns(new ReverseDnsRecord("10.254.1.1", new string[] { "pippo.com", "pluto.com" }));

            Assert.IsNotNull(result);
        }

        [TestMethod]
        public void Test_SetReverseDns()
        {
            var provider = GetProvider();
            provider.SetReverseDns(new ReverseDnsRecord("10.254.1.1", new string[] { "pippo.com", "pluto.com" }));
        }

        [TestMethod]
        public void Test_ResetReverseDns()
        {
            var provider = GetProvider();
            provider.ResetReverseDns("10.254.1.1", new string[] { "host{3}-{2}-{1}-{0}.serverdedicati.aruba.it." });
        }
    }
}
