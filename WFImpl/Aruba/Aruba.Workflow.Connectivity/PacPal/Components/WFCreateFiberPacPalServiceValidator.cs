using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Linq;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.Connectivity.PacPal.Components
{
    public class WFCreateFiberPacPalServiceValidator : WorkflowOperationValidatorBase<DTO.CreateFiberPacPalServiceRequest>
    {
        public override void Validate(DTO.CreateFiberPacPalServiceRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.RemoteId) || request.RemoteId.Length > 50)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PACPAL_CREATE_REMOTEIDNOTVALID);
            }

            if (string.IsNullOrWhiteSpace(request.Pop) || request.Pop.Length > 100)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PACPAL_CREATE_POPNOTVALID);
            }

            if (request.Svlan < 1)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PACPAL_CREATE_SVLANNOTVALID);
            }

            if (request.Cvlan < 1)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PACPAL_CREATE_CVLANNOTVALID);
            }

            if (!Enum.IsDefined(typeof(FiberServiceIpv4AddressMode), request.Ipv4AddressMode))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PACPAL_CREATE_IPV4MODENOTVALID);
            }

            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

            if (deliveryReadModelInterface.GetFiberServiceIds(ofServiceId: request.RemoteId, includeDismissedExternalIds: false).Any())
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PACPAL_CREATE_REMOTEIDTAKEN);
            }
        }
    }
}
