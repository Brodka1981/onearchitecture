using Aruba.Business.DTO.SslCertificate;
using Aruba.Business.ReadModel.SslCertificate;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.Operations;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate
{
    public class WFRevokeSslCertificateOnSchedule : WorkflowBase<SslCertificateRevocationSchedule, List<SslServiceToRevokeResult>, NullWorkflowOperationValidator<SslCertificateRevocationSchedule>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public WFRevokeSslCertificateOnSchedule(MessageBrokerRequest message)
            : base(message)
        { }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            //set SslCertificateToRevoke.status from 5 to 13 if uninstalled 
            steps.Add(new OPSetSslCertificateInstallToRevoke(new SslSetServiceInstallToRevokeParameter()));

            //load from SslCertificateToRevoke where status in (13, 15) and current attempt is null  and revoke
            steps.Add(new OPEnqueueSslCertificateToBeRevoke(new EnqueueSslCertificateToBeRevokeParameter()));

            return steps;
        }
    }
}