set XACT_ABORT on
BEGIN TRANSACTION
go

use ArubaMessageBroker
go


-- ReloadConfigCache
if not exists (select 1 from ReloadConfigCache where ReloadConfigCacheID = 1) begin
    insert into ReloadConfigCache (ReloadConfigCacheID, ReloadCacheKey) values (1, '1')
end
 
-- CONNECTIVITY

-- ConfigQueue - (USP_AddOrUpdate_ConfigQueue @Name, @IsEnabled, @IsDefault, @ConsumerInstances, @DeadLetterQueueTTLSec = 600)
exec USP_AddOrUpdate_ConfigQueue 'ConnectivityFast', 1, 0, 20
exec USP_AddOrUpdate_ConfigQueue 'ConnectivityAsync', 1, 0, 20


exec USP_AddOrUpdate_MapperWebApiWorkflow 
	'Order', 
	'PostOrderConnectivity', 
	1, 
	'Aruba.Workflow.Connectivity',
	'Aruba.Workflow.Connectivity.WFSaveOrderConnectivity'
go

exec USP_AddOrUpdate_MapperWebApiWorkflow 
	'AutoRenew', 
	'SetConnectivityAutoRenew', 
	1, 
	'Aruba.Workflow.Connectivity',
	'Aruba.Workflow.Connectivity.WFSetConnectivityAutoRenew'
go

exec USP_AddOrUpdate_MapperWebApiWorkflow 
	'Connectivity', 
	'ImportConnectivityAddresses', 
	1, 
	'Aruba.Workflow.Connectivity',
	'Aruba.Workflow.Connectivity.WFImportConnectivityAddresses'
go

exec USP_AddOrUpdate_MapperWebApiWorkflow 
	'CustomerAreaConnectivity', 
	'SetLineActivation', 
	1, 
	'Aruba.Workflow.Connectivity',
	'Aruba.Workflow.Connectivity.WFChangeFiberActivationAppointmentDate'
go

exec USP_AddOrUpdate_MapperWebApiWorkflow 
	'OpenFiberDeliveryNotice', 
	'PostCompletionOrder', 
	1, 
	'Aruba.Workflow.Connectivity',
	'Aruba.Workflow.Connectivity.WFProcessOFDeliveryCompletionOrderNotice'
go

exec USP_AddOrUpdate_MapperWebApiWorkflow 
	'OpenFiberDeliveryNotice', 
	'PostReschedule', 
	1, 
	'Aruba.Workflow.Connectivity',
	'Aruba.Workflow.Connectivity.WFProcessOFDeliveryRescheduleNotice'
go

exec USP_AddOrUpdate_MapperWebApiWorkflow 
	'OpenFiberDeliveryNotice', 
	'PostStatusUpdate', 
	1, 
	'Aruba.Workflow.Connectivity',
	'Aruba.Workflow.Connectivity.WFProcessOFDeliveryStatusUpdateNotice'
go

exec USP_AddOrUpdate_MapperWebApiWorkflow
	'FiberService',
	'StartNewActivation',
	1,
	'Aruba.Workflow.Connectivity',
	'Aruba.Workflow.Connectivity.WFStartFiberActivation'
go

exec USP_AddOrUpdate_MapperWebApiWorkflow
	'FiberService',
	'ResumeActivation',
	1,
	'Aruba.Workflow.Connectivity',
	'Aruba.Workflow.Connectivity.WFResumeFiberActivation'
go

exec USP_AddOrUpdate_MapperWebApiWorkflow
	'FiberService',
	'CancelActivation',
	1,
	'Aruba.Workflow.Connectivity',
	'Aruba.Workflow.Connectivity.WFCancelFiberActivation'
go

exec USP_AddOrUpdate_MapperWebApiWorkflow
	'FiberService',
	'ChangeActivationAppointmentDate',
	1,
	'Aruba.Workflow.Connectivity',
	'Aruba.Workflow.Connectivity.WFChangeFiberActivationAppointmentDate'
go

exec USP_AddOrUpdate_MapperWebApiWorkflow
	'FiberService',
	'StartModification',
	1,
	'Aruba.Workflow.Connectivity',
	'Aruba.Workflow.Connectivity.WFStartFiberModification'
go

exec USP_AddOrUpdate_MapperWebApiWorkflow
	'FiberService',
	'StartDeactivation',
	1,
	'Aruba.Workflow.Connectivity',
	'Aruba.Workflow.Connectivity.WFStartFiberDeactivation'
go

exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.Connectivity', null, null, null, 'ConnectivityFast'
exec USP_AddOrUpdate_MapperWorkflowQueue 'Aruba.Workflow.Connectivity', null, null, 1, 'ConnectivityAsync'

-- DELIVERY

exec USP_AddOrUpdate_MapperWebApiWorkflow 
	'ServiceNote', 
	'PostNote', 
	1, 
	'Aruba.Workflow.ArubaWF.Delivery',
	'Aruba.Workflow.ArubaWF.Delivery.WFServiceNote.WFInsertServiceNote'
go

-- Force cache refresh
update ReloadConfigCache set ReloadCacheKey = convert(varchar(50), getdate(), 126) where ReloadConfigCacheID = 1
GO

commit