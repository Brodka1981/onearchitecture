using System;
using Aruba.MessageBrokerSystem.Entities;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Workflow.ArubaWF.WFSales;
using System.Collections.Generic;
using Aruba.Workflow.ArubaWF.WFResetPassword;
using System.Text.RegularExpressions;
using System.Security;
using System.Web;
using Aruba.Workflow.ArubaWF.WFInvoice;

namespace UnitTestWorkflow
{   
    [TestClass]
    public class UnitTest_WFSetCustomerAreaInvoiceData : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void SetCustomerAreaInvoiceData_Ok()
        {

            DTO.SetCustomerAreaInvoiceDataRequest invoiceData = new DTO.SetCustomerAreaInvoiceDataRequest
            {
                InvoiceId = 592,
                Login = "9221854@aruba.it",
                Address = "corso nabipato",
                BusinessName = "LUCA PIVA TASTE BAR",
                HouseNumber = "1",
                PostalCode = "80008",
                City = "Sammichele di Bari",
                CountryCode = "IT",
                ProvinceCode = "MN",
                Phone = "+390376838707",
                Fax = null,
                Mobile = "+394414141414141",
                Email = "teststaging@staff.aruba.it",
                InvoiceType = DTO.Enums.InvoiceType.SdiCode,
                InvoiceTypeValue = "345634",
                AppName = "CustomerArea",
                ClientIP = "127.0.0.1",
                CustomerType = DTO.Enums.InvoiceCustomerType.Individual,
                Firstname = "paw",
                FiscalCode = "02444650200",
                IDCompany = 1,
                Operator = "24884@aruba.it",
                Surname = "szo",
                VatCode = "02444650200"
            };            
            
            var messageBrokerRequest = GetMessageBrokerRequest(invoiceData);
            var workflow = new WFSetCustomerAreaInvoiceData(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        
    }
}
