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
exec USP_AddOrUpdate_ConfigQueue 'NotificationFast', 1, 0, 20
exec USP_AddOrUpdate_ConfigQueue 'NotificationAsync', 1, 0, 20


-- MapperWebApiWorkflow (USP_AddOrUpdate_MapperWebApiWorkflow @Controller, @Action, @CompanyID, @WorkflowClassAssembly, @WorkflowClassName)
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Notifications', 'PostSendNotificationEvent', 1, 'Aruba.Workflow.ArubaWF', 'Aruba.Workflow.ArubaWF.WFNotification.WFSendNotificationEvent'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Customer', 'PutRelocateLoginAnagrafica', 1, 'Aruba.Workflow.ArubaWF', 'Aruba.Workflow.ArubaWF.WFCustomer.WFRelocateLoginAnagrafica'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Customer', 'PutCustomerDefaultLanguage', 1, 'Aruba.Workflow.ArubaWF', 'Aruba.Workflow.ArubaWF.WFCustomer.WFUpdateCustomerDefaultLanguage'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Customer', 'PostVIESVatNumberValidation', 1, 'Aruba.Workflow.ArubaWF', 'Aruba.Workflow.ArubaWF.WFCustomer.WFAddOrUpdateVIESVatNumberValidation'

exec USP_AddOrUpdate_MapperWebApiWorkflow 'OrderPayment', 'PostArubaOrderPayment', 1, 'Aruba.Workflow.ArubaWF', 'Aruba.Workflow.ArubaWF.WFOrderPayment.WFSetArubaOrderPayed'


---- MapperWorkflowQueue - (USP_AddOrUpdate_MapperWorkflowQueue @WorkflowClassAssembly, @WorkflowClassName, @CompanyID, @IsAsync, @ConfigQueueName)
exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.ArubaWF', 'Aruba.Workflow.ArubaWF.WFNotification.WFSendNotificationEvent', null, null, 'NotificationFast'
exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.ArubaWF', 'Aruba.Workflow.ArubaWF.WFNotification.WFSendNotificationEvent', null, 1, 'NotificationAsync'


exec USP_AddOrUpdate_MapperWebApiWorkflow 'Order', 'PostOrderCloudRechargeCreditAdmin', 1, 'Aruba.Workflow.Cloud', 'Aruba.Workflow.Cloud.WFSaveOrderCloud'

-- Force cache refresh
update ReloadConfigCache set ReloadCacheKey = convert(varchar(50), getdate(), 126) where ReloadConfigCacheID = 1
GO

commit
go