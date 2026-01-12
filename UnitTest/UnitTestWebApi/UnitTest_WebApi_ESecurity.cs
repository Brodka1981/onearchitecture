using System;
using System.Net.Http;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Aruba.Business.DTO.ESecurity;
using Aruba.WebApi.ESecurity.Controllers.Order;
using Aruba.WebApi.ESecurity.Controllers.DocFly;
using Aruba.WebApi.ESecurity.Controllers.Spid;
using Aruba.WebApi.ESecurity.Controllers.SubConservation;
using Newtonsoft.Json;
using Aruba.Business.DTO;
using System.Collections.Generic;
using Aruba.Business.DTO.Enums;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_ESecurity : UnitTest_WebApi_Base<OrderController>
    {
        [TestMethod]
        public void Test_Validate_PostValidateEsecurityOrder()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "PostValidateEsecurityOrder");


            DefaultUserAuthData.Login = "admin-esecurity@aruba.it";
            DefaultUserAuthData.Password = "123aruba";
            DefaultUserAuthData.Provider = "Aruba";

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            //var orderDTO = JsonConvert.DeserializeObject<ESecurityOrder>("{\"OrderCustomerIdentities\":null,\"OwnerData\":null,\"OwnerDataLegalRepresentative\":null,\"Order\":{\"CustomerCode\":\"10847548\",\"CompanyCode\":\"Aruba\",\"BrandCode\":\"Aruba\",\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"SPID_IDENTITY_INDIVIDUAL\",\"Quantity\":1,\"Periods\":0,\"ProvisioningParameters\":[{\"ProvisioningTypeID\":1,\"ParameterName\":\"SPID_IDENTITY_ID\",\"ParameterValue\":\"605339\"}],\"ProductVariantCode\":\"\"},{\"ElementNumber\":2,\"ParentElementNumber\":1,\"ProductCode\":\"SPID_OTP_DISPLAY_CARD\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[{\"ProvisioningTypeID\":0,\"ParameterName\":\"RENEW_SERVICE_ID\",\"ParameterValue\":\"605341\"}],\"ProductVariantCode\":\"\"}],\"VoucherCode\":null,\"ContractSignatures\":[{\"ContractCode\":\"ESEC_SPID_CGC\",\"IsSigned\":true,\"Language\":\"it\",\"Version\":1},{\"ContractCode\":\"ESEC_SPID_VESS\",\"IsSigned\":true,\"Language\":\"it\",\"Version\":1}],\"ConventionCode\":\"IMPCDRL22\"},\"ShipmentDetail\":null,\"ForceDefaultVatRate\":null,\"ConventionCode\":\"IMPCDRL22\",\"CanExtendIdentity\":false}");

            // Call WebAPI
            var request = new ESecurityOrder()
            {
                AnagraphicData = new Aruba.Business.ReadModel.AnagraficaExtended()
                {
                    Anagrafica = new Aruba.Business.ReadModel.Anagrafica()
                    {
                        IDAnagrafica = 10847548,
                        IDTipoUtenteAnagrafica = 1,
                        Nome = "Vobizzeno",
                        CodiceFiscale = "BVVVZZ00D17B606B",
                        Stato = "IT",
                        Comune = "NA",
                        Provincia = "Napoli",
                        Cap = "80100",
                        Email = "CICCIO@CICCIO.IT"
                    },
                    DatiAggiuntivi = new Aruba.Business.ReadModel.AnagraficaDatiAggiuntivi()
                    {
                        Cognome = "Bevvu",
                        IDAnagrafica = 10847548,
                        Sesso = 'M',
                        Email = "CICCIO@CICCIO.IT"
                    }

                },
                CustomerInvoiceIdentity = new CustomerInvoiceIdentity()
                {
                    CustomerType = InvoiceCustomerType.Individual,
                    InvoicePec = null,
                    SdiCode = null,
                },
                SelectedPayment = new SelectedPaymentType()
                {
                    UseAutoRenew = false,
                    PaymentTypeCode = "",
                    PaymentTypeSubCode = "",
                },
                SpidOrder = new SpidOrder()
                {
                    RootProductCode = "SPID_IDENTITY_INDIVIDUAL",
                    ConventionCode = "IMPCDRL22",
                    IdentityRecognitionSelectedCode = Aruba.Business.DTO.Enums.AidpRecognitionType.Online.ToString().ToUpper(),
                    IsAutoRenew = false,
                    PricingType = Aruba.Business.ReadModel.Enums.PricingType.Renew,
                    OrderItems = new List<ESecurityOrderItem>()
                    {
                          // identity
                        new ESecurityOrderItem()
                        {
                            IsRoot = true,
                            Renew_ExpMonths = null,
                            ProductCode = "SPID_IDENTITY_INDIVIDUAL",
                            Quantity = 1,
                            Duration = 1,
                            PricingType = Aruba.Business.ReadModel.Enums.PricingType.Renew,
                            Renew_ServiceID = 1,
                        },
                        new ESecurityOrderItem()
                        {
                            IsRoot = false,
                            Renew_ExpMonths = null,
                            Renew_ServiceID = null,
                            Duration = 1,
                            Quantity = 1,
                            ProductCode = "SPID_OTP_MOBILE",
                            PricingType = Aruba.Business.ReadModel.Enums.PricingType.Renew,
                        },
                    }
                },
                SetOrderProccessed = false,
                SkipNotification = true,
                IsPaidByThirdParty = false,
                UseImportTemplateForNotification = false,
                VoucherCode = null,
                SubConservationOrder = null,

            };
            var apiResponse = Controller.PostValidateEsecurityOrder(request);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_ValidateOrderEsecurity()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "PostOrderESecurity");

            DefaultUserAuthData.Login = "10777805@aruba.it";
            DefaultUserAuthData.Password = "123Password!";
            DefaultUserAuthData.Provider = "Aruba";

            //// Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);
            var order = new CustomerOrder()
            {
                ServiceId = null,
                OrderCustomerIdentities = null,
                OwnerData = null,
                OwnerDataLegalRepresentative = null,
                InvoiceData = null,
                ShipmentDetail = null,
                ForceDefaultVatRate = null,
                ConventionCode = "",
                CanExtendIdentity = true,
                CustomerInvoiceIdentity = null,
                SubAccount = null,
                SelectedPayment = new SelectedPaymentType()
                {
                    PaymentTypeCode = null,
                    PaymentTypeSubCode = null,
                    UseAutoRenew = false
                },
                Order = new Order
                {
                    CustomerCode = "10855829",
                    CompanyCode = "Aruba",
                    BrandCode = "Aruba",
                    OrderElements = new List<OrderElement>()
                    {
                        new OrderElement()
                        {
                            ElementNumber= 1,
                            ParentElementNumber= null,
                            ProductCode= "SPID_IDENTITY_PROFESSIONAL",
                            Quantity= 1,
                            Periods= 1,
                            ProductVariantCode= "",
                            ProvisioningParameters = new List<OrderElementProvisioningParameter>()
                            {
                                new OrderElementProvisioningParameter()
                                {
                                    ProvisioningTypeID= 1,
                                    ParameterName= "SPID_IDENTIFICATION_TYPE",
                                    ParameterValue= "SPID_IDENTIFICATION_DEVISU_ONLINE",
                                },
                                // new OrderElementProvisioningParameter()
                                //{
                                //    ProvisioningTypeID= 1,
                                //    ParameterName= "SPID_IDENTITY_ID",
                                //    ParameterValue= "6056928",
                                //},
                                //new OrderElementProvisioningParameter()
                                //{
                                //    ProvisioningTypeID= 0,
                                //    ParameterName= "RENEW_SERVICE_ID",
                                //    ParameterValue= "6056928",
                                //},
                                //new OrderElementProvisioningParameter()
                                //{
                                //    ProvisioningTypeID= 0,
                                //    ParameterName= "SERVICE_ID",
                                //    ParameterValue= "6056928",
                                //}
                            },
                        },
                        new OrderElement()
                        {
                            ElementNumber= 1,
                            ParentElementNumber= 1,
                            ProductCode= "SPID_OTP_MOBILE",
                            Quantity= 1,
                            Periods= 1,
                            ProductVariantCode= "",
                            ProvisioningParameters = new List<OrderElementProvisioningParameter>(){ }
                        },
                         new OrderElement()
                        {
                            ElementNumber= 3,
                            ParentElementNumber= 1,
                            ProductCode= "SPID_IDENTIFICATION_DEVISU_ONLINE",
                            Quantity= 1,
                            Periods= 0,
                            ProductVariantCode= "",
                            ProvisioningParameters = new List<OrderElementProvisioningParameter>(){ }
                        },
                    },
                    VoucherCode = null,
                    ContractSignatures = null,
                    ConventionCode = null,
                    SelectedPayment = null
                },

            };

            //Controller.UserContext = new Aruba.Interfaces.Common.UserContext()
            //{
            //    CompanyID = 1,
            //    SubjectID = (int)Aruba.Interfaces.Common.SubjectType.Company,
            //    CompanyCode = "ARUBA",
            //    UseCache = false,
            //    UserName = "admin-intranet@aruba.it",
            //    CompanyTypeID = 1,
            //};
            var apiResponse = Controller.PostOrderESecurity(order, true, null);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }




        [TestMethod]
        public void TestGetAutoRenewOrderPrice()
        {
            int testServiceID = 5912;
            int testDuration = 1; //years
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetAutoRenewOrderPrice");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var apiResponse = Controller.GetAutoRenewOrderPrice(testServiceID, testDuration, null);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_CheckAnagraphic()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostOrderESecurity");

            DefaultUserAuthData.Login = "10851134@aruba.it";
            DefaultUserAuthData.Password = "12345678Ab!";
            DefaultUserAuthData.Provider = "Aruba";

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);
            try
            {
                // Call WebAPI
                //var orderDTO = JsonConvert.DeserializeObject<Aruba.Business.DTO.CustomerOrder>("{\"OrderCustomerIdentities\":null,\"OwnerData\":null,\"OwnerDataLegalRepresentative\":null,\"InvoiceData\":null,\"Order\":{\"CustomerCode\":\"10845801\",\"CompanyCode\":\"Aruba\",\"BrandCode\":\"Aruba\",\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"SPID_IDENTITY_PROFESSIONAL\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[{\"ProvisioningTypeID\":1,\"ParameterName\":\"SPID_IDENTIFICATION_TYPE\",\"ParameterValue\":\"SPID_IDENTIFICATION_SIGNATURE\"}],\"ProductVariantCode\":\"\"},{\"ElementNumber\":2,\"ParentElementNumber\":1,\"ProductCode\":\"SPID_OTP_MOBILE\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"}],\"VoucherCode\":null,\"ContractSignatures\":[{\"ContractCode\":\"ESEC_SPID_CGC\",\"IsSigned\":true,\"Language\":\"it\",\"Version\":1},{\"ContractCode\":\"ESEC_SPID_VESS\",\"IsSigned\":true,\"Language\":\"it\",\"Version\":1}],\"ConventionCode\":null,\"SelectedPayment\":null},\"ShipmentDetail\":null,\"ForceDefaultVatRate\":null,\"ConventionCode\":\"\",\"CanExtendIdentity\":true,\"SelectedPayment\":{\"PaymentTypeCode\":\"CreditCard\",\"PaymentTypeSubCode\":\"CCRED\",\"UseAutoRenew\":true},\"CustomerInvoiceIdentity\":{\"InvoicePec\":null,\"SdiCode\":null,\"CustomerType\":1}}");
                //var orderDTO = JsonConvert.DeserializeObject<Aruba.Business.DTO.CustomerOrder>("{\"OrderCustomerIdentities\":null,\"OwnerData\":null,\"OwnerDataLegalRepresentative\":null,\"InvoiceData\":null,\"Order\":{\"CustomerCode\":\"10847568\",\"CompanyCode\":\"Aruba\",\"BrandCode\":\"Aruba\",\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"SPID_IDENTITY_PROFESSIONAL\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[{\"ProvisioningTypeID\":1,\"ParameterName\":\"SPID_IDENTIFICATION_TYPE\",\"ParameterValue\":\"SPID_IDENTIFICATION_SPID_IDENTITY_PERSONAL\"}],\"ProductVariantCode\":\"\"},{\"ElementNumber\":2,\"ParentElementNumber\":1,\"ProductCode\":\"SPID_OTP_MOBILE\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"}],\"VoucherCode\":null,\"ContractSignatures\":[{\"ContractCode\":\"ESEC_SPID_CGC\",\"IsSigned\":true,\"Language\":\"it\",\"Version\":1},{\"ContractCode\":\"ESEC_SPID_VESS\",\"IsSigned\":true,\"Language\":\"it\",\"Version\":1}],\"ConventionCode\":null,\"SelectedPayment\":null},\"ShipmentDetail\":null,\"ForceDefaultVatRate\":null,\"ConventionCode\":\"\",\"CanExtendIdentity\":true,\"SelectedPayment\":{\"PaymentTypeCode\":\"CreditCard\",\"PaymentTypeSubCode\":\"CCRED\",\"UseAutoRenew\":true},\"CustomerInvoiceIdentity\":{\"InvoicePec\":null,\"SdiCode\":null,\"CustomerType\":1}}");
                //var orderDTO = JsonConvert.DeserializeObject<Aruba.Business.DTO.CustomerOrder>("{\"ServiceId\":6056928,\"OrderCustomerIdentities\":null,\"OwnerData\":null,\"OwnerDataLegalRepresentative\":null,\"InvoiceData\":null,\"Order\":{\"CustomerCode\":\"12407813\",\"CompanyCode\":\"Aruba\",\"BrandCode\":\"Aruba\",\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"SPID_IDENTITY_PROFESSIONAL\",\"Quantity\":1,\"Periods\":0,\"ProvisioningParameters\":[{\"ProvisioningTypeID\":1,\"ParameterName\":\"SPID_IDENTITY_ID\",\"ParameterValue\":\"6056928\"},{\"ProvisioningTypeID\":0,\"ParameterName\":\"RENEW_SERVICE_ID\",\"ParameterValue\":\"6056928\"}],\"ProductVariantCode\":\"\"},{\"ElementNumber\":2,\"ParentElementNumber\":1,\"ProductCode\":\"SPID_OTP_DISPLAY\",\"Quantity\":1,\"Periods\":2,\"ProvisioningParameters\":[{\"ProvisioningTypeID\":0,\"ParameterName\":\"PRICING_TYPE_ID\",\"ParameterValue\":\"4\"}],\"ProductVariantCode\":\"\"},{\"ElementNumber\":3,\"ParentElementNumber\":1,\"ProductCode\":\"SPID_SHIPPING_COST\",\"Quantity\":1,\"Periods\":0,\"ProvisioningParameters\":[{\"ProvisioningTypeID\":0,\"ParameterName\":\"PRICING_TYPE_ID\",\"ParameterValue\":\"1\"}],\"ProductVariantCode\":\"\"}],\"VoucherCode\":null,\"ContractSignatures\":[{\"ContractCode\":\"ESEC_SPID_CGC\",\"IsSigned\":true,\"Language\":\"it\",\"Version\":1},{\"ContractCode\":\"ESEC_SPID_VESS\",\"IsSigned\":true,\"Language\":\"it\",\"Version\":1}],\"ConventionCode\":null,\"SelectedPayment\":null},\"ShipmentDetail\":{\"UseResidenceAddress\":false,\"IdDeliveryPointType\":null,\"Place\":null,\"Name\":\"Fibba\",\"LastName\":\"Gumoppota\",\"CountryCode\":\"IT\",\"ProvinceCode\":\"MC\",\"CityName\":\"Belforte del Chienti\",\"Address\":\"thyj, SNC\",\"ZipCode\":\"11111\",\"ShipmentPhone\":null,\"ShipmentEmail\":null,\"DeliveryPointWeekTime\":null,\"DeliveryPointSaturdayTime\":null},\"ForceDefaultVatRate\":null,\"ConventionCode\":\"\",\"CanExtendIdentity\":true,\"SelectedPayment\":{\"PaymentTypeCode\":\"PayPal\",\"PaymentTypeSubCode\":\"PAYP\",\"UseAutoRenew\":true},\"CustomerInvoiceIdentity\":null,\"SubAccount\":null}");
                // Estensione
                var orderDTO = JsonConvert.DeserializeObject<Aruba.Business.DTO.CustomerOrder>("{\"ServiceId\":2226772,\"OrderCustomerIdentities\":null,\"OwnerData\":null,\"OwnerDataLegalRepresentative\":null,\"InvoiceData\":null,\"Order\":{\"CustomerCode\":\"10929094\",\"CompanyCode\":\"Aruba\",\"BrandCode\":\"Aruba\",\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"SPID_IDENTITY_PROFESSIONAL\",\"Quantity\":1,\"Periods\":0,\"ProvisioningParameters\":[{\"ProvisioningTypeID\":1,\"ParameterName\":\"SPID_IDENTITY_ID\",\"ParameterValue\":\"2226772\"},{\"ProvisioningTypeID\":0,\"ParameterName\":\"RENEW_SERVICE_ID\",\"ParameterValue\":\"2226772\"}],\"ProductVariantCode\":\"\"},{\"ElementNumber\":2,\"ParentElementNumber\":1,\"ProductCode\":\"SPID_L3_ASSOCIATION\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[{\"ProvisioningTypeID\":0,\"ParameterName\":\"RENEW_SERVICE_ID\",\"ParameterValue\":\"2226774\"},{\"ProvisioningTypeID\":0,\"ParameterName\":\"PRICING_TYPE_ID\",\"ParameterValue\":\"3\"}],\"ProductVariantCode\":\"\"},{\"ElementNumber\":3,\"ParentElementNumber\":1,\"ProductCode\":\"SPID_OTP_DISPLAY\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[{\"ProvisioningTypeID\":0,\"ParameterName\":\"PRICING_TYPE_ID\",\"ParameterValue\":\"4\"}],\"ProductVariantCode\":\"\"},{\"ElementNumber\":4,\"ParentElementNumber\":1,\"ProductCode\":\"SPID_SHIPPING_COST\",\"Quantity\":1,\"Periods\":0,\"ProvisioningParameters\":[{\"ProvisioningTypeID\":0,\"ParameterName\":\"PRICING_TYPE_ID\",\"ParameterValue\":\"1\"}],\"ProductVariantCode\":\"\"}],\"VoucherCode\":null,\"ContractSignatures\":[{\"ContractCode\":\"ESEC_SPID_CGC\",\"IsSigned\":true,\"Language\":\"it\",\"Version\":1},{\"ContractCode\":\"ESEC_SPID_VESS\",\"IsSigned\":true,\"Language\":\"it\",\"Version\":1}],\"ConventionCode\":null,\"SelectedPayment\":null},\"ShipmentDetail\":{\"UseResidenceAddress\":false,\"IdDeliveryPointType\":null,\"Place\":null,\"Name\":\"Tevvo\",\"LastName\":\"Ratutaggo\",\"CountryCode\":\"IT\",\"ProvinceCode\":\"AG\",\"CityName\":\"Agrigento\",\"Address\":\"via 123, SNC\",\"ZipCode\":\"00123\",\"ShipmentPhone\":null,\"ShipmentEmail\":null,\"DeliveryPointWeekTime\":null,\"DeliveryPointSaturdayTime\":null},\"ForceDefaultVatRate\":null,\"ConventionCode\":\"\",\"CanExtendIdentity\":true,\"SelectedPayment\":{\"PaymentTypeCode\":\"CreditCard\",\"PaymentTypeSubCode\":\"CCRED\",\"UseAutoRenew\":true},\"CustomerInvoiceIdentity\":null,\"SubAccount\":null}");
                // Rinnovo
                //var orderDTO = JsonConvert.DeserializeObject<Aruba.Business.DTO.CustomerOrder>("{\"ServiceId\":2226772,\"OrderCustomerIdentities\":null,\"OwnerData\":null,\"OwnerDataLegalRepresentative\":null,\"InvoiceData\":null,\"Order\":{\"CustomerCode\":\"10929094\",\"CompanyCode\":\"Aruba\",\"BrandCode\":\"Aruba\",\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"SPID_IDENTITY_PROFESSIONAL\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[{\"ProvisioningTypeID\":1,\"ParameterName\":\"SPID_IDENTITY_ID\",\"ParameterValue\":\"2226772\"},{\"ProvisioningTypeID\":0,\"ParameterName\":\"RENEW_SERVICE_ID\",\"ParameterValue\":\"2226772\"}],\"ProductVariantCode\":\"\"},{\"ElementNumber\":2,\"ParentElementNumber\":1,\"ProductCode\":\"SPID_L3_ASSOCIATION\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[{\"ProvisioningTypeID\":0,\"ParameterName\":\"RENEW_SERVICE_ID\",\"ParameterValue\":\"2226774\"},{\"ProvisioningTypeID\":0,\"ParameterName\":\"PRICING_TYPE_ID\",\"ParameterValue\":\"3\"}],\"ProductVariantCode\":\"\"},{\"ElementNumber\":3,\"ParentElementNumber\":1,\"ProductCode\":\"SPID_OTP_DISPLAY\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[{\"ProvisioningTypeID\":0,\"ParameterName\":\"PRICING_TYPE_ID\",\"ParameterValue\":\"4\"}],\"ProductVariantCode\":\"\"},{\"ElementNumber\":4,\"ParentElementNumber\":1,\"ProductCode\":\"SPID_SHIPPING_COST\",\"Quantity\":1,\"Periods\":0,\"ProvisioningParameters\":[{\"ProvisioningTypeID\":0,\"ParameterName\":\"PRICING_TYPE_ID\",\"ParameterValue\":\"1\"}],\"ProductVariantCode\":\"\"}],\"VoucherCode\":null,\"ContractSignatures\":[{\"ContractCode\":\"ESEC_SPID_CGC\",\"IsSigned\":true,\"Language\":\"it\",\"Version\":1},{\"ContractCode\":\"ESEC_SPID_VESS\",\"IsSigned\":true,\"Language\":\"it\",\"Version\":1}],\"ConventionCode\":null,\"SelectedPayment\":null},\"ShipmentDetail\":{\"UseResidenceAddress\":false,\"IdDeliveryPointType\":null,\"Place\":null,\"Name\":\"Tevvo\",\"LastName\":\"Ratutaggo\",\"CountryCode\":\"IT\",\"ProvinceCode\":\"AG\",\"CityName\":\"Agrigento\",\"Address\":\"via 123, SNC\",\"ZipCode\":\"00123\",\"ShipmentPhone\":null,\"ShipmentEmail\":null,\"DeliveryPointWeekTime\":null,\"DeliveryPointSaturdayTime\":null},\"ForceDefaultVatRate\":null,\"ConventionCode\":\"\",\"CanExtendIdentity\":true,\"SelectedPayment\":{\"PaymentTypeCode\":\"CreditCard\",\"PaymentTypeSubCode\":\"CCRED\",\"UseAutoRenew\":true},\"CustomerInvoiceIdentity\":null,\"SubAccount\":null}");

                var apiResponse = Controller.PostOrderESecurity(orderDTO, false, null);
                Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
            }
            catch (Aruba.MessageBrokerSystem.Entities.WorkflowOperationException)
            {
                Assert.Fail();
            }
            catch (Exception)
            {
                Assert.Fail();
            }

        }

        [TestMethod]
        public void Test()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostOrderESecuritySpidRenew");

            DefaultUserAuthData.Login = "admin-esecurity@aruba.it";
            DefaultUserAuthData.Password = "123aruba";
            DefaultUserAuthData.Provider = "Aruba";

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);
            try
            {
                // Call WebAPI
                var orderDTO = new ESecuritySpidProcessedOrder
                {
                    DurationInMonths = 12,
                    IdentityId = "AIDP0210007777"
                };
                var apiResponse = Controller.PostESecuritySpidProcessedRenewOrder(orderDTO, true, null);
                Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
            }
            catch (Aruba.MessageBrokerSystem.Entities.WorkflowOperationException)
            {
                Assert.Fail();
            }
            catch (Exception exce)
            {
                exce.ToString();
                Assert.Fail();
            }
        }
    }

    [TestClass]
    public class UnitTest_WebApi_ESecurityDocFly : UnitTest_WebApi_Base<DocFlyController>
    {
        [TestMethod]
        public void Test_GetDocFlyDatiAzienda_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetInfoAzienda");

            // Authenticate login & get token
            var respAuth = Authenticate(GetInfrastructureAdminUser());
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var apiResponse = Controller.GetInfoAzienda("docfly_6976832_3");
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
        private Aruba.Business.DTO.UserAuthData GetInfrastructureAdminUser()
        {
            return new Aruba.Business.DTO.UserAuthData()
            {
                Login = "admin-esecurity@aruba.it",
                Password = "123aruba",
                CompanyCode = "ARUBA",
                RequiredBrandCodes = DefaultRequiredBrandCodes,
                RequiredSubjectTypes = DefaultRequiredSubjectTypes,
                RequiredRoles = DefaultRequiredRoles,
            };
        }

    }

    [TestClass]
    public class UnitTest_WebApi_ESecurity_Spid : UnitTest_WebApi_Base<SpidController>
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
        public void Test_PostImportSpidService()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostImportSpidService");

            // Authenticate login & get token
            var respAuth = Authenticate(new Aruba.Business.DTO.UserAuthData()
            {
                Login = "external-spid@aruba.it",
                Password = "123aruba",
                CompanyCode = "ARUBA",
                RequiredBrandCodes = DefaultRequiredBrandCodes,
                RequiredSubjectTypes = DefaultRequiredSubjectTypes,
                RequiredRoles = DefaultRequiredRoles,
            });

            // Call WebAPI
            var request = new Aruba.Business.DTO.PostImportSpidServiceRequest()
            {
                Contracts = new System.Collections.Generic.List<Aruba.Business.DTO.ContractConsensus>()
                {
                    new Aruba.Business.DTO.ContractConsensus()
                    {
                        ChannelType = Aruba.Business.DTO.Enums.GdprContractsConsensusChannelType.All,
                        Consensus = true,
                        ContractId = 18,
                        ContractTypeCode = "T"
                    },
                    new Aruba.Business.DTO.ContractConsensus()
                    {
                        ChannelType = Aruba.Business.DTO.Enums.GdprContractsConsensusChannelType.All,
                        Consensus = true,
                        ContractId = 36,
                        ContractTypeCode = "E"
                    },
                       new Aruba.Business.DTO.ContractConsensus()
                    {
                        ChannelType = Aruba.Business.DTO.Enums.GdprContractsConsensusChannelType.All,
                        Consensus = true,
                        ContractId = 40,
                        ContractTypeCode = "M"
                    },
                    new Aruba.Business.DTO.ContractConsensus()
                    {
                        ChannelType = Aruba.Business.DTO.Enums.GdprContractsConsensusChannelType.All,
                        Consensus = true,
                        ContractId = 44,
                        ContractTypeCode = "P"
                    },
                },
                CustomerData = new Aruba.Business.DTO.SpidImportDemographicData()
                {
                    CustomerType = 1,
                    FirstName = "Vobizzeno",
                    LastName = "Bevvu",
                    FiscalCode = "BVVVZZ00D17B606B",
                    Address = "Address",
                    City = "Naples",
                    PR = "NA",
                    ZIPCode = "Z300",
                    CoutryCode = "IT",
                    CellPhoneNumber = "+39333123456",
                    TelNumber = "+39333123456",
                    Email = "g.baruzzi@fastcode.it",
                },
                IdentityService = new IdentityService()
                {
                    IdentityTypeCode = SpidIdentityType.SPID_IDENTITY_INDIVIDUAL,
                    DurationYears = 1,
                    EncryptedIdentityID = "TESTAIDP",
                },
                OptServices = new List<SpidOTPServices>() {
                    new SpidOTPServices()
                    {
                        CredentialID = "1",
                        DurationYears = 1,
                        ExpireDate = Convert.ToDateTime("2021-07-06T12:52:15.403+02:00"),
                        OTPType = SpidOtpType.SPID_OTP_MOBILE
                    }
                },
                RequestClientIp = null,
                SendMailNewCustomerCredentials = true,
                SendMailOrderConfirm = true,
                UseCustomTemplateForNotifications = false,
                ConventionCode = "MIGIDESPID",
            };
            var apiResponse = Controller.PostImportSpidService(request);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_PostImportSpidService_JSON()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostImportSpidService");

            // Authenticate login & get token
            var respAuth = Authenticate(new Aruba.Business.DTO.UserAuthData()
            {
                Login = "external-spid@aruba.it",
                Password = "123aruba",
                CompanyCode = "ARUBA",
                RequiredBrandCodes = DefaultRequiredBrandCodes,
                RequiredSubjectTypes = DefaultRequiredSubjectTypes,
                RequiredRoles = DefaultRequiredRoles,
            });

            // Call WebAPI
            PostImportSpidServiceRequest request = Newtonsoft.Json.JsonConvert.DeserializeObject<PostImportSpidServiceRequest>("{\"CustomerData\": {\"CustomerType\": 1,\"FirstName\": \"Luggezena\",\"LastName\": \"Vedufatta\",\"FiscalCode\": \"VDFLGZ50A42C735F\",\"Address\": \"viale tapuffe, 368\",\"City\": \"Naples\",\"PR\": \"NA\",\"ZIPCode\": \"Z300\",\"CoutryCode\": \"IT\",\"CellPhoneNumber\": \"+39333123456\",\"TelNumber\": \"+39333123456\",\"Email\": \"g.baruzzi@fastcode.it\",},\"IdentityService\": {\"IdentityTypeCode\": 1,\"IdentityID\": \"AIDP0000000001\",\"ActivatedDate\": \"2022-07-01T00:00:00\",\"ExpiresDate\": \"2023-07-01T00:00:00\",\"DurationYears\": 1,\"EncryptedIdentityID\": \"TESTAIDP\"},\"OptServices\": [{\"OTPType\": 1,\"ActivatedDate\": \"2022-07-01T00:00:00\",\"ExpireDate\": \"2023-07-01T00:00:00\",\"DurationYears\": 1,\"CredentialID\": \"1\"}],\"L3Services\": null,\"Contracts\": [{\"ContractId\": 18,\"ContractTypeCode\": \"T\",\"ChannelType\": 1,\"Consensus\": true},{\"ContractId\": 36,\"ContractTypeCode\": \"E\",\"ChannelType\": 1,\"Consensus\": true},{\"ContractId\": 40,\"ContractTypeCode\": \"M\",\"ChannelType\": 1,\"Consensus\": true},{\"ContractId\": 44,\"ContractTypeCode\": \"P\",\"ChannelType\": 1,\"Consensus\": true}],\"SendMailOrderConfirm\": true,\"SendMailNewCustomerCredentials\": true,\"UseCustomTemplateForNotifications\": false,\"ConventionCode\": \"IMPCDRL22\",\"RequestClientIp\": null}");
            var apiResponse = Controller.PostImportSpidService(request);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_ValidateSpid_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetTokenFromSpidID");

            // Authenticate login & get token
            var respAuth = Authenticate(_userAuthDataEsecurity);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var apiResponse = Controller.GetTokenFromSpidID("AIDP0123451697", "127.0.0.1");
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetSpidProvisioningDetail_KO()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetSpidProvisioningDetail");

            // Authenticate login & get token
            var respAuth = Authenticate(_userAuthDataEsecurity);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var apiResponse = Controller.GetSpidProvisioningDetail(2213535);
            Assert.IsFalse(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException), "Request cannot be null")]
        public void Test_UpdateSpidData_NoRequest()
        {
            // Configure controller
            ConfigureController(HttpMethod.Put, "UpdateSpidData");

            // Authenticate login & get token
            var respAuth = Authenticate(_userAuthDataEsecurity);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var apiResponse = Controller.UpdateSpidData(null);
        }



        [TestMethod]
        public void Test_UpdateSpidData_InvalidCustomerID()
        {
            // Configure controller
            ConfigureController(HttpMethod.Put, "UpdateSpidData");

            // Authenticate login & get token
            var respAuth = Authenticate(_userAuthDataEsecurity);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var request = new List<UpdateSpidDataRequest>(){
                new UpdateSpidDataRequest() {
                    IdentityId = "AIDP0000000445",
                    IdentityTypeEnum = "PERSONA_GIURIDICA",
                    ExternalId = "123",
                    StatusEnum = "ATTIVA",
                    ExpirationDateUtc = DateTime.Parse("2022-04-23T18:22:15.721Z"),
                    Credentials = null
                }
            };

            // Call WebAPI
            var apiResponse = Controller.UpdateSpidData(request);

            Assert.AreEqual("AIDP0000000445", apiResponse.Body[0].IdentityId);
            Assert.AreEqual(-1, apiResponse.Body[0].ResultCode);
            Assert.IsTrue(apiResponse.Body[0].ResultMessage.StartsWith("ERROR"));
            Assert.IsTrue(apiResponse.Body[0].ResultMessage.Contains("CustomerId"));
        }

        [TestMethod]
        public void Test_UpdateSpidData_InvalidIdentityID()
        {
            // Configure controller
            ConfigureController(HttpMethod.Put, "UpdateSpidData");

            // Authenticate login & get token
            var respAuth = Authenticate(_userAuthDataEsecurity);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var request = new List<UpdateSpidDataRequest>(){
                new UpdateSpidDataRequest() {
                    IdentityId = "non-existing-AIDP",
                    IdentityTypeEnum = "PERSONA_FISICA",
                    ExternalId = "5394554",
                    StatusEnum = "ATTIVA",
                    ExpirationDateUtc = DateTime.Parse("2022-04-23T18:22:15.721Z"),
                    Credentials = null
                }
            };

            // Call WebAPI
            var apiResponse = Controller.UpdateSpidData(request);

            Assert.AreEqual("non-existing-AIDP", apiResponse.Body[0].IdentityId);
            Assert.AreEqual(-1, apiResponse.Body[0].ResultCode);
            Assert.IsTrue(apiResponse.Body[0].ResultMessage.StartsWith("ERROR"));
            Assert.IsTrue(apiResponse.Body[0].ResultMessage.Contains("IdentityId"));
        }

        [TestMethod]
        public void Test_UpdateSpidData_ValidRequest_Identity()
        {
            // Configure controller
            ConfigureController(HttpMethod.Put, "UpdateSpidData");

            // Authenticate login & get token
            var respAuth = Authenticate(_userAuthDataEsecurity);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var request = new List<UpdateSpidDataRequest>(){
                new UpdateSpidDataRequest() {
                    IdentityId = "AIDP0000015368",
                    IdentityTypeEnum = "PERSONA_FISICA",
                    ExternalId = "3414813",
                    StatusEnum = "SOSPESA",
                    ExpirationDateUtc = DateTime.Parse("2024-09-01T04:04:51.597Z"),
                    Credentials = null
                }
            };

            // Call WebAPI
            var apiResponse = Controller.UpdateSpidData(request);

            Assert.AreEqual("AIDP0000015368", apiResponse.Body[0].IdentityId);
            Assert.AreEqual(200, apiResponse.Body[0].ResultCode);
            Assert.IsTrue(apiResponse.Body[0].ResultMessage.StartsWith("Update operation completed"));
        }

        [TestMethod]
        public void Test_UpdateSpidData_InvalidCredentialId()
        {
            // Configure controller
            ConfigureController(HttpMethod.Put, "UpdateSpidData");

            // Authenticate login & get token
            var respAuth = Authenticate(_userAuthDataEsecurity);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var request = new List<UpdateSpidDataRequest>(){
                new UpdateSpidDataRequest() {
                    IdentityId = "AIDP0210010728",
                    IdentityTypeEnum = "PERSONA_FISICA",
                    ExternalId = "10855829-2222386",
                    StatusEnum = Aruba.ServiceReferences.ExentricaSignUpService.tipoStatoIdentitaEnum.REVOCATA.ToString(),
                    ExpirationDateUtc = new DateTime(2026,04,23),
                    Credentials = new List<SpidCredentialStatus>()
                    {
                        new SpidCredentialStatus()
                        {
                            CredentialId = 65230,
                            CredentialLevelEnum = Aruba.ServiceReferences.ExentricaSignUpService.tipoLivelloSpidEnum.SPID2.ToString(),
                            CredentialTypeEnum = Aruba.ServiceReferences.ExentricaSignUpService.tipoCredenzialeEnum.OTP_MOBILE_NEW.ToString(),
                            CredentialTokenTypeEnum = "UNDEFINED",
                            CredentialStatusEnum = Aruba.ServiceReferences.ExentricaSignUpService.tipoStatoCredenzialeEnum.REVOCATA.ToString(),
                            CredentialExpirationDateUtc = new DateTime(2026,04,23),
                        }
                    }
                }
            };

            // Call WebAPI
            var apiResponse = Controller.UpdateSpidData(request);

            Assert.AreEqual("AIDP0000000445", apiResponse.Body[0].IdentityId);
            Assert.AreEqual(-1, apiResponse.Body[0].ResultCode);
            Assert.IsTrue(apiResponse.Body[0].ResultMessage.StartsWith("ERROR"));
            Assert.IsTrue(apiResponse.Body[0].ResultMessage.Contains("CredentialId"));
        }

        [TestMethod]
        public void Test_UpdateSpidData_NonExistingCredentialLevel()
        {
            // Configure controller
            ConfigureController(HttpMethod.Put, "UpdateSpidData");

            // Authenticate login & get token
            var respAuth = Authenticate(_userAuthDataEsecurity);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var request = new List<UpdateSpidDataRequest>(){
                new UpdateSpidDataRequest() {
                    IdentityId = "AIDP0000000445",
                    IdentityTypeEnum = "PERSONA_FISICA",
                    ExternalId = "5394554",
                    StatusEnum = "ATTIVA",
                    ExpirationDateUtc = DateTime.Parse("2022-04-23T18:22:15.721Z"),
                    Credentials = new List<SpidCredentialStatus>()
                    {
                        new SpidCredentialStatus()
                        {
                            CredentialId = 339,
                            CredentialLevelEnum = "non-existing-level",
                            CredentialTypeEnum = "OTP_MOBILE_NEW",
                            CredentialTokenTypeEnum = "UNDEFINED",
                            CredentialStatusEnum = "ATTIVA",
                            CredentialExpirationDateUtc = DateTime.Parse("2022-04-23T18:22:15.721Z")
                        }
                    }
                }
            };

            // Call WebAPI
            var apiResponse = Controller.UpdateSpidData(request);

            Assert.AreEqual("AIDP0000000445", apiResponse.Body[0].IdentityId);
            Assert.AreEqual(-1, apiResponse.Body[0].ResultCode);
            Assert.IsTrue(apiResponse.Body[0].ResultMessage.StartsWith("ERROR"));
            Assert.IsTrue(apiResponse.Body[0].ResultMessage.Contains("Couldn't parse CredentialLevelEnum"));
        }

        [TestMethod]
        public void Test_UpdateSpidData_NonMatchingCredentialLevel()
        {
            // Configure controller
            ConfigureController(HttpMethod.Put, "UpdateSpidData");

            // Authenticate login & get token
            var respAuth = Authenticate(_userAuthDataEsecurity);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var request = new List<UpdateSpidDataRequest>(){
                new UpdateSpidDataRequest() {
                    IdentityId = "AIDP0000000445",
                    IdentityTypeEnum = "PERSONA_FISICA",
                    ExternalId = "5394554",
                    StatusEnum = "ATTIVA",
                    ExpirationDateUtc = DateTime.Parse("2022-04-23T18:22:15.721Z"),
                    Credentials = new List<SpidCredentialStatus>()
                    {
                        new SpidCredentialStatus()
                        {
                            CredentialId = 339,
                            CredentialLevelEnum = "SPID3",
                            CredentialTypeEnum = "OTP_MOBILE_NEW",
                            CredentialTokenTypeEnum = "UNDEFINED",
                            CredentialStatusEnum = "ATTIVA",
                            CredentialExpirationDateUtc = DateTime.Parse("2022-04-23T18:22:15.721Z")
                        }
                    }
                }
            };

            // Call WebAPI
            var apiResponse = Controller.UpdateSpidData(request);

            Assert.AreEqual("AIDP0000000445", apiResponse.Body[0].IdentityId);
            Assert.AreEqual(-1, apiResponse.Body[0].ResultCode);
            Assert.IsTrue(apiResponse.Body[0].ResultMessage.StartsWith("ERROR"));
            Assert.IsTrue(apiResponse.Body[0].ResultMessage.Contains("Couldn't find a credential with given level and id"));
        }

        [TestMethod]
        public void Test_UpdateSpidData_NonExistingCredentialType()
        {
            // Configure controller
            ConfigureController(HttpMethod.Put, "UpdateSpidData");

            // Authenticate login & get token
            var respAuth = Authenticate(_userAuthDataEsecurity);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var request = new List<UpdateSpidDataRequest>(){
                new UpdateSpidDataRequest() {
                    IdentityId = "AIDP0000000445",
                    IdentityTypeEnum = "PERSONA_FISICA",
                    ExternalId = "5394554",
                    StatusEnum = "ATTIVA",
                    ExpirationDateUtc = DateTime.Parse("2022-04-23T18:22:15.721Z"),
                    Credentials = new List<SpidCredentialStatus>()
                    {
                        new SpidCredentialStatus()
                        {
                            CredentialId = 339,
                            CredentialLevelEnum = "SPID2",
                            CredentialTypeEnum = "non-existing-type",
                            CredentialTokenTypeEnum = "UNDEFINED",
                            CredentialStatusEnum = "ATTIVA",
                            CredentialExpirationDateUtc = DateTime.Parse("2022-04-23T18:22:15.721Z")
                        }
                    }
                }
            };

            // Call WebAPI
            var apiResponse = Controller.UpdateSpidData(request);

            Assert.AreEqual("AIDP0000000445", apiResponse.Body[0].IdentityId);
            Assert.AreEqual(-1, apiResponse.Body[0].ResultCode);
            Assert.IsTrue(apiResponse.Body[0].ResultMessage.StartsWith("ERROR"));
            Assert.IsTrue(apiResponse.Body[0].ResultMessage.Contains("Couldn't parse CredentialTypeEnum"));
        }

        [TestMethod]
        public void Test_UpdateSpidData_NonMatchingCredentialType()
        {
            // Configure controller
            ConfigureController(HttpMethod.Put, "UpdateSpidData");

            // Authenticate login & get token
            var respAuth = Authenticate(_userAuthDataEsecurity);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var request = new List<UpdateSpidDataRequest>(){
                new UpdateSpidDataRequest() {
                    IdentityId = "AIDP0000000445",
                    IdentityTypeEnum = "PERSONA_FISICA",
                    ExternalId = "5394554",
                    StatusEnum = "ATTIVA",
                    ExpirationDateUtc = DateTime.Parse("2022-04-23T18:22:15.721Z"),
                    Credentials = new List<SpidCredentialStatus>()
                    {
                        new SpidCredentialStatus()
                        {
                            CredentialId = 369287,
                            CredentialLevelEnum = "SPID3",
                            CredentialTypeEnum = "OTP_DISPLAY",
                            CredentialTokenTypeEnum = "UNDEFINED",
                            CredentialStatusEnum = "ATTIVA",
                            CredentialExpirationDateUtc = DateTime.Parse("2022-04-23T18:22:15.721Z")
                        }
                    }
                }
            };

            // Call WebAPI
            var apiResponse = Controller.UpdateSpidData(request);

            Assert.AreEqual("AIDP0000000445", apiResponse.Body[0].IdentityId);
            Assert.AreEqual(-1, apiResponse.Body[0].ResultCode);
            Assert.IsTrue(apiResponse.Body[0].ResultMessage.StartsWith("ERROR"));
            Assert.IsTrue(apiResponse.Body[0].ResultMessage.Contains("Couldn't find a credential with given type and id"));
        }

        [TestMethod]
        public void Test_GetRenewServicesCheck_OK()
        {

            ConfigureController(HttpMethod.Get, "GetRenewServicesCheck");
            var respAuth = Authenticate(_userAuthDataEsecurity);
            var apiResponse = Controller.GetRenewServicesCheck(2214020, 3880);
        }


        [TestMethod]
        public void Test_UpdateSpidData_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Put, "UpdateSpidData");

            // Authenticate login & get token
            var respAuth = Authenticate(_userAuthDataEsecurity);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var request = new List<UpdateSpidDataRequest>(){
                new UpdateSpidDataRequest() {
                    IdentityId = "AIDP0210007045",
                    IdentityTypeEnum = "PERSONA_FISICA",
                    ExternalId = "10844206",
                    StatusEnum = "SOSPESA",
                    ExpirationDateUtc = DateTime.Parse("2020-04-23T18:22:15.721Z"),
                    Credentials = new List<SpidCredentialStatus>()
                    {
                        new SpidCredentialStatus()
                        {
                            CredentialId = 60851,
                            CredentialLevelEnum = "SPID2",
                            CredentialTypeEnum = "OTP_MOBILE_NEW",
                            CredentialTokenTypeEnum = "OTP_MOBILE_NEW",
                            CredentialStatusEnum = "ATTIVA",
                            CredentialExpirationDateUtc = DateTime.Parse("2020-04-23T18:22:15.721Z")
                        }
                    }
                }
            };

            // Call WebAPI
            var apiResponse = Controller.UpdateSpidData(request);

            Assert.AreEqual("AIDP0000000445", apiResponse.Body[0].IdentityId);
            Assert.AreEqual(-1, apiResponse.Body[0].ResultCode);
            Assert.IsTrue(apiResponse.Body[0].ResultMessage.StartsWith("ERROR"));
            Assert.IsTrue(apiResponse.Body[0].ResultMessage.Contains("Couldn't parse CredentialTypeEnum"));
        }

        [TestMethod]
        public void GetSpidInfoByFiscalCode_test()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetSpidInfoByFiscalCode");
            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // CF FUNZIONANTI BTTLCU83H27C745H GBLRCR94D14Z133G AAAMRZ65A17H501S
            var result = Controller.GetSpidInfoByFiscalCode("BTTLCU83H27C745H");
            Assert.IsNotNull(result);
            Assert.IsTrue(result.Body.Count >= 1);

        }

    }

    [TestClass]
    public class UnitTest_WebApi_ESecurity_SubConservation : UnitTest_WebApi_Base<SubConservationController>
    {

        [TestMethod]
        public void GetConservationServicesDocFlyImportUser_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetConservationServicesDocFlyImportUser");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var apiResponse = Controller.GetConservationServicesDocFlyImportUser("Test");
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void FindArubaUser_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "FindArubaUser");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var apiResponse = Controller.GetArubaLogin("00012050977");
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void DisableSubConservationServicesDocFlyImport_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "DisableSubConservationServicesDocFlyImport");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var apiResponse = Controller.DisableSubConservationServicesDocFlyImport(new Aruba.Business.DTO.ESecurity.DocFly.DisableSubConservationServicesDocFlyImportRequest() { Username = "Test" });
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void CreateSubConservationServicesDocFlyImport_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "CreateSubConservationServicesDocFlyImport");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var apiResponse = Controller.CreateSubConservationServicesDocFlyImport(new Aruba.Business.DTO.ESecurity.DocFly.CreateSubConservationServicesDocFlyImportRequest() { Username = "Test", ExpireDate = DateTime.Now.AddMonths(2), Email = "g.mancini@fastcode.it" });
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void HasOrderAssociateToSubConservationServicesDocFlyImport_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "HasOrderAssociateToSubConservationServicesDocFlyImport");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var apiResponse = Controller.HasOrderAssociateToSubConservationServicesDocFlyImport("Test");
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void UpdateSubConservationServiceStatus_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "UpdateSubConservationServiceStatus");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var request = new UpdateSubConservationServiceStatusRequest()
            {
                ServiceID = 606175,
                Status = Aruba.Business.DTO.Enums.ServiceStatus.Deactivated
            };
            var apiResponse = Controller.UpdateSubConservationServiceStatus(request);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void GetSubConservationIntranetSearch_Test()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "GetSubConservationIntranetSearch");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var request = new SubConservationIntranetSearchRequest()
            {
                OttieniTotale = false,
                Pagina = 1,
                Dimensione = 25,
                IsGetOrderDetails = null,
                Rinnovo = true,
                IDTipoVendita = 4,
                Evaso = null,
                Pagato = null,
                IncludiAnnullati = false,
                IDStato = 2,
                IDOrdine = 0,
                Login = "",
                Nome = null,
                Cognome = null,
                CodiceFiscale = null,
                PartitaIva = null,
                Email = null,
                DataOrdineInizio = null,
                DataOrdineFine = null,
                DataScadenzaInizio = null,
                DataScadenzaFine = null
            };

            var apiResponse = Controller.GetSubConservationIntranetSearch(request);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }


    }


}
