using System;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.WFSales;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using DTO = Aruba.Business.DTO;
using UnitTest.Common;
using Aruba.Workflow.ArubaWF.WFOrder;
using Aruba;
using Aruba.Workflow.ArubaWF.WFContract;
using System.Collections.Generic;
using Aruba.Interfaces.ReadModel;
using Aruba.Interfaces.Common;
using System.Linq;
using Aruba.Business.ReadModel.Enums;
namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFPostOrder : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void TestWFPostOrder_OK()
        {
            var order = MockupFactory.GetFakeWebSolOrderPassValidation();

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(order, DefaultCompanyCodeWebSol, DefaultLoginWebSol);
            // Instantiate workflow 
            var workflow = new WFRegisterOrder(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void TestPostOrderAddContractSignatures()
        {
            var order = MockupFactory.GetFakeWebSolOrderPassValidation();

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(order, DefaultCompanyCodeWebSol, DefaultLoginWebSol);
            // Instantiate workflow 
            var workflow = new WFRegisterOrder(messageBrokerRequest);

            // Run workflow
            workflow.Run();


            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());

            var contractSignatures = new List<DTO.LegalContractSignatureInternal>();
            CUST_ReadModelInterface custReadModel = new CUST_ReadModelInterface(ModelInterfaceBase.GetUserContext(DefaultCompanyCodeWebSol, DefaultLoginWebSol));
            var customer = custReadModel.GetCustomer(DefaultLoginWebSol, null);
            string customerLanguage = custReadModel.GetCustomerLanguage(customer.CustomerCode);


            // populate contract signature
            contractSignatures = workflow.Parameter.Order.ContractSignatures.Select(contract => new DTO.LegalContractSignatureInternal()
            {
                ContractCode = contract.ContractCode,
                CustomerCode = workflow.Parameter.Order.CustomerCode,
                IsSigned = contract.IsSigned,
                Language = customerLanguage,
                OrderCode = workflow.Result,
                CompanyCode = DefaultCompanyCodeWebSol,
                OrderProducts = workflow.Parameter.Order.OrderElements.Select(el => el.ProductCode).Distinct().ToList(),
                SignatureEmail = customer.ContactData.Email,
                SignatureName = customer.ContactData.SubjectLegalTypeID == (int)SubjectLegalType.Company_Business || customer.ContactData.SubjectLegalTypeID == (int)SubjectLegalType.IndividualBusiness ?
                   customer.ContactData.BusinessName:  string.Format("{0} {1}", customer.ContactData.FirstName, customer.ContactData.LastName),             
                SignatureIPAddress = workflow.ClientIP,
                SignedOnUTC = DateTime.UtcNow
            }).ToList();

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest2 = GetMessageBrokerRequest(contractSignatures, DefaultCompanyCodeWebSol, DefaultLoginWebSol);
            // Instantiate workflow 
            var contractsWorkflow = new WFInsertContractSignatures(messageBrokerRequest2);

            contractsWorkflow.Run();

            Assert.IsTrue(contractsWorkflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        
        }


    }
}
