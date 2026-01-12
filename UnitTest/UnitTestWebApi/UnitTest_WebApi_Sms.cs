using Aruba.Interfaces.Common;
using Aruba.WebApi.Sms.Controllers.Sms;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System.Net.Http;
using DTO = Aruba.Business.DTO;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_Sms : UnitTest_WebApi_Base<SmsController>
    {
        [TestMethod]
        public void Test_GetProfileList_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetProfileList");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            //var login = "9221219@aruba.it";
            var login = "10769628@aruba.it";
            var apiResponse = Controller.GetProfileList(null, login);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_PostSmsOrder_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "PostSmsOrder");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var order = new DTO.CustomerOrder
            {
                Order = new DTO.Order
                {
                    CustomerCode = "123456",
                    BrandCode = "Aruba",
                    CompanyCode = "Aruba",
                    OrderElements = new List<DTO.OrderElement>
                    {
                        new DTO.OrderElement
                        {
                            ElementNumber = 1,
                            ParentElementNumber = null,
                            Periods = 1,
                            ProductCode = "SMS-50",
                            Quantity = 1,
                            ProvisioningParameters = new List<DTO.OrderElementProvisioningParameter>
                            {
                                new DTO.OrderElementProvisioningParameter
                                {
                                    ParameterName = "SmsProfileId",
                                    ParameterValue = "123456"
                                },
                                new DTO.OrderElementProvisioningParameter
                                {
                                    ParameterName = "SmsDomainName",
                                    ParameterValue = "test.com"
                                }
                            }
                        }
                    },
                    ContractSignatures = new List<DTO.LegalContractSignature>
                    {
                        new DTO.LegalContractSignature
                        {
                            ContractCode = "SMS_VESS", // "SMS_CGC",
                            IsSigned = true
                        }
                    }
                }
            };

            var apiResponse = Controller.PostSmsOrder(order);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetCustomerSmsProfileList_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetCustomerSmsProfileList");

            DefaultUserAuthData.Login = "10771208@aruba.it";
            DefaultUserAuthData.Password = "Aruba123456_";
            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            
            var apiResponse = Controller.GetCustomerSmsProfileList(1, 5, "ExpirationDate", "Desc");
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetCustomerSmsProfileDetails_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetCustomerSmsProfileList");

            DefaultUserAuthData.Login = "10769628@aruba.it";
            DefaultUserAuthData.Password = "Aruba123456_";
            int profilId = 51256;
            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI

            var apiResponse = Controller.GetCustomerSmsProfileDetails(profilId);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }


        [TestMethod]
        public void Test_PostNewSmsPassword_OK()
        {
            // Configure controller

            ConfigureController(HttpMethod.Post, "PostNewSmsPassword");

             
            DefaultUserAuthData.Login = "10769628@aruba.it";//10769628@aruba.it;Sms1000000054 ; Aruba123456_  // "10769628@aruba.it"; Sms1000000055 ;Aruba123456_
            DefaultUserAuthData.Password = "Aruba123456_";
            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var smsResetPassword = new DTO.SmsResetPassword()
            {
                UserName = "10769628@aruba.it",
                //SmsLogin = "SMS1000000055",
                SmsLogin = "Sms1000000137",
                //NewPassword = new Aruba.SecureString("nB8&F[y26qW^!7")
                //NewPassword = new Aruba.SecureString("mA9&E]t15wQ^!6")
                NewPassword = new Aruba.SecureString("AndromeDA159$")
            };
    

            var apiResponse = Controller.PostNewSmsPassword(smsResetPassword);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

            //Sms467879 non esiste
            smsResetPassword = new DTO.SmsResetPassword()
            {
                UserName = "10769628@aruba.it",
                SmsLogin = "Sms1100000055",
                NewPassword = new Aruba.SecureString("mA9&E]t15wQ^!6")
            };


            apiResponse = Controller.PostNewSmsPassword(smsResetPassword);
            Assert.IsFalse(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

            //Sms46827 di un'altra login
            smsResetPassword = new DTO.SmsResetPassword()
            {
                UserName = "6976920@aruba.it",
                SmsLogin = "Sms46827",
                NewPassword = new Aruba.SecureString("12345678")
            };


            apiResponse = Controller.PostNewSmsPassword(smsResetPassword);
            Assert.IsFalse(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

        }

        [TestMethod]
        public void Test_PostNewSmsPassword_KO()
        {

            // Configure controller
            ConfigureController(HttpMethod.Post, "PostNewSmsPassword");

            //context       = loginA 
            //request.login = loginB 
            //smsLogin      = loginB 
            //--> blocca PostSsoRequest.CheckOwnerDataCompanyUser (WorkflowOperationException)

            // Authenticate login & get token
            DefaultUserAuthData.Login = "6976782@aruba.it";
            DefaultUserAuthData.Password = "4tb8psdd7l";
            var contex = ModelInterfaceBase.GetUserContext(DefaultCompanyCode, DefaultUserAuthData.Login);

            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);


            var smsResetPassword = new DTO.SmsResetPassword()
            {
                UserName = "6976920@aruba.it",
                SmsLogin = "Sms46787",
                NewPassword = new Aruba.SecureString("12345678")
            };


            var apiResponse = Controller.PostNewSmsPassword(smsResetPassword);
            Assert.IsFalse(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

        }


        [TestMethod]
        public void Test_PostNewSmsPassword_KO2()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostNewSmsPassword");

            //context       = loginA 
            //request.login = loginA
            //smsLogin      = loginB 
            //--> blocca il controllo specifico "Error: request login and sms login are different"

            // Authenticate login & get token
            DefaultUserAuthData.Login = "6976782@aruba.it";
            DefaultUserAuthData.Password = "4tb8psdd7l";
            var contex = ModelInterfaceBase.GetUserContext(DefaultCompanyCode, DefaultUserAuthData.Login);

            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);


            var smsResetPassword = new DTO.SmsResetPassword()
            {
                UserName = "6976920@aruba.it",
                SmsLogin = "Sms46827",
                NewPassword = new Aruba.SecureString("12345678")
            };


            var apiResponse = Controller.PostNewSmsPassword(smsResetPassword);
            Assert.IsFalse(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

        }

        [TestMethod]
        public void Test_PostResendActivationCode_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostResendActivationCode");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var profile = new DTO.SmsResendActivationCodeRequest { ProfileName = "Sms48446" };
            var apiResponse = Controller.PostResendActivationCode(profile);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetSmsOperatorDetail_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetProfileList");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var profileName = "Sms48902";
            var apiResponse = Controller.GetSmsOperatorDetail(profileName);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }


        [TestMethod]
        public void Test_GetCheckUserAllowed_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetCheckUserAllowed");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var login = "24884@aruba.it";
            var apiResponse = Controller.GetCheckUserAllowed(login);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetSmsAutoRenewPackages_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetSmsAutoRenewPackage");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI            
            var apiResponse = Controller.GetSmsAutoRenewPackage();
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_PutSmsAutoRenew_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Put, "PutSmsAutomaticRenewal");

            DefaultUserAuthData.Login = "6552063@aruba.it";
            DefaultUserAuthData.Password = "123aruba";
            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            DTO.SmsAutomaticRenewal model = new Aruba.Business.DTO.SmsAutomaticRenewal();
            model.Enable = true;
            model.DeviceId = 1905726;
            model.DeviceType = DTO.Enums.DeviceType.CreditCard;
            model.IDVarianteArticolo = 38;
            model.AutoRenewLimit = 10;
            model.ServiceId = 46414;
            
            // Call WebAPI
            var apiResponse = Controller.PutSmsAutomaticRenewal(model);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_PutPutSmsSubAccountUserData()
        {
            // Configure controller
            ConfigureController(HttpMethod.Put, "PutSmsSubAccountUserData");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI            
            var apiResponse = Controller.PutSmsSubAccountUserData(10849256);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
    }
}