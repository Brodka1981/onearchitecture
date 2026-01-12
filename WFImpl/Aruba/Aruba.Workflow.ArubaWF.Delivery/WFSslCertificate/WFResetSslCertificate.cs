using System.Collections.ObjectModel;

using Aruba.MessageBrokerSystem.Entities;

using Aruba.Business.DTO.SslCertificate;
using Aruba.Business.ReadModel.SslCertificate;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate
{
    public class WFResetSslCertificate : WorkflowBase<SslCertificateResetting,SslCertificateResettingResult, WFResetSslCertificateValidator>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WFResetSslCertificate(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            //reset => historize
            steps.Add(new OPResetSslCertificateService(new SslCertificateResetting
            {
                CompanyCode = this.Parameter.CompanyCode,
                CustomerCode = this.Parameter.CustomerCode,
                DomainName = this.Parameter.DomainName,
            }));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }

    }
}
