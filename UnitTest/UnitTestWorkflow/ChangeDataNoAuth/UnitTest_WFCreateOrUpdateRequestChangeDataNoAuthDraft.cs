using Aruba.Business.DTO;
using Aruba.Workflow.Connectivity;
using Aruba.Workflow.Operator;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Newtonsoft.Json;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFCreateOrUpdateRequestChangeDataNoAuthDraft : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void CreateOrUpdateRequestChangeDataNoAuthDraft_OK()
        {
            var request = new RequestChangeDataNoAuthDraft();

            //request.UserName = "CIAM_MXheladiniDev2";
            //request.IPClient = "0:0:0:0:0:0:0:1";
            //request.Email = "m.xheladini@fastcode.it";
            //request.FiscalCode = "LCRBBF89R49H292D";
            ////request.UserType = Aruba.Business.DTO.Enums.RequestChangeDataNoAuthPersonType.Freelance;        
            //request.VatNumber = "12345678912";
            //request.BusinessName = "mio";
            //request.RequestType = Aruba.Business.DTO.Enums.RequestChangeDataNoAuthType.Supervisore360Consumer;
            
            var requestDataString = @"{
                ""mobilePhone"": null,
                ""RequestId"": null,
                ""RequestType"": 4,
                ""PracticeId"": null,
                ""FirstName"": null,
                ""LastName"": null,
                ""FiscalCode"": ""LCRBBF89R49H292D"",
                ""Country"": null,
                ""CountryCode"": null,
                ""Province"": null,
                ""ProvinceCode"": null,
                ""City"": null,
                ""CityCode"": null,
                ""Address"": null,
                ""ZipCode"": null,
                ""UserType"": 2,
                ""VatNumber"": ""85622358761"",
                ""BusinessName"": """",
                ""PEC"": null,
                ""Email"": null,
                ""UserName"": ""provamaico1"",
                ""UserAgentClient"": null,
                ""IpClient"": ""10.255.130.57""
            }";

            request = JsonConvert.DeserializeObject<RequestChangeDataNoAuthDraft>(requestDataString);

            var messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFCreateOrUpdateRequestChangeDataNoAuthDraft(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}