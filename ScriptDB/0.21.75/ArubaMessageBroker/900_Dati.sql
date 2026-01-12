set XACT_ABORT on
begin tran
go

USE ArubaMessageBroker
GO

-- ReloadConfigCache
if not exists (select 1 from ReloadConfigCache where ReloadConfigCacheID = 1) begin
	insert into ReloadConfigCache (ReloadConfigCacheID, ReloadCacheKey) values (1, '1')
end

exec USP_AddOrUpdate_ConfigQueue 'Office365Fast', 1, 0, 20
exec USP_AddOrUpdate_ConfigQueue 'Office365Async', 1, 0, 5


-- MapperWebApiWorkflow (USP_AddOrUpdate_MapperWebApiWorkflow @Controller, @Action, @CompanyID, @WorkflowClassAssembly, @WorkflowClassName)
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Order', 'PostOrderOffice365', 1, 'Aruba.Workflow.Office365', 'Aruba.Workflow.Office365.Order.WFSaveOrderOffice365'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Office365', 'PutChangeOffice365ServiceEmailAddress', 1, 'Aruba.Workflow.Office365', 'Aruba.Workflow.Office365.Management.WFChangeOffice365ServiceEmailAddress'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Office365', 'PostOffice365ServiceNote', 1, 'Aruba.Workflow.Office365', 'Aruba.Workflow.Office365.Management.WFCreateOffice365ServiceNote'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Office365', 'PostOffice365Service', 1, 'Aruba.Workflow.Office365', 'Aruba.Workflow.Office365.Management.WFCreateOffice365'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Office365', 'PutChangeOffice365ServiceStatus', 1, 'Aruba.Workflow.Office365', 'Aruba.Workflow.Office365.Management.WFChangeOffice365ServiceStatus'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Order', 'PutOrderOffice365', 1, 'Aruba.Workflow.Office365', 'Aruba.Workflow.Office365.Order.WFModifyOrder'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Customer', 'PutCustomerDefaultLanguage', 1, 'Aruba.Workflow.ArubaWF', 'Aruba.Workflow.ArubaWF.WFCustomer.WFUpdateCustomerDefaultLanguage'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'OrderPayment', 'PostArubaOrderPayment', 1, 'Aruba.Workflow.ArubaWF', 'Aruba.Workflow.ArubaWF.WFOrderPayment.WFSetArubaOrderPayed'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Office365', 'PutChangeOffice365MicrosoftData', 1, 'Aruba.Workflow.Office365', 'Aruba.Workflow.Office365.Management.WFChangeOffice365MicrosoftData'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Payment', 'PutAutomaticRenewal', 1, 'Aruba.Workflow.ArubaWF', 'Aruba.Workflow.ArubaWF.WFPayment.WFPutAutomaticRenewal'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Office365', 'PutSuspendOffice365Service', 1, 'Aruba.Workflow.Office365', 'Aruba.Workflow.Office365.Management.WFSuspendOffice365Service'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Office365', 'PutActivateOffice365Service', 1, 'Aruba.Workflow.Office365', 'Aruba.Workflow.Office365.Management.WFActivateOffice365Service'

-- MapperWorkflowQueue - (USP_AddOrUpdate_MapperWorkflowQueue @WorkflowClassAssembly, @WorkflowClassName, @CompanyID, @IsAsync, @ConfigQueueName)
exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.Office365', null, null, null, 'Office365Fast'
exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.Office365', null, null, 1, 'Office365Async'

-- Force cache refresh
update ReloadConfigCache set ReloadCacheKey = convert(varchar(50), getdate(), 126) where ReloadConfigCacheID = 1
GO

commit
go