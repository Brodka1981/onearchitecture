using System.Collections.ObjectModel;

using Aruba.MessageBrokerSystem.Entities;

using Aruba.Business.DTO.SslCertificate;
using Aruba.Business.ReadModel.SslCertificate;
using Aruba.Business.DTO.Enums;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate
{
    public class WFReactivateSslCertificateAsync : WorkflowBase<SslCertificateReactivationAsync, SslCertificateReactivationResult, WFReactivateSslCertificateAsyncValidator>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public WFReactivateSslCertificateAsync(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            steps.Add(new OPChangeSslCertificateCAStatus(new  SslCertificateCAStatusChange
            {
                ServiceID = this.Parameter.ServiceID,
                CA_Certificate_ID = this.Parameter.CA_Certificate_ID,
                ChangeStatus  = Business.DTO.Enums.SslCertificateCAChangeStatus.RES,
            }));

            steps.Add(new OPVerifySslCertificateCAStatusChanged(new SslCertificateCAStatusChangeVerification 
            {
                ServiceID = this.Parameter.ServiceID,
                CA_Certificate_ID = this.Parameter.CA_Certificate_ID,
                Statuses = new SslCertificateCAStatus[]
                {
                    Business.DTO.Enums.SslCertificateCAStatus.ISS, 
                    Business.DTO.Enums.SslCertificateCAStatus.PUB  
                }
            }));

            steps.Add(new OPChangeSslCertificateServiceStatus(new SslCertificateServiceChangeStatus
            {
                ServiceID = this.Parameter.ServiceID,
                Status = Business.DTO.Enums.SslCertificateServiceStatus.Reactivated,
            }));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
          
        }

        public override SslCertificateReactivationResult GetResult()
        {
            return new SslCertificateReactivationResult { };
        }
    }
}
