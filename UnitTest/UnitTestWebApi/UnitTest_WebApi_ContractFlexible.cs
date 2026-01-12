using System.Net.Http;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using UnitTest.Common;
using System.Collections.Generic;
using Aruba.Interfaces.ReadModel;
using Aruba.Interfaces.Helpers;
using Aruba.WebApi.Cloud.Controllers.FlexibleContracts;
using Aruba;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_ContractFlexible : UnitTest_WebApi_Base<FlexibleContractsController>
    {
        [TestMethod]
        public void GET_CONTRACTFLEXIBLE_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetFlexibleContracts");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);
            
            var apiResponse = Controller.GetFlexibleContracts(10, 1);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

            Assert.IsNotNull(apiResponse.Body, "Web api : Body is null");
        }

        [TestMethod]
        public void GET_CONTRACTSFLEXIBLE_LIST_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetContractFlexibleByUserId");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            System.DateTime datacreazione = new System.DateTime(2019,7,1);

           var apiResponse = Controller.GetFlexibleContracts(1, 1, creationDateFromUtc: datacreazione);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

            Assert.IsNotNull(apiResponse.Body, "Web api : Body is null");
        }


        [TestMethod]
        public void GET_CONTRACTFLEXIBLECREATE_KO()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "CreateContractFlexible");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var request = new DTO.CreateFlexibleContractRequest();            
            request.Note = "note user 20632";
            request.InvoiceFrequency = 1;
            request.OperatorName = "max";


            var apiResponse = Controller.CreateFlexibleContract(request);

            Assert.IsFalse(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
            //Assert.IsTrue(apiResponse.ResultCode == MessageCodesCloud.ERR_FLEXIBLE_CONTRACT_ALREADY_EXISTS.Code);
        }

        [TestMethod]
        public void GET_CONTRACTFLEXIBLECREATE_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "CreateContractFlexible");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var request = new DTO.CreateFlexibleContractRequest();            
            request.Note = "note user 20632";
            request.InvoiceFrequency = 1;
            request.OperatorName = "max";


            var apiResponse = Controller.CreateFlexibleContract(request);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

        }
    }
}
