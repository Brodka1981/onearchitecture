using System;
using Aruba.Business.Notifications.Model.DTO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Aruba.Interfaces.Notifications.Model.Extensions;
using System.Linq;

namespace UnitTestNotificationTemplateEngine.LegacyTests
{
    [TestClass]
    public class LegacyCodeTests
    {
        [TestMethod]
        public void TestGetTemplateParameters()
        {
            var p = new PostNotificationTemplateInternal
            {
                TemplateTitle = "Welcome @USERNAME@",
                TemplateContent = @"
Welcome @USERNAME@,
{IF LANG = ""IT""}
Benvenuto
{ELSEIF AGE > 0}
Età inserita
{ENDIF}

{FOR item IN DETTAGLI}
Via: @item.INDIRIZZO@
{IF item.PARTITAIVA != """"}
P.Iva: @item.PARTITAIVA@
{ENDIF}
{/END FOR DETTAGLI}
"
            };

            var parameters = p.GetTemplateParameters();
                        
            Assert.AreEqual(parameters.Distinct().Count(), parameters.Count(), 
                "Duplicates are not allowed");
                        
            var parametersNames = parameters.Select(par => par.ParameterName).ToList();

            CollectionAssert.AreEquivalent(
                new[] { "USERNAME", "LANG", "AGE", "DETTAGLI", "DETTAGLI.INDIRIZZO", "DETTAGLI.PARTITAIVA" }, 
                parametersNames);
        }

        [TestMethod]
        public void TestGetTemplateParametersShouldConsiderSimpleParametersOnlyInTitles()
        {

            var p = new PostNotificationTemplateInternal
            {
                TemplateContent = "",
                TemplateTitle = @"
Welcome @USERNAME@,
{IF LANG = ""IT""}
Benvenuto
{ELSEIF AGE > 0}
Età inserita
{ENDIF}

{FOR item IN DETTAGLI}
Via: @item.INDIRIZZO@
{IF item.PARTITAIVA != """"}
P.Iva: @item.PARTITAIVA@
{ENDIF}
{/END FOR DETTAGLI}
"
            };

            var parameters = p.GetTemplateParameters();

            Assert.AreEqual(parameters.Distinct().Count(), parameters.Count(),
                "Duplicates are not allowed");

            CollectionAssert.AreEquivalent(
                new [] {
                    new UsedParameter { ParameterName = "USERNAME", ParameterTypeID = 0}
                },
                parameters);
        }

    }
}
