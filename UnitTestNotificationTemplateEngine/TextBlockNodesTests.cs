using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestNotificationTemplateEngine
{
    [TestClass]
    public class TextBlockNodesTests : TemplateEngineTestsBase
    {
        [TestMethod]
        public void TestTextMerging_1()
        {
            const string InputText = "Hello\r\nWorld!";

            var root = BuildTemplateTree(InputText);
            var output = RenderNotificationTemplate(root);

            Assert.AreEqual(root.Children.Count(), 1);
            Assert.AreEqual(InputText, output);
        }

        [TestMethod]
        public void TestTextMerging_2()
        {
            const string InputText = "Hello {my} email is foo@bar.com";

            var root = BuildTemplateTree(InputText);
            var output = RenderNotificationTemplate(root);

            Assert.AreEqual(root.Children.Count(), 1);
            Assert.AreEqual(InputText, output);
        }
    }
}
