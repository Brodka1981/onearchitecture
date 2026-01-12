using Aruba.Workflow.Cloud;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using DTO = Aruba.Business.DTO;

namespace UnitTestWorkflow.Cloud
{
    [TestClass]
    public class UnitTest_WFLowCreditNotifications : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFLowCreditNotifications_OK()
        {
            var dto = new DTO.LowCreditNotificationsSettings
            {
                DaysNumber = -2,
                PageSize = 100,
                NotificationType = "CreditExhaustion",
                NewsTemplates = "CreditExhaustion.AutorechargeNotEnabled.Templates",
                NewsTemplatesForAutorecharge = "CreditExhaustion.AutorechargeEnabled.Templates"
            };

            var messageBrokerRequest = GetMessageBrokerRequest(dto);
            var workflow = new WFLowCreditNotifications(messageBrokerRequest);
            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
            Assert.IsNotNull(workflow.Result.ProcessedUsers);
        }
    }
}
