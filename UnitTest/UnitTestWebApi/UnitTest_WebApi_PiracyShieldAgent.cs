using Aruba.Business.DTO;
using Aruba.WebApi.Connectivity.Controllers.PiracyShieldAgent;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Net.Http;

namespace UnitTestWebApi.Connectivity
{
    [TestClass]
    public class UnitTest_WebApi_PiracyShieldAgent : UnitTest_WebApi_Base<PiracyShieldAgentController>
    {
        [TestMethod]
        public void Test_GetItems_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetItems");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var parameters = new PiracyShieldAgentItemsParameter
            {
                ProcessingStatus = Aruba.Business.ReadModel.Enums.PiracyShieldAgentProcessingStatuses.Processed,
                TicketId = null,
                Type = null,
                Value = null,
                SortBy = "CreationDate",
                SortMode = "ASC",
                CurrentPage = 1,
                PageSize = 20
            };

            // Call WebAPi
            var apiResponse = Controller.GetItems(parameters);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
    }
}
