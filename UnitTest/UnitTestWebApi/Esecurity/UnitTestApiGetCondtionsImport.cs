using System;
using System.Collections.Generic;
using System.Net.Http;
using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.WebApi.ESecurity.Controllers.Spid;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTestApiGetCondtionsImport : UnitTest_WebApi_Base<SpidController>
    {
        [TestInitialize]
        public void Init()
        {

            // Configure controller
            ConfigureController(HttpMethod.Get, "GetConditionsImport");

            // Authenticate login & get token
            var respAuth = Authenticate(new UserAuthData()
            {
                Login = "external-spid@aruba.it",
                Password = "123aruba",
                CompanyCode = "ARUBA",
                RequiredBrandCodes = null,
                RequiredSubjectTypes = null,
                RequiredRoles = null,
            });
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);
        }

        [TestMethod]
        public void Test_IMPCDRL22_Individual()
        {
            var request = Create("IMPCDRL22", SpidIdentityType.SPID_IDENTITY_INDIVIDUAL, false, false);
            var apiResponse = Controller.GetConditionsImport(request);

            Assert.IsTrue(apiResponse.Success);
            Assert.IsNotNull(apiResponse.Body);
            Assert.AreEqual(apiResponse.Body.AIDPFounded, string.Empty);
            Assert.IsFalse(apiResponse.Body.NewOrdersRequirePayments);
            Assert.IsTrue(apiResponse.Body.RequireNewLogin);
            Assert.IsFalse(apiResponse.Body.ExistsSPIDService);
            Assert.AreEqual(apiResponse.Body.LoginFounded, string.Empty);
            Assert.IsFalse(apiResponse.Body.ExistsLogin);
        }

        [TestMethod]
        public void Test_IMPCDRL22_Legal()
        {
            var request = Create("IMPCDRL22", SpidIdentityType.SPID_IDENTITY_LEGAL, false, false);
            var apiResponse = Controller.GetConditionsImport(request);

            Assert.IsTrue(apiResponse.Success);
            Assert.IsNotNull(apiResponse.Body);
            Assert.IsFalse(apiResponse.Body.ExistsSPIDService);
            Assert.IsFalse(apiResponse.Body.ExistsLogin);
            Assert.IsTrue(apiResponse.Body.NewOrdersRequirePayments);
            Assert.IsTrue(apiResponse.Body.RequireNewLogin);
            Assert.AreEqual(apiResponse.Body.AIDPFounded, string.Empty);
            Assert.AreEqual(apiResponse.Body.LoginFounded, string.Empty);
        }


        [TestMethod]
        public void Test_GetConditionsImport_JSON()
        {
            PostImportSpidServiceRequest t = Newtonsoft.Json.JsonConvert.DeserializeObject<PostImportSpidServiceRequest>("{	\"CustomerData\": {		\"CustomerType\": 3,		\"BusinessName\": \"IT12345678901\",		\"VATNumber \": \"IT12345678901\",		\"Address\": \"VIA\",		\"City\": \"bibbiena\",		\"PR\": \"AR\",		\"ZIPCode\": \"52011\",		\"CoutryCode\": \"IT\",		\"CellPhoneNumber\": \"+39333123456\",		\"TelNumber\": \"+39333123456\",		\"Email\": \"test@test.it\"	},	\"IdentityService\": {		\"IdentityTypeCode\": \"SPID_IDENTITY_LEGAL\",		\"IdentityID\": \"AIDP0000000001\",		\"ExpiresDate\": \"2025-05-06T09:01:54.7992419+02:00\",		\"DurationYears\": 2,				\"EncriptedIdentityID\": \"aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa\"	},	\"OptServices\": [				{			\"OTPType\": 1,			\"ExpireDate\": \"2025-05-20T11:55:13.874549+02:00\",			\"DurationYears\": 2,			\"CredentialID\": \"1\"		}	],	\"Contracts\": [		{			\"ContractId\": 18,			\"ContractTypeCode\": \"T\",			\"ChannelType\": 1,			\"Consensus\": true		},	{			\"ContractId\": 36,			\"ContractTypeCode\": \"E\",			\"ChannelType\": 2,			\"Consensus\": true		},		{			\"ContractId\": 40,			\"ContractTypeCode\": \"M\",			\"ChannelType\": 1,			\"Consensus\": false		},		{			\"ContractId\": 44,			\"ContractTypeCode\": \"P\",			\"ChannelType\": 1,			\"Consensus\": true		}	],	\"SendMailOrderConfirm\": true,	\"SendMailNewCustomerCredentials\": true,	\"UseCustomTemplateForNotifications\": true,	\"ConventionCode\": \"IMPFORUM18\"}");            
            var apiResponse = Controller.GetConditionsImport(t);

            Assert.IsTrue(apiResponse.Success);
            Assert.IsNotNull(apiResponse.Body);
            Assert.IsFalse(apiResponse.Body.ExistsSPIDService);
            Assert.IsFalse(apiResponse.Body.ExistsLogin);
            Assert.IsTrue(apiResponse.Body.NewOrdersRequirePayments);
            Assert.IsTrue(apiResponse.Body.RequireNewLogin);
            Assert.AreEqual(apiResponse.Body.AIDPFounded, string.Empty);
            Assert.AreEqual(apiResponse.Body.LoginFounded, string.Empty);
        }

        [TestMethod]
        public void Test_IMPCDRL22_Individual_AddL3()
        {
            var request = Create("IMPCDRL22", SpidIdentityType.SPID_IDENTITY_INDIVIDUAL, false, true);
            var apiResponse = Controller.GetConditionsImport(request);

            Assert.IsTrue(apiResponse.Success);
            Assert.IsNotNull(apiResponse.Body);
            Assert.IsFalse(apiResponse.Body.ExistsSPIDService);
            Assert.IsFalse(apiResponse.Body.ExistsLogin);
            Assert.IsTrue(apiResponse.Body.NewOrdersRequirePayments);
            Assert.IsTrue(apiResponse.Body.RequireNewLogin);
            Assert.AreEqual(apiResponse.Body.AIDPFounded, string.Empty);
            Assert.AreEqual(apiResponse.Body.LoginFounded, string.Empty);
        }


        [TestMethod]
        public void Test_IMPCDRL22_Individual_AddOtp()
        {
            var request = Create("IMPCDRL22", SpidIdentityType.SPID_IDENTITY_INDIVIDUAL, true, false);
            var apiResponse = Controller.GetConditionsImport(request);

            Assert.IsTrue(apiResponse.Success);
            Assert.IsNotNull(apiResponse.Body);
            Assert.IsFalse(apiResponse.Body.ExistsSPIDService);
            Assert.IsFalse(apiResponse.Body.ExistsLogin);
            Assert.IsTrue(apiResponse.Body.NewOrdersRequirePayments);
            Assert.IsTrue(apiResponse.Body.RequireNewLogin);
            Assert.AreEqual(apiResponse.Body.AIDPFounded, string.Empty);
            Assert.AreEqual(apiResponse.Body.LoginFounded, string.Empty);
        }

        [TestMethod]
        public void Test_FakeConv()
        {
            var request = Create("Fake", SpidIdentityType.SPID_IDENTITY_LEGAL, true, false);
            var apiResponse = Controller.GetConditionsImport(request);

            Assert.IsFalse(apiResponse.Success);
            Assert.IsNull(apiResponse.Body);
            Assert.AreEqual(apiResponse.ResultCode, "-1");
            Assert.AreNotEqual(apiResponse.ResultMessage, string.Empty);
        }


        private PostImportSpidServiceRequest Create(string conv, SpidIdentityType type, bool addOtp, bool addL3)
        {
            DateTime activeDate = new DateTime(2022, 07, 1, 0, 0, 0, 0);
            DateTime expireDate = new DateTime(2023, 07, 1, 0, 0, 0, 0);
            // Call WebAPI
            var request = new PostImportSpidServiceRequest()
            {
                Contracts = new List<ContractConsensus>()
                {
                    new ContractConsensus()
                    {
                        ChannelType = GdprContractsConsensusChannelType.All,
                        Consensus = true,
                        ContractId = 18,
                        ContractTypeCode = "T"
                    },
                    new ContractConsensus()
                    {
                        ChannelType = GdprContractsConsensusChannelType.All,
                        Consensus = true,
                        ContractId = 36,
                        ContractTypeCode = "E"
                    },
                       new ContractConsensus()
                    {
                        ChannelType = GdprContractsConsensusChannelType.All,
                        Consensus = true,
                        ContractId = 40,
                        ContractTypeCode = "M"
                    },
                    new ContractConsensus()
                    {
                        ChannelType = GdprContractsConsensusChannelType.All,
                        Consensus = true,
                        ContractId = 44,
                        ContractTypeCode = "P"
                    },
                },
                OptServices = new List<SpidOTPServices>() {
                    new SpidOTPServices()
                    {
                        CredentialID = "1",
                        DurationYears = 1,
                        ExpireDate = expireDate,
                        OTPType = SpidOtpType.SPID_OTP_MOBILE,
                        //ActivatedDate = activeDate
                    }
                },
                RequestClientIp = null,
                SendMailNewCustomerCredentials = true,
                SendMailOrderConfirm = true,
                UseCustomTemplateForNotifications = false,
                ConventionCode = conv,
            };

            if (type.Equals(SpidIdentityType.SPID_IDENTITY_INDIVIDUAL))
            {
                request.IdentityService = new IdentityService()
                {
                    IdentityTypeCode = SpidIdentityType.SPID_IDENTITY_INDIVIDUAL,
                    IdentityID = "AIDP0000000001",
                    //ActivatedDate = activeDate,
                    ExpiresDate = expireDate,
                    DurationYears = 1,
                    EncryptedIdentityID = "TESTAIDP",
                };

                request.CustomerData = new SpidImportDemographicData()
                {
                    CustomerType = 1,
                    //FirstName = "FirstName",
                    //LastName = "LastName",
                    BusinessName = string.Empty,
                    //FiscalCode = "TSTTST80A01L378E",
                    VATNumber = string.Empty,
                    Address = "Address",
                    City = "Naples",
                    PR = "NA",
                    ZIPCode = "Z300",
                    CoutryCode = "IT",
                    CellPhoneNumber = "+39333123456",
                    TelNumber = "+39333123456",
                    Email = "test@test.it",
                };
            }

            if (type.Equals(SpidIdentityType.SPID_IDENTITY_LEGAL))
            {
                request.IdentityService = new IdentityService()
                {
                    IdentityTypeCode = SpidIdentityType.SPID_IDENTITY_LEGAL,
                    IdentityID = "AIDP0000000001",
                    //ActivatedDate = activeDate,
                    ExpiresDate = expireDate,
                    DurationYears = 1,
                    EncryptedIdentityID = "TESTAIDP",
                };

                request.CustomerData = new SpidImportDemographicData()
                {
                    CustomerType = 3,
                    BusinessName= "IT12345678901",
                    VATNumber = "IT12345678901",
                    Address= "VIA",
                    City= "bibbiena",
                    PR= "AR",
                    ZIPCode= "52011",
                    CoutryCode= "IT",
                    CellPhoneNumber= "+39333123456",
                    TelNumber= "+39333123456",
                    Email= "test@test.it"
                };
            }

            if (addOtp)            
                request.OptServices.Add(
                    new SpidOTPServices()
                    {
                        CredentialID = "2",
                        DurationYears = 1,
                        OTPType = SpidOtpType.SPID_OTP_USB,
                        ActivatedDate = activeDate,
                        ExpireDate = expireDate,
                    }
                );

            if (addL3)
            {
                request.L3Services = new List<SpidL3Services>() { 
                    new SpidL3Services()
                    {
                        CredentialID = "2",
                        DurationYears = 1,
                        Type = SpidL3Type.SPID_L3_ASSOCIATION,
                        ExpireDate = expireDate,
                        ActivatedDate = activeDate,                        
                    }
                };
            }

            return request;
        }
    }
}
