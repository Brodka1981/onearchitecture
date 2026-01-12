using Aruba.Business.DTO.SslCertificate;
using Aruba.Business.ReadModel.SslCertificate;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate
{
    public class WFInsertSslCertificateNotes : WorkflowBase<SslCertificateNoteCreation, SslCertificateNoteCreationResult, NullWorkflowOperationValidator<SslCertificateNoteCreation>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WFInsertSslCertificateNotes(MessageBrokerRequest message)
            : base(message)
        { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            steps.Add(new OPInsertServiceNote(new SslInsertServiceNoteRequest()
            {
                ServiceID = this.Parameter.ServiceID,
                Operator = this.Parameter.UserIns,
                Text = this.Parameter.Notes
            }));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}
