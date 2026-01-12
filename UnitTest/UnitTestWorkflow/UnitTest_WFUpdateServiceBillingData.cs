using System;
using Aruba;
using Aruba.Business.DTO;
using Aruba.Workflow.ArubaWF.WFCustomer;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFUpdateServiceBillingData : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFUpdateServiceBillingData_OK()
        {
            var ServiceBillingData = new ServiceBillingData
            {
                Name = "Danilo",
                Surname = "Desole",
                Email = "d.desole@fastcode.it",
                CustomerId = 6485370,
                BillingDataId = 5212260, 
                Address = "Via G. Matteotti, 29",
                City = "Carate B.za",
                ZipCode = "20841",
                Province = "MB",
                Country = "IT",
                PhoneNumber = "+393892098551", 
                FiscalCode = "DSLDNL91S25B729X"
            };

            var messageBrokerRequest = GetMessageBrokerRequest(ServiceBillingData);

            var workflow = new WFUpdateServiceBillingData(messageBrokerRequest);
            
            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }        
    }
}
