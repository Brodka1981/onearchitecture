using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Aruba.Interfaces.Notifications.Model;
using Aruba.Business.Notifications.Model.DTO;
using Aruba.Interfaces.Notifications.Model.MessageCodes;

namespace UnitTestInterface
{
    [TestClass]
    public class UnitTest_NOTIFICATIONV2_ReadModelInterface : UnitTest_Interface_Base
    {
        private NOTIFICATIONV2_ReadModelInterface readModel;

        public UnitTest_NOTIFICATIONV2_ReadModelInterface()
        {
            MessageCodes.Initialize();
            readModel = new NOTIFICATIONV2_ReadModelInterface(GetUserContext("ARUBA", "admin-infrastructure@aruba.it"));
        }

        [TestMethod]
        public void TestGetServiceTypeUser()
        {
            var serviceTypeUser = readModel.GetServiceTypeUser(21);
            Assert.IsNotNull(serviceTypeUser);
        }

        [TestMethod]
        public void TestGetDeliveryDataDetails()
        {
            var dd = readModel.GetDeliveryDataDetails(29761);            
            Assert.IsNotNull(dd);
            dd = readModel.GetScopedDeliveryDataDetails(29761, "esecurity-ntfuser@aruba.it");
            Assert.IsNotNull(dd);
        }

        [TestMethod]
        public void TestGetDeliveryData()
        {
            var items = readModel.GetDeliveryData(1, 5,
                sortBy: "NotificationEventID",
                sortMode: "DESC");

            Assert.IsNotNull(items);
            Assert.IsNotNull(items.Items);
            Assert.IsTrue(items.Items.Any());
        }

        [TestMethod]
        public void Test_GetDeliveryDataDetails()
        {
            var items = readModel.GetDeliveryData(1, 1, sortBy: "DeliveryDataID", sortMode: "DESC");
            Assert.IsTrue(items.Items.Any());
            var result = readModel.GetDeliveryDataDetails(items.Items.First().DeliveryDataID);
            Assert.IsNotNull(result);
        }

        [TestMethod]
        public void Test_SendNotificationBL()
        {
            var bl = new SendNotificationBL(GetUserContext("ARUBA", "admin-infrastructure@aruba.it"));
            bl.BuildSendNotificationWorkflowDTO(new SendNotification
            {
                Recipients = new System.Collections.Generic.List<Recipient>
                {
                    new Recipient
                    {
                        Address = "s.fantini@fastcode.it",
                        AddressType = "MAIL"
                    }
                },
                LanguageIsoCode = "IT",
                NotificationTypeCode = "SollecitoPag",
                ServiceTypeCode = "TEST1",
                Parameters = new SendNotificationParametersCollection
                {
                    new SendNotificationParameter { ParameterName = "NOME", ParameterValue = ""},
                    new SendNotificationParameter { ParameterName = "ORDERID", ParameterValue = ""},
                    new SendNotificationParameter { ParameterName = "DETTAGLI", ParameterValue = "[]"},                    
                }
            });
        }
    }
}
