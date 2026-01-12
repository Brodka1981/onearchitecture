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
    public class UnitTest_WFDeleteDevice : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void UnitTest_WFDeleteDevice_Ok()
        {
            var request = new DeleteDeviceInternal
            {
                DeviceId = 1911232,
                DeviceType = DeviceType.CreditCard,
                CerberoToken = null,
                AddressIp = "127.0.0.1",
            };

            var messageBrokerRequest = GetMessageBrokerRequest(request,"ARUBA", "10776848@aruba.it");

            var workflow = new WFDeleteDevice(messageBrokerRequest);

            workflow.Run();

            Assert.IsTrue(workflow.IsSuccess, "Workflow success");
        }

    }
}
