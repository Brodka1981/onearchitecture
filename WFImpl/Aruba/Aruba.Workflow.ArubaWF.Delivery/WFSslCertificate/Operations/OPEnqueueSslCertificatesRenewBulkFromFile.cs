using Aruba.Business.DTO.DELIVERY;
using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.SslCertificate;
using Aruba.Business.ReadModel.SslCertificate;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.Managment.DAL.ReadDAL;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using Aruba.Technorail.DAL;
using Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.Operations;
using Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.ServiceWrapper;
using Newtonsoft.Json;
using System;
using System.Dynamic;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HostingWindows_DomainSNI = Aruba.ServiceReferences.HostingWindows_DomainSNI_ServiceReference;
using System.Net;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate
{
    public class OPEnqueueSslCertificatesRenewBulkFromFile : OperationBase<EnqueueSslCertificatesRenewBulkFromFile, EnqueueSslCertificatesRenewBulkFileResult, NullWorkflowOperationValidator<EnqueueSslCertificatesRenewBulkFromFile>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPEnqueueSslCertificatesRenewBulkFromFile(EnqueueSslCertificatesRenewBulkFromFile parameter)
            : base(parameter)
        {
            this.Result = new EnqueueSslCertificatesRenewBulkFileResult();
            this.Result.ProcessId = this.Parameter.ProcessId;
        }

        public override void Run()
        {
            try
            {              
                this.Result.AddTiming(this.Parameter.DomainName);

                var delivery_ReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
                var sslCertificateService = delivery_ReadModelInterface
                    .GetSslCertificateServicesByDomainName(this.Parameter.DomainName)
                    .Where(s => s.SslCertificateServiceStatusID == (int)SslCertificateServiceStatus.Generated
                        || s.SslCertificateServiceStatusID == (int)SslCertificateServiceStatus.Reactivated
                        || s.SslCertificateServiceStatusID == (int)SslCertificateServiceStatus.Renewed)
                    .OrderByDescending(s => s.ServiceID)
                    .FirstOrDefault();

                if (sslCertificateService != null)
                {
                    var cust_ReadModelInterface = new CUST_ReadModelInterface(UserContext);
                    var companyCode = cust_ReadModelInterface.GetCompanyCodeById(sslCertificateService.CompanyID, true);

                    this.ParentWorkflow.Message.ReferenceValue = this.Parameter.DomainName;

                    var wfResult = ExecuteWorkflowAsync("Aruba.Workflow.ArubaWF.Delivery",
                          "Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.WFEnqueueSslCertificatesRenovation",
                          new EnqueueSslCertificatesRenovation()
                          {
                              ProcessId = this.Result.ProcessId,
                              CompanyCode = companyCode,
                              DomainName = sslCertificateService.DomainName,
                              ServiceID = sslCertificateService.ServiceID,
                              SkipCustomerEmailNotification = this.Parameter.SkipCustomerEmailNotification,
                              SkipUpdateExpireDate = this.Parameter.SkipUpdateExpireDate,
                              UserIns = this.Parameter.UserIns,
                              TipoRinnovo = "BULK FROM FILE"
                          });

                    if (wfResult == null)
                        throw new ApplicationException($"Unable to ExecuteWorkflowAsync, no operation done");

                    if (!wfResult.Success)
                        throw new ApplicationException($"Unable to ExecuteWorkflowAsync, error:{wfResult.ResultMessage}, sys-error:{wfResult.ResultSystemMessage}");
                }
                else
                {
                    this.Result.DomainErrorMessages.Add(this.Parameter.DomainName, "Nessun certificato rinnovabile");
                }
            }
            catch (Exception e)
            {
                this.Result.ErrorMessage = e.ToString();

                throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_ENQUEUE_SSL_CERTIFICATES_RENEW_BULK_FROM_FILE_FAILED)
                {
                    SystemException = e
                };
            }
            finally
            {
                this.Result.AddTiming(this.Parameter.DomainName);
            }
        }
        
        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}