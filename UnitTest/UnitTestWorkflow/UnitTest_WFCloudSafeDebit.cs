using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Aruba.Workflow.Cloud;
using Aruba.Business.DTO;
using System.Collections.Generic;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFCloudSafeDebit : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void WFCloudSafeDebit_OK()
        {
            var request = new CloudSafeDebitRequest()
            {
                UserID = 2343,
                IsRefund = 0,
                Amount = new decimal(1.5),
                Notes = "Unit test try"
            };

            var messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFCloudSafeDebit(messageBrokerRequest);

            string serialized = Aruba.JsonSerializer.ObjectToString(messageBrokerRequest);

            workflow.Run();

            Assert.IsTrue(workflow.IsSuccess);
        }

        [TestMethod]
        public void WFCloudSafeDebit_UserNotFound_KO()
        {
            var request = new CloudSafeDebitRequest()
            {
                UserID = 1000000,
                IsRefund = 0,
                Amount = new decimal(1.5),
                Notes = "Unit test try"
            };

            var messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFCloudSafeDebit(messageBrokerRequest);

            string serialized = Aruba.JsonSerializer.ObjectToString(messageBrokerRequest);

            workflow.Run();

            Assert.IsFalse(workflow.Result.Success);
        }

        [TestMethod]
        public void WFCloudSafeDebit_NoCredit_KO()
        {
            var request = new CloudSafeDebitRequest()
            {
                UserID = 21464,
                IsRefund = 0,
                Amount = new decimal(50),
                Notes = "Unit test try (not enough credit: trying to debit 50 euro)"
            };

            var messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFCloudSafeDebit(messageBrokerRequest);

            string serialized = Aruba.JsonSerializer.ObjectToString(messageBrokerRequest);

            workflow.Run();

            Assert.IsFalse(workflow.Result.Success);
            Assert.IsTrue(!string.IsNullOrEmpty(workflow.Result.Message));
        }

        [TestMethod]
        public void WFCloudSafeDebit_NoCredit_OK()
        {
            var request = new CloudSafeDebitRequest()
            {
                UserID = 20614,
                IsRefund = 1,
                Amount = new decimal(10),
                Notes = "Unit test try (forced debit (IsRefund=1): trying to debit 50 euro)"
            };

            var messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFCloudSafeDebit(messageBrokerRequest);

            string serialized = Aruba.JsonSerializer.ObjectToString(messageBrokerRequest);

            workflow.Run();

            Assert.IsTrue(workflow.Result.Success);
            Assert.IsTrue(string.IsNullOrEmpty(workflow.Result.Message));
        }
    }
}
