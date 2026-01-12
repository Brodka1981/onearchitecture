using Aruba.Business.DTO;
using Aruba.Workflow.ArubaWF.WFPayment;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFPostDeviceAutomaticPaymentsAuthorization : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFPostDeviceAutomaticPaymentsAuthorization_Ok()
        {            
            var parameters = new DeviceAutomaticPaymentsAuthorizationInternal
            {
                CerberoToken = "8c0efe65-73e5-444e-a03c-3d402e1d8b5a",// "ff2b33c6 -619e-40d6-8044-bbb3640bc203",
                CustomInfo = new[] {
                    "ServiceTypeNames=ServerDedicati",
                    "JoinCardService=5",
                    "DcServiceId=49039",
                    "DcServiceType=1",
                    "EnableDcServiceAutoRenew=True",
                    "FrequencyAutoRenewDuration=1"
                },
                DeviceId = 387,// 1907367,387
                DeviceType = Aruba.Business.DTO.Enums.DeviceType.Ingenico,// Aruba.Business.DTO.Enums.DeviceType.CreditCard,Ingenico
                ReturnUrl = "https://someurl",
                RiskAssessmentOperationId = null,
                ServiceType = Aruba.Business.DTO.Enums.ServiceType.CloudComputing,
                PARes = null,
                ReferenceTransaction = null,
                AuthenticationAmount = 1000                
            };

            var messageBrokerRequest = GetMessageBrokerRequest(parameters, "ARUBA", "10765984@aruba.it"); //10764102@aruba.it, 10765984@aruba.it
            var workflow = new WFPostDeviceAutomaticPaymentsAuthorization(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow success");
        }
    }
}