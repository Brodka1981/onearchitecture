using Aruba.Interfaces.Connectivity.MessageNet;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitTestInterface
{
    [TestClass]
    public class UnitTest_Interface_Connectivity : UnitTest_Interface_Base
    {
        private IMessageNetServiceProvider GetProvider()
        {
            return MessageNetServiceProviderFactory.GetProvider();
        }

        [TestMethod]
        public void Test_GetUserInfo()
        {
            var provider = GetProvider();

            var result = provider.GetUserInfo("1011199");

            Assert.IsNotNull(result);
        }

        [TestMethod]
        public void Test_GetPortabilityDocuments()
        {
            var provider = GetProvider();

            var result = provider.GetPortabilityDocuments(userId: "1011199");

            Assert.IsNotNull(result);
        }

        [TestMethod]
        public void Test_GetPortabilityInfo()
        {
            var provider = GetProvider();

            var result1 = provider.GetPortabilityDocuments(userId: "1011199");
            Assert.IsNotNull(result1);

            var result = provider.GetPortabilityInfo(result1.ResponseContent.Documents.First().PortabilityId);
            Assert.IsNotNull(result);
        }

        [TestMethod]
        public void Test_GetCallHistoryReports()
        {
            var provider = GetProvider();

            var result = provider.GetCallHistoryReports("1011205");
            Assert.IsNotNull(result);
            Assert.IsNotNull(result.ResponseContent.Reports);
        }

        [TestMethod]
        public void Test_GetCallHistoryReport()
        {
            var provider = GetProvider();

            var result1 = provider.GetCallHistoryReports("1011205");
            Assert.IsNotNull(result1);
            Assert.IsNotNull(result1.ResponseContent.Reports);

            var report = result1.ResponseContent.Reports.First();
            var result = provider.GetCallHistoryReport(report.ReportId, report.UserId);
            Assert.IsNotNull(result);
            Assert.IsNotNull(result.CsvRows);
        }

        [TestMethod]
        public void Test_AddUserCredit()
        {
            var provider = GetProvider();

            const float RechargeAmountVat = 10.0f;
            const float VatRate = 1.22f;

            var userInfo = provider.GetUserInfo("1011205");
            var beforeCredit = userInfo.ResponseContent.Balance.BalanceNet;

            float rechargeAmountNet = (float)Math.Round(RechargeAmountVat / VatRate, 4);
            var apiResult = provider.AddUserCredit(userInfo.ResponseContent.UserId, rechargeAmountNet);
            apiResult.EnsureSuccess();
            var result = apiResult.ResponseContent;

            userInfo = provider.GetUserInfo("1011205");
            var afterCredit = userInfo.ResponseContent.Balance.BalanceNet;

            Assert.AreEqual(afterCredit, result.NewCredit / 100);
            Assert.AreEqual(beforeCredit + rechargeAmountNet, afterCredit);
        }

        [TestMethod]
        public void Test_DeleteUser()
        {
            var provider = GetProvider();

            var result = provider.DeleteUser("1011359");
            Assert.IsNotNull(result);
            Assert.IsTrue(result.IsSuccess);
        }

    }
}
