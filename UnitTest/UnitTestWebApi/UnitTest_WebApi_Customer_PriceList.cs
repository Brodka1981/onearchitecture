using Microsoft.VisualStudio.TestTools.UnitTesting;

using Aruba.Workflow.WebApi.Controllers.Customer;


namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_Customer_PriceList : UnitTest_WebApi_Base<CustomerController>
    {      
        [TestMethod]
        public void GET_CUSTOMERS_OK()
        {
            /*
            // prepare db

            var COMM_Brands_1 = Create_COMM_Brands(1);
            var COMM_PriceLists_1 = Create_COMM_PriceLists(COMM_Brands_1, "EUR");            
            var CUST_Customers_1 = Get_Or_Create_CUST_Customers(COMM_Brands_1, COMM_PriceLists_1);
            var CUST_CustomerIdentities_1 = Create_CUST_CustomerIdentities(CUST_Customers_1);

            var COMM_PriceLists_12 = Create_COMM_PriceLists(COMM_Brands_1, "EUR");
            COMM_Brands_1.COMM_PriceLists = COMM_PriceLists_12;
            this.ArubaCommSys_DbContext.SaveChanges();
            
            var COMM_Brands_2 = Create_COMM_Brands(1);
            var COMM_PriceLists_2 = Create_COMM_PriceLists(COMM_Brands_2, "EUR");
            var CUST_Customers_2 = Get_Or_Create_CUST_Customers(COMM_Brands_2);
            var CUST_CustomerIdentities_2 = Create_CUST_CustomerIdentities(CUST_Customers_2);                     
 
            COMM_Brands_2.COMM_PriceLists = COMM_PriceLists_2;
            this.ArubaCommSys_DbContext.SaveChanges();
            
            var COMM_Brands_3 = Create_COMM_Brands(1);
            var COMM_PriceLists_3 = Create_COMM_PriceLists(COMM_Brands_3, "EUR");
            var CUST_Customers_3 = Get_Or_Create_CUST_Customers(COMM_Brands_3);
            var CUST_CustomerIdentities_3 = Create_CUST_CustomerIdentities(CUST_Customers_3);
                         
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetCustomers");

            this.Set_UserRoles_For_Customer(new int[] { 3 }, DefaultContextUserNameWebSol);

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultLoginWebSol, DefaultPasswordWebSol, DefaultCompanyIDWebSol, DefaultContextUserNameWebSol, 3);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();

            // Call WebAPi
            var apiResponse = Controller.GetCustomers(1, 3, null, UnitTest_WebApi_Base.DefaultCompanyIDWebSol);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

            Assert_GetCustomersResult_PriceList(
                new CUST_Customers[] { CUST_Customers_1, CUST_Customers_2, CUST_Customers_3 },
                new COMM_PriceLists[] { COMM_PriceLists_1, COMM_PriceLists_2, null },
                apiResponse);

            // TODO pricelist filter
             */
            Assert.Inconclusive("");
        }

        [TestMethod]
        public void GET_CUSTOMER_OK()
        {
            // prepare db
            /*
            var COMM_Brands_1 = Create_COMM_Brands(1);
            var COMM_PriceLists_1 = Create_COMM_PriceLists(COMM_Brands_1, "EUR");
            var CUST_Customers_1 = Get_Or_Create_CUST_Customers(COMM_Brands_1, COMM_PriceLists_1);
            var CUST_CustomerIdentities_1 = Create_CUST_CustomerIdentities(CUST_Customers_1);

            var COMM_PriceLists_12 = Create_COMM_PriceLists(COMM_Brands_1, "EUR");
            COMM_Brands_1.COMM_PriceLists = COMM_PriceLists_12;
            this.ArubaCommSys_DbContext.SaveChanges();
            
            var COMM_Brands_2 = Create_COMM_Brands(1);
            var COMM_PriceLists_2 = Create_COMM_PriceLists(COMM_Brands_2, "EUR");
            var CUST_Customers_2 = Get_Or_Create_CUST_Customers(COMM_Brands_2);
            var CUST_CustomerIdentities_2 = Create_CUST_CustomerIdentities(CUST_Customers_2);
                     
            COMM_Brands_2.COMM_PriceLists = COMM_PriceLists_2;
            this.ArubaCommSys_DbContext.SaveChanges();
            
            var COMM_Brands_3 = Create_COMM_Brands(1);
            var COMM_PriceLists_3 = Create_COMM_PriceLists(COMM_Brands_3, "EUR");
            var CUST_Customers_3 = Get_Or_Create_CUST_Customers(COMM_Brands_3);
            var CUST_CustomerIdentities_3 = Create_CUST_CustomerIdentities(CUST_Customers_3);
                      
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetCustomers");

            this.Set_UserRoles_For_Customer(new int[] { 3 }, DefaultContextUserNameWebSol);

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultLoginWebSol, DefaultPasswordWebSol, DefaultCompanyIDWebSol, DefaultContextUserNameWebSol, 3);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();

            // Call WebAPi - CUST_Customers_1
            var apiResponse = Controller.Get(CUST_Customers_1.CustomerId);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

            Assert_CustomerInfo_PriceList(COMM_PriceLists_1, apiResponse);

            // Call WebAPi - CUST_Customers_2
            apiResponse = Controller.Get(CUST_Customers_2.CustomerId);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

            Assert_CustomerInfo_PriceList(COMM_PriceLists_2, apiResponse);

            // Call WebAPi - CUST_Customers_2
            apiResponse = Controller.Get(CUST_Customers_3.CustomerId);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

            Assert_CustomerInfo_PriceList(null, apiResponse);
             */
            Assert.Inconclusive("");
        }

        //private void Assert_GetCustomersResult_PriceList(CUST_Customers CUST_Customers_Expected, COMM_PriceLists PriceLists_Expected,
        //    ApiResponse<GetCustomersResult> apiResponse)
        //{
        //    Assert_GetCustomersResult_PriceList(new CUST_Customers[] { CUST_Customers_Expected },
        //        new COMM_PriceLists[] { PriceLists_Expected }, apiResponse);
        //}

        //private void Assert_GetCustomersResult_PriceList(CUST_Customers[] CUST_Customers_Expected_List, COMM_PriceLists[] PriceLists_Expected_List, 
        //    ApiResponse<GetCustomersResult> apiResponse)
        //{
        //    for (var i=0;i<CUST_Customers_Expected_List.Length;i++)
        //    {
        //        var CUST_Customers_Expected = CUST_Customers_Expected_List[i];
        //        var PriceLists_Expected = PriceLists_Expected_List[i];

        //        var CustomerResult = apiResponse.Body.Customers.Where(c => c.CustomerCode == CUST_Customers_Expected.CustomerCode).Single();

        //        Assert.AreEqual(PriceLists_Expected == null ? null : PriceLists_Expected.PriceListCode, CustomerResult.PriceListCode);
        //        Assert.AreEqual(PriceLists_Expected == null ? null : PriceLists_Expected.Name, CustomerResult.PriceListName);
        //    }
        //}

        //private void Assert_CustomerInfo_PriceList(COMM_PriceLists PriceLists_Expected, ApiResponse<CustomerInfo> apiResponse)
        //{
        //    Assert.AreEqual(PriceLists_Expected == null ? null: PriceLists_Expected.PriceListCode, apiResponse.Body.PriceListCode);
        //    Assert.AreEqual(PriceLists_Expected == null ? null : PriceLists_Expected.Name, apiResponse.Body.PriceListName);
        //}

    }
}
