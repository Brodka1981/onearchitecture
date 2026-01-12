using Aruba.Business.DTO;
using Aruba.WebApi.Office365.Controllers.Office365;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.RegularExpressions;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_Office365 : UnitTest_WebApi_Base<Office365Controller>
    {
        [TestMethod]
        public void Test_GetOffice365Services_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetOffice365Services");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();

            int? serviceId = null; //41463;
            int? classOfServicesId = 3;

            // Call WebAPi
            var apiResponse = Controller.GetOffice365Services(serviceId, null, null, null, null, null, 
                                                              null, null, null, null, null,
                                                              null, null, null, null, classOfServicesId, null, 
                                                              null, null, null, null,
                                                              null, null, 0, 5);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }


        [TestMethod]
        public void Test_GetOffice365Services_ByFiscalCode_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetOffice365Services");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();

            // Call WebAPi
            var apiResponse = Controller.GetOffice365Services(null, null, null, null, null, null, null, null, null, null,
                                                              null, null, null, null, null, null, null, null, null, null,
                                                              null, null, "02430280038", 0, 5);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }


        [TestMethod]
        public void Test_GetOffice365Statistics_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetOffice365Statistics");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();

            // Call WebAPi
            var statisticsDateFrom = DateTime.UtcNow.Date;
            var statisticsDateTo = DateTime.UtcNow.AddDays(-15).Date;

            var apiResponse = Controller.GetOffice365Statistics(statisticsDateFrom, statisticsDateTo);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
        //34182671

        [TestMethod]
        public void Test_GetOffice365Services_Expired_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetOffice365Services");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();

            // Call WebAPi
            var apiResponse = Controller.GetOffice365Services(null, null, null, null, null, null, null, null,
                                                              null, null, null,
                                                              null, null, null, null, null, null, null, null,
                                                              DateTime.UtcNow, null, null, null, 0, 5);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetOffice365Services_ByIdOrdine_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetOffice365Services");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();

            // Call WebAPi
            var apiResponse = Controller.GetOffice365Services(null, null, null, null, null, null, null, null, null,
                                                              null, null, null, null, null, null, null, null, null,
                                                              null, null, null, 34182671, null,  0, 5);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }


        [TestMethod]
        public void Test_GetOffice365Services_ByOrderDate_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetOffice365Services");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();

            string fName = null; // "ilaria";
            string lName = null; //"borg";
            string email = "m.boschet@fastcode.it";
            DateTime? expireonutc_from = null; //new DateTime(2016, 7, 1);
            DateTime? expireonutc_to = null; //new DateTime(2016, 11, 1);

            // Call WebAPi
            var apiResponse = Controller.GetOffice365Services(null, null, null, null, email, null, fName,
                                                              lName, null, null, null, null, null, null, null, 
                                                              null, null, expireonutc_from, expireonutc_to, null, null, null, null, 0, 5);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetOffice365ServiceByStatus_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetOffice365ServiceByStatus");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();

            // Call WebAPi
            var apiResponse = Controller.GetOffice365ServiceByStatus("ARUBA", 1, 0, 5);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetOffice365ServiceByServiceID_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetOffice365ServiceByServiceID");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();
            int serviceId = 2238;

            // Call WebAPi
            var apiResponse = Controller.GetOffice365ServiceByServiceID(serviceId);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetAnagraficaByLoginId_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetAnagraficaByLoginId");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();
            int loginId = 1000;

            // Call WebAPi
            var apiResponse = Controller.GetAnagraficaByLoginId(loginId);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
        
        [TestMethod]
        public void Test_GetOffice365OrdersByServiceID_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetOffice365OrdersByServiceID");
            
            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();

            // Call WebAPi
            var apiResponse = Controller.GetOffice365OrdersByServiceID(41630);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void TestGetLicenses_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetLicenses");

            //DefaultUserAuthData.Login = "24884@aruba.it";

            // Authenticate login & get token
            DefaultUserAuthData.Login = "10775375@aruba.it";
            DefaultUserAuthData.Password = "T10775375@aruba.it";

            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Validate parameter
            //var apiResponseValidate = ValidateParameter(apiRequest.Body);
            //Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

            // Call WebAPi

            var apiResponse = Controller.GetLicenses("10775375@aruba.it", 1, 5, "ActivationDate", "Asc");

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void TestGetLicense_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "GetLicenseDetails");

            //DefaultUserAuthData.Login = "24884@aruba.it";
            DefaultUserAuthData.Login = "2577130@aruba.it";
            DefaultUserAuthData.Password = "123aruba";
            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Validate parameter
            //var apiResponseValidate = ValidateParameter(apiRequest.Body);
            //Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

            // Call WebAPi
            var apiResponse = Controller.GetLicenseDetails(2564);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void TestGetGrantForPlacingOfficeOrder_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "GetGrantForPlacingOfficeOrder");

            //DefaultUserAuthData.Login = "24884@aruba.it";

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Validate parameter
            //var apiResponseValidate = ValidateParameter(apiRequest.Body);
            //Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

            // Call WebAPi
            var apiResponse = Controller.GetGrantForPlacingOfficeOrder("2985815@aruba.it", null);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetOffice365AvailableDomains_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetOffice365AvailableDomains");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();

            // Call WebAPi
            var apiResponse = Controller.GetOffice365AvailableDomains(1);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetOffice365Domains_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetOffice365Domains");

            DefaultUserAuthData.Login = "2577130@aruba.it"; // "24884@aruba.it";
            DefaultUserAuthData.Password = "123aruba";

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();

            // Call WebAPi
            var apiResponse = Controller.GetOffice365Domains();
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetLicenseTypesByUser_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetLicenseTypesByUser");

            DefaultUserAuthData.Login = "24884@aruba.it";
            DefaultUserAuthData.Password = "123aruba";
            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();

            // Call WebAPi
            var apiResponse = Controller.GetLicenseTypesByUser("24884@aruba.it");
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetOffice365Notes()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetOffice365Notes");
            
            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();
            var serviceId = 255;
            var pageIndex = 0;
            var pageSize = 10;

            // Call WebAPi
            var apiResponse = Controller.GetOffice365Notes(serviceId, pageIndex, pageSize);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetOffice365UnprovisionedActivation()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetOffice365UnprovisionedActivation");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();
            var pageIndex = 0;
            var pageSize = 10;

            // Call WebAPi
            var apiResponse = Controller.GetOffice365UnprovisionedActivation(pageIndex, pageSize);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetOffice365UnprovisionedUpgrade()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetOffice365UnprovisionedUpgrade");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();
            var pageIndex = 0;
            var pageSize = 10;

            // Call WebAPi
            var apiResponse = Controller.GetOffice365UnprovisionedUpgrade(pageIndex, pageSize);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
        
        [TestMethod]
        public void Test_GetAutoRenewInfo()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetAutoRenewInfo");

            // Authenticate login & get token
            var userData = DefaultUserAuthData;
            userData.Login = "admin-cart@aruba.it";
            userData.Password = "123aruba";

            var respAuth = Authenticate(userData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();
            var companyId = 1;
            var serviceId = 258;

            // Call WebAPi
            var apiResponse = Controller.GetAutomaticRenewalSummary(companyId, serviceId);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetAutoRenewInfoDetails()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetAutoRenewInfoDetails");

            // Authenticate login & get token
            var userData = DefaultUserAuthData;
            userData.Login = "admin-cart@aruba.it";
            userData.Password = "123aruba";

            var respAuth = Authenticate(userData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();
            var companyId = 1;
            var serviceId = 254;

            // Call WebAPi
            var apiResponse = Controller.GetAutomaticRenewalDetails(companyId, serviceId);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_ExistsOffice365DomainName()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "ExistsOffice365DomainName");

            // Authenticate login & get token
            var userData = DefaultUserAuthData;
            userData.Login = "admin-cart@aruba.it";
            userData.Password = "123aruba";

            var respAuth = Authenticate(userData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var domainName = "test.aruba365.it";

            // Call WebAPi
            var apiResponse = Controller.GetDomainAvailability(domainName);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
        [TestMethod]
        public void test2() 
        {
            Regex formatLikeRegex = new Regex(@"((?<=(?<!\{))(\{))([^{}]*)(\})", RegexOptions.Compiled);
            MatchEvaluator eval = delegate (Match m)
            {
                var key = m.Value.Replace("{", "").Replace("}", "");
                string value;
                return new Dictionary<string, string>
            {
                    { "tenant", "3bea31eb-f6ce-4a42-988d-d0f0f3981800" },
                    { "clientId", "97979926-e053-433c-b47a-cfe0893faf70" },
                    { "redirectUri", "http://localhost" },
                    { "scopes", "offline_access Application.Read.All Application.ReadWrite.All DelegatedAdminRelationship.Read.All DelegatedAdminRelationship.ReadWrite.All Directory.AccessAsUser.All Directory.Read.All Directory.ReadWrite.All Domain.Read.All Domain.ReadWrite.All Group.Read.All Group.ReadWrite.All GroupMember.Read.All Member.Read.Hidden RoleManagement.Read.Directory RoleManagement.ReadWrite.Directory Sites.Read.All User.Read User.Read.All User.ReadBasic.All UserAuthenticationMethod.Read.All UserAuthenticationMethod.ReadWrite.All" },
                    { "state", "" }
                }.TryGetValue(key, out value) ? value : m.Value;
            };
            var result = formatLikeRegex.Replace("https://login.microsoftonline.com/{tenant}/oauth2/v2.0/authorize?client_id={clientId}&amp;response_type=code&amp;redirect_uri={redirectUri}&amp;response_mode=query&amp;scope={scopes}&amp;state={state}", eval).Replace("{{", "{").Replace("}}", "}");

            Console.WriteLine("");
        }

        [TestMethod]
        public void Test_SaveAndCreateClientRefreshToken()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "SaveAndCreateClientRefreshToken");

            // Authenticate login & get token
            var userData = DefaultUserAuthData;
            userData.Login = "admin-cart@aruba.it";
            userData.Password = "123aruba";

            var respAuth = Authenticate(userData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);
             //_ = "0.Aa8A9lGSX3rXukCmKt-vM0JQOSaZl5dT4DxDtHrP4Ik_r3AQAPY.AgABBAIAAADnfolhJpSnRYB1SVj-Hgd8AgDs_wUA9P_ntybFmHwjQa3k7vmgTPY56_dexqKgbzAoPEcsYxlfC5RWu_aNo5UcLyOcPfS5FKSU0LLu7b8H-NybCSUj1NNlgZrboaiaIAh8iRM_F_EwXXDwh7VLSjCQOcbgDxvGj3xM4Ix-7sw0HQpGMh3BZnbjqw5Fj8rP8J71RgKNfbnRnezTg37-uWr_z5hd_7ZxsAOCD2PAkrOIvqwuajC7cq8wDqAA0p7HmNQRQrTZSYNXYrlE8yPtlWYJp0B-RNHxg5x7a__X3FQ76VeQ-lpOLTG1K6t2P3nZ1QmDOnvithXsfKGR3BAjpZBOVOHk7KxBoFYUrXDCUPYBcbpBwIxeG3z-k2pGe3K70oBlk89uQYOdyhthaJPNljG9gHsh1uPtrJXeiZpX305gVhvjbjYY09pL752oiRrpQWupW7u3nU2AS56LgZAZjAMWWDywcxVldbln-s_cvIUz5PGafwFU5oViijiftj-O24fRRk-I886otGiAbwktkp2PX1ApaSRyei9QfdmCM502JwNQol0buz78fvThcJ2sjvvJ9qa9j9NrJrgkf87k7lBWHAtWV3rp81kXyzjsq-GkfDBlPSXgGsWDHwnVCPuuHX16n-9yX5jiZnbxEyXClLF1GA8URjWA8eoV1ePjvPeRo5sidrde0exiN8qcfojLWNuTMECiuThWgAwm5aep31lEWkzGQyYPywP9AzM0C0rY8tXqltsQWbyYndclkE29LeN0G4JRabr-ausQVSK-BdnQKut-TZ4DQSQgdE5zBtMVKEvuUJ2SHGiWktfqV7sEnoX3IxrM7p5yrrncIdvzM4DvcwCoGWNCCipPsVWgJI-myikUG1c27IYHfBfCt6GOiAErMWn55q33OUmNs-b6aEyD3Kgr2l91vL7Wf6-6GkrC8Io5FvzUZgFnH4cHmLL14Aa5-wJblz8Ti7TWpSWkHufa3har3sux0PrViqsA8Jv0SHk1rbf8nFRY40VS_WpvocUA881W2sAOlb2nbUTBJhp-Pd0xpTgBQ7wF_t2B14JCKSzaa5ScX9-8fdJLZ4rgCDiyUm1m6CgHbxZQ7w3Uyv__81Qwa8t9WmmBAsYXTsq0fJA3mTstxg";
            // Prepare ApiRequest
            Guid guid = new Guid("481d6350-b6bf-43c5-823a-39097b96c6e0");
            string code = "0.Aa8A9lGSX3rXukCmKt-vM0JQOSaZl5dT4DxDtHrP4Ik_r3AdAXI.AgABBAIAAADnfolhJpSnRYB1SVj-Hgd8AgDs_wUA9P82Q9N8l90OXJ_LXtBM0HcHrZcsp7RzopylWnWXcC9XS9HRVC7WKwxxc3_klX_FGj6sRTduxhi-e8Nd35B7B4tB3lsOUKhFRp17NKN28eItSJku4nFmUPPdwbAsMj0WkgZt_HSf41GWgMkyMF0ZYL4hp28GNjPTmCQ-6HqLgMJ3-ClfaBGvHBqBDMDukrpOk6iQfxuGb53oAUk5vpshSvPo2Rd1i73zY_kVZy3cyBeHqTnsk8yp-huHv6LYJo5caLT8whLBxKXeHb81KBSk52gqSKAqBqwxdXYPpB-l-00MmJo9bSsFoD11oMp_3oAFSbtZ-Rue_0e858GMY8IxdJPLUEwcLNxHSTW9Bb-r0IE93jd0gdB_B5LWr_QXcRFKDzRpmM5LZkdNY3EBCyAkrXHNlGXhW86JVbUrAotxaCS75n8sGmwk0LbQrxgCVQqb7kWxk6cJhuD6UU6-2Qy2XJMW7Ee6AewXKw65p7wf50DVSWVNnkJzm5WkMXiM90piguGkpbLT0ShZxzN2uOtnwUCE9i0h3azki3vfUHtkWba7x1M9iCc4TNXc1lpmSguuaGkRg12rfs7wWF1oNXYQyVYOhPKyVoPqmDEWIAhYVz6LkLae3g4OLWtTEf07uymk8HjbCw252Dk0QW2lcjwywJfj0JyC0YETg6c2ZHT37KM-iw0vyBqwTo13GJqd0t-lJPbZjDsH72Gz0Wo4om7x1nd1BxMGrwkmQY2L9HdHXwnZraacZi8u0UgleCuinkm4QOeItZcLAf87WQS5fu9irlJ12lvlfIVSCwuXiHnnqFjnEQhw0WRwkP1CjhZ5UDLdLROiWjaNMv4RP9b2zcF9DCm_BxK1SjS_Ire-juF466T7PHZEa94ARePapBOtLN4wu49r8-x-i8h0b4msRglh6S0TnwrBi_8Dh0p3tIeYnLShXmlEIBuEaXa_IRCc6ZDXtSwks5fFzmcYE0x5ZWFCFACC5M1pyVzkU-siKgHme1yzrpxeSoxVuqrrDEFutyGMJwECAu7LMIpzAxiSeI8BW0uDgDTG64J8RwvmQWJZ18YlKWhnqQ"; 

            // Call WebAPi
            var apiResponse = Controller.SaveAndCreateClientRefreshToken(new SaveRefreshTokenClientRequest
            {
                code = code,
                guid = guid
            });
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetMSAuthorizationLinkByGuid()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetMSAuthorizationLinkByGuid");

            // Authenticate login & get token
            var userData = DefaultUserAuthData;
            userData.Login = "admin-cart@aruba.it";
            userData.Password = "123aruba";

            var respAuth = Authenticate(userData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            Guid guid = new Guid("2fe32857-eac5-4647-884d-5130dd5f0b4e");

            // Call WebAPi
            var apiResponse = Controller.GetMSAuthorizationLinkByGuid(guid);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetOffice365Statistics()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetOffice365Statistics");

            // Authenticate login & get token
            var userData = DefaultUserAuthData;
            userData.Login = "admin-cart@aruba.it";
            userData.Password = "123aruba";

            var respAuth = Authenticate(userData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            DateTime dateFrom = (DateTime.Now).Date.AddHours(-1).AddDays(-365);
            DateTime dateTo = (DateTime.Now).Date.AddDays(1).AddHours(-1);


            // Call WebAPi
            var apiResponse = Controller.GetOffice365Statistics(dateFrom, dateTo);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_PutOffice365PasswordChange_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Put, "PutOffice365PasswordChange");

            DefaultUserAuthData.Login = "24884@aruba.it";
            DefaultUserAuthData.Password = "123aruba";

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var changePassword = new ChangeOffice365Password
            {
                Operator = "123456@aruba.it",
                ServiceID = 2701
            };

            // Call WebAPi
            var apiResponse = Controller.PutOffice365PasswordChange(changePassword);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
    }
}
