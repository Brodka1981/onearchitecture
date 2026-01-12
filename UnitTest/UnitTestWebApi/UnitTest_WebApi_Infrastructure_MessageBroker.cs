using Aruba.Business.Infrastructure.Model.Common;
using Aruba.Business.Infrastructure.Model.ReadModel.MessageBroker;
using Aruba.Workflow.WebApi.Controllers.MessageBroker;
using Aruba.Workflow.WebApi.Entities;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using DTO = Aruba.Business.DTO;
using DTO_INFRASTRUCTURE = Aruba.Business.Infrastructure.Model.DTO.MessageBroker;
using Aruba.Interfaces.Common;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_Infrastructure_MessageBroker : UnitTest_WebApi_Base<MessageBrokerController>
    {
        private DTO.UserAuthData GetInfrastructureAdminUser()
        {
            return new DTO.UserAuthData()
            {
                Login = "admin-infrastructure@aruba.it",
                Password = "123456Ab",
                CompanyCode = "ARUBA",
                RequiredBrandCodes = DefaultRequiredBrandCodes,
                RequiredSubjectTypes = DefaultRequiredSubjectTypes,
                RequiredRoles = DefaultRequiredRoles,
            };
        }


        private List<Tuple<DTO_INFRASTRUCTURE.PutConfigQueue, bool>> GetConfigQueuesTestDefinitions()
        {
            // Tuple: <DTO_INFRASTRUCTURE.UpdateConfigQueue, Success>
            var items = new List<Tuple<DTO_INFRASTRUCTURE.PutConfigQueue, bool>>();

            Random r = new Random();

            items.Add(new Tuple<DTO_INFRASTRUCTURE.PutConfigQueue, bool>(null, false));

            items.Add(new Tuple<DTO_INFRASTRUCTURE.PutConfigQueue, bool>(new DTO_INFRASTRUCTURE.PutConfigQueue
            {
                Name = null,
                ConsumerInstances = r.Next(100)
            }, false));

            items.Add(new Tuple<DTO_INFRASTRUCTURE.PutConfigQueue, bool>(new DTO_INFRASTRUCTURE.PutConfigQueue
            {
                Name = " ",
                ConsumerInstances = r.Next(100)
            }, false));

            items.Add(new Tuple<DTO_INFRASTRUCTURE.PutConfigQueue, bool>(new DTO_INFRASTRUCTURE.PutConfigQueue
            {
                Name = "Test",
                ConsumerInstances = r.Next(100)
            }, true));

            items.Add(new Tuple<DTO_INFRASTRUCTURE.PutConfigQueue, bool>(new DTO_INFRASTRUCTURE.PutConfigQueue
            {
                Name = "Test",
                ConsumerInstances = 0
            }, true));

            items.Add(new Tuple<DTO_INFRASTRUCTURE.PutConfigQueue, bool>(new DTO_INFRASTRUCTURE.PutConfigQueue
            {
                Name = "Test",
                ConsumerInstances = -1
            }, false));

            return items;
        }

        private List<Tuple<DTO_INFRASTRUCTURE.PutScheduler, bool>> GetSchedulerTestDefinitions()
        {
            // Tuple: <DTO_INFRASTRUCTURE.UpdateScheduler, Success>
            var items = new List<Tuple<DTO_INFRASTRUCTURE.PutScheduler, bool>>();

            Random r = new Random();

            items.Add(new Tuple<DTO_INFRASTRUCTURE.PutScheduler, bool>(new DTO_INFRASTRUCTURE.PutScheduler
            {
                SchedulerID = -1,
                Enabled = true,
                InitialDate = null,
                NextDate = DateTime.Now.AddHours(2),
                NextQuantity = r.Next(100),
                UM = null
            }, false));

            items.Add(new Tuple<DTO_INFRASTRUCTURE.PutScheduler, bool>(new DTO_INFRASTRUCTURE.PutScheduler
            {
                SchedulerID = 4,
                Enabled = true,
                InitialDate = null,
                NextDate = DateTime.Now.AddHours(2),
                NextQuantity = -1,
                UM = null
            }, false));

            items.Add(new Tuple<DTO_INFRASTRUCTURE.PutScheduler, bool>(new DTO_INFRASTRUCTURE.PutScheduler
            {
                SchedulerID = 4, //Test
                Enabled = true,
                InitialDate = null,
                NextDate = DateTime.Now.AddHours(2),
                NextQuantity = r.Next(100),
                UM = SchedulerUmTypes.MM
            }, true));

            return items;
        }


        private List<Tuple<string, string>> GetOrderingTuples(Type type)
        {
            List<Tuple<string, string>> obys = new List<Tuple<string, string>>();
            obys.Add(new Tuple<string, string>(null, null));
            obys.Add(new Tuple<string, string>("", ""));

            var obyFields = type.GetProperties().Select(p => p.Name);
            foreach (var obyField in obyFields)
            {
                obys.Add(new Tuple<string, string>(obyField, "ASC"));
                obys.Add(new Tuple<string, string>(obyField, "DESC"));
            }
            return obys;
        }


        [TestMethod]
        public void CheckInfrastructureAdminUser_Auth_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetConfigQueues");

            // Authenticate login & get token
            var respAuth = Authenticate(GetInfrastructureAdminUser());
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.GetConfigQueues(0, 10, "test", true, "QueueName", "asc");
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }


        [TestMethod]
        public void GetConfigQueues_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetConfigQueues");

            // Authenticate login & get token
            var respAuth = Authenticate(GetInfrastructureAdminUser());
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            Tuple<string, bool, bool> test = new Tuple<string, bool, bool>("async", true, true);

            ApiResponse<PaginatedResult<ConfigQueue>> apiResponse;
            foreach (var oby in GetOrderingTuples(typeof (ConfigQueue)))
            {
                // Call WebAPi
                apiResponse = Controller.GetConfigQueues(0, 10, test.Item1, test.Item2, oby.Item1, oby.Item2);
                Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
            }
        }

        [TestMethod]
        public void GetSchedulers_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetSchedulers");

            // Authenticate login & get token
            var respAuth = Authenticate(GetInfrastructureAdminUser());
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            Tuple<int, string, bool, bool> test = new Tuple<int, string, bool, bool>(4, "test", false, true);

            ApiResponse<PaginatedResult<Scheduler>> apiResponse;
            foreach (var oby in GetOrderingTuples(typeof (Scheduler)))
            {
                // Call WebAPi
                apiResponse = Controller.GetSchedulers(0, 10, test.Item1, test.Item2, test.Item3, oby.Item1, oby.Item2);
                Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
            }
        }

        [TestMethod]
        public void GetMessageQueueExecStats_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetMessageQueueExecStats");

            // Authenticate login & get token
            var respAuth = Authenticate(GetInfrastructureAdminUser());
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            ApiResponse<PaginatedResult<MessageQueueExecStat>> apiResponse;
            foreach (var oby in GetOrderingTuples(typeof (MessageQueueExecStat)))
            {
                // Call WebAPi
                apiResponse = Controller.GetMessageQueueExecStats(1, 10, 60, oby.Item1, oby.Item2);
                Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
                Assert.IsTrue(apiResponse.Body != null && apiResponse.Body.TotalItems > 0, "Web api error: {0}", apiResponse.ResultMessage);
            }
        }

        [TestMethod]
        public void GetReloadConfigCache_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetReloadConfigCache");

            // Authenticate login & get token
            var respAuth = Authenticate(GetInfrastructureAdminUser());
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            ApiResponse<ReloadConfigCache> apiResponse;

            // Call WebAPi
            apiResponse = Controller.GetReloadConfigCache();
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
            Assert.IsTrue(apiResponse.Body != null, "Web api error: {0}", apiResponse.ResultMessage);

        }

        [TestMethod]
        public void PutConfigQueue_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PutConfigQueue");

            // Authenticate login & get token
            var respAuth = Authenticate(GetInfrastructureAdminUser());
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            List<Tuple<DTO_INFRASTRUCTURE.PutConfigQueue, bool>> items = GetConfigQueuesTestDefinitions();

            ApiResponse apiResponse;
            foreach (var item in items)
            {
                apiResponse = Controller.PutConfigQueue(item.Item1);
                Assert.IsTrue(apiResponse.Success == item.Item2, "Web api error: {0}", apiResponse.ResultMessage);
            }
        }

        [TestMethod]
        public void PutScheduler_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PutScheduler");

            // Authenticate login & get token
            var respAuth = Authenticate(GetInfrastructureAdminUser());
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            List<Tuple<DTO_INFRASTRUCTURE.PutScheduler, bool>> items = GetSchedulerTestDefinitions();

            ApiResponse apiResponse;
            foreach (var item in items)
            {
                apiResponse = Controller.PutScheduler(item.Item1);
                Assert.IsTrue(apiResponse.Success == item.Item2, "Web api error: {0}", apiResponse.ResultMessage);
            }
        }

        [TestMethod]
        public void PutReloadConfigCacheUpdate_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PutReloadConfigCacheUpdate");

            // Authenticate login & get token
            var respAuth = Authenticate(GetInfrastructureAdminUser());
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            ApiResponse apiResponse = Controller.PutReloadConfigCacheUpdate();
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void GetSlowMessageQueues_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetSlowMessageQueues");

            // Authenticate login & get token
            var respAuth = Authenticate(GetInfrastructureAdminUser());
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.GetSlowMessageQueues(1, 10, 5, 0, 0);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);         
        }

        [TestMethod]
        public void GetSlowMessageQueues_Fail()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetSlowMessageQueues");

            // Authenticate login & get token
            var respAuth = Authenticate(GetInfrastructureAdminUser());
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var responses = new[]
            {
                Controller.GetSlowMessageQueues(1, 10, 0, 0, 0),
                Controller.GetSlowMessageQueues(1, 10, 5, -1, 0),
                Controller.GetSlowMessageQueues(1, 10, 5, 0, -1)
            };
            var responsesSuccess = responses.Select(r => r.Success);
            Assert.IsTrue(responsesSuccess.All(status => status == false), "Not all responses are unsuccessful");

            Assert.IsTrue(responses[0].ResultCode == "VLD_MSGBROKER_INVALID_HOUR", "Hours <= 0 must return VLD_MSGBROKER_INVALID_HOUR message code");
            Assert.IsTrue(responses[1].ResultCode == "VLD_MSGBROKER_INVALID_MAX_SEC", "MaxSec < 0 must return VLD_MSGBROKER_INVALID_MAX_SEC message code");
            Assert.IsTrue(responses[2].ResultCode == "VLD_MSGBROKER_INVALID_MAX_ASYNC_SEC", "MaxAsyncSec < 0 must return VLD_MSGBROKER_INVALID_MAX_ASYNC_SEC message code");
        }

        [TestMethod]
        public void GetFailedMessageQueues_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetFailedMessageQueues");

            // Authenticate login & get token
            var respAuth = Authenticate(GetInfrastructureAdminUser());
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.GetFailedMessageQueues(1, 10, 5);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
    }
}