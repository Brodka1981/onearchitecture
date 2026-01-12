using System.Collections.ObjectModel;

using Aruba.MessageBrokerSystem.Entities;

using Aruba.Business.DTO.SslCertificate;
using Aruba.Business.ReadModel.SslCertificate;
using Aruba.Business.DTO.Enums;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate
{
    public class WFSuspendSslCertificateAsync : WorkflowBase<SslCertificateSuspensionAsync, SslCertificateSuspensionResult, WFSuspendSslCertificateAsyncValidator>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public WFSuspendSslCertificateAsync(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            steps.Add(new OPChangeSslCertificateCAStatus(new  SslCertificateCAStatusChange
            {
                ServiceID = this.Parameter.ServiceID,
                CA_Certificate_ID = this.Parameter.CA_Certificate_ID,
                ChangeStatus  = Business.DTO.Enums.SslCertificateCAChangeStatus.SUS,
            }));

            steps.Add(new OPVerifySslCertificateCAStatusChanged(new SslCertificateCAStatusChangeVerification 
            {
                ServiceID = this.Parameter.ServiceID,
                CA_Certificate_ID = this.Parameter.CA_Certificate_ID,
                Statuses = new SslCertificateCAStatus[]
                {
                    Business.DTO.Enums.SslCertificateCAStatus.SUS 
                },
            }));

            steps.Add(new OPChangeSslCertificateServiceStatus(new SslCertificateServiceChangeStatus
            {
                ServiceID = this.Parameter.ServiceID,
                Status = Business.DTO.Enums.SslCertificateServiceStatus.Suspended,
            }));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
          
        }

        public override SslCertificateSuspensionResult GetResult()
        {
            return new SslCertificateSuspensionResult { };
        }
    }
}
