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
exec USP_AddOrUpdate_MapperWebApiWorkflow 'CustomerDocument', 'PutCustomerDocument', 1, 'Aruba.Workflow.ArubaWF', 'Aruba.Workflow.ArubaWF.CustomerDocument.WFUpdateCustomerDocument'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'CustomerDocument', 'PutConfirmCustomerDocumentChanges', 1, 'Aruba.Workflow.ArubaWF', 'Aruba.Workflow.ArubaWF.CustomerDocument.WFConfirmCustomerDocumentChanges'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'CustomerDocument', 'UpdateCustomerDocumentFileStatus', 1, 'Aruba.Workflow.ArubaWF', 'Aruba.Workflow.ArubaWF.CustomerDocument.WFSetCustomerDocumentFileStatus'

-- Force cache refresh
update ReloadConfigCache set ReloadCacheKey = convert(varchar(50), getdate(), 126) where ReloadConfigCacheID = 1
GO

commit
go