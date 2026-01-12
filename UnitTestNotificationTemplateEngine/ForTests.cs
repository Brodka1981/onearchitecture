using System.Collections.Generic;
using Aruba.Business.Notifications.Model.Enums;
using Aruba.Business.Notifications.Model.ReadModel;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestNotificationTemplateEngine
{
    [TestClass]
    public class ForTests : TemplateEngineTestsBase
    {
        [TestMethod]
        public void TestForLoop()
        {
            var parameters = new List<NotificationParameter>
            {
                new NotificationParameter
                {
                    ParameterName = "ITEMS",
                    ParameterTypeID = (int)ParameterTypes.Array,
                    ParameterValue = "[{\"VALUE\": 1},{\"VALUE\": 2},{\"VALUE\": 3}]"
                }
            };

            var template = "{FOR item IN ITEMS}@item.VALUE@{/END FOR ITEMS}";

            var result =
                RenderNotificationTemplate(
                    template,
                    parameters);

            Assert.AreEqual("123", result);
        }

       
    }
}
