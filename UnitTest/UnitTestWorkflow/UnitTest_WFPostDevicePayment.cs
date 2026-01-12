using Aruba.Business.DTO;
using Aruba.Workflow.ArubaWF.WFPayment;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using DTO = Aruba.Business.DTO;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFPostDevicePayment : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void TestWFPostDevicePayment_OK()
        {
            //DevicePaymentInternal request = PaymentReq_SDD();
            DevicePaymentInternal request = PaymentReq_Wallet(); //test con utente reseller

            //var messageBrokerRequest = GetMessageBrokerRequest(request, "ARUBA", "10770002@aruba.it");
            var messageBrokerRequest = GetMessageBrokerRequest(request, "ARUBA", "10852244@aruba.it"); //utente reseller
            messageBrokerRequest.UserContext.ProviderLogin = "PRSLSD-25460";
            messageBrokerRequest.UserContext.Provider = "CLOUD_RSCST";


            //// Instantiate workflow 
            var workflow = new WFPostDevicePayment(messageBrokerRequest);

            //// Run workflow
            workflow.Run();

            //// Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        private static DevicePaymentInternal PaymentReq_Wallet()
        {
            var request = new DevicePaymentInternal();
            request.CerberoToken = "eyJMb2dpbiI6IjEwODUyMjQ0QGFydWJhLml0IiwiQ2VyYmVyb1Rva2VuIjoiODdhODNmMmItODNiZC00YTU1LTk0ZDctMTMzOGNhZmFkZjNjLjdPNVpJMDNCdk94RUVaVkpva242WnBVV05RK1k1YjBtOFQxcGdVL1RJVjQ9IiwiQ29tcGFueUNvZGUiOiJBcnViYSIsIlByb3ZpZGVyIjoiQ0xPVURfUlNDU1QiLCJQcm92aWRlckxvZ2luIjoicHJzbHNkLTI1NDYwIiwiUmVxdWVzdEltcGVyc29uYXRpb25Mb2dpbiI6bnVsbH0=";
            request.OrderId = "MO14941081";
            request.DeviceID = 74;
            request.DeviceType = DTO.Enums.DeviceType.WalletArubaCloud;
            request.ServiceType = DTO.Enums.ServiceType.DedicatedServer;
            //request.CustomInfo = new string[]
            //{
            //    "JoinCardService=5",
            //    "dont_send_autorenew_enabled_email",
            //    "DcServiceId=50513",
            //    "DcServiceType=1",
            //    "EnableDcServiceAutoRenew=true",
            //    "FrequencyAutoRenewDuration=1"
            //};
            return request;
        }

        private static DevicePaymentInternal PaymentReq_SDD()
        {
            var request = new DevicePaymentInternal();
            request.CerberoToken = "8bbb677b-7119-4871-a800-c71d3d7ea3c6.6fTrKdrUNtB5bl6gzu3tFyZFbBY6UxrBjRPfZlNB8IQ=";
            request.OrderId = "89251381";
            request.DeviceID = 2272;
            request.DeviceType = DTO.Enums.DeviceType.Sdd;
            request.ServiceType = DTO.Enums.ServiceType.DedicatedServer;
            request.CustomInfo = new string[]
            {
                "JoinCardService=5",
                "dont_send_autorenew_enabled_email",
                "DcServiceId=50513",
                "DcServiceType=1",
                "EnableDcServiceAutoRenew=true",
                "FrequencyAutoRenewDuration=1"
            };
            return request;
        }
    }
}