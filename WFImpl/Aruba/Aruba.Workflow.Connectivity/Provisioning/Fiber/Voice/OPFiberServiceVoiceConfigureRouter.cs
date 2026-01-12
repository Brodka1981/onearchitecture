using Aruba.Interfaces.Connectivity.MessageNet;
using Aruba.Interfaces.ReadModel;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Linq;
using Acs = Aruba.Interfaces.Connectivity.Acs;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Interfaces.Common;

namespace Aruba.Workflow.Connectivity
{
    public class OPFiberServiceVoiceConfigureRouter : OperationBase<DTO.FiberServiceVoiceConfigureRouterRequest, ReadModel.FiberServiceVoiceConfigureRouterResult, NullWorkflowOperationValidator<DTO.FiberServiceVoiceConfigureRouterRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        DELIVERY_ReadModelInterface deliveryReadModelInterface;

        public OPFiberServiceVoiceConfigureRouter(DTO.FiberServiceVoiceConfigureRouterRequest parameter) : base(parameter)
        {
            this.deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
        }

        public override void Run()
        {
            var voiceServiceSummary = deliveryReadModelInterface.GetFiberServiceVoiceSummary(Parameter.ServiceID);
            var voiceService = voiceServiceSummary.VoiceService;

            if (voiceService == null)
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERSERVICE_VOICENOTFOUND);

            if (string.IsNullOrEmpty(voiceService.ClientId))
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERSERVICE_CLIENTIDNOTFOUND);

            var fiberService = deliveryReadModelInterface.GetFiberService(Parameter.ServiceID);
            if (fiberService == null)
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_SERVICENOTEXIST);

            try
            {

                var acsClient = new Acs.ApiClient();
                var messageNetClient = MessageNetServiceProviderFactory.GetProvider();

                //var userInfo = messageNetClient.GetUserInfo(voiceService.ClientId);

                //if (userInfo.Uris.Count == 0)
                //    throw new Exception("No Uri registered for the user");

                //var uri = userInfo.Uris.FirstOrDefault();

                //var voipConfigurationResult = acsClient.AddVoipConfiguration(fiberService.OFServiceId, uri.VirtualNumber, uri.Uri, uri.Password);
                var voipConfigurationResult = acsClient.AddVoipConfiguration(fiberService.OFServiceId, voiceService.PhoneNumber, voiceService.Uri, voiceService.Password.GetClearTextValue());
                voipConfigurationResult.EnsureSuccess();

                var checkServiceResult = acsClient.CheckServiceStatus(fiberService.OFServiceId);
                checkServiceResult.EnsureSuccess();

                var responseJsonParsed = JsonConvert.DeserializeObject<JArray>(checkServiceResult.ResponseContent);
                var deviceId = responseJsonParsed[0].Value<string>();

                var reprovisionResult = acsClient.DeviceReprovision(deviceId);
                reprovisionResult.EnsureSuccess();

                var addGroupResult = acsClient.AddToVoiceGroup(deviceId);
                addGroupResult.EnsureSuccess();
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERSERVICEVOICE_CALL_ACS_SERVICE, ex.ToString(), null);
            }
        }

        private bool IsCustomer()
        {
            if (UserContext != null && (UserContext.SubjectType == SubjectType.Customer))
                return true;

            return false;
        }

        public override void Reverse()
        {

        }
    }
}