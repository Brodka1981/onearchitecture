using System;
using System.Data.Entity.Core.Metadata.Edm;
using Aruba;
using Aruba.Workflow.ArubaWF.WFCustomer;
using Aruba.Workflow.Cloud;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using DTO = Aruba.Business.DTO;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFUpdateAnagrafica : UnitTest_Workflow_Base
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
            var workflow = new WFUpdateAnagrafica(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsFalse(workflow.IsSuccess);
            Assert.IsTrue(workflow.Error.MessageCode == MessageCodesCustomer.VLD_ANAGRAFICA_IDANAGRAFICA_REQUIRED);
        }

        [TestMethod]
        public void UpdateAnagrafica_OK()
        {
            var anagrafica = new DTO.Anagrafica()
            {
                IDAnagrafica = 5655146, 
                Email = "danilodesole@gmail.com",
                Cell = "+393892098551", 
                Telefono  = "+393892098551", 
                CognomeRs = "Desole",
                Nome = "Thomas", 
                Comune = "Carate B.za", 
                Indirizzo = "Via G.Matteotti, 29",
                Cap = "20841",
                Provincia = "MB",
                CodiceFiscale = "DSLDNL91S25B729X",
                PartitaIva = "08644420963", 
                FlagAzPr = true, 
                IDTipoUtenteAnagrafica = 2,
                Stato = "IT"
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(anagrafica);

            // Instantiate workflow 
            var workflow = new WFUpdateAnagrafica(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void UpdateAnagrafica_EsenzioneIVA_OK()
        {
            var anagrafica = new DTO.Anagrafica()
            {
                IDAnagrafica = 6486851,
                Abi = null,
                Cab = null,
                Cap = "56030",
                Cell = "",
                CodCliente = null,
                CodClienteDominiAruba = null,
                CodFisPi = null,
                CodiceAnagrafico = 0,
                CodiceFiscale = "",
                CodicePasspartout = null,
                CognomeRs = "doves",
                Comune = "siviglia",
                ContoCorrente = null,
                Email = "valentina.doveri@staff.aruba.it",
                Fax = null,
                FlagAzPr = true,
                FlagRivenditore = null,
                Importato = null,
                Indirizzo = "piazza di spagna",
                Nome = "vales",
                NomeBanca = null,
                Note = null,
                NumeroDocumento = null,
                PartitaIva = "",
                Password = null,
                PasswordDominiAruba = null,
                Provincia = "ES",
                Realm = null,
                Stato = "ES",
                Telefono = "+340587656565",
                TipoDocumento = null,
                UserName = null,
                UserPass = null,
                IDTipoUtenteAnagrafica = 2,
                DatiAggiuntivi = new DTO.AnagraficaDatiAggiuntivi()
                {
                    FlagPivaNonDisponibile = true, 
                    FlagEsenteIva = false,
                    DataNascita = DateTime.Now,
                    DataRilascioDocumento = DateTime.Now
                }
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(anagrafica);

            // Instantiate workflow 
            var workflow = new WFUpdateAnagrafica(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
