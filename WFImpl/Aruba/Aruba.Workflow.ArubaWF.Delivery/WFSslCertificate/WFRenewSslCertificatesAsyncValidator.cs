using Aruba.Business.DTO.SslCertificate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate
{
    public class WFRenewSslCertificatesAsyncValidator : WorkflowOperationValidatorBase<SslCertificateRenewalAsync>
    {
        public override void Validate(SslCertificateRenewalAsync body)
        {
            // throw new NotImplementedException();
        }
    }
}
