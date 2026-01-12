using System;
using Aruba.Business.Notifications.Model.DTO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Aruba.Interfaces.Notifications.Model.Extensions;
using System.Linq;

namespace UnitTestNotificationTemplateEngine
{
    [TestClass]
    public class ParametersParsersTests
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
        public void TestGetTemplateParametersWithParametersToBeFormatted()
        {
            var p = new PostNotificationTemplateInternal
            {
                TemplateTitle = "Oggetto di Test",
                TemplateContent = @"
<p>
Benvenuti nella revisione 17 del servizio NotificationsV2.  
</p>
<div>
I tuoi parametri sono:
  <ul>
    <li>Username: @USERNAME@</li>
    <li>Password: @PASSWORD@</li>
    <li>Data: @DATANUOVA:""dd/MM/yyyy HH:mm:ss""@</li>
    <li>Qta: @QTA@</li>
    <li>Total: @TOTAL:""N""@</li>
  </ul>
</div>
"
            };

            var parameters = p.GetTemplateParameters();

            Assert.AreEqual(parameters.Distinct().Count(), parameters.Count(),
                "Duplicates are not allowed");

            var parametersNames = parameters.Select(par => par.ParameterName).ToList();

            CollectionAssert.AreEquivalent(
                new[] { "USERNAME", "PASSWORD", "DATANUOVA", "QTA", "TOTAL" },
                parametersNames);
        }

        [TestMethod]
        public void TestGetTemplateParametersWithParametersToBeFormattedInsideForLoop()
        {
            var p = new PostNotificationTemplateInternal
            {
                TemplateTitle = "Oggetto di Test",
                TemplateContent = @"
<p>
Benvenuti nella revisione 17 del servizio NotificationsV2.  
</p>
<div>
I tuoi parametri sono:
{FOR par IN PARAMETRI}
<ul>
    <li>Username: @par.USERNAME@</li>
    <li>Password: @par.PASSWORD@</li>
    <li>Data: @par.DATANUOVA:""dd/MM/yyyy HH:mm:ss""@</li>
    <li>Qta: @par.QTA@</li>
    <li>Total: @par.TOTAL:""N""@</li>
  </ul>
{/END FOR PARAMETRI}
</div>
"
            };

            var parameters = p.GetTemplateParameters();

            Assert.AreEqual(parameters.Distinct().Count(), parameters.Count(),
                "Duplicates are not allowed");

            var parametersNames = parameters.Select(par => par.ParameterName).ToList();

            CollectionAssert.AreEquivalent(
                new[] { "PARAMETRI", "PARAMETRI.USERNAME", "PARAMETRI.PASSWORD", "PARAMETRI.DATANUOVA", "PARAMETRI.QTA", "PARAMETRI.TOTAL" },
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
