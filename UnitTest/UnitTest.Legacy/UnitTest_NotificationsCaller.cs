using System;
using System.Text;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Aruba.WebApi.Client.Notifications;

namespace UnitTest.Legacy
{
    /// <summary>
    /// Summary description for UnitTest_NotificationsCaller
    /// </summary>
    [TestClass]
    public class UnitTest_NotificationsCaller
    {

        [TestMethod]
        public void Test_Conservazione_ConfPrimoOrdine()
        {
            var uniqueContextCode = string.Format("TEST_{0}", Guid.NewGuid());

            NotificationsCaller.SendNotification(ServiceTypes.Conservazione, NotificationTypes.ConfPrimoOrdine,
                new List<string>() { "a.badini@fastcode.it" }, new List<Parameter>() {
                    new Parameter ("ORDERDATE", DateTime.Now.ToString()),
                    new Parameter ("ORDERID", "ORD-123456"),
                    new Parameter ("PAYMENT_SECTION", "PayPal"),
                    new Parameter ("SUBCONS_NARCHIVE", "1"),
                    new Parameter ("SUBCONS_NCLASS", "2"),
                    new Parameter ("SUBCONS_SPACE", "3"),
                    new Parameter ("TOTAL", "100"),
                    new Parameter ("TOTALWITHVAT", "122"),
                },
                "IT",
                new AdditionalInfo
                {
                    CompanyID = 1,
                    CustomerID = 1,
                    OrderID = "ORD-123456",
                    ServiceID = 1,
                    ContractCode = "TEST_Contract",
                    UniqueContextCode = uniqueContextCode
                },
                new
                {
                    TestDate = DateTime.Now,
                    TestMethod = "UnitTest.Legacy.UnitTest_NotificationsCaller.Test_Conservazione_ConfPrimoOrdine"
                });


            var isSent = NotificationsCaller.IsNotificationSent(ServiceTypes.Conservazione, NotificationTypes.ConfPrimoOrdine, uniqueContextCode: uniqueContextCode);

            Assert.IsTrue(isSent);
        }


        //[TestMethod]
        //public void Test_TEST_SRV_REV5()
        //{
        //    NotificationsCaller.SendNotification(ServiceTypes.TEST_SRV_REV5, NotificationTypes.TEST_NTF_REV5,
        //        new List<string>() { "a.badini@fastcode.it" }, new List<Parameter>() {
        //            new Parameter ("USERNAME", "utente"),
        //            new Parameter ("PASSWORD", "123456Ab"),
        //            new Parameter ("PAYMENTTYPE", "PayPal"),
        //            new Parameter("ORDERITEMS", new [] {
        //                new { PRODUCTCODE = "Art 1", QUANTITY = 1, TOTAL = 10, DATA = DateTime.Now },
        //                new { PRODUCTCODE = "Art 2", QUANTITY = 3, TOTAL = 30, DATA = DateTime.Now }
        //            })
        //        },
        //        "IT",
        //        new AdditionalInfo
        //        {
        //            CompanyID = 1,
        //            CustomerID = 1,
        //            OrderID = "ORD-123456",
        //            ServiceID = 1
        //        },
        //        new
        //        {
        //            TestDate = DateTime.Now,
        //            TestMethod = "UnitTest.Legacy.UnitTest_NotificationsCaller.Test_Conservazione_ConfPrimoOrdine"
        //        });
        //}
    }
}
