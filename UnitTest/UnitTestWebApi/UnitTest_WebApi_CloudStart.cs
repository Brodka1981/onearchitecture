using Aruba;
using Aruba.Business.DTO;
using Aruba.Interfaces.ReadModel;
using Aruba.WebApi.Cloud.Controllers.C4C;
using Aruba.WebApi.Cloud.Controllers.CloudComputing;
using Aruba.WebApi.Cloud.Controllers.CloudStart;
using Aruba.WebApi.Cloud.Controllers.CompanySettings;
using Aruba.WebApi.Cloud.Controllers.Coupons;
using Aruba.WebApi.Cloud.Controllers.Discount;
using Aruba.WebApi.Cloud.Controllers.Order;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using static Aruba.Business.DTO.SetFlexibleContractRequest;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_CloudStart_Intranet : UnitTest_WebApi_Base<CloudStartController>
    {
        [TestMethod]
        public void Test_GetCloudStartInfo_OK()
        {
            ConfigureController(HttpMethod.Post, "GetCloudStartInfo");
           
            UserAuthData UserAuthData = new UserAuthData()
            {
                Login = "10851840@aruba.it",
                Password = "Test12345!",
                CompanyCode = DefaultCompanyCode
            };

            string json = @"[
                {
                    ""ProductPricings"": [
                        {
                            ""PriceListCode"": ""CLOUD"",
                            ""PriceListElementID"": 4473,
                            ""Price"": 0.00,
                            ""MaxDurationPeriods"": 12,
                            ""DurationPeriods"": 1,
                            ""PeriodTypeID"": 15,
                            ""PricingTypeID"": 2,
                            ""StatusID"": 1,
                            ""ValidityBeginUtc"": ""2016-05-30T08:39:05.68"",
                            ""ValidityEndUtc"": null
                        }
                    ],
                    ""ProvisioningTypes"": [],
                    ""ProductFeatures"": [],
                    ""ProductVariants"": [],
                    ""ProductCode"": ""CLDRICCRED"",
                    ""ProductName"": ""Ricarica Credito"",
                    ""ProductDisplayName"": ""Ricarica Credito"",
                    ""CategoryCode"": ""CLDRICCRED_C"",
                    ""VatRate"": {
                        ""VatRateID"": 1,
                        ""Rate"": 0.22
                    }
                },
                {
                    ""ProductPricings"": [
                        {
                            ""PriceListCode"": ""CLOUD"",
                            ""PriceListElementID"": 61618,
                            ""Price"": 5.00,
                            ""MaxDurationPeriods"": 12,
                            ""DurationPeriods"": 1,
                            ""PeriodTypeID"": 15,
                            ""PricingTypeID"": 2,
                            ""StatusID"": 1,
                            ""ValidityBeginUtc"": null,
                            ""ValidityEndUtc"": null
                        }
                    ],
                    ""ProvisioningTypes"": [],
                    ""ProductFeatures"": [],
                    ""ProductVariants"": [],
                    ""ProductCode"": ""CLOUD_START"",
                    ""ProductName"": ""ArubaCloud Start"",
                    ""ProductDisplayName"": ""ArubaCloud Start"",
                    ""CategoryCode"": ""CLDSTART_C"",
                    ""VatRate"": {
                        ""VatRateID"": 1,
                        ""Rate"": 0.22
                    }
                },
                {
                    ""ProductPricings"": [
                        {
                            ""PriceListCode"": ""CLOUD"",
                            ""PriceListElementID"": 61619,
                            ""Price"": 10.00,
                            ""MaxDurationPeriods"": 12,
                            ""DurationPeriods"": 1,
                            ""PeriodTypeID"": 15,
                            ""PricingTypeID"": 2,
                            ""StatusID"": 1,
                            ""ValidityBeginUtc"": null,
                            ""ValidityEndUtc"": null
                        }
                    ],
                    ""ProvisioningTypes"": [],
                    ""ProductFeatures"": [],
                    ""ProductVariants"": [],
                    ""ProductCode"": ""CLOUD_START_PRO"",
                    ""ProductName"": ""ArubaCloud Start PRO"",
                    ""ProductDisplayName"": ""ArubaCloud Start PRO"",
                    ""CategoryCode"": ""CLDSTART_C"",
                    ""VatRate"": {
                        ""VatRateID"": 1,
                        ""Rate"": 0.22
                    }
                }
            ]";
            List<Aruba.Business.ReadModel.BaseCatalogProduct> request = new List<Aruba.Business.ReadModel.BaseCatalogProduct>();

            request = JsonConvert.DeserializeObject<List<Aruba.Business.ReadModel.BaseCatalogProduct>>(json);

            var respAuth = Authenticate(UserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);


            var apiResponse = Controller.GetCloudStartInfo(request);

            Assert.IsNotNull(apiResponse.Body);

        }

       
    }
}
