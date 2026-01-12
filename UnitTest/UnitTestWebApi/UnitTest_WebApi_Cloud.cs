using Aruba;
using Aruba.Business.DTO;
using Aruba.Interfaces.ReadModel;
using Aruba.WebApi.Cloud.Controllers.C4C;
using Aruba.WebApi.Cloud.Controllers.CloudComputing;
using Aruba.WebApi.Cloud.Controllers.CompanySettings;
using Aruba.WebApi.Cloud.Controllers.Coupons;
using Aruba.WebApi.Cloud.Controllers.Discount;
using Aruba.WebApi.Cloud.Controllers.Order;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using static Aruba.Business.DTO.SetFlexibleContractRequest;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_Cloud_Intranet : UnitTest_WebApi_Base<OrderController>
    {
        [TestMethod]
        public void Test_GetOrdersIntranet_OK()
        {
            ConfigureController(HttpMethod.Get, "GetOrdersIntranet");

            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var apiResponse = Controller.GetOrdersIntranet(
                pageSize: 50, currentPage: 1, account: "ARU-4117");
            Assert.IsTrue(apiResponse.Success, "Web api error: {0} {1}", apiResponse.ResultMessage, apiResponse.ExceptionMessage);

            Assert.IsNotNull(apiResponse.Body);

            Assert.AreNotEqual(0, apiResponse.Body.IntranetOrderList.Count);
        }

        [TestMethod]
        public void Test_GetOrdersIntranet_VoucherCode_OK()
        {
            ConfigureController(HttpMethod.Get, "GetOrdersIntranet");

            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var apiResponse = Controller.GetOrdersIntranet(
                pageSize: 50, currentPage: 1,  voucherCode: "SKGEQU2UPM");
            Assert.IsTrue(apiResponse.Success, "Web api error: {0} {1}", apiResponse.ResultMessage, apiResponse.ExceptionMessage);

            Assert.IsNotNull(apiResponse.Body);

            Assert.IsTrue(apiResponse.Body.IntranetOrderList.Any());
        }
    }

    [TestClass]
    public class UnitTest_WebApi_Cloud_CustomerArea : UnitTest_WebApi_Base<Aruba.WebApi.Cloud.Controllers.Customer.CustomerAreaCloudController>
    {
        [TestMethod]
        public void Test_GetOrdersIntranet_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetPersonalDataAssociation");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var apiResponse = Controller.GetPersonalDataAssociation("LIDJZ8P8J2", 0);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetFoldersUser_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetFoldersUser");

            // Authenticate login & get token
            DefaultUserAuthData.Login = "10853883@aruba.it";
            DefaultUserAuthData.Password = "Ciao1234@@";
            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var apiResponse = Controller.GetFoldersUser();
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_PutFoldersUser_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "PutFoldersUser");

            // Authenticate login & get token
            DefaultUserAuthData.Login = "10853883@aruba.it";
            DefaultUserAuthData.Password = "Ciao1234@@";
            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var apiResponse = Controller.PutFoldersUser();
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
    }
    


    [TestClass]
    public class UnitTest_WebApi_Cloud : UnitTest_WebApi_Base<CouponsController>
    {
        [TestMethod]
        public void Test_GetCloudCoupon_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetCloudCoupon");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var apiResponse = Controller.GetCloudCoupon("LIDJZ8P8J2");
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
        

        [TestMethod]
        public void Test_GetCloudFriendCodeValidity_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetCloudCoupon");
            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);
            
            var readModel = new TECHNO_CLOUD_ReadModelInterface(Controller.UserContext);

            var friendCode = readModel.GetCloudFriendCodeValidity("29402GP0017");

            Assert.IsNotNull(friendCode, "Null data for friend code: {0}", "29402GP0017");
        }

        [TestMethod]
        public void Test_GetFreeTrialCloudCoupon_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetFreeTrialCloudCoupon");

            DefaultUserAuthData.Login = "10769468@aruba.it";
            DefaultUserAuthData.Password = "Test12345!";
            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var apiResponse = Controller.GetFreeTrialCloudCoupon(true);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultCode);
        }

//        [TestMethod]
//        public void Test_GetCloudStartInfo_OK()
//        {
//            // Configure controller
//            ConfigureController(HttpMethod.Get, "GetCloudStartInfo");
//;
//            var respAuth = Authenticate(DefaultUserAuthData);
//            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

//            // Call WebAPI
//            var apiResponse = Controller.GetCloudStartInfo("61618");
//            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultCode);
//        }


        [TestMethod]
        public void Test_GetZeroCreditCloudCoupon_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetZeroCreditCoupon");

            DefaultUserAuthData.Login = "10778618@aruba.it";
            DefaultUserAuthData.Password = "Ciao1234@@";
            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var apiResponse = Controller.GetZeroCreditCoupon();
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultCode);
        }
    }

    [TestClass]
    public class UnitTest_WebApi_Cloud_Discounts : UnitTest_WebApi_Base<DiscountController>
    {
        [TestMethod]
        public void Test_GetBestCloudDiscount_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetBestCloudDiscount");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var readModel = new TECHNO_CLOUD_ReadModelInterface(Controller.UserContext);

            var apiResponse = Controller.GetBestCloudDiscount(Controller.UserContext.IDAnagraficaTechnorail.Value, 50);

            Assert.IsTrue(apiResponse.Success, "GetBestCloudDiscount Failed");
        }
    }

    [TestClass]
    public class UnitTest_WebApi_Cloud_CompanySettings : UnitTest_WebApi_Base<CompanySettingsController>
    {
        [TestMethod]
        public void Test_GetCloudCompanySettings()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetCloudCompanySettings");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var apiResp = Controller.GetCloudCompanySettings(1);

            Assert.IsNotNull(apiResp);
            Assert.IsNotNull(apiResp.Body);
            var cs = apiResp.Body;
            Assert.IsTrue(cs.CompanyID == 1);
            Assert.IsTrue(cs.CompanyPrefixCode == "ARU");
            Assert.IsTrue(cs.ResellerPricelistIDCurrencyEUR == 1);
            Assert.IsTrue(cs.CurrencyEUR == "EUR");
            Assert.IsTrue(cs.RechargeFirstMinAmountEUR == -1);
            Assert.IsTrue(cs.RechargeMinAmountEUR == 10);
            Assert.IsTrue(cs.SmsCreditThresholdEUR == 5);
            Assert.IsTrue(cs.CouponUserProfileTrialProfileID == 108);
            Assert.IsTrue(cs.CompanyCartUrl == "https://cart.aruba.it/");
        }

    }

    [TestClass]
    public class UnitTest_WebApi_Cloud_PostRephraseOrder : UnitTest_WebApi_Base<OrderController>
    {
        public UserAuthData userAuth = new UserAuthData()
        {
            Login = "admin-cart@aruba.it",
            Password = "123aruba",
            CompanyCode = DefaultCompanyCode
        };

        [TestMethod]
        public void Test_VLD_OrderID_KO()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "PostRephraseOrderAdmin");

            // Authenticate login & get token
            var respAuth = Authenticate(userAuth);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var req = new CloudRephraseOrder {OrderID = -1, VatRateCode = "", Amount = 10};

            var apiResp = Controller.PostRephraseOrderAdmin(req);

            Assert.IsFalse(apiResp.Success);
            Assert.IsTrue(apiResp.ResultCode == MessageCodesCloud.VLD_POST_REPHRASE_ORDER_ADMIN_ORDERID_NOT_VLD.Code);
        }

        [TestMethod]
        public void PostOrderCloudRechargeCreditCoupon()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "PostOrderCloudRechargeCredit");

            DefaultUserAuthData.Login = "10778579@aruba.it";
            DefaultUserAuthData.Password = "Ciao1234@@";
            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var Body = new Aruba.Business.DTO.CustomerOrder()
            {
                Order = new Aruba.Business.DTO.Order()
                {
                    CustomerCode = "10856582",
                    BrandCode = "Aruba",
                    CompanyCode = "Aruba",
                    ContractSignatures = null,
                    VoucherCode = "ZEROCREDIT",
                    OrderElements = new List<Aruba.Business.DTO.OrderElement>()
                    {
                        new Aruba.Business.DTO.OrderElement()
                        {
                            ElementNumber = 1,
                            ParentElementNumber = null,
                            Periods = 0,
                            ProductCode = "CLDRICCRED",
                            Quantity = 1,
                             ProvisioningParameters = new List<Aruba.Business.DTO.OrderElementProvisioningParameter>()
                            {
                                new Aruba.Business.DTO.OrderElementProvisioningParameter()
                                {
                                    ParameterName = "CLOUD_CREDIT_VALUE",
                                    ParameterValue = "0",
                                    ProvisioningTypeID = 0
                                },
                                new Aruba.Business.DTO.OrderElementProvisioningParameter()
                                {
                                    ParameterName = "CLOUD_COMPANYID",
                                    ParameterValue = "1",
                                    ProvisioningTypeID = 0
                                }
                            }
                        }
                    }
                }
            };


            var apiResp = Controller.PostOrderCloudRechargeCredit(Body);

            Assert.IsFalse(apiResp.Success);
            Assert.IsTrue(apiResp.ResultCode == MessageCodesCloud.VLD_POST_REPHRASE_ORDER_ADMIN_ORDERID_NOT_VLD.Code);

        }

        [TestMethod]
        public void Test_OrderID_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "PostRephraseOrderAdmin");

            // Authenticate login & get token
            var respAuth = Authenticate(userAuth);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var req = new CloudRephraseOrder { OrderID = 53790598, VatRateCode = "22", Amount = (decimal) 0.819 };

            var apiResp = Controller.PostRephraseOrderAdmin(req);

            Assert.IsFalse(apiResp.Success);
            Assert.IsTrue(apiResp.ResultCode == MessageCodesCloud.VLD_POST_REPHRASE_ORDER_ADMIN_ORDERID_NOT_VLD.Code);
        }

        [TestMethod]
        public void Test_VLD_Order_Amount_NTVLD_KO()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "PostRephraseOrderAdmin");

            // Authenticate login & get token
            var respAuth = Authenticate(userAuth);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var req = new CloudRephraseOrder { OrderID = 222, VatRateCode = "22", Amount = -10 };

            var apiResp = Controller.PostRephraseOrderAdmin(req);

            Assert.IsFalse(apiResp.Success);
            Assert.IsTrue(apiResp.ResultCode == MessageCodesCloud.VLD_POST_REPHRASE_ORDER_ADMIN_AMOUNT_NOT_VLD.Code);
        }

        [TestMethod]
        public void Test_VLD_OrderID_NTEXS_KO()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "PostRephraseOrderAdmin");

            // Authenticate login & get token
            var respAuth = Authenticate(userAuth);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var req = new CloudRephraseOrder { OrderID = int.MaxValue, VatRateCode = "22", Amount = 10 };

            var apiResp = Controller.PostRephraseOrderAdmin(req);

            Assert.IsFalse(apiResp.Success);
            Assert.IsTrue(apiResp.ResultCode == MessageCodesCloud.VLD_POST_REPHRASE_ORDER_ADMIN_ORDER_NOT_EXIST.Code);
        }

        [TestMethod]
        public void Test_VLD_Order_Evaded_KO()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "PostRephraseOrderAdmin");

            // Authenticate login & get token
            var respAuth = Authenticate(userAuth);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var req = new CloudRephraseOrder { OrderID = 53784376, VatRateCode = "22", Amount = 10 };

            var apiResp = Controller.PostRephraseOrderAdmin(req);

            Assert.IsFalse(apiResp.Success);
            Assert.IsTrue(apiResp.ResultCode == MessageCodesOrder.VLD_ORDER_CANCEL_ORDER_HAS_BEEN_PROCESSED.Code);
        }

        [TestMethod]
        public void Test_VLD_Order_NTFIRST_KO()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "PostRephraseOrderAdmin");

            // Authenticate login & get token
            var respAuth = Authenticate(userAuth);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var req = new CloudRephraseOrder { OrderID = 53784610, VatRateCode = "22", Amount = 10 };

            var apiResp = Controller.PostRephraseOrderAdmin(req);

            Assert.IsFalse(apiResp.Success);
            Assert.IsTrue(apiResp.ResultCode == MessageCodesCloud.VLD_POST_REPHRASE_ORDER_ADMIN_ORDER_NOT_FIRST.Code);
        }

        [TestMethod]
        public void Test_VLD_VATNumber_Empty_KO()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "PostRephraseOrderAdmin");

            // Authenticate login & get token
            var respAuth = Authenticate(userAuth);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var req = new CloudRephraseOrder { OrderID = 53784597, VatRateCode = "", Amount = 10 };

            var apiResp = Controller.PostRephraseOrderAdmin(req);

            Assert.IsFalse(apiResp.Success);
            Assert.IsTrue(apiResp.ResultCode == MessageCodesCloud.VLD_POST_REPHRASE_ORDER_ADMINR_VATCODE_EMPTY.Code);
        }

        [TestMethod]
        public void Test_VLD_VATNumber_NTVLD_KO()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "PostRephraseOrderAdmin");

            // Authenticate login & get token
            var respAuth = Authenticate(userAuth);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var req = new CloudRephraseOrder { OrderID = 53784597, VatRateCode = "blablabla", Amount = 10 };

            var apiResp = Controller.PostRephraseOrderAdmin(req);

            Assert.IsFalse(apiResp.Success);
            Assert.IsTrue(apiResp.ResultCode == MessageCodesCloud.VLD_POST_REPHRASE_ORDER_ADMINR_VATCODE_NOT_VLD.Code);
        }
    }

    [TestClass]
    public class UnitTest_WebApi_Cloud_PostCloudCoupons : UnitTest_WebApi_Base<CouponsController>
    {
        public UserAuthData userAuth = new UserAuthData()
        {
            Login = "admin-intranet@aruba.it",
            Password = "123aruba",
            CompanyCode = DefaultCompanyCode
        };

        [TestMethod]
        public void CheckCouponRequest()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostCloudCoupons");

            // Authenticate login & get token
            var respAuth = Authenticate(userAuth);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var req = new PostCloudCouponRequest {ValidForRenewing = false, GenerateAndSend = false, CouponRequestItems = new List<PostCloudCouponRequestItem>()};
            req.CouponRequestItems.Add(new PostCloudCouponRequestItem()
            {
                RequestIndex = 1,
                Amount = 2,
                RequestDate = DateTime.Now,
                Applicant = "Adewunmi Adeniji",
                EmailAddress = "p.rotunno@fastcode.it",
                ExternalRequestID = "+++++390000000",
                Language = "aaa",
                MobileNumber = "sdasdas",
                Operator = "intranet",
                RootCompanyPrefixCode = "awi",
                VatNumberTaxID = "saddsadas"
            });
            req.CouponRequestItems.Add(new PostCloudCouponRequestItem()
            {
                RequestIndex = 2,
                Amount = 2,
                RequestDate = DateTime.Now,
                Applicant = "Adewunmi Adeniji",
                EmailAddress = "p.rotunno@fastcode.it",
                ExternalRequestID = "SADASD",
                Language = "en",
                MobileNumber = "",
                Operator = "intranet",
                RootCompanyPrefixCode = "awi",
                VatNumberTaxID = "saddsadas"
            });
            req.CouponRequestItems.Add(new PostCloudCouponRequestItem()
            {
                RequestIndex = 3,
                Amount = 2,
                RequestDate = DateTime.Now,
                Applicant = "Adewunmi Adeniji",
                EmailAddress = "p.rotunno@fastcode.it",
                ExternalRequestID = "SADASD",
                Language = "en",
                MobileNumber = "sdasdas",
                Operator = "intranet",
                RootCompanyPrefixCode = "awi",
                VatNumberTaxID = "saddsadas"
            });
            req.CouponRequestItems.Add(new PostCloudCouponRequestItem()
            {
                RequestIndex = 4,
                Amount = 2,
                RequestDate = DateTime.Now,
                Applicant = "Adewunmi Adeniji",
                EmailAddress = "p.rotunno@fastcode.it",
                ExternalRequestID = "+++++390000000",
                Language = "en",
                MobileNumber = "sdasdas",
                Operator = "intranet",
                RootCompanyPrefixCode = "awi",
                VatNumberTaxID = "saddsadas"
            });
            var apiResp = Controller.PostCloudCoupons(req);

            Assert.IsFalse(apiResp.Success);
            //Assert.IsTrue(apiResp.ResultCode == MessageCodesCloud.VLD_POST_REPHRASE_ORDER_ADMINR_VATCODE_EMPTY.Code);

        }
    }

    [TestClass]
    public class UnitTest_WebApi_Cloud_POSTRephraseOrdersCloud : UnitTest_WebApi_Base<OrderController>
    {
        public UserAuthData userAuth = new UserAuthData()
        {
            Login = "admin-intranet@aruba.it",
            Password = "123aruba",
            CompanyCode = DefaultCompanyCode
        };

        [TestMethod]
        public void POSTRephraseOrdersCloud()
        {
            ConfigureController(HttpMethod.Post, "PostRephraseOrdersAdmin");
            var readModelInterface = new COMM_ReadModelInterface(null);

            var respAuth = Authenticate(userAuth);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);


            var apiResp = Controller.PostRephraseOrdersAdmin(new CloudRephraseOrdersRequest()
            {
                VatNumber = "FR56778747446",
                Operator = @"Aruba\sergio.garavaglia",
                VatRateCode = "22"
            });

            Assert.IsFalse(apiResp.Success);

        }
    }

    [TestClass]
    public class UnitTest_WebApi_Cloud_DeactivateCloudService : UnitTest_WebApi_Base<CloudComputingController>
    {
        public UserAuthData userAuth = new UserAuthData()
        {
            Login = "admin-intranet@aruba.it",
            Password = "123aruba",
            CompanyCode = DefaultCompanyCode
        };

        [TestMethod]
        public void OK_CloudExists()
        {
            ConfigureController(HttpMethod.Get, nameof(CloudComputingController.CloudExists));

            var respAuth = Authenticate(userAuth);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

#pragma warning disable 0618
            var apiResp = Controller.CloudExists("ARU-1017");
#pragma warning restore 0618

            Assert.IsNotNull(apiResp);
            Assert.IsTrue(apiResp.Success);
            Assert.IsTrue(apiResp.Body);
        }

        [TestMethod]
        public void KO_CloudComputingID_LessThanZero()
        {
            var ccID = -1;
            ConfigureController(HttpMethod.Post, "DeactivateCloudService");

            var respAuth = Authenticate(userAuth);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var apiResp = Controller.DeactivateCloudService(new DeactivateCloudServiceRequest()
            {
                CloudComputingID = ccID
            });

            Assert.IsFalse(apiResp.Success);
            Assert.IsTrue(apiResp.ResultCode == MessageCodesCloud.VLD_CUSTOMER_CLOUD_DOES_NOT_EXIST.Code);
        }

        [TestMethod]
        public void KO_CloudComputingID_NotExisting()
        {
            var ccID = 784545454;
            ConfigureController(HttpMethod.Post, "DeactivateCloudService");

            var respAuth = Authenticate(userAuth);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var apiResp = Controller.DeactivateCloudService(new DeactivateCloudServiceRequest()
            {
                CloudComputingID = ccID
            });

            Assert.IsFalse(apiResp.Success);
            Assert.IsTrue(apiResp.ResultCode == MessageCodesCloud.VLD_CUSTOMER_CLOUD_DOES_NOT_EXIST.Code);
        }

        [TestMethod]
        public void KO_CloudComputingID_NotActive()
        {
            var ccID = 2;
            ConfigureController(HttpMethod.Post, "DeactivateCloudService");

            var respAuth = Authenticate(userAuth);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var apiResp = Controller.DeactivateCloudService(new DeactivateCloudServiceRequest()
            {
                CloudComputingID = ccID
            });

            Assert.IsFalse(apiResp.Success);
            Assert.IsTrue(apiResp.ResultCode == MessageCodesCloud.VLD_CLOUD_DEACTIVATE_SERVICE_NOT_ACTIVE.Code);
        }

        [TestMethod]
        public void KO_CloudComputingID_NoteNull()
        {
            var ccID = 1564;
            ConfigureController(HttpMethod.Post, "DeactivateCloudService");

            var respAuth = Authenticate(userAuth);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var apiResp = Controller.DeactivateCloudService(new DeactivateCloudServiceRequest()
            {
                CloudComputingID = ccID
            });

            Assert.IsFalse(apiResp.Success);
            Assert.IsFalse(apiResp.ResultCode == MessageCodesCloud.VLD_CLOUD_DEACTIVATE_NOTE_REQUIRED.Code); //Note are always not null
        }

        [TestMethod]
        public void KO_CloudComputingID_NoteTextNull()
        {
            var ccID = 1564;
            ConfigureController(HttpMethod.Post, "DeactivateCloudService");

            var respAuth = Authenticate(userAuth);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var apiResp = Controller.DeactivateCloudService(new DeactivateCloudServiceRequest()
            {
                CloudComputingID = ccID,
                Note = new DeactivateCloudServiceNote() { Text = "" }
            });

            Assert.IsFalse(apiResp.Success);
            Assert.IsTrue(apiResp.ResultCode == MessageCodesCloud.VLD_CLOUD_DEACTIVATE_NOTE_TEXT_REQUIRED.Code);
        }

        [TestMethod]
        public void KO_CloudComputingID_NoteOperatorNull()
        {
            var ccID = 1564;
            ConfigureController(HttpMethod.Post, "DeactivateCloudService");

            var respAuth = Authenticate(userAuth);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var apiResp = Controller.DeactivateCloudService(new DeactivateCloudServiceRequest()
            {
                CloudComputingID = ccID,
                Note = new DeactivateCloudServiceNote() { Text = "aaaa" }
            });

            Assert.IsFalse(apiResp.Success);
            Assert.IsTrue(apiResp.ResultCode == MessageCodesCloud.VLD_CLOUD_DEACTIVATE_NOTE_OPERATOR_REQUIRED.Code);
        }

        [TestMethod]
        public void OK_DeactivateCloudService()
        {
            var ccID = 1565;
            ConfigureController(HttpMethod.Post, "DeactivateCloudService");

            var respAuth = Authenticate(userAuth);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var apiResp = Controller.DeactivateCloudService(new DeactivateCloudServiceRequest()
            {
                CloudComputingID = ccID,
                Note = new DeactivateCloudServiceNote() { Text = "Test annullamento", Operator = "d.desole"}
            });

            Assert.IsTrue(apiResp.Success);
        }
    }

    [TestClass]
    public class UnitTest_WebApi_Cloud_GetCloudInfo : UnitTest_WebApi_Base<CloudComputingController>
    {
        public UserAuthData userAuth = new UserAuthData()
        {
            Login = "admin-intranet@aruba.it",
            Password = "123aruba",
            CompanyCode = DefaultCompanyCode
        };

        [TestMethod]
        public void TestKO_GetCloudInfo_NullRequest()
        {
            ConfigureController(HttpMethod.Get, "WhosThatVm");

            var respAuth = Authenticate(userAuth);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var apiResp = Controller.GetCloudInfo(null);
            Assert.IsFalse(apiResp.Success);
            Assert.IsTrue(apiResp.ResultCode == MessageCodesCloud.VLD_CLOUD_GETCLOUDINFO_NULL_REQUEST.Code);
        }

        [TestMethod]
        public void TestKO_GetCloudInfo_EmptyPars()
        {
            ConfigureController(HttpMethod.Get, "WhosThatVm");

            var respAuth = Authenticate(userAuth);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var request = new GetCloudInfoRequest();
            var apiResp = Controller.GetCloudInfo(request);
            Assert.IsFalse(apiResp.Success);
            Assert.IsTrue(apiResp.ResultCode == MessageCodesCloud.VLD_CLOUD_GETCLOUDINFO_PARS_EMPTY.Code);
        }

        [TestMethod]
        public void TestOK_GetCloudInfo()
        {
            ConfigureController(HttpMethod.Get, "WhosThatVm");

            var respAuth = Authenticate(userAuth);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var request = new GetCloudInfoRequest();
            request.UserID = 1;
            var apiResp = Controller.GetCloudInfo(request);
            Assert.IsTrue(apiResp.Success);
        }
    }


    [TestClass]
    public class UnitTest_WebApi_Cloud_SendCreditExhaustedNotification : UnitTest_WebApi_Base<CloudComputingController>
    {
        public UserAuthData userAuth = new UserAuthData()
        {
            Login = "admin-intranet@aruba.it",
            Password = "123aruba",
            CompanyCode = DefaultCompanyCode
        };

        [TestMethod]
        public void TestKO_SendCreditExhaustedNotification_NullRequest()
        {
            ConfigureController(HttpMethod.Post, "SendCreditExhaustedNotification");

            var respAuth = Authenticate(userAuth);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var apiResp = Controller.SetCreditExhausted(null);
            Assert.IsFalse(apiResp.Success);
            Assert.IsTrue(apiResp.ResultCode == MessageCodesCloud.VLD_CLOUD_CREDITNOTIFICATION_NULL_REQUEST.Code);
        }

        [TestMethod]
        public void TestKO_SendCreditExhaustedNotification_EmptyPars()
        {
            ConfigureController(HttpMethod.Get, "SendCreditExhaustedNotification");

            var respAuth = Authenticate(userAuth);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var request = new CloudCreditNotificationRequest();
            var apiResp = Controller.SetCreditExhausted(request);
            Assert.IsFalse(apiResp.Success);
            Assert.IsTrue(apiResp.ResultCode == MessageCodesCloud.VLD_CLOUD_CREDITNOTIFICATION_EVENTGUID_REQUIRED.Code
                || apiResp.ResultCode == MessageCodesCloud.VLD_CLOUD_CREDITNOTIFICATION_USERNAME_REQUIRED.Code);
        }

        [TestMethod]
        public void TestKO_SendCreditExhaustedNotification_MissingUserName()
        {
            ConfigureController(HttpMethod.Get, "SendCreditExhaustedNotification");

            var respAuth = Authenticate(userAuth);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var request = new CloudCreditNotificationRequest();
            request.EventGuid = "ABC";
            request.EventDateTime = DateTime.Now;

            var apiResp = Controller.SetCreditExhausted(request);
            Assert.IsFalse(apiResp.Success);
            Assert.IsTrue(apiResp.ResultCode == MessageCodesCloud.VLD_CLOUD_CREDITNOTIFICATION_USERNAME_REQUIRED.Code);
        }

        [TestMethod]
        public void TestKO_SendCreditExhaustedNotification_InvalidUserName()
        {
            ConfigureController(HttpMethod.Get, "SendCreditExhaustedNotification");

            var respAuth = Authenticate(userAuth);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var request = new CloudCreditNotificationRequest();
            request.Username = "ARU-123";
            request.EventGuid = "ABC";
            request.EventDateTime = DateTime.Now;

            var apiResp = Controller.SetCreditExhausted(request);
            Assert.IsFalse(apiResp.Success);
            Assert.IsTrue(apiResp.ResultCode == MessageCodesCloud.VLD_CLOUD_CREDITNOTIFICATION_CLOUDNOTFOUND.Code);
        }

        [TestMethod]
        public void TestKO_SendCreditExhaustedNotification_NotActive()
        {
            ConfigureController(HttpMethod.Get, "SendCreditExhaustedNotification");

            var respAuth = Authenticate(userAuth);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var request = new CloudCreditNotificationRequest();
            request.Username = "ARU-15615";
            request.EventGuid = "ABC";
            request.EventDateTime = DateTime.Now;

            var apiResp = Controller.SetCreditExhausted(request);
            Assert.IsFalse(apiResp.Success);
            Assert.IsTrue(apiResp.ResultCode == MessageCodesCloud.VLD_CLOUD_CREDITNOTIFICATION_CLOUDNOTFOUND.Code);
        }

        [TestMethod]
        public void TestOK_SendCreditExhaustedNotification()
        {
            ConfigureController(HttpMethod.Get, "SendCreditExhaustedNotification");

            var respAuth = Authenticate(userAuth);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var request = new CloudCreditNotificationRequest();
            request.Username = "AFR-23201";
            request.EventGuid = "ABC";
            request.EventDateTime = DateTime.Now;
            request.ThresholdCredit = 10;

            var apiResp = Controller.SetCreditExhausted(request);
            Assert.IsTrue(apiResp.Success);
        }



        [TestMethod]
        public void TestKO_SendThresholdReachedNotificationAndAutoRecharge_NullRequest()
        {
            ConfigureController(HttpMethod.Post, "SetCreditThresholdReached");

            var respAuth = Authenticate(userAuth);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var apiResp = Controller.SetCreditThresholdReached(null);
            Assert.IsFalse(apiResp.Success);
            Assert.IsTrue(apiResp.ResultCode == MessageCodesCloud.VLD_CLOUD_CREDITNOTIFICATION_NULL_REQUEST.Code);
        }

        [TestMethod]
        public void TestKO_SendThresholdReachedNotificationAndAutoRecharge_EmptyPars()
        {
            ConfigureController(HttpMethod.Post, "SetCreditThresholdReached");

            var respAuth = Authenticate(userAuth);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var request = new CloudCreditNotificationRequest();
            var apiResp = Controller.SetCreditThresholdReached(request);
            Assert.IsFalse(apiResp.Success);
            Assert.IsTrue(apiResp.ResultCode == MessageCodesCloud.VLD_CLOUD_CREDITNOTIFICATION_EVENTGUID_REQUIRED.Code
                || apiResp.ResultCode == MessageCodesCloud.VLD_CLOUD_CREDITNOTIFICATION_USERNAME_REQUIRED.Code);
        }

        [TestMethod]
        public void TestKO_SendThresholdReachedNotificationAndAutoRecharge_MissingThresholdCredit()
        {
            ConfigureController(HttpMethod.Post, "SetCreditThresholdReached");

            var respAuth = Authenticate(userAuth);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var request = new CloudCreditNotificationRequest();

            request.Username = "AFR-23201";
            request.EventGuid = "ABC";
            request.EventDateTime = DateTime.Now;

            var apiResp = Controller.SetCreditThresholdReached(request);
            Assert.IsFalse(apiResp.Success);
            Assert.IsTrue(apiResp.ResultCode == MessageCodesCloud.VLD_CLOUD_CREDITNOTIFICATION_THRESHOLD_REQUIRED.Code);
        }

        [TestMethod]
        public void TestKO_SendThresholdReachedNotificationAndAutoRecharge_InvalidUserName()
        {
            ConfigureController(HttpMethod.Post, "SetCreditThresholdReached");

            var respAuth = Authenticate(userAuth);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var request = new CloudCreditNotificationRequest();
            request.Username = "ARU-123";
            request.EventGuid = "ABC";
            request.EventDateTime = DateTime.Now;
            request.ThresholdCredit = 10;

            var apiResp = Controller.SetCreditThresholdReached(request);
            Assert.IsFalse(apiResp.Success);
            Assert.IsTrue(apiResp.ResultCode == MessageCodesCloud.VLD_CLOUD_CREDITNOTIFICATION_CLOUDNOTFOUND.Code);
        }

        [TestMethod]
        public void TestKO_SendThresholdReachedNotificationAndAutoRecharge_NotActive()
        {
            ConfigureController(HttpMethod.Post, "SetCreditThresholdReached");

            var respAuth = Authenticate(userAuth);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var request = new CloudCreditNotificationRequest();
            request.Username = "ARU-1007";
            request.EventGuid = "ABC";
            request.EventDateTime = DateTime.Now;
            request.ThresholdCredit = 10;

            var apiResp = Controller.SetCreditThresholdReached(request);
            Assert.IsFalse(apiResp.Success);
            Assert.IsTrue(apiResp.ResultCode == MessageCodesCloud.VLD_CLOUD_CREDITNOTIFICATION_CLOUDNOTFOUND.Code);
        }

        [TestMethod]
        public void TestOK_SendThresholdReachedNotificationAndAutoRecharge()
        {
            ConfigureController(HttpMethod.Post, "SetCreditThresholdReached");

            var respAuth = Authenticate(userAuth);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var request = new CloudCreditNotificationRequest();
            request.Username = "AFR-23201";
            request.EventGuid = "ABC";
            request.EventDateTime = DateTime.Now;
            request.ThresholdCredit = 10;

            var apiResp = Controller.SetCreditThresholdReached(request);
            Assert.IsTrue(apiResp.Success);
        }
    }

    [TestClass]
    public class UnitTest_WebApi_Cloud_CloudSafeDebit : UnitTest_WebApi_Base<CloudComputingController>
    {
        public UserAuthData userAuth = new UserAuthData()
        {
            Login = "admin-intranet@aruba.it",
            Password = "123aruba",
            CompanyCode = DefaultCompanyCode
        };

        [TestMethod]
        public void TestOK_CloudSafeDebit()
        {
            ConfigureController(HttpMethod.Post, "CloudSafeDebit");

            var respAuth = Authenticate(userAuth);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var request = new CloudSafeDebitRequest();
            request.UserID = 1500;
            request.Amount = new decimal(1.5);
            request.IsRefund = 0;
            request.Notes = "test Darione";

            var apiResp = Controller.CloudSafeDebit(request);
            Assert.IsTrue(apiResp.Success);
        }

        [TestMethod]
        public void TestKO_CloudSafeDebit_NullRequest()
        {
            ConfigureController(HttpMethod.Post, "SendCreditExhaustedNotification");

            var respAuth = Authenticate(userAuth);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var apiResp = Controller.CloudSafeDebit(null);
            Assert.IsFalse(apiResp.Success);
            Assert.IsTrue(apiResp.ResultCode == MessageCodesCloud.VLD_CLOUD_CLOUDSAFEDEBIT_NULL_REQUEST.Code);
        }

        [TestMethod]
        public void TestKO_CloudSafeDebit_NegativeAmount()
        {
            ConfigureController(HttpMethod.Post, "SendCreditExhaustedNotification");
            var request = new CloudSafeDebitRequest();
            request.UserID = 1500;
            request.Amount = new decimal(-5);
            request.IsRefund = 0;
            request.Notes = "test Darione";

            var respAuth = Authenticate(userAuth);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var apiResp = Controller.CloudSafeDebit(request);
            Assert.IsFalse(apiResp.Success);
            Assert.IsTrue(apiResp.ExceptionMessage.Contains(MessageCodesCloud.VLD_CLOUD_CLOUDSAFEDEBIT_NEGATIVE_AMOUNT.Code));
        }

        [TestMethod]
        public void TestKO_CloudSafeDebit_IsRefund_Error()
        {
            ConfigureController(HttpMethod.Post, "SendCreditExhaustedNotification");
            var request = new CloudSafeDebitRequest();
            request.UserID = 1500;
            request.Amount = new decimal(3);
            request.IsRefund = 5;
            request.Notes = "test Darione";

            var respAuth = Authenticate(userAuth);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var apiResp = Controller.CloudSafeDebit(request);
            Assert.IsFalse(apiResp.Success);
            Assert.IsTrue(apiResp.ResultCode == MessageCodesCloud.VLD_CLOUD_CLOUDSAFEDEBIT_VALUEERROR_ISREFUND.Code);
        }

    }

    [TestClass]
    public class UnitTest_WebApi_Cloud_GetCloudComputingByServiceID : UnitTest_WebApi_Base<CloudComputingController>
    {
        public UserAuthData userAuth = new UserAuthData()
        {
            Login = "admin-cart@aruba.it",
            Password = "123aruba",
            CompanyCode = DefaultCompanyCode
        };

        [TestMethod]
        public void OK_GetCloudComputingByServiceID()
        {
            var cloudComputingId = 35653;
            ConfigureController(HttpMethod.Post, "GetCloudComputingByServiceID");

            var respAuth = Authenticate(userAuth);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var apiResp = Controller.GetCloudComputingByServiceID(cloudComputingId);

            Assert.IsTrue(apiResp.Success);
        }
    }

    [TestClass]
    public class UnitTest_WebApi_Cloud_GetCustomerStateByOrderId : UnitTest_WebApi_Base<CloudComputingController>
    {
        public UserAuthData userAuth = new UserAuthData()
        {
            Login = "admin-cart@aruba.it",
            Password = "123aruba",
            CompanyCode = DefaultCompanyCode
        };

        [TestMethod]
        public void Test_GetCustomerStateByOrderId_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetCustomerStateByOrderId");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var apiResponse = Controller.GetCustomerStateByOrderId(87145061);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
    }

    [TestClass]
    public class UnitTest_WebApi_Cloud_GetChangedServices : UnitTest_WebApi_Base<C4CController>
    {
        public UserAuthData userAuth = new UserAuthData()
        {
            Login = "admin-cart@aruba.it",
            Password = "123aruba",
            //Login = "admin-intranet@aruba.it",
            //Password = "zd5jge5m",
            CompanyCode = DefaultCompanyCode
        };

        [TestMethod]
        public void OK_GetChangedServices()
        {
            ConfigureController(HttpMethod.Post, "GetChangedServices");

            var respAuth = Authenticate(userAuth);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            DateTime ReferenceDate = new DateTime(2020, 11, 2);
            var apiResp = Controller.GetChangedServices(ReferenceDate);

            var s = JsonSerializer.ObjectToString(apiResp.Body);
            Assert.IsTrue(!string.IsNullOrEmpty(s));
            Assert.IsTrue(apiResp.Success);
        }

        [TestMethod]
        public void OK_GetCommitments()
        {
            ConfigureController(HttpMethod.Post, "GetCommitments");

            //var respAuth = Authenticate(userAuth);
            //Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var apiResp = Controller.GetCommitments();

            var s = JsonSerializer.ObjectToString(apiResp.Body);
            Assert.IsTrue(!string.IsNullOrEmpty(s));
            Assert.IsTrue(apiResp.Success);
        }

        [TestClass]
        public class UnitTest_WebApi_Cloud_CloudExists : UnitTest_WebApi_Base<CloudComputingController>
        {
            public UserAuthData adminAuth = new UserAuthData()
            {
                Login = "admin-cart@aruba.it",
                Password = "123aruba",
                CompanyCode = DefaultCompanyCode
            };

            public UserAuthData userAuth = new UserAuthData()
            {
                Login = "10769358@aruba.it",
                Password = "Test12345!",
                CompanyCode = DefaultCompanyCode
            };

            [TestMethod]
            public void OK_CloudExistsByCF()
            {
                ConfigureController(HttpMethod.Get, "CloudExistsByCF");

                var respAuth = Authenticate(adminAuth);
                Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

                var apiResp = Controller.CloudExistsByCF("RPPSRB92A66L290U");

                Assert.IsTrue(apiResp.Success);
            }

            [TestMethod]
            public void OK_CloudExistsLogged()
            {
                ConfigureController(HttpMethod.Get, "CloudExistsLogged");

                var respAuth = Authenticate(userAuth);
                Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

                var apiResp = Controller.CloudExistsLogged();

                Assert.IsTrue(apiResp.Success);
            }
        }
    }
}
