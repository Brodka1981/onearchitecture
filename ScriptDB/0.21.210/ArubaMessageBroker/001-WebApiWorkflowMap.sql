set XACT_ABORT on
BEGIN TRANSACTION
go

use ArubaMessageBroker
go

exec USP_AddOrUpdate_MapperWebApiWorkflow 
	'Contact', 
	'PostAskmeContactRequest', 
	1, 
	'Aruba.Workflow.ArubaWF',
	'Aruba.Workflow.ArubaWF.WFNotification.WFSendAskmeNotification'

go

commit
go