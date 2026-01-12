using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Business.DTO;
using Aruba.Interfaces.Common;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Aruba.Workflow.DNS;
using Aruba.Business.DTO.ReverseDNS;
using Aruba.Workflow.DNS.ReverseDNS;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WF_ReverseDNS : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void SaveSetReverseDNS()
        {
            SetReverseDNSInternal setReverseDNSInternal = new SetReverseDNSInternal { IPAddress = "95.110.231.14", HostNames = new List<string>() { "host14-231-110-95.static.arubacloud.fr" } };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(setReverseDNSInternal);

            // Instantiate workflow
            var workflow = new WFSaveSetReverseDNS(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            var result = workflow.Result;

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void SaveReset()
        {
            ResetInternal resetInternal = new ResetInternal(new Reset() { IPAddresses = new List<string>(){ "95.110.231.16" } });

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(resetInternal);

            // Instantiate workflow
            var workflow = new WFSaveReset(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            var result = workflow.Result;

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void CheckReverseDnsQueues()
        {
            var checkReverseQueuesInternal = new CheckReverseQueuesInternal();

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(checkReverseQueuesInternal);

            // Instantiate workflow
            var workflow = new WFCheckReverseDnsQueues(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            var result = workflow.Result;

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}