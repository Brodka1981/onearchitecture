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
//    /// Summary description for UnitTest_WebApi_Sales_PeriodType
//    /// </summary>
//    [TestClass]
//    public class UnitTest_WebApi_Sales_PeriodType : UnitTest_WebApi_Base<SalesController>
//    {
//        [TestMethod]
//        public void GET_PERIODTYPE_OK()
//        {
//            var periodTypeIDs_Expected = (int[])Enum.GetValues(typeof(Aruba.Business.ReadModel.Enums.PeriodType));

//            var COMM_PeriodTypes_List = new List<COMM_PeriodTypes>();
//            foreach (var periodTypeID in periodTypeIDs_Expected)
//            {
//                COMM_PeriodTypes_List.Add(this.Get_Or_Create_COMM_PeriodTypes((Aruba.Business.ReadModel.Enums.PeriodType)periodTypeID));
//            }
          
//            // Configure controller
//            ConfigureController(HttpMethod.Get, "GetPeriodTypes");

//            this.Set_UserRoles_For_Customer(new int[] { 3 }, DefaultContextUserNameWebSol);

//            // Authenticate login & get token
//            var respAuth = Authenticate(DefaultLoginWebSol, DefaultPasswordWebSol, DefaultCompanyCodeWebSol, DefaultContextUserNameWebSol, 3);
//            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

//            // Prepare ApiRequest
//            var apiRequest = GetDefaultApiRequest();

//            // Call WebAPi - 1 - ALL FILTERs
//            var apiResponse = Controller.GetPeriodTypes();
//            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

//            var periodTypeIDs = apiResponse.Body.Select(pt => pt.PeriodTypeID).ToList();

//            Assert.IsFalse(periodTypeIDs_Expected.Any(ptID => !periodTypeIDs.Contains(ptID)));
//        }

//    }
//}
