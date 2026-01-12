using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.SslCertificate;
using Aruba.Business.ReadModel.SslCertificate;
using Aruba.Workflow.WebApi.Common.Controllers.Validators;
using Aruba.Workflow.WebApi.Entities;
using System;

namespace Aruba.WebApi.Delivery.Controllers.SslCertificate
{
    public partial class SslCertificateController
    {
        /// <summary>
        /// Request a ssl certificate generation
        /// </summary>
        /// <param name="sslCertificateGeneration"></param>
        /// <returns></returns>
        public ApiResponse<SslCertificateGenerationResult> PostSslCertificateGeneration(SslCertificateGeneration sslCertificateGeneration)
        {
            var result = ExecuteWorkflowEx<SslCertificateGeneration, SslCertificateGenerationResult>(
                value: sslCertificateGeneration,
                isAsync: false,
                workflowClassAssembly: "Aruba.Workflow.ArubaWF.Delivery",
                workflowClassName: "Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.WFGenerateSslCertificate",
                referenceId: null,
                referenceValue: sslCertificateGeneration.DomainName);

            return result;
        }

        /// <summary>
        /// Request a ssl certificate revocation
        /// </summary>
        /// <param name="sslCertificateRevocation"></param>
        /// <returns></returns>
        public ApiResponse<SslCertificateRevocationResult> PostSslCertificateRevocation(SslCertificateRevocation sslCertificateRevocation)
        {
            var result = ExecuteWorkflowEx<SslCertificateRevocation, SslCertificateRevocationResult>(
                value: sslCertificateRevocation,
                isAsync: false,
                workflowClassAssembly: "Aruba.Workflow.ArubaWF.Delivery",
                workflowClassName: "Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.WFRevokeSslCertificate",
                referenceId: null,
                referenceValue: sslCertificateRevocation.DomainName);
            return result;
        }

        /// <summary>
        /// Request a ssl certificate renew
        /// </summary>
        /// <param name="sslCertificateRenovation"></param>
        /// <returns></returns>
        public ApiResponse<SslCertificatesRenovationResult> PostSslCertificateRenovation(SslCertificatesRenovationSingle sslCertificateRenovation)
        {
            var result = ExecuteWorkflowEx<SslCertificatesRenovationSingle, SslCertificatesRenovationResult>(
                value: sslCertificateRenovation,
                isAsync: false,
                workflowClassAssembly: "Aruba.Workflow.ArubaWF.Delivery",
                workflowClassName: "Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.WFRenewSslCertificatesSingle",
                referenceId: null,
                referenceValue: sslCertificateRenovation.DomainName);
            return result;
        }
        
        /// <summary>
        /// Change SSL Installation status
        /// </summary>
        /// <param name="sslCertificateInstallationStatus"></param>
        /// <returns></returns>
        public ApiResponse<SslCertificateInstallationChangeStatusResult> PostSslInstallationChangeStatus(SslCertificateInstallServiceChangeStatus sslCertificateInstallationStatus)
        {
            var result = ExecuteWorkflowEx<SslCertificateInstallServiceChangeStatus, SslCertificateInstallationChangeStatusResult>(
                value: sslCertificateInstallationStatus,
                isAsync: false,
                workflowClassAssembly: "Aruba.Workflow.ArubaWF.Delivery",
                workflowClassName: "Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.WFChangeStatusSslInstallation",
                referenceId: (sslCertificateInstallationStatus != null) ? sslCertificateInstallationStatus.ServiceID_Install : new System.Nullable<int>(),
                referenceValue: (sslCertificateInstallationStatus != null) ? "SERVICEID" : null);
            return result;
        }

        /// <summary>
        /// Change SSL Service status
        /// </summary>
        /// <param name="sslCertificateStatusChange"></param>
        /// <returns></returns>
        public ApiResponse<SslCertificateServiceChangeStatusResult> PostSslServiceChangeStatus(SslCertificateServiceChangeStatus sslCertificateStatusChange)
        {
            var result = ExecuteWorkflowEx<SslCertificateServiceChangeStatus, SslCertificateServiceChangeStatusResult>(
                value: sslCertificateStatusChange,
                isAsync: false,
                workflowClassAssembly: "Aruba.Workflow.ArubaWF.Delivery",
                workflowClassName: "Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.WFChangeStatusSslCertificate",
                referenceId: (sslCertificateStatusChange != null) ? sslCertificateStatusChange.ServiceID : new System.Nullable<int>(),
                referenceValue: (sslCertificateStatusChange != null) ? "SERVICEID" : null);
            return result;
        }

        /// <summary>
        /// Set Not Renew flag on specified SSL service
        /// </summary>
        /// <param name="sslCertificateServiceNotRenew"></param>
        /// <returns></returns>
        public ApiResponse PostSslServiceNotRenew(SslCertificateServiceNotRenew sslCertificateServiceNotRenew)
        {
            var result = ExecuteWorkflowEx<SslCertificateServiceNotRenew, VoidOutput>(
                value: sslCertificateServiceNotRenew,
                isAsync: false,
                workflowClassAssembly: "Aruba.Workflow.ArubaWF.Delivery",
                workflowClassName: "Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.WFSetSslCertificateServiceNotRenew",
                referenceId: (sslCertificateServiceNotRenew != null) ? sslCertificateServiceNotRenew.ServiceID : new System.Nullable<int>(),
                referenceValue: (sslCertificateServiceNotRenew != null) ? "SERVICEID" : null);
            return result;
        }

        /// <summary>
        /// Request a ssl certificate suspension
        /// </summary>
        /// <param name="sslCertificateSuspension"></param>
        /// <returns></returns>
        public ApiResponse<SslCertificateSuspensionResult> PostSslCertificateSuspension(SslCertificateSuspension sslCertificateSuspension)
        {
            return ExecuteWorkflow<SslCertificateSuspension, SslCertificateSuspensionResult>(
                sslCertificateSuspension, new NullValidator<SslCertificateSuspension>(this), null, sslCertificateSuspension.DomainName);
        }

        /// <summary>
        /// Request a ssl certificate reactivation
        /// </summary>
        /// <param name="sslCertificateReactivation"></param>
        /// <returns></returns>
        public ApiResponse<SslCertificateReactivationResult> PostSslCertificateReactivation(SslCertificateReactivation sslCertificateReactivation)
        {
            return ExecuteWorkflow<SslCertificateReactivation, SslCertificateReactivationResult>(
                sslCertificateReactivation, new NullValidator<SslCertificateReactivation>(this), null, sslCertificateReactivation.DomainName);
        }

        /// <summary>
        /// Request a ssl certificate installation
        /// </summary>
        /// <param name="sslCertificateInstallation"></param>
        /// <returns></returns>
        public ApiResponse<SslCertificateInstallationResult> PostSslCertificateInstallation(SslCertificateInstallation sslCertificateInstallation)
        {
            return ExecuteWorkflow<SslCertificateInstallation, SslCertificateInstallationResult>(
                sslCertificateInstallation, new NullValidator<SslCertificateInstallation>(this), null, sslCertificateInstallation.DomainName);
        }

        /// <summary>
        /// Request a ssl certificate Installation on specified server
        /// </summary>
        /// <param name="domainName">Required. Domain name like domain.com </param>
        /// <param name="serverIpAddress">Required. Provisioning server ip address</param>
        /// /// <param name="hostingType">Domain Hosting Type</param>
        /// <returns></returns>
        public ApiResponse<SslCertificateInstallationResult> PostSslCertificateCustomInstallation(string domainName, string serverIpAddress, string hostingType)
        {
            var localHostingType = string.IsNullOrEmpty(hostingType) ? SslCertificateInstallServiceHostingType.Windows :
                     (SslCertificateInstallServiceHostingType)(Convert.ToInt32(hostingType));
            return ExecuteWorkflow<SslCertificateCustomInstallation, SslCertificateInstallationResult>(
                new SslCertificateCustomInstallation() {
                    DomainName = domainName,
                    TargetIpAddress = serverIpAddress,
                    HostingType = localHostingType
                },
                new NullValidator<SslCertificateCustomInstallation>(this), null, string.Format("{0}:{1}", domainName,serverIpAddress,hostingType));
        }

        /// <summary>
        /// Request a ssl certificate uninstallation
        /// </summary>
        /// <param name="sslCertificateUninstallation"></param>
        /// <returns></returns>
        public ApiResponse<SslCertificateUninstallationResult> PostSslCertificateUninstallation(SslCertificateUninstallation sslCertificateUninstallation)
        {
            return ExecuteWorkflow<SslCertificateUninstallation, SslCertificateUninstallationResult>(
                sslCertificateUninstallation, new NullValidator<SslCertificateUninstallation>(this), null, sslCertificateUninstallation.DomainName);
        }

        /// <summary>
        /// Request a ssl certificate Uninstallation on specified server
        /// </summary>
        /// <param name="domainName">Required. Domain name like domain.com </param>
        /// <param name="serverIpAddress">Required. Provisioning server ip address</param>
        /// <param name="hostingType">Domain Hosting Type</param>
        /// <returns></returns>
        public ApiResponse<SslCertificateUninstallationResult> PostSslCertificateCustomUninstallation(string domainName, string serverIpAddress, string hostingType)
        {
            var localHostingType = string.IsNullOrEmpty(hostingType) ? SslCertificateInstallServiceHostingType.Windows :
                     (SslCertificateInstallServiceHostingType)(Convert.ToInt32(hostingType));
            return ExecuteWorkflow<SslCertificateCustomUninstallation, SslCertificateUninstallationResult>(
                new SslCertificateCustomUninstallation() {
                    DomainName = domainName,
                    TargetIpAddress = serverIpAddress,
                    HostingType = localHostingType
                },
                new NullValidator<SslCertificateCustomUninstallation>(this), null, string.Format("{0}:{1}", domainName, serverIpAddress, hostingType));
        }

        /// <summary>
        /// Insert new note for a specified ssl service
        /// </summary>
        /// <param name="sslCertificateNoteCreation"></param>
        /// <returns></returns>
        public ApiResponse<SslCertificateNoteCreationResult> PostSslCertificateServiceNote(SslCertificateNoteCreation sslCertificateNoteCreation)
        {
            return ExecuteWorkflow<SslCertificateNoteCreation, SslCertificateNoteCreationResult>(sslCertificateNoteCreation);
        }

        public ApiResponse<SslCertificatesRenovationResult> PostSslCertificateRenewBulkAsync(SslCertificateRenewBulk sslCertificateRenewBulk)
        {
            return ExecuteWorkflowEx<SslCertificateRenewBulk, SslCertificatesRenovationResult>(
                sslCertificateRenewBulk, "Aruba.Workflow.ArubaWF.Delivery",
                "Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.WFRenewSslCertificateBulk",
                true); 
        }

        public ApiResponse<SslCertificateInstallationBulkResult> PostSslCertificateInstallationBulkAsync(
            SslCertificateInstallationBulk sslCertificateInstallationBulk)
        {
            return ExecuteWorkflowEx<SslCertificateInstallationBulk, SslCertificateInstallationBulkResult>(
                sslCertificateInstallationBulk, "Aruba.Workflow.ArubaWF.Delivery",
                "Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.WFInstallSslCertificateBulk", 
                true);
        }

        public ApiResponse<SslCertificateInstallationBulkFromFileResult> PostSslCertificateInstallationBulkFromFileAsync(
            SslCertificateInstallationBulkFromFile sslCertificateInstallationBulkFromFile)
        {
            return ExecuteWorkflowEx<SslCertificateInstallationBulkFromFile, SslCertificateInstallationBulkFromFileResult>(
                sslCertificateInstallationBulkFromFile, "Aruba.Workflow.ArubaWF.Delivery",
                "Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.WFInstallSslCertificateBulkFromFile", 
                true);
        }

        public ApiResponse<bool> PostSslCertificateInstallationConversion(
            SslCertificateInstallationConversion sslCertificateInstallationConversion)
        {
            return ExecuteWorkflowEx<SslCertificateInstallationConversion, bool>(
                sslCertificateInstallationConversion, "Aruba.Workflow.ArubaWF.Delivery",
                "Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.WFConvertSslCertificateInstallation", 
                false);
        }

        public ApiResponse<SslCertificatesRenovationResult> PostSslCertificatesRenewBulkFromFileAsync(
            SslCertificatesRenewBulkFromFile sslCertificatesRenewBulkFromFile)
        {
            return ExecuteWorkflowEx<SslCertificatesRenewBulkFromFile, SslCertificatesRenovationResult>(
                sslCertificatesRenewBulkFromFile, "Aruba.Workflow.ArubaWF.Delivery",
                "Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.WFRenewSslCertificatesBulkFromFile",
                true);
        }
    }
}