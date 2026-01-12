using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.DcServices.MyDatacenter;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitTestWorkflow.MyDatacenter
{
    [TestClass]
    public class UnitTest_MyDC_BoxStorage_Provisioning : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFMyDatacenterBoxStorageProvisioning_OK()
        {
            // Create parameter to pass to workflow
            var param = new MyDatacenterBoxStorageProvisioningParameter() {
                NumMaxRecordsToProvisioning = 30,
                NumMaxRetryProvisioning = 30
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = MessageBrokerRequest.NewMessageBrokerRequest(param);

            string serialized = Aruba.JsonSerializer.ObjectToString(messageBrokerRequest);

            // Instantiate workflow
            var workflow = new WFMyDatacenterBoxStorageProvisioning(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void Test_WFMyDatacenterBoxStorageProvisioningCallbackEnqueuer_OK()
        {
            // Create parameter to pass to workflow
            //1st order fulfillment --> box storage activation flow 2nd step request enqueuing
            var param = new MyDatacenterBoxStorageProvisioningCallbackEnqueuerParameter() {
                ProvisioningType = Aruba.Business.DTO.Enums.DedicatedServerBoxStorageProvisioningType.FirstOrderFulfillment,
                CallbackRequestDto = new BoxStorageCBCallbackFirstOrderFulfillment {
                    Success = true,
                    ErrorCode = null,
                    ErrorMessage = null,
                    ServiceCode = "213123",
                    RequestId = "21",
                    ClassidraKey = "12323213",
                    ActivationDateUtc = DateTime.UtcNow,
                    ExpirationDateUtc = DateTime.UtcNow.AddMonths(1),
                    IPAddress = "127.0.0.1",
                    MaskSuffix = "24",
                    SizeCode    = "1",
                    SizeList = "[1,5,10,15]" //new List<int> { 1, 5, 10, 15 }
                }
                
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = MessageBrokerRequest.NewMessageBrokerRequest(param);

            string serialized = Aruba.JsonSerializer.ObjectToString(messageBrokerRequest);

            // Instantiate workflow
            var workflow = new WFMyDatacenterBoxStorageProvisioningCallbackEnqueuer(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void Test_WFMyDatacenterBoxStorageUsedSpaceHistory_OK()
        {
            // Create parameter to pass to workflow

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = MessageBrokerRequest.NewMessageBrokerRequest(true);

            string serialized = Aruba.JsonSerializer.ObjectToString(messageBrokerRequest);

            // Instantiate workflow
            var workflow = new WFMyDatacenterBoxStorageUsedSpaceHistory(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

    }
}
