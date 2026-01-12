using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.WFCustomer;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UnitTest.Common;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Business.DTO.Enums;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFRegisterCustomerHintsRequest : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void WFRegisterCustomerHintsRequest_OK()
        {
            var customerHintsInput = new DTO.CustomerHintsInput {
                FiscalCode = "CSTSVT77M30G273Z"
            };

            var messageBrokerRequest = GetMessageBrokerRequest(customerHintsInput);
            //messageBrokerRequest.Login = "N00038";
            //messageBrokerRequest.CompanyID = 4;
            //messageBrokerRequest.ClientIP = "188.188.188.188";

            var workflow = new WFRegisterCustomerHintsRequest(messageBrokerRequest);

            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
