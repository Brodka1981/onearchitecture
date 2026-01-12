using Aruba.MessageBrokerSystem.Entities;
using System;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate
{
    [Serializable]
    public class SslWorkflowOperationException : Exception
    {
        public bool CanRetry { get; set; }

        public SslWorkflowOperationException()
        {
            this.CanRetry = true;
        }
    }
}
