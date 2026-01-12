using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Common;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFRequestFiberStaticIpv4ActivationValidator : WorkflowOperationValidatorBase<DTO.FiberStaticIpv4ActivationRequest>
    {
        public override void Validate(DTO.FiberStaticIpv4ActivationRequest request)
        {
            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

            if (!request.IsCustomerRequest && string.IsNullOrWhiteSpace(request.Operator))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_OPERATORNOTSPECIFIED);
            }

            ReadModel.FiberService service = deliveryReadModelInterface.GetFiberService(request.ServiceId);
            if (service == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_SERVICENOTEXIST);
            }

            if (request.IsCustomerRequest)
            {
                if (service.IsStaticIpv4Included)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_STATICIP_OPERATION_STATECHANGENOTALLOWED.AddPar("IPv4", service.FiberServiceTypeCode));
                }

                if (service.ConnectivityStatus != ReadModel.Enums.ConnectivityServiceStatus.Active)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_STATICIP_ACTIVATION_FIBERNOTACTIVE.AddPar("IPv4"));
                }

                var technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
                ReadModel.FiberAutoRenewInfo autorenewInfo = technoServReadModelInterface.GetFiberInfoAutoRenew(request.ServiceId);

                if (autorenewInfo == null || !autorenewInfo.Enabled)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_STATICIP_ACTIVATION_AUTOPAYNOTACTIVE.AddPar("IPv4"));
                }
            }
        }
    }
}