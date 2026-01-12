using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Aruba.Workflow.WebApi.Controllers.Sales;
using Aruba.Workflow.WebApi.Entities;

using Aruba.Business.ReadModel;
using DTO = Aruba.Business.DTO;

using UnitTest.Common.EF.ArubaCommSys;


namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_Sales_PriceList : UnitTest_WebApi_Base<SalesController>
    {      
        [TestMethod]
        public void GET_PRICELISTS_OK()
        {
            // prepare db

            var COMM_Brands_1 = Create_COMM_Brands();
            var CUST_Customers_1 = Create_CUST_Customers(COMM_Brands_1);
            var COMM_PriceLists_1 = Create_COMM_PriceLists(COMM_Brands_1);

            this.ArubaCommSys_DbContext.COMM_Brands.Add(COMM_Brands_1);
            this.ArubaCommSys_DbContext.CUST_Customers.Add(CUST_Customers_1);
            this.ArubaCommSys_DbContext.COMM_PriceLists.Add(COMM_PriceLists_1);
           
            this.ArubaCommSys_DbContext.SaveChanges();

            var COMM_Brands_2 = Create_COMM_Brands();
            var CUST_Customers_2 = Create_CUST_Customers(COMM_Brands_2);
            var COMM_PriceLists_2 = Create_COMM_PriceLists(COMM_Brands_2);
            
            this.ArubaCommSys_DbContext.CUST_Customers.Add(CUST_Customers_2);
            this.ArubaCommSys_DbContext.COMM_Brands.Add(COMM_Brands_2);          
            this.ArubaCommSys_DbContext.COMM_PriceLists.Add(COMM_PriceLists_2);

            this.ArubaCommSys_DbContext.SaveChanges();

            // Configure controller
            ConfigureController(HttpMethod.Get, "GetPriceLists");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultLoginWebSol, DefaultPasswordWebSol, DefaultCompanyIDWebSol, DefaultContextUserNameWebSol, DefaultRequiredRoleWebSol);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();

            // Call WebAPi - 1 - ALL FILTERs
            var apiResponse = Controller.GetPriceLists(COMM_PriceLists_1.BrandID, COMM_PriceLists_1.Name, COMM_PriceLists_1.CurrencyID, CUST_Customers_1.CustomerId, CUST_Customers_1.UserName);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

            Assert_GetPriceLists(COMM_PriceLists_1, apiResponse);

            // Call WebAPi - 2 - ALL FILTERs
            apiResponse = Controller.GetPriceLists(COMM_PriceLists_2.BrandID, COMM_PriceLists_2.Name, COMM_PriceLists_2.CurrencyID, CUST_Customers_2.CustomerId, CUST_Customers_2.UserName);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

            Assert_GetPriceLists(COMM_PriceLists_2, apiResponse);

            // Call WebAPi -  1 - NO CUSTOMER NAME FILTER
            apiResponse = Controller.GetPriceLists(COMM_PriceLists_1.BrandID, COMM_PriceLists_1.Name, COMM_PriceLists_1.CurrencyID, CUST_Customers_1.CustomerId, null);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

            Assert_GetPriceLists(COMM_PriceLists_1, apiResponse);

            // Call WebAPi -  2 - NO CUSTOMER NAME FILTER
            apiResponse = Controller.GetPriceLists(COMM_PriceLists_2.BrandID, COMM_PriceLists_2.Name, COMM_PriceLists_2.CurrencyID, CUST_Customers_2.CustomerId, null);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

            Assert_GetPriceLists(COMM_PriceLists_2, apiResponse);

            // Call WebAPi -  1 - NO CUSTOMER ID FILTER
            apiResponse = Controller.GetPriceLists(COMM_PriceLists_1.BrandID, COMM_PriceLists_1.Name, COMM_PriceLists_1.CurrencyID, null, CUST_Customers_1.UserName);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

            Assert_GetPriceLists(COMM_PriceLists_1, apiResponse);
            
            // Call WebAPi -  2 - NO CUSTOMER ID FILTER
            apiResponse = Controller.GetPriceLists(COMM_PriceLists_2.BrandID, COMM_PriceLists_2.Name, COMM_PriceLists_2.CurrencyID, null, CUST_Customers_2.UserName);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

            Assert_GetPriceLists(COMM_PriceLists_2, apiResponse);

            // Call WebAPi -  1 - NO CURRENCY FILTER
            apiResponse = Controller.GetPriceLists(COMM_PriceLists_1.BrandID, COMM_PriceLists_1.Name, null, CUST_Customers_1.CustomerId, CUST_Customers_1.UserName);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

            Assert_GetPriceLists(COMM_PriceLists_1, apiResponse);

            // Call WebAPi -  2 - NO CURRENCY FILTER
            apiResponse = Controller.GetPriceLists(COMM_PriceLists_2.BrandID, COMM_PriceLists_2.Name, null, CUST_Customers_2.CustomerId, CUST_Customers_2.UserName);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

            Assert_GetPriceLists(COMM_PriceLists_2, apiResponse);

            // Call WebAPi -  1 - NO NAME FILTER
            apiResponse = Controller.GetPriceLists(COMM_PriceLists_1.BrandID, null, COMM_PriceLists_1.CurrencyID, CUST_Customers_1.CustomerId, CUST_Customers_1.UserName);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

            Assert_GetPriceLists(COMM_PriceLists_1, apiResponse);

            // Call WebAPi -  2 - NO NAME FILTER
            apiResponse = Controller.GetPriceLists(COMM_PriceLists_2.BrandID, null, COMM_PriceLists_2.CurrencyID, CUST_Customers_2.CustomerId, CUST_Customers_2.UserName);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

            Assert_GetPriceLists(COMM_PriceLists_2, apiResponse);

            // Call WebAPi -  1 - NO BRAND FILTER
            apiResponse = Controller.GetPriceLists(null, COMM_PriceLists_1.Name, COMM_PriceLists_1.CurrencyID, CUST_Customers_1.CustomerId, CUST_Customers_1.UserName);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

            Assert_GetPriceLists(COMM_PriceLists_1, apiResponse);
           
            // Call WebAPi -  2 - NO BRAND FILTER
            apiResponse = Controller.GetPriceLists(null, COMM_PriceLists_2.Name, COMM_PriceLists_2.CurrencyID, CUST_Customers_2.CustomerId, CUST_Customers_2.UserName);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

            Assert_GetPriceLists(COMM_PriceLists_2, apiResponse);

            // Call WebAPi - NO FILTERs
            apiResponse = Controller.GetPriceLists(null, null, null, null, null);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

            Assert_GetPriceLists(new COMM_PriceLists[]{COMM_PriceLists_1, COMM_PriceLists_2}, apiResponse);
        }

        [TestMethod]
        public void GET_PRICELIST_OK()
        {
            // prepare db

            var COMM_Brands_1 = Create_COMM_Brands();
            var CUST_Customers_1 = Create_CUST_Customers(COMM_Brands_1);
            var COMM_PriceLists_1 = Create_COMM_PriceLists(COMM_Brands_1);
            var COMM_Products_1 = Create_COMM_Products();
            var COMM_Products_2 = Create_COMM_Products();
            var COMM_PriceListElements_1 = Create_COMM_PriceListElements(COMM_PriceLists_1.PriceListID, 1, 2, 3.45M, COMM_Products_1);
            var COMM_PriceListElements_2 = Create_COMM_PriceListElements(COMM_PriceLists_1.PriceListID, 11, 22, 33.45M, COMM_Products_2);
            var COMM_PriceListElements_3 = Create_COMM_PriceListElements(COMM_PriceLists_1.PriceListID, 111, 222, 333.45M, COMM_Products_2);

            this.ArubaCommSys_DbContext.COMM_Brands.Add(COMM_Brands_1);
            this.ArubaCommSys_DbContext.CUST_Customers.Add(CUST_Customers_1);
            this.ArubaCommSys_DbContext.COMM_PriceLists.Add(COMM_PriceLists_1);
            this.ArubaCommSys_DbContext.COMM_Products.Add(COMM_Products_1);
            this.ArubaCommSys_DbContext.COMM_Products.Add(COMM_Products_2);
            this.ArubaCommSys_DbContext.COMM_PriceListElements.Add(COMM_PriceListElements_1);
            this.ArubaCommSys_DbContext.COMM_PriceListElements.Add(COMM_PriceListElements_2);
            this.ArubaCommSys_DbContext.COMM_PriceListElements.Add(COMM_PriceListElements_3);

            try
            {
                this.ArubaCommSys_DbContext.SaveChanges();
            }
            catch (Exception exc1)
            {
                var exc2 = exc1;
                throw;
            }

            // Configure controller
            ConfigureController(HttpMethod.Get, "GetPriceLists");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultLoginWebSol, DefaultPasswordWebSol, DefaultCompanyIDWebSol, DefaultContextUserNameWebSol, DefaultRequiredRoleWebSol);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();

            // Call WebAPi
            var apiResponse = Controller.GetPriceList(COMM_PriceLists_1.PriceListID);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

            Assert.IsNotNull(apiResponse.Body);

            Assert_PriceListInfo(COMM_PriceLists_1, apiResponse.Body);

            Assert.AreEqual(2, apiResponse.Body.PriceListElements.Count);

            foreach (var priceListElements in apiResponse.Body.PriceListElements)
            {
                if (priceListElements.ProductCode == COMM_PriceListElements_1.COMM_Products.ProductID)
                {
                    Assert.AreEqual(1, priceListElements.ProductPricings.Count);
                }
                else if (priceListElements.ProductCode == COMM_PriceListElements_2.COMM_Products.ProductID)
                {
                    Assert.AreEqual(2, priceListElements.ProductPricings.Count);
                }
                else
                {
                    Assert.Fail();
                }

                foreach (var productPricings in priceListElements.ProductPricings)
                {
                    var COMM_PriceListElements_Expected = default(COMM_PriceListElements);

                    if (productPricings.PriceListElementID == COMM_PriceListElements_1.PriceListElementID)
                    {
                        COMM_PriceListElements_Expected = COMM_PriceListElements_1;
                    }
                    else if (productPricings.PriceListElementID == COMM_PriceListElements_2.PriceListElementID)
                    {
                        COMM_PriceListElements_Expected = COMM_PriceListElements_2;
                    }
                    else if (productPricings.PriceListElementID == COMM_PriceListElements_3.PriceListElementID)
                    {
                        COMM_PriceListElements_Expected = COMM_PriceListElements_3;
                    }
                    else
                    {
                        Assert.Fail();
                    }

                    Assert.AreEqual(COMM_PriceListElements_Expected.PriceListElementID, productPricings.PriceListElementID);
                    Assert.AreEqual(COMM_PriceListElements_Expected.Quantity, productPricings.Quantity);
                    Assert.AreEqual(COMM_PriceListElements_Expected.DurationPeriods, productPricings.DurationPeriods);
                    Assert.AreEqual(COMM_PriceListElements_Expected.PeriodTypeID, productPricings.PeriodTypeID);
                    Assert.AreEqual(COMM_PriceListElements_Expected.PricingTypeID, productPricings.PricingTypeID);
                    Assert.AreEqual(COMM_PriceListElements_Expected.Price, productPricings.Price);
                    Assert.AreEqual(COMM_PriceListElements_Expected.StatusID, productPricings.StatusID);
                }
            }
        }

<<<<<<< .mine
        private static void Assert_GetPriceLists(COMM_PriceLists COMM_PriceLists_Expected, ApiResponse<List<Aruba.Business.ReadModel.PriceListInfo>> apiResponse)
=======
        [TestMethod]
        public void POST_PRICELISTELEMENT_OK()
>>>>>>> .r158288
        {
<<<<<<< .mine
           Assert_GetPriceLists(new COMM_PriceLists[] { COMM_PriceLists_Expected }, apiResponse);
        }
=======
            var COMM_Brands_1 = Create_COMM_Brands();
            var COMM_PriceLists_1 = Create_COMM_PriceLists(COMM_Brands_1);
            var COMM_Products_1 = Create_COMM_Products();

            this.ArubaCommSys_DbContext.COMM_Brands.Add(COMM_Brands_1);
            this.ArubaCommSys_DbContext.COMM_PriceLists.Add(COMM_PriceLists_1);
            this.ArubaCommSys_DbContext.COMM_Products.Add(COMM_Products_1);

            try
            {
                this.ArubaCommSys_DbContext.SaveChanges();
            }
            catch (Exception exc1)
            {
                var exc2 = exc1;
                throw;
            }

            // Configure controller
            ConfigureController(HttpMethod.Get, "PostPriceListElement");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultLoginWebSol, DefaultPasswordWebSol, DefaultCompanyIDWebSol, DefaultContextUserNameWebSol, DefaultRequiredRoleWebSol);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var productPricings = new List<DTO.ProductPricing>();
            productPricings.Add(new DTO.ProductPricing { DurationPeriods = 1, Price = 6.66M, Quantity = 666, DurationTypeID = 1, PeriodTypeID = 1, PricingTypeID = 1, StatusID = 1 });
            var apiResponse = Controller.PostPriceListElement(new DTO.PriceListElement { ProductID = COMM_Products_1.ProductID, PriceListID = COMM_PriceLists_1.PriceListID, Details = productPricings });
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

            Assert.IsNotNull(apiResponse.Body);
        }

        [TestMethod]
        public void PUT_PRICELISTELEMENT_OK()
        {
            var COMM_Brands_1 = Create_COMM_Brands();
            var COMM_PriceLists_1 = Create_COMM_PriceLists(COMM_Brands_1);
            var COMM_Products_1 = Create_COMM_Products();

            this.ArubaCommSys_DbContext.COMM_Brands.Add(COMM_Brands_1);
            this.ArubaCommSys_DbContext.COMM_PriceLists.Add(COMM_PriceLists_1);
            this.ArubaCommSys_DbContext.COMM_Products.Add(COMM_Products_1);

            try
            {
                this.ArubaCommSys_DbContext.SaveChanges();
            }
            catch (Exception exc1)
            {
                var exc2 = exc1;
                throw;
            }

            // Configure controller
            ConfigureController(HttpMethod.Get, "PutPriceListElement");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultLoginWebSol, DefaultPasswordWebSol, DefaultCompanyIDWebSol, DefaultContextUserNameWebSol, DefaultRequiredRoleWebSol);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var productPricings = new List<DTO.ProductPricing>();
            productPricings.Add(new DTO.ProductPricing { DurationPeriods = 1, Price = 6.66M, Quantity = 666, DurationTypeID = 1, PeriodTypeID = 1, PricingTypeID = 1, StatusID = 1 });
            var apiResponse = Controller.PutPriceListElement(new DTO.PriceListElement { ProductID = COMM_Products_1.ProductID, PriceListID = COMM_PriceLists_1.PriceListID, Details = productPricings }, 34);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

            Assert.IsNotNull(apiResponse.Body);
        }

        [TestMethod]
        public void POST_PRICELIST_OK()
        {
            var COMM_Brands_1 = Create_COMM_Brands();

            ArubaCommSys_DbContext.COMM_Brands.Add(COMM_Brands_1);

            try
            {
                ArubaCommSys_DbContext.SaveChanges();
            }
            catch (Exception exc1)
            {
                var exc2 = exc1;
                throw;
            }

            // Configure controller
            ConfigureController(HttpMethod.Get, "PostPriceList");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultLoginWebSol, DefaultPasswordWebSol, DefaultCompanyIDWebSol, DefaultContextUserNameWebSol, DefaultRequiredRoleWebSol);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var priceList = new DTO.PriceList
            {
                BrandID = COMM_Brands_1.BrandId,
                CompanyID = COMM_Brands_1.CompanyId,
                CurrencyID = ArubaCommSys_DbContext.COMM_Currencies.First().CurrencyID,
                Name = "Test1234"
            };

            var apiResponse = Controller.PostPriceList(priceList);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

            Assert.IsNotNull(apiResponse.Body);
        }

        [TestMethod]
        public void PUT_PRICELIST_OK()
        {
            var comm_PriceList = ArubaCommSys_DbContext.COMM_PriceLists.FirstOrDefault();
            
            // Configure controller
            ConfigureController(HttpMethod.Get, "PutPriceList");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultLoginWebSol, DefaultPasswordWebSol, DefaultCompanyIDWebSol, DefaultContextUserNameWebSol, DefaultRequiredRoleWebSol);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var priceList = new DTO.PriceListInternal()
            {
                BrandID = comm_PriceList.BrandID,
                CompanyID = comm_PriceList.CompanyID,
                CurrencyID = comm_PriceList.CurrencyID,
                Name = "Test" + DateTime.Now,
                PriceListID = comm_PriceList.PriceListID
            };

            var apiResponse = Controller.PostPriceList(priceList);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

            Assert.IsNotNull(apiResponse.Body);
        }

		private static void Assert_GetPriceLists(int count_Expected, COMM_PriceLists COMM_PriceLists_Expected, ApiResponse<List<Aruba.Business.ReadModel.PriceListInfo>> apiResponse)
        {
            Assert.AreEqual(count_Expected, apiResponse.Body.Count);
>>>>>>> .r158288

        private static void Assert_GetPriceLists(COMM_PriceLists[] COMM_PriceLists_Expected_List, ApiResponse<List<Aruba.Business.ReadModel.PriceListInfo>> apiResponse)
        {
            Assert.AreEqual(COMM_PriceLists_Expected_List.Length, apiResponse.Body.Count);

            foreach (var COMM_PriceLists_Expected in COMM_PriceLists_Expected_List)
            {
                var priceListInfo_List_Response = apiResponse.Body.Where(pli => pli.PriceListCode == COMM_PriceLists_Expected.PriceListID).ToList();

                Assert.AreEqual(1, priceListInfo_List_Response.Count);

                Assert_PriceListInfo(COMM_PriceLists_Expected, priceListInfo_List_Response.First());
            }
            
        }

        private static void Assert_PriceListInfo(COMM_PriceLists COMM_PriceLists_Expected, PriceListInfo priceListInfo)
        {
            Assert.AreEqual(COMM_PriceLists_Expected.PriceListID, priceListInfo.PriceListCode);
            Assert.AreEqual(COMM_PriceLists_Expected.BrandID, priceListInfo.BrandID);
            Assert.AreEqual(COMM_PriceLists_Expected.CompanyID, priceListInfo.CompanyID);
            Assert.AreEqual(COMM_PriceLists_Expected.CurrencyID, priceListInfo.CurrencyID);
            Assert.AreEqual(COMM_PriceLists_Expected.Name, priceListInfo.Name);
        }
    }
}
