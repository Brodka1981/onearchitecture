using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using Aruba.Business.Infrastructure.Model.DTO.ServiceExpiry;
using Aruba.Workflow.Operator.Infrastructure.WFServiceExpiry;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFPostChannel : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void CanPostChannel_OK()
        {
            var parameter = new PostChannel()
            {
                ChannelType = "SMS",
                ProductCode = "SD",
                AN2CompanyId = "1",
                AN2ServiceType = "ExpiringServices",
                AN2NotificationTypeSingle = "ExpiringServices",
                AN2NotificationTypeMultiple = null,
                SendOnWeekDays = "MON-FRI",
                SendBetweenHours = "10:00-12:00",
                IsEnabled = false
            };

            var messageBrokerRequest = GetMessageBrokerRequest(parameter);

            var workflow = new WFPostChannel(messageBrokerRequest);

            workflow.Run();

            var result = workflow.Result;

            Assert.IsTrue(workflow.IsSuccess, "Workflow not success= {0}", workflow.GetErrorDescription());
        }
    }
}
