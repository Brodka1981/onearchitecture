using Microsoft.VisualStudio.TestTools.UnitTesting;
using Aruba.WebApi.DcService.Controllers.Order;
using System.Net.Http;
using DTO = Aruba.Business.DTO;
using Aruba.Business.DTO;
using System.Collections.Generic;
using Aruba.Business.ReadModel.Enums;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_DcsOrder : UnitTest_WebApi_Base<OrderController>
    {

        [TestMethod]
        public void POST_RENEWDCS_OK23()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostOrderDedicatedServers");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest<DTO.CustomerOrder>();
            //apiRequest.Body = MockupFactory.GetFakeDedicatedServerOrder();

            var orderElements = new List<OrderElement>();

            orderElements.Add(new OrderElement
            {
                ElementNumber = 1,
                ParentElementNumber = null,
                Periods = 1,
                ProductCode = "PRO_STORAGE1_5",
                ProvisioningParameters = null,
                Quantity = 1
            });
            orderElements.Add(new OrderElement
            {
                ElementNumber = 2,
                ParentElementNumber = 1,
                Periods = 1,
                ProductCode = "TS2",
                ProvisioningParameters = null,
                Quantity = 1
            });
            orderElements.Add(new OrderElement
            {
                ElementNumber = 3,
                ParentElementNumber = 1,
                Periods = 1,
                ProductCode = "OSW5",
                ProvisioningParameters = null,
                Quantity = 1
            });
            orderElements.Add(new OrderElement
            {
                ElementNumber = 4,
                ParentElementNumber = 1,
                Periods = 1,
                ProductCode = "DB5",
                ProvisioningParameters = null,
                Quantity = 1
            });
            orderElements.Add(new OrderElement
            {
                ElementNumber = 5,
                ParentElementNumber = 1,
                Periods = 1,
                ProductCode = "PSK1",
                ProvisioningParameters = null,
                Quantity = 1
            });
            orderElements.Add(new OrderElement
            {
                ElementNumber = 6,
                ParentElementNumber = 1,
                Periods = 1,
                ProductCode = "CP10",
                ProvisioningParameters = null,
                Quantity = 1
            });
            orderElements.Add(new OrderElement
            {
                ElementNumber = 7,
                ParentElementNumber = 1,
                Periods = 1,
                ProductCode = "DI3",
                ProvisioningParameters = null,
                Quantity = 9
            });
            orderElements.Add(new OrderElement
            {
                ElementNumber = 8,
                ParentElementNumber = 1,
                Periods = 1,
                ProductCode = "DI10",
                ProvisioningParameters = null,
                Quantity = 3
            });
            orderElements.Add(new OrderElement
            {
                ElementNumber = 9,
                ParentElementNumber = 1,
                Periods = 1,
                ProductCode = "BF2bis",
                ProvisioningParameters = null,
                Quantity = 1
            });

            var order = new Order
            {
                CustomerCode = "4840642",
                CompanyCode = "Aruba",
                BrandCode = "Aruba",
                OrderElements = orderElements,
                ContractSignatures = null
            };

            apiRequest.Body = new CustomerOrder
            {
                Order = order
            };

            // Validate parameter
            var apiResponseValidate = ValidateParameter(apiRequest.Body);
            Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

            // Call WebAPi
            var apiResponse = Controller.PostOrderDedicatedServers(apiRequest.Body, false, 26378, 1);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void POST_RENEWDCS_OK24()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostOrderDedicatedServers");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest<DTO.CustomerOrder>();
            //apiRequest.Body = MockupFactory.GetFakeDedicatedServerOrder();

            var orderElements = new List<OrderElement>();

            orderElements.Add(new OrderElement
            {
                ElementNumber = 1,
                ParentElementNumber = null,
                Periods = 1,
                ProductCode = "STD3_3",
                ProvisioningParameters = null,
                Quantity = 1
            });
            orderElements.Add(new OrderElement
            {
                ElementNumber = 2,
                ParentElementNumber = 1,
                Periods = 1,
                ProductCode = "TS2",
                ProvisioningParameters = null,
                Quantity = 1
            });
            orderElements.Add(new OrderElement
            {
                ElementNumber = 3,
                ParentElementNumber = 1,
                Periods = 1,
                ProductCode = "OSW3",
                ProvisioningParameters = null,
                Quantity = 1
            });
            orderElements.Add(new OrderElement
            {
                ElementNumber = 4,
                ParentElementNumber = 1,
                Periods = 1,
                ProductCode = "DB4",
                ProvisioningParameters = null,
                Quantity = 1
            });
            orderElements.Add(new OrderElement
            {
                ElementNumber = 5,
                ParentElementNumber = 1,
                Periods = 1,
                ProductCode = "PSK1",
                ProvisioningParameters = null,
                Quantity = 1
            });
            orderElements.Add(new OrderElement
            {
                ElementNumber = 6,
                ParentElementNumber = 1,
                Periods = 1,
                ProductCode = "MR4",
                ProvisioningParameters = null,
                Quantity = 1
            });
            orderElements.Add(new OrderElement
            {
                ElementNumber = 7,
                ParentElementNumber = 1,
                Periods = 1,
                ProductCode = "DI7",
                ProvisioningParameters = null,
                Quantity = 1
            });
            orderElements.Add(new OrderElement
            {
                ElementNumber = 8,
                ParentElementNumber = 1,
                Periods = 1,
                ProductCode = "BK",
                ProvisioningParameters = null,
                Quantity = 1
            });
            orderElements.Add(new OrderElement
            {
                ElementNumber = 9,
                ParentElementNumber = 1,
                Periods = 1,
                ProductCode = "BK_2",
                ProvisioningParameters = null,
                Quantity = 1
            });

            orderElements.Add(new OrderElement
            {
                ElementNumber = 10,
                ParentElementNumber = 1,
                Periods = 1,
                ProductCode = "OSL1",
                ProvisioningParameters = null,
                Quantity = 1
            });

            orderElements.Add(new OrderElement
            {
                ElementNumber = 11,
                ParentElementNumber = 1,
                Periods = 1,
                ProductCode = "BF2bis",
                ProvisioningParameters = null,
                Quantity = 1
            });

            var order = new Order
            {
                CustomerCode = "5210572",
                CompanyCode = "Aruba",
                BrandCode = "Aruba",
                OrderElements = orderElements,
                ContractSignatures = null
            };

            apiRequest.Body = new CustomerOrder
            {
                Order = order
            };

            // Validate parameter
            var apiResponseValidate = ValidateParameter(apiRequest.Body);
            Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

            // Call WebAPi
            var apiResponse = Controller.PostOrderDedicatedServers(apiRequest.Body, false, 27735, 1);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }


        [TestMethod]
        public void POST_DCSORDER_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostOrderDedicatedServers");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest<DTO.CustomerOrder>();
            //apiRequest.Body = MockupFactory.GetFakeDedicatedServerOrder();


            var orderElements = new List<OrderElement>();

            orderElements.Add(new OrderElement
            {
                ElementNumber = 1,
                ParentElementNumber = null,
                Periods = 2,
                ProductCode = "PRO2_5",
                ProvisioningParameters = null,
                Quantity = 1
            });
            orderElements.Add(new OrderElement
            {
                ElementNumber = 2,
                ParentElementNumber = 1,
                Periods = 2,
                ProductCode = "TS1",
                ProvisioningParameters = null,
                Quantity = 1
            });
            orderElements.Add(new OrderElement
            {
                ElementNumber = 3,
                ParentElementNumber = 1,
                Periods = 2,
                ProductCode = "OS1",
                ProvisioningParameters = null,
                Quantity = 1
            });

            orderElements.Add(new OrderElement
            {
                ElementNumber = 4,
                ParentElementNumber = 1,
                Periods = 2,
                ProductCode = "DI13",
                ProvisioningParameters = null,
                Quantity = 2
            });

            orderElements.Add(new OrderElement
            {
                ElementNumber = 3,
                ParentElementNumber = 1,
                Periods = 2,
                ProductCode = "IP_5",
                ProvisioningParameters = null,
                Quantity = 5
            });

            orderElements.Add(new OrderElement
            {
                ElementNumber = 3,
                ParentElementNumber = 1,
                Periods = 2,
                ProductCode = "BF2bis",
                ProvisioningParameters = null,
                Quantity = 1
            });



            var order = new Order
            {
                CustomerCode = "4342391",
                CompanyCode = "Aruba",
                BrandCode = "Aruba",
                OrderElements = orderElements,
                ContractSignatures = null//new List<LegalContractSignature>(new[] { new LegalContractSignature() { ContractCode = "SD-GENR", IsSigned = true }, new LegalContractSignature() { ContractCode = "SD-VESS", IsSigned = true } })
            };

            apiRequest.Body = new CustomerOrder
            {
                Order = order
            };



            // Validate parameter
            var apiResponseValidate = ValidateParameter(apiRequest.Body);
            Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

            // Call WebAPi
            var apiResponse = Controller.PostOrderDedicatedServers(apiRequest.Body, false, 26378, 1);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }



        [TestMethod]
        public void POST_RENEWDCS_OK11()//test for the task: #17992  -  Downgrade Plesk - Salvataggio costi
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostOrderDedicatedServers");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest<DTO.CustomerOrder>();
            //apiRequest.Body = MockupFactory.GetFakeDedicatedServerOrder();

            var orderElements = new List<OrderElement>();

            orderElements.Add(new OrderElement
            {
                ElementNumber = 1,
                ParentElementNumber = null,
                Periods = 1,
                ProductCode = "BASIC2_2",
                ProvisioningParameters = null,
                Quantity = 1
            });
            orderElements.Add(new OrderElement
            {
                ElementNumber = 2,
                ParentElementNumber = 1,
                Periods = 1,
                ProductCode = "TS1",
                ProvisioningParameters = null,
                Quantity = 1
            });
            orderElements.Add(new OrderElement
            {
                ElementNumber = 3,
                ParentElementNumber = 1,
                Periods = 1,
                ProductCode = "BF2bis",
                ProvisioningParameters = null,
                Quantity = 1
            });
            orderElements.Add(new OrderElement
            {
                ElementNumber = 4,
                ParentElementNumber = 1,
                Periods = 1,
                ProductCode = "OS1",
                ProvisioningParameters = null,
                Quantity = 1
            });
            orderElements.Add(new OrderElement
            {
                ElementNumber = 5,
                ParentElementNumber = 1,
                Periods = 1,
                ProductCode = "PSKL2",
                ProvisioningParameters = null,
                Quantity = 1
            });



            var order = new Order
            {
                CustomerCode = "4342391",
                CompanyCode = "Aruba",
                BrandCode = "Aruba",
                OrderElements = orderElements,
                ContractSignatures = new List<LegalContractSignature>
               {
                   new LegalContractSignature
                   {
                       ContractCode = "SD-GENR",
                       IsSigned = true
                   },
                   new LegalContractSignature
                   {
                       ContractCode = "SD-VESS",
                       IsSigned = true
                   }
               }
            };

            apiRequest.Body = new CustomerOrder
            {
                Order = order
            };

            // Validate parameter
            var apiResponseValidate = ValidateParameter(apiRequest.Body);
            Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

            // Call WebAPi
            var apiResponse = Controller.PostOrderDedicatedServers(apiRequest.Body, false, 26425, 1);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }


        [TestMethod]
        public void POST_RENEWDCS_OK12()//test for the task: #18002  -  Moduli Aggiuntivi Conguaglio
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostOrderDedicatedServers");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest<DTO.CustomerOrder>();
            //apiRequest.Body = MockupFactory.GetFakeDedicatedServerOrder();

            var orderElements = new List<OrderElement>();

            orderElements.Add(new OrderElement
            {
                ElementNumber = 1,
                ParentElementNumber = null,
                Periods = 2,
                ProductCode = "STD3_3",
                ProvisioningParameters = null,
                Quantity = 1
            });
            orderElements.Add(new OrderElement
            {
                ElementNumber = 2,
                ParentElementNumber = 1,
                Periods = 2,
                ProductCode = "TS2",
                ProvisioningParameters = null,
                Quantity = 1
            });
            orderElements.Add(new OrderElement
            {
                ElementNumber = 3,
                ParentElementNumber = 1,
                Periods = 2,
                ProductCode = "OSW3",
                ProvisioningParameters = null,
                Quantity = 1
            });
            orderElements.Add(new OrderElement
            {
                ElementNumber = 4,
                ParentElementNumber = 1,
                Periods = 2,
                ProductCode = "DB1",
                ProvisioningParameters = null,
                Quantity = 1
            });
            orderElements.Add(new OrderElement
            {
                ElementNumber = 5,
                ParentElementNumber = 1,
                Periods = 2,
                ProductCode = "DI7",
                ProvisioningParameters = null,
                Quantity = 2
            });
            orderElements.Add(new OrderElement
            {
                ElementNumber = 6,
                ParentElementNumber = 1,
                Periods = 2,
                ProductCode = "BC11",
                ProvisioningParameters = null,
                Quantity = 1
            });
            orderElements.Add(new OrderElement
            {
                ElementNumber = 7,
                ParentElementNumber = 1,
                Periods = 2,
                ProductCode = "PSK3",
                ProvisioningParameters = null,
                Quantity = 1
            });
            orderElements.Add(new OrderElement
            {
                ElementNumber = 8,
                ParentElementNumber = 1,
                Periods = 2,
                ProductCode = "PSKA6",
                ProvisioningParameters = null,
                Quantity = 5
            });
            orderElements.Add(new OrderElement
            {
                ElementNumber = 9,
                ParentElementNumber = 1,
                Periods = 2,
                ProductCode = "PSKA1",
                ProvisioningParameters = null,
                Quantity = 1
            });
            orderElements.Add(new OrderElement
            {
                ElementNumber = 10,
                ParentElementNumber = 1,
                Periods = 2,
                ProductCode = "PSKA2",
                ProvisioningParameters = null,
                Quantity = 1
            });


            var order = new Order
            {
                CustomerCode = "4342391",
                CompanyCode = "Aruba",
                BrandCode = "Aruba",
                OrderElements = orderElements,

            };

            apiRequest.Body = new CustomerOrder
            {
                Order = order
            };

            // Validate parameter
            var apiResponseValidate = ValidateParameter(apiRequest.Body);
            Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

            // Call WebAPi
            var apiResponse = Controller.PostOrderDedicatedServers(apiRequest.Body, false, 26405, 1);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void POST_RENEWDCS_OK13()//test for the task: #18010  -  Regressione Bande - Errore Prezzi Salvtaggio
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostOrderDedicatedServers");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest<DTO.CustomerOrder>();
            //apiRequest.Body = MockupFactory.GetFakeDedicatedServerOrder();

            var orderElements = new List<OrderElement>();

            orderElements.Add(new OrderElement
            {
                ElementNumber = 1,
                ParentElementNumber = null,
                Periods = 4,
                ProductCode = "STD2_3",
                ProvisioningParameters = null,
                Quantity = 1
            });
            orderElements.Add(new OrderElement
            {
                ElementNumber = 2,
                ParentElementNumber = 1,
                Periods = 4,
                ProductCode = "TS1",
                ProvisioningParameters = null,
                Quantity = 1
            });
            orderElements.Add(new OrderElement
            {
                ElementNumber = 3,
                ParentElementNumber = 1,
                Periods = 4,
                ProductCode = "OS1",
                ProvisioningParameters = null,
                Quantity = 1
            });
            orderElements.Add(new OrderElement
            {
                ElementNumber = 4,
                ParentElementNumber = 1,
                Periods = 4,
                ProductCode = "PSKL2",
                ProvisioningParameters = null,
                Quantity = 1
            });
            orderElements.Add(new OrderElement
            {
                ElementNumber = 5,
                ParentElementNumber = 1,
                Periods = 4,
                ProductCode = "DI3",
                ProvisioningParameters = null,
                Quantity = 2
            });
            orderElements.Add(new OrderElement
            {
                ElementNumber = 6,
                ParentElementNumber = 1,
                Periods = 4,
                ProductCode = "BF2bis",
                ProvisioningParameters = null,
                Quantity = 1
            });

            var order = new Order
            {
                CustomerCode = "4840728",
                CompanyCode = "Aruba",
                BrandCode = "Aruba",
                OrderElements = orderElements,

            };

            apiRequest.Body = new CustomerOrder
            {
                Order = order
            };

            // Validate parameter
            var apiResponseValidate = ValidateParameter(apiRequest.Body);
            Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

            // Call WebAPi
            var apiResponse = Controller.PostOrderDedicatedServers(apiRequest.Body, false, 26400, 1);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }


        [TestMethod]
        public void POST_RENEWDCS_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostOrderDedicatedServers");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest<DTO.CustomerOrder>();

            var orderElements = new List<OrderElement>();

            orderElements.Add(new OrderElement
            {
                ElementNumber = 1,
                ParentElementNumber = null,
                ProductCode = "BASIC1_2",
                Quantity = 1,
                Periods = 2,
                ProvisioningParameters = null
            });
            orderElements.Add(new OrderElement
            {
                ElementNumber = 2,
                ParentElementNumber = 1,
                ProductCode = "TS1",
                Quantity = 1,
                Periods = 2,
                ProvisioningParameters = null
            });
            orderElements.Add(new OrderElement
            {
                ElementNumber = 3,
                ParentElementNumber = 1,
                ProductCode = "BF1bis",
                Quantity = 1,
                Periods = 2,
                ProvisioningParameters = null
            });
            orderElements.Add(new OrderElement
            {
                ElementNumber = 4,
                ParentElementNumber = 1,
                ProductCode = "OS1",
                Quantity = 1,
                Periods = 2,
                ProvisioningParameters = null
            });
            orderElements.Add(new OrderElement
            {
                ElementNumber = 5,
                ParentElementNumber = 1,
                ProductCode = "PSKL2",
                Quantity = 1,
                Periods = 2,
                ProvisioningParameters = null
            });
            orderElements.Add(new OrderElement
            {
                ElementNumber = 6,
                ParentElementNumber = 1,
                ProductCode = "PSKAL2",
                Quantity = 1,
                Periods = 2,
                ProvisioningParameters = null
            });

            var order = new Order
            {
                CustomerCode = "5210572",
                CompanyCode = "Aruba",
                BrandCode = "Aruba",
                OrderElements = orderElements,
                ContractSignatures = new List<LegalContractSignature>(new[] { new LegalContractSignature() { ContractCode = "SD-GENR", IsSigned = true }, new LegalContractSignature() { ContractCode = "SD-VESS", IsSigned = true } })
            };

            apiRequest.Body = new CustomerOrder
            {
                Order = order
            };

            // Validate parameter
            var apiResponseValidate = ValidateParameter(apiRequest.Body);
            Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

            // Call WebAPI
            var apiResponse = Controller.PostOrderDedicatedServers(apiRequest.Body, false, 27778, 1);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void POST_RENEWDCS_WRONGQUANTITY_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostOrderDedicatedServers");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest<DTO.CustomerOrder>();
            //apiRequest.Body = MockupFactory.GetFakeDedicatedServerOrder();

            var orderElements = new List<OrderElement>();

            orderElements.Add(new OrderElement
            {
                ElementNumber = 1,
                ParentElementNumber = null,
                Periods = 1,
                ProductCode = "STD2_3",
                ProvisioningParameters = null,
                Quantity = 1
            });
            orderElements.Add(new OrderElement
            {
                ElementNumber = 2,
                ParentElementNumber = 1,
                Periods = 1,
                ProductCode = "TS1",
                ProvisioningParameters = null,
                Quantity = 1
            });
            orderElements.Add(new OrderElement
            {
                ElementNumber = 3,
                ParentElementNumber = 1,
                Periods = 1,
                ProductCode = "DI3",
                ProvisioningParameters = null,
                Quantity = 2
            });
            orderElements.Add(new OrderElement
            {
                ElementNumber = 4,
                ParentElementNumber = 1,
                Periods = 1,
                ProductCode = "BF2bis",
                ProvisioningParameters = null,
                Quantity = 1
            });
            orderElements.Add(new OrderElement
            {
                ElementNumber = 5,
                ParentElementNumber = 1,
                Periods = 1,
                ProductCode = "OS1",
                ProvisioningParameters = null,
                Quantity = 1
            });
            orderElements.Add(new OrderElement
            {
                ElementNumber = 6,
                ParentElementNumber = 1,
                Periods = 1,
                ProductCode = "PSKL2",
                ProvisioningParameters = null,
                Quantity = 1
            });
            orderElements.Add(new OrderElement
            {
                ElementNumber = 7,
                ParentElementNumber = 1,
                Periods = 1,
                ProductCode = "PSKAL5",
                ProvisioningParameters = null,
                Quantity = 4
            });


            var order = new Order
            {
                CustomerCode = "4342391",
                CompanyCode = "Aruba",
                BrandCode = "Aruba",
                OrderElements = orderElements,
                ContractSignatures = new List<LegalContractSignature>(
                new[]{
                    new LegalContractSignature() {ContractCode = "SD-GENR", IsSigned = true},
                    new LegalContractSignature() {ContractCode = "SD-VESS", IsSigned = true}
                })
            };

            apiRequest.Body = new CustomerOrder
            {
                Order = order
            };

            // Validate parameter
            var apiResponseValidate = ValidateParameter(apiRequest.Body);
            Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

            // Call WebAPi
            var apiResponse = Controller.PostOrderDedicatedServers(apiRequest.Body, false, 26513, (int)ServiceTypes.DedicatedServer);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void POST_RENEWHOUSING_AS_IS_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostOrderDedicatedServers");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest<DTO.CustomerOrder>();
            //apiRequest.Body = MockupFactory.GetFakeDedicatedServerOrder();

            // Call WebAPi
            var apiResponse = Controller.PostOrderDedicatedServers(null, false, 3909, (int)ServiceTypes.Housing, 1, false);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }


        [TestMethod]
        public void POST_RENEWHOUSING_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostOrderDedicatedServers");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest<DTO.CustomerOrder>();
            //apiRequest.Body = MockupFactory.GetFakeDedicatedServerOrder();

            var orderElements = new List<OrderElement>();

            orderElements.Add(new OrderElement
            {
                ElementNumber = 1,
                ParentElementNumber = null,
                Periods = 1,
                ProductCode = "HOUSING",
                ProvisioningParameters = null,
                Quantity = 1
            });
            orderElements.Add(new OrderElement
            {
                ElementNumber = 2,
                ParentElementNumber = 1,
                Periods = 1,
                ProductCode = "TS1",
                ProvisioningParameters = null,
                Quantity = 1
            });
            orderElements.Add(new OrderElement
            {
                ElementNumber = 3,
                ParentElementNumber = 1,
                Periods = 1,
                ProductCode = "HO2",
                ProvisioningParameters = null,
                Quantity = 3
            });
            orderElements.Add(new OrderElement
            {
                ElementNumber = 4,
                ParentElementNumber = 1,
                Periods = 1,
                ProductCode = "BF2bis",
                ProvisioningParameters = null,
                Quantity = 1
            });

            var order = new Order
            {
                CustomerCode = "1020984",
                CompanyCode = "Aruba",
                BrandCode = "Aruba",
                OrderElements = orderElements,
                ContractSignatures = new List<LegalContractSignature>(
                new[]{
                    new LegalContractSignature() {ContractCode = "SD-GENR", IsSigned = true},
                    new LegalContractSignature() {ContractCode = "SD-VESS", IsSigned = true}
                })
            };

            apiRequest.Body = new CustomerOrder
            {
                Order = order
            };

            // Validate parameter
            var apiResponseValidate = ValidateParameter(apiRequest.Body);
            Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

            // Call WebAPi
            var apiResponse = Controller.PostOrderDedicatedServers(apiRequest.Body, false, null, (int)ServiceTypes.Housing);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void POST_RENEWDCS_KO()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostOrderDedicatedServers");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest<DTO.CustomerOrder>();
            //apiRequest.Body = MockupFactory.GetFakeDedicatedServerOrder();

            var orderElements = new List<OrderElement>();

            orderElements.Add(new OrderElement
            {
                ElementNumber = 1,
                ParentElementNumber = null,
                Periods = 12,
                ProductCode = "BASIC1_2",
                ProvisioningParameters = null,
                Quantity = 1
            });
            orderElements.Add(new OrderElement
            {
                ElementNumber = 2,
                ParentElementNumber = 1,
                Periods = 12,
                ProductCode = "TS1",
                ProvisioningParameters = null,
                Quantity = 1
            });
            orderElements.Add(new OrderElement
            {
                ElementNumber = 3,
                ParentElementNumber = 1,
                Periods = 0,
                ProductCode = "BF1Bis",
                ProvisioningParameters = null,
                Quantity = 1
            });
            orderElements.Add(new OrderElement
            {
                ElementNumber = 3,
                ParentElementNumber = 1,
                Periods = 12,
                ProductCode = "OS1",
                ProvisioningParameters = null,
                Quantity = 1
            });
            orderElements.Add(new OrderElement
            {
                ElementNumber = 3,
                ParentElementNumber = 1,
                Periods = 12,
                ProductCode = "DINV1",
                ProvisioningParameters = null,
                Quantity = 1
            });

            var order = new Order
            {
                CustomerCode = "4342354",
                CompanyCode = "Aruba",
                BrandCode = "Aruba",
                OrderElements = orderElements,
                ContractSignatures = null
            };

            apiRequest.Body = new CustomerOrder
            {
                Order = order
            };

            // Validate parameter
            var apiResponseValidate = ValidateParameter(apiRequest.Body);
            Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

            // Call WebAPi
            var apiResponse = Controller.PostOrderDedicatedServers(apiRequest.Body, false, 25877);
            Assert.IsFalse(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void TestGetOrdersByServerID_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "GetOrders");

            DefaultUserAuthData.Login = "24884@aruba.it";

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Validate parameter
            //var apiResponseValidate = ValidateParameter(apiRequest.Body);
            //Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

            // Call WebAPi

            var apiResponse = Controller.GetOrders(26833, null, null, (int)ServiceTypes.DedicatedServer, null);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void TestGetOrdersByCustomerCode_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "GetOrders");

            DefaultUserAuthData.Login = "5219229@aruba.it";

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthDataWebSolOperator);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Validate parameter
            //var apiResponseValidate = ValidateParameter(apiRequest.Body);
            //Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

            // Call WebAPi
            var apiResponse = Controller.GetOrders(null, -126, 138945, null, null, currentPage: 1, pageSize:5);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void TestGetServerGroupOrdersByGroupID_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "GetOrders");

            DefaultUserAuthData.Login = "5219229@aruba.it";

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthDataWebSolOperator);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.GetOrders(null, null, 670711, null, null);//(null, 880, null, null);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void TestCancelOrder_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Put, "PutOrder");


            DefaultUserAuthData.Login = "10770406@aruba.it";
            DefaultUserAuthData.Password = "123456Aruba!";

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var apiResponse = Controller.PutOrder(new ModifiedOrderStatus() { OrderCode = "89599780", OrderStatusID = DTO.Enums.OrderStatus.Cancelled });
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
    }
}