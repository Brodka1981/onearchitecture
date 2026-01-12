using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using Aruba.Workflow.WebApi.Controllers.Sales;

using UnitTest.Common.EF.ArubaCommSys;
using Aruba.Workflow.WebApi.Entities;
using Aruba.Business.ReadModel;
using DTO = Aruba.Business.DTO;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_Sales_PriceList : UnitTest_WebApi_Base<SalesController>
    {
        [TestMethod]
        public void GET_CUSTOMER_PRICELIST_MERGED_OK()
        {
            /*
            // prepare db
            
            var COMM_Brands_1 = Create_COMM_Brands(1);
            var COMM_PriceLists_1 = Create_COMM_PriceLists(COMM_Brands_1, "EUR");
            var COMM_PriceLists_2 = Create_COMM_PriceLists(COMM_Brands_1, "EUR");
            var COMM_PriceLists_Merge = Create_COMM_PriceLists(COMM_Brands_1, "EUR");
            var CUST_Customers_1 = Get_Or_Create_CUST_Customers(COMM_Brands_1, COMM_PriceLists_1, DefaultContextUserNameWebSol);
            var CUST_CustomerIdentities_1 = Create_CUST_CustomerIdentities(CUST_Customers_1);
            //var CUST_Customers_2 = Get_Or_Create_CUST_Customers(COMM_Brands_1, COMM_PriceLists_1);
            //var CUST_CustomerIdentities_2 = Create_CUST_CustomerIdentities(CUST_Customers_2);

            var COMM_Products_1 = this.Get_Or_Create_COMM_Product("WS-HOST-BASIC-WIN", "HOSTING");
            //var COMM_Products_2 = this.Get_Or_Create_COMM_Product("WS-HOST-PRO-WIN", "HOSTING");
            //var COMM_Products_3 = this.Get_Or_Create_COMM_Product("WS-HOST-BASIC-LINUX", "HOSTING");
            //var COMM_Products_4 = this.Get_Or_Create_COMM_Product("WS-HOST-PRO-LINUX", "HOSTING");

            var COMM_PriceListElements_11 = Create_COMM_PriceListElements(COMM_PriceLists_1.PriceListID, 1, 3.45M, COMM_Products_1,
                Aruba.Business.ReadModel.Enums.PeriodType.CalendarMonth, Aruba.Business.ReadModel.Enums.PricingType.Activation, 1);
            var COMM_PriceListElements_12 = Create_COMM_PriceListElements(COMM_PriceLists_1.PriceListID, 11, 33.45M, COMM_Products_1,
                Aruba.Business.ReadModel.Enums.PeriodType.CalendarMonth, Aruba.Business.ReadModel.Enums.PricingType.Renew, 1);
            //var COMM_PriceListElements_13 = Create_COMM_PriceListElements(COMM_PriceLists_1.PriceListID, 111, 333.45M, COMM_Products_2,
            //    Aruba.Business.ReadModel.Enums.PeriodType.CalendarMonth, Aruba.Business.ReadModel.Enums.PricingType.Activation, 1);

            var COMM_PriceListElements_21 = Create_COMM_PriceListElements(COMM_PriceLists_2.PriceListID, 1, 10M, COMM_Products_1,
               Aruba.Business.ReadModel.Enums.PeriodType.CalendarMonth, Aruba.Business.ReadModel.Enums.PricingType.Renew, 1);
            var COMM_PriceListElements_22 = Create_COMM_PriceListElements(COMM_PriceLists_2.PriceListID, 11, 30M, COMM_Products_1,
                Aruba.Business.ReadModel.Enums.PeriodType.CalendarMonth, Aruba.Business.ReadModel.Enums.PricingType.Upselling, 1);
            //var COMM_PriceListElements_22 = Create_COMM_PriceListElements(COMM_PriceLists_2.PriceListID, 11, 30M, COMM_Products_1,
            //  Aruba.Business.ReadModel.Enums.PeriodType.CalendarMonth, Aruba.Business.ReadModel.Enums.PricingType.Upselling, 1);
            //var COMM_PriceListElements_23 = Create_COMM_PriceListElements(COMM_PriceLists_2.PriceListID, 111, 99M, COMM_Products_4,
            //    Aruba.Business.ReadModel.Enums.PeriodType.CalendarMonth, Aruba.Business.ReadModel.Enums.PricingType.Activation, 1);

            //price list expected (merged)
            var COMM_PriceListElements_M1 = CopyPriceListElementsFrom(COMM_PriceListElements_11);
            var COMM_PriceListElements_M2 = CopyPriceListElementsFrom(COMM_PriceListElements_21);
            var COMM_PriceListElements_M3 = CopyPriceListElementsFrom(COMM_PriceListElements_22);
            COMM_PriceLists_Merge.COMM_PriceListElements.Add(COMM_PriceListElements_M1);
            COMM_PriceLists_Merge.COMM_PriceListElements.Add(COMM_PriceListElements_M2);
            COMM_PriceLists_Merge.COMM_PriceListElements.Add(COMM_PriceListElements_M3);

            COMM_Brands_1.PriceListID = COMM_PriceLists_1.PriceListID;
            CUST_Customers_1.PriceListID = COMM_PriceLists_2.PriceListID;

            this.ArubaCommSys_DbContext.SaveChanges(); //save changes
            */

            /*
             The DB now contains
             * 1 Brand
             * 2 Pricelists (PL1, PL2)
             * 4 Products (PR1,PR2,PR3,PR4)
             * Products are associated to pricelists as following: PL1 (PR1,PR2,PR3) | PL2  (PR2,PR3,PR4)
             * PL1 is associated with the brand, PL2 with the customer1
             */

            /*
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetPriceLists");

            this.Set_UserRoles_For_Customer(new int[] { 3,2 }, DefaultContextUserNameWebSol); //3 admin , 2 customer

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultLoginWebSol, DefaultPasswordWebSol, DefaultCompanyIDWebSol, DefaultContextUserNameWebSol, DefaultRequiredRoleWebSol);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();

            // Call WebAPi
            var apiResponse = Controller.GetPriceList(COMM_PriceLists_2.PriceListCode, COMM_PriceLists_2.BrandID);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

            Assert.IsNotNull(apiResponse.Body);

            Assert_PriceListElements(COMM_PriceLists_Merge.COMM_PriceListElements.ToList(), apiResponse.Body.GetPriceListElementsResult.PriceListElements); //check if merge succeeded
        
            */
            Assert.Inconclusive("Test disabilitato per problema con mapping tabelle");
        }


        private COMM_PriceListElements CopyPriceListElementsFrom(COMM_PriceListElements COMM_PriceListElement)
        {
            return new COMM_PriceListElements
            {
                PriceListElementID = COMM_PriceListElement.PriceListElementID,
                Price = COMM_PriceListElement.Price,
                MaxDurationPeriods = COMM_PriceListElement.MaxDurationPeriods,
                DurationPeriods = COMM_PriceListElement.DurationPeriods,
                PeriodTypeID = COMM_PriceListElement.PeriodTypeID,
                PricingTypeID = COMM_PriceListElement.PricingTypeID,
                StatusID = COMM_PriceListElement.StatusID,
                ProductID = COMM_PriceListElement.ProductID,
                PriceListID = COMM_PriceListElement.PriceListID,
                CreatedBy = COMM_PriceListElement.CreatedBy,
                CreatedOnUtc = COMM_PriceListElement.CreatedOnUtc,
                ModifiedBy = COMM_PriceListElement.ModifiedBy,
                ModifyOnUtc = COMM_PriceListElement.ModifyOnUtc
            };
        }

        private void Assert_PriceListElements(List<COMM_PriceListElements> merged, List<PriceListElement> received)
        {
            /*
            var flat = received.SelectMany(x => x.ProductPricings).ToList();
            //1. must have received 4 elements
            Assert.AreEqual(merged.Count, flat.Count);//response must have 4 price list elements

            //2. they must have the same data as the merged list
            for (int i = 0; i < merged.Count; i++)
            {
                Assert.AreEqual(merged[i].MaxDurationPeriods, flat[i].MaxDurationPeriods);
                Assert.AreEqual(merged[i].DurationPeriods, flat[i].DurationPeriods);
                Assert.AreEqual(merged[i].PeriodTypeID, flat[i].PeriodTypeID);
                Assert.AreEqual(merged[i].PricingTypeID, flat[i].PricingTypeID);
                Assert.AreEqual(merged[i].StatusID, flat[i].StatusID);
                Assert.AreEqual(merged[i].Price, flat[i].Price);
            }
            */

            Assert.Inconclusive("Test disabilitato per problema con mapping tabelle");

        }

        [TestMethod]
        public void GET_PRICELISTS_OK()
        {
            // Configure controller
            this.ConfigureController(HttpMethod.Get, "GetPriceLists");


            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthDataWebSolOperator);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();

            // Call WebAPi - 1 - By companycode
            var apiResponse = Controller.GetPriceLists(DefaultCompanyCodeWebSol);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
            Assert.IsTrue(apiResponse.Body.PriceLists.All(x => x.CompanyCode == DefaultCompanyCodeWebSol), "Web api error: filter CompanyCode not applied {0},{1}",DefaultCompanyCodeWebSol, apiResponse.ResultMessage);

            // Call WebAPi - 2 - By company and brand
            apiResponse = Controller.GetPriceLists(DefaultCompanyCodeWebSol,"WebSolutions");
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
            Assert.IsTrue(apiResponse.Body.PriceLists.All(x => x.BrandCode == "WebSolutions"), "Web api error: filter BrandCode not applied {0},{1}", "WebSolutions", apiResponse.ResultMessage);

            // Call WebAPi - 2 - By company, brand and name
            apiResponse = Controller.GetPriceLists(DefaultCompanyCodeWebSol, "WebSolutions", "WebSolutions");
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
            Assert.IsTrue(apiResponse.Body.PriceLists.All(x => x.Name.ToLower() == "websolutions"), "Web api error: filter Name not applied {0},{1}", "WebSolutions", apiResponse.ResultMessage);

         

            // prepare db
            /*
            var customerUsername_Guid = Guid.NewGuid().ToString();
            var priceList_Guid = Guid.NewGuid().ToString();

            var COMM_Brands_1 = Create_COMM_Brands(1);
            var COMM_PriceLists_1 = Create_COMM_PriceLists(COMM_Brands_1, "EUR", "1_" + priceList_Guid);
            var CUST_Customers_1 = Get_Or_Create_CUST_Customers(COMM_Brands_1, COMM_PriceLists_1, "1_" + customerUsername_Guid);

            var COMM_Brands_2 = Create_COMM_Brands(1);
            var COMM_PriceLists_2 = Create_COMM_PriceLists(COMM_Brands_2, "EUR", "2_" + priceList_Guid);
            var CUST_Customers_2 = Get_Or_Create_CUST_Customers(COMM_Brands_2, COMM_PriceLists_2, "2_" + customerUsername_Guid);
            var CUST_Customers_3 = Get_Or_Create_CUST_Customers(COMM_Brands_2, COMM_PriceLists_2, "3_" + customerUsername_Guid);

            var totRec = 2;

            // Configure controller
            this.ConfigureController(HttpMethod.Get, "GetPriceLists");

            this.Set_UserRoles_For_Customer(new int[] { 3 }, DefaultContextUserNameWebSol);

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultLoginWebSol, DefaultPasswordWebSol, DefaultCompanyIDWebSol, DefaultContextUserNameWebSol, 3);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();

            // Call WebAPi - 1 - ALL FILTERs - CUST_Customers_1
            var apiResponse = Controller.GetPriceLists(COMM_PriceLists_1.BrandID, COMM_PriceLists_1.Name, COMM_PriceLists_1.CurrencyID, CUST_Customers_1.CustomerId, CUST_Customers_1.UserName);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

            Assert_GetPriceListInfos(COMM_PriceLists_1, apiResponse);

            // Call WebAPi - 2 - ALL FILTERs - CUST_Customers_2
            apiResponse = Controller.GetPriceLists(COMM_PriceLists_2.BrandID, COMM_PriceLists_2.Name, COMM_PriceLists_2.CurrencyID, CUST_Customers_2.CustomerId, CUST_Customers_2.UserName);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

            Assert_GetPriceListInfos(COMM_PriceLists_2, apiResponse);

            // Call WebAPi - 2 - ALL FILTERs - CUST_Customers_3
            apiResponse = Controller.GetPriceLists(COMM_PriceLists_2.BrandID, COMM_PriceLists_2.Name, COMM_PriceLists_2.CurrencyID, CUST_Customers_3.CustomerId, CUST_Customers_3.UserName);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

            Assert_GetPriceListInfos(COMM_PriceLists_2, apiResponse);

            // Call WebAPi -  1 - NO CUSTOMER NAME FILTER - CUST_Customers_1
            apiResponse = Controller.GetPriceLists(COMM_PriceLists_1.BrandID, COMM_PriceLists_1.Name, COMM_PriceLists_1.CurrencyID, CUST_Customers_1.CustomerId, null);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

            Assert_GetPriceListInfos(COMM_PriceLists_1, apiResponse);

            // Call WebAPi -  2 - NO CUSTOMER NAME FILTER - CUST_Customers_2
            apiResponse = Controller.GetPriceLists(COMM_PriceLists_2.BrandID, COMM_PriceLists_2.Name, COMM_PriceLists_2.CurrencyID, CUST_Customers_2.CustomerId, null);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

            Assert_GetPriceListInfos( COMM_PriceLists_2, apiResponse);

            // Call WebAPi -  2 - NO CUSTOMER NAME FILTER - CUST_Customers_3
            apiResponse = Controller.GetPriceLists(COMM_PriceLists_2.BrandID, COMM_PriceLists_2.Name, COMM_PriceLists_2.CurrencyID, CUST_Customers_3.CustomerId, null);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

            Assert_GetPriceListInfos(COMM_PriceLists_2, apiResponse);

            // Call WebAPi -  1 - NO CUSTOMER ID FILTER - CUST_Customers_1
            apiResponse = Controller.GetPriceLists(COMM_PriceLists_1.BrandID, COMM_PriceLists_1.Name, COMM_PriceLists_1.CurrencyID, null, CUST_Customers_1.UserName);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

            Assert_GetPriceListInfos(COMM_PriceLists_1, apiResponse);

            // Call WebAPi -  2 - NO CUSTOMER ID FILTER - CUST_Customers_2
            apiResponse = Controller.GetPriceLists(COMM_PriceLists_2.BrandID, COMM_PriceLists_2.Name, COMM_PriceLists_2.CurrencyID, null, CUST_Customers_2.UserName);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

            Assert_GetPriceListInfos( COMM_PriceLists_2, apiResponse);
            
            // Call WebAPi -  2 - NO CUSTOMER ID FILTER - CUST_Customers_3
            apiResponse = Controller.GetPriceLists(COMM_PriceLists_2.BrandID, COMM_PriceLists_2.Name, COMM_PriceLists_2.CurrencyID, null, CUST_Customers_3.UserName);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

            Assert_GetPriceListInfos(COMM_PriceLists_2, apiResponse);

            // Call WebAPi -  1 - NO CURRENCY FILTER - CUST_Customers_1
            apiResponse = Controller.GetPriceLists(COMM_PriceLists_1.BrandID, COMM_PriceLists_1.Name, null, CUST_Customers_1.CustomerId, CUST_Customers_1.UserName);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

            Assert_GetPriceListInfos(COMM_PriceLists_1, apiResponse);

            // Call WebAPi -  2 - NO CURRENCY FILTER - CUST_Customers_2
            apiResponse = Controller.GetPriceLists(COMM_PriceLists_2.BrandID, COMM_PriceLists_2.Name, null, CUST_Customers_2.CustomerId, CUST_Customers_2.UserName);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

            Assert_GetPriceListInfos(COMM_PriceLists_2, apiResponse);

            // Call WebAPi -  2 - NO CURRENCY FILTER - CUST_Customers_3
            apiResponse = Controller.GetPriceLists(COMM_PriceLists_2.BrandID, COMM_PriceLists_2.Name, null, CUST_Customers_3.CustomerId, CUST_Customers_3.UserName);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

            Assert_GetPriceListInfos(COMM_PriceLists_2, apiResponse);

            // Call WebAPi -  1 - NO NAME FILTER - CUST_Customers_1
            apiResponse = Controller.GetPriceLists(COMM_PriceLists_1.BrandID, null, COMM_PriceLists_1.CurrencyID, CUST_Customers_1.CustomerId, CUST_Customers_1.UserName);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

            Assert_GetPriceListInfos(COMM_PriceLists_1, apiResponse);

            // Call WebAPi -  2 - NO NAME FILTER - CUST_Customers_2
            apiResponse = Controller.GetPriceLists(COMM_PriceLists_2.BrandID, null, COMM_PriceLists_2.CurrencyID, CUST_Customers_2.CustomerId, CUST_Customers_2.UserName);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

            Assert_GetPriceListInfos(COMM_PriceLists_2, apiResponse);

            // Call WebAPi -  2 - NO NAME FILTER - CUST_Customers_3
            apiResponse = Controller.GetPriceLists(COMM_PriceLists_2.BrandID, null, COMM_PriceLists_2.CurrencyID, CUST_Customers_3.CustomerId, CUST_Customers_3.UserName);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

            Assert_GetPriceListInfos(COMM_PriceLists_2, apiResponse);

            // Call WebAPi -  1 - NO BRAND FILTER - CUST_Customers_1
            apiResponse = Controller.GetPriceLists(null, COMM_PriceLists_1.Name, COMM_PriceLists_1.CurrencyID, CUST_Customers_1.CustomerId, CUST_Customers_1.UserName);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

            Assert_GetPriceListInfos(COMM_PriceLists_1, apiResponse);

            // Call WebAPi -  2 - NO BRAND FILTER - CUST_Customers_2
            apiResponse = Controller.GetPriceLists(null, COMM_PriceLists_2.Name, COMM_PriceLists_2.CurrencyID, CUST_Customers_2.CustomerId, CUST_Customers_2.UserName);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

            Assert_GetPriceListInfos(COMM_PriceLists_2, apiResponse);

            // Call WebAPi -  2 - NO BRAND FILTER - CUST_Customers_3
            apiResponse = Controller.GetPriceLists(null, COMM_PriceLists_2.Name, COMM_PriceLists_2.CurrencyID, CUST_Customers_3.CustomerId, CUST_Customers_3.UserName);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

            Assert_GetPriceListInfos(COMM_PriceLists_2, apiResponse);

            // Call WebAPi - NO FILTERs
            apiResponse = Controller.GetPriceLists(null, null, null, null, null);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

            Assert_GetPriceListInfos(new COMM_PriceLists[] { COMM_PriceLists_1, COMM_PriceLists_2 }, apiResponse);


            // Call WebAPi - CUSTOMERNAME like FILTER
            apiResponse = Controller.GetPriceLists(null, null, null, null, customerUsername_Guid);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

            Assert_GetPriceListInfos(new COMM_PriceLists[] { COMM_PriceLists_1, COMM_PriceLists_2 }, apiResponse);

            // Call WebAPi - PAGE SIZE 2 / CURRENT PAGE 1
            apiResponse = Controller.GetPriceLists(null, null, null, null, null, 1, 2);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

            Assert_GetPriceListInfos(new COMM_PriceLists[] { COMM_PriceLists_1, COMM_PriceLists_2 }, apiResponse, totRec, 1);
         
            // Call WebAPi - PAGE SIZE 1 / CURRENT PAGE 1
            apiResponse = Controller.GetPriceLists(null, null, null, null, null, 1, 1);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

            Assert_GetPriceListInfos(new COMM_PriceLists[] { COMM_PriceLists_1 }, apiResponse, totRec, 1);

            // Call WebAPi - PAGE SIZE 1 / CURRENT PAGE 2
            apiResponse = Controller.GetPriceLists(null, null, null, null, null, 2, 1);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

            Assert_GetPriceListInfos(new COMM_PriceLists[] { COMM_PriceLists_2 }, apiResponse, totRec, 2);

            Assert.AreEqual(2, apiResponse.Body.TotRec);
            Assert.AreEqual(2, apiResponse.Body.CurrentPage);

            // Call WebAPi - PAGE SIZE 1 / CURRENT PAGE 3 - NO RESULTs 
            apiResponse = Controller.GetPriceLists(null, null, null, null, null, 3, 1);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

            Assert_GetPriceListInfos(new COMM_PriceLists[] {  }, apiResponse, totRec, 3);

            // Call WebAPi - NO RESULTs 
            apiResponse = Controller.GetPriceLists(-1, null, null, null, null);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

            Assert_GetPriceListInfos(new COMM_PriceLists[] { }, apiResponse);
            */
            Assert.Inconclusive("Test disabilitato per problema con mapping tabelle");
        }

        [TestMethod]
        public void GET_PRICELIST_ADMIN_OK()
        {
            // Configure controller
            this.ConfigureController(HttpMethod.Get, "GetPriceList");


            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthDataWebSolOperator);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();

            // Call WebAPi - 1 - By companycode
            var apiResponse = Controller.GetPriceLists(DefaultCompanyCodeWebSol);
            Assert.IsNotNull(apiResponse.Body);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
            Assert.IsTrue(apiResponse.Body.PriceLists.All(x => x.CompanyCode == DefaultCompanyCodeWebSol), "Web api error: filter CompanyCode not applied {0},{1}", DefaultCompanyCodeWebSol, apiResponse.ResultMessage);


            // Call WebAPi - 2 - By company and brand
            apiResponse = Controller.GetPriceLists(DefaultCompanyCodeWebSol, "WebSolutions");
            Assert.IsNotNull(apiResponse.Body);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
            Assert.IsTrue(apiResponse.Body.PriceLists.All(x => x.BrandCode == "WebSolutions"), "Web api error: filter BrandCode not applied {0},{1}", "WebSolutions", apiResponse.ResultMessage);

            // Call WebAPi - 2 - By company, brand and name
            apiResponse = Controller.GetPriceLists(DefaultCompanyCodeWebSol, "WebSolutions", "WebSolutions");
            Assert.IsNotNull(apiResponse.Body);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
            Assert.IsTrue(apiResponse.Body.PriceLists.All(x => x.Name.ToLower() == "websolutions"), "Web api error: filter Name not applied {0},{1}", "WebSolutions", apiResponse.ResultMessage);

         

            // prepare db
            /*
            var COMM_Brands_1 = Create_COMM_Brands(1);
            var COMM_PriceLists_1 = Create_COMM_PriceLists(COMM_Brands_1, "EUR");
            var CUST_Customers_1 = Get_Or_Create_CUST_Customers(COMM_Brands_1, COMM_PriceLists_1);
            var CUST_CustomerIdentities_1 = Create_CUST_CustomerIdentities(CUST_Customers_1);
            var CUST_Customers_2 = Get_Or_Create_CUST_Customers(COMM_Brands_1, COMM_PriceLists_1);
            var CUST_CustomerIdentities_2 = Create_CUST_CustomerIdentities(CUST_Customers_2);

            var COMM_Products_1 = this.Get_Or_Create_COMM_Product("WS-HOST-BASIC-WIN", "HOSTING");
            var COMM_Products_2 = this.Get_Or_Create_COMM_Product("WS-HOST-PRO-WIN", "HOSTING"); 
            
            var COMM_PriceListElements_1 = Create_COMM_PriceListElements(COMM_PriceLists_1.PriceListID, 1,  3.45M, COMM_Products_1, 
                Aruba.Business.ReadModel.Enums.PeriodType.CalendarMonth, Aruba.Business.ReadModel.Enums.PricingType.Activation, 1);
            var COMM_PriceListElements_2 = Create_COMM_PriceListElements(COMM_PriceLists_1.PriceListID, 11,  33.45M, COMM_Products_2, 
                Aruba.Business.ReadModel.Enums.PeriodType.CalendarMonth, Aruba.Business.ReadModel.Enums.PricingType.Activation, 1);
            var COMM_PriceListElements_3 = Create_COMM_PriceListElements(COMM_PriceLists_1.PriceListID, 111,  333.45M, COMM_Products_2,
                Aruba.Business.ReadModel.Enums.PeriodType.CalendarMonth, Aruba.Business.ReadModel.Enums.PricingType.Activation, 1);
                        
            // Configure controller
            this.ConfigureController(HttpMethod.Get, "GetPriceList");

            this.Set_UserRoles_For_Customer(new int[] { 3 }, DefaultContextUserNameWebSol);

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultLoginWebSol, DefaultPasswordWebSol, DefaultCompanyIDWebSol, DefaultContextUserNameWebSol, 3, COMM_Brands_1.BrandId);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();

            // Call WebAPi
            var apiResponse = Controller.GetPriceList(COMM_PriceLists_1.PriceListCode, COMM_PriceLists_1.BrandID);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

            Assert.IsNotNull(apiResponse.Body);

            Assert_PriceList(COMM_PriceLists_1, apiResponse.Body);

            Assert.AreEqual(2, apiResponse.Body.PriceListCustomers.Count);

            Assert.IsFalse(apiResponse.Body.PriceListCustomers.Any(plc=>
                plc.CustomerID != CUST_Customers_1.CustomerId && plc.CustomerID != CUST_Customers_2.CustomerId));

            Assert.AreEqual(2, apiResponse.Body.GetPriceListElementsResult.PriceListElements.Count);

            foreach (var priceListElements in apiResponse.Body.GetPriceListElementsResult.PriceListElements)
            {
                if (priceListElements.ProductCode == COMM_PriceListElements_1.COMM_Products.ProductCode)
                {
                    Assert.AreEqual(COMM_PriceListElements_1.COMM_Products.COMM_ProductCategories.ProductCategoryCode, priceListElements.ProductCategoryCode);
                    Assert.AreEqual(COMM_PriceListElements_1.COMM_Products.COMM_ProductCategories.Name, priceListElements.ProductCategoryName);

                    Assert.AreEqual(1, priceListElements.ProductPricings.Count);
                }
                else if (priceListElements.ProductCode == COMM_PriceListElements_2.COMM_Products.ProductCode)
                {
                    Assert.AreEqual(COMM_PriceListElements_2.COMM_Products.COMM_ProductCategories.ProductCategoryCode, priceListElements.ProductCategoryCode);
                    Assert.AreEqual(COMM_PriceListElements_2.COMM_Products.COMM_ProductCategories.Name, priceListElements.ProductCategoryName);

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
                    Assert.AreEqual(COMM_PriceListElements_Expected.DurationPeriods, productPricings.DurationPeriods);
                    Assert.AreEqual(COMM_PriceListElements_Expected.PeriodTypeID, productPricings.PeriodTypeID);
                    //Assert.AreEqual(COMM_PriceListElements_Expected.COMM_PeriodTypes.Description, productPricings.PeriodTypeDescription);
                    Assert.AreEqual(COMM_PriceListElements_Expected.PricingTypeID, productPricings.PricingTypeID);
                    //Assert.AreEqual(COMM_PriceListElements_Expected.COMM_PricingTypes.Description, productPricings.PricingTypeDescription);
                    Assert.AreEqual(COMM_PriceListElements_Expected.Price, productPricings.Price);
                    Assert.AreEqual(COMM_PriceListElements_Expected.StatusID, productPricings.StatusID);
                }
            }
            */

            //Assert.Inconclusive("Test disabilitato per problema con mapping tabelle");

        }
      
        [TestMethod]
        public void POST_PRICELISTELEMENT_OK()
        {
            
            // Configure controller
            this.ConfigureController(HttpMethod.Get, "PostPriceListElement");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthDataWebSolOperator);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var productPricings = new List<DTO.ProductPricing>();
            productPricings.Add(new DTO.ProductPricing { DurationPeriods = 1, Price = 6.66M,
                PeriodTypeID = 1, PricingTypeID = 1, StatusID = 1 });

            var apiResponse = Controller.PostPriceListElement(new DTO.PriceListElement { ProductCode = "10-DR", PriceListCode = "PL-1-20140814122713", Details = productPricings });
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
             
          
        }

        [TestMethod]
        public void PUT_PRICELISTELEMENT_OK()
        {
            
            // Configure controller
            this.ConfigureController(HttpMethod.Get, "PutPriceListElement");


            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthDataWebSolOperator);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var productPricings = new List<DTO.ModifiedProductPricing>();
            productPricings.Add(new DTO.ModifiedProductPricing { PriceListElementID = 34,  DurationPeriods = 1, Price = 6.66M,
                PeriodTypeID = 1, PricingTypeID = 1, StatusID = 1 });
            var apiResponse = Controller.PutPriceListElement(new DTO.ModifiedPriceListElement { ProductCode = "10-DR", PriceListCode = "PL-1-20140814122713", Details = productPricings });
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
            
        }

        [TestMethod]
        public void POST_PRICELIST_OK()
        {
         
            // Configure controller
            this.ConfigureController(HttpMethod.Get, "PostPriceList");


            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthDataWebSolOperator);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var priceList = new DTO.PriceList
            {
                BrandCode = "WebSolutions",
                CompanyCode = DefaultCompanyCodeWebSol,
                CurrencyCode = "EUR",
                Name = "Test1234"
            };

            var apiResponse = Controller.PostPriceList(priceList);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
            
        }

        [TestMethod]
        public void PUT_PRICELIST_OK()
        {

            // Configure controller
            this.ConfigureController(HttpMethod.Get, "PutPriceList");
    
            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthDataWebSolOperator);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var priceList = new DTO.PriceList()
            {
                BrandCode = "WebSolutions",
                CompanyCode = DefaultCompanyCodeWebSol,
                CurrencyCode = "EUR",
                Name = "Test" + DateTime.Now,
                PriceListCode = "Default"
            };

            var apiResponse = Controller.PutPriceList(priceList);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
          
        }

        private static void Assert_GetPriceListInfos(COMM_PriceLists COMM_PriceLists_Expected, ApiResponse<GetPriceListsResult> apiResponse, int? totRec = null, int? currentPage = null)
        {
            /*
            Assert_GetPriceListInfos(new COMM_PriceLists[] { COMM_PriceLists_Expected }, apiResponse,  totRec,  currentPage);
             */
            Assert.Inconclusive("Test disabilitato per problema con mapping tabelle");
        }

        private static void Assert_GetPriceListInfos(COMM_PriceLists[] COMM_PriceLists_Expected_List, ApiResponse<GetPriceListsResult> apiResponse, int? totRec = null, int? currentPage = null)
        {
            /*
            Assert.AreEqual(COMM_PriceLists_Expected_List.Length, apiResponse.Body.PriceLists.Count);

            Assert.AreEqual(totRec ?? apiResponse.Body.PriceLists.Count, apiResponse.Body.TotRec);
            Assert.AreEqual(currentPage, apiResponse.Body.CurrentPage);

            foreach (var COMM_PriceLists_Expected in COMM_PriceLists_Expected_List)
            {
                var PriceListInfo_List = apiResponse.Body.PriceLists.Where(pli => pli.PriceListCode == COMM_PriceLists_Expected.PriceListCode).ToList();

                Assert.AreEqual(1, PriceListInfo_List.Count);

                Assert_PriceListInfo(COMM_PriceLists_Expected, PriceListInfo_List.First());
            }
             */
            Assert.Inconclusive("Test disabilitato per problema con mapping tabelle");
        }


        private static void Assert_PriceList(COMM_PriceLists COMM_PriceLists_Expected, PriceList priceList)
        {

            //Assert_PriceListInfo(COMM_PriceLists_Expected, priceList);
            Assert.Inconclusive("Test disabilitato per problema con mapping tabelle");
        }

        private static void Assert_PriceListInfo(COMM_PriceLists COMM_PriceLists_Expected, PriceListInfo priceListInfo)
        {
            /*
            Assert.AreEqual(COMM_PriceLists_Expected.PriceListCode, priceListInfo.PriceListCode);
            Assert.AreEqual(COMM_PriceLists_Expected.BrandID, priceListInfo.BrandID);
            Assert.AreEqual(COMM_PriceLists_Expected.COMM_Brands1.Name, priceListInfo.BrandName);
            Assert.AreEqual(COMM_PriceLists_Expected.CompanyID, priceListInfo.CompanyID);
            Assert.AreEqual(COMM_PriceLists_Expected.CurrencyID, priceListInfo.CurrencyID);
            Assert.AreEqual(COMM_PriceLists_Expected.COMM_Currencies.CurrencyCode, priceListInfo.CurrencyCode);
            Assert.AreEqual(COMM_PriceLists_Expected.COMM_Currencies.EnglishName, priceListInfo.CurrencyEnglishName);
            Assert.AreEqual(COMM_PriceLists_Expected.Name, priceListInfo.Name);
            Assert.AreEqual(COMM_PriceLists_Expected.CreatedBy, priceListInfo.CreatedBy);
            Assert.AreEqual(COMM_PriceLists_Expected.CreatedOnUtc, priceListInfo.CreatedOnUtc);
            Assert.AreEqual(COMM_PriceLists_Expected.ModifiedBy, priceListInfo.ModifiedBy);
            Assert.AreEqual(COMM_PriceLists_Expected.ModifyOnUtc, priceListInfo.ModifyOnUtc);
             */
            Assert.Inconclusive("Test disabilitato per problema con mapping tabelle");
        }
    }
}
