set XACT_ABORT on
begin tran
go

USE ArubaMessageBroker
GO

-- ReloadConfigCache
if not exists (select 1 from ReloadConfigCache where ReloadConfigCacheID = 1) begin
	insert into ReloadConfigCache (ReloadConfigCacheID, ReloadCacheKey) values (1, '1')
end

exec USP_AddOrUpdate_MapperWebApiWorkflow 'CommercialContract', 'PostOperatorAddress', 1, 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.WFInsertOperatorAddress'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'CommercialContract', 'PutOperatorAddress', 1, 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.WFUpdateOperatorAddress'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'CommercialContract', 'DeleteOperatorAddress', 1, 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.WFDeleteOperatorAddress'


-- Force cache refresh
update ReloadConfigCache set ReloadCacheKey = convert(varchar(50), getdate(), 126) where ReloadConfigCacheID = 1
GO

commit