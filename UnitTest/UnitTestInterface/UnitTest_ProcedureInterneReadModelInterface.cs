using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Aruba.Interfaces.ReadModel;
using Aruba.Business.ReadModel.ProcedureInterne;
using Aruba.Business.DTO;

namespace UnitTestInterface
{
    /// <summary>
    /// Summary description for UnitTest_ProcedureInterneReadModelInterface
    /// </summary>
    [TestClass]
    public class UnitTest_ProcedureInterneReadModelInterface : UnitTest_Interface_Base
    {
        private readonly ProcedureInterne_ReadModelInterface _itf;

        public UnitTest_ProcedureInterneReadModelInterface()
        {
            _itf = new ProcedureInterne_ReadModelInterface(GetUserContext("ARUBA", "admin-esecurity@aruba.it"));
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
        public void Test_GetRequests_OK()
        {
            var getRequestsResult = _itf.RequestChangeDataNoAuth_GetRequests(userName: "CIAM_MXheladiniUser1");
            Assert.IsNotNull(getRequestsResult);

        }

        [TestMethod]
        public void Test_GetSpedizioniOrdini_OK()
        {
            FilterSpedizioniOrdini filtri = new FilterSpedizioniOrdini();
            filtri.IDStato = 18;
            List<SpedizioniOrdiniDetail> res = _itf.GetSpedizioniOrdini(filtri);
            Assert.IsNotNull(res);
        }

        public void Test_GetSpedizioniOrdini_KO()
        {
            FilterSpedizioniOrdini filtri = null;
            filtri.IDStato = null;
            List<SpedizioniOrdiniDetail> res = _itf.GetSpedizioniOrdini(filtri);
            Assert.IsNull(res);
        }
        [TestMethod]
        public void Test_RequestChangeDataNoAuthOnline_GetDossier_KO()
        {          
            ResponseGetDossier res = _itf.RequestChangeDataNoAuthOnline_GetDossier(new RequestGetDossier());
            Assert.IsNotNull(res);
            Assert.IsTrue(res.Dossiers.Count > 0);
        }
    }
}
