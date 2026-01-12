using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.Office365.Management
{
    public class WFCreateOffice365DnsValidator : WorkflowOperationValidatorBase<CreateOffice365DnsRequest>
    {
        public override void Validate(CreateOffice365DnsRequest body)
        {
            var cgiUrl = ConfigurationManager.AppSettings["UrlActivateDns"];
            if (string.IsNullOrEmpty(cgiUrl))
            {
                throw new WorkflowOperationException(MessageCodesOffice365.ERR_CREATE_OFFICE365_DNS_CGI_NULL_FAILED)
                {
                };
            }

        }
    }
}
