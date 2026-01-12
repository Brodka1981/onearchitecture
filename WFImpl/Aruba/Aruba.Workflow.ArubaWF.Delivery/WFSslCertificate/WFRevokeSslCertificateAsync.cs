using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.SslCertificate;
using Aruba.Business.ReadModel.SslCertificate;
using Aruba.Managment.DAL.FullDAL;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.Operations;
using System.Collections.ObjectModel;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate
{
    public class WFRevokeSslCertificateAsync : WorkflowBase<SslCertificateRevocationAsync, SslCertificateRevocationResult, WFRevokeSslCertificateAsyncValidator>
    {
        private bool _canretry = true;
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return _canretry; } }

        public WFRevokeSslCertificateAsync(MessageBrokerRequest message) : base(message)
        { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            steps.Add(new OPInsertServiceNote(new SslInsertServiceNoteRequest()
            {
                ServiceID = this.Parameter.ServiceID,
                Operator = this.Parameter.UserIns,
                Text = this.Parameter.Notes,
            }));

            steps.Add(new OPChangeSslCertificateCAStatus(new  SslCertificateCAStatusChange
            {
                ServiceID = this.Parameter.ServiceID,
                CA_Certificate_ID = this.Parameter.CA_Certificate_ID,
                ChangeStatus  = SslCertificateCAChangeStatus.REV,
                ExpiresOnUtc = this.Parameter.ExpiresOnUtc,
            }));

            steps.Add(new OPVerifySslCertificateCAStatusChanged(new SslCertificateCAStatusChangeVerification 
            {
                ServiceID = this.Parameter.ServiceID,
                CA_Certificate_ID = this.Parameter.CA_Certificate_ID,
                Statuses = new SslCertificateCAStatus[]
                { 
                    SslCertificateCAStatus.REV,
                    SslCertificateCAStatus.EXP        
                },
                ExpiresOnUtc = this.Parameter.ExpiresOnUtc,
            }));

            steps.Add(new OPChangeSslCertificateServiceStatus(new SslCertificateServiceChangeStatus
            {
                ServiceID = this.Parameter.ServiceID,
                Status = SslCertificateServiceStatus.Revoked,
            }));
            
            steps.Add(new OPChangeSslCertificateToRevokeStatus(new SslCertificateServiceChangeStatus
            {
                ServiceID = this.Parameter.ServiceID,
                Status = SslCertificateServiceStatus.Revoked,
            }));

            if (!this.Parameter.SkipEmailNotification)
            {
                steps.Add(new OPSendMailSslCertificateRevoked(this.Parameter));
            }

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            var opChangeSslCertificateCAStatus = operation as OPChangeSslCertificateCAStatus;
            var opVerifySslCertificateCAStatusChanged = operation as OPVerifySslCertificateCAStatusChanged;
            var opChangeSslCertificateServiceStatus = operation as OPChangeSslCertificateServiceStatus;
            var opChangeSslCertificateToRevokeStatus = operation as OPChangeSslCertificateToRevokeStatus;

            if (opChangeSslCertificateCAStatus != null
                || opVerifySslCertificateCAStatusChanged != null
                || opChangeSslCertificateServiceStatus != null
                || opChangeSslCertificateToRevokeStatus != null)
            {
                new ArubaDeliveryFullDAL()
                    .Update_SslCertificateToRevoke_CurrentAttempt_By_ServiceID(
                        this.Parameter.ServiceID, this.CurrentAttemp);
            }
        }

        public override SslCertificateRevocationResult GetResult()
        {
            return new SslCertificateRevocationResult { };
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
    }
}