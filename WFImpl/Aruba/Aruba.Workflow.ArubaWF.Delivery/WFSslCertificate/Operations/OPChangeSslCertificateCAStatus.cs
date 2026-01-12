using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.SslCertificate;
using Aruba.Business.ReadModel.SslCertificate;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.ServiceWrapper;
using System;
using System.Threading.Tasks;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate
{
    public class OPChangeSslCertificateCAStatus : OPSslCertificateBase<SslCertificateCAStatusChange, SslCertificateCAStatusChangeResult, NullWorkflowOperationValidator<SslCertificateCAStatusChange>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        private readonly CA_ServiceWrapper ca_ServiceWrapper;

        public OPChangeSslCertificateCAStatus(SslCertificateCAStatusChange parameter)
            : base(parameter)
        {
            this.ca_ServiceWrapper = new CA_ServiceWrapper();
        }

        public override void Run()
        {
            try
            {
                var sslCertificateCAStatusChangeResult_Task = this.ChangeSslCertificateCAStatus_Async(this.Parameter);
                sslCertificateCAStatusChangeResult_Task.Wait();

                this.Result = new SslCertificateCAStatusChangeResult { };
                
            }
            catch (Exception e)
            {
                this.SetServiceDeliveryStatus(this.Parameter.ServiceID, e);
                new ForceChangeStatusWrapper(ParentWorkflow, Parameter.ServiceID).SetErrorStatus();

                if (e is WorkflowOperationException)
                {
                    throw;
                }

                throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_CA_CHANGE_STATUS_FAILED.AddPar(""))
                {
                    SystemException = e
                };
            }
        }

        public override void Reverse()
        { }

        private async Task<SslCertificateCAStatusChangeResult> ChangeSslCertificateCAStatus_Async(SslCertificateCAStatusChange sslCertificateCAStatusChangeVerification)
        {
            var change_CAStatus = await this.ca_ServiceWrapper.ChangeStatus(this.Parameter.CA_Certificate_ID,
                this.Parameter.ChangeStatus.ToString());

            if (change_CAStatus != null && change_CAStatus.status != 0)
            {
                var isCurrentSameStatus = false;
                var webra_CertInfo_Response = await this.ca_ServiceWrapper.CertInfo_Async(sslCertificateCAStatusChangeVerification.CA_Certificate_ID);
                var curStatus = (SslCertificateCAStatus)Enum.Parse(typeof(SslCertificateCAStatus), webra_CertInfo_Response.certstatus);

                switch (this.Parameter.ChangeStatus)
                {
                    case SslCertificateCAChangeStatus.RES:
                        //  matching conditions unknow
                        break;
                    case SslCertificateCAChangeStatus.REV:
                        isCurrentSameStatus = (curStatus == SslCertificateCAStatus.REV || curStatus == SslCertificateCAStatus.EXP);
                        break;
                    case SslCertificateCAChangeStatus.SUS:
                        isCurrentSameStatus = (curStatus == SslCertificateCAStatus.SUS);
                        break;
                }

                if (!isCurrentSameStatus)
                {
                    throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_CA_CHANGE_STATUS_FAILED
                      .AddPar(string.Format("Current status is not the same ({0}: {1} Current:{2})", change_CAStatus.status, change_CAStatus.msg, curStatus.ToString())));
                }              
            }
            return new SslCertificateCAStatusChangeResult();
        }
    }
}