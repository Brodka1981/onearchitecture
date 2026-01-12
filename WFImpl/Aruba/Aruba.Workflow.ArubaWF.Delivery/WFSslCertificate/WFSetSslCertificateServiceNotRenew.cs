using Aruba.Business.DTO;
using Aruba.Business.DTO.SslCertificate;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate
{
    public class WFSetSslCertificateServiceNotRenew : WorkflowBase<SslCertificateServiceNotRenew, VoidOutput, NullWorkflowOperationValidator<SslCertificateServiceNotRenew>>
    {
        public override bool CanRetry { get { return false; } }
        public override bool CanReverse { get { return false; } }

        public WFSetSslCertificateServiceNotRenew(MessageBrokerRequest message) : base(message)
        { }
        
        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            steps.Add(new OPSetSslServiceNotRenew(new SslCertificateServiceNotRenew()
            {
                ServiceID = this.Parameter.ServiceID,
                NotRenew = this.Parameter.NotRenew
            }));

            steps.Add(new OPInsertServiceNote(new SslInsertServiceNoteRequest()
            {
                ServiceID = this.Parameter.ServiceID,
                Operator = this.Parameter.Operator,
                Text = this.Parameter.Notes
            }));

            return steps;
        }

        public override VoidOutput GetResult()
        {
            return new VoidOutput();
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        { }
    }
}
