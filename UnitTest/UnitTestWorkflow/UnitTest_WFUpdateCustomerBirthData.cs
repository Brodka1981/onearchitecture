using System;
using Aruba.Business.DTO.Enums;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.WFCustomer;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UnitTest.Common;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Business.DTO;
using Aruba.Interfaces.ReadModel;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFUpdateCustomerBirthData : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void WFUpdateCustomerBirthData_OK()
        {
            var birthData = new DTO.CustomerContactDataBirth()
            {
                CustomerCode = "426",
                BirthCityCode = "A001",
                BirthCountryCode = "IT",
                BirthProvince = "FC",
                BirthDate = new DateTime(1990,1,1)
            };

            var messageBrokerRequest = GetMessageBrokerRequest(birthData);
            
            var workflow = new WFUpdateCustomerBirthData(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        
    }
}
