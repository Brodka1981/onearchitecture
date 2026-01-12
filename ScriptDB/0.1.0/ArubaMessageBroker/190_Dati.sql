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
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Customer', 'PostCustomer', null, 'Aruba.Workflow.ArubaWF', 'Aruba.Workflow.ArubaWF.WFCustomer.WFRegisterCustomer'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Customer', 'PutCustomer', null, 'Aruba.Workflow.ArubaWF', 'Aruba.Workflow.ArubaWF.WFCustomer.WFUpdateCustomer'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Contract', 'PutContractSignature', null, 'Aruba.Workflow.ArubaWF', 'Aruba.Workflow.ArubaWF.WFContract.WFUpdateContractSignature'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Contract', 'PostContractSignature', null, 'Aruba.Workflow.ArubaWF', 'Aruba.Workflow.ArubaWF.WFContract.WFAddContractSignature'
exec USP_AddOrUpdate_MapperWebApiWorkflow 'Order', 'PostOrderDedicatedServers', null, 'Aruba.Workflow.ArubaWF.DcServices', 'Aruba.Workflow.ArubaWF.DcServices.WFOrder.WFSaveOrderDedicatedServers'

-- Force cache refresh
update ReloadConfigCache set ReloadCacheKey = convert(varchar(50), getdate(), 126) where ReloadConfigCacheID = 1

commit

