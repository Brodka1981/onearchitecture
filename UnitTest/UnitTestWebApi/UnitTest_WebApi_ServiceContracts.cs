////////using System.Net.Http;
////////using Aruba.Workflow.WebApi.Controllers.ServiceContract;
////////using Microsoft.VisualStudio.TestTools.UnitTesting;

////////namespace UnitTestWebApi
////////{
////////    [TestClass]
////////    public class UnitTest_WebApi_ServiceContracts : UnitTest_WebApi_Base<ServiceContractController>
////////    {
////////        [TestMethod]
////////        public void GET_CONTRACTS_OK()
////////        {
////////            // Configure controller
////////            ConfigureController(HttpMethod.Get, "GetContracts");

////////            // Authenticate login & get token
////////            var respAuth = Authenticate(DefaultUserAuthDataWebSol);
////////            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

////////            // Prepare ApiRequest
////////            var apiRequest = GetDefaultApiRequest();

////////            // Call WebAPI
////////            var apiResponse = Controller.GetContracts("9NET");
////////            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
////////        }

////////        [TestMethod]
////////        public void GET_CONTRACT_DETAILS_OK()
////////        {
////////            // Configure controller
////////            ConfigureController(HttpMethod.Get, "GetContractDetails");

////////            // Authenticate login & get token
////////            var respAuth = Authenticate(DefaultUserAuthDataWebSol);
////////            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

////////            // Prepare ApiRequest
////////            var apiRequest = GetDefaultApiRequest();

////////            // Call WebAPI
////////            var apiResponse = Controller.GetContractDetails("C00001");
////////            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
////////        }

////////        [TestMethod]
////////        public void GET_CONTRACT_DETAILS_KO()
////////        {
////////            // Configure controller
////////            ConfigureController(HttpMethod.Get, "GetContractDetails");

////////            // Call WebAPI
////////            var apiResponse = Controller.GetContractDetails("C00001");
////////            Assert.IsFalse(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
////////            //Assert.AreEqual("Contract with ID=C00001 does not exist for given customer.", apiResponse.ResultMessage);
////////        }


////////        [TestMethod]
////////        public void GET_CONTRACTS_ADMIN_OK()
////////        {
////////            // Configure controller
////////            ConfigureController(HttpMethod.Get, "GetContracts");

////////            // Authenticate login & get token
////////            var respAuth = Authenticate(DefaultUserAuthDataWebSol);
////////            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

////////            // Prepare ApiRequest
////////            var apiRequest = GetDefaultApiRequest();

////////            // Call WebAPI
////////            var apiResponse = Controller.GetServiceContractsAdmin("9NET");
////////            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
////////            Assert.IsTrue(apiResponse.Body.TotRec > 0, "Web api error: {0}", "No records found");
////////        }

////////        [TestMethod]
////////        public void GET_CONTRACTSDETAIL_ADMIN_OK()
////////        {
////////            // Configure controller
////////            ConfigureController(HttpMethod.Get, "GetContracts");

////////            // Authenticate login & get token
////////            var respAuth = Authenticate(DefaultUserAuthDataWebSol);
////////            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

////////            // Prepare ApiRequest
////////            var apiRequest = GetDefaultApiRequest();

////////            // Call WebAPI
////////            var apiResponse = Controller.GetServiceContractDetailsAdmin("C00001");
////////            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
            
////////        }
////////    }
////////}