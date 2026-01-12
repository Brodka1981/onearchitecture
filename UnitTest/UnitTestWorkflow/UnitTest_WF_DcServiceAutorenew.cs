using Aruba.Business.DTO;
using Aruba.Workflow.ArubaWF.DcServices.WFAutoRenewSD;
using Aruba.Workflow.Sms;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WF_DcServiceAutorenew : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void MakeAutorenew()
        {
            var makeDcServiceAutoRenewParameter = new MakeDcServiceAutoRenewParameter() {
                ServiceId = 38538,
                DurationRenew = 1,
                NextRenewDate = DateTime.Now.AddMonths(1),
                ServiceType = Aruba.Business.DTO.Enums.DcServiceType.DedicatedServer
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(makeDcServiceAutoRenewParameter);

            // Instantiate workflow 
            var workflow = new WFMakeDcServiceAutoRenew(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            var result = workflow.Result;

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void SchedulerAutorenew()
        {
            var schedulerDcServiceAutoRenewParameter = new SchedulerDcServiceAutoRenewParameter()
            {
                DaysBeforeExpire = 7,
                IsAsync = false
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(schedulerDcServiceAutoRenewParameter);

            // Instantiate workflow 
            var workflow = new WFSchedulerDcServiceAutoRenew(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            var result = workflow.Result;

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

    }
}
