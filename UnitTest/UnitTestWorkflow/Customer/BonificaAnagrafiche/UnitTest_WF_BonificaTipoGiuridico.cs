using Aruba.Business.DTO;
using Aruba.Workflow.ArubaWF.WFCustomer;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow.Customer.BonificaAnagrafiche
{


    [TestClass]
    public class UnitTest_WF_BonificaTipoGiuridico : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void WFBonificaTipoGiuridico_OK()
        {
            // Crea un'istanza di RequestBonificaTipoGiuridico
            var request = new RequestBonificaTipoGiuridico()
            {
                MaxExecutionTimeMinutes = 1,
                MaxRecords = 10
            };

            // Incapsula il parametro in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(request);

            // Istanzia il workflow
            var workflow = new WFBonificaTipoGiuridico(messageBrokerRequest);

            // Esegui il workflow
            workflow.Run();

            // Verifica il risultato
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

    }
}