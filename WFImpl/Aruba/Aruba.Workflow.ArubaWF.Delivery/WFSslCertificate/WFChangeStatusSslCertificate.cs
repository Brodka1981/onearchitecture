using Aruba.Business.DTO.SslCertificate;
using Aruba.Business.ReadModel.SslCertificate;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate
{
    public class WFChangeStatusSslCertificate : WorkflowBase<SslCertificateServiceChangeStatus, SslCertificateServiceChangeStatusResult, NullWorkflowOperationValidator<SslCertificateServiceChangeStatus>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WFChangeStatusSslCertificate(MessageBrokerRequest message)
            : base(message)
        { }
        
        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            steps.Add(new OPChangeSslCertificateServiceStatus(this.Parameter));

            steps.Add(new OPInsertServiceNote(new SslInsertServiceNoteRequest()
            {
                Operator = this.Parameter.Operator,
                Text = this.Parameter.Notes,
                ServiceID = this.Parameter.ServiceID
            }));

            return steps;
        }

        public override SslCertificateServiceChangeStatusResult GetResult()
        {
            return new SslCertificateServiceChangeStatusResult()
            { };
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        { }
    }
}
