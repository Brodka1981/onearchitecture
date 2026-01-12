using Aruba.Business.DTO;
using Aruba.WebApi.Connectivity.Controllers.Connectivity;
using Aruba.Workflow.WebApi.Controllers.Geography;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Linq;
using System.Net.Http;
using ReadModel = Aruba.Business.ReadModel;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_Compliance : UnitTest_WebApi_Base<ComplianceController>
    {
        UserAuthData AdminAuthData = new UserAuthData()
        {
            Login = "admin-cart@aruba.it",
            Password = "123aruba",
            CompanyCode = DefaultCompanyCode
        };

        [TestMethod]
        public void GET_COMPLIANCE_GETCOMPLIANCEAGCOMDATA_OK()
        {
            ConfigureController(HttpMethod.Get, nameof(Controller.GetComplianceAGCOMData));

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            int paymentYear = 2022;
            var apiResponse = Controller.GetComplianceAGCOMData(paymentYear);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
    }
}
