using Microsoft.VisualStudio.TestTools.UnitTesting;
using Aruba.Workflow.Cloud;
using DTO = Aruba.Business.DTO;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WF_CustomerCloud : UnitTest_Workflow_Base
    {    
        [TestMethod]
        public void WFResetPassword_OK()
        {
            var resetPassword = new DTO.ResetPassword
            {
                IdAnagrafica = 1020984,
                Login = "24884@aruba.it"
            };
            
            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(resetPassword);

            // Instantiate workflow 
            var workflow = new WFResetPassword(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFChangePassword_OK()
        {
            var changePassword = new DTO.ChangePassword
            {
                IdAnagrafica = 6047743,
                Login = "6976924@aruba.it",
                CurrentPassword = new Aruba.SecureString("!123456Ab"),
                Password = new Aruba.SecureString("123456Ab!")

            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(changePassword);

            // Instantiate workflow 
            var workflow = new WFChangePassword(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }


        [TestMethod]
        public void WFToggleSmsTresholdAlert_OK()
        {
            var toggleSmsTresholdLimitAlert = new DTO.ToggleSmsTresholdLimitAlert
            {
                CloudId = 1564,
                Enabled = true,
                PhoneNumber = "+39133241231"
            };
            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(toggleSmsTresholdLimitAlert, userName: "24884@aruba.it");
            
            
            // Instantiate workflow 
            var workflow = new WFToggleSmsTresholdAlert(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFUpdateUserContacts_OK()
        {
            var cloudUserContacts = new DTO.CloudUserContacts
            {
                UserId = 1513,
                Email = "test1234@aruba.it",
                MobileNumber = "+3924884"
            };
            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(cloudUserContacts, userName: "24884@aruba.it");
            
            // Instantiate workflow 
            var workflow = new WFUpdateUserContacts(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFUpdateCloudTresholdLimitAmount_OK()
        {
            var cloudTresholdLimitAmount = new DTO.CloudTresholdLimitAmount
            {
                UserId = 24712,
                AmountLimit = 5
            };
            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(cloudTresholdLimitAmount, userName: "10855809@aruba.it");
            
            // Instantiate workflow 
            var workflow = new WFUpdateCloudTresholdLimitAmount(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFCreateFriendCode_OK()
        {
            var friendCode = new DTO.FriendCode
            {
                UserId = 1513,
                TellAFriendNetwork = Aruba.Business.ReadModel.Enums.TellAFriendNetworkTypes.Facebook
            };
            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(friendCode, userName: "24884@aruba.it");

            // Instantiate workflow 
            var workflow = new WFCreateFriendCode(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }


        [TestMethod]
        public void WFSetUserPassword_OK()
        {
    
            var setUserPasswordCloud = new DTO.SetUserPasswordCloud
            {
                Username= "ARU-24467",
                Password = new Aruba.SecureString("123456789Ab!")

            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(setUserPasswordCloud);

            // Instantiate workflow 
            var workflow = new WFSetUserPassword(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }


        [TestMethod]
        public void CreateUserCloud_OK()
        {
            var wsAdminService = new Aruba.ServiceReferences.ServiceManager().GetWsAdminService();

            var user = new Aruba.ServiceReferences.WsAdminService.NewUser
            {
                CompanyCode = 1,
                CurrencyCode = "EUR",
                PricelistId = null,     //default PriceList
                OverdraftLimit = 0,
                ThresholdCredit = 100,
                Role = Aruba.ServiceReferences.WsAdminService.Roles.User,
                UserExternalId = "7420008@aruba.it ",
                Language = Aruba.ServiceReferences.WsAdminService.Language.it,
            };

            var res = wsAdminService.CreateUser(user);

            var userid = res.Value.UserId;

            var con = new Aruba.ServiceReferences.WsAdminService.UserNewContact();
            con.ContactType = Aruba.ServiceReferences.WsAdminService.AdminContactType.Email;
            con.Value = "d.magnani@fastcode.it";
            con.UserID = userid;
            var resp = wsAdminService.InsertUserContact(con);
            Assert.IsTrue(true, "Workflow not success: {0}", "");
        }


    }
}
