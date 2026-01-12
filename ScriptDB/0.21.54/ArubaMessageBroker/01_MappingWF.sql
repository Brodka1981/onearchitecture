set XACT_ABORT on
begin tran
go

USE ArubaMessageBroker
GO

-- ReloadConfigCache
if not exists (select 1 from ReloadConfigCache where ReloadConfigCacheID = 1) begin
	insert into ReloadConfigCache (ReloadConfigCacheID, ReloadCacheKey) values (1, '1')
end


exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.Infrastructure.WFNotification.WFDeliveryDataSync', null, null, 'InfrastructureFast'
exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.Operator', 'Aruba.Workflow.Operator.Infrastructure.WFNotification.WFDeliveryDataSync', null, 1, 'InfrastructureAsync'



-- Force cache refresh
update ReloadConfigCache set ReloadCacheKey = convert(varchar(50), getdate(), 126) where ReloadConfigCacheID = 1
GO

commit
go