using Aruba.Business.DTO.SslCertificate;
using Aruba.Business.ReadModel.SslCertificate;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate
{
    public class WFRenewSslCertificatesAsync : WorkflowBase<SslCertificateRenewalAsync, SslCertificateGenerationResult, NullWorkflowOperationValidator<SslCertificateRenewalAsync>>
    {
        private bool _canretry = true;
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return _canretry; } }

        public WFRenewSslCertificatesAsync(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            //ServiceID it will be set by SetOperationParameter
            steps.Add(new OPSetSslCertificateServiceActivating(new SslCertificateServiceActivating
            {
                CompanyCode = this.Parameter.CompanyCode,
                CustomerCode = this.Parameter.CustomerCode,
                DomainName = this.Parameter.DomainName,
                Name = Parameter.Name,
                Surname = Parameter.Surname,
                CodiceFiscale = Parameter.CodiceFiscale,
                PartitaIva = Parameter.PartitaIva,
                Email = Parameter.Email,
                ServicesStatus = (int)Business.DTO.Enums.SslCertificateServiceStatus.Renewing,
                UserIns = Parameter.UserIns
            }));

            steps.Add(new OPInsertServiceNote(new SslInsertServiceNoteRequest()
            {
                Operator = this.Parameter.UserIns,
                Text = this.Parameter.Notes,
            }));

            steps.Add(new OPGenerateCSR(new CSRGeneration
            {
                DomainName = this.Parameter.DomainName,
            }));

            steps.Add(new OPRenewSslCertificateCA(new SslCertificateCARequestRenew
            {
                DomainName = this.Parameter.DomainName,
                CompanyCode = Parameter.CompanyCode,
                CustomerCode = Parameter.CustomerCode,
                CA_Certificate_ID = Parameter.CA_Certificate_ID,
                Rekeying = Parameter.SkipUpdateExpireDate
            }));

            steps.Add(new OPVerifySslCertificateCARequest(new SslCertificateCARequestVerification
            {
                DomainName = this.Parameter.DomainName,
            }));

            steps.Add(new OPStoreSslCertificate(new SslCertificateStoring
            {
                DomainName = this.Parameter.DomainName,
            }));

            steps.Add(new OPChangeSslCertificateServiceStatus(new SslCertificateServiceChangeStatus
            {
                Status = Business.DTO.Enums.SslCertificateServiceStatus.Renewed,
            }));

            steps.Add(new OPInstallSslCertificateRenewal(new SslCertificateRenewalInstall
            {
                 SslCertificateRenewalAsync = this.Parameter,
            }));
            
            return steps;
        }

        public override void Validate()
        {
            try
            {
                base.Validate();
            }
            catch (WorkflowOperationException e)
            {
                if (e.SystemException != null)
                {
                    var WorkflowOperationException = e.SystemException as SslWorkflowOperationException;
                    _canretry &= WorkflowOperationException.CanRetry;
                }
                throw;
            }
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            switch (CurrentStepNumber)
            {
                case 1:
                    break;

                case 2:
                    var op_OPInsertServiceNote = operation as OPInsertServiceNote;                  
                    op_OPInsertServiceNote.Parameter.ServiceID = GetStepOperation<OPSetSslCertificateServiceActivating>().Result.ServiceID;
                    break;

                case 3:
                    var op_OPGenerateCSR = operation as OPGenerateCSR;                   
                    op_OPGenerateCSR.Parameter.ServiceID = GetStepOperation<OPSetSslCertificateServiceActivating>().Result.ServiceID;
                    break;

                case 4:
                    var opGenerateCSR2 = previousOperation as OPGenerateCSR;
                    var opRenewSslCertificateCA = operation as OPRenewSslCertificateCA;                  
                    opRenewSslCertificateCA.Parameter.ServiceID = GetStepOperation<OPSetSslCertificateServiceActivating>().Result.ServiceID;
                    opRenewSslCertificateCA.Parameter.Certificate_CSR = opGenerateCSR2.Result.Certificate_CSR;
                    break;

                case 5:
                    var opVerifySslCertificateCA3 = operation as OPVerifySslCertificateCARequest;
                    var opRequestSslCertificateCA3 = previousOperation as OPRenewSslCertificateCA;
                    var opGenerateCSR3 = GetStepOperation<OPGenerateCSR>().Result;
                    opVerifySslCertificateCA3.Parameter.CSR_ID = opGenerateCSR3.CSR_ID;
                    opVerifySslCertificateCA3.Parameter.ServiceID = GetStepOperation<OPSetSslCertificateServiceActivating>().Result.ServiceID;
                    opVerifySslCertificateCA3.Parameter.CA_Certificate_Request_ID = opRequestSslCertificateCA3.Result.CA_Certificate_Request_ID;
                    break;

                case 6:
                    var opStoreSslCertificate5 = operation as OPStoreSslCertificate;
                    var opVerifySslCertificateCARequest4 = previousOperation as OPVerifySslCertificateCARequest;
                    var opGenerateCSR5 = GetStepOperation<OPGenerateCSR>().Result;
                    opStoreSslCertificate5.Parameter.CSR_ID = opGenerateCSR5.CSR_ID;
                    opStoreSslCertificate5.Parameter.Certificate_PEM = opVerifySslCertificateCARequest4.Result.Certificate_PEM;
                    opStoreSslCertificate5.Parameter.ServiceID = GetStepOperation<OPSetSslCertificateServiceActivating>().Result.ServiceID;
                    break;
                
                case 7:
                    var opChangeSslCertificateServiceStatus2 = operation as OPChangeSslCertificateServiceStatus;
                    var opVerifySslCertificateCARequest5 = GetStepOperation<OPVerifySslCertificateCARequest>().Result;
                    var opGenerateCSR4 = GetStepOperation<OPGenerateCSR>().Result;
                    opChangeSslCertificateServiceStatus2.Parameter.ServiceID = GetStepOperation<OPSetSslCertificateServiceActivating>().Result.ServiceID;
                    opChangeSslCertificateServiceStatus2.Parameter.CA_Certificate_ID = opVerifySslCertificateCARequest5.Certificate_ID;
                    opChangeSslCertificateServiceStatus2.Parameter.Certificate_SerialNumber = opVerifySslCertificateCARequest5.Certificate_SerialNumber;
                    opChangeSslCertificateServiceStatus2.Parameter.Certificate_Policy = opVerifySslCertificateCARequest5.Certificate_Policy;
                    opChangeSslCertificateServiceStatus2.Parameter.Certificate_ExpiresOnUtc = opVerifySslCertificateCARequest5.Certificate_ExpiresOnUtc;
                    opChangeSslCertificateServiceStatus2.Parameter.CSR_ID = opGenerateCSR4.CSR_ID;
                    break;

                case 8:
                    var opSetSslCertificateInstallServiceActivating = GetStepOperation<OPSetSslCertificateServiceActivating>();
                    var opInstallSslCertificateRenewalAsync = operation as OPInstallSslCertificateRenewal;                    
                    opInstallSslCertificateRenewalAsync.Parameter.ServiceID_Renewed = opSetSslCertificateInstallServiceActivating.Result.ServiceID;
                    break;
            }
        }

        public override SslCertificateGenerationResult GetResult()
        {
            var _serviceId = GetStepOperation<OPSetSslCertificateServiceActivating>().Result.ServiceID;
            return new SslCertificateGenerationResult
            {
                ServiceID  = _serviceId
            };
        }
    }
}
