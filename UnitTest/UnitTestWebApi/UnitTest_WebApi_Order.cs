using System.Net.Http;
using Aruba.Workflow.WebApi.Controllers.Order;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using UnitTest.Common;
using System.Collections.Generic;
using Aruba.Interfaces.ReadModel;
using Aruba.Interfaces.Helpers;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_Order : UnitTest_WebApi_Base<OrderController>
    {
       

        [TestMethod]
        public void GET_ORDERS_ALL_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetOrders");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            //var apiRequest = GetDefaultApiRequest();

            // Call WebAPi
            var apiResponse = Controller.GetOrders();

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void GET_ARUBAORDERS_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetOrdersAruba");

            DefaultUserAuthData.Login = "10768715@aruba.it";
            DefaultUserAuthData.Password = "123456Aruba!";
            DefaultUserAuthData.Provider = "Aruba";

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            //var apiRequest = GetDefaultApiRequest();

            // Call WebAPi
            var apiResponse = Controller.GetOrdersAruba(null, "7", null , null,  null, null);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }


        [TestMethod]
        public void GET_ARUBAORDER_SMS()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetOrdersAruba");

            DefaultUserAuthData.Login = "10771208@aruba.it";
            DefaultUserAuthData.Password = "Aruba123456_";
            DefaultUserAuthData.Provider = "Aruba";

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            //var apiRequest = GetDefaultApiRequest();

            // Call WebAPi
            var apiResponse = Controller.GetOrdersAruba(null, "9", DefaultUserAuthData.Login, null, null, null);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void GET_TOTAL_OF_ORDER_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetTotalOfOrder");
                       
            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            //var apiRequest = GetDefaultApiRequest();

            // Call WebAPi
            var apiResponse = Controller.GetTotalOfOrder("53781465");           

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void GET_ORDERS_FIRST_PAGE_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetOrders");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            //var apiRequest = GetDefaultApiRequest();

            // Call WebAPi
            //var apiResponse = Controller.GetOrders(null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 1, 10,true);

            var apiResponse = Controller.GetOrders(null,null,null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 1, 10,null,false);
            Assert.IsTrue(apiResponse.Body.OrderInfoList == null || apiResponse.Body.OrderInfoList.Count <= 10, "Web api error: Elements number is grather then 10");
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void GET_ORDER_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetOrders");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthDataWebSol);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            //var apiRequest = GetDefaultApiRequest();

            // Call WebAPi
            var apiResponse = Controller.GetOrders();

            Assert.IsTrue(apiResponse.Success, "Web api error GetOrders(): {0}", apiResponse.ResultMessage);

            if (apiResponse.Success && apiResponse.Body.OrderInfoList.Count > 0)
            {
                ConfigureController(HttpMethod.Get, "GetOrder");

                // Authenticate login & get token
                respAuth = Authenticate(DefaultUserAuthDataWebSol);
                Assert.IsTrue(respAuth.Success, "Web api authentication error GetOrder(): {0}", respAuth.ResultMessage);

                // Prepare ApiRequest
                //var apiRequest = GetDefaultApiRequest();

                // Call WebAPi
                var apiResponseOrder = Controller.GetOrder(apiResponse.Body.OrderInfoList[0].OrderCode);

                Assert.IsTrue(apiResponseOrder.Success, "Web api error: {0}", apiResponseOrder.ResultMessage);
            }
        }

        [TestMethod]
        public void POSTORDER_PassValidationAndInsert()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostOrder");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthDataWebSol);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            //Prepare data
            var orderData = MockupFactory.GetFakeWebSolOrderPassValidation();

            // Call WebAPi
            /*
            var apiResponse = Controller.PostOrder(orderData,true);

            Assert.IsTrue(apiResponse.Success, "Web api error PostOrder(): {0}", apiResponse.ResultMessage);            
             */ 
        }

        [TestMethod]
        public void POSTORDER_FailAddOnDependencyValidation()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostOrder");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);            

            //Prepare data
            var orderData = MockupFactory.GetFakeWebSolOrderFailAddOnDependencyValidation();

            /*
            // Call WebAPi
            var apiResponse = Controller.PostOrder(orderData);

            Assert.IsFalse(apiResponse.Success, "Web api error PostOrder(): {0}", apiResponse.ResultMessage);
            Assert.AreEqual(apiResponse.ResultCode, "VLD_ADDON_PRODUCT_REQUIRED");
             */ 
        }

        [TestMethod]
        public void POSTORDER_FailNotRootValidation()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostOrder");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            //Prepare data
            var orderData = MockupFactory.GetFakeWebSolOrderFailNotRootValidation();
            /*
            // Call WebAPi
            var apiResponse = Controller.PostOrder(orderData);

            Assert.IsFalse(apiResponse.Success, "Web api error PostOrder(): {0}", apiResponse.ResultMessage);
            //Assert.AreEqual(apiResponse.ResultCode, "VLD_ROOT_PRODUCT_REQUIRED"); There isn't a not root product in DB now
             */ 
        }

        [TestMethod]
        public void POSTORDER_FailQuantityValidation()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostOrder");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            //Prepare data
            var orderData = MockupFactory.GetFakeWebSolOrderFailQuantityValidation();

            /*
            // Call WebAPi
            var apiResponse = Controller.PostOrder(orderData);

            Assert.IsFalse(apiResponse.Success, "Web api error PostOrder(): {0}", apiResponse.ResultMessage);
            Assert.AreEqual(apiResponse.ResultCode.Substring(0, 17), "VLD_QUANTITY_RULE");
             */ 
        }

        [TestMethod]
        public void POSTORDER_GetOrderElementDescription()
        {
            var descriptiveParameters = new List<ReadModel.ProvisioningParameterInternal>();
            descriptiveParameters.Add(new ReadModel.ProvisioningParameterInternal
            {
                ProvisioningTypeID = 1,
                ParameterName = "DescriptiveParameterName1",
                IsDescriptive = true
            });
            descriptiveParameters.Add(new ReadModel.ProvisioningParameterInternal
            {
                ProvisioningTypeID = 1,
                ParameterName = "DescriptiveParameterName2",
                IsDescriptive = true
            });

            var allOrderElements = new List<DTO.OrderElementInternal>();
            allOrderElements.Add(new DTO.OrderElementInternal
            {
                ElementNumber = 1,
                ProvisioningParameters = new List<DTO.OrderElementProvisioningParameter>
                {
                    new DTO.OrderElementProvisioningParameter
                    {
                        ProvisioningTypeID = 1,
                        ParameterName  = "DescriptiveParameterName1",
                        ParameterValue = "Element1DescriptiveParameterValue1"
                    },
                    new DTO.OrderElementProvisioningParameter
                    {
                        ProvisioningTypeID = 1,
                        ParameterName  = "DescriptiveParameterName2",
                        ParameterValue = "Element1DescriptiveParameterValue2"
                    }
                }
            });
            allOrderElements.Add(new DTO.OrderElementInternal
            {
                ElementNumber = 2,
                ProvisioningParameters = new List<DTO.OrderElementProvisioningParameter>
                {
                    new DTO.OrderElementProvisioningParameter
                    {
                        ProvisioningTypeID = 1,
                        ParameterName  = "NonDescriptiveParameterName1",
                        ParameterValue = "Element2NonDescriptiveParameterValue1"
                    },
                    new DTO.OrderElementProvisioningParameter
                    {
                        ProvisioningTypeID = 1,
                        ParameterName  = "NonDescriptiveParameterName2",
                        ParameterValue = "Element2NonDescriptiveParameterValue2"
                    }
                }
            });
            allOrderElements.Add(new DTO.OrderElementInternal
            {
                ElementNumber = 3,
                ParentElementNumber = 2,
                ProvisioningParameters = new List<DTO.OrderElementProvisioningParameter>
                {
                    new DTO.OrderElementProvisioningParameter
                    {
                        ProvisioningTypeID = 1,
                        ParameterName  = "DescriptiveParameterName1",
                        ParameterValue = "Element3DescriptiveParameterValue1"
                    },
                    new DTO.OrderElementProvisioningParameter
                    {
                        ProvisioningTypeID = 1,
                        ParameterName  = "DescriptiveParameterName2",
                        ParameterValue = "Element3DescriptiveParameterValue2"
                    }
                }
            });
            allOrderElements.Add(new DTO.OrderElementInternal
            {
                ElementNumber = 4,
                ParentElementNumber = 2,
                ProvisioningParameters = new List<DTO.OrderElementProvisioningParameter>
                {
                    new DTO.OrderElementProvisioningParameter
                    {
                        ProvisioningTypeID = 1,
                        ParameterName  = "NonDescriptiveParameterName1",
                        ParameterValue = "Element4NonDescriptiveParameterValue1"
                    },
                    new DTO.OrderElementProvisioningParameter
                    {
                        ProvisioningTypeID = 1,
                        ParameterName  = "NonDescriptiveParameterName2",
                        ParameterValue = "Element4NonDescriptiveParameterValue2"
                    }
                }
            });
            allOrderElements.Add(new DTO.OrderElementInternal
            {
                ElementNumber = 5,
                ParentElementNumber = 4,
                ProvisioningParameters = new List<DTO.OrderElementProvisioningParameter>
                {
                    new DTO.OrderElementProvisioningParameter
                    {
                        ProvisioningTypeID = 1,
                        ParameterName  = "DescriptiveParameterName1",
                        ParameterValue = "Element5DescriptiveParameterValue1"
                    },
                    new DTO.OrderElementProvisioningParameter
                    {
                        ProvisioningTypeID = 1,
                        ParameterName  = "DescriptiveParameterName2",
                        ParameterValue = "Element5DescriptiveParameterValue2"
                    }
                }
            });
            allOrderElements.Add(new DTO.OrderElementInternal
            {
                ElementNumber = 6,
                ParentElementNumber = 4,
                ProvisioningParameters = new List<DTO.OrderElementProvisioningParameter>
                {
                    new DTO.OrderElementProvisioningParameter
                    {
                        ProvisioningTypeID = 1,
                        ParameterName  = "NonDescriptiveParameterName1",
                        ParameterValue = "Element6DescriptiveParameterValue1"
                    },
                    new DTO.OrderElementProvisioningParameter
                    {
                        ProvisioningTypeID = 1,
                        ParameterName  = "NonDescriptiveParameterName2",
                        ParameterValue = "Element6DescriptiveParameterValue2"
                    }
                }
            });

            var description = COMM_Helper.GetOrderElementDescription(descriptiveParameters, allOrderElements, null, " - ");

            Assert.AreEqual(description, "Element1DescriptiveParameterValue1 - Element3DescriptiveParameterValue1 - Element5DescriptiveParameterValue1");
        }

        [TestMethod]
        public void POSTORDER_MapOrderToDedicatedServerOrder()
        {
            var readModelInterface = new COMM_ReadModelInterface(null);

            var dedicatedServerOrder = readModelInterface.MapOrderToDedicatedServerOrder(MockupFactory.GetFakeDedicatedServerOrderInternal().Order);

            Assert.IsNotNull(dedicatedServerOrder);
        }



    }
}