using System;
using System.Collections.Generic;
using Aruba.Business.DTO.ESecurity;
using Aruba.Business.DTO.ProcedureInterne;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ESecurity.Spid;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow.ESecurity
{
    /// <summary>
    /// Summary description for UnitTest_Esecurity_WF_SpidShipment
    /// </summary>
    [TestClass]
    public class UnitTest_Esecurity_WF_SpidShipment : UnitTest_Workflow_Base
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
     
        public static string DefaultLoginWeb = "admin-esecurity@aruba.it";
        public static string DefaultCompanyCodeName = "ARUBA";

        public UnitTest_Esecurity_WF_SpidShipment() { }
        [TestMethod]
        public void Test_WFInsertSpidShipmentPI_KO()
        {
            SpidShipmentPIRequest par = new SpidShipmentPIRequest
            {               
                IDTechnorailState = 118
                ,Note = "unitTest_"
                ,OperatoreName="OneArch"
                ,OrderToWork = null
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(par, DefaultCompanyCodeName, DefaultLoginWeb);


            WFInsertSpidShipmentPI workflow = new WFInsertSpidShipmentPI(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsFalse(workflow.IsSuccess);
        }


        [TestMethod]
        public void Test_WFInsertSpidShipmentPI_OK()
        {
            SpidShipmentPIRequest par = new SpidShipmentPIRequest
            {               
                IDTechnorailState = 18
                ,Note = "unitTest_"
                ,OperatoreName="OneArch"
                ,OrderToWork = new List<ShipmentOrderPI>()
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(par, DefaultCompanyCodeName, DefaultLoginWeb);


            WFInsertSpidShipmentPI workflow = new WFInsertSpidShipmentPI(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void Test_WFUpdateSpidShipmentPI_KO()
        {
            SpidShipmentPIRequest par = new SpidShipmentPIRequest
            {
                IDTechnorailState = 118,
                Note = "unitTest_",
                OperatoreName = "OneArch",
                OrderToWork = null
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(par, DefaultCompanyCodeName, DefaultLoginWeb);


            WFUpdateSpidShipmentPI workflow = new WFUpdateSpidShipmentPI(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsFalse(workflow.IsSuccess);
        }

        [TestMethod]
        public void Test_WFUpdateSpidShipmentPI_OK()
        {
            SpidShipmentPIRequest par = new SpidShipmentPIRequest
            {
                IDTechnorailState = 18,
                Note = "unitTest_",
                OperatoreName = "OneArch",
                OrderToWork = null
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(par, DefaultCompanyCodeName, DefaultLoginWeb);


            WFUpdateSpidShipmentPI workflow = new WFUpdateSpidShipmentPI(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
       
    }
}
