using Microsoft.VisualStudio.TestTools.UnitTesting;
using Aruba.Workflow.Cloud;
using DTO = Aruba.Business.DTO;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WF_SetCloudAutoRecharge : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void WFSetCloudAutoRecharge_Enable_OK()
        {
            var rq = new DTO.SetCloudAutoRechargeParameter
            {
                CloudComputingId = 285521,
                CreditThreshold = 55,
                CreditToRecharge = 5,
                DeviceId = 1913188,
                DeviceType = DTO.Enums.DeviceType.CreditCard,
                EnableAutoRecharge = true
			};

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(rq);

            // Instantiate workflow 
            var workflow = new WFSetCloudAutoRecharge(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

		[TestMethod]
		public void WFSetCloudAutoRecharge_Disable_OK()
		{
			var rq = new DTO.SetCloudAutoRechargeParameter
			{
				CloudComputingId = 285521,
				CreditThreshold = 55,
				CreditToRecharge = 5,
				DeviceId = 1913188,
				DeviceType = DTO.Enums.DeviceType.CreditCard,
				EnableAutoRecharge = false
			};

			// Incapsulate parameter in MessageBrokerRequest
			var messageBrokerRequest = GetMessageBrokerRequest(rq);

			// Instantiate workflow 
			var workflow = new WFSetCloudAutoRecharge(messageBrokerRequest);

			// Run workflow
			workflow.Run();

			// Test result
			Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
		}

	}
}
