using Aruba;
using Aruba.Business.DTO;
using Aruba.Business.DTO.CONNECTIVITY.PassiveInvoice;
using Aruba.Business.ReadModel.Enums;
using Aruba.WebApi.Connectivity.Controllers.PassiveInvoice;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Net.Http;
using DTO = Aruba.Business.DTO;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_PassiveInvoice : UnitTest_WebApi_Base<PassiveInvoiceController>
    {
        [TestMethod]
        public void Test_GetFilterData_Ok()
        {
            ConfigureController(HttpMethod.Get, nameof(Controller.GetFilterData));

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.GetFilterData();

            Assert.IsTrue(apiResponse.Success);
            Assert.IsTrue(apiResponse.Body != null);
            Assert.IsTrue(apiResponse.Body.Currencies.Count > 0);
            Assert.IsTrue(apiResponse.Body.Providers.Count > 0);
            Assert.IsTrue(apiResponse.Body.EntryTypes.Count > 0);
            Assert.IsTrue(apiResponse.Body.TemplateTypes.Count > 0);
            Assert.IsTrue(apiResponse.Body.Exclusions.Count > 0);
            Assert.IsTrue(apiResponse.Body.TemporalTypes.Count > 0);
            Assert.IsTrue(apiResponse.Body.EntryModes.Count > 0);
            Assert.IsTrue(apiResponse.Body.EntryBoundsStyles.Count > 0);
        }

        #region GetEntries
        [TestMethod]
        public void Test_GetEntries_Ok()
        {
            ConfigureController(HttpMethod.Get, nameof(Controller.GetEntries));

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var request = new PassiveInvoiceGetEntriesParameters
            {
                PageSize = 10,
                CurrentPage = 0
            };
            var apiResponse = Controller.GetEntries(request);

            Assert.IsTrue(apiResponse.Success);
            Assert.IsTrue(apiResponse.Body != null);
            Assert.IsTrue(apiResponse.Body.Rows.Count == request.PageSize);
        }

        [TestMethod]
        public void GetEntries__ShouldReturnException_WhenRequestIsNotValid()
        {
            ConfigureController(HttpMethod.Get, nameof(Controller.GetEntries));

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.GetEntries(null);

            Assert.IsFalse(apiResponse.Success);
            Assert.AreEqual(apiResponse.ResultCode, MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_GENERIC_INVALIDREQUEST.Code);
            Assert.AreEqual(apiResponse.ResultMessage, MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_GENERIC_INVALIDREQUEST.Message);
        }

        [TestMethod]
        public void GetEntries__ShouldReturnException_WhenPageSizeIsNotValid()
        {
            ConfigureController(HttpMethod.Get, nameof(Controller.GetEntries));

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var request = new PassiveInvoiceGetEntriesParameters
            {
                PageSize = 0,
                CurrentPage = 0,
                ProviderId = 0
            };
            var apiResponse = Controller.GetEntries(request);

            Assert.IsFalse(apiResponse.Success);
            Assert.AreEqual(apiResponse.ResultCode, MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_PAGESIZENOTVALID.Code);
            Assert.AreEqual(apiResponse.ResultMessage, MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_PAGESIZENOTVALID.Message);
        }

        [TestMethod]
        public void GetEntries__ShouldReturnException_WhenCurrentPageIsNotValid()
        {
            ConfigureController(HttpMethod.Get, nameof(Controller.GetEntries));

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var request = new PassiveInvoiceGetEntriesParameters
            {
                PageSize = 1,
                CurrentPage = -1,
                ProviderId = 0
            };
            var apiResponse = Controller.GetEntries(request);

            Assert.IsFalse(apiResponse.Success);
            Assert.AreEqual(apiResponse.ResultCode, MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_CURRENTPAGENOTVALID.Code);
            Assert.AreEqual(apiResponse.ResultMessage, MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_CURRENTPAGENOTVALID.Message);
        }

        [TestMethod]
        public void GetEntries__ShouldReturnException_WhenProviderIdIsNotValid()
        {
            ConfigureController(HttpMethod.Get, nameof(Controller.GetEntries));

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var request = new PassiveInvoiceGetEntriesParameters
            {
                PageSize = 10,
                CurrentPage = 0,
                ProviderId = 0
            };
            var apiResponse = Controller.GetEntries(request);

            Assert.IsFalse(apiResponse.Success);
            Assert.AreEqual(apiResponse.ResultCode, MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_PROVIDERIDNOTVALID.Code);
            Assert.AreEqual(apiResponse.ResultMessage, MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_PROVIDERIDNOTVALID.Message);
        }

        [TestMethod]
        public void GetEntries__ShouldReturnException_WhenEntryTypeIdIsNotValid()
        {
            ConfigureController(HttpMethod.Get, nameof(Controller.GetEntries));

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var request = new PassiveInvoiceGetEntriesParameters
            {
                PageSize = 10,
                CurrentPage = 0,
                EntryTypeId = 0
            };
            var apiResponse = Controller.GetEntries(request);

            Assert.IsFalse(apiResponse.Success);
            Assert.AreEqual(apiResponse.ResultCode, MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_ENTRYTYPEIDNOTVALID.Code);
            Assert.AreEqual(apiResponse.ResultMessage, MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_ENTRYTYPEIDNOTVALID.Message);
        }

        [TestMethod]
        public void GetEntries__ShouldReturnException_WhenUnitPriceFilterIsNotValid()
        {
            ConfigureController(HttpMethod.Get, nameof(Controller.GetEntries));

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var request = new PassiveInvoiceGetEntriesParameters
            {
                PageSize = 10,
                CurrentPage = 0,
                UnitPriceStart = 5,
                UnitPriceEnd = 2
            };
            var apiResponse = Controller.GetEntries(request);

            Assert.IsFalse(apiResponse.Success);
            Assert.AreEqual(apiResponse.ResultCode, MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_PRICEEND_LESS_PRICESTART.Code);
        }
        #endregion

        #region GetEntry
        [TestMethod]
        public void Test_GetEntry_Ok()
        {
            ConfigureController(HttpMethod.Get, nameof(Controller.GetEntry));

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            int entryId = 3;
            var apiResponse = Controller.GetEntry(entryId);

            Assert.IsTrue(apiResponse.Success);
            Assert.IsTrue(apiResponse.Body != null);
            Assert.IsTrue(apiResponse.Body.Id == entryId);
        }

        [TestMethod]
        public void Test_GetEntry_ErrorEntryNotSpecified()
        {
            ConfigureController(HttpMethod.Get, nameof(Controller.GetEntry));

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            int entryId = 0;
            var apiResponse = Controller.GetEntry(entryId);

            Assert.IsFalse(apiResponse.Success);
            Assert.IsTrue(apiResponse.ResultCode == MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_ENTRYIDNOTSPECIFIED.Code);
        }

        [TestMethod]
        public void Test_GetEntry_ErrorEntryNotExist()
        {
            ConfigureController(HttpMethod.Get, nameof(Controller.GetEntry));

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            int entryId = 1;
            var apiResponse = Controller.GetEntry(entryId);

            Assert.IsFalse(apiResponse.Success);
            Assert.IsTrue(apiResponse.ResultCode == MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_ENTRYNOTEXIST.Code);
        }
        #endregion

        #region CreateEntry
        [TestMethod]
        public void CreateEntry_ShouldReturnException_WhenRequestIsNotValid()
        {
            ConfigureController(HttpMethod.Post, nameof(Controller.CreateEntry));

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.CreateEntry(null);

            Assert.IsFalse(apiResponse.Success);
            Assert.AreEqual(apiResponse.ResultCode, MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_GENERIC_INVALIDREQUEST.Code);
            Assert.AreEqual(apiResponse.ResultMessage, MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_GENERIC_INVALIDREQUEST.Message);
        }

        [TestMethod]
        public void CreateEntry_ShouldReturnException_WhenProviderIsNotValid()
        {
            ConfigureController(HttpMethod.Post, nameof(Controller.CreateEntry));

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var request = new PassiveInvoiceCreateEntryRequest
            {
                ProviderId = 0
            };
            var apiResponse = Controller.CreateEntry(request);

            Assert.IsFalse(apiResponse.Success);
            Assert.AreEqual(apiResponse.ResultCode, MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_PROVIDERIDNOTVALID.Code);
            Assert.AreEqual(apiResponse.ResultMessage, MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_PROVIDERIDNOTVALID.Message);
        }

        [TestMethod]
        public void CreateEntry_ShouldReturnException_WhenEntryTypeIsNotValid()
        {
            ConfigureController(HttpMethod.Post, nameof(Controller.CreateEntry));

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var request = new PassiveInvoiceCreateEntryRequest
            {
                ProviderId = DTO.Enums.PassiveInvoiceProvider.OpenFiber,
                EntryTypeId = 0
            };
            var apiResponse = Controller.CreateEntry(request);

            Assert.IsFalse(apiResponse.Success);
            Assert.AreEqual(apiResponse.ResultCode, MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_ENTRYTYPEIDNOTVALID.Code);
            Assert.AreEqual(apiResponse.ResultMessage, MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_ENTRYTYPEIDNOTVALID.Message);
        }

        [TestMethod]
        public void CreateEntry_ShouldReturnException_WhenEntryModeNotSpecified()
        {
            ConfigureController(HttpMethod.Post, nameof(Controller.CreateEntry));

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var request = new PassiveInvoiceCreateEntryRequest
            {
                ProviderId = DTO.Enums.PassiveInvoiceProvider.OpenFiber,
                EntryTypeId = DTO.Enums.PassiveInvoiceEntryType.MonthlyFee
            };
            var apiResponse = Controller.CreateEntry(request);

            Assert.IsFalse(apiResponse.Success);
            Assert.AreEqual(apiResponse.ResultCode, MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_ENTRYMODEIDNOTSPECIFIED.Code);
            Assert.AreEqual(apiResponse.ResultMessage, MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_ENTRYMODEIDNOTSPECIFIED.Message);
        }

        [TestMethod]
        public void CreateEntry_ShouldReturnException_WhenBoundsStyleNotSpecified()
        {
            ConfigureController(HttpMethod.Post, nameof(Controller.CreateEntry));

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var request = new PassiveInvoiceCreateEntryRequest
            {
                ProviderId = DTO.Enums.PassiveInvoiceProvider.OpenFiber,
                EntryTypeId = DTO.Enums.PassiveInvoiceEntryType.MonthlyFee,
                EntryModeId = DTO.Enums.PassiveInvoiceEntryMode.Range
            };
            var apiResponse = Controller.CreateEntry(request);

            Assert.IsFalse(apiResponse.Success);
            Assert.AreEqual(apiResponse.ResultCode, MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_ENTRYBOUNDSSTYLEIDNOTSPECIFIED.Code);
            Assert.AreEqual(apiResponse.ResultMessage, MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_ENTRYBOUNDSSTYLEIDNOTSPECIFIED.Message);
        }

        [TestMethod]
        public void CreateEntry_ShouldReturnException_WhenEntryModeNotValid()
        {
            ConfigureController(HttpMethod.Post, nameof(Controller.CreateEntry));

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var request = new PassiveInvoiceCreateEntryRequest
            {
                ProviderId = DTO.Enums.PassiveInvoiceProvider.OpenFiber,
                EntryTypeId = DTO.Enums.PassiveInvoiceEntryType.MonthlyFee,
                EntryModeId = 0,
                BoundsStyleId = 1
            };
            var apiResponse = Controller.CreateEntry(request);

            Assert.IsFalse(apiResponse.Success);
            Assert.AreEqual(apiResponse.ResultCode, MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_ENTRYMODEIDNOTVALID.Code);
            Assert.AreEqual(apiResponse.ResultMessage, MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_ENTRYMODEIDNOTVALID.Message);
        }

        [TestMethod]
        public void CreateEntry_ShouldReturnException_WhenBoundsStyleNotValid()
        {
            ConfigureController(HttpMethod.Post, nameof(Controller.CreateEntry));

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var request = new PassiveInvoiceCreateEntryRequest
            {
                ProviderId = DTO.Enums.PassiveInvoiceProvider.OpenFiber,
                EntryTypeId = DTO.Enums.PassiveInvoiceEntryType.MonthlyFee,
                EntryModeId = DTO.Enums.PassiveInvoiceEntryMode.Range,
                BoundsStyleId = 0
            };
            var apiResponse = Controller.CreateEntry(request);

            Assert.IsFalse(apiResponse.Success);
            Assert.AreEqual(apiResponse.ResultCode, MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_ENTRYBOUNDSSTYLEIDNOTVALID.Code);
            Assert.AreEqual(apiResponse.ResultMessage, MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_ENTRYBOUNDSSTYLEIDNOTVALID.Message);
        }

        [TestMethod]
        public void CreateEntry_ShouldReturnException_WhenEntryModeNotRequested()
        {
            ConfigureController(HttpMethod.Post, nameof(Controller.CreateEntry));

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var request = new PassiveInvoiceCreateEntryRequest
            {
                ProviderId = DTO.Enums.PassiveInvoiceProvider.OpenFiber,
                EntryTypeId = DTO.Enums.PassiveInvoiceEntryType.UnaTantum,
                EntryModeId = DTO.Enums.PassiveInvoiceEntryMode.Range
            };
            var apiResponse = Controller.CreateEntry(request);

            Assert.IsFalse(apiResponse.Success);
            Assert.AreEqual(apiResponse.ResultCode, MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_ENTRYMODEIDISNOTREQUESTED.Code);
            Assert.AreEqual(apiResponse.ResultMessage, MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_ENTRYMODEIDISNOTREQUESTED.Message);
        }

        [TestMethod]
        public void CreateEntry_ShouldReturnException_WhenBoundsStyleNotRequested()
        {
            ConfigureController(HttpMethod.Post, nameof(Controller.CreateEntry));

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var request = new PassiveInvoiceCreateEntryRequest
            {
                ProviderId = DTO.Enums.PassiveInvoiceProvider.OpenFiber,
                EntryTypeId = DTO.Enums.PassiveInvoiceEntryType.UnaTantum,
                BoundsStyleId = 0
            };
            var apiResponse = Controller.CreateEntry(request);

            Assert.IsFalse(apiResponse.Success);
            Assert.AreEqual(apiResponse.ResultCode, MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_ENTRYBOUNDSSTYLEIDISNOTREQUESTED.Code);
            Assert.AreEqual(apiResponse.ResultMessage, MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_ENTRYBOUNDSSTYLEIDISNOTREQUESTED.Message);
        }

        [TestMethod]
        public void CreateEntry_ShouldReturnException_WhenCodeNotValid()
        {
            ConfigureController(HttpMethod.Post, nameof(Controller.CreateEntry));

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var request = new PassiveInvoiceCreateEntryRequest
            {
                ProviderId = DTO.Enums.PassiveInvoiceProvider.OpenFiber,
                EntryTypeId = DTO.Enums.PassiveInvoiceEntryType.UnaTantum,
                Code = null
            };
            var apiResponse = Controller.CreateEntry(request);

            Assert.IsFalse(apiResponse.Success);
            Assert.AreEqual(apiResponse.ResultCode, MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_ENTRYCODENOTVALID.Code);
            Assert.AreEqual(apiResponse.ResultMessage, MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_ENTRYCODENOTVALID.Message);
        }

        [TestMethod]
        public void CreateEntry_ShouldReturnException_WhenDescriptionNotValid()
        {
            ConfigureController(HttpMethod.Post, nameof(Controller.CreateEntry));

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var request = new PassiveInvoiceCreateEntryRequest
            {
                ProviderId = DTO.Enums.PassiveInvoiceProvider.OpenFiber,
                EntryTypeId = DTO.Enums.PassiveInvoiceEntryType.UnaTantum,
                Code = "OO1"
            };
            var apiResponse = Controller.CreateEntry(request);

            Assert.IsFalse(apiResponse.Success);
            Assert.AreEqual(apiResponse.ResultCode, MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_ENTRYDESCRIPTIONNOTVALID.Code);
            Assert.AreEqual(apiResponse.ResultMessage, MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_ENTRYDESCRIPTIONNOTVALID.Message);
        }

        [TestMethod]
        public void CreateEntry_ShouldReturnException_WhenOperatorNotSpecified()
        {
            ConfigureController(HttpMethod.Post, nameof(Controller.CreateEntry));

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var request = new PassiveInvoiceCreateEntryRequest
            {
                ProviderId = DTO.Enums.PassiveInvoiceProvider.OpenFiber,
                EntryTypeId = DTO.Enums.PassiveInvoiceEntryType.UnaTantum,
                Code = "OO1",
                Description = "Pippo"
            };
            var apiResponse = Controller.CreateEntry(request);

            Assert.IsFalse(apiResponse.Success);
            Assert.AreEqual(apiResponse.ResultCode, MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_OPERATORNOTSPECIFIED.Code);
            Assert.AreEqual(apiResponse.ResultMessage, MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_OPERATORNOTSPECIFIED.Message);
        }

        [TestMethod]
        public void CreateEntry_ShouldReturnException_WhenDateNotValid()
        {
            ConfigureController(HttpMethod.Post, nameof(Controller.CreateEntry));

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var request = new PassiveInvoiceCreateEntryRequest
            {
                ProviderId = DTO.Enums.PassiveInvoiceProvider.OpenFiber,
                EntryTypeId = DTO.Enums.PassiveInvoiceEntryType.UnaTantum,
                Code = "OO1",
                Description = "Pippo",
                OperatorName = "UnitTest",
                ValidityEnd = new DateTime(2023, 1, 25),
                ValidityStart = new DateTime(2023, 2, 25)
            };
            var apiResponse = Controller.CreateEntry(request);

            Assert.IsFalse(apiResponse.Success);
            Assert.AreEqual(apiResponse.ResultCode, MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_ENDVALIDITY_LESS_STARTVALIDITY.Code);
        }
        #endregion

        [TestMethod]
        public void Test_GetMatchCriteria_Ok()
        {
            ConfigureController(HttpMethod.Get, nameof(Controller.GetMatchCriteria));

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            int criteriaId = 1;
            var apiResponse = Controller.GetMatchCriteria(criteriaId);

            Assert.IsTrue(apiResponse.Success);
            Assert.IsTrue(apiResponse.Body != null);
            Assert.IsTrue(apiResponse.Body.Id == criteriaId);
        }

        public void Test_GetCheckCriterias_Ok()
        {
            ConfigureController(HttpMethod.Get, nameof(Controller.GetCheckCriterias));

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            int templateId = 1;
            var apiResponse = Controller.GetCheckCriterias(templateId);

            Assert.IsTrue(apiResponse.Success);
            Assert.IsTrue(apiResponse.Body != null);
        }

        [TestMethod]
        public void Test_GetMatchCriteria_ErrorMatchCriteriaNotExist()
        {
            ConfigureController(HttpMethod.Get, nameof(Controller.GetMatchCriteria));

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            int criteriaId = 0;
            var apiResponse = Controller.GetMatchCriteria(criteriaId);

            Assert.IsFalse(apiResponse.Success);
            Assert.IsTrue(apiResponse.ResultCode == MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_CRITERIAIDNOTSPECIFIED.Code);
        }

        [TestMethod]
        public void Test_GetMatchCriterias_ErrorPageSizeNotValid()
        {
            ConfigureController(HttpMethod.Get, nameof(Controller.GetMatchCriterias));

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var request = new PassiveInvoiceGetMatchCriteriasParameters
            {
                PageSize = 0,
                Name = "Pippo"
            };
            var apiResponse = Controller.GetMatchCriterias(request);

            Assert.IsFalse(apiResponse.Success);
            Assert.IsTrue(apiResponse.ResultCode == MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_PAGESIZENOTVALID.Code);
        }

        [TestMethod]
        public void Test_GetMatchCriterias_Ok()
        {
            ConfigureController(HttpMethod.Get, nameof(Controller.GetMatchCriterias));

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var request = new PassiveInvoiceGetMatchCriteriasParameters
            {
                PageSize = 1,
                CurrentPage = 1,
                ProviderId = DTO.Enums.PassiveInvoiceProvider.OpenFiber
            };
            var apiResponse = Controller.GetMatchCriterias(request);

            Assert.IsTrue(apiResponse.Success);
            Assert.IsTrue(apiResponse.Body != null);
        }
    }
}
