using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Business.DTO.SslCertificate;
using Aruba.Business.ReadModel.SslCertificate;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.Operations;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate
{
    public class WFCheckInstallationSslCertificatesAsync : WorkflowBase<SslCertificatesCheckInstallationAsync, SslCertificatesCheckInstallationResult, NullWorkflowOperationValidator<SslCertificatesCheckInstallationAsync>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WFCheckInstallationSslCertificatesAsync(MessageBrokerRequest message) : base(message)
        { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPCheckInstallationSslCertificatesAsync(this.Parameter));
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }

        public override SslCertificatesCheckInstallationResult GetResult()
        {
            return new SslCertificatesCheckInstallationResult() { };
        }
    }
}
