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
    public class UnitTest_WFReplaceDevicePayment : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void UnitTest_ReplaceDevicePayment_Ok()
        {
            var request = new ReplaceDevicePaymentInternal
            {
                Company = 1,
                SourceDeviceId = 1133,
                SourceDeviceType = DeviceType.Sdd,
                DestinationDeviceId = 1134,
                DestinationDeviceType = DeviceType.Sdd,
                UserLogin = "10768461@aruba.it",
                UserType = UserType.Login,
                AddressIp = "127.0.0.1",
                IsNewDestinationDevice= true
            };

            
            var messageBrokerRequest = GetMessageBrokerRequest(request, "ARUBA", "10768461@aruba.it");
            
            var workflow = new WFReplaceDevicePayment(messageBrokerRequest);

            workflow.Run();

            Assert.IsTrue(workflow.IsSuccess, "Workflow success");
        }
       
    }
}
