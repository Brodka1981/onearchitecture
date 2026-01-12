using Aruba.Business.DTO.Blacklist;
using Aruba.Workflow.ArubaWF.WFBlacklist;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using UnitTestWorkflow;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WF_Blacklist : UnitTest_Workflow_Base
    {
        private List<Tuple<string, int, bool>> GetValidatorTestDefinitions()
        {
            int maxBlackListItemType = Enum.GetValues(typeof(BlacklistItemTypes)).Cast<int>().Max();

            var items = new List<Tuple<string, int, bool>>();
            // PhoneNumber
            items.Add(new Tuple<string, int, bool>("+39 123456789", (int)BlacklistItemTypes.PhoneNumber, true));
            items.Add(new Tuple<string, int, bool>("+12345 12345678901234567890", (int)BlacklistItemTypes.PhoneNumber, true));

            // Email
            items.Add(new Tuple<string, int, bool>("test@test.com", (int)BlacklistItemTypes.EMail, true));

            // IPAddress IPV4
            items.Add(new Tuple<string, int, bool>("1.1.1.1", (int)BlacklistItemTypes.IPAddress, true));

            // IPAddress IPV6
            items.Add(new Tuple<string, int, bool>("2001:0db8:0000:0000:0000:ff00:0042:8329", (int)BlacklistItemTypes.IPAddress, true));
            items.Add(new Tuple<string, int, bool>("2400:3C00:3FFE:0000:0000:5EFE:8999:48AA", (int)BlacklistItemTypes.IPAddress, true));
            //items.Add(new Tuple<string, int, bool>("2400:3c00:3ffe::5efe:137.153.72.170", (int)BlacklistItemTypes.IPAddress, true));
            items.Add(new Tuple<string, int, bool>("2001:db8:0:0:0:ff00:42:8329", (int)BlacklistItemTypes.IPAddress, true));
            items.Add(new Tuple<string, int, bool>("2001:db8::ff00:42:8329", (int)BlacklistItemTypes.IPAddress, true));

            // Domain
            items.Add(new Tuple<string, int, bool>("test.it", (int)BlacklistItemTypes.Domain, true));
            items.Add(new Tuple<string, int, bool>("città.it", (int)BlacklistItemTypes.Domain, true));
            items.Add(new Tuple<string, int, bool>("paese-città.it", (int)BlacklistItemTypes.Domain, true));
            items.Add(new Tuple<string, int, bool>("paese-città.test-prova.it", (int)BlacklistItemTypes.Domain, true));
            items.Add(new Tuple<string, int, bool>("città.co.uk", (int)BlacklistItemTypes.Domain, true));
            items.Add(new Tuple<string, int, bool>("gefräßig.de", (int)BlacklistItemTypes.Domain, true));

            // Unknown
            //items.Add(new Tuple<string, int, bool>("xxx", maxBlackListItemType + 1, false));

            return items;
        }

        [TestMethod]
        public void PostCreateItem()
        {
            string phonePrefix = new Random().Next(1, 99).ToString();
            string phoneNumber = new Random().Next(1000000, 9999999).ToString();
            string item = string.Format("+{0} {1}", phonePrefix, phoneNumber);
            var postCreateItemInternal = new CreateBlacklistItemInternal { Item = item, ItemTypeID = 1, CreatedBy = "UnitTest", Description = "Unit test" };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(postCreateItemInternal);

            // Instantiate workflow 
            var workflow = new WFCreateBlacklistItem(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            var result = workflow.Result;

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void PostCreateItem_ERR()
        {
            //Error: CreatedBy must be specified
            var postCreateItemInternal = new CreateBlacklistItemInternal { Item = "+39 123456", ItemTypeID = 1, CreatedBy = null, Description = "" };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(postCreateItemInternal);

            // Instantiate workflow 
            var workflow = new WFCreateBlacklistItem(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            var result = workflow.Result;

            // Test result
            Assert.IsFalse(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void PostCreateItem_AllCases()
        {
            List<Tuple<string, int, bool>> items = GetValidatorTestDefinitions();

            foreach (var item in items)
            {
                var postCreateItemInternal = new CreateBlacklistItemInternal { Item = item.Item1, ItemTypeID = item.Item2, CreatedBy = "UnitTest", Description = "Unit test" };

                // Incapsulate parameter in MessageBrokerRequest
                var messageBrokerRequest = GetMessageBrokerRequest(postCreateItemInternal);

                // Instantiate workflow 
                var workflow = new WFCreateBlacklistItem(messageBrokerRequest);

                // Run workflow
                workflow.Run();

                var result = workflow.Result;

                // Test result
                Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
            }
        }

        [TestMethod]
        public void PostDeleteItem()
        {
            var postDeleteItemInternal = new DeleteBlacklistItemInternal { ItemID = 1050, Description = "UnitTest", CreatedBy = "UnitTest" };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(postDeleteItemInternal);

            // Instantiate workflow 
            var workflow = new WFDeleteBlacklistItem(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            var result = workflow.Result;

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void PostEnableItem()
        {
            var postEnableItemInternal = new EnableBlacklistItemInternal { ItemID = 1050, Enable = false, Description = "UnitTest", CreatedBy = "UnitTest" };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(postEnableItemInternal);

            // Instantiate workflow 
            var workflow = new WFEnableBlacklistItem(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            var result = workflow.Result;

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void EnqueueBlacklistImportOperation()
        {
            //var url = "http://monitor01.computing.cloud.it/summary2/free_sms.php?json";
            var url = "http://localhost:80/free_sms.php.json";
            //var url = "http://localhost:80/free_sms.php.simple.json";

            var messageBrokerRequest = GetMessageBrokerRequest(new EnqueueBlacklistImportOperationInternal { ServiceUrl = url, ServiceUser = "UnitTest" });

            var workflow = new WFEnqueueBlacklistImportOperation(messageBrokerRequest);

            workflow.Run();

            var result = workflow.Result;

            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());

        }

        [TestMethod]
        public void ImportBlacklistItems()
        {
            //var url = "http://monitor01.computing.cloud.it/summary2/free_sms.php?json";
            var url = "http://localhost:80/free_sms.php.json";
            //var url = "http://localhost:80/free_sms.php.simple.json";

            var messageBrokerRequest = GetMessageBrokerRequest(new ImportGetBlacklistItemsInternal { OperationID = 1, ServiceUrl = url, ServiceUser = "UnitTest" });

            var workflow = new WFImportBlacklistItems(messageBrokerRequest);

            workflow.Run();

            var result = workflow.Result;

            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());

        }
    }
}
