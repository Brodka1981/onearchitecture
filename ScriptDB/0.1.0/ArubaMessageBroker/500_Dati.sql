set XACT_ABORT on
begin tran
go

-- ReloadConfigCache
if not exists (select 1 from ReloadConfigCache where ReloadConfigCacheID = 1) begin
	insert into ReloadConfigCache (ReloadConfigCacheID, ReloadCacheKey) values (1, '1')
end

DELETE FROM [MapperWebApiWorkflow]
WHERE Controller = 'Authentication' AND Action = 'PostChangePasswordRequest'

-- MapperWebApiWorkflow (USP_AddOrUpdate_MapperWebApiWorkflow @Controller, @Action, @CompanyID, @WorkflowClassAssembly, @WorkflowClassName)
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Authentication', 'PostPasswordResetRequest', null, 'Aruba.Workflow.ArubaWF', 'Aruba.Workflow.ArubaWF.WFAuthentication.WFPostPasswordResetRequest'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Notifications', 'PutReadNotificationEvent', null, 'Aruba.Workflow.ArubaWF', 'Aruba.Workflow.ArubaWF.WFNotification.WFPutReadNotificationEvent'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Customer', 'PostPreferences', null, 'Aruba.Workflow.ArubaWF', 'Aruba.Workflow.ArubaWF.WFCustomer.WFUpdatePreferences'

-- Force cache refresh
update ReloadConfigCache set ReloadCacheKey = convert(varchar(50), getdate(), 126) where ReloadConfigCacheID = 1

commit
