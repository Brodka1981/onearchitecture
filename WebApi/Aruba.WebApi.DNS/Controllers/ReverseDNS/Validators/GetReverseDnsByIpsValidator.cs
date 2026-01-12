using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.WebApi.DNS.Extensions;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using System.Collections.Generic;
using RM = Aruba.Business.ReadModel;
using System.Linq;
using Aruba.Utils;

namespace Aruba.WebApi.DNS.Controllers.ReverseDNS.Validators
{
    public class GetReverseDnsByIpsValidator : ApiControllerValidatorBase<string>
    {
        DELIVERY_ReadModelInterface _readModel;

        public GetReverseDnsByIpsValidator(ApiControllerBase controller)
            : base(controller)
        {
            _readModel = new DELIVERY_ReadModelInterface(controller.UserContext);
        }

        public override void Validate(string ipaddresses)
        {
            if(string.IsNullOrWhiteSpace(ipaddresses))
                throw new WorkflowOperationException(MessageCodesReverseDns.VLD_REVERSE_DNS_MISSING_IP_ADDRESS);

            var addresses = ipaddresses.Split(';').ToList();

            if(!addresses.TrueForAll(a => ValidationHelper.IsValidIPv4Address(a)))
                throw new WorkflowOperationException(MessageCodesReverseDns.VLD_REVERSE_DNS_INVALID_IPV4_ADDRESS);
        }
    }
}