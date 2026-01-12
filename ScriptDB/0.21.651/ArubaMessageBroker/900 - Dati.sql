use ArubaMessageBroker
go

set XACT_ABORT on
begin tran
go

-- ReloadConfigCache
if not exists (select 1 from ReloadConfigCache where ReloadConfigCacheID = 1) begin
	insert into ReloadConfigCache (ReloadConfigCacheID, ReloadCacheKey) values (1, '1')
end

exec USP_AddOrUpdate_MapperWebApiWorkflow 'Monitor', 'PingVolatile', null, 'Aruba.Workflow.ArubaWF', 'Aruba.Workflow.ArubaWF.WFMonitor.WFPing'

exec USP_AddOrUpdate_MapperWebApiWorkflow 'Dummy', 'PostVolatile', null, 'Aruba.Workflow.ArubaWF.WFDummy', 'Aruba.Workflow.ArubaWF.WFDummy.WFCreateDummy'


-- Force cache refresh
update ReloadConfigCache set ReloadCacheKey = convert(varchar(50), getdate(), 126) where ReloadConfigCacheID = 1
GO

commit