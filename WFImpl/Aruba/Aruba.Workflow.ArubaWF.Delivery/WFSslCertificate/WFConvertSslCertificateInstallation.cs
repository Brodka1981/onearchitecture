using Aruba.Business.DTO.SslCertificate;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate
{
    public class WFConvertSslCertificateInstallation : WorkflowBase<SslCertificateInstallationConversion, bool, NullWorkflowOperationValidator<SslCertificateInstallationConversion>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }
     
        public WFConvertSslCertificateInstallation(MessageBrokerRequest message) : base(message)
        { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPInsertServiceNote(new SslInsertServiceNoteRequest()
            {
                ServiceID = this.Parameter.ServiceID_Install,
                Operator = this.Parameter.UserIns,
                Text = this.Parameter.Notes,
            }));

            steps.Add(new OPConvertSslCertificateInstallation(this.Parameter));
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
         
        }
    }
}
