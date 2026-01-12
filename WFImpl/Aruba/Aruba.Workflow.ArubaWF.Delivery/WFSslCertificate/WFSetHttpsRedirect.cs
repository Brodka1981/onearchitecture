using Aruba.Business.DTO.SslCertificate;
using Aruba.Business.ReadModel.SslCertificate;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate
{
    public class WFEditSslCertificate : WorkflowBase<EditSsl, bool, NullWorkflowOperationValidator<EditSsl>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WFEditSslCertificate(MessageBrokerRequest message)
            : base(message)
        { }
        
        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPSetHttpsRedirect(this.Parameter));
            return steps;
        }
 
        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        { }
    }
}
