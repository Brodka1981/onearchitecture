set XACT_ABORT on
begin tran
go

USE ArubaMessageBroker
GO

DECLARE @NextAttempDelaySec INT = 300
IF((SELECT @@servername) = '220-DEV-DB2')
	SET @NextAttempDelaySec = 100

-- ReloadConfigCache
if not exists (select 1 from ReloadConfigCache where ReloadConfigCacheID = 1) begin
	insert into ReloadConfigCache (ReloadConfigCacheID, ReloadCacheKey) values (1, '1')
end

--1 Aggiungere coda
EXEC USP_AddOrUpdate_ConfigQueue 'CloudAutorecharge', 1, 0, 5, @NextAttempDelaySec

--2 Aggiungere wf alla coda
EXEC USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.Cloud', 'Aruba.Workflow.Cloud.WFCloudAutoRecharge', NULL, NULL, 'CloudAutorecharge'

EXEC USP_AddOrUpdate_WorkflowOperationOption 'Aruba.Workflow.Cloud.WFCloudAutoRecharge', NULL, NULL, 5, @NextAttempDelaySec

-- Force cache refresh
update ReloadConfigCache set ReloadCacheKey = convert(varchar(50), getdate(), 126) where ReloadConfigCacheID = 1
GO

commit
go