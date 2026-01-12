using System.Collections.Generic;
using Aruba.Business.Notifications.Model.Enums;
using Aruba.Business.Notifications.Model.ReadModel;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestNotificationTemplateEngine
{
    [TestClass]
    public class IfComparisonsTests : TemplateEngineTestsBase
    {
        const string TrueResult = "TrueBranch";
        const string FalseResult = "FalseBranch";
        static readonly string _Template = $@"
{{IF PAR1 %sign %par}}
{TrueResult}
{{ELSE}}
{FalseResult}
{{/ENDIF}}";

        static string Template(string sign, string par) =>
            _Template.Replace("%sign", sign).Replace("%par", par).Trim();

        [TestMethod]
        public void TestStringComparison_TrueBranch()
        {
            var template = Template("=", "hello");
            var result = RenderNotificationTemplate(
                template,
                new List<NotificationParameter>
                {
                    new NotificationParameter {
                        ParameterName = "PAR1",
                        ParameterTypeID = (int)ParameterTypes.String,
                        ParameterValue = "hello"
                    }
                }).Trim();
            Assert.AreEqual(TrueResult, result);
        }

        [TestMethod]
        public void TestStringComparison_FalseBranch()
        {
            var template = Template("=", "world");
            var result = RenderNotificationTemplate(
                template,
                new List<NotificationParameter>
                {
                    new NotificationParameter {
                        ParameterName = "PAR1",
                        ParameterTypeID = (int)ParameterTypes.String,
                        ParameterValue = "hello"
                    }
                }).Trim();
            Assert.AreEqual(FalseResult, result);
        }

        [TestMethod]
        public void TestIntEqualComparison_TrueBranch()
        {
            var template = Template("=", "3");
            var result = RenderNotificationTemplate(
                template,
                new List<NotificationParameter>
                {
                    new NotificationParameter {
                        ParameterName = "PAR1",
                        ParameterTypeID = (int)ParameterTypes.Int,
                        ParameterValue = "3"
                    }
                }).Trim();
            Assert.AreEqual(TrueResult, result);
        }

        [TestMethod]
        public void TestIntEqualComparison_FalseBranch()
        {
            var template = Template("=", "6");
            var result = RenderNotificationTemplate(
                template,
                new List<NotificationParameter>
                {
                    new NotificationParameter {
                        ParameterName = "PAR1",
                        ParameterTypeID = (int)ParameterTypes.Int,
                        ParameterValue = "3"
                    }
                }).Trim();
            Assert.AreEqual(FalseResult, result);
        }

        [TestMethod]
        public void TestIntGreaterComparison_TrueBranch()
        {
            var template = Template(">", "1");
            var result = RenderNotificationTemplate(
                template,
                new List<NotificationParameter>
                {
                    new NotificationParameter {
                        ParameterName = "PAR1",
                        ParameterTypeID = (int)ParameterTypes.Int,
                        ParameterValue = "3"
                    }
                }).Trim();
            Assert.AreEqual(TrueResult, result);
        }

        [TestMethod]
        public void TestIntGreaterComparison_FalseBranch()
        {
            var template = Template(">", "6");
            var result = RenderNotificationTemplate(
                template,
                new List<NotificationParameter>
                {
                    new NotificationParameter {
                        ParameterName = "PAR1",
                        ParameterTypeID = (int)ParameterTypes.Int,
                        ParameterValue = "3"
                    }
                }).Trim();
            Assert.AreEqual(FalseResult, result);
        }

        [DataTestMethod]
        [DataRow("1")] // >
        [DataRow("3")] // >=
        public void TestIntGreaterOrEqualComparison_TrueBranch(string numValue)
        {
            var template = Template(">=", numValue);
            var result = RenderNotificationTemplate(
                template,
                new List<NotificationParameter>
                {
                    new NotificationParameter {
                        ParameterName = "PAR1",
                        ParameterTypeID = (int)ParameterTypes.Int,
                        ParameterValue = "3"
                    }
                }).Trim();
            Assert.AreEqual(TrueResult, result);
        }

        [TestMethod]
        public void TestIntGreaterOrEqualComparison_FalseBranch()
        {
            var template = Template(">=", "6");
            var result = RenderNotificationTemplate(
                template,
                new List<NotificationParameter>
                {
                    new NotificationParameter {
                        ParameterName = "PAR1",
                        ParameterTypeID = (int)ParameterTypes.Int,
                        ParameterValue = "3"
                    }
                }).Trim();
            Assert.AreEqual(FalseResult, result);
        }

        [TestMethod]
        public void TestDecimalGreaterComparison_FalseBranch()
        {
            var template = Template(">", "100,1");
            var result = RenderNotificationTemplate(
                template,
                new List<NotificationParameter>
                {
                    new NotificationParameter {
                        ParameterName = "PAR1",
                        ParameterTypeID = (int)ParameterTypes.Decimal,
                        ParameterValue = "100.1"
                    }
                }).Trim();
            Assert.AreEqual(FalseResult, result);
        }

        [DataTestMethod]
        [DataRow("1,50 €")]
        [DataRow("1.500,00 €")]
        public void TestCurrencyGreaterThan_TrueBranch(string parValue)
        {
            var template = Template(">", "1,00");
            var result = RenderNotificationTemplate(
                template,
                new List<NotificationParameter>
                {
                    new NotificationParameter {
                        ParameterName = "PAR1",
                        ParameterTypeID = (int)ParameterTypes.String,
                        ParameterValue = parValue
                    }
                },
                snippets: null,
                preferredCultureIsoCode: "IT",
                cultureIsoCodes: new[] { "uk", "en", "it"}).Trim();
            Assert.AreEqual(TrueResult, result);
        }

        [DataTestMethod]
        [DataRow("-1,50 €")]
        public void TestCurrencyGreaterThan_FalseBranch(string parValue)
        {
            var template = Template(">", "1,00");
            var result = RenderNotificationTemplate(
                template,
                new List<NotificationParameter>
                {
                    new NotificationParameter {
                        ParameterName = "PAR1",
                        ParameterTypeID = (int)ParameterTypes.String,
                        ParameterValue = parValue
                    }
                },
                snippets: null,
                preferredCultureIsoCode: "IT",
                cultureIsoCodes: null).Trim();
            Assert.AreEqual(FalseResult, result);
        }
    }
}
