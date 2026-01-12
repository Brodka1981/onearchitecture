using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Net.Http;
using Aruba.Workflow.WebApi.Controllers.Contract;
using Aruba.Business.DTO;
using System.Collections.Generic;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_CCInsertContractSignatures : UnitTest_WebApi_Base<ContractController>
    {
        [TestMethod]
        public void CC_INSERT_CONTRACT_SIGNATURES()
        {
            // Authenticate login & get token
            // var respAuth = Authenticate(DefaultUserAuthData);
            // Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            //var apiRequest = GetDefaultApiRequest();
            string ReferenceId = "9741027";
            string ReferenceType = "CustomerId";
            string Operator = "userdev";
            string IPAddress = "127.0.0.1";
            string ServiceCode = "ACCOUNT";
            string LanguageIsoCode = "it-IT";
            List<GdprContractSignature> GdprContractSignatures = new List<GdprContractSignature>(){
                 new GdprContractSignature(){
                     ChannelType= Aruba.Business.DTO.Enums.GdprContractsConsensusChannelType.All,
                     ContractTypeCode= "T",
                     ContractId=18,
                     IsSigned=false},
              /*   new GdprContractSignature(){
                     ChannelType= Aruba.Business.DTO.Enums.GdprContractsConsensusChannelType.All,
                     ContractTypeCode= "E",
                     ContractId=36,
                     IsSigned=false},*/
                 new GdprContractSignature(){
                     ChannelType= Aruba.Business.DTO.Enums.GdprContractsConsensusChannelType.All,
                     ContractTypeCode= "M",
                     ContractId=40,
                     IsSigned=false},
                 new GdprContractSignature(){
                     ChannelType= Aruba.Business.DTO.Enums.GdprContractsConsensusChannelType.All,
                     ContractTypeCode= "P",
                     ContractId=44,
                     IsSigned=false}
            };

            // Call WebAPi
            var apiResponse = Controller.CCInsertContractSignatures(ReferenceId,ReferenceType, Operator,IPAddress,ServiceCode,LanguageIsoCode,GdprContractSignatures);
            //var apiResponse = Controller.GetGdprLegalContracts("CL", Aruba.Business.DTO.Enums.SubjectLegalType.Company_Business, "it");
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
          
        }
    }
}