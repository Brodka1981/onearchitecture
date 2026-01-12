set XACT_ABORT on
begin tran
go

USE ArubaMessageBroker
GO

-- ReloadConfigCache
if not exists (select 1 from ReloadConfigCache where ReloadConfigCacheID = 1) begin
	insert into ReloadConfigCache (ReloadConfigCacheID, ReloadCacheKey) values (1, '1')
end

exec USP_AddOrUpdate_MapperWebApiWorkflow 'CommercialContract', 'PostContractServiceMetadata', 1, 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.WFInsertContractServiceMetadata'

exec USP_AddOrUpdate_MapperWebApiWorkflow 'CommercialContract', 'PostMarkServiceExternal', 1, 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.WFMarkServiceExternal'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'CommercialContract', 'PostCancelService', 1, 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.WFCancelService'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'CommercialContract', 'PostMarkItemExternal', 1, 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.WFMarkItemExternal'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'CommercialContract', 'PostCancelItem', 1, 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.WFCancelItem'

-- Force cache refresh
update ReloadConfigCache set ReloadCacheKey = convert(varchar(50), getdate(), 126) where ReloadConfigCacheID = 1
GO

commit
go