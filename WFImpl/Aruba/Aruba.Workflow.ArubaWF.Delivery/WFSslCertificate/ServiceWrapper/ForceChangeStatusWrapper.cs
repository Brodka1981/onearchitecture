using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.SslCertificate;
using Aruba.Interfaces.Model;
using Aruba.Managment.DAL.FullDAL;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.ServiceWrapper
{
    public class ForceChangeStatusWrapper
    {
        private readonly IWorkflowBase _workflow;
        private readonly int _serviceId;
        private readonly DELIVERY_ModelInterface _deliveryModelInterface;

        public ForceChangeStatusWrapper(IWorkflowBase workflow, int serviceId)
        {
            _workflow = workflow;
            _serviceId = serviceId;
            _deliveryModelInterface = new DELIVERY_ModelInterface(_workflow?.UserContext);
        }

        public bool SetErrorStatus()
        {
            var result = false;
            if (_workflow != null && (_workflow.CurrentStep.CurrentAttemp != _workflow.CurrentStep.MaxAttemps))
                return result;
            
            if (_workflow is WFInstallSslCertificate || _workflow is WFInstallSslCertificateAsync)
            {
                Provisioning_SetErrorStatus();
                result = true;
            }
            else if (_workflow is WFUninstallSslCertificate || _workflow is WFUninstallSslCertificateAsync)
            {
                Unprovisioning_SetErrorStatus();
                result = true;
            }
            else if (_workflow is WFGenerateSslCertificate || _workflow is WFGenerateSslCertificateAsync)
            {
                Generating_SetErrorStatus();
                result = true;
            }
            else if (_workflow is WFRevokeSslCertificate || _workflow is WFRevokeSslCertificateAsync)
            {
                Revoking_SetErrorStatus();
                result = true;
            }
            else if (_workflow is WFRenewSslCertificates || _workflow is WFRenewSslCertificatesAsync)
            {
                Renewing_SetErrorStatus();
                result = true;
            }
            return result;
        }

        public void SetErrorBlackListStatus()
        {
            if (_workflow is WFGenerateSslCertificate || _workflow is WFGenerateSslCertificateAsync)
            {
                Generating_SetErrorBlackListStatus();
            }
        }

        private void Renewing_SetErrorStatus()
        {
            _deliveryModelInterface.ChangeSslCertificateServiceStatus(new SslCertificateServiceChangeStatus
            {
                ServiceID = _serviceId,
                Status = SslCertificateServiceStatus.RenewingError,
                ServiceDeliveryMessage = null
            });
        }

        public void SetErrorRenewingBlackListStatus()
        {
            if (_workflow is WFRenewSslCertificates || _workflow is WFRenewSslCertificatesAsync)
            {
                Renewing_SetErrorBlackListStatus();
            }
        }

        private void Generating_SetErrorStatus()
        {
            _deliveryModelInterface.ChangeSslCertificateServiceStatus(new SslCertificateServiceChangeStatus
            {
                ServiceID = _serviceId,
                Status = SslCertificateServiceStatus.GeneratingError,
                ServiceDeliveryMessage = null
            });
        }

        private void Revoking_SetErrorStatus()
        {
            _deliveryModelInterface.ChangeSslCertificateServiceStatus(new SslCertificateServiceChangeStatus
            {
                ServiceID = _serviceId,
                Status = SslCertificateServiceStatus.RevokingError,
                ServiceDeliveryMessage = null
            });

            _deliveryModelInterface.SetSslCertificateToRevokeStatus(
                _serviceId, 0, (int)SslCertificateServiceStatus.RevokingError);
           
            var arubaDeliveryFullDAL = new ArubaDeliveryFullDAL();
            arubaDeliveryFullDAL.Update_SslCertificateToRevoke_CurrentAttempt_By_ServiceID(_serviceId, null);
        }

        private void Provisioning_SetErrorStatus()
        {
            _deliveryModelInterface.ChangeSslCertificateInstallServiceStatus(new SslCertificateInstallServiceChangeStatus
            {
                ServiceID_Install = _serviceId,
                Status = SslCertificateInstallServiceStatus.ProvisioningError,
                ServiceDeliveryMessage = null
            });
        }

        private void Unprovisioning_SetErrorStatus()
        {
            _deliveryModelInterface.ChangeSslCertificateInstallServiceStatus(new SslCertificateInstallServiceChangeStatus
            {
                ServiceID_Install = _serviceId,
                Status = SslCertificateInstallServiceStatus.UnprovisioningError,
                ServiceDeliveryMessage = null
            });
        }

        private void Generating_SetErrorBlackListStatus()
        {
            _deliveryModelInterface.ChangeSslCertificateServiceStatus(new SslCertificateServiceChangeStatus
            {
                ServiceID = _serviceId,
                Status = SslCertificateServiceStatus.GeneratingErrorBlackList,
                ServiceDeliveryMessage = null
            });
        }
        private void Renewing_SetErrorBlackListStatus()
        {
            _deliveryModelInterface.ChangeSslCertificateServiceStatus(new SslCertificateServiceChangeStatus
            {
                ServiceID = _serviceId,
                Status = SslCertificateServiceStatus.RenewingErrorBlackList,
                ServiceDeliveryMessage = null
            });
        }
    }
}
