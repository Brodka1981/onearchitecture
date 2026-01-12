using System;
using System.Collections.Generic;
using Aruba.Business.Notifications.Model.Enums;
using Aruba.Business.Notifications.Model.ReadModel;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestNotificationTemplateEngine
{
    [TestClass]
    public class SectionsTests : TemplateEngineTestsBase
    {
        [TestMethod]
        public void TestSection_Simple()
        {
            var template =
@"{PAYMENT_TYPE=PAYPAL}
Payment type value is PayPal
{/PAYMENT_TYPE}";

            var parameters = new List<NotificationParameter>
            {
                new NotificationParameter { ParameterName = "PAYMENT_TYPE", ParameterValue = "PAYPAL",
                    ParameterTypeID = (int)ParameterTypes.Section}
            };

            var result = RenderNotificationTemplate(
                template,
                parameters)
                .TrimEnd('\r', '\n');

            Assert.AreEqual("Payment type value is PayPal", result);
        }

        [TestMethod]
        public void TestSection_Choices()
        {
            var template =
@"{PAYMENT_TYPE=PAYPAL}
Payment type value is PayPal
{/PAYMENT_TYPE}
{PAYMENT_TYPE=CREDITCARD}
Payment type value is Credit Card
{/PAYMENT_TYPE}";

            var tests = new Dictionary<string, string>
            {
                ["PAYPAL"] = "Payment type value is PayPal",
                ["CREDITCARD"] = "Payment type value is Credit Card"
            };

            foreach (var test in tests)
            {
                var parameters = new List<NotificationParameter>
                {
                    new NotificationParameter { ParameterName = "PAYMENT_TYPE", ParameterValue = test.Key,
                        ParameterTypeID = (int)ParameterTypes.Section}
                };

                var result = RenderNotificationTemplate(
                    template,
                    parameters)
                    .TrimEnd('\r', '\n');

                Assert.AreEqual(test.Value, result);
            }
        }

        [TestMethod]
        public void TestSection_ChoicesWithTextBlockInBetween()
        {
            var template =
@"{PAYMENT_TYPE=PAYPAL}
Payment type value is PayPal
{/PAYMENT_TYPE}
Fixed Text
{PAYMENT_TYPE=CREDITCARD}
Payment type value is Credit Card
{/PAYMENT_TYPE}";

            var tests = new Dictionary<string, string>
            {
                ["PAYPAL"] = "Payment type value is PayPal\r\nFixed Text",
                ["CREDITCARD"] = "Fixed Text\r\nPayment type value is Credit Card"
            };

            foreach (var test in tests)
            {
                var parameters = new List<NotificationParameter>
                {
                    new NotificationParameter { ParameterName = "PAYMENT_TYPE", ParameterValue = test.Key,
                        ParameterTypeID = (int)ParameterTypes.Section}
                };

                var result = RenderNotificationTemplate(
                    template,
                    parameters)
                    .TrimEnd('\r', '\n');

                Assert.AreEqual(test.Value, result);
            }
        }
    }
}
