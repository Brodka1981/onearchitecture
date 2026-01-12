using Aruba;
using Aruba.Business.DTO;
using Aruba.Business.DTO.Office365;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.Office365.Models;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem;
using Aruba.Workflow.Office365.Management;
using Aruba.Workflow.Office365.Schedulers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow
{
    /// <summary>
    /// Summary description for UnitTest_WFCreateOffice365
    /// </summary>
    [TestClass]
    public class UnitTest_WFCreateOffice365 : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void WFCreateOffice365_OK()
        {
            // Create parameter to pass to workflow
            var createOffice365 = new CreateOffice365Service()
            {
                CompanyCode = "Aruba",
                CustomerID = 0,
                Office365ServiceStatusID = 1,
                EmailAddress = "fake@fake.com",
                PrimaryDomainName = "fake.com"
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(createOffice365);
            //messageBrokerRequest.CompanyID = 4;
            //messageBrokerRequest.Login = "TestWFPostPriceList_OK";
            // Instantiate workflow
            var workflow = new WFCreateOffice365(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFProcessOffice365Orders_OK()
        {
            // Create parameter to pass to workflow
            var createOffice365 = new ProcessOffice365OrdersRequest()
            {
                NumberOfElements = 10,
                NumberOfChildInstances = 1
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(createOffice365);

            // Instantiate workflow
            var workflow = new WFProcessOffice365Orders(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFProcessOffice365Orders_ByServiceID_OK()
        {
            // Create parameter to pass to workflow
            var createOffice365 = new ProcessOffice365OrdersRequest()
            {
                NumberOfElements = 1,
                NumberOfChildInstances = 1,
                ServiceID = 2024931
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(createOffice365);

            // Instantiate workflow
            var workflow = new WFProcessOffice365Orders(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }


        [TestMethod]
        public void WFProcessActivatingOffice365Orders_ByServiceID_OK()
        {
            // Create parameter to pass to workflow
            var createOffice365 = new ProcessOffice365OrdersRequest()
            {
                NumberOfElements = 1,
                NumberOfChildInstances = 1,
                ServiceID = 2224814 //2225171//2225139 //2225139 //2222805 //2222507// 2216018 //2216017 // ////OK: 2215951 2215950 2215949 2215948 2215879
                //ACTIVATED: 2215947 2215949 2215879//2215776//2215814//2215830 //2215874//2215830//2215814//2215776 2215950
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(createOffice365);

            // Instantiate workflow
            var workflow = new WFProcessActivatingOffice365Orders(messageBrokerRequest);

            //var tecno = new TECHNO_SERV_ReadModelInterface(workflow.UserContext);
            //string refreshtoken = tecno.GetServicePasswordCerbero(CerberoServiceType.Office365, 999999999);
            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WWFSendAuthorizationOffice365Email_Test()
        {
            // Create parameter to pass to workflow
            var createOffice365 = new SendAuthorizationOffice365EmailInfo()
            {
                Username = "utenzamia@DEV10778200arubait000.onmicrosoft.com",
                Password = new SecureString("GIUNOPINO"),
                ServiceID = 2222676
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(createOffice365);

            // Instantiate workflow
            var workflow = new WFSendAuthorizationOffice365Email(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
        }

        [TestMethod]
        public void WFProcessOffice365ExpiredServices_OK()
        {
            // Create parameter to pass to workflow
            var createOffice365 = new ProcessOffice365OrdersRequest()
            {
                NumberOfElements = 100,
                NumberOfChildInstances = 1
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(createOffice365);

            // Instantiate workflow
            var workflow = new WFProcessOffice365ExpiredServices(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFActivateOffice365Service()
        {
            var service = new Office365Service() { ServiceID = 2215879/*2213359 2215874 2215776 2215077*/ /*354*/, Operator = "test" };

            var messageBrokerRequest = GetMessageBrokerRequest(service);
            var wfActivateOffice365Service = new WFActivateOffice365Service(messageBrokerRequest);

            wfActivateOffice365Service.Run();

            Assert.IsTrue(wfActivateOffice365Service.IsSuccess, "Workflow not success: {0}", wfActivateOffice365Service.GetErrorDescription());
        }

        [TestMethod]
        public void WFSuspendOffice365Service()
        {
            var service = new Office365Service() { ServiceID = 2215879/* 2213359 2215874 2215776*//*2213359*/, Operator = "test" };

            var messageBrokerRequest = GetMessageBrokerRequest(service);
            var wfSuspendOffice365Service = new WFSuspendOffice365Service(messageBrokerRequest);

            wfSuspendOffice365Service.Run();

            Assert.IsTrue(wfSuspendOffice365Service.IsSuccess, "Workflow not success: {0}", wfSuspendOffice365Service.GetErrorDescription());
        }

        [TestMethod]
        public void WFSetOffice365ServicesAsDeleted()
        {
            var service = new SetOffice365ServicesAsDeletedRequest() { };

            var messageBrokerRequest = GetMessageBrokerRequest(service);
            var wfSetOffice365ServicesAsDeleted = new WFSetOffice365ServicesAsDeleted(messageBrokerRequest);

            wfSetOffice365ServicesAsDeleted.Run();

            Assert.IsTrue(wfSetOffice365ServicesAsDeleted.IsSuccess, "Workflow not success: {0}", wfSetOffice365ServicesAsDeleted.GetErrorDescription());
        }

        [TestMethod]
        public void WFActivateOffice365Service_Async()
        {
            var sendEmailRequest = new SendActivationOffice365EmailInfo()
            {
                ServiceID = 258,
                Username = "testadmin@testprovisioningBus1.arubaoffice.it",
                Password = new SecureString()
                {
                    IsCrypted = true,
                    SecureData = "f88APofbj+95RW60f2NFDw=="
                },
            };

            var password = sendEmailRequest.Password.GetClearTextValue();

            var messageBrokerRequest = GetMessageBrokerRequest(sendEmailRequest);
            messageBrokerRequest.WorkflowClassAssembly = "Aruba.Workflow.Office365";
            messageBrokerRequest.WorkflowClassName = "Aruba.Workflow.Office365.Schedulers.WFSendActivationOffice365Email";

            var workflow = RuntimeAssemblyResolver.GetWorkflowObject(messageBrokerRequest);

            workflow.Run();

            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFSendActivationOffice365Email_OK()
        {
            // Create parameter to pass to workflow
            var request = new SendActivationOffice365EmailInfo() { ServiceID = 568, Username = "FakeUser", Password = new SecureString("FakePassword") };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(request);
            //messageBrokerRequest.CompanyID = 4;
            //messageBrokerRequest.Login = "TestWFPostPriceList_OK";
            // Instantiate workflow
            var workflow = new WFSendActivationOffice365Email(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFProcessChangeStatus_OK()
        {
            // Create parameter to pass to workflow
            var request = new ChangeOffice365Status()
            {
                ServiceID = 2221981,
                ServiceStatusID = (int)ServiceStatuses.Activating,
                MicrosoftUsername = "DEV10775375arubait000.onmicrosoft.com",
                Operator = "test"
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(request);

            // Instantiate workflow
            var workflow = new WFChangeOffice365ServiceStatus(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFCancelOffice365Order_OK()
        {
            // Create parameter to pass to workflow
            var parameter = new WFCancelOffice365OrdersRequest()
            {
                DaysFromOrder = 160
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(parameter);

            string serialized = Aruba.JsonSerializer.ObjectToString(messageBrokerRequest);

            // Instantiate workflow
            var workflow = new WFCancelOffice365Orders(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFCreateOffice365_ManualActivation()
        {
            // Create parameter to pass to workflow
            var changeStatus = new ChangeOffice365Status()
            {
                ServiceStatusID = 2,
                ServiceID = 267,
                Office365Password = new SecureString("123456Ab"),
                Office365Username = "admin_att_manuale@bennati.aruba365.it",
                MicrosoftUsername = "7420307arubait000_att_manuale.onmicrosoft.com",
                Operator = "test"
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(changeStatus);

            // Instantiate workflow
            var workflow = new WFChangeOffice365ServiceStatus(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            var result = workflow.Result;
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());

        }

    }
}
