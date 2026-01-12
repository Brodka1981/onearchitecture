using Aruba.Business.Entities.Mapping.Esecurity.Spid;
using Aruba.Interfaces.Esecurity;
using Aruba.Interfaces.Esecurity.Interfaces;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using Aruba.Business.DTO.Enums;

namespace UnitTestInterface
{
    /// <summary>
    /// Summary description for UnitTest_Interface_Esecurity
    /// </summary>
    [TestClass]
    public class UnitTest_Interface_Esecurity
    {
        public UnitTest_Interface_Esecurity()
        {
            //
            // TODO: Add constructor logic here
            //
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
        public void TestMethod1()
        {
            ISpidProvisioningProvider test = new ExentricaSpidProvider(new ProviderMapper(), new BusinessMapper(), "SPA", "provisioning_spa", "prv-pwd293@dev");
            test.Dispose();
            var response = test.GetIdentity("AIDP0210007199");
            Assert.IsNotNull(response);

        }

        [TestMethod]
        public void TestMethod2()
        {
            ISpidProvisioningProvider test;
            using (test = new ExentricaSpidProvider(new ProviderMapper(), new BusinessMapper(), "SPA", "provisioning_spa", "prv-pwd293@dev"))
            {                
            }            
            var response = test.GetIdentity("AIDP0210007199");
            Assert.IsNotNull(response);

        }
    
        [TestMethod]
        public void Test_GetSpidServiceByFiscalCode_AND_GetCredentialLevel()
        {
            var identityStateAccepted = new Aruba.ServiceReferences.ExentricaSignUpService.tipoStatoIdentitaEnum[] {
                    Aruba.ServiceReferences.ExentricaSignUpService.tipoStatoIdentitaEnum.ATTIVA,
                    Aruba.ServiceReferences.ExentricaSignUpService.tipoStatoIdentitaEnum.SOSPESA
                    };

            //BTTLCU83H27C745H GBLRCR94D14Z133G AAAMRZ65A17H501S
            ExentricaSpidProvider test = new ExentricaSpidProvider(new ProviderMapper(), new BusinessMapper(), "SUP", "sup", "sup123");
            var response = test.GetSpidServiceByFiscalCode("AAAMRZ65A17H501S", Aruba.ServiceReferences.ExentricaSignUpService.tipoIdentitaEnum.PERSONA_FISICA, identityStateAccepted);
            //var response = test.lis("AIDP0210007199", Aruba.Business.DTO.Enums.SpidDevisuType.DEVISU_ONLINE);
            Assert.IsNotNull(response);

            if (response.listaUtenti.Length > 0)
            {
                var resultCred = test.GetCredentialLevel(response.listaUtenti[0].idSpid);
                Assert.IsNotNull(resultCred);

                if (resultCred.listaLivelli.Length > 0)
                {
                    var levEnum = resultCred.listaLivelli.Select(x => x.tipoLivelloSpid.codice).Distinct().ToArray();
                    Assert.IsTrue(levEnum.Length > 0);
                }
                    
            }
            else
            {
                Assert.Fail();
            }
            // chiedo i livelli dell'identità

        }

        [TestMethod]
        public void Test_VERIFICA_UNIVOCITA_ID()
        {

            var provider = new ExentricaSpidProvider(new ProviderMapper(), new BusinessMapper(), "SPA", "provisioning_spa", "prv-pwd293@dev");

            var listAipds = provider.GetListOfAidps("LNNSNN58B58A996W", AidpCustomerType.Individual, new List<AidpIdentityStates>(){
                AidpIdentityStates.ATTIVA,
                AidpIdentityStates.SOSPESA,
                AidpIdentityStates.RICHIESTA,
                AidpIdentityStates.RIFIUTATA
                });

            var esito = false;

            foreach (var Aipd in listAipds)
            {
                esito = provider.CheckUniquenessIdentity(Aipd.IdentityId);
                if (esito) break;
            }

            Assert.IsFalse(esito);

            listAipds = provider.GetListOfAidps("PNNBSS87A28L013F", AidpCustomerType.Individual, new List<AidpIdentityStates>(){
                AidpIdentityStates.ATTIVA,
                AidpIdentityStates.SOSPESA,
                AidpIdentityStates.RICHIESTA,
                AidpIdentityStates.RIFIUTATA
                });

            foreach (var Aipd in listAipds)
            {
                esito = provider.CheckUniquenessIdentity(Aipd.IdentityId);
                if (esito) break;
            }

            Assert.IsTrue(esito);
        }
    }
}
