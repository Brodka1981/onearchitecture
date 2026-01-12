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
    public class WFCheckInstallationSslCertificates : WorkflowBase<SslCertificatesCheckInstallation, SslCertificatesCheckInstallationResult, NullWorkflowOperationValidator<SslCertificatesCheckInstallation>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WFCheckInstallationSslCertificates(MessageBrokerRequest message) : base(message)
        { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPCheckInstallationSslCertificates(this.Parameter));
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
