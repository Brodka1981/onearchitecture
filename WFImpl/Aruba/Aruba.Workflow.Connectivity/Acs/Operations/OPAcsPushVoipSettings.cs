using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using AcsApi = Aruba.Interfaces.Connectivity.Acs;
using DTO = Aruba.Business.DTO.CONNECTIVITY.Acs;
using ReadModel = Aruba.Business.ReadModel.CONNECTIVITY.Acs;

namespace Aruba.Workflow.Connectivity
{
    public class OPAcsPushVoipSettings : OperationBase<DTO.FiberServicePushVoipSettingsRequest, ReadModel.FiberServicePushVoipSettingsResponse, NullWorkflowOperationValidator<DTO.FiberServicePushVoipSettingsRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        private readonly DELIVERY_ReadModelInterface deliveryReadModelInterface;

        private string deviceId;
        private string provisioningCode;
        private AcsApi.IApiClient acsClient;

        public OPAcsPushVoipSettings(DTO.FiberServicePushVoipSettingsRequest parameter) : base(parameter)
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
        }

        public override void Run()
        {
            Result = new ReadModel.FiberServicePushVoipSettingsResponse();

            try
            {
                acsClient = new AcsApi.ApiClient();
                Validate();

                var addVoipConfigurationResult = acsClient.AddVoipConfiguration(provisioningCode, Parameter.Domain, Parameter.DN, Parameter.Uri, Parameter.Username, Parameter.Password);

                if (!addVoipConfigurationResult.IsSuccess)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERSERVICE_ACS_PUSHVOIPSETTINGS.AddPar(deviceId, addVoipConfigurationResult.FaultMessage));
                }

                var addToVoiceGroupResult = acsClient.AddToVoiceGroup(deviceId, Parameter.Group);

                if (!addToVoiceGroupResult.IsSuccess)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERSERVICE_ACS_PUSHVOIPSETTINGS.AddPar(deviceId, addToVoiceGroupResult.FaultMessage));
                }
            }
            catch (WorkflowOperationException ex)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERSERVICE_ACS_PUSHVOIPSETTINGS_GENERIC, ex);
            }
        }

        private void Validate()
        {
            var fiberService = deliveryReadModelInterface.GetFiberService(Parameter.ServiceId);
            if (fiberService == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_FIBERSERVICE_ACS_INVALIDSERVICEID);
            }
            provisioningCode = fiberService.OFServiceId;

            if (string.IsNullOrWhiteSpace(Parameter.Group))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_FIBERSERVICE_ACS_INVALIDREQUEST);
            }

            if (string.IsNullOrWhiteSpace(Parameter.Password))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_FIBERSERVICE_ACS_INVALIDREQUEST);
            }

            if (string.IsNullOrWhiteSpace(Parameter.Uri))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_FIBERSERVICE_ACS_INVALIDREQUEST);
            }

            if (string.IsNullOrWhiteSpace(Parameter.Username))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_FIBERSERVICE_ACS_INVALIDREQUEST);
            }

            var checkServiceResult = acsClient.CheckServiceStatus(fiberService.OFServiceId);
            checkServiceResult.EnsureSuccess();

            if (!checkServiceResult.ResultData.IsDevicePresent)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_FIBERSERVICE_ACS_DEVICENOTCONNECTED.AddPar(fiberService.OFServiceId));
            }

            deviceId = checkServiceResult.ResultData.DeviceId;

            var getDeviceResult = acsClient.GetDeviceInfo(deviceId);
            getDeviceResult.EnsureSuccess();
        }

        public override void Reverse()
        {
        }
    }
}
