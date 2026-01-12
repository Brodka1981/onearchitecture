using System;
using System.Collections.Generic;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.WFCustomer;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using DTO = Aruba.Business.DTO;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFUpdatePreferences : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void WFUpdatePreferences_OK()
        {
            // Create parameter to pass to workflow
            var customerPreferences = new DTO.CustomerPreferences
            {
                CustomerCode="SC-0000000001",
//                CustomerID = 4340651,
                CustomerPreferenceValues = new List<DTO.CustomerPreferenceValue>
                {
                    new DTO.CustomerPreferenceValue
                    {
                        Key = "CurrentDateTime",
                        Value = DateTime.Now.ToString()
                    }
                }
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(customerPreferences);

            //messageBrokerRequest.Login = "5217624@aruba.it";
            //messageBrokerRequest.ClientIP = "188.188.188.188";

            // Instantiate workflow 
            var workflow = new WFUpdatePreferences(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
