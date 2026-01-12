using Aruba.Business.DTO;
using Aruba.Workflow.WebApi.Controllers.Authentication;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Net.Http;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_Authentication : UnitTest_WebApi_Base<AuthenticationController>
    {

        [TestMethod]
        public void Authenticate()
        {
            var respAuth = Authenticate(new UserAuthData 
            { 
                 CompanyCode = "ARUBA",
                 Login = "24884@aruba.it",
                 Password = "123aruba",
                  RequiredBrandCodes = DefaultRequiredBrandCodes,
                   RequiredRoles = DefaultRequiredRoles,
                    RequiredSubjectTypes = DefaultRequiredSubjectTypes,
            });
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);
        }

        [TestMethod]
        public void TestPostPasswordResetRequestOldArch_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostPasswordResetRequestOldArch");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest<PasswordResetDetailsOldArch>();
            apiRequest.Body.CustomerID = 123;

            // Validate parameter
            var apiResponseValidate = ValidateParameter(apiRequest.Body);
            Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

            // Call WebAPi
            var apiResponse = Controller.PostPasswordResetRequestOldArch(apiRequest.Body);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void TestPostPasswordResetRequest_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostPasswordResetRequest");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest<PasswordResetRequestDetails>();
            apiRequest.Body.UserName = "N00015";

            // Validate parameter
            //var apiResponseValidate = ValidateParameter(apiRequest.Body);
            //Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

            // Call WebAPi
            var apiResponse = Controller.PostPasswordResetRequest(apiRequest.Body);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        //[TestMethod]
        //public void TestPostChangePasswordRequest_OK()
        //{
        //    var oldPassword = "123aruba";
        //    var newPassword = "nn1111aaaaaa";
        //    //var contexrUserName = "3571669@aruba.it";
        //    var customerCode = "SC-0000001001";

        //    // Configure controller
        //    ConfigureController(HttpMethod.Post, "PostChangePasswordRequest");

        //    // Authenticate login & get token
        //    var respAuth = Authenticate(DefaultUserAuthData);
        //    Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

        //    // Prepare ApiRequest
        //    var apiRequest = GetDefaultApiRequest<ChangePasswordDetails>();
        //    apiRequest.Body.CustomerCode = customerCode;
        //    apiRequest.Body.OldPassword = oldPassword;
        //    apiRequest.Body.NewPassword = newPassword;

        //    // Validate parameter
        //    var apiResponseValidate = ValidateParameter(apiRequest.Body);
        //    Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

        //    // Call WebAPi
        //    var apiResponse = Controller.PostChangePasswordRequest(apiRequest.Body);
        //    Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

        //    // revert changes
        //    if (apiResponse.Success)
        //    {
        //        apiRequest = GetDefaultApiRequest<ChangePasswordDetails>();
        //        apiRequest.Body.CustomerCode = customerCode;
        //        apiRequest.Body.OldPassword = newPassword;
        //        apiRequest.Body.NewPassword = oldPassword;

        //        Controller.PostChangePasswordRequest(apiRequest.Body);
        //        Assert.IsTrue(apiResponse.Success, "Web api error (revert cahnges): {0}", apiResponse.ResultMessage);
        //    }
        //}

        //[TestMethod]
        //public void TestPutPasswordReset_OK()
        //{
        //    // Configure controller
        //    ConfigureController(HttpMethod.Put, "PutPasswordReset");
        //    var userName = "N00052";

        //    // Authenticate login & get token
        //    var respAuth = Authenticate(DefaultUserAuthData);
        //    Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

        //    // Prepare ApiRequest
            
        //    var readModelInterface = new AUTH_ReadModelInterface(DefaultCompanyCode, null);
        //    var user = readModelInterface.GetUserByUsername(userName, 4);

        //    var modelInterface = new AUTH_ModelInterface(DefaultCompanyCode);
        //    var requestToken = modelInterface.GeneratePasswordResetRequest(user.UserId, userName);

        //    var apiRequest = GetDefaultApiRequest<PasswordResetDetails>();
        //    apiRequest.Body.RequestToken = requestToken;
        //    apiRequest.Body.NewPassword = "nn1111aaaaaa";


        //    // Validate parameter
        //    var apiResponseValidate = ValidateParameter(apiRequest.Body);
        //    Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());


        //    // Call WebAPi
        //    var apiResponse = Controller.PutPasswordReset(apiRequest.Body);
        //    Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        //}


        //[TestMethod]
        //public void TestIsOperationAuthorizedNew()
        //{
        //    AUTH_ReadModelInterface modelInterface = new AUTH_ReadModelInterface(DefaultCompanyIDWebSol, 1);

        //    List<Tuple<string, string>> methods = new List<Tuple<string, string>>(){
        //        new Tuple<string, string>("Authentication",	"PostChangePasswordRequest"),
        //        new Tuple<string, string>("Authentication",	"PostPasswordResetRequest"),
        //        new Tuple<string, string>("Authentication",	"PostPasswordResetRequestOldArch"),
        //        new Tuple<string, string>("Authentication",	"PutPasswordReset"),
        //        new Tuple<string, string>("Brand",	"PutBrandPriceList"),
        //        new Tuple<string, string>("Config",	"GetValidationRules"),
        //        new Tuple<string, string>("Customer",	"Get"),
        //        new Tuple<string, string>("Customer",	"GetCustomerByLogin"),
        //        new Tuple<string, string>("Customer",	"GetCustomers"),
        //        new Tuple<string, string>("Customer",	"GetPreferences"),
        //        new Tuple<string, string>("Customer",	"PostCustomer"),
        //        new Tuple<string, string>("Customer",	"PostPreferences"),
        //        new Tuple<string, string>("Customer",	"PutCustomer"),
        //        new Tuple<string, string>("Customer",	"PostCustomerHintsRequest"),
        //        new Tuple<string, string>("Customer",	"PutCustomerPriceList"),
        //        new Tuple<string, string>("Customer",	"PostUsernameRemindRequest"),
        //        new Tuple<string, string>("Order",	"GetOrders"),
        //        new Tuple<string, string>("Order",	"GetOrder"),
        //        new Tuple<string, string>("Order",	"GetOrderDetail"),
        //        new Tuple<string, string>("Order",	"PostOrder"),
        //        new Tuple<string, string>("Order",	"PutOrder"),
        //        new Tuple<string, string>("Contract",	"GetContractsByFlow"),
        //        new Tuple<string, string>("Contract",	"GetContractsByProduct"),
        //        new Tuple<string, string>("Contract",	"GetContractSignatures"),
        //        new Tuple<string, string>("Contract",	"PostContractSignature"),
        //        new Tuple<string, string>("Contract",	"PutContractSignature"),
        //        new Tuple<string, string>("ServiceContract",	"GetContracts"),
        //        new Tuple<string, string>("ServiceContract",	"GetContractDetails"),
        //        new Tuple<string, string>("DedicatedServer",	"GetDedicatedServers"),
        //        new Tuple<string, string>("DedicatedServer",	"GetHousingServers"),
        //        new Tuple<string, string>("DedicatedServer",	"GetVirtualServers"),
        //        new Tuple<string, string>("Dummy",	"Get"),
        //        new Tuple<string, string>("Dummy",	"Post"),
        //        new Tuple<string, string>("Dummy",	"PostCustom"),
        //        new Tuple<string, string>("Geography",	"GetCountries"),
        //        new Tuple<string, string>("Notifications",	"Get"),
        //        new Tuple<string, string>("Notifications",	"PutReadNotificationEvent"),
        //        new Tuple<string, string>("Order",	"PostOrderDedicatedServers"),
        //        new Tuple<string, string>("System",	"ReloadConfigCache"),
        //        new Tuple<string, string>("System",	"ReloadValidationCache"),
        //        new Tuple<string, string>("Company",	"GetCompanies"),
        //        new Tuple<string, string>("Brand",	"GetBrands"),
        //        new Tuple<string, string>("Domain",	"GetDomainAvailability"),
        //        new Tuple<string, string>("ProductCategory",	"GetProductCategories"),
        //        new Tuple<string, string>("Sales",	"GetPriceList"),
        //        new Tuple<string, string>("Sales",	"GetPriceLists"),
        //        new Tuple<string, string>("Sales",	"PostPriceList"),
        //        new Tuple<string, string>("Sales",	"PostPriceListElement"),
        //        new Tuple<string, string>("Sales",	"PutPriceListElement"),
        //        new Tuple<string, string>("Sales",	"PutPriceList"),
        //        new Tuple<string, string>("Sales",	"PostPriceModifierRule"),
        //        new Tuple<string, string>("Sales",	"PutPriceModifierRule"),
        //        new Tuple<string, string>("Sales",	"GetPeriodTypes"),
        //        new Tuple<string, string>("Sales",	"GetPricingTypes"),
        //        new Tuple<string, string>("Sales",	"GetCurrencies"),
        //        new Tuple<string, string>("Sales",	"GetCatalog"),
        //        new Tuple<string, string>("Authentication",	"GetLoggedUserInfo"),
        //        new Tuple<string, string>("Pec",	"GetDomainCertifiability"),
        //        new Tuple<string, string>("Pec",	"GetPECMailboxAvailability"),
        //        new Tuple<string, string>("Pec",	"GetDomains"),
        //        new Tuple<string, string>("Payment",	"GetPayPalRedirectUrl"),
        //        new Tuple<string, string>("Payment",	"GetCreditCardRedirectUrl"),
        //        new Tuple<string, string>("Payment",	"GetCreditCards"),
        //        new Tuple<string, string>("Payment",	"PostCreditCardPayment"),
        //        new Tuple<string, string>("Payment",	"DeleteCreditCard"),
        //        new Tuple<string, string>("Payment",	"GetPaymentTypes")};

        //    List<int> roleIds = new List<int>() { 1, 2, 3};


        //    List<Tuple<string, string, bool, int>> differences = new List<Tuple<string, string, bool, int>>();

        //    foreach (var item in methods)
        //    {
        //        foreach (var role in roleIds)
        //        {
        //            bool oldAuth = modelInterface.IsOperationAuthorizedOld(item.Item1, item.Item2, role);
        //            bool newAuth = modelInterface.IsOperationAuthorized(item.Item1, item.Item2, role);

        //            if (oldAuth != newAuth)
        //                differences.Add(new Tuple<string, string, bool, int>(item.Item1, item.Item2, newAuth, role));
        //        }
        //    }

        //    Assert.IsTrue(differences.Count == 0);



        //}
    }
}