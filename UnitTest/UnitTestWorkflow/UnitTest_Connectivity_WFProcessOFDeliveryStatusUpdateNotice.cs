using Aruba.Workflow.Connectivity;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using DTO = Aruba.Business.DTO;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_Connectivity_WFProcessOFDeliveryStatusUpdateNotice : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFUnitTest_ActivationSuspendedNoticeWithIAV_OK()
        {
            var parameters = new DTO.OFDeliveryStatusUpdateNotice
            {
                NewStatus = "4", //ActivationSuspended
                OrderCodeOLO = "ARU_87067912", 
                StatusReasonCode = "D04",
                PinCode = "ARU9999",
                NewActivationAppointmentDay = new System.DateTime(2010, 10, 10)
            };

            var messageBrokerRequest = GetMessageBrokerRequest(parameters);

            var workflow = new WFProcessOFDeliveryStatusUpdateNotice(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void Test_WFUnitTest_ActivationCancelledNoticeWithIAV_OK()
        {
            var parameters = new DTO.OFDeliveryStatusUpdateNotice
            {
                NewStatus = "5", //Cancelled
                OrderCodeOLO = "ARU_87067912", 
                StatusReasonCode = "D12",
                PinCode = "ARU9999",
                NewActivationAppointmentDay = new System.DateTime(2010, 10, 10),
            };

            var messageBrokerRequest = GetMessageBrokerRequest(parameters);

            var workflow = new WFProcessOFDeliveryStatusUpdateNotice(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
