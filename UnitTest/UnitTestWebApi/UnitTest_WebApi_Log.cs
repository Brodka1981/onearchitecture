using System.Net.Http;
using Aruba.Workflow.WebApi.Controllers.Order;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using UnitTest.Common;
using System.Collections.Generic;
using System.Linq;
using Aruba.Interfaces.ReadModel;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.Helpers;
using Aruba.WebApi.Hosting.Controllers.Monitor;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_Log : UnitTest_WebApi_Base<MonitorController>
    {
       

        [TestMethod]
        public void GETWEBAPICALLSSTATE_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetWebApiCallState");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            //var apiRequest = GetDefaultApiRequest();

            // Call WebAPi
            var apiResponse = Controller.GetWebApiCallState(1000,null,null,null);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        
    }
}