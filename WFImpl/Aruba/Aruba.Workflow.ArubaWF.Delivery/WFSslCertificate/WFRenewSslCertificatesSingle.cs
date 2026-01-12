using Aruba.Business.DTO.SslCertificate;
using Aruba.Business.ReadModel.SslCertificate;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate
{
    public class WFRenewSslCertificatesSingle : WorkflowBase<SslCertificatesRenovationSingle, SslCertificatesRenovationResult, NullWorkflowOperationValidator<SslCertificatesRenovationSingle>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WFRenewSslCertificatesSingle(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            steps.Add(new OPInsertServiceNote(new SslInsertServiceNoteRequest()
            {
                ServiceID = this.Parameter.ServiceID,
                Operator = this.Parameter.UserIns,
                Text = this.Parameter.Notes
            }));

            steps.Add(new OPRenewSslCertificatesSingle(new SslCertificateRenewalAsync()
            {
                CompanyCode = Parameter.CompanyCode,
                CustomerCode = Parameter.CustomerCode,
                DomainName = Parameter.DomainName,
                CA_Certificate_ID = Parameter.CA_Certificate_ID,
                ServiceID = Parameter.ServiceID,
                Name = Parameter.Name,
                Surname = Parameter.Surname,
                CodiceFiscale = Parameter.CodiceFiscale,
                PartitaIva = Parameter.PartitaIva,
                Email = Parameter.Email,
                Installations = Parameter.Installations,
                SkipEmailNotification = Parameter.SkipEmailNotification,
                SkipUpdateExpireDate = false,
                UserIns = Parameter.UserIns,
                Notes = Parameter.Notes
            })); 

            return steps;
        }

        public override SslCertificatesRenovationResult GetResult()
        {
            return new SslCertificatesRenovationResult();
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}
