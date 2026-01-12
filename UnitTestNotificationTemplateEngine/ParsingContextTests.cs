using System;
using System.Collections.Generic;
using System.Linq;
using Aruba.Interfaces.Notifications.Model.TemplateParser;
using Aruba.Interfaces.Notifications.Model.TemplateParser.Parsing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestNotificationTemplateEngine
{
    [TestClass]
    public class ParsingContextTests : TemplateEngineTestsBase
    {
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void AddingParserTwiceMustThowException()
        {
            ParsingContext.New()
                .AddParser(new TextBlockParser())
                .AddParser(new TextBlockParser())
                .Build();
        }
    }
}
