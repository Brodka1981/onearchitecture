using Microsoft.VisualStudio.TestTools.UnitTesting;
using V1_DTO = Aruba.Business.Infrastructure.Model.DTO.Notification;
using V1_WF = Aruba.Workflow.Operator.Infrastructure.WFNotification;
using V2_DTO = Aruba.Business.Notifications.Model.DTO;
using V2_WF = Aruba.Workflow.Notifications.Sync;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFDeliveryDataSync : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void UnitTest_WFDeliveryDataSync_OK()
        {
            var wfParams = new V1_DTO.TakeDeliveryDataSnapshotParameters() { ItemsPerPage = 100 };
            var request = GetMessageBrokerRequest(wfParams, "Aruba", "admin-infrastructure@aruba.it");
            var workflow = new V1_WF.WFDeliveryDataSync(request);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void UnitTest_WFDeliveryDataSyncV2_OK()
        {
            //TODO: Mauro 18-02-2021
            var wfParams = new V2_DTO.TakeNotificationEventsSnapshotParameters() {  };
            var request = GetMessageBrokerRequest(wfParams, "Aruba", "admin-infrastructure@aruba.it");
            var workflow = new V2_WF.WFDeliveryDataSync(request);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
