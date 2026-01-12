set XACT_ABORT on
begin tran
go

USE ArubaMessageBroker
GO

-- ReloadConfigCache
if not exists (select 1 from ReloadConfigCache where ReloadConfigCacheID = 1) begin
	insert into ReloadConfigCache (ReloadConfigCacheID, ReloadCacheKey) values (1, '1')
end


-- MapperWebApiWorkflow (USP_AddOrUpdate_MapperWebApiWorkflow @Controller, @Action, @CompanyID, @WorkflowClassAssembly, @WorkflowClassName)
exec USP_AddOrUpdate_MapperWebApiWorkflow 'AutoRecharge', 'SetCloudAutoRecharge', 1, 'Aruba.Workflow.Cloud', 'Aruba.Workflow.Cloud.WFSetCloudAutoRecharge'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'AutoRecharge', 'MakeCloudAutoRecharge', 1, 'Aruba.Workflow.Cloud', 'Aruba.Workflow.Cloud.WFMakeCloudAutoRecharge'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Payment', 'PostDevicePayment', 1, 'Aruba.Workflow.ArubaWF', 'Aruba.Workflow.ArubaWF.WFPayment.WFPostDevicePayment'

exec USP_AddOrUpdate_MapperWebApiWorkflow 'CloudComputing', 'SetCreditThresholdReached', 1, 'Aruba.Workflow.Cloud', 'Aruba.Workflow.Cloud.WFCloudCreditNotification'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'CloudComputing', 'SetCreditExhausted', 1, 'Aruba.Workflow.Cloud', 'Aruba.Workflow.Cloud.WFCloudCreditNotification'

-- Force cache refresh
update ReloadConfigCache set ReloadCacheKey = convert(varchar(50), getdate(), 126) where ReloadConfigCacheID = 1
GO

commit
go