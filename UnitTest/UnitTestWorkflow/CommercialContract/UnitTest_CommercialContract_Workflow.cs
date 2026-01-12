using System;
using System.Linq;
using System.Text;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Aruba.MessageBrokerSystem.Entities;
using Aruba.Business.DTO.SslCertificate;
using Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate;

using Aruba.Business.DTO.Enums;
using System.Collections.Generic;
using System.Net.Http;
using Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.ServiceWrapper;
using Aruba.Business.DTO;
using Aruba.Workflow.ArubaWF.DcServices.WFOrder;
using Aruba.Workflow.Operator;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_CommercialContract_Workflow : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void WFAutoRenewCommercialContracts_OK()
        {
            // Create parameter to pass to workflow
            var request = new WFAutoRenewOrdersCommercialContracts_Request();

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(request);

            string serialized = Aruba.JsonSerializer.ObjectToString(messageBrokerRequest);
            //{"IsAsync":false,"MessageId":null,"ParentMessageId":null,"WorkflowClassAssembly":null,"WorkflowClassName":null,"QueueConfigName":null,"WorkflowParameters":[{"Name":"WFAutoSetPayedCommercialContracts_Request","Value":{"$type":"Aruba.Business.DTO.WFAutoSetPayedCommercialContracts_Request, Aruba.Business.DTO"}}],"ReferenceId":null,"ReferenceValue":null,"ClientIP":"127.0.0.1","AppName":"Unit Test","SessionID":"57665805-cf3d-4299-be4c-00d99caa3efc","RequestID":"f5b6b37c-5dcf-404e-bdc0-5d459557339a","Controller":null,"Action":null,"Version":"0.1.23","UserContext":{"UserID":49,"UserName":"admin-cart@aruba.it","UserStatus":1,"SubjectID":1,"SubjectCode":"ARUBA","SubjectTypeID":2,"SubjectType":2,"SubjectStatusID":1,"CompanyID":1,"CompanyCode":"ARUBA","CompanyTypeID":2,"CompanyType":2,"CompanyStatusID":1,"CompanyCompatibilityLevelId":2,"CompanyCompatibilityLevel":2,"CompanyCerberoCompanyId":1,"ParentCompanyBrandID":0,"ParentCompanyBrandCode":"PLATFORM","IDAnagraficaTechnorail":null,"IDLoginTechnorail":null,"UseCache":false},"Login":"admin-cart@aruba.it","CompanyID":1}

            //messageBrokerRequest.CompanyID = 4;
            //messageBrokerRequest.Login = "TestWFPostPriceList_OK";
            // Instantiate workflow
            var workflow = new WFAutoRenewOrdersCommercialContracts(messageBrokerRequest);
            workflow.OnExecuteWorkflow = MockOnExecuteWorkflow;
            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
        [TestMethod]
        public void WFAutoRenewExpiringContracts()
        {
            // Create parameter to pass to workflow
            var request = new WFAutoRenewExpiringContracts_Request();


            WFAutoRenewExpiringContracts_Request param = new WFAutoRenewExpiringContracts_Request
            {
                uniqueContextCode = "Expnew_T1",
                daysInAdvance= 0,
				sendMailToCustomer= false,
				sendMailToSellers= false,
				sendMailToOperators= false
            };
            // Instantiate workflow
            var messageBrokerRequest = GetMessageBrokerRequest(param, "Aruba", "admin-cart@aruba.it");
            var workflow = new WFAutoRenewExpiringContracts(messageBrokerRequest);
            workflow.OnExecuteWorkflow = MockOnExecuteWorkflow;
            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
        /*
         * COMMERCIALCONTRACTS_AUTORENEWORDERS
Aruba.Workflow.Operator.WFAutoRenewOrdersCommercialContracts
Aruba.Workflow.Operator.WFAutoRenewExpiringContracts
COMMERCIALCONTRACTS_AUTORENEW
         */

        // [TestMethod]
        public void WFCancelMultiorderCommercialContracts_OK()
        {
            // Create parameter to pass to workflow
            var request = new MultiorderCommercialContracts
            {
                MultiorderId = "MO8450596"
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(request);

            var workflow = new WFCancelMultiorderCommercialContracts(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }


      //  [TestMethod]
        public void WFAutoSetPayedCommercialContracts_OK()
        {
            // Create parameter to pass to workflow
            var request = new WFAutoSetPayedCommercialContracts_Request();

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(request);

            string serialized = Aruba.JsonSerializer.ObjectToString(messageBrokerRequest);
            //{"IsAsync":false,"MessageId":null,"ParentMessageId":null,"WorkflowClassAssembly":null,"WorkflowClassName":null,"QueueConfigName":null,"WorkflowParameters":[{"Name":"WFAutoSetPayedCommercialContracts_Request","Value":{"$type":"Aruba.Business.DTO.WFAutoSetPayedCommercialContracts_Request, Aruba.Business.DTO"}}],"ReferenceId":null,"ReferenceValue":null,"ClientIP":"127.0.0.1","AppName":"Unit Test","SessionID":"57665805-cf3d-4299-be4c-00d99caa3efc","RequestID":"f5b6b37c-5dcf-404e-bdc0-5d459557339a","Controller":null,"Action":null,"Version":"0.1.23","UserContext":{"UserID":49,"UserName":"admin-cart@aruba.it","UserStatus":1,"SubjectID":1,"SubjectCode":"ARUBA","SubjectTypeID":2,"SubjectType":2,"SubjectStatusID":1,"CompanyID":1,"CompanyCode":"ARUBA","CompanyTypeID":2,"CompanyType":2,"CompanyStatusID":1,"CompanyCompatibilityLevelId":2,"CompanyCompatibilityLevel":2,"CompanyCerberoCompanyId":1,"ParentCompanyBrandID":0,"ParentCompanyBrandCode":"PLATFORM","IDAnagraficaTechnorail":null,"IDLoginTechnorail":null,"UseCache":false},"Login":"admin-cart@aruba.it","CompanyID":1}

            //messageBrokerRequest.CompanyID = 4;
            //messageBrokerRequest.Login = "TestWFPostPriceList_OK";
            // Instantiate workflow
            var workflow = new WFAutoSetPayedCommercialContracts(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

    }
}
