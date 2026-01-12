using Aruba.Business.Notifications.Model.Enums;
using Aruba.Business.Notifications.Model.ReadModel;
using Aruba.Interfaces.Notifications.Model.TemplateParser.Visitors.Rendering;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Web;

namespace UnitTestNotificationTemplateEngine
{
    [TestClass]
    public class ParametersTests : TemplateEngineTestsBase
    {
        [TestMethod]
        public void Test_EscapeParameterValueJson()
        {
            var parValue = "foo.com?par1=\"test\"";
            var template =
                JsonConvert.SerializeObject(new
                {
                    Url = "@URL@"
                });

            var parameters = new List<NotificationParameter>
            {
                new NotificationParameter
                {
                    ParameterName = "URL",
                    ParameterTypeID = (int)ParameterTypes.String,
                    ParameterValue = parValue
                }
            };

            var result = RenderNotificationTemplate(
                template,
                parameters,
                null,
                escapeKind: EscapeKind.Json);

            var expected =
                template.Replace("@URL@", "foo.com?par1=\\\"test\\\"");

            Assert.AreEqual(expected, result);
        }

        [TestMethod]
        public void Test_EscapeParameterValueHtml()
        {
            var template = "<a href=\"@URL@\"></a>";
            var parValue = "foo.com?par1=\"test\"";

            var parameters = new List<NotificationParameter>
            {
                new NotificationParameter
                {
                    ParameterName = "URL",
                    ParameterTypeID = (int)ParameterTypes.String,
                    ParameterValue = parValue
                }
            };

            var result = RenderNotificationTemplate(
                template,
                parameters,
                null,
                escapeKind: EscapeKind.Html);

            var expected =
                template.Replace("@URL@", HttpUtility.HtmlEncode(parValue));

            Assert.AreEqual(expected, result);
        }

        [TestMethod]
        public void Test_NoEscapeParameterValue()
        {
            var template = "<a href=\"@URL:NOENCODE@\"></a>";
            var parValue = "foo.com?par1=\"test\"";

            var parameters = new List<NotificationParameter>
            {
                new NotificationParameter
                {
                    ParameterName = "URL",
                    ParameterTypeID = (int)ParameterTypes.String,
                    ParameterValue = parValue
                }
            };

            var result = RenderNotificationTemplate(
                template,
                parameters,
                null,
                escapeKind: EscapeKind.Html);

            //l'escapeKind deve venir ignorato in quanto il parametro è marcato NOENCODE

            var expected =
                template.Replace("@URL:NOENCODE@", parValue);

            Assert.AreEqual(expected, result);
        }

        [TestMethod]
        public void Test_DecimalParameterFormatting()
        {
            var decimalValue = 1936.27M;

            var parameters = new List<NotificationParameter>
            {
                new NotificationParameter
                {
                    ParameterName = "DEC",
                    ParameterTypeID = (int)ParameterTypes.Decimal,
                    ParameterValue = decimalValue.ToString()
                }
            };

            // default formatting
            var result = RenderNotificationTemplate(
                "@DEC@",
                parameters,
                null);
            Assert.AreEqual("1.936,27", result);


            // custom formatting
            var format = "N4";
            result = RenderNotificationTemplate(
                $"@DEC:\"{format}\"@",
                parameters,
                null);
            Assert.AreEqual("1.936,2700", result);
        }

        [TestMethod]
        public void Test_DateTimeParameterFormatting()
        {
            var parameters = new List<NotificationParameter>
            {
                new NotificationParameter
                {
                    ParameterName = "DATE",
                    ParameterTypeID = (int)ParameterTypes.DateTime,
                    ParameterValue = "2019-04-09T00:00:00.000Z"
                }
            };
 
            // default formatting
            var result = RenderNotificationTemplate(
                "@DATE@",
                parameters,
                preferredCultureIsoCode: "it");
            Assert.AreEqual("09/04/2019", result);


            // custom formatting
            var format = "dd-MM-yyyy";
            result = RenderNotificationTemplate(
                $"@DATE:\"{format}\"@",
                parameters,
                null);
            Assert.AreEqual("09-04-2019", result);

            // custom formatting
            result = RenderNotificationTemplate(
                @"@DATE:""dd/MM/yyyy \""alle\"" HHmmss""@",
                parameters,
                null);
            Assert.AreEqual("09/04/2019 alle 000000", result);
        }

        [TestMethod]
        public void Test_ParameterReplacement()
        {
            var template = "@USERNAME@";

            var parameters = new List<NotificationParameter>
            {
                new NotificationParameter
                {
                    ParameterName = "USERNAME",
                    ParameterTypeID = (int)ParameterTypes.String,
                    ParameterValue = "userdev"
                }
            };

            var result = RenderNotificationTemplate(
                template,
                parameters,
                null);

            Assert.AreEqual("userdev", result);
        }
    }
}
