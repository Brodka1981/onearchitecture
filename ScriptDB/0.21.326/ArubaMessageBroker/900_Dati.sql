set XACT_ABORT on
begin tran
go

-- ReloadConfigCache
if not exists (select 1 from ReloadConfigCache where ReloadConfigCacheID = 1) begin
	insert into ReloadConfigCache (ReloadConfigCacheID, ReloadCacheKey) values (1, '1')
end

exec USP_AddOrUpdate_MapperWebApiWorkflow 'Payment', 'DeleteDevice', 1, 'Aruba.Workflow.ArubaWF', 'Aruba.Workflow.ArubaWF.WFPayment.WFDeleteDevice'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Payment', 'PutReplaceDevicePayment', 1, 'Aruba.Workflow.ArubaWF', 'Aruba.Workflow.ArubaWF.WFPayment.WFReplaceDevicePayment'

-- Force cache refresh
update ReloadConfigCache set ReloadCacheKey = convert(varchar(50), getdate(), 126) where ReloadConfigCacheID = 1
GO

commit