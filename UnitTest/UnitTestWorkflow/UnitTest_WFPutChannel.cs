using Aruba.Business.Infrastructure.Model.DTO.ServiceExpiry;
using Aruba.Workflow.Operator.Infrastructure.WFServiceExpiry;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFPutChannel : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void CanPutChannel_OK()
        {
            var parameter = new PutChannel()
            {
                ChannelType = "SMS",
                ProductCode = "SD",
                AN2CompanyId = "1",
                AN2ServiceType = "ExpiringServices",
                AN2NotificationTypeSingle = "ExpiringServices",
                AN2NotificationTypeMultiple = null,
                SendOnWeekDays = "MON-FRI",
                SendBetweenHours = "10:00-11:00",
                IsEnabled = false
            };

            var messageBrokerRequest = GetMessageBrokerRequest(parameter);

            var workflow = new WFPutChannel(messageBrokerRequest);

            workflow.Run();

            var result = workflow.Result;

            Assert.IsTrue(workflow.IsSuccess, "Workflow not success= {0}", workflow.GetErrorDescription());
        }
    }
}
