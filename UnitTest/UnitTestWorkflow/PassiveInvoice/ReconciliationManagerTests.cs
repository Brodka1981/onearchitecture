using Aruba.Interfaces.Common;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.Connectivity.PassiveInvoice.Etl;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow.PassiveInvoice
{
    [TestClass]
    public class ReconciliationManagerTests : UnitTest_Workflow_Base
    {
        private readonly UserContext userContext;
        private readonly DELIVERY_ModelInterface deliveryModelInterface;
        private readonly DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private readonly ReconciliationManager reconciliationManager;

        public ReconciliationManagerTests()
        {
            userContext = GetUserContext(DefaultCompanyCode, DefaultLogin);

            deliveryModelInterface = new DELIVERY_ModelInterface(userContext);
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(userContext);

            reconciliationManager = new ReconciliationManager(deliveryModelInterface, deliveryReadModelInterface);
        }

        [TestMethod]
        public void ReconciliateInvoice_ShouldSuccess()
        {
            // Arrange
            var invoiceId = 248;

            // Act
            var result = reconciliationManager.ReconciliateInvoice(invoiceId);

            // Assert
            Assert.IsNotNull(result);
        }
    }
}
