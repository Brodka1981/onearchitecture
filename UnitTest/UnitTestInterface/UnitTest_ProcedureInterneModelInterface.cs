using System;
using System.Text;
using System.Collections.Generic;
using Aruba.Business.DTO;
using Aruba.Business.DTO.ProcedureInterne;
using Aruba.Interfaces.ReadModel;
using Aruba.Interfaces.Model;
using Aruba.Business.ReadModel.ProcedureInterne;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestInterface
{
    /// <summary>
    /// Summary description for UnitTest_ProcedureInterneModelInterface
    /// </summary>
    [TestClass]
    public class UnitTest_ProcedureInterneModelInterface : UnitTest_Interface_Base
    {
        private readonly ProcedureInterne_ModelInterface _itf;
        public UnitTest_ProcedureInterneModelInterface()
        {
            _itf = new ProcedureInterne_ModelInterface(GetUserContext("ARUBA", "admin-esecurity@aruba.it"));
        }

        private TestContext testContextInstance;

        /// <summary>
        ///Gets or sets the test context which provides
        ///information about and functionality for the current test run.
        ///</summary>
        public TestContext TestContext
        {
            get
            {
                return testContextInstance;
            }
            set
            {
                testContextInstance = value;
            }
        }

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
        public void Test_InsertSpedizioniOrdini_OK()
        {
            DateTime exactlyNow = DateTime.Now;
            Spedizione sped = new Spedizione()
            {
                DataElaborazione = exactlyNow,
                DataGenerazione = exactlyNow,
                Note = string.Empty,
                Operatore = string.Empty,
                SpedizioniOrdini = null
            };
            int idSPed = _itf.InserisciSpedizione(sped);
            Assert.IsFalse(idSPed < 0);
        }


        [TestMethod]
        public void Test_InsertSpedizioniOrdini_KO()
        {
            DateTime exactlyNow = DateTime.Now;
            Spedizione sped = new Spedizione();
            int idSPed = _itf.InserisciSpedizione(sped);
            Assert.IsTrue(idSPed < 0);
        }

        [TestMethod]
        public void Test_UpdateSpedizioni_OK()
        {
            DateTime exactlyNow = DateTime.Now;
            List<SpedizioneOrdine> sped = new List<SpedizioneOrdine>();
            bool isUpdate = _itf.UpdateSpedizioni(sped);
            Assert.IsTrue(isUpdate);
        }


        [TestMethod]
        public void Test_UpdateSpedizioni_KO()
        {
            DateTime exactlyNow = DateTime.Now;
            List<SpedizioneOrdine> sped = null;
            bool isUpdate = _itf.UpdateSpedizioni(sped);
            Assert.IsFalse(isUpdate);
        }
    }
}
