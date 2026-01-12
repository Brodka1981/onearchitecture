using Aruba.Business.DTO;
using Aruba.Workflow.Office365.Management;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace UnitTestWorkflow
{
    /// <summary>
    /// Summary description for UnitTest_WFCreateOffice365
    /// </summary>
    [TestClass]
    public class UnitTest_WFChangeOffice365MicrosoftData : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void WF_ChangeOffice365MicrosoftData()
        {
            var randomData = new Random().Next(1, int.MaxValue);
            // Create parameter to pass to workflow
            var changeOffice365MicrosoftData = new ChangeOffice365MicrosoftData()
            {
                //ServiceID = 2622,
                //ArubaAdminPartnerCenterCustomerUserId = null,
                //ArubaAdminUserName = "admin@DEV5219201arubait001.onmicrosoft.com",
                //CustomerAdminPartnerCenterCustomerUserId = null,
                //CustomerAdminUserName = "admin@bo-go.it",
                //PartnerCenterCustomerId = null,
                //PartnerCenterCustomerPrimaryDomainName = "DEV5219201arubait001.onmicrosoft.com",
                //PrimaryDomainName = "bo-go.it",
                //SubscriptionId = "",
                //ResetRecordTXT = false,
                //Operator = "Test-" + randomData,
                //DomainConfigurationTypeId = (int)Aruba.Business.DTO.Enums.Office365DomainTypes.Second_Level_Custom_Aruba_External_Dns


                ServiceID = 5053,
                ArubaAdminPartnerCenterCustomerUserId = null,
                ArubaAdminUserName = "admin@TEST7173823arubait039.onmicrosoft.com",
                CustomerAdminPartnerCenterCustomerUserId = null,
                CustomerAdminUserName = "admin@test1provisioning001.arubaoffice.it",
                PartnerCenterCustomerId = null,
                PartnerCenterCustomerPrimaryDomainName = "TEST7173823arubait039.onmicrosoft.com",
                PrimaryDomainName = "arubaprova99.eu",
                SubscriptionId = "",
                ResetRecordTXT = false,
                Operator = "Test-" + randomData,
                DomainConfigurationTypeId = (int)Aruba.Business.ReadModel.Enums.Office365DomainTypes.Second_Level_Custom_Aruba,
                Login = "7173823@aruba.it"

            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(changeOffice365MicrosoftData);

            // Instantiate workflow 
            var workflow = new WFChangeOffice365MicrosoftData(messageBrokerRequest);
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}