#region Namespaces

using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.DTO;
using Aruba.WebApi.DNS.Extensions;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Interfaces.ReadModel;
using System.Linq;
using Aruba.Utils;

#endregion

namespace Aruba.WebApi.DNS.Controllers.ReverseDNS.Validators
{
    public class PostResetValidator : ApiControllerValidatorBase<DTO.ReverseDNS.ResetInternal>
    {
        DELIVERY_ReadModelInterface _readModel;

        public PostResetValidator(ApiControllerBase controller)
            : base(controller)
        {
            _readModel = new DELIVERY_ReadModelInterface(controller.UserContext);
        }

        public override void Validate(DTO.ReverseDNS.ResetInternal body)
        {
            if (body.IPAddresses == null || !body.IPAddresses.Any())
                throw new WorkflowOperationException(MessageCodesReverseDns.VLD_REVERSE_DNS_MISSING_IP_ADDRESS);

            var reverseDnsQueues = _readModel.GetReverseDnsQueues().ToArray();

            body.IPAddresses.ForEach(ip =>
            {
                if (!ValidationHelper.IsValidIPv4Address(ip))
                    throw new WorkflowOperationException(MessageCodesReverseDns.VLD_REVERSE_DNS_INVALID_IPV4_ADDRESS);

                var address = reverseDnsQueues.SingleOrDefault(q => q.IPAddress == ip);
                if (address != null)
                    throw new WorkflowOperationException(MessageCodesReverseDns.ERR_REVERSE_DNS_IP_EDITING_IN_PROGRESS);
            });
        }
    }
}