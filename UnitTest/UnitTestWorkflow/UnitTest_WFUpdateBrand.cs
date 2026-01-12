using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.MessageBrokerSystem.Entities;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UnitTest.Common;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Business.DTO.Enums;
using UnitTest.Common.EF.ArubaCommSys;
using UnitTest.Common.EF.ArubaRegistry;
using System.Configuration;
using Aruba.Workflow.WebApi.Entities;
using Aruba.Workflow.ArubaWF.WFBrand;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFUpdateBrand : UnitTest_Workflow_Base
    {
        //[TestMethod]
        //public void WFUpdateBrandPriceList_OK()
        //{
        //    var COMM_Brand = new COMM_Brands();
        //    var COMM_PriceLists_1 = new COMM_PriceLists();
        //    int updatedBrandPriceListID;

        //    #region prepare environment
        //    //ArubaCommSys_DbContext arubaCommSys_DbContext = new ArubaCommSys_DbContext();
        //    using (var arubaCommSys_DbContext = new ArubaCommSys_DbContext())
        //    {
        //        COMM_Brand = new COMM_Brands
        //        {
        //            BrandId = UnitTest_WFUtils.Instance.Get_BrandID_NotExists(),
        //            BrandCode = "TESTCODEBRAND",
        //            Name = "UnitTest_COMM_Brands_Name" + DateTime.Now,
        //            CompanyId = 4,
        //            CreatedBy = "UnitTest_COMM_Brands_CreatedBy",
        //            CreatedOnUtc = DateTime.UtcNow,
        //            ModifiedBy = "UnitTest_COMM_Brands_ModifiedBy",
        //            ModifyOnUtc = DateTime.UtcNow,
        //            COMM_BrandStatus = new COMM_BrandStatus
        //            {
        //                StatusId = UnitTest_WFUtils.Instance.Get_BrandStatusID_NotExists(),
        //                Description = "UnitTest_COMM_BrandStatus_Description",
        //            }
        //        };

        //        COMM_PriceLists_1 = new COMM_PriceLists
        //        {
        //            CompanyID = 4,
        //            BrandID = COMM_Brand.BrandId,
        //            COMM_Currencies = new COMM_Currencies()
        //            {
        //                CurrencyID = UnitTest_WFUtils.Instance.Get_CurrencyID_NotExists(),
        //                EnglishName = "UnitTest_COMM_Currencies_Name_1",
        //                CurrencyCode = "UnitTest_COMM_Currencies_CurrencyCode",
        //            },
        //            Name = "UnitTest_COMM_PriceLists_Name_1",
        //            PriceListCode = "WFUpdateCustomerPriceList_OK_1_" + DateTime.Now,
        //            ModifyOnUtc = DateTime.UtcNow,
        //        };

        //        arubaCommSys_DbContext.COMM_Brands.Add(COMM_Brand);
        //        arubaCommSys_DbContext.COMM_PriceLists.Add(COMM_PriceLists_1);
        //        arubaCommSys_DbContext.SaveChanges();
        //    }
        //    #endregion prepare environment

        //    var messageBrokerRequest = GetMessageBrokerRequest(new DTO.BrandPriceList
        //    {
        //        //BrandId = COMM_Brand.BrandId,
        //        BrandCode = COMM_Brand.BrandCode,
        //        PriceListCode = COMM_PriceLists_1.PriceListCode,
        //    });
        //    //messageBrokerRequest.Login = "100020@aruba.it";
        //    //messageBrokerRequest.ClientIP = "188.188.188.188";
        //    //messageBrokerRequest.CompanyID = 4;

        //    var workflow = new WFUpdateBrandPriceList(messageBrokerRequest);

        //    workflow.Run();

        //    using (var arubaCommSys_DbContext = new ArubaCommSys_DbContext())
        //    {
        //        updatedBrandPriceListID = (int)arubaCommSys_DbContext.COMM_Brands.Where(b => b.BrandCode.Equals(COMM_Brand.BrandCode)).Select(b => b.PriceListID).FirstOrDefault();
        //    }

        //    #region clean environment
        //    using (var arubaCommSys_DbContext = new ArubaCommSys_DbContext())
        //    {
        //        var savedBrand = arubaCommSys_DbContext.COMM_Brands.Where(b => b.PriceListID == updatedBrandPriceListID).Single();
        //        savedBrand.PriceListID = null;
        //        arubaCommSys_DbContext.Entry(savedBrand).Property(b => b.PriceListID).IsModified = true;
        //        arubaCommSys_DbContext.SaveChanges();

        //        arubaCommSys_DbContext.COMM_PriceLists.Remove(arubaCommSys_DbContext.COMM_PriceLists.Find(COMM_PriceLists_1.PriceListID));
        //        arubaCommSys_DbContext.SaveChanges();

        //        arubaCommSys_DbContext.COMM_Brands.Remove(arubaCommSys_DbContext.COMM_Brands.Find(COMM_Brand.BrandId));
        //        arubaCommSys_DbContext.SaveChanges();
        //    }
        //    #endregion prepare environment

        //    Assert.IsTrue(workflow.IsSuccess, "Workflow success");
        //    Assert.AreEqual(updatedBrandPriceListID, COMM_PriceLists_1.PriceListID);
        //}
    }
}
