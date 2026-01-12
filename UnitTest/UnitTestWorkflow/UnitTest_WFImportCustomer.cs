using System;
using System.Text;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UnitTest.Common;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.WFCustomer;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;

namespace UnitTestWorkflow
{   
    [TestClass]
    public class UnitTest_WFImportCustomer : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void WFImportCustomer_Individual_OK()
        {
            var customer = MockupFactory.GetFakeIndividualImportedCustomerRandom();

            var messageBrokerRequest = GetMessageBrokerRequest(customer);
            //messageBrokerRequest.CompanyID = 4;
            //messageBrokerRequest.ClientIP = "188.188.188.188";
            var workflow = new WFImportCustomer(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        //[TestMethod]
        //public void WFImportCustomer_KO()
        //{
        //    var customerContactData = new DTO.CustomerContactData()
        //    {
        //        FirstName = "Jan",
        //        LastName = "Kowalski",
        //        BusinessName = "tedast",
        //        BirthCity = "test",
        //        BirthDate = DateTime.Now.AddYears(-20),
        //        City = "c.so del popolo 267",
        //        Email = "test@test.pl",
        //        FaxNumber = new DTO.PhoneNumber() { Number = "425422994", Prefix = "+48" },
        //        Gender = 'M',
        //        MobilePhoneNumber = new DTO.PhoneNumber() { Number = "123123", Prefix = "+48" },
        //        PhoneNumber = new DTO.PhoneNumber() { Number = "123123", Prefix = "+48" },
        //        ZipCode = "45100",
        //        //CoutryCode = "PL",
        //        FiscalCode = DateTime.Now.ToString("yyyyMMddHHmmss"),
        //        StreetNumber = "xx",
        //        StreetAddress = "xx",
        //    };

        //    var customer = new DTO.ImportedCustomerInternal()
        //    {
        //        CustomerTypeID = 1,
        //        ContactData = customerContactData
        //    };

        //    var messageBrokerRequest = MessageBrokerRequest.NewMessageBrokerRequest(customer);

        //    messageBrokerRequest.AddWorkflowParameter<bool>("GenerateTestError", true);
        //    messageBrokerRequest.ClientIP = "188.188.188.188";

        //    var workflow = new WFImportCustomer(messageBrokerRequest);

        //    workflow.Run();

        //    Assert.IsTrue(!workflow.IsSuccess, "Workflow success");
        //}

        //[TestMethod]
        //public void WFImportCustomer_Individual_Rollback()
        //{
        //    var customer = MockupFactory.GetFakeIndividualImportedCustomerRandom();
        //    // If the brand is not set the customerdetail creation will throw an Exception
        //    // customer.BrandID = 1; 

        //    var messageBrokerRequest = MessageBrokerRequest.NewMessageBrokerRequest(customer);
        //    messageBrokerRequest.CompanyID = 4;
        //    messageBrokerRequest.ClientIP = "188.188.188.188";
        //    messageBrokerRequest.Login = "admin";
        //    var workflow = new WFRegisterCustomerNewArch(messageBrokerRequest);

        //    // Run workflow
        //    workflow.Run();

        //    int status = 0;
        //    // Run workflow
        //    workflow.Run();
        //    if (workflow.Steps != null && workflow.Steps.Count > 0 && workflow.Steps[0].GetResult<DTO.CustomerWithUserData>() != null)
        //    {
        //        AUTH_ReadModelInterface readModel = new AUTH_ReadModelInterface(4, 1);
        //        var user = readModel.GetUserByUsername(workflow.Steps[0].GetResult<DTO.CustomerWithUserData>().UserName, (int)messageBrokerRequest.CompanyID);
        //        status = user.StatusId;

        //    }

        //    // Test result
        //    Assert.IsFalse(workflow.IsSuccess);
        //    Assert.IsTrue(status == 99, "User Status not correct");

        //}
    }
}
