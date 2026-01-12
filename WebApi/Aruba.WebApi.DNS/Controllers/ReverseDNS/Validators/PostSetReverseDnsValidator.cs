#region Namespaces

using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Utils;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.DTO;

#endregion

namespace Aruba.WebApi.DNS.Controllers.ReverseDNS.Validators
{
    public class PostSetReverseDnsValidator : ApiControllerValidatorBase<DTO.ReverseDNS.SetReverseDNSInternal>
    {
        DELIVERY_ReadModelInterface _readModel;

        public PostSetReverseDnsValidator(ApiControllerBase controller)
            : base(controller)
        {
            _readModel = new DELIVERY_ReadModelInterface(controller.UserContext);
        }

        public override void Validate(DTO.ReverseDNS.SetReverseDNSInternal body)
        {
            if (string.IsNullOrWhiteSpace(body.IPAddress))
                throw new WorkflowOperationException(MessageCodesReverseDns.VLD_REVERSE_DNS_MISSING_IP_ADDRESS);

            if (!ValidationHelper.IsValidIPv4Address(body.IPAddress))
                throw new WorkflowOperationException(MessageCodesReverseDns.VLD_REVERSE_DNS_INVALID_IPV4_ADDRESS);

            if (body.HostNames != null && !body.HostNames.TrueForAll(h => ValidationHelper.IsValidDomainName(h)))
                throw new WorkflowOperationException(MessageCodesReverseDns.VLD_REVERSE_DNS_INVALID_HOST_NAME);

            var address = _readModel.GetReverseDnsQueueByIp(body.IPAddress);
            if (address != null)
                throw new WorkflowOperationException(MessageCodesReverseDns.ERR_REVERSE_DNS_IP_EDITING_IN_PROGRESS);
        }
    }
}