using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Net.Http;
using Aruba.Workflow.WebApi.Controllers.Contract;
using Aruba.Business.DTO;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_Contracts : UnitTest_WebApi_Base<ContractController>
    {
        [TestMethod]
        public void GET_CONTRACT_SIGNATURES_BY_MAIL()
        {
            
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetLegalContractSignaturesAdmin");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();
            
            // Validate parameter
            //var apiResponseValidate = ValidateParameter(apiRequest.Body);
            //Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

            // Call WebAPi
            var apiResponse = Controller.GetLegalContractSignaturesAdmin(DefaultCompanyCodeWebSol, "m.pagliarani@fastcode.it");
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

                
        [TestMethod]
        public void GET_CONTRACT_BY_PRODUCT_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetLegalContractsForProducts");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();

            // Validate parameter
            //var apiResponseValidate = ValidateParameter(apiRequest.Body);
            //Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

            // Call WebAPi
            var apiResponse = Controller.GetLegalContractsForProducts(DefaultCompanyCodeWebSol, null);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
            Assert.IsTrue(apiResponse.Body.Count>0);            
        }

        [TestMethod]
        public void GET_GDPR_LEGAL_CONTRACTS()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetGdprLegalContracts");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();

            // Validate parameter
            //var apiResponseValidate = ValidateParameter(apiRequest.Body);
            //Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

            // Call WebAPi
            var apiResponse = Controller.GetGdprLegalContracts("CLOUD", Aruba.Business.DTO.Enums.SubjectLegalType.Individual, "it");
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
            Assert.IsTrue(apiResponse.Body.Count > 0);
        }

        [TestMethod]
        public void Test_UnsubscribeContracts()
        {
            //10780066@aruba.it
            // Configure controller
            ConfigureController(HttpMethod.Get, "UnsubscribeContracts");


            //// Authenticate login & get token
            //var respAuth = Authenticate(new UserAuthData()
            //{
            //    Login = "10780066@aruba.it",
            //    Password = "Ciao1234@@",
            //    CompanyCode = "ARUBA"
            //});
            //Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);
            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);


            string CodiceTipoInformativa = "OFACTS";

            string IDAnagraficaHashed = "8CA6815A2CA5670A5BCEC70327F120";
            string IPAddress = "192.168.1.0";

            UnsubscribeContractsRequest unsubscribeContractsRequest = new UnsubscribeContractsRequest()
            {
                IDAnagraficaHashed = IDAnagraficaHashed,
                IPAddress = IPAddress,
                CodiceTipoInformativa = CodiceTipoInformativa
            };
            // Call WebAPi
            var apiResponse = Controller.UnsubscribeContracts(unsubscribeContractsRequest);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

        }
    }
}