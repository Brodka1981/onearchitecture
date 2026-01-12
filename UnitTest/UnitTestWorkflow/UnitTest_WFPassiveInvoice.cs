using Aruba.Business.DTO.CONNECTIVITY.PassiveInvoice;
using Aruba.Business.DTO.Enums;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.PassiveInvoice.Etl;
using Aruba.Workflow.Connectivity.PassiveInvoice;
using Aruba.Workflow.Connectivity.PassiveInvoice.Etl.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFPassiveInvoice : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void WFCreateMatchCriteria_OK()
        {
            var request = new PassiveInvoiceCreateMatchCriteriaRequest
            {
                ProviderId = PassiveInvoiceProvider.OpenFiber,
                EntryTypeId = PassiveInvoiceEntryType.MonthlyFee,
                Name = "Criterio 1",
                Value = "Prova inserimento criterio di corrispondenza 1",
                OperatorName = "unit test"
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFCreateMatchCriteria(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
            Assert.IsTrue(workflow.Result.Id > 0);
        }

        [TestMethod]
        public void WFUpdateMatchCriteria_OK()
        {
            var request = new PassiveInvoiceUpdateMatchCriteriaRequest
            {
                Id = 1,
                ProviderId = PassiveInvoiceProvider.OpenFiber,
                EntryTypeId = PassiveInvoiceEntryType.MonthlyFee,
                Name = "Criterio 1",
                Value = "Prova modifica criterio di corrispondenza 1",
                OperatorName = "unit test"
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFUpdateMatchCriteria(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFDeleteMatchCriteria_OK()
        {
            var request = new PassiveInvoiceDeleteMatchCriteriaRequest
            {
                Id = 1,
                OperatorName = "unit test"
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFDeleteMatchCriteria(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }


        [TestMethod]
        public void EtlFactory_OK()
        {
            var userContext = GetUserContext(DefaultCompanyCode, DefaultLogin);
            var workContext = new WorkContext(userContext);

            var instance = EtlFactory.GetEtlFromInvoiceType(1, workContext);

            Assert.IsNotNull(instance);
        }

        [TestMethod]
        public void WFReconciliate_OK()
        {
            var request = new PassiveInvoiceReconciliateRequest
            {
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFReconciliate(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }



        [TestMethod]
        public void WFExportInvoiceItems_OK()
        {
            var request = new ExportInvoiceItemsParameters
            {
                InvoiceId = 47
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFExportInvoiceItems(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
