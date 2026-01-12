using Aruba.Business.DTO.SslCertificate;
using Aruba.Business.ReadModel.SslCertificate;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate
{
    public class WFRevokeSslCertificate : WorkflowBase<SslCertificateRevocation, bool, WFRevokeSslCertificateValidator>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WFRevokeSslCertificate(MessageBrokerRequest message)
            : base(message)
        { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            
            steps.Add(new OPChangeSslCertificateServiceStatus(new SslCertificateServiceChangeStatus
            {
                Status = Business.DTO.Enums.SslCertificateServiceStatus.Revoking,
                UserIpAddress = Parameter.UserIpAddress,
                Name = Parameter.Name,
                Surname = Parameter.Surname,
                CodiceFiscale = Parameter.CodiceFiscale,
                PartitaIva = Parameter.PartitaIva,
                Email = Parameter.Email,
                ServiceID = this.Parameter.ServiceID,
                Operator = this.Parameter.UserIns
            }));

            steps.Add(new OPRevokeSslCertificate(this.Parameter));
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {  } 
    }
}