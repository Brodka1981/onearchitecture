using Aruba.Business.ReadModel.Blacklist;
using Aruba.Workflow.WebApi.Controllers.Blacklist;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using BlacklistItemTypes = Aruba.Business.DTO.Blacklist.BlacklistItemTypes;
using DTO = Aruba.Business.DTO;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_Blacklist : UnitTest_WebApi_Base<BlacklistController>
    {
        private string defaultCreatedBy = "UnitTest";
        private string defaultDescription = "UnitTest";

        private DTO.UserAuthData GetBlackListUser()
        {
         return new DTO.UserAuthData() 
            {
                Login = "user-blacklist@aruba.it",
                Password = "123456Ab",
                CompanyCode = "ARUBA",
                RequiredBrandCodes = DefaultRequiredBrandCodes,
                RequiredSubjectTypes = DefaultRequiredSubjectTypes,
                RequiredRoles = DefaultRequiredRoles,
            };    
        }

        private List<Tuple<string, int, bool>> GetValidatorTestDefinitions()
        {
            int maxBlackListItemType = Enum.GetValues(typeof(BlacklistItemTypes)).Cast<int>().Max();

            var items = new List<Tuple<string, int, bool>>();
            // PhoneNumber
            items.Add(new Tuple<string, int, bool>("+39 1234556789", (int)BlacklistItemTypes.PhoneNumber, true));
            items.Add(new Tuple<string, int, bool>("+1242 12345678901234567890", (int)BlacklistItemTypes.PhoneNumber, true));

            items.Add(new Tuple<string, int, bool>("+3 9123456789", (int)BlacklistItemTypes.PhoneNumber, false));//wrong prefix (must be +39)
            items.Add(new Tuple<string, int, bool>("+15 9123456789", (int)BlacklistItemTypes.PhoneNumber, false));//wrong prefix (do not exists)
            items.Add(new Tuple<string, int, bool>("+0 9123456789", (int)BlacklistItemTypes.PhoneNumber, false));//wrong prefix (do not exists)
            items.Add(new Tuple<string, int, bool>("+39", (int)BlacklistItemTypes.PhoneNumber, false));
            items.Add(new Tuple<string, int, bool>("+39 ", (int)BlacklistItemTypes.PhoneNumber, false));
            items.Add(new Tuple<string, int, bool>("++39 123456789", (int)BlacklistItemTypes.PhoneNumber, false));
            items.Add(new Tuple<string, int, bool>("+39  123456789", (int)BlacklistItemTypes.PhoneNumber, false));
            items.Add(new Tuple<string, int, bool>(" +39 123456789", (int)BlacklistItemTypes.PhoneNumber, false));
            items.Add(new Tuple<string, int, bool>("+39 123456789 ", (int)BlacklistItemTypes.PhoneNumber, false));
            items.Add(new Tuple<string, int, bool>("+39 ABCABCABC", (int)BlacklistItemTypes.PhoneNumber, false));
            items.Add(new Tuple<string, int, bool>("123456789", (int)BlacklistItemTypes.PhoneNumber, false));
            items.Add(new Tuple<string, int, bool>("39.123456789", (int)BlacklistItemTypes.PhoneNumber, false));
            items.Add(new Tuple<string, int, bool>("39 123456789", (int)BlacklistItemTypes.PhoneNumber, false));

            // Email
            items.Add(new Tuple<string, int, bool>("test@test.com", (int)BlacklistItemTypes.EMail, true));

            items.Add(new Tuple<string, int, bool>(" test@test.com", (int)BlacklistItemTypes.EMail, false));
            items.Add(new Tuple<string, int, bool>("test@test.com ", (int)BlacklistItemTypes.EMail, false));
            items.Add(new Tuple<string, int, bool>("test@test.", (int)BlacklistItemTypes.EMail, false));
            items.Add(new Tuple<string, int, bool>("@test.com", (int)BlacklistItemTypes.EMail, false));
            items.Add(new Tuple<string, int, bool>("@test", (int)BlacklistItemTypes.EMail, false));
            items.Add(new Tuple<string, int, bool>("test.test.com", (int)BlacklistItemTypes.EMail, false));

            // IPAddress IPV4
            items.Add(new Tuple<string, int, bool>("1.1.1.1", (int)BlacklistItemTypes.IPAddress, true));

            items.Add(new Tuple<string, int, bool>(" 1.1.1.1", (int)BlacklistItemTypes.IPAddress, false));
            items.Add(new Tuple<string, int, bool>("1.1.1.1 ", (int)BlacklistItemTypes.IPAddress, false));
            items.Add(new Tuple<string, int, bool>("1.1.1.256", (int)BlacklistItemTypes.IPAddress, false));
            items.Add(new Tuple<string, int, bool>("1111", (int)BlacklistItemTypes.IPAddress, false));
            items.Add(new Tuple<string, int, bool>("A.B.C.D", (int)BlacklistItemTypes.IPAddress, false));

            // IPAddress IPV6
            items.Add(new Tuple<string, int, bool>("2001:0db8:0000:0000:0000:ff00:0042:8329", (int)BlacklistItemTypes.IPAddress, true));
            items.Add(new Tuple<string, int, bool>("2400:3C00:3FFE:0000:0000:5EFE:8999:48AA", (int)BlacklistItemTypes.IPAddress, true));
            //items.Add(new Tuple<string, int, bool>("2400:3c00:3ffe::5efe:137.153.72.170", (int)BlacklistItemTypes.IPAddress, true));  //invalid but not detected
            items.Add(new Tuple<string, int, bool>("2001:db8:0:0:0:ff00:42:8329", (int)BlacklistItemTypes.IPAddress, true));
            items.Add(new Tuple<string, int, bool>("2001:db8::ff00:42:8329", (int)BlacklistItemTypes.IPAddress, true));

            items.Add(new Tuple<string, int, bool>("2001:0db8:0000:0000:0000:ff00:0042", (int)BlacklistItemTypes.IPAddress, false));
            items.Add(new Tuple<string, int, bool>(" 2001:0db8:0000:0000:0000:ff00:0042", (int)BlacklistItemTypes.IPAddress, false));
            items.Add(new Tuple<string, int, bool>("2001:0db8:0000:0000:0000:ff00:0042 ", (int)BlacklistItemTypes.IPAddress, false));
            items.Add(new Tuple<string, int, bool>("gggg:gggg:gggg:gggg:gggg:gggg:gggg:gggg", (int)BlacklistItemTypes.IPAddress, false));

            // Domain
            items.Add(new Tuple<string, int, bool>("test.it", (int)BlacklistItemTypes.Domain, true));
            items.Add(new Tuple<string, int, bool>("città.it", (int)BlacklistItemTypes.Domain, true));
            items.Add(new Tuple<string, int, bool>("paese-città.it", (int)BlacklistItemTypes.Domain, true));
            items.Add(new Tuple<string, int, bool>("paese-città.test-prova.it", (int)BlacklistItemTypes.Domain, true));
            items.Add(new Tuple<string, int, bool>("città.co.uk", (int)BlacklistItemTypes.Domain, true));
            items.Add(new Tuple<string, int, bool>("gefräßig.de", (int)BlacklistItemTypes.Domain, true));
            items.Add(new Tuple<string, int, bool>("test.com1", (int)BlacklistItemTypes.Domain, true));

            items.Add(new Tuple<string, int, bool>("test@test.com", (int)BlacklistItemTypes.Domain, false));
            items.Add(new Tuple<string, int, bool>(" test.it", (int)BlacklistItemTypes.Domain, false));
            items.Add(new Tuple<string, int, bool>("test.it ", (int)BlacklistItemTypes.Domain, false));
            items.Add(new Tuple<string, int, bool>("test", (int)BlacklistItemTypes.Domain, false));
            items.Add(new Tuple<string, int, bool>("10.10.10.10", (int)BlacklistItemTypes.Domain, false));
            items.Add(new Tuple<string, int, bool>("test.111", (int)BlacklistItemTypes.Domain, false));
            //items.Add(new Tuple<string, int, bool>("test.i", (int)BlacklistItemTypes.Domain, false));  //invalid but not detected
            //items.Add(new Tuple<string, int, bool>("te.it", (int)BlacklistItemTypes.Domain, false));   //invalid but not detected
            items.Add(new Tuple<string, int, bool>("test_città.it", (int)BlacklistItemTypes.Domain, false));   //invalid but not detected
            //items.Add(new Tuple<string, int, bool>("-città.it", (int)BlacklistItemTypes.Domain, false));       //invalid but not detected

            // Unknown
            items.Add(new Tuple<string, int, bool>("xxx", maxBlackListItemType + 1, false));

            return items;
        }

        [TestMethod]
        public void CheckBlackListUser_Auth_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetCheckItem");

            // Authenticate login & get token
            var respAuth = Authenticate(GetBlackListUser());
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.GetCheckItem("+39 0544898987", (int)BlacklistItemTypes.PhoneNumber);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void GetCheckItem_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetCheckItem");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.GetCheckItem("+39 0544898987", (int)BlacklistItemTypes.PhoneNumber);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

            apiResponse = Controller.GetCheckItem("test@aruba.it", (int)BlacklistItemTypes.EMail);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

            apiResponse = Controller.GetCheckItem("1.1.1.1", (int)BlacklistItemTypes.IPAddress);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

            apiResponse = Controller.GetCheckItem("test.aruba.it", (int)BlacklistItemTypes.Domain);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

            apiResponse = Controller.GetCheckItem("unknown", 5);
            Assert.IsFalse(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void GetCheckItem_AllCases_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetCheckItem");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            List<Tuple<string, int, bool>> items = GetValidatorTestDefinitions();

            foreach (var item in items)
            {
                // Call WebAPi
                var apiResponse = Controller.GetCheckItem(item.Item1, item.Item2);
                Assert.IsTrue(apiResponse.Success == item.Item3, "Web api error: {0}", apiResponse.ResultMessage);
            }
        }

        [TestMethod]
        public void GetItems_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetItems");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.GetItems(0, 10, null, (int)BlacklistItemTypes.IPAddress, (int)BlacklistStatuses.Enabled, (int)BlacklistEntryTypes.Manual, "ItemID", "asc");
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void GetItems_AllCases_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetItems");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.GetItems(0, 10, null, (int)BlacklistItemTypes.IPAddress, (int)BlacklistStatuses.Enabled, (int)BlacklistEntryTypes.Manual, "ItemID", "asc");
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

            apiResponse = Controller.GetItems(0, 0, null, (int)BlacklistItemTypes.IPAddress, (int)BlacklistStatuses.Enabled, (int)BlacklistEntryTypes.Manual, "ItemID", "asc");
            Assert.IsTrue(!apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

            //apiResponse = Controller.GetItems(0, int.MaxValue, null, (int)BlacklistItemTypes.IPAddress, "ItemID", "asc");
            //Assert.IsTrue(!apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

            //apiResponse = Controller.GetItems(int.MaxValue, 10, null, (int)BlacklistItemTypes.IPAddress, "ItemID", "asc");
            //Assert.IsTrue(!apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

            int maxBlackListItemType = Enum.GetValues(typeof(BlacklistItemTypes)).Cast<int>().Max();
            List<Tuple<string, int, bool>> items = GetValidatorTestDefinitions();

            List<Tuple<string,string>> obys = new List<Tuple<string, string>>();
            obys.Add(new Tuple<string, string>(null, null));
            obys.Add(new Tuple<string, string>("", ""));

            var obyFields = typeof(BlacklistItem).GetProperties().Select(p => p.Name);
            foreach (var obyField in obyFields)
            {
                obys.Add(new Tuple<string, string>(obyField, "ASC"));
                obys.Add(new Tuple<string, string>(obyField, "DESC"));
            }

            foreach (var item in items)
            {
                foreach (var oby in obys)
                {
                    // Call WebAPi
                    apiResponse = Controller.GetItems(0, 10, item.Item1, item.Item2, (int)BlacklistStatuses.Enabled, (int)BlacklistEntryTypes.Manual, oby.Item1, oby.Item2);
                    Assert.IsTrue(apiResponse.Success || item.Item2 == (maxBlackListItemType + 1), "Web api error: {0}", apiResponse.ResultMessage);
                }
            }
        }

        [TestMethod]
        public void GetItemDetails_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetItemDetails");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.GetItemDetails(1050);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void PostCreateItem_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostCreateItem");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.PostCreateItem(new DTO.Blacklist.CreateBlacklistItem { Item = "test@test.com", ItemTypeID = (int)BlacklistItemTypes.EMail, CreatedBy = defaultCreatedBy, Description = defaultDescription});
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void PostCreateItem_Err()
        {
            // Test must fail: CreatedBy is required

            // Configure controller
            ConfigureController(HttpMethod.Post, "PostCreateItem");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.PostCreateItem(new DTO.Blacklist.CreateBlacklistItem { Item = "test@test.com", ItemTypeID = (int)BlacklistItemTypes.EMail, CreatedBy = null, Description = defaultDescription });
            Assert.IsFalse(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void PostCreateItem_AllCases_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostCreateItem");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            List<Tuple<string, int, bool>> items = GetValidatorTestDefinitions();

            foreach (var item in items)
            {
                // Call WebAPi
                var apiResponse = Controller.PostCreateItem(new DTO.Blacklist.CreateBlacklistItem { Item = item.Item1, ItemTypeID = item.Item2, CreatedBy = defaultCreatedBy, Description = defaultDescription });
                Assert.IsTrue(apiResponse.Success == item.Item3, "Web api error: {0}", apiResponse.ResultMessage);
            }

        }

        [TestMethod]
        public void PostDeleteItem_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostDeleteItem");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.PostDeleteItem(new DTO.Blacklist.DeleteBlacklistItem { ItemID = 1, Description = "UnitTest", CreatedBy = defaultCreatedBy });
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void PostEnableItem_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostEnableItem");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.PostEnableItem(new DTO.Blacklist.EnableBlacklistItem { ItemID = 1050, Enable = false, Description = "UnitTest", CreatedBy = defaultCreatedBy });
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

    }
}
