using System;
using System.IO;
using Aruba.Business.DTO.Enums;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.WFCustomer;
using Aruba.Workflow.ArubaWF.WFPayment;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UnitTest.Common;
using UnitTest.Common.EF.ArubaCommSys;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Business.DTO;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.ReadModel;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFPutAutomaticRenewal : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void UnitTest_EnableAutomaticRenew_Ok()
        {
            var request = new AutomaticRenewal
            {
                Company = 1,
                DeviceId = 1569640,
                DeviceType = DeviceType.CreditCard,
                Enable = true,
                ProductFamily = ProductFamily.Other,
                ServiceId = 2068,
                ServiceType = ServiceType.Office365,
                UserLogin = "5219201@aruba.it",
                UserType = UserType.Login,
                AddressIp = "1.2.3.4"
            };

            var messageBrokerRequest = GetMessageBrokerRequest(request);
            
            var workflow = new WFPutAutomaticRenewal(messageBrokerRequest);

            workflow.Run();

            Assert.IsTrue(workflow.IsSuccess, "Workflow success");
        }

        [TestMethod]
        public void UnitTest_DisableAutomaticRenew_Ok()
        {
            var request = new AutomaticRenewal
            {
                Company = 1,
                DeviceId = 1569640,
                DeviceType = DeviceType.CreditCard,
                Enable = false,
                ProductFamily = ProductFamily.Other,
                ServiceId = 2068,
                ServiceType = ServiceType.Office365,
                UserLogin = "5219201@aruba.it",
                UserType = UserType.Login,
                OperatorUser = "TestOperator",
                AddressIp = "1.2.3.4"
            };

            var messageBrokerRequest = GetMessageBrokerRequest(request);

            var workflow = new WFPutAutomaticRenewal(messageBrokerRequest);

            workflow.Run();

            Assert.IsTrue(workflow.IsSuccess, "Workflow success");
        }
    }
}
