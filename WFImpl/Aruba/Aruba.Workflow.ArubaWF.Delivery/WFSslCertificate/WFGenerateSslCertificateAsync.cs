using Aruba.Business.DTO.SslCertificate;
using Aruba.Business.ReadModel.SslCertificate;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate
{
    public class WFGenerateSslCertificateAsync : WorkflowBase<SslCertificateGenerationAsync, SslCertificateGenerationResult, WFGenerateSslCertificateAsyncValidator>
    {
        private bool _canretry = true;
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return _canretry; } }

        public WFGenerateSslCertificateAsync(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            steps.Add(new OPInsertServiceNote(new SslInsertServiceNoteRequest()
            {
                ServiceID = this.Parameter.ServiceID,
                Operator = this.Parameter.UserIns,
                Text = this.Parameter.Notes
            }));

            steps.Add(new OPGenerateCSR(new CSRGeneration
            {
                ServiceID = this.Parameter.ServiceID,
                DomainName = this.Parameter.DomainName
            }));

            steps.Add(new OPRequestSslCertificateCA(new SslCertificateCARequest
            {
                ServiceID = this.Parameter.ServiceID,
                DomainName = this.Parameter.DomainName,
                CompanyCode = Parameter.CompanyCode,
                CustomerCode = Parameter.CustomerCode
            }));

            steps.Add(new OPVerifySslCertificateCARequest(new SslCertificateCARequestVerification
            {
                ServiceID = this.Parameter.ServiceID,
                DomainName = this.Parameter.DomainName
            }));

            steps.Add(new OPStoreSslCertificate(new SslCertificateStoring
            {
                ServiceID = this.Parameter.ServiceID,
                DomainName = this.Parameter.DomainName
            }));

            steps.Add(new OPChangeSslCertificateServiceStatus(new SslCertificateServiceChangeStatus
            {
                ServiceID = this.Parameter.ServiceID,
                Status = Business.DTO.Enums.SslCertificateServiceStatus.Generated,
            }));

            if (this.Parameter.Installations != null)
            {
                steps.Add(new OPInstallSslCertificateGeneration(this.Parameter));
            }
         
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            switch (CurrentStepNumber)
            {
                case 1:
                case 2:
                    break;

                case 3:

                    var opRequestSslCertificateCA2 = operation as OPRequestSslCertificateCA;
                    var opGenerateCSR2 = previousOperation as OPGenerateCSR;

                    opRequestSslCertificateCA2.Parameter.Certificate_CN = opGenerateCSR2.Result.Certificate_CN;
                    opRequestSslCertificateCA2.Parameter.Certificate_CSR = opGenerateCSR2.Result.Certificate_CSR;
                    break;

                case 4:

                    var opVerifySslCertificateCA3 = operation as OPVerifySslCertificateCARequest;
                    var opRequestSslCertificateCA3 = previousOperation as OPRequestSslCertificateCA;
                    var opGenerateCSR3 = GetStepOperation<OPGenerateCSR>().Result;

                    opVerifySslCertificateCA3.Parameter.CSR_ID = opGenerateCSR3.CSR_ID;
                    opVerifySslCertificateCA3.Parameter.CA_Certificate_Request_ID = opRequestSslCertificateCA3.Result.CA_Certificate_Request_ID;
                    break;

                case 5:

                    var opStoreSslCertificate5 = operation as OPStoreSslCertificate;
                    var opVerifySslCertificateCARequest4 = previousOperation as OPVerifySslCertificateCARequest;
                    var opGenerateCSR5 = GetStepOperation<OPGenerateCSR>().Result;

                    opStoreSslCertificate5.Parameter.CSR_ID = opGenerateCSR5.CSR_ID;
                    opStoreSslCertificate5.Parameter.Certificate_PEM = opVerifySslCertificateCARequest4.Result.Certificate_PEM;
                    break;

                case 6:

                    var opChangeSslCertificateServiceStatus = operation as OPChangeSslCertificateServiceStatus;
                    var opVerifySslCertificateCARequest5 = GetStepOperation<OPVerifySslCertificateCARequest>().Result;
                    var opGenerateCSR4 = GetStepOperation<OPGenerateCSR>().Result;

                    opChangeSslCertificateServiceStatus.Parameter.CSR_ID = opGenerateCSR4.CSR_ID;
                    opChangeSslCertificateServiceStatus.Parameter.CA_Certificate_ID = opVerifySslCertificateCARequest5.Certificate_ID;
                    opChangeSslCertificateServiceStatus.Parameter.Certificate_SerialNumber = opVerifySslCertificateCARequest5.Certificate_SerialNumber;
                    opChangeSslCertificateServiceStatus.Parameter.Certificate_Policy = opVerifySslCertificateCARequest5.Certificate_Policy;
                    opChangeSslCertificateServiceStatus.Parameter.Certificate_ExpiresOnUtc = opVerifySslCertificateCARequest5.Certificate_ExpiresOnUtc;
                    break;

            }
        }

        public override SslCertificateGenerationResult GetResult()
        {
            return new SslCertificateGenerationResult
            {
            };
        }

        public override void Validate()
        {
            try
            {
                base.Validate();
            }
            catch(WorkflowOperationException e)
            {
                if (e.SystemException != null)
                {
                    var WorkflowOperationException = e.SystemException as SslWorkflowOperationException;
                    _canretry &= WorkflowOperationException.CanRetry;
                } 
                throw;
            }
        }

    }
}