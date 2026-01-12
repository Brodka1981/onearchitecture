set XACT_ABORT on
BEGIN TRANSACTION
go

use ArubaMessageBroker
go

exec USP_AddOrUpdate_MapperWebApiWorkflow 
	'CloudComputing', 
	'DeactivateCloudService', 
	null, 
	'Aruba.Workflow.Cloud',
	'Aruba.Workflow.Cloud.WFDeactivateCloudService'

go

commit
go