using Aruba.Business.DTO;
using Aruba.Workflow.ESecurity.Spid;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UnitTestWorkflow.ESecurity.Spid;

/*** appunti 
select * from Services where ServiceID = 2157923 or ParentServiceID = 2157923
select * from Services where ServiceID = 2211591 or ParentServiceID = 2211591
select * from Services where ServiceID = 2158202 or ParentServiceID = 2158202
select * from Services where ServiceID = 2158184 or ParentServiceID = 2158184
***/

namespace UnitTestWorkflow
{
    /// <summary>
    /// Summary description for UnitTest_WFDeleteSpidServicecs
    /// </summary>
    [TestClass]
    public class UnitTest_WFDeleteSpidServicecs : UnitTest_Workflow_Base
    {
        public UnitTest_WFDeleteSpidServicecs()
        {
            //
            // TODO: Add constructor logic here
            //
        }

        SPIDBLFake bl;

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
        [TestInitialize]
        public void Init()
        {
            bl = new SPIDBLFake();
        }

        [TestMethod]
        public void OPCancelUnpaidOrder()
        {

            var op = new Aruba.Workflow.ESecurity.WFOrder.OPCancelUnpaidOrder(new CustAreaOderRequest()
            {
                IDOrders = new System.Collections.Generic.List<int>() {
                    //99259193 solo Devisu con Webcam
                    99259180 // Identità
                    //99259181 solo OTP con Display
                }
            });
            op.Scheduled = true;
            //Run workflow
            op.Run();

            //Test result
            Assert.IsTrue(op.IsSuccess, "Workflow not successfull: {0}", op.GetErrorDescription());
        }

        [TestMethod]
        public void WFTestDeleteSpidService()
        {
            //Prepare request
            DeleteSpidServiceRequest req = new DeleteSpidServiceRequest() { ListOfServiceID = new System.Collections.Generic.List<int>() {
                2223292,2223293 
            } };

            var messageBReq = GetMessageBrokerRequest(req);
            var workflow = new WFDeleteSpidService(messageBReq);

            //Run workflow
            workflow.Run();

            //Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not successfull: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WF_OPDeleteSpidService()
        {            

            //var resultop = new OPDeleteSpidService(bl, new FakeExentricaSpidProvider(), new DeleteSpidServiceRequest() { ServiceID = 2213545 });

            ////Run workflow
            //resultop.Run();

            ////Test result
            //Assert.IsTrue(resultop.IsSuccess);
            //Assert.IsNotNull(resultop.Result);
            //Assert.AreEqual(2158185, resultop.Result.ServiceID);
        }

        [TestMethod]
        public void WF_OPDeleteDeliverySpidService_OK()
        {
            //var bl = new FakeSpidbusinessLayer();

            //var resultop = new OPDeleteDeliverySpidService(bl, new DeleteSpidServiceRequest() { ServiceID = 2158185 });

            ////Run workflow
            //resultop.Run();

            ////Test result
            //Assert.IsTrue(resultop.IsSuccess);
            //Assert.IsNotNull(resultop.Result);
            //Assert.IsTrue(resultop.Result.DeleteDeliveryService.Any());

            //var t = resultop.Result.DeleteDeliveryService.First();
            //Assert.AreEqual(2158185, t.ServiceID);
            //Assert.AreEqual(true, t.Success);

        }

        [TestMethod]
        public void WF_OPDeleteDeliverySpidService_SERVICE_NOT_FOUND()
        {
            //    var bl = new FakeSpidbusinessLayer();

            //    var resultop = new OPDeleteDeliverySpidService(bl, new DeleteSpidServiceRequest() { ServiceID = 2158185 });

            //    //Run workflow
            //    resultop.Run();

            //    //Test result
            //    Assert.IsFalse(resultop.IsSuccess);
        }
    }

}
