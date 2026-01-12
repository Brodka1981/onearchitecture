using System;
using System.Data.Entity.Core.Metadata.Edm;
using Aruba;
using Aruba.Business.DTO;
using Aruba.Workflow.ArubaWF.WFCustomer;
using Aruba.Workflow.Cloud;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using DTO = Aruba.Business.DTO;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFUpdateAnagraficaExtendedWithServices : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void UpdateAngrafica_KO()
        {
            var anagrafica = new DTO.Anagrafica()
            {
                IDAnagrafica = 0
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(anagrafica);

            // Instantiate workflow 
            var workflow = new WFUpdateAnagraficaExtendedWithServices(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsFalse(workflow.IsSuccess);
            Assert.IsTrue(workflow.Error.MessageCode == MessageCodesCustomer.VLD_ANAGRAFICA_IDANAGRAFICA_REQUIRED);
        }

        [TestMethod]
        public void UpdateAnagrafica_OK()
        {
            AnagraficaExtendedWithServices anagraficaExtendedWithServicesRequest = new AnagraficaExtendedWithServices()
            {
                updateAnagrafica = false,
                oldFiscalCode = "CSTLSS01C41G702N",
                oldVATNumber = "",
                CustomerCode = "10849579",
                Abi = null,
                Cab = null,
                Cap = null,
                Cell = null,
                CodCliente = null,
                CodClienteDominiAruba = null,
                CodFisPi = null,
                CodiceAnagrafico = null,
                CodiceFiscale = "CSTLSS81A41C574E",
                CodicePasspartout = null,
                CognomeRs = null,
                Comune = null,
                ContoCorrente = null,
                Email = null,
                Fax = null,
                FlagAzPr = null,
                FlagRivenditore = null,
                IDAnagrafica = 0,
                Importato = null,
                Indirizzo = null,
                Nome = null,
                NomeBanca = null,
                Note = null,
                NumeroDocumento = null,
                PartitaIva = "",
                Password = null,
                PasswordDominiAruba = null,
                Provincia = null,
                Realm = null,
                Stato = null,
                Telefono = null,
                TipoDocumento = null,
                UserName = null,
                UserPass = null,
                IDTipoUtenteAnagrafica = null,
                DatiAggiuntivi = null
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(anagraficaExtendedWithServicesRequest);

            // Instantiate workflow 
            var workflow = new WFUpdateAnagraficaExtendedWithServices(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }


    }
}
