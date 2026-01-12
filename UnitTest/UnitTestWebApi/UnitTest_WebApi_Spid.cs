using Aruba.Business.DTO;
using Aruba.Business.DTO.ESecurity;
using Aruba.Business.ReadModel;
using Aruba.WebApi.ESecurity.Controllers.Spid;
using Aruba.Workflow.WebApi.Entities;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Net.Http;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_Spid : UnitTest_WebApi_Base<SpidController>
    {
        private UserAuthData _userAuthDataEsecurity;

        [TestInitialize]
        public void Init()
        {
            _userAuthDataEsecurity = new UserAuthData()
            {
                Login = "admin-esecurity@aruba.it",
                Password = "123aruba",
                CompanyCode = "Aruba",
                Provider = "",
                IncludePermissions = true,
            };
        }

        [TestMethod]
        public void Test_GetProfileList_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetSpidServiceDetails");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var serviceId = 121212;
            // Call WebAPI
            var apiResponse = Controller.GetSpidServiceDetails(serviceId);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetSpidStatusByOrderId_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetSpidStatusByOrderId");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var orderId = "93410071";
            // Call WebAPI
            var apiResponse = Controller.GetSpidStatusByOrderId(orderId);
            Assert.IsTrue(apiResponse.Success && apiResponse.Body!=null);
        }

        [TestMethod]
        public void Test_GetCgnCounterList_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetCgnCounterList");
            //"region=Lazio&provinceAbbreviation=&postalCode=&pageNum=1&pageSize=10"
            string region = "Lazio";
            string provinceAbbreviation = null;
            string postalCode = null;

            int pageNum = 1;
            int pageSize = 10;

            // Call WebAPI
            var apiResponse = Controller.GetCgnCounterList(region, provinceAbbreviation, postalCode, pageNum, pageSize);

            //pageNum = 1;
            //pageSize = 10;

            //// Call WebAPI
            //apiResponse = Controller.GetCgnCounterList(region, provinceAbbreviation, postalCode, pageNum, pageSize);

            //pageNum = 2;
            //pageSize = 10;

            //// Call WebAPI
            //apiResponse = Controller.GetCgnCounterList(region, provinceAbbreviation, postalCode, pageNum, pageSize);

            //pageNum = 3;
            //pageSize = 7;

            //// Call WebAPI
            //apiResponse = Controller.GetCgnCounterList(region, provinceAbbreviation, postalCode, pageNum, pageSize);





            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetSpidOrdersNotDelivered_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetSpidOrdersNotDelivered");
            var auth = Authenticate(_userAuthDataEsecurity);
            // Call WebAPI
            ApiResponse<List<SPIDOrderNotDelivered>> apiResponse = Controller.GetSpidOrdersNotDelivered();

            Assert.IsTrue(apiResponse.Success);
            Assert.IsNotNull(apiResponse.Body);
            Assert.IsTrue(apiResponse.Body.Count > 0);
        }


        [TestMethod]
        public void Test_InsertSpidShipmentPI_KO()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "InsertSpidShipmentPI");
            var auth = Authenticate(_userAuthDataEsecurity);
            SpidShipmentPIRequest request = new SpidShipmentPIRequest()
            {
                OrderToWork = new List<ShipmentOrderPI>()
                ,
                OperatoreName = string.Empty
            };
            // Call WebAPI
            var apiResponse = Controller.InsertSpidShipmentPI(request);

            Assert.IsTrue(apiResponse.Success);
            Assert.AreNotEqual(null, apiResponse.Body);
        }

        [TestMethod]
        public void Test_InsertSpidShipmentPI_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "InsertSpidShipmentPI");
            var auth = Authenticate(_userAuthDataEsecurity);
            SpidShipmentPIRequest request = new SpidShipmentPIRequest()
            {
                OrderToWork = new List<ShipmentOrderPI>()
               ,
                OperatoreName = "OneArch"
            };
            // Call WebAPI
            var apiResponse = Controller.InsertSpidShipmentPI(request);

            Assert.IsFalse(apiResponse.Success);

        }

        [TestMethod]
        public void Test_GetListSpidShipmentDetails_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetRequestedSpidShipDetails");
            var auth = Authenticate(_userAuthDataEsecurity);
            SpidShipmentFilterPIRequest request = new SpidShipmentFilterPIRequest();
            // Call WebAPI
            var apiResponse = Controller.GetRequestedSpidShipmentDetails(new SpidShipmentFilterPIRequest());

            Assert.IsTrue(apiResponse.Success);
            Assert.AreNotEqual(null, apiResponse.Body);
        }


        [TestMethod]
        public void Test_GetRequestedSpidShipDetails_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetRequestedSpidShipDetails");

            var auth = Authenticate(_userAuthDataEsecurity);
            SpidShipmentFilterPIRequest request = new SpidShipmentFilterPIRequest();
            // Call WebAPI
            var apiResponse = Controller.GetRequestedSpidShipmentDetails(null);

            Assert.IsFalse(apiResponse.Success);
            Assert.AreEqual(null, apiResponse.Body);
        }

        [TestMethod]
        public void Test_GetConventionData()
        {
            ConfigureController(HttpMethod.Get, "GetConventionData");
            var auth = Authenticate(_userAuthDataEsecurity);
            var apiResponse = Controller.GetConventionData(null, DateTime.Now);

            Assert.IsTrue(apiResponse.Success);
        }



        [TestMethod]
        public void Test_A()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetSpidAdminPanelLink");

            var apiResponse = Controller.GetSpidAdminPanelLink();

            Assert.IsFalse(apiResponse.Success);
            Assert.AreEqual(null, apiResponse.Body);
        }


        [TestMethod]
        public void Test_GetServiceStatus_OK()
        {

            // Configure controller
            ConfigureController(HttpMethod.Get, "GetServiceStatus");

            // Authenticate login & get token
            var respAuth = Authenticate(new UserAuthData()
            {
                Login = "admin-sdo@aruba.it",
                Password = "123456aruba@",
                Provider = "Aruba",
                CompanyCode = "Aruba",
                IncludePermissions = null,
                RequiredBrandCodes = null,
                RequiredRoles = null,
                RequiredSubjectTypes = null,
                Requirements = null
            });
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var apiResponse = Controller.GetServiceStatus(2214822);

            Assert.IsTrue(apiResponse.Success);
            Assert.AreNotEqual(null, apiResponse.Body);
        }

        [TestMethod]
        public void Test_GetServiceStatus_ServiceNotFound_404()
        {

            // Configure controller
            ConfigureController(HttpMethod.Get, "GetServiceStatus");

            // Authenticate login & get token
            var respAuth = Authenticate(new UserAuthData()
            {
                Login = "admin-sdo@aruba.it",
                Password = "123456aruba@",
                Provider = "Aruba",
                CompanyCode = "Aruba",
                IncludePermissions = null,
                RequiredBrandCodes = null,
                RequiredRoles = null,
                RequiredSubjectTypes = null,
                Requirements = null
            });
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var apiResponse = Controller.GetServiceStatus(2);

            Assert.IsTrue(apiResponse.Success);
            Assert.AreEqual(null, apiResponse.Body);
            Assert.AreEqual("404", apiResponse.ResultCode);
        }

        [TestMethod]
        public void Test_GetServiceStatus_Exception_Return505()
        {

            // Configure controller
            ConfigureController(HttpMethod.Get, "GetServiceStatus");

            // Authenticate login & get token
            var respAuth = Authenticate(new UserAuthData()
            {
                Login = "admin-sdo@aruba.it",
                Password = "123456aruba@",
                Provider = "Aruba",
                CompanyCode = "Aruba",
                IncludePermissions = null,
                RequiredBrandCodes = null,
                RequiredRoles = null,
                RequiredSubjectTypes = null,
                Requirements = null
            });
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var apiResponse = Controller.GetServiceStatus(2214360);

            Assert.IsFalse(apiResponse.Success);
            Assert.AreEqual(null, apiResponse.Body);
            Assert.AreEqual("505", apiResponse.ResultCode);
        }


        [TestMethod]
        public void Test_GetServiceStatus_AllOrdersAreCanceled()
        {

            // Configure controller
            ConfigureController(HttpMethod.Get, "GetServiceStatus");

            // Authenticate login & get token
            var respAuth = Authenticate(new UserAuthData()
            {
                Login = "admin-sdo@aruba.it",
                Password = "123456aruba@",
                Provider = "Aruba",
                CompanyCode = "Aruba",
                IncludePermissions = null,
                RequiredBrandCodes = null,
                RequiredRoles = null,
                RequiredSubjectTypes = null,
                Requirements = null
            });
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var apiResponse = Controller.GetServiceStatus(2215228);

            Assert.IsFalse(apiResponse.Success);
            Assert.AreEqual(null, apiResponse.Body);
            Assert.AreEqual("505", apiResponse.ResultCode);
        }

        [TestMethod]
        public void GetSpidInfoByFiscalCode_test()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetSpidInfoByFiscalCode");
            // Authenticate login & get token
            // Authenticate login & get token
            var respAuth = Authenticate(new UserAuthData()
            {
                Login = "admin-sdo@aruba.it",
                Password = "123456aruba@",
                Provider = "Aruba",
                CompanyCode = "Aruba",
                IncludePermissions = null,
                RequiredBrandCodes = null,
                RequiredRoles = null,
                RequiredSubjectTypes = null,
                Requirements = null
            });
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // CF FUNZIONANTI BTTLCU83H27C745H GBLRCR94D14Z133G AAAMRZ65A17H501S
            var result = Controller.GetSpidInfoByFiscalCode("GLSMZO40C10G508L");
            Assert.IsNotNull(result);
            Assert.IsTrue(result.Body.Count >= 1);

        }


    }
}
