using Aruba.Business.DTO;
using Aruba.WebApi.Connectivity.Controllers.FiberVlanManagement;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Net.Http;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_FiberVlanManagement : UnitTest_WebApi_Base<FiberVlanManagementController>
    {
        [TestMethod]
        public void Test_GetSvlans_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetSvlans");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var filterParameters = new FiberServiceSvlanFilterParameters
            {
                //Pop = "ARAY1",
                Kit = "ARU_AR_001",
                //Svlan = 640,
                SortBy = "Pop",
                SortMode = "ASC",
                CurrentPage = 1,
                PageSize = 10
            };

            // Call WebAPi
            var apiResponse = Controller.GetSvlans(filterParameters);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetSvlansProvisioning_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetSvlansProvisioning");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var filterParameters = new FiberServiceSvlanProvisioningFilterParameters
            {
                //Pop = "GRAG1",
                Kit = "ARU_AR_001",
                //Svlan = 430,
                SortBy = "Pop",
                SortMode = "ASC",
                CurrentPage = 1,
                PageSize = 10
            };

            // Call WebAPi
            var apiResponse = Controller.GetSvlansProvisioning(filterParameters);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetSvlansToImport_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetSvlansToImport");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.GetSvlansToImport();

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetSvlansInfoToOrder_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetSvlansInfoToOrder");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.GetSvlansInfoToOrder();

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_ImportSvlansProvisioning_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "ImportSvlansProvisioning");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var request = new FiberServiceSvlanProvisioningToImport
            {
                ImportedFilename = "UT.filename",
                Svlans = new List<FiberServiceSvlanProvisioning>
                {
                    new FiberServiceSvlanProvisioning
                    {
                        Pop = "Pop1",
                        Kit = "Kit1",
                        Svlan = 1234,
                        DeliveryPop = "DPop1",
                        ProvisioningRequestCode = "ProvisioningRequestCode1",
                        ProvisioningOrderCode = "ProvisioningOrderCode1",
                        ProvisioningRequestType = "ProvisioningRequestType1",
                        ProvisioningStatus = "ProvisioningStatus1",
                        ProvisioningRequestedOn = DateTime.Now
                    },
                    new FiberServiceSvlanProvisioning
                    {
                        Pop = "Pop2",
                        Kit = "Kit2",
                        Svlan = 1234,
                        DeliveryPop = "DPop2",
                        ProvisioningRequestCode = "ProvisioningRequestCode2",
                        ProvisioningOrderCode = "ProvisioningOrderCode2",
                        ProvisioningRequestType = "ProvisioningRequestType2",
                        ProvisioningStatus = "ProvisioningStatus2",
                        ProvisioningRequestedOn = DateTime.Now
                    },
                    new FiberServiceSvlanProvisioning
                    {
                        Pop = "Pop3",
                        Kit = "Kit3",
                        Svlan = 1234,
                        DeliveryPop = "DPop3",
                        ProvisioningRequestCode = "ProvisioningRequestCode3",
                        ProvisioningOrderCode = "ProvisioningOrderCode3",
                        ProvisioningRequestType = "ProvisioningRequestType3",
                        ProvisioningStatus = "ProvisioningStatus3",
                        ProvisioningRequestedOn = DateTime.Now
                    }
                }
            };

            // Call WebAPi
            var apiResponse = Controller.ImportSvlansProvisioning(request);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
    }
}