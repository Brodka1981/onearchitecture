//using System;
//using System.Text;
//using System.Collections.Generic;
//using Microsoft.VisualStudio.TestTools.UnitTesting;
//using Aruba.Workflow.WebApi.Controllers.Sales;
//using System.Net.Http;
//using System.Linq;
//using UnitTest.Common.EF.ArubaCommSys;

//namespace UnitTestWebApi
//{
//    /// <summary>
//    /// Summary description for UnitTest_WebApi_Sales_PricingType
//    /// </summary>
//    [TestClass]
//    public class UnitTest_WebApi_Sales_PricingType : UnitTest_WebApi_Base<SalesController>
//    {
//        [TestMethod]
//        public void GET_PRICINGTYPE_OK()
//        {
//            var pricingTypeIDs_Expected = (int[])Enum.GetValues(typeof(Aruba.Business.ReadModel.Enums.PricingType));

//            var COMM_PricingTypes_List = new List<COMM_PricingTypes>();
//            foreach (var pricingTypeID in pricingTypeIDs_Expected)
//            {
//                COMM_PricingTypes_List.Add(this.Get_Or_Create_COMM_PricingTypes((Aruba.Business.ReadModel.Enums.PricingType)pricingTypeID));
//            }

//            // Configure controller
//            ConfigureController(HttpMethod.Get, "GetPricingTypes");

//            this.Set_UserRoles_For_Customer(new int[] { 3 }, DefaultContextUserNameWebSol);

//            // Authenticate login & get token
//            var respAuth = Authenticate(DefaultLoginWebSol, DefaultPasswordWebSol, DefaultCompanyCodeWebSol, DefaultContextUserNameWebSol, 3);
//            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

//            // Prepare ApiRequest
//            var apiRequest = GetDefaultApiRequest();

//            // Call WebAPi - 1 - ALL FILTERs
//            var apiResponse = Controller.GetPricingTypes();
//            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

//            var pricingTypeIDs = apiResponse.Body.Select(pt => pt.PricingTypeID).ToList();

//            Assert.IsFalse(pricingTypeIDs_Expected.Any(ptID => !pricingTypeIDs.Contains(ptID)));
//        }
//    }
//}
