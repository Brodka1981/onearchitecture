set XACT_ABORT on
begin tran
go

-- ReloadConfigCache
if not exists (select 1 from ReloadConfigCache where ReloadConfigCacheID = 1) begin
	insert into ReloadConfigCache (ReloadConfigCacheID, ReloadCacheKey) values (1, '1')
end

-- ConfigQueue - (USP_AddOrUpdate_ConfigQueue @Name, @IsEnabled, @IsDefault, @ConsumerInstances, @DeadLetterQueueTTLSec = 600)
exec USP_AddOrUpdate_ConfigQueue 'Default', 1, 1, 15
exec USP_AddOrUpdate_ConfigQueue 'Test', 1, 0, 2
exec USP_AddOrUpdate_ConfigQueue 'CommonFast', 1, 0, 50
exec USP_AddOrUpdate_ConfigQueue 'CommonAsync', 1, 0, 5
exec USP_AddOrUpdate_ConfigQueue 'DcServicesFast', 1, 0, 20
exec USP_AddOrUpdate_ConfigQueue 'DcServicesAsync', 1, 0, 5
exec USP_AddOrUpdate_ConfigQueue 'ESecFast', 1, 0, 50
exec USP_AddOrUpdate_ConfigQueue 'ESecAsync', 1, 0, 5
exec USP_AddOrUpdate_ConfigQueue 'BillingFast', 1, 0, 20
exec USP_AddOrUpdate_ConfigQueue 'BillingAsync', 1, 0, 5

-- WorkflowOperationOption - (USP_AddOrUpdate_WorkflowOperationOption @WorkflowClassName, @OperationClassName, @CompanyID, @MaxAttemps, @NextAttempDelaySec)
exec USP_AddOrUpdate_WorkflowOperationOption null, null, null, 30, 600
exec USP_AddOrUpdate_WorkflowOperationOption 'Aruba.Workflow.ArubaWF.WFOrder.WFProcessOrder', null, null, 1000000000, 600
exec USP_AddOrUpdate_WorkflowOperationOption 'Aruba.Workflow.ArubaWF.WFPayment.WFRechargeCbaCreditAccount', null, null, 1000000000, 600 

-- MapperWorkflowQueue - (USP_AddOrUpdate_MapperWorkflowQueue @WorkflowClassAssembly, @WorkflowClassName, @CompanyID, @IsAsync, @ConfigQueueName)
exec USP_AddOrUpdate_MapperWorkflowQueue null, null, null, null, 'Default'
exec USP_AddOrUpdate_MapperWorkflowQueue "Aruba.Workflow.ArubaWF", 'Aruba.Workflow.ArubaWF.WFDummy.WFCreateDummy', null, null, 'Test'
exec USP_AddOrUpdate_MapperWorkflowQueue "Aruba.Workflow.ArubaWF", null, null, null, 'CommonFast'
exec USP_AddOrUpdate_MapperWorkflowQueue "Aruba.Workflow.ArubaWF", "Aruba.Workflow.ArubaWF.WFContract.WFUpdateContractSignature", null, 1, 'CommonAsync'
exec USP_AddOrUpdate_MapperWorkflowQueue "Aruba.Workflow.ArubaWF", "Aruba.Workflow.ArubaWF.WFContract.WFAddContractSignature", null, 1, 'CommonAsync'
exec USP_AddOrUpdate_MapperWorkflowQueue "Aruba.Workflow.ArubaWF.DcServices", null, null, null, 'DcServicesFast'
exec USP_AddOrUpdate_MapperWorkflowQueue "Aruba.Workflow.ArubaWF.DcServices", "Aruba.Workflow.ArubaWF.DcServices.WFOrder.WFSendMailForOrder", null, 1, 'DcServicesAsync'
exec USP_AddOrUpdate_MapperWorkflowQueue "Aruba.Workflow.ArubaWF.ESec", null, null, null, 'ESecFast'
exec USP_AddOrUpdate_MapperWorkflowQueue "Aruba.Workflow", "Aruba.Workflow.WFSendEvent", null, null, 'CommonFast'
exec USP_AddOrUpdate_MapperWorkflowQueue "Aruba.Workflow.ArubaWF.Billing", null, null, null, 'BillingAsync'

-- MapperWebApiWorkflow (USP_AddOrUpdate_MapperWebApiWorkflow @Controller, @Action, @CompanyID, @WorkflowClassAssembly, @WorkflowClassName)
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Dummy', 'Post', null, 'Aruba.Workflow.ArubaWF', 'Aruba.Workflow.ArubaWF.WFDummy.WFCreateDummy'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Dummy', 'Put', null, 'Aruba.Workflow.ArubaWF', 'Aruba.Workflow.ArubaWF.WFDummy.WFCreateDummy'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Dummy', 'Delete', null, 'Aruba.Workflow.ArubaWF', 'Aruba.Workflow.ArubaWF.WFDummy.WFCreateDummy'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Dummy', 'PostCustom', null, 'Aruba.Workflow.ArubaWF', 'Aruba.Workflow.ArubaWF.WFDummy.WFCreateDummy'

exec USP_AddOrUpdate_MapperWebApiWorkflow 'Authentication', 'PostPasswordResetRequest', null, 'Aruba.Workflow.ArubaWF', 'Aruba.Workflow.ArubaWF.WFAuthentication.WFPasswordResetRequestNewArch'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Authentication', 'PostPasswordResetRequestOldArch', null, 'Aruba.Workflow.ArubaWF', 'Aruba.Workflow.ArubaWF.WFAuthentication.WFPasswordResetRequest'

exec USP_AddOrUpdate_MapperWebApiWorkflow 'Brand', 'PutBrandPriceList', 4, 'Aruba.Workflow.ArubaWF', 'Aruba.Workflow.ArubaWF.WFBrand.WFUpdateBrandPriceList'

exec USP_AddOrUpdate_MapperWebApiWorkflow 'Customer', 'PostCustomer', 4, 'Aruba.Workflow.ArubaWF', 'Aruba.Workflow.ArubaWF.WFCustomer.WFRegisterCustomerNewArch'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Customer', 'PostCustomer', null, 'Aruba.Workflow.ArubaWF', 'Aruba.Workflow.ArubaWF.WFCustomer.WFRegisterCustomer'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Customer', 'PutCustomer', 4, 'Aruba.Workflow.ArubaWF', 'Aruba.Workflow.ArubaWF.WFCustomer.WFUpdateCustomerNewArch'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Customer', 'PutCustomer', null, 'Aruba.Workflow.ArubaWF', 'Aruba.Workflow.ArubaWF.WFCustomer.WFUpdateCustomer'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Customer', 'PostCustomerHintsRequest', 4, 'Aruba.Workflow.ArubaWF', 'Aruba.Workflow.ArubaWF.WFCustomer.WFRegisterCustomerHintsRequest'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Customer', 'PutCustomerPriceList', 4, 'Aruba.Workflow.ArubaWF', 'Aruba.Workflow.ArubaWF.WFCustomer.WFUpdateCustomerPriceList'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Customer', 'PostUsernameRemindRequest', 4, 'Aruba.Workflow.ArubaWF', 'Aruba.Workflow.ArubaWF.WFCustomer.WFRemindUsernames'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Customer', 'PostPreferences', null, 'Aruba.Workflow.ArubaWF', 'Aruba.Workflow.ArubaWF.WFCustomer.WFUpdatePreferences'

exec USP_AddOrUpdate_MapperWebApiWorkflow 'Sales', 'PostPriceList', 4, 'Aruba.Workflow.ArubaWF', 'Aruba.Workflow.ArubaWF.WFSales.WFPostPriceList'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Sales', 'PutPriceList', 4, 'Aruba.Workflow.ArubaWF', 'Aruba.Workflow.ArubaWF.WFSales.WFPutPriceList'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Sales', 'PostPriceListElement', 4, 'Aruba.Workflow.ArubaWF', 'Aruba.Workflow.ArubaWF.WFSales.WFPostPriceListElement'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Sales', 'PutPriceListElement', 4, 'Aruba.Workflow.ArubaWF', 'Aruba.Workflow.ArubaWF.WFSales.WFPutPriceListElement'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Sales', 'PostPriceModifierRule', 4, 'Aruba.Workflow.ArubaWF', 'Aruba.Workflow.ArubaWF.WFSales.WFPostPriceModifierRule'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Sales', 'PutPriceModifierRule', 4, 'Aruba.Workflow.ArubaWF', 'Aruba.Workflow.ArubaWF.WFSales.WFPutPriceModifierRule'

exec USP_AddOrUpdate_MapperWebApiWorkflow 'Order', 'PostOrder', 4, 'Aruba.Workflow.ArubaWF', 'Aruba.Workflow.ArubaWF.WFOrder.WFRegisterOrder'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Order', 'PutOrder', 4, 'Aruba.Workflow.ArubaWF', 'Aruba.Workflow.ArubaWF.WFOrder.WFModifyOrder'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Order', 'PutOrderAdmin', 4, 'Aruba.Workflow.ArubaWF', 'Aruba.Workflow.ArubaWF.WFOrder.WFModifyOrder'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Order', 'PostOrderDedicatedServers', null, 'Aruba.Workflow.ArubaWF.DcServices', 'Aruba.Workflow.ArubaWF.DcServices.WFOrder.WFSaveOrderDedicatedServers'

exec USP_AddOrUpdate_MapperWebApiWorkflow 'Contract', 'PutContractSignature', null, 'Aruba.Workflow.ArubaWF', 'Aruba.Workflow.ArubaWF.WFContract.WFUpdateContractSignature'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Contract', 'PostContractSignature', null, 'Aruba.Workflow.ArubaWF', 'Aruba.Workflow.ArubaWF.WFContract.WFAddContractSignature'

exec USP_AddOrUpdate_MapperWebApiWorkflow 'Notification', 'PostNotificationEvent', 4, 'Aruba.Workflow.ArubaWF', 'Aruba.Workflow.ArubaWF.WFNotification.WFSendNotificationEvent'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Notifications', 'PutReadNotificationEvent', null, 'Aruba.Workflow.ArubaWF', 'Aruba.Workflow.ArubaWF.WFNotification.WFPutReadNotificationEvent'

exec USP_AddOrUpdate_MapperWebApiWorkflow 'Payment', 'DeleteCreditCard', 4, 'Aruba.Workflow.ArubaWF', 'Aruba.Workflow.ArubaWF.WFPayment.WFDeleteCreditCard'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Payment', 'PostCreditCardPayment', 4, 'Aruba.Workflow.ArubaWF', 'Aruba.Workflow.ArubaWF.WFPayment.WFPostCreditCardPayment'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Payment', 'PostPaymentFile', 4, 'Aruba.Workflow.ArubaWF', 'Aruba.Workflow.ArubaWF.WFPayment.WFPostPaymentFile'

exec USP_AddOrUpdate_MapperWebApiWorkflow 'ServiceContract', 'PutServiceContractStatusAdmin', 4, 'Aruba.Workflow.ArubaWF', 'Aruba.Workflow.ArubaWF.WFServiceContract.WFPutServiceContractStatusAdmin'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'ServiceContract', 'PutServiceContractElementStatusAdmin', 4, 'Aruba.Workflow.ArubaWF', 'Aruba.Workflow.ArubaWF.WFServiceContract.WFPutServiceContractElementStatusAdmin'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'ServiceContract', 'PostServiceContractNoteAdmin', 4, 'Aruba.Workflow.ArubaWF', 'Aruba.Workflow.ArubaWF.WFServiceContract.WFPostServiceContractNoteAdmin'

exec USP_AddOrUpdate_MapperWebApiWorkflow 'Customer', 'PostCustomerBirthDataAdmin', 1, 'Aruba.Workflow.ArubaWF', 'Aruba.Workflow.ArubaWF.WFCustomer.WFUpdateCustomerBirthData'

-- EventSubscriber - USP_AddOrUpdate_EventSubscriber @EventName, @CompanyCode, @BrandCode, @UserName, @WorkflowClassAssembly, @WorkflowClassName
exec USP_AddOrUpdate_EventSubscriber 'evt.OrderProcessable', null, null, null, 'Aruba.Workflow.ArubaWF.Billing', 'Aruba.Workflow.ArubaWF.Billing.WFBillingInsertOrder'
exec USP_AddOrUpdate_EventSubscriber 'evt.PaymentOrderProcessable', null, null, null, 'Aruba.Workflow.ArubaWF.Billing', 'Aruba.Workflow.ArubaWF.Billing.WFBillingInsertOrderPayment'

-- Force cache refresh
update ReloadConfigCache set ReloadCacheKey = convert(varchar(50), getdate(), 126) where ReloadConfigCacheID = 1
GO

commit