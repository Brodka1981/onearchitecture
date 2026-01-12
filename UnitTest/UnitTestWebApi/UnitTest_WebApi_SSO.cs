using Microsoft.VisualStudio.TestTools.UnitTesting;
using Aruba.Workflow.WebApi.Controllers.SSO;
using System.Net.Http;
using Aruba.Business.DTO;
using System.Collections.Generic;
using Aruba.Interfaces.Common;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_SSO : UnitTest_WebApi_Base<SsoController>
    {
        [TestMethod]
        public void PostSsoRequest_Fatture()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "PostSsoRequest");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthDataWebSol);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();

            var ssoRequest = new SsoRequest()
            {
            CompanyCode = DefaultCompanyCodeWebSol,
            UserName = DefaultLoginWebSol,
            SsoType = "invoice"
            };

            var apiResponse = Controller.PostSsoRequest(ssoRequest);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
            Assert.IsTrue(apiResponse.Body.HttpUrl.Contains("fatture.9netweb.it"), "Web api error: {0}", apiResponse.ResultMessage);

        }

        [TestMethod]
        public void DestinationAuthMode_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "DestinationAuthMode");

            UserAuthData userAuth = new UserAuthData()
            {
                Login = "admin-cart@aruba.it",
                Password = "123aruba",
                CompanyCode = DefaultCompanyCode
            };
            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();

            var apiResponse = Controller.DestinationAuthMode("Ciao1");

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
          //  Assert.IsTrue(apiResponse.Body.HttpUrl.Contains("fatture.9netweb.it"), "Web api error: {0}", apiResponse.ResultMessage);

        }
        

        [TestMethod]
        public void CiamToken_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "CiamToken");

            UserAuthData userAuth = new UserAuthData()
            {
                Login = "admin-cart@aruba.it",
                Password = "123aruba",
                CompanyCode = DefaultCompanyCode
            };
            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();
            CiamTokenRequest ciamTokenRequest = new CiamTokenRequest();
            ciamTokenRequest.CerberoTokenOrPassword = "2ec603dc-bb0c-4524-ba22-cf6603d9a095.Q0QjJ38QuDMmE0jgCjKcFAlq/5Qc1Jm3InG2f1LyewA=";
            ciamTokenRequest.Username = "10851842@aruba.it";

            var apiResponse = Controller.CiamToken(ciamTokenRequest);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
            //  Assert.IsTrue(apiResponse.Body.HttpUrl.Contains("fatture.9netweb.it"), "Web api error: {0}", apiResponse.ResultMessage);

        }

        [TestMethod]
        public void PostSsoRequest_AreaClientiPec()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "PostSsoRequest");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthDataWebSol);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();

            var ssoRequest = new SsoRequest()
            {
                CompanyCode = DefaultCompanyCodeWebSol,
                UserName = DefaultLoginWebSol,
                SsoType = "client_area_pec"
            };

            var apiResponse = Controller.PostSsoRequest(ssoRequest);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
            Assert.IsTrue(apiResponse.Body.HttpUrl.Contains("areaclienti.pec.it/AreaClienti/ControlPanel"), "Web api error: {0}", apiResponse.ResultMessage);
        }


        [TestMethod]
        public void PostSsoRequest_Assistenza9NET()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "PostSsoRequest");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthDataWebSol);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();

            var ssoRequest = new SsoRequest()
            {
                CompanyCode = DefaultCompanyCodeWebSol,
                UserName = DefaultLoginWebSol,
                SsoType = "customercare"
            };

            var apiResponse = Controller.PostSsoRequest(ssoRequest);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
            //Assert.IsTrue(apiResponse.Body.HttpUrl.Contains("usertoken"), "Web api error: {0}", apiResponse.ResultMessage);

        }

        [TestMethod]
        public void PostSsoRequest_Webmail()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "PostSsoRequest");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthDataWebSol);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();
            var addPar = new List<SsoRequestParameter>();
            addPar.Add(new SsoRequestParameter()
            {
                Name = "domain",
                Value = "websol.com"
            });

            var ssoRequest = new SsoRequest()
            {
                CompanyCode = DefaultCompanyCodeWebSol,
                UserName = DefaultLoginWebSol,
                SsoType = "webmail",
                AdditionalParameters = addPar
            };

            var apiResponse = Controller.PostSsoRequest(ssoRequest);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
            //Assert.IsTrue(apiResponse.Body.HttpUrl.Contains("usertoken"), "Web api error: {0}", apiResponse.ResultMessage);

        }

        [TestMethod]
        public void PostSsoRequest_CloudTechnicPanel()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "PostSsoRequest");

            var userAuth = new UserAuthData
            {
                CompanyCode = "ARUBA",
                Login = "10772000@aruba.it",
                Password = "123456Abc!"
            };
            // Authenticate login & get token
            var respAuth = Authenticate(userAuth);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();
            var addPar = new List<SsoRequestParameter>();
            addPar.Add(new SsoRequestParameter()
            {
                Name = "UserId",
                Value = "23045"
            });
            addPar.Add(new SsoRequestParameter()
            {
                Name = "UserName",
                Value = "ARU-90780"
            });

            var ssoRequest = new SsoRequest()
            {
                CompanyCode = userAuth.CompanyCode,
                BrandCode = "Aruba",
                UserName = userAuth.Login,
                SsoType = "cloudTechnicPanelOtpActive",
                AdditionalParameters = addPar
            };

            var apiResponse = Controller.PostSsoRequest(ssoRequest);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
            //Assert.IsTrue(apiResponse.Body.HttpUrl.Contains("usertoken"), "Web api error: {0}", apiResponse.ResultMessage);

        }

        [TestMethod]
        public void PostSsoRequest_CloudChangePassword()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "PostSsoRequest");

            var userAuth = new UserAuthData
            {
                CompanyCode = "ARUBA",
                Login = "10766075@aruba.it",
                Password = "1Qaz2Wsx"
            };
            // Authenticate login & get token
            var respAuth = Authenticate(userAuth);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();
            var addPar = new List<SsoRequestParameter>();
            addPar.Add(new SsoRequestParameter()
            {
                Name = "UserId",
                Value = "23053"
            });
            addPar.Add(new SsoRequestParameter()
            {
                Name = "UserName",
                Value = "ARU-24053"
            });

            var ssoRequest = new SsoRequest()
            {
                CompanyCode = userAuth.CompanyCode,
                BrandCode = "Aruba",
                UserName = userAuth.Login,
                SsoType = "cloudchangepassword",
                AdditionalParameters = addPar
            };

            var apiResponse = Controller.PostSsoRequest(ssoRequest);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
            //Assert.IsTrue(apiResponse.Body.HttpUrl.Contains("usertoken"), "Web api error: {0}", apiResponse.ResultMessage);

        }



        [TestMethod]
        public void PostSsoRequest_Sms()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "PostSsoRequest");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();
            var addPar = new List<SsoRequestParameter>();
            addPar.Add(new SsoRequestParameter
            {
                Name = "Pwd",
                Value = new Aruba.SecureString("97a970b06580fbb93c8ef894117fe2d2").SecureData
            });
            addPar.Add(new SsoRequestParameter
            {
                Name = "User",
                Value = "SMS1000000143"
            });

            var ssoRequest = new SsoRequest()
            {
                CompanyCode = "ARUBA",
                BrandCode = "ARUBA",
                UserName = "10771059@aruba.it",
                SsoType = "SMS",
                AdditionalParameters = addPar
            };

            var apiResponse = Controller.PostSsoRequest(ssoRequest);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

        }

        [TestMethod]
        public void PostSsoRequest_SmsPanel()
        {

            // Configure controller
            ConfigureController(HttpMethod.Get, "PostSsoRequest");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();
            var addPar = new List<SsoRequestParameter>();
            addPar.Add(new SsoRequestParameter
            {
                Name = "smsLogin",
                //Value = "Sms1000000055"
                //Value = "Sms1000000118"
                //Value = "Sms1000000121@smscustomersDEV.aruba.it"
                //Value = "Sms1000000121"
                Value = "SMS1000000143"
            });

            var ssoRequest = new SsoRequest()
            {
                CompanyCode = "ARUBA",
                BrandCode = "ARUBA",
                //UserName = "10769628@aruba.it",
                UserName = "10771059@aruba.it",
                SsoType = "smsPanel",
                AdditionalParameters = addPar
            };

            var apiResponse = Controller.PostSsoRequest(ssoRequest);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

            //////////////////////////////////////////////////////////////////////////////////////////////////////////////////

            //SMS43556 SMS ARUBA not trendoo -->!apiResponse.Success

            apiRequest = GetDefaultApiRequest();
            addPar = new List<SsoRequestParameter>();
            addPar.Add(new SsoRequestParameter
            {
                Name = "smsLogin",
                Value = "SMS43556"
            });

            ssoRequest = new SsoRequest()
            {
                CompanyCode = "ARUBA",
                BrandCode = "ARUBA",
                UserName = "24884@aruba.it",
                SsoType = "smsPanel",
                AdditionalParameters = addPar
            };

            apiResponse = Controller.PostSsoRequest(ssoRequest);
            Assert.IsTrue(!apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

            //////////////////////////////////////////////////////////////////////////////////////////////////////////////////

            //SMS43566 SMS RIVENDITORI not trendoo -->!apiResponse.Success

            apiRequest = GetDefaultApiRequest();
            addPar = new List<SsoRequestParameter>();
            addPar.Add(new SsoRequestParameter
            {
                Name = "smsLogin",
                Value = "SMS43566"
            });

            ssoRequest = new SsoRequest()
            {
                CompanyCode = "ARUBA",
                BrandCode = "ARUBA",
                UserName = "24884@aruba.it",
                SsoType = "smsPanel",
                AdditionalParameters = addPar
            };

            apiResponse = Controller.PostSsoRequest(ssoRequest);
            Assert.IsTrue(!apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

            //////////////////////////////////////////////////////////////////////////////////////////////////////////////////

            apiRequest = GetDefaultApiRequest();
            addPar = new List<SsoRequestParameter>();
            addPar.Add(new SsoRequestParameter
            {
                Name = "smsLogin",
                Value = "Sms46730"
            });

            ssoRequest = new SsoRequest()
            {
                CompanyCode = "ARUBA",
                BrandCode = "ARUBA",
                UserName = "6976920@aruba.it",
                SsoType = "smsPanel",
                AdditionalParameters = addPar
            };

            apiResponse = Controller.PostSsoRequest(ssoRequest);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

        }


        [TestMethod]
        public void PostSsoRequest_SmsPanel2()
        {

            // Configure controller
            ConfigureController(HttpMethod.Get, "PostSsoRequest");

            //////////////////////// auth with customer login

            // Authenticate login & get token
            DefaultUserAuthData.Login = "6976920@aruba.it";
            DefaultUserAuthData.Password = "L4cX750h7e";
            var contex = ModelInterfaceBase.GetUserContext(DefaultCompanyCode, DefaultUserAuthData.Login);

            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);


            var apiRequest = GetDefaultApiRequest();
            var addPar = new List<SsoRequestParameter>();
            addPar.Add(new SsoRequestParameter
            {
                Name = "smsLogin",
                Value = "Sms46730"
            });

            var ssoRequest = new SsoRequest()
            {
                CompanyCode = "ARUBA",
                BrandCode = "ARUBA",
                UserName = "6976920@aruba.it",
                SsoType = "smsPanel",
                AdditionalParameters = addPar
            };

            var apiResponse = Controller.PostSsoRequest(ssoRequest);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);


        }


        [TestMethod]
        public void PostSsoRequest_SmsPanel3()
        {

            // Configure controller
            ConfigureController(HttpMethod.Get, "PostSsoRequest");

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


            var apiRequest = GetDefaultApiRequest();
            var addPar = new List<SsoRequestParameter>();
            addPar.Add(new SsoRequestParameter
            {
                Name = "smsLogin",
                Value = "Sms46730"
            });

            var ssoRequest = new SsoRequest()
            {
                CompanyCode = "ARUBA",
                BrandCode = "ARUBA",
                UserName = "6976920@aruba.it",
                SsoType = "smsPanel",
                AdditionalParameters = addPar
            };

            var apiResponse = Controller.PostSsoRequest(ssoRequest);
            Assert.IsTrue(!apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

        }


        [TestMethod]
        public void PostSsoRequest_SmsPanel4()
        {
             // Configure controller
            ConfigureController(HttpMethod.Get, "PostSsoRequest");

            //context       = loginA
            //request.login = loginA
            //smsLogin      = loginB
            //--> blocca il controllo specifico "Error: request login and sms login are different"

            // Authenticate login & get token
            DefaultUserAuthData.Login = "3883162@aruba.it";
            DefaultUserAuthData.Password = "123aruba";
            var contex = ModelInterfaceBase.GetUserContext(DefaultCompanyCode, DefaultUserAuthData.Login);

            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);


            var apiRequest = GetDefaultApiRequest();
            var addPar = new List<SsoRequestParameter>();
            addPar.Add(new SsoRequestParameter
            {
                Name = "smsLogin",
                Value = "Sms55228"
            });

            var ssoRequest = new SsoRequest()
            {
                CompanyCode = "ARUBA",
                BrandCode = "ARUBA",
                UserName = "3883162@aruba.it",
                SsoType = "smsPanel",
                AdditionalParameters = addPar
            };

            var apiResponse = Controller.PostSsoRequest(ssoRequest);
            Assert.IsTrue(!apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

        }

        [TestMethod]
        public void PostSsoRequest_Office365Renew()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "PostSsoRequest");

            //context       = loginA
            //request.login = loginA
            //smsLogin      = loginB
            //--> blocca il controllo specifico "Error: request login and sms login are different"

            // Authenticate login & get token
            //DefaultUserAuthData.Login = "24884@aruba.it";
            //DefaultUserAuthData.Password = "123Aruba";
            var contex = ModelInterfaceBase.GetUserContext(DefaultCompanyCode, DefaultUserAuthData.Login);

            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);


            var apiRequest = GetDefaultApiRequest();
            var addPar = new List<SsoRequestParameter>();
            addPar.Add(new SsoRequestParameter
            {
                Name = "ServiceId",
                Value = "12"
            });
            addPar.Add(new SsoRequestParameter
            {
                Name = "Company",
                Value = "1"
            });
            addPar.Add(new SsoRequestParameter
            {
                Name = "DeviceId",
                Value = "12"
            });
            addPar.Add(new SsoRequestParameter
            {
                Name = "DeviceType",
                Value = "CreditCard"
            });



            var ssoRequest = new SsoRequest()
            {
                CompanyCode = "ARUBA",
                BrandCode = "ARUBA",
                UserName = "24884@aruba.it",
                SsoType = "office365Renew",
                AdditionalParameters = addPar
            };

            var apiResponse = Controller.PostSsoRequest(ssoRequest);
            Assert.IsTrue(!apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

        }
        [TestMethod]
        public void PostSsoRequest_PagamentiEsecurity()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostSsoRequest");

            DefaultUserAuthData.Login = "7419023@aruba.it";
            DefaultUserAuthData.Password = "61RbJ2XZS2";
            var contex = ModelInterfaceBase.GetUserContext(DefaultCompanyCode, DefaultUserAuthData.Login);

            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();
            var addPar = new List<SsoRequestParameter>();

            addPar.Add(new SsoRequestParameter
            {
                Name = "TipoPagamento",
                Value = "CC"
            });
            addPar.Add(new SsoRequestParameter
            {
                Name = "IDOrdine",
                Value = "53781621"
            });
            addPar.Add(new SsoRequestParameter
            {
                Name = "ServiceTypeNames",
                Value = "SPID"
            });
            addPar.Add(new SsoRequestParameter
            {
                Name = "CbaAddCard",
                Value = "yes"
            });
            addPar.Add(new SsoRequestParameter
            {
                Name = "IsEsecurity",
                Value = "true"
            });

            var ssoRequest = new SsoRequest()
            {
                CompanyCode = "ARUBA",
                BrandCode = "ARUBA",
                UserName = DefaultUserAuthData.Login,
                SsoType = "pay_order_sso_crypt",
                AdditionalParameters = addPar
            };

            var apiResponse = Controller.PostSsoRequest(ssoRequest);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

        }


        [TestMethod]
        public void PostSsoRequest_AreaClientiHosting()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "PostSsoRequest");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();

            var ssoRequest = new SsoRequest()
            {
                CompanyCode = DefaultUserAuthData.CompanyCode,
                UserName = DefaultUserAuthData.Login,
                SsoType = "hosting-ca"
            };

            var apiResponse = Controller.PostSsoRequest(ssoRequest);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }


        [TestMethod]
        public void PostSsoRequest_AreaClientiEsecurity()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "PostSsoRequest");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();

            var ssoRequest = new SsoRequest()
            {
                CompanyCode = DefaultUserAuthData.CompanyCode,
                UserName = DefaultUserAuthData.Login,
                SsoType = "esecurity-ca"
            };

            var apiResponse = Controller.PostSsoRequest(ssoRequest);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void PostSsoRequest_CoreMigration()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "PostSsoRequest");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();

            var ssoRequest = new SsoRequest()
            {
                CompanyCode = DefaultUserAuthData.CompanyCode,
                UserName = "10777146@aruba.it",
                SsoType = "customer-area-core"
            };

            var apiResponse = Controller.PostSsoRequest(ssoRequest);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
    }
}