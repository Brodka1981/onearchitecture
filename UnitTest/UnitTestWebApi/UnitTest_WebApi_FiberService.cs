using Aruba;
using Aruba.Business.DTO;
using Aruba.Business.ReadModel.Enums;
using Aruba.WebApi.Connectivity.Controllers.FiberService;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Net.Http;
using DTO = Aruba.Business.DTO;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_FiberService : UnitTest_WebApi_Base<FiberServiceController>
    {
        [TestMethod]
        public void Test_GetOrders_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetOrders");

            DefaultUserAuthData.Login = "admin-intranet@aruba.it";
            DefaultUserAuthData.Password = "123Aruba";
            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var filterParameters = new FiberOrderFilterParameters
            {
                ContactLastName = "ZTest"
            };

            // Call WebAPi
            var apiResponse = Controller.GetOrders(filterParameters);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetWorkOrders_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetWorkOrders");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var filterParameters = new FiberServiceWorkOrderFilterParameters
            {
                OrderCodeOLO = "ARU_87069111",
                //ServiceId = 2158074,
                WorkOrderType = DTO.Enums.FiberServiceWorkOrderType.Activation,
                SortBy = "FiberServiceWorkOrderId",
                SortMode = "ASC",
                CurrentPage = 1,
                PageSize = 10
            };

            // Call WebAPi
            var apiResponse = Controller.GetWorkOrders(filterParameters);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetCurrentActivationWorkOrder_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetCurrentActivationWorkOrder");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            int serviceId = 2158061;

            // Call WebAPi
            var apiResponse = Controller.GetActiveWorkOrder(serviceId, DTO.Enums.FiberServiceWorkOrderType.Activation);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetOperations_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetOperations");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var filterParameters = new FiberServiceOperationFilterParameters
            {
                OrderCodeOLO = "ARU_87069111",
                //ServiceId = 2157955,
                //WorkOrderId = 35,
                EventType = DTO.Enums.FiberServiceEventType.UnknownStatusUpdateEvent,
                SortBy = "RequestDateUtc",
                SortMode = "DESC",
                CurrentPage = 1,
                PageSize = 10
            };

            // Call WebAPi
            var apiResponse = Controller.GetOperations(filterParameters);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetOperationPaylods_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetOperationPaylods");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            int operationId = 490;

            // Call WebAPi
            var apiResponse = Controller.GetOperationPayloads(operationId);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetService_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetService");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            int? serviceId = 2213470;
            int? orderId = null;

            // Call WebAPi
            var apiResponse = Controller.GetService(serviceId, orderId);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
            Assert.IsTrue(!string.IsNullOrEmpty(apiResponse.Body.ProviderCode));
            Assert.IsTrue(!string.IsNullOrEmpty(apiResponse.Body.ConnectionTypeCode));
        }

        [TestMethod]
        public void Test_GetAutoRenewInfo_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetAutoRenewInfo");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            int serviceId = 2211417;

            // Call WebAPi
            var apiResponse = Controller.GetAutoRenewInfo(serviceId);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetRenewInfo_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetRenewInfo");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            int serviceId = 2211417;

            // Call WebAPi
            var apiResponse = Controller.GetRenewInfo(serviceId);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetBillingData_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetBillingData");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.GetBillingData(2213638);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_StartNewActivation_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "StartNewActivation");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var request = new StartFiberActivationRequest
            {
                ServiceId = 2158224,
                Operator = "WebApi_UTUser",
                NewActivationData = new StartFiberActivationRequestActivationData
                {
                    ActivationAppointmentDay = DateTime.Now.AddDays(20),
                    ActivationBuildingId = "09_050_050026_8000066229_1"
                },
                NewContactData = new StartFiberActivationRequestContactData
                {
                    FirstName = "MPTest",
                    LastName = "MPTest",
                    PhoneNumber = "+39321321321",
                    PhoneCountryCode = "IT"
                }
            };

            // Call WebAPi
            var apiResponse = Controller.StartNewActivation(request);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_ResumeActivation_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "ResumeActivation");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var request = new ResumeFiberActivationRequest
            {
                ServiceId = 2158224,
                Operator = "WebApi_UTUser"
            };

            // Call WebAPi
            var apiResponse = Controller.ResumeActivation(request);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_CancelActivation_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "CancelActivation");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var request = new CancelFiberActivationRequest
            {
                ServiceId = 2158224,
                Operator = "WebApi_UTUser"
            };

            // Call WebAPi
            var apiResponse = Controller.CancelActivation(request);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_ChangeActivationAppointmentDate_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "ChangeActivationAppointmentDate");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var request = new ChangeFiberActivationAppointmentDateRequest
            {
                ServiceId = 2158224,
                NewActivationAppointmentDate = DateTime.Now.AddDays(20),
                Operator = "WebApi_UTUser"
            };

            // Call WebAPi
            var apiResponse = Controller.ChangeActivationAppointmentDate(request);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_StartModification_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "StartModification");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var request = new StartFiberModificationRequest
            {
                ServiceId = 123456
            };

            // Call WebAPi
            var apiResponse = Controller.StartModification(request);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_StartDeactivation_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "StartDeactivation");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var request = new StartFiberDeactivationRequest
            {
                ServiceId = 123456
            };

            // Call WebAPi
            var apiResponse = Controller.StartDeactivation(request);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_StartSuspension_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "StartSuspension");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var request = new SuspendFiberServiceRequest
            {
                ServiceId = 123456,
                IsAutomaticOperation = false,
                Operator = "unit.test",
                Note = "Some test note (StartSuspension)."
            };

            // Call WebAPi
            var apiResponse = Controller.StartSuspension(request);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_ResumeSuspension_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "ResumeSuspension");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var request = new ResumeFiberServiceRequest
            {
                ServiceId = 123456,
                IsAutomaticOperation = false,
                Operator = "unit.test",
                Note = "Some test note (ResumeSuspension)."
            };

            // Call WebAPi
            var apiResponse = Controller.ResumeSuspension(request);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetFiberServicesInActivation_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetFiberServicesInActivation");
            DefaultUserAuthData.Login = "admin-intranet@aruba.it";
            DefaultUserAuthData.Password = "123Aruba";
            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var filterParameters = new FiberServiceInActivationFilterParameters
            {
                ConnectivityServiceStatusIds = null,
                InternalStatusIds = "1",
                IsActivationAppointmentDateConfirmed = true,
                SortBy = "activationAppointmentDate",
                SortMode = "desc",
                CurrentPage = 1,
                PageSize = 20
            };

            // Call WebAPi
            var apiResponse = Controller.GetFiberServicesInActivation(filterParameters);
            foreach (var item in apiResponse.Body.FiberServices)
            {
                System.Diagnostics.Debug.Write(item.OrderId + " ");
                System.Diagnostics.Debug.WriteLine(item.ActivationAppointmentDate.ToString());

            }
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_SendActivationEmail_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "SendActivationEmail");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var request = new SendFiberActivationEmailRequest
            {
                ServiceId = 2158224,
                Operator = "WebApi_UTUser"
            };

            // Call WebAPi
            var apiResponse = Controller.SendActivationEmail(request);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_RequestStaticIpv4Activation_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "RequestStaticIpv4Activation");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var request = new FiberStaticIpv4ActivationRequest
            {
                ServiceId = 2158224,
                Operator = "WebApi_UTUser"
            };

            // Call WebAPi
            var apiResponse = Controller.RequestStaticIpv4Activation(request);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_RequestStaticIpv4Deactivation_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "RequestStaticIpv4Deactivation");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var request = new FiberStaticIpv4DeactivationRequest
            {
                ServiceId = 2158224,
                Operator = "WebApi_UTUser"
            };

            // Call WebAPi
            var apiResponse = Controller.RequestStaticIpv4Deactivation(request);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_RequestStaticIpv6Activation_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "RequestStaticIpv6Activation");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var request = new FiberStaticIpv6ActivationRequest
            {
                ServiceId = 2158224,
                Operator = "WebApi_UTUser"
            };

            // Call WebAPi
            var apiResponse = Controller.RequestStaticIpv6Activation(request);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_RequestStaticIpv6Deactivation_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "RequestStaticIpv6Deactivation");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var request = new FiberStaticIpv6DeactivationRequest
            {
                ServiceId = 2158224,
                Operator = "WebApi_UTUser"
            };

            // Call WebAPi
            var apiResponse = Controller.RequestStaticIpv6Deactivation(request);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetFiberServiceAvailableActivationProblem_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetFiberServiceAvailableActivationProblem");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.GetFiberServiceAvailableActivationProblem();

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }


        [TestMethod]
        public void Test_GetStopGoSummary_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, nameof(Controller.GetStopGoSummary));

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            int serviceId = 2158057;
            var apiResponse = Controller.GetStopGoSummary(serviceId);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetVoiceSummary_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, nameof(Controller.GetFiberServiceVoiceSummary));

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            int serviceId = 2214019;
            var apiResponse = Controller.GetFiberServiceVoiceSummary(serviceId);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetStopGoSummary_ErrorServiceIdNotValid()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, nameof(Controller.GetStopGoSummary));

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            int serviceId = 0;
            var apiResponse = Controller.GetStopGoSummary(serviceId);

            Assert.IsFalse(apiResponse.Success);
            Assert.IsTrue(apiResponse.ResultCode == MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_SERVICENOTSPECIFIED.Code);
        }

        [TestMethod]
        public void Test_GetStopGoSummary_ErrorServiceIdNotPresentInFiberService()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, nameof(Controller.GetStopGoSummary));

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            int serviceId = 36;
            var apiResponse = Controller.GetStopGoSummary(serviceId);

            Assert.IsFalse(apiResponse.Success);
            Assert.IsTrue(apiResponse.ResultCode == MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_SERVICENOTEXIST.Code);
        }

        [TestMethod]
        public void Test_ProgrammStopGo_ErrorServiceIdNotValid()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, nameof(Controller.ProgramStopGo));

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var request = new FiberServiceStopGoRequest
            {
                ServiceId = 0,
                StartDate = DateTime.Now,
                StopDate = DateTime.Now
            };
            var apiResponse = Controller.ProgramStopGo(request);

            Assert.IsFalse(apiResponse.Success);
            Assert.IsTrue(apiResponse.ResultCode == MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_SERVICENOTSPECIFIED.Code);
        }

        [TestMethod]
        public void Test_ProgrammStopGo_ErrorStartDateNotValid()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, nameof(Controller.ProgramStopGo));

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var request = new FiberServiceStopGoRequest
            {
                ServiceId = 36,
                StartDate = DateTime.Now,
                StopDate = DateTime.Now
            };
            var apiResponse = Controller.ProgramStopGo(request);

            Assert.IsFalse(apiResponse.Success);
            Assert.IsTrue(apiResponse.ResultCode == MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_PROGRAMMSTOPGO_STARTDATENOTVALID.Code);
        }

        [TestMethod]
        public void Test_ProgrammStopGo_ErrorEndDateNotValid()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, nameof(Controller.ProgramStopGo));

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var request = new FiberServiceStopGoRequest
            {
                ServiceId = 36,
                StartDate = DateTime.Now.AddDays(1),
                StopDate = DateTime.Now
            };
            var apiResponse = Controller.ProgramStopGo(request);

            Assert.IsFalse(apiResponse.Success);
            Assert.IsTrue(apiResponse.ResultCode == MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_PROGRAMMSTOPGO_ENDDATENOTVALID.Code);
        }

        [TestMethod]
        public void Test_ProgrammStopGo_ErrorServiceIdNotPresentInFiberService()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, nameof(Controller.ProgramStopGo));

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var request = new FiberServiceStopGoRequest
            {
                ServiceId = 36,
                StartDate = DateTime.Now.AddDays(1),
                StopDate = DateTime.Now.AddDays(2)
            };
            var apiResponse = Controller.ProgramStopGo(request);

            Assert.IsFalse(apiResponse.Success);
            Assert.IsTrue(apiResponse.ResultCode == MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_SERVICENOTEXIST.Code);
        }

        [TestMethod]
        public void Test_ProgrammStopGo_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, nameof(Controller.ProgramStopGo));

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var request = new FiberServiceStopGoRequest
            {
                ServiceId = 2213997,
                StartDate = DateTime.Now.AddDays(1),
                StopDate = DateTime.Now.AddDays(1)
            };
            var apiResponse = Controller.ProgramStopGo(request);

            Assert.IsTrue(apiResponse.Success);
            Assert.IsTrue(apiResponse.Body != null);
        }

        [TestMethod]
        public void Test_CancellStopGo_ErrorServiceIdNotValid()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, nameof(Controller.DeleteStopGo));

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.DeleteStopGo(0);

            Assert.IsFalse(apiResponse.Success);
            Assert.IsTrue(apiResponse.ResultCode == MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_STOPGONOTSPECIFIED.Code);
        }

        [TestMethod]
        public void Test_GetStopGoBilled_OK()
        {
            ConfigureController(HttpMethod.Get, nameof(Controller.GetStopGoBilled));

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            int serviceId = 2214019;
            var apiResponse = Controller.GetStopGoBilled(serviceId);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
            Assert.IsTrue(apiResponse.Body != null);
        }

        [TestMethod]
        public void Test_GetStopGoBilled_ErrorServiceIdNotValid()
        {
            ConfigureController(HttpMethod.Get, nameof(Controller.GetStopGoBilled));

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            int serviceId = 0;
            var apiResponse = Controller.GetStopGoBilled(serviceId);

            Assert.IsFalse(apiResponse.Success);
            Assert.IsTrue(apiResponse.ResultCode == MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_SERVICENOTSPECIFIED.Code);
        }


        [TestMethod]
        public void Test_GetStopGoBilled_ErrorServiceNotExist()
        {
            ConfigureController(HttpMethod.Get, nameof(Controller.GetStopGoBilled));

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            int serviceId = 36;
            var apiResponse = Controller.GetStopGoBilled(serviceId);

            Assert.IsFalse(apiResponse.Success);
            Assert.IsTrue(apiResponse.ResultCode == MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_SERVICENOTEXIST.Code);
        }

        [TestMethod]
        public void Test_GetStopGoSummary_ErrorServiceIdNotValidContract()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, nameof(Controller.GetStopGoSummary));

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            int serviceId = 2214019;
            var apiResponse = Controller.GetStopGoSummary(serviceId);

            Assert.IsFalse(apiResponse.Success);
            Assert.IsTrue(apiResponse.ResultCode == MessageCodesConnectivity.ERR_CONNECTIVITY_CONTRACT_NOTVALID.Code);
        }

        [TestMethod]
        public void Test_GetFiberServiceVoiceSummary_ErrorServiceIdNotValid()
        {
            ConfigureController(HttpMethod.Get, nameof(Controller.GetFiberServiceVoiceSummary));

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            int serviceId = 0;
            var apiResponse = Controller.GetFiberServiceVoiceSummary(serviceId);

            Assert.IsFalse(apiResponse.Success);
            Assert.IsTrue(apiResponse.ResultCode == MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_SERVICENOTSPECIFIED.Code);
        }

        [TestMethod]
        public void Test_GetFiberServiceVoiceCallHistory_Ok()
        {
            ConfigureController(HttpMethod.Get, nameof(Controller.GetFiberServiceVoiceCallHistory));

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            int serviceId = 2213997;
            var apiResponse = Controller.GetFiberServiceVoiceCallHistory(serviceId, VoicePeriodType.Last7Days);

            Assert.IsFalse(apiResponse.Success);
            Assert.IsTrue(apiResponse.ResultCode == MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_SERVICENOTSPECIFIED.Code);
        }


        [TestMethod]
        public void Test_GetFiberServiceVoiceSummary_Ok()
        {
            ConfigureController(HttpMethod.Get, nameof(Controller.GetFiberServiceVoiceSummary));

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            int serviceId = 2214019;
            var apiResponse = Controller.GetFiberServiceVoiceSummary(serviceId);

            Assert.IsTrue(apiResponse.Success);
            Assert.IsTrue(apiResponse.Body != null);
            Assert.IsTrue(!string.IsNullOrEmpty(apiResponse.Body.VoiceService.PhoneNumber));
            Assert.IsTrue(!string.IsNullOrEmpty(apiResponse.Body.VoiceService.Password.GetClearTextValue()));
            Assert.IsTrue(apiResponse.Body.VoiceService.VoiceId > 0);

        }

        [TestMethod]
        public void Test_GetFiberServiceAdditionalServices_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetFiberServiceAdditionalServices");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            int serviceId = 123456;

            // Call WebAPi
            var apiResponse = Controller.GetFiberServiceAdditionalServices(serviceId);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetCustomOrderProductsInfo_Ok()
        {
            ConfigureController(HttpMethod.Get, nameof(Controller.GetCustomOrderProductsInfo));

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            int serviceId = 2213997;
            var apiResponse = Controller.GetCustomOrderProductsInfo(serviceId);

            Assert.IsFalse(apiResponse.Success);
        }

        [TestMethod]
        public void Test_GetServiceOrders_Ok()
        {
            ConfigureController(HttpMethod.Get, nameof(Controller.GetServiceOrders));

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            int serviceId = 2213997;
            var apiResponse = Controller.GetServiceOrders(serviceId);

            Assert.IsFalse(apiResponse.Success);
        }

        [TestMethod]
        public void GetFiberServiceMiseVoucherInfo_OK()
        {
            ConfigureController(HttpMethod.Get, nameof(Controller.GetFiberServiceMiseVoucherInfo));

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            int serviceId = 2217312;
            var apiResponse = Controller.GetFiberServiceMiseVoucherInfo(serviceId);

            Assert.IsFalse(apiResponse.Success);
        }

        [TestMethod]
        public void GetTechnicalInfo_OK()
        {
            ConfigureController(HttpMethod.Get, nameof(Controller.GetTechnicalInfo));

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            int serviceId = 2217312;
            var apiResponse = Controller.GetTechnicalInfo(serviceId);

            Assert.IsFalse(apiResponse.Success);
        }

        [TestMethod]
        public void Test_SetAutoDisabling_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "SetAutoDisabling");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var request = new SetFiberAutoDisablingRequest
            {
                ServiceId = 2218420,
                IsAutoSuspensionEnabled = true,
                IsAutoDeactivationEnabled = null
                //AutoDeactivationEnabled = true
            };

            // Call WebAPi
            var apiResponse = Controller.SetAutoDisabling(request);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetFiberServiceRouterInfo_OK()
        {
            ConfigureController(HttpMethod.Get, nameof(Controller.GetFiberServiceRouterInfo));

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            int serviceId = 2221196;
            var apiResponse = Controller.GetFiberServiceRouterInfo(serviceId);
        }

        [TestMethod]
        public void Test_GetIpProvisioningState_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, nameof(Controller.GetIpProvisioningState));

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            int serviceId = 2219298;
            var apiResponse = Controller.GetIpProvisioningState(serviceId);
        }

        [TestMethod]
        public void Test_ChangeCgnatMode_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, nameof(Controller.ChangeCgnatMode));

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var request = new ChangeFiberCgnatModeRequest
            {
                ServiceId = 2219298,
                Enable = true,
                Note = "Some note (UT)",
                Operator = "WebApi_UTUser"
            };

            // Call WebAPi
            var apiResponse = Controller.ChangeCgnatMode(request);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_RequestVoiceMultiChannelActivation_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "RequestVoiceMultiChannelActivation");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var request = new FiberServiceVoiceMultiChannelActivationRequest
            {
                ServiceId = 123456
            };

            // Call WebAPi
            var apiResponse = Controller.RequestVoiceMultiChannelActivation(request);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_RequestVoiceMultiChannelDeactivation_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "RequestVoiceMultiChannelDeactivation");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var request = new FiberServiceVoiceMultiChannelDeactivationRequest
            {
                ServiceId = 123456
            };

            // Call WebAPi
            var apiResponse = Controller.RequestVoiceMultiChannelDeactivation(request);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_SetDeactivationReason_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "SetDeactivationReason");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var request = new SetFiberDeactivationReasonRequest
            {
                ServiceId = 2218420,
                Reason = DTO.Enums.FiberServiceDeactivationReason.Unpaid
            };

            // Call WebAPi
            var apiResponse = Controller.SetDeactivationReason(request);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
    }
}