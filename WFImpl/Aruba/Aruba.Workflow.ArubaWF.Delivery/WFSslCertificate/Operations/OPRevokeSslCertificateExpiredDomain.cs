using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.SslCertificate;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Linq;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate
{
    public class OPRevokeSslCertificateExpiredDomain : OperationBase<SslCertificateUninstallationAndRevoke, bool, NullWorkflowOperationValidator<SslCertificateUninstallationAndRevoke>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }


        public OPRevokeSslCertificateExpiredDomain(SslCertificateUninstallationAndRevoke parameter) : base(parameter)
        {
        }

        public override void Run()
        {
            try
            {
                var delivery_ModelInterface = new DELIVERY_ModelInterface(UserContext);
                var delivery_ReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
                var enumerator = delivery_ReadModelInterface.GetSslCertificateToBeUninstall(); //status = 0                
                var techno_cust_ReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);
                var cust_ReadModelInterface = new CUST_ReadModelInterface(UserContext);

                foreach (var item in enumerator)
                {
                    try
                    {
                        var certificate = delivery_ReadModelInterface.GetSslCertificateService(item.ServiceID);

                        var sslCertificateInstallServicesResult_Enumerable =
                            delivery_ReadModelInterface.GetSslCertificateInstallServices(null, null, null, item.ServiceID)
                                .Where(s => s.SslCertificateInstallServiceStatusID == (int)SslCertificateInstallServiceStatus.Provisioned);

                        if (sslCertificateInstallServicesResult_Enumerable.Any())
                        {
                            var expired = certificate.ExpiresOnUtc != null && certificate.ExpiresOnUtc < DateTime.UtcNow;

                            foreach (var sslCertificateInstallServices in sslCertificateInstallServicesResult_Enumerable)
                            {
                                if (expired)
                                {
                                    delivery_ModelInterface.SetSslCertificateToRevokeStatus(
                                        0, sslCertificateInstallServices.ServiceID, (int)SslCertificateServiceStatus.ToBeRevoke);
                                }
                                else
                                {
                                    var companyCode = cust_ReadModelInterface.GetCompanyCodeById(certificate.CompanyID);
                                    var customerCode = techno_cust_ReadModelInterface.GetAnagraficaIDByNomeDominioEx(certificate.DomainName);
                                    var sslCertificateUninstallation = new SslCertificateUninstallation
                                    {
                                        CompanyCode = companyCode,
                                        CustomerCode = customerCode != null ? customerCode.ToString() : "0",
                                        DomainName = certificate.DomainName,
                                        DomainName_Uninstalling = sslCertificateInstallServices.DomainName,
                                        ServiceID = item.ServiceID,
                                        HostingType = (SslCertificateInstallServiceHostingType)
                                            (int)sslCertificateInstallServices.SslCertificateInstallServiceHostingTypeID,
                                    };

                                    //TODO: Check WF result status

                                    var wfResult = ExecuteWorkflowAsync("Aruba.Workflow.ArubaWF.Delivery",
                                        "Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.WFUninstallSslCertificate",
                                        sslCertificateUninstallation);

                                    if (wfResult == null)
                                        throw new ApplicationException($"Unable to ExecuteWorkflowAsync, no operation done");

                                    if (!wfResult.Success && wfResult.ResultCode != "TODO")
                                        throw new ApplicationException($"Unable to ExecuteWorkflowAsync, error:{wfResult.ResultMessage}, sys-error:{wfResult.ResultSystemMessage}");

                                    delivery_ModelInterface.SetSslCertificateToRevokeStatus(
                                        0, sslCertificateInstallServices.ServiceID, (int)SslCertificateServiceStatus.Revoking);
                                }
                            }
                        }
                        else
                        {
                            delivery_ModelInterface.SetSslCertificateToRevokeStatus(
                                item.ServiceID, 0, (int)SslCertificateServiceStatus.ToBeRevoke);
                        }
                    }
                    catch (Exception ex)
                    {
                        delivery_ModelInterface.SetSslCertificateToRevokeError(
                            item.ServiceID, string.Format("{0} : {1}", item.ServiceID.ToString() + " " + item.DomainName, ex.Message));
                    }
                }
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_REVOKE_SSL_CERTIFICATE_EXPIRED_DOMAIN_FAILED)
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