using Aruba.Business.DTO.SslCertificate;
using Aruba.Business.ReadModel.SslCertificate;
using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using System;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate
{
    public class OPConvertSslCertificateInstallation : 
        OperationBase<SslCertificateInstallationConversion, bool, 
            NullWorkflowOperationValidator<SslCertificateInstallationConversion>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPConvertSslCertificateInstallation(SslCertificateInstallationConversion parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                var delivery_ModelInterface = new DELIVERY_ModelInterface(UserContext);
                delivery_ModelInterface.ConvertSslCertificateInstallServiceStatus(this.Parameter);

                this.Result = true;
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {             
                throw new WorkflowOperationException(
                    MessageCodesSslCertificate.ERR_CONVERT_SSL_CERTIFICATE_INSTALL_SERVICE_FAILED)
                {
                    SystemException = e
                };
            }
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}
