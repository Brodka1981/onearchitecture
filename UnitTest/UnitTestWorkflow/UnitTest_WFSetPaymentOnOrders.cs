using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Aruba.Business.DTO.TECHNORAIL.ESecurity.Order;
using Aruba.MessageBrokerSystem.Entities;
using Aruba;

namespace UnitTestWorkflow
{
    /// <summary>
    /// Summary description for UnitTest_WFSetPaymentOnOrders
    /// </summary>
    [TestClass]
    public class UnitTest_WFSetPaymentOnOrders : UnitTest_Workflow_Base
    {

        #region Additional test attributes
        //
        // You can use the following additional attributes as you write your tests:
        //
        // Use ClassInitialize to run code before running the first test in the class
        // [ClassInitialize()]
        // public static void MyClassInitialize(TestContext testContext) { }
        //
        // Use ClassCleanup to run code after all tests in a class have run
        // [ClassCleanup()]
        // public static void MyClassCleanup() { }
        //
        // Use TestInitialize to run code before running each test 
        // [TestInitialize()]
        // public void MyTestInitialize() { }
        //
        // Use TestCleanup to run code after each test has run
        // [TestCleanup()]
        // public void MyTestCleanup() { }
        //
        #endregion
        [TestMethod]
        public void Test_Fail_Param_Service()
        {
            // KO senza subtype con ingenico
            var wfParams = new OrdersToPaySetup()
            {
                ClassOfService = (int)Aruba.Business.DTO.Enums.ClassOfService.Fiber
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(wfParams);

            try
            {
                var workflow = new Aruba.Workflow.ESecurity.WFOrder.WFSetPaymentOnOrders(messageBrokerRequest);
                workflow.Run();
            }
            catch (WorkflowOperationException wex)
            {
                Assert.IsNotNull(wex);
                Assert.AreEqual(wex.MessageCode.MessageType,MessageCode.enMessageType.Error);
                Assert.AreEqual(wex.MessageCode.Message, $"WFSetPaymentOnOrders - Error : Parameter.Service: {wfParams.ClassOfService} not recognized");             
            }
            catch (Exception ex)
            {
                Assert.IsNotNull(ex.ToString());
            }

        }

        [TestMethod]
        public void Test_Set_Payment()
        {
            // KO senza subtype con ingenico
            var wfParams = new OrdersToPaySetup()
            {
               ClassOfService = (int)Aruba.Business.DTO.Enums.ClassOfService.Spid,
               IDPrincipalTechnorailArticle = 3879,
               LastDaysQty = -7
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(wfParams);

            // Instantiate workflow
            var workflow = new Aruba.Workflow.ESecurity.WFOrder.WFSetPaymentOnOrders(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            Assert.IsNotNull(workflow.Result);

            Assert.AreNotEqual(string.Empty, workflow.Result.Message);

            Assert.IsTrue(workflow.IsSuccess);
        }
    }
}
