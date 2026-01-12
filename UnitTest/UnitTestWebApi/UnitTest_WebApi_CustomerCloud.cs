using Microsoft.VisualStudio.TestTools.UnitTesting;
using Aruba.WebApi.Cloud.Controllers.Customer;
using System.Net.Http;
using Aruba;
using Aruba.Business.DTO;
using Aruba.Workflow.WebApi.Controllers.Customer;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_CustomerCloud : UnitTest_WebApi_Base<CustomerAreaCloudController>
    {
        [TestMethod]
        public void Test_GetCloudDetails_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetCloudDetails");

            DefaultUserAuthData.Login = "10766354@aruba.it";
            DefaultUserAuthData.Password = "123aruba";

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var apiResponse = Controller.GetCloudDetails();
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetCloudDetailsLite_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetCloudDetailsLite");

            DefaultUserAuthData.Login = "24884@aruba.it";
            DefaultUserAuthData.Password = "123aruba";

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var apiResponse = Controller.GetCloudDetailsLite();
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_PutUserContacts_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Put, "PutUserContacts");

            DefaultUserAuthData.Login = "4514026@aruba.it";

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest<CloudUserContacts>();
            apiRequest.Body.Email = "test12345689@aruba.it";
            apiRequest.Body.UserId = 1513;
            apiRequest.Body.MobileNumber = "";

            // Validate parameter
            var apiResponseValidate = ValidateParameter(apiRequest.Body);
        }

        [TestMethod]
        public void Test_ChangePassword_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Put, "ChangePassword");

            DefaultUserAuthData.Login = "4514026@aruba.it";


            var changePassword = new ChangePassword
            {
                IdAnagrafica = 6047743,
                Login = "6976924@aruba.it",
                CurrentPassword = new Aruba.SecureString("wrongPassword"),
                Password = new Aruba.SecureString("123456A")

            };


            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest<ChangePassword>();
            apiRequest.Body = changePassword;

            // Validate parameter
            var apiResponseValidate = ValidateParameter(apiRequest.Body);

        }

        [TestMethod]
        public void Test_GetCloudContactss_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetCloudContacts");

            DefaultUserAuthData.Login = "admin-cart@aruba.it";
            DefaultUserAuthData.Password = "123aruba";

            // Authenticate login & get token
            //var respAuth = Authenticate(DefaultUserAuthData);
            //Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var cloudUsername = "ARU-22712";
            var apiResponse = Controller.GetCloudContacts(cloudUsername);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetUsersByEmailAddress_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetUsersByEmailAddress");

            DefaultUserAuthData.Login = "admin-cart@aruba.it";
            DefaultUserAuthData.Password = "123aruba";

            // Authenticate login & get token
            //var respAuth = Authenticate(DefaultUserAuthData);
            //Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var email = "d.magnani@fastcode.it";
            var apiResponse = Controller.GetUsersByEmailAddress(email);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
    }

    [TestClass]
    public class UnitTest_WebApi_CloudAngrafica : UnitTest_WebApi_Base<CustomerController>
    {
        [TestMethod]
        public void Test_PutAnagrafica_PIVA_DatiAggiuntivi_Missing_KO()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "PutAnagrafica");

            DefaultUserAuthData.Login = "admin-cart@aruba.it";
            DefaultUserAuthData.Password = "123aruba";

            var anagrafica = new Anagrafica()
            {
                IDAnagrafica = 1,
                IDTipoUtenteAnagrafica = 1,
                FlagAzPr = true,
                DatiAggiuntivi = null
            };

            var res = Controller.PutAnagrafica(anagrafica);
            Assert.IsFalse(res.Success);
            Assert.IsTrue(res.ResultCode == MessageCodesCustomer.VLD_ANAGRAFICA_PARTITAIVA_REQUIRED.Code);
        }

        [TestMethod]
        public void Test_PutAnagrafica_PIVA_DatiAggiuntivi_FlagPivaNonDisponibile_Null_KO()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "PutAnagrafica");

            DefaultUserAuthData.Login = "admin-cart@aruba.it";
            DefaultUserAuthData.Password = "123aruba";

            var anagrafica = new Anagrafica()
            {
                IDAnagrafica = 1,
                IDTipoUtenteAnagrafica = 1,
                FlagAzPr = true,
                DatiAggiuntivi = new AnagraficaDatiAggiuntivi()
                {
                    FlagPivaNonDisponibile = null
                }
            };

            var res = Controller.PutAnagrafica(anagrafica);
            Assert.IsFalse(res.Success);
            Assert.IsTrue(res.ResultCode == MessageCodesCustomer.VLD_ANAGRAFICA_PARTITAIVA_REQUIRED.Code);
        }

        [TestMethod]
        public void Test_PutAnagrafica_PIVA_DatiAggiuntivi_FlagPivaNonDisponibile_False_KO()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "PutAnagrafica");

            DefaultUserAuthData.Login = "admin-cart@aruba.it";
            DefaultUserAuthData.Password = "123aruba";

            var anagrafica = new Anagrafica()
            {
                IDAnagrafica = 1,
                IDTipoUtenteAnagrafica = 1,
                FlagAzPr = true,
                DatiAggiuntivi = new AnagraficaDatiAggiuntivi()
                {
                    FlagPivaNonDisponibile = false
                }
            };

            var res = Controller.PutAnagrafica(anagrafica);
            Assert.IsFalse(res.Success);
            Assert.IsTrue(res.ResultCode == MessageCodesCustomer.VLD_ANAGRAFICA_PARTITAIVA_REQUIRED.Code);
        }

        [TestMethod]
        public void Test_PutAnagrafica_PIVA_FlagPivaNonDisponibile_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "PutAnagrafica");

            DefaultUserAuthData.Login = "admin-cart@aruba.it";
            DefaultUserAuthData.Password = "123aruba";

            var anagrafica = new Anagrafica()
            {
                IDAnagrafica = 1,
                IDTipoUtenteAnagrafica = 1,
                FlagAzPr = true,
                DatiAggiuntivi = new AnagraficaDatiAggiuntivi()
                {
                    FlagPivaNonDisponibile = true
                }
            };

            var res = Controller.PutAnagrafica(anagrafica);
            Assert.IsFalse(res.Success);
            Assert.IsTrue(res.ResultCode == MessageCodesCustomer.VLD_ANAGRAFICA_INDIRIZZO_REQUIRED.Code);
        }

        [TestMethod]
        public void Test_PutAnagrafica_PIVA_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "PutAnagrafica");

            DefaultUserAuthData.Login = "admin-cart@aruba.it";
            DefaultUserAuthData.Password = "123aruba";

            var anagrafica = new Anagrafica()
            {
                IDAnagrafica = 1,
                IDTipoUtenteAnagrafica = 1,
                FlagAzPr = true,
                DatiAggiuntivi = new AnagraficaDatiAggiuntivi()
                {
                    FlagPivaNonDisponibile = false
                },
                PartitaIva = "ABABAIQIQIQIQ"
            };

            var res = Controller.PutAnagrafica(anagrafica);
            Assert.IsFalse(res.Success);
            Assert.IsTrue(res.ResultCode == MessageCodesCustomer.VLD_ANAGRAFICA_INDIRIZZO_REQUIRED.Code);
        }
    }
}

