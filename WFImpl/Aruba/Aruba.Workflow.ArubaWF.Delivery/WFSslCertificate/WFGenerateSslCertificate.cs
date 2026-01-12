using Aruba.Business.DTO.SslCertificate;
using Aruba.Business.ReadModel.SslCertificate;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate
{
    public class WFGenerateSslCertificate : WorkflowBase<SslCertificateGeneration, SslCertificateGenerationResult, WFGenerateSslCertificateValidator>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WFGenerateSslCertificate(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            
            steps.Add(new OPSetSslCertificateServiceActivating(new SslCertificateServiceActivating
            {
                CompanyCode = this.Parameter.CompanyCode,
                CustomerCode = this.Parameter.CustomerCode,
                DomainName = this.Parameter.DomainName,
                UserIpAddress = Parameter.UserIpAddress,
                Name = Parameter.Name,
                Surname = Parameter.Surname,
                CodiceFiscale = Parameter.CodiceFiscale,
                PartitaIva = Parameter.PartitaIva,
                Email = Parameter.Email,
                UserIns = Parameter.UserIns
            }));

            steps.Add(new OPGenerateSslCertificate(new SslCertificateGenerationAsync
            {
                CompanyCode = this.Parameter.CompanyCode,
                CustomerCode = this.Parameter.CustomerCode,
                DomainName = this.Parameter.DomainName,
                Installations = this.Parameter.Installations,
                IdDominio = Parameter.IdDominio,
                IdDominioTerzoLivello = Parameter.IdDominioTerzoLivello,
                IdArticolo = Parameter.IdArticolo,
                UserIpAddress = Parameter.UserIpAddress,
                Name = Parameter.Name,
                Surname = Parameter.Surname,
                CodiceFiscale = Parameter.CodiceFiscale,
                PartitaIva = Parameter.PartitaIva,
                Email = Parameter.Email,
                Notes = this.Parameter.Notes,
                UserIns = this.Parameter.UserIns,
            }));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            switch (CurrentStepNumber)
            {
                case 2:

                    var opGenerateSslCertificate = operation as OPGenerateSslCertificate;
                    var opSetSslCertificateServiceActivating = GetStepOperation<OPSetSslCertificateServiceActivating>();
                    opGenerateSslCertificate.Parameter.ServiceID = opSetSslCertificateServiceActivating.Result.ServiceID;
                    break;     
            }
        }

        public override SslCertificateGenerationResult GetResult()
        {
            var opSetSslCertificateServiceActivating = GetStepOperation<OPSetSslCertificateServiceActivating>();
            var result = new SslCertificateGenerationResult()
            {
                ServiceID = opSetSslCertificateServiceActivating.Result.ServiceID
            };

            return result;
        }
    }
}