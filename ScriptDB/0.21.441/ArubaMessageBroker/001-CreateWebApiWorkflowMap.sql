set XACT_ABORT on
BEGIN TRANSACTION
go

use ArubaMessageBroker
go

exec USP_AddOrUpdate_MapperWebApiWorkflow 
	'Abuse', 
	'SetAbuseBlockVM', 
	1, 
	'Aruba.Workflow.Cloud',
	'Aruba.Workflow.Cloud.WFAbuseBlockVM'

go

commit
go