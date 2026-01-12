using Aruba.Business.DTO.SslCertificate;
using Aruba.Business.ReadModel.SslCertificate;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate
{
    public class WFChangeStatusSslInstallation : WorkflowBase<SslCertificateInstallServiceChangeStatus, SslCertificateInstallationChangeStatusResult, NullWorkflowOperationValidator<SslCertificateInstallServiceChangeStatus>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WFChangeStatusSslInstallation(MessageBrokerRequest message)
            : base(message)
        { }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            switch (CurrentStepNumber)
            {
                case 1:
                    ((OPChangeSslCertificateInstallServiceStatus)operation).Parameter.ServiceID_Install = this.Parameter.ServiceID_Install;
                    ((OPChangeSslCertificateInstallServiceStatus)operation).Parameter.Status = this.Parameter.Status;
                    ((OPChangeSslCertificateInstallServiceStatus)operation).Parameter.Operator = this.Parameter.Operator;
                    break;
            }
        }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            steps.Add(new OPChangeSslCertificateInstallServiceStatus(new SslCertificateInstallServiceChangeStatus()));

            steps.Add(new OPInsertServiceNote(new SslInsertServiceNoteRequest()
            {
                Operator = this.Parameter.Operator,
                Text = this.Parameter.Notes,
                ServiceID = this.Parameter.ServiceID_Install
            }));

            return steps;
        }

        public override SslCertificateInstallationChangeStatusResult GetResult()
        {
            return new SslCertificateInstallationChangeStatusResult()
            { };
        }
    }
}
