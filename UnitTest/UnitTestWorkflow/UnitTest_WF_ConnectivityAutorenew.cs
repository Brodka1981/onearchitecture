using Aruba.Business.DTO;
using Aruba.Workflow.Connectivity;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WF_ConnectivityAutorenew : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void MakeAutorenew()
        {
            var makeConnectivityAutoRenewParameter = new MakeConnectivityAutoRenewParameter()
            {
                ServiceId = 2211757,
                NextRenewDate = DateTime.Now.AddMonths(1)
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(makeConnectivityAutoRenewParameter);

            // Instantiate workflow
            var workflow = new WFMakeConnectivityAutoRenew(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            var result = workflow.Result;

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void SchedulerAutorenew()
        {
            var schedulerDcServiceAutoRenewParameter = new SchedulerConnectivityAutoRenewParameter();

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(schedulerDcServiceAutoRenewParameter);

            // Instantiate workflow
            var workflow = new WFSchedulerConnectivityAutoRenew(messageBrokerRequest);
            workflow.OnExecuteWorkflow = param => new Aruba.MessageBrokerSystem.Entities.MessageBrokerResponse { Success = true, MessageId = 0 };

            // Run workflow
            workflow.Run();

            var result = workflow.Result;

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void SchedulerConnectivityAutoRenewAlertsAndActions()
        {
            var parameter = new SchedulerConnectivityAutoRenewAlertsAndActionsParameter()
            {
                Details = new System.Collections.Generic.List<SchedulerConnectivityAutoRenewAlertsAndActionsDetail>()
                {
                    //new SchedulerConnectivityAutoRenewAlertsAndActionsDetail()
                    //{
                    //    DaysFromExpire = -14,
                    //    ActionCode = null,
                    //    CustomerNotificationCode = "SDD_Avviso_Pagamento_Automatico"
                    //},
                    //new SchedulerConnectivityAutoRenewAlertsAndActionsDetail()
                    //{
                    //    DaysFromExpire = -5,
                    //    ActionCode = null,
                    //    CustomerNotificationCode = "Avviso_Pagamento_Automatico"
                    //},
                    //new SchedulerConnectivityAutoRenewAlertsAndActionsDetail()
                    //{
                    //    DaysFromExpire = 1,
                    //    ActionCode = null,
                    //    CustomerNotificationCode = "AutoPagKO_1"
                    //},
                    new SchedulerConnectivityAutoRenewAlertsAndActionsDetail()
                    {
                        DaysFromExpire = 5,
                        ActionCode = null,
                        CustomerNotificationCode = "AutoPagKO_2"
                    },
                    new SchedulerConnectivityAutoRenewAlertsAndActionsDetail()
                    {
                        DaysFromExpire = 10,
                        ActionCode = null,
                        CustomerNotificationCode = "AutoPagKO_2"
                    },
                    //new SchedulerConnectivityAutoRenewAlertsAndActionsDetail()
                    //{
                    //    DaysFromExpire = 15,
                    //    ActionCode = null,
                    //    CustomerNotificationCode = "AutoPagKO_3"
                    //},
                    //new SchedulerConnectivityAutoRenewAlertsAndActionsDetail()
                    //{
                    //    DaysFromExpire = 20,
                    //    ActionCode = null,
                    //    CustomerNotificationCode = "AutoPagKO_3"
                    //},
                    //new SchedulerConnectivityAutoRenewAlertsAndActionsDetail()
                    //{
                    //    DaysFromExpire = 25,
                    //    ActionCode = null,
                    //    CustomerNotificationCode = "AutoPagKO_3"
                    //},
                    //new SchedulerConnectivityAutoRenewAlertsAndActionsDetail()
                    //{
                    //    DaysFromExpire = 41,
                    //    ActionCode = "SUSPEND",
                    //    CustomerNotificationCode = "SospensioneLinea_1"
                    //},
                    //new SchedulerConnectivityAutoRenewAlertsAndActionsDetail()
                    //{
                    //    DaysFromExpire = 51,
                    //    ActionCode = "DEACTIVATE",
                    //    CustomerNotificationCode = null
                    //}
                }
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(parameter);
            var json = messageBrokerRequest.GetJson();

            // Instantiate workflow
            var workflow = new WFSchedulerConnectivityAutoRenewAlertsAndActions(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            var result = workflow.Result;

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void ProcessFiberCustomInstallationOrder()
        {
            var parameter = new ProcessFiberCustomInstallationOrderParameter()
            {

            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(parameter);
            var json = messageBrokerRequest.GetJson();

            // Instantiate workflow
            var workflow = new WFProcessFiberCustomInstallationOrder(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            var result = workflow.Result;

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void AddFiberServiceAddressSearch()
        {
            var parameter = new AddFiberServiceAddressSearchRequest()
            {
                Address = "VIA ABRAMO GIUSEPPE PARDO ROQUES",
                AddressNumber = "1",
                City = "PISA",
                EGONAddressNumberId = 380100173936935,
                IPAddress = "127.0.0.1",
                SearchResultSuccess = true,
                Login = "UT@aruba.it"
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(parameter);
            var json = messageBrokerRequest.GetJson();

            // Instantiate workflow
            var workflow = new WFAddFiberServiceAddressSearch(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            var result = workflow.Result;

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
