set XACT_ABORT on
begin tran
go

use ArubaMessageBroker
go

-- ReloadConfigCache
if not exists (select 1 from ReloadConfigCache where ReloadConfigCacheID = 1) begin
	insert into ReloadConfigCache (ReloadConfigCacheID, ReloadCacheKey) values (1, '1')
end

-- ConfigQueue - (USP_AddOrUpdate_ConfigQueue @Name, @IsEnabled, @IsDefault, @ConsumerInstances, @DeadLetterQueueTTLSec = 600)
exec USP_AddOrUpdate_ConfigQueue 'DeliveryFast', 1, 0, 20
exec USP_AddOrUpdate_ConfigQueue 'DeliveryAsync', 1, 0, 20

-- MapperWebApiWorkflow
exec USP_AddOrUpdate_MapperWebApiWorkflow 'SslCertificate', 'PostSslCertificateGeneration', 1, 'Aruba.Workflow.ArubaWF.Delivery', 'Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.WFGenerateSslCertificate'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'SslCertificate', 'PostSslCertificateInstallation', 1, 'Aruba.Workflow.ArubaWF.Delivery', 'Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.WFInstallSslCertificate'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'SslCertificate', 'PostSslCertificateUninstallation', 1, 'Aruba.Workflow.ArubaWF.Delivery', 'Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.WFUninstallSslCertificate'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'SslCertificate', 'PostSslCertificateRevocation', 1, 'Aruba.Workflow.ArubaWF.Delivery', 'Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.WFRevokeSslCertificate'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'SslCertificate', 'PostSslCertificateSuspension', 1, 'Aruba.Workflow.ArubaWF.Delivery', 'Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.WFSuspendSslCertificate'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'SslCertificate', 'PostSslCertificateReactivation', 1, 'Aruba.Workflow.ArubaWF.Delivery', 'Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.WFReactivateSslCertificate'

-- MapperWorkflowQueue - (USP_AddOrUpdate_MapperWorkflowQueue @WorkflowClassAssembly, @WorkflowClassName, @CompanyID, @IsAsync, @ConfigQueueName)
exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.ArubaWF.Delivery', null, null, null, 'DeliveryFast'
exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.ArubaWF.Delivery', 'Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.WFGenerateSslCertificateAsync', null, 1, 'DeliveryAsync'
exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.ArubaWF.Delivery', 'Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.WFInstallSslCertificateAsync', null, 1, 'DeliveryAsync'
exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.ArubaWF.Delivery', 'Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.WFUninstallSslCertificateAsync', null, 1, 'DeliveryAsync'
exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.ArubaWF.Delivery', 'Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.WFRevokeSslCertificateAsync', null, 1, 'DeliveryAsync'
exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.ArubaWF.Delivery', 'Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.WFSuspendSslCertificateAsync', null, 1, 'DeliveryAsync'
exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.ArubaWF.Delivery', 'Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.WFReactivateSslCertificateAsync', null, 1, 'DeliveryAsync'


-- Force cache refresh
update ReloadConfigCache set ReloadCacheKey = convert(varchar(50), getdate(), 126) where ReloadConfigCacheID = 1
GO

commit