set XACT_ABORT on
begin tran
go

USE ArubaMessageBroker
GO

-- ReloadConfigCache
if not exists (select 1 from ReloadConfigCache where ReloadConfigCacheID = 1) begin
	insert into ReloadConfigCache (ReloadConfigCacheID, ReloadCacheKey) values (1, '1')
end

IF EXISTS(SELECT * FROM MapperWorkflowQueue WHERE WorkflowClassName = 'Aruba.Workflow.Cloud.WFActivateOrdersCloud')
BEGIN 
	UPDATE MapperWorkflowQueue SET IsAsync = NULL, CompanyID = NULL WHERE WorkflowClassName = 'Aruba.Workflow.Cloud.WFActivateOrdersCloud'
END
ELSE
BEGIN 
	exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.Cloud', 'Aruba.Workflow.Cloud.WFActivateOrdersCloud', NULL, NULL, 'CloudAsync' 
END

IF EXISTS(SELECT * FROM MapperWorkflowQueue WHERE WorkflowClassName = 'Aruba.Workflow.Cloud.WFSendCloudViesReport')
BEGIN 
	UPDATE MapperWorkflowQueue SET IsAsync = NULL, CompanyID = NULL WHERE WorkflowClassName = 'Aruba.Workflow.Cloud.WFSendCloudViesReport'
END
ELSE
BEGIN 
	exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.Cloud', 'Aruba.Workflow.Cloud.WFSendCloudViesReport', NULL, NULL, 'CloudAsync'  
END

-- Force cache refresh
update ReloadConfigCache set ReloadCacheKey = convert(varchar(50), getdate(), 126) where ReloadConfigCacheID = 1
GO

commit
go