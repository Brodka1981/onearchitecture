using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.WebApi.Connectivity.Controllers.Connectivity;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Net.Http;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_ConnectivityOrder : UnitTest_WebApi_Base<OrderController>
    {
        UserAuthData AuthData = new UserAuthData()
        {
            Login = "xxx@aruba.it",
            Password = "123aruba",
            CompanyCode = DefaultCompanyCode
        };

        [TestMethod]
        public void PostOrderConnectivity_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "PostOrderConnectivity");

            // Authenticate login & get token
            var respAuth = Authenticate(AuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var order = new CustomerOrder
            {
                CanExtendIdentity = true,
                CustomerInvoiceIdentity = new CustomerInvoiceIdentity
                {
                    CustomerType = Aruba.Business.DTO.Enums.InvoiceCustomerType.Individual
                },
                Order = new Order
                {
                    BrandCode = "Aruba",
                    CompanyCode = "Aruba",
                    ContractSignatures = new List<LegalContractSignature>
                    {
                        new LegalContractSignature
                        {
                            ContractCode = "CONN_FIBRA_CGC",
                            IsSigned = true
                        },
                        new LegalContractSignature
                        {
                            ContractCode = "CONN_FIBRA_VESS",
                            IsSigned = true
                        }
                    },
                    CustomerCode = "9739456",
                    OrderElements = new List<OrderElement>
                    {
                        new OrderElement
                        {
                            ElementNumber = 1,
                            ParentElementNumber = null,
                            Periods = 1,
                            ProductCode = "FIBER_2022",
                            ProvisioningParameters = new List<OrderElementProvisioningParameter>
                            {
                                new OrderElementProvisioningParameter
                                {
                                    ParameterName = "ConnectionType",
                                    ParameterValue = ((int)FiberServiceConnectionType.OpenFiberFtth).ToString()
                                },
                                new OrderElementProvisioningParameter
                                {
                                    ParameterName = "ActivationBuildingId",
                                    ParameterValue = "09_050_050026_8000066574_1"
                                },
                                new OrderElementProvisioningParameter
                                {
                                    ParameterName = "ActivationCity",
                                    ParameterValue = "PISA"
                                },
                                new OrderElementProvisioningParameter
                                {
                                    ParameterName = "ActivationAddress",
                                    ParameterValue = "VIA ACHILLE GRANDI"
                                },
                                new OrderElementProvisioningParameter
                                {
                                    ParameterName = "ActivationAddressNumber",
                                    ParameterValue = "1"
                                },
                                new OrderElementProvisioningParameter
                                {
                                    ParameterName = "ActivationProvinceCode",
                                    ParameterValue = "PI"
                                },
                                new OrderElementProvisioningParameter
                                {
                                    ParameterName = "ActivationZipCode",
                                    ParameterValue = "56122"
                                },
                                new OrderElementProvisioningParameter
                                {
                                    ParameterName = "ContactFirstName",
                                    ParameterValue = "FirstName"
                                },
                                new OrderElementProvisioningParameter
                                {
                                    ParameterName = "ContactLastName",
                                    ParameterValue = "LastName"
                                },
                                new OrderElementProvisioningParameter
                                {
                                    ParameterName = "ContactPhoneNumber",
                                    ParameterValue = "+39123123123"
                                },
                                new OrderElementProvisioningParameter
                                {
                                    ParameterName = "ContactPhoneCountryCode",
                                    ParameterValue = "IT"
                                },
                                new OrderElementProvisioningParameter
                                {
                                    ParameterName = "ActivationType",
                                    ParameterValue = ((int)FiberServiceActivationType.NewActivation).ToString()
                                },
                                //new OrderElementProvisioningParameter
                                //{
                                //    ParameterName = "MigrationCode",
                                //    ParameterValue = "ACQ0961772405OFAG"
                                //},
                                //new OrderElementProvisioningParameter
                                //{
                                //    ParameterName = "MigrationLinePhoneNumbers",
                                //    ParameterValue = "1;2;3;4;5;6;7;8;9;10;11"
                                //}
                            },
                            Quantity = 1
                        },
                        new OrderElement
                        {
                            ElementNumber = 2,
                            ParentElementNumber = 1,
                            Periods = 1,
                            ProductCode = "FIBER_ROUTER_FRITZ_7530",
                            ProvisioningParameters = new List<OrderElementProvisioningParameter>(),
                            Quantity = 1
                        },
                        new OrderElement
                        {
                            ElementNumber = 3,
                            ParentElementNumber = 1,
                            Periods = 1,
                            ProductCode = "FIBER_ADDON_STATICIPV4",
                            ProvisioningParameters = new List<OrderElementProvisioningParameter>(),
                            Quantity = 1
                        }
                    }
                }
            };

            // Call WebAPi
            var apiResponse = Controller.PostOrderConnectivity(order);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void PostOrderConnectivity_MISE()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "PostOrderConnectivity");

            // Authenticate login & get token
            var respAuth = Authenticate(AuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var order = new CustomerOrder
            {
                CanExtendIdentity = true,
                CustomerInvoiceIdentity = new CustomerInvoiceIdentity
                {
                    CustomerType = Aruba.Business.DTO.Enums.InvoiceCustomerType.Individual
                },
                Order = new Order
                {
                    BrandCode = "Aruba",
                    CompanyCode = "Aruba",
                    ContractSignatures = new List<LegalContractSignature>
                    {
                        new LegalContractSignature
                        {
                            ContractCode = "CONN_FIBRA_CGC",
                            IsSigned = true
                        },
                        new LegalContractSignature
                        {
                            ContractCode = "CONN_FIBRA_VESS",
                            IsSigned = true
                        }
                    },
                    CustomerCode = "10845802",
                    OrderElements = new List<OrderElement>
                    {
                        new OrderElement
                        {
                            ElementNumber = 1,
                            ParentElementNumber = null,
                            Periods = 1,
                            ProductCode = "FIBER_MISE_ALL",
                            ProvisioningParameters = new List<OrderElementProvisioningParameter>
                            {
                                new OrderElementProvisioningParameter
                                {
                                    ParameterName = "ConnectionType",
                                    ParameterValue = ((int)FiberServiceConnectionType.OpenFiberFtth).ToString()
                                },
                                new OrderElementProvisioningParameter
                                {
                                    ParameterName = "ActivationBuildingId",
                                    ParameterValue = "09_050_050026_8000066574_1"
                                },
                                new OrderElementProvisioningParameter
                                {
                                    ParameterName = "ActivationCity",
                                    ParameterValue = "PISA"
                                },
                                new OrderElementProvisioningParameter
                                {
                                    ParameterName = "ActivationAddress",
                                    ParameterValue = "VIA ACHILLE GRANDI"
                                },
                                new OrderElementProvisioningParameter
                                {
                                    ParameterName = "ActivationAddressNumber",
                                    ParameterValue = "1"
                                },
                                new OrderElementProvisioningParameter
                                {
                                    ParameterName = "ActivationProvinceCode",
                                    ParameterValue = "PI"
                                },
                                new OrderElementProvisioningParameter
                                {
                                    ParameterName = "ActivationZipCode",
                                    ParameterValue = "56122"
                                },
                                new OrderElementProvisioningParameter
                                {
                                    ParameterName = "ContactFirstName",
                                    ParameterValue = "FirstName"
                                },
                                new OrderElementProvisioningParameter
                                {
                                    ParameterName = "ContactLastName",
                                    ParameterValue = "LastName"
                                },
                                new OrderElementProvisioningParameter
                                {
                                    ParameterName = "ContactPhoneNumber",
                                    ParameterValue = "+3900000000"
                                },
                                new OrderElementProvisioningParameter
                                {
                                    ParameterName = "ContactPhoneCountryCode",
                                    ParameterValue = "IT"
                                },
                                new OrderElementProvisioningParameter
                                {
                                    ParameterName = "ActivationType",
                                    ParameterValue = ((int)FiberServiceActivationType.NewActivation).ToString()
                                },
                                new OrderElementProvisioningParameter
                                {
                                    ParameterName = "IsInternalOrder",
                                    ParameterValue = "false"
                                }
                            },
                            Quantity = 1
                        },
                        new OrderElement
                        {
                            ElementNumber = 2,
                            ParentElementNumber = 1,
                            Periods = 1,
                            ProductCode = "FIBER_ROUTER_FRITZ_7530",
                            ProvisioningParameters = new List<OrderElementProvisioningParameter>(),
                            Quantity = 1
                        },
                        new OrderElement
                        {
                            ElementNumber = 3,
                            ParentElementNumber = 1,
                            Periods = 1,
                            ProductCode = "FIBER_ADDON_STATICIPV4",
                            ProvisioningParameters = new List<OrderElementProvisioningParameter>(),
                            Quantity = 1
                        },
                        new OrderElement
                        {
                            ElementNumber = 4,
                            ParentElementNumber = 1,
                            Periods = 1,
                            ProductCode = "FIBER_ADDON_VOICE",
                            ProvisioningParameters = new List<OrderElementProvisioningParameter>(),
                            Quantity = 1
                        },
                        new OrderElement
                        {
                            ElementNumber = 5,
                            ParentElementNumber = 1,
                            Periods = 1,
                            ProductCode = "FIBER_EXTRA_MISE_VAT",
                            ProvisioningParameters = new List<OrderElementProvisioningParameter>(),
                            Quantity = 1
                        },
                        new OrderElement
                        {
                            ElementNumber = 6,
                            ParentElementNumber = 1,
                            Periods = 1,
                            ProductCode = "FIBER_CONTRIBUTION_MISE_INITIAL_OF_AB",
                            ProvisioningParameters = new List<OrderElementProvisioningParameter>(),
                            Quantity = 1
                        }
                    }
                }
            };

            // Call WebAPi
            var apiResponse = Controller.PostOrderConnectivity(order);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }


        [TestMethod]
        public void PostOrderPianetaFibra_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostOrderPianetaFibra");

            // Authenticate login & get token
            var respAuth = Authenticate(AuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var order = new CustomerOrder
            {
                Order = new Order
                {
                    BrandCode = "Aruba",
                    CompanyCode = "Aruba",
                    OrderElements = new List<OrderElement>
                    {
                        new OrderElement
                        {
                            ElementNumber = 1,
                            ParentElementNumber = null,
                            Periods = 1,
                            ProductCode = "FIBER_2022",
                            ProvisioningParameters = new List<OrderElementProvisioningParameter>
                            {
                                new OrderElementProvisioningParameter
                                {
                                    ParameterName = "ConnectionType",
                                    ParameterValue = ((int)FiberServiceConnectionType.OpenFiberFtth).ToString()
                                },
                                new OrderElementProvisioningParameter
                                {
                                    ParameterName = "ActivationBuildingId",
                                    ParameterValue = "09_050_050026_8000066574_1"
                                },
                                new OrderElementProvisioningParameter
                                {
                                    ParameterName = "ActivationCity",
                                    ParameterValue = "PISA"
                                },
                                new OrderElementProvisioningParameter
                                {
                                    ParameterName = "ActivationAddress",
                                    ParameterValue = "VIA ACHILLE GRANDI"
                                },
                                new OrderElementProvisioningParameter
                                {
                                    ParameterName = "ActivationAddressNumber",
                                    ParameterValue = "1"
                                },
                                new OrderElementProvisioningParameter
                                {
                                    ParameterName = "ActivationProvinceCode",
                                    ParameterValue = "PI"
                                },
                                new OrderElementProvisioningParameter
                                {
                                    ParameterName = "ActivationZipCode",
                                    ParameterValue = "56122"
                                },
                                new OrderElementProvisioningParameter
                                {
                                    ParameterName = "ContactFirstName",
                                    ParameterValue = "FirstName"
                                },
                                new OrderElementProvisioningParameter
                                {
                                    ParameterName = "ContactLastName",
                                    ParameterValue = "LastName"
                                },
                                new OrderElementProvisioningParameter
                                {
                                    ParameterName = "ContactPhoneNumber",
                                    ParameterValue = "+39123123123"
                                },
                                new OrderElementProvisioningParameter
                                {
                                    ParameterName = "ContactPhoneCountryCode",
                                    ParameterValue = "IT"
                                },
                                new OrderElementProvisioningParameter
                                {
                                    ParameterName = "ActivationType",
                                    ParameterValue = ((int)FiberServiceActivationType.NewActivation).ToString()
                                },
                                new OrderElementProvisioningParameter
                                {
                                    ParameterName = "PurchaseSessionId",
                                    ParameterValue = Guid.NewGuid().ToString()
                                },
                                //new OrderElementProvisioningParameter
                                //{
                                //    ParameterName = "MigrationCode",
                                //    ParameterValue = "ACQ0961772405OFAG"
                                //},
                                //new OrderElementProvisioningParameter
                                //{
                                //    ParameterName = "MigrationLinePhoneNumbers",
                                //    ParameterValue = "1;2;3;4;5;6;7;8;9;10;11"
                                //}
                            },
                            Quantity = 1
                        },
                        new OrderElement
                        {
                            ElementNumber = 2,
                            ParentElementNumber = 1,
                            Periods = 1,
                            ProductCode = "FIBER_ROUTER_FRITZ_7530",
                            ProvisioningParameters = new List<OrderElementProvisioningParameter>(),
                            Quantity = 1
                        },
                        new OrderElement
                        {
                            ElementNumber = 3,
                            ParentElementNumber = 1,
                            Periods = 1,
                            ProductCode = "FIBER_ADDON_STATICIPV4",
                            ProvisioningParameters = new List<OrderElementProvisioningParameter>(),
                            Quantity = 1
                        }
                    }
                }
            };

            // Call WebAPi
            var apiResponse = Controller.PostOrderPianetaFibra(order);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void PostConnectivityOrderAutoPayNotification_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostConnectivityOrderAutoPayNotification");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var filterParameters = new ConnectivityOrderAutoPayNotification
            {
                OrderId = 87110292, //87110253,
                IsSuccess = false
            };

            // Call WebAPi
            var apiResponse = Controller.PostConnectivityOrderAutoPayNotification(filterParameters);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
    }
}