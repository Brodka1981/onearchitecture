set XACT_ABORT on
begin tran
go

USE ArubaMessageBroker
GO

-- ReloadConfigCache
if not exists (select 1 from ReloadConfigCache where ReloadConfigCacheID = 1) begin
	insert into ReloadConfigCache (ReloadConfigCacheID, ReloadCacheKey) values (1, '1')
end

exec USP_AddOrUpdate_ConfigQueue 'SmsFast', 1, 0, 20
exec USP_AddOrUpdate_ConfigQueue 'SmsAsync', 1, 0, 5

-- MapperWebApiWorkflow (USP_AddOrUpdate_MapperWebApiWorkflow @Controller, @Action, @CompanyID, @WorkflowClassAssembly, @WorkflowClassName)
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Sms', 'PostSmsOrder', 1, 'Aruba.Workflow.Sms', 'Aruba.Workflow.Sms.WFSaveOrderSms'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Sms', 'PostActivateSmsProfile', 1, 'Aruba.Workflow.Sms', 'Aruba.Workflow.Sms.WFActivateSmsTrendooProfile'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Sms', 'PostResendActivationCode', 1, 'Aruba.Workflow.Sms', 'Aruba.Workflow.Sms.WFSmsResendActivationCode'

-- MapperWorkflowQueue - (USP_AddOrUpdate_MapperWorkflowQueue @WorkflowClassAssembly, @WorkflowClassName, @CompanyID, @IsAsync, @ConfigQueueName)
exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.Sms', null, null, null, 'SmsFast'
exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.Sms', null, null, 1, 'SmsAsync'


-- Force cache refresh
update ReloadConfigCache set ReloadCacheKey = convert(varchar(50), getdate(), 126) where ReloadConfigCacheID = 1

GO

commit