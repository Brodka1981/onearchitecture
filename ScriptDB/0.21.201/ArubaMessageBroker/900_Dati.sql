set XACT_ABORT on

USE ArubaMessageBroker
GO


-- Queue Config
exec USP_AddOrUpdate_ConfigQueue 'SwiteFast', 1, 0, 20
exec USP_AddOrUpdate_ConfigQueue 'SwiteAsync', 1, 0, 5

-- Queue Mapping
exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.Swite', null, null, null, 'SwiteFast'
exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.Swite', null, null, 1, 'SwiteAsync'

-- MapperWebApiWorkflow
exec USP_AddOrUpdate_MapperWebApiWorkflow 'SslCertificate', 'PostSslInstallationChangeStatus', 1, 'Aruba.Workflow.ArubaWF.Delivery', 'Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.WFChangeStatusSslInstallation'

-- Force cache refresh
update ReloadConfigCache set ReloadCacheKey = convert(varchar(50), getdate(), 126) where ReloadConfigCacheID = 1