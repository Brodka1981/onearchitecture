using Aruba.Business.DTO.SslCertificate;
using Aruba.Business.ReadModel.SslCertificate;
using Aruba.Interfaces.ReadModel;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.Operations
{
    //load from SslCertificateToRevoke where status in (13, 15) and revoke
    public class OPEnqueueSslCertificateToBeRevoke : OperationBase<EnqueueSslCertificateToBeRevokeParameter, List<SslServiceToRevokeResult>, NullWorkflowOperationValidator<EnqueueSslCertificateToBeRevokeParameter>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPEnqueueSslCertificateToBeRevoke(EnqueueSslCertificateToBeRevokeParameter parameter) : base(parameter) { }

        public override void Run()
        {
            this.Result = new List<SslServiceToRevokeResult>();

            var delivery_ReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            var cust_ReadModelInterface = new CUST_ReadModelInterface(UserContext);
            var techno_cust_ReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);
            var services = delivery_ReadModelInterface.GetSslCertificateToBeRevoke();           
            foreach (var item in services)
            {
                this.Result.Add(new SslServiceToRevokeResult()
                {
                    DomainName = item.DomainName,
                    Notes = item.Notes,
                    ServiceID = item.ServiceID,
                    SkipEmailNotification = item.SkipEmailNotification,
                    UserIns = item.UserIns
                });

                var certificate = delivery_ReadModelInterface.GetSslCertificateService(item.ServiceID, true);
                var changeStatus = new OPChangeSslCertificateServiceStatus(new SslCertificateServiceChangeStatus
                {
                    Status = Business.DTO.Enums.SslCertificateServiceStatus.Revoking,
                    ServiceID = item.ServiceID,
                    CA_Certificate_ID = certificate.CA_Certificate_ID,
                    Certificate_SerialNumber = certificate.Certificate_SerialNumber,
                    CSR_ID = certificate.CSR_ID.ToInt(),
                    Certificate_ExpiresOnUtc = certificate.ExpiresOnUtc,
                    UserIpAddress = "127.0.0.1",
                    Notes = item.Notes,
                    Operator = item.UserIns
                });

                var companyCode = cust_ReadModelInterface.GetCompanyCodeById(certificate.CompanyID, true);
                var customerCode = techno_cust_ReadModelInterface.GetAnagraficaIDByNomeDominioEx(certificate.DomainName);

                changeStatus.UserContext = this.UserContext;
                changeStatus.Run();

                var wfResult = ExecuteWorkflowAsync("Aruba.Workflow.ArubaWF.Delivery",
                    "Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.WFRevokeSslCertificateAsync",
                    new SslCertificateRevocationAsync
                    {
                        CompanyCode = companyCode,
                        CustomerCode = (customerCode.HasValue ? customerCode.ToString() : ""),
                        ServiceID = certificate.ServiceID,
                        DomainName = certificate.DomainName,
                        CA_Certificate_ID = certificate.CA_Certificate_ID,
                        ExpiresOnUtc = certificate.ExpiresOnUtc,
                        SkipEmailNotification = item.SkipEmailNotification,
                        Notes = item.Notes,
                        UserIns = item.UserIns
                    });

                if (wfResult == null)
                    throw new ApplicationException($"Unable to ExecuteWorkflowAsync, no operation done");

                if (!wfResult.Success)
                    throw new ApplicationException($"Unable to ExecuteWorkflowAsync, error:{wfResult.ResultMessage}, sys-error:{wfResult.ResultSystemMessage}");
            }           
        }

        public override void Validate()
        { }

        public override void Reverse()
        { }
    }
}
