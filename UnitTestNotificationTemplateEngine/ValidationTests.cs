using System.Collections.Generic;
using Aruba.Interfaces.Notifications.Model.TemplateParser;
using Aruba.Interfaces.Notifications.Model.TemplateParser.Visitors.Validation;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestNotificationTemplateEngine
{
    [TestClass]
    public class ValidationTests
    {
        private bool ValidateTemplate(string template,
            IEnumerable<string> parameters,
            IEnumerable<string> snippets)
        {
            var parsingContext = ParsingContext.New()
                .AddAllKnownParsers()
                .WithDefaultLastChanceParsers()
                .Build();
            var templateReader = new TemplateReader(parsingContext, template);
            var root = templateReader.BuildTemplateTree();

            var validationContext = new ValidationContext(parameters, snippets);
            var validationVisitor = new ValidationVisitor(validationContext);

            root.Accept(validationContext, validationVisitor);
            return validationVisitor.IsValidTemplate;
        }

        [TestMethod]
        [ExpectedException(typeof(TemplateFormatException))]
        public void UnbalancedStatementsShouldThrowException()
        {
            var template = @"
Hello @USERNAME@
{IF PRICE > 0}
Total: @PRICE@
";

            ValidateTemplate(template, null, null);
        }

        [TestMethod]
        public void ValidationShouldPassIfParameterExists()
        {
            var template = "Hello @USERNAME@";
            var result = ValidateTemplate(template,
                parameters: new[] { "USERNAME" },
                snippets: null);
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void ValidationShoudFailIfParameterDoesNotExist()
        {
            var template = "Hello @USERNAME@";
            var result = ValidateTemplate(template, null, null);
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void ValidationShouldFailIfSnippetDoesNotExist()
        {
            var template = "{SNIPPET:Sign}";
            var result = ValidateTemplate(template, null, null);
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void ValidationShouldFailIfComparisonIsNotPossible()
        {
            var template = "{IF PAR1 > \"hello\"} {/ENDIF}";
            var result = ValidateTemplate(template, 
                parameters: new[] { "PAR1" }, 
                snippets: null);
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void ValidationShouldPassIfComparisonIsPossible()
        {
            var template = "{IF PAR1 > 0} {/ENDIF}";
            var result = ValidateTemplate(template,
                parameters: new[] { "PAR1" },
                snippets: null);
            Assert.IsTrue(result);
        }
    }
}
