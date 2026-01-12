set XACT_ABORT on
begin tran
go

USE ArubaMessageBroker
GO

-- ReloadConfigCache
if not exists (select 1 from ReloadConfigCache where ReloadConfigCacheID = 1) begin
	insert into ReloadConfigCache (ReloadConfigCacheID, ReloadCacheKey) values (1, '1')
end

exec USP_AddOrUpdate_ConfigQueue 'ESecFast', 1, 0, 20
exec USP_AddOrUpdate_ConfigQueue 'ESecAsync', 1, 0, 5

exec USP_AddOrUpdate_MapperWebApiWorkflow 'DocFly', 'GetQuota', 1, 'Aruba.Workflow.ESecurity', 'Aruba.Workflow.ESecurity.DocFly.WFGetQuota'

exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.ESecurity', null, null, null, 'ESecFast'
exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.ESecurity', null, null, 1, 'ESecAsync'

-- Force cache refresh
update ReloadConfigCache set ReloadCacheKey = convert(varchar(50), getdate(), 126) where ReloadConfigCacheID = 1
GO

commit
go