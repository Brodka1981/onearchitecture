using System;
using Aruba;
using Aruba.Business.DTO;
using Aruba.Workflow.ArubaWF.WFCustomer;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFUpdateServiceOwnerData : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFUpdateServiceOwnerData_OK()
        {
            var serviceOwnerData = new ServiceOwnerData
            {
                Name = "Danilo",
                Surname = "Desole",
                Email = "d.desole@fastcode.it",
                CustomerId = 6485370,
                OwnerDataId = 5039679,
                Address = "Via G. Matteotti, 29",
                City = "Carate B.za",
                ZipCode = "20841",
                Province = "MB",
                Country = "IT",
                Nationality = "IT",
                PhoneNumber = "+393892098551",
                FiscalCode = "DSLDNL91S25B729X"
            };

            var messageBrokerRequest = GetMessageBrokerRequest(serviceOwnerData);

            var workflow = new WFUpdateServiceOwnerData(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
