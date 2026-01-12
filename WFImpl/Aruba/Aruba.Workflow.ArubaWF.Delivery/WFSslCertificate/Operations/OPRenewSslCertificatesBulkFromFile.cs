using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.SslCertificate;
using Aruba.Business.ReadModel.SslCertificate;
using Aruba.Interfaces.ReadModel;
using Aruba.Managment.DAL.FullDAL;
using Aruba.Managment.DAL.ReadDAL;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Technorail.DAL;
using Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.ServiceWrapper;
using Aruba.Workflow.Swite;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Text;
using Notifications = Aruba.WebApi.Client.Notifications;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate
{
    public class OPRenewSslCertificatesBulkFromFile : OperationBase<SslCertificatesRenewBulkFromFile, SslCertificatesRenovationResult, NullWorkflowOperationValidator<SslCertificatesRenewBulkFromFile>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPRenewSslCertificatesBulkFromFile(SslCertificatesRenewBulkFromFile parameter)
            : base(parameter)
        { }

        public override void Run()
        {
            this.Result = new SslCertificatesRenovationResult();
            this.Result.ProcessId = $"RENEW_BULK_FROM_FILE_{DateTime.Now.ToString("yyyyMMddHHmmss")}";
            this.Result.ServiceCount = this.Parameter.DomainsNames.Length;

            var exception = default(Exception);         

            try
            {
                foreach (var domainName in this.Parameter.DomainsNames)
                {
                    this.Result.AddTiming(domainName);

                    var enqueueSslCertificatesBulkInstallationFromFile =
                         new EnqueueSslCertificatesRenewBulkFromFile()
                         {
                             ProcessId = this.Result.ProcessId,
                             DomainName = domainName,
                             SkipCustomerEmailNotification = this.Parameter.SkipCustomerEmailNotification,
                             SkipUpdateExpireDate = this.Parameter.SkipUpdateExpireDate,
                             UserIns = this.Parameter.UserIns,
                         };

                    this.ParentWorkflow.Message.ReferenceValue = domainName;

                    var wfResult = ExecuteWorkflowAsync("Aruba.Workflow.ArubaWF.Delivery",
                       "Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.WFEnqueueSslCertificatesRenewBulkFromFile",
                        enqueueSslCertificatesBulkInstallationFromFile);

                    if (wfResult == null)
                        throw new ApplicationException($"Unable to ExecuteWorkflowAsync, no operation done");

                    if (!wfResult.Success)
                        throw new ApplicationException($"Unable to ExecuteWorkflowAsync, " +
                            $"error:{wfResult.ResultMessage}, sys-error:{wfResult.ResultSystemMessage}");
                }
            }
            catch (Exception e)
            {
                exception = e;
                throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_SSL_CERTIFICATES_RENEW_BULK_FROM_FILE_FAILED)
                {
                    SystemException = e
                };
            }
            finally
            {
                this.Result.ErrorMessage = exception?.ToString();
            }
        }
        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}
