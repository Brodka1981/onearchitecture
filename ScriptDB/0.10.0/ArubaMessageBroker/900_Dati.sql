set XACT_ABORT on
begin tran
go

USE ArubaMessageBroker
GO

-- ReloadConfigCache
if not exists (select 1 from ReloadConfigCache where ReloadConfigCacheID = 1) begin
	insert into ReloadConfigCache (ReloadConfigCacheID, ReloadCacheKey) values (1, '1')
end

-- ConfigQueue - (USP_AddOrUpdate_ConfigQueue @Name, @IsEnabled, @IsDefault, @ConsumerInstances, @DeadLetterQueueTTLSec = 600)
exec USP_AddOrUpdate_ConfigQueue 'CommServicesFast', 1, 0, 20
exec USP_AddOrUpdate_ConfigQueue 'CommServicesAsync', 1, 0, 5
exec USP_AddOrUpdate_ConfigQueue 'DeliveryFast', 1, 0, 20
exec USP_AddOrUpdate_ConfigQueue 'DeliveryAsync', 1, 0, 20


-- MapperWebApiWorkflow (USP_AddOrUpdate_MapperWebApiWorkflow @Controller, @Action, @CompanyID, @WorkflowClassAssembly, @WorkflowClassName)
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Order', 'PostOrderOffice365', 1, 'Aruba.Workflow.CommServices', 'Aruba.Workflow.CommServices.WFSaveOrderOffice365'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Office365', 'PostOffice365Service', 1, 'Aruba.Workflow.ArubaWF.Delivery', 'Aruba.Workflow.ArubaWF.Delivery.WFCreateOffice365'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Office365', 'PutChangeOffice365ServiceStatus', 1, 'Aruba.Workflow.ArubaWF.Delivery', 'Aruba.Workflow.ArubaWF.Delivery.WFOffice365.WFChangeOffice365ServiceStatus'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Office365', 'PutChangeOffice365ServiceNote', 1, 'Aruba.Workflow.ArubaWF.Delivery', 'Aruba.Workflow.ArubaWF.Delivery.WFOffice365.WFChangeOffice365ServiceNote'

--email address update WF
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Office365', 'PutChangeOffice365ServiceEmailAddress', 1, 'Aruba.Workflow.ArubaWF.Delivery', 'Aruba.Workflow.ArubaWF.Delivery.WFOffice365.WFChangeOffice365ServiceEmailAddress'


-- MapperWorkflowQueue - (USP_AddOrUpdate_MapperWorkflowQueue @WorkflowClassAssembly, @WorkflowClassName, @CompanyID, @IsAsync, @ConfigQueueName)
exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.CommServices', null, null, null, 'CommServicesFast'
exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.CommServices', null, null, 1, 'CommServicesAsync'

exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.ArubaWF.Delivery', null, null, null, 'DeliveryFast'
exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.ArubaWF.Delivery', null, null, 1, 'DeliveryAsync'


-- Force cache refresh
update ReloadConfigCache set ReloadCacheKey = convert(varchar(50), getdate(), 126) where ReloadConfigCacheID = 1
GO

commit