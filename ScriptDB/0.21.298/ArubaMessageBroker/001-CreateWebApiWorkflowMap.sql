set XACT_ABORT on
BEGIN TRANSACTION
go

use ArubaMessageBroker
go

exec USP_AddOrUpdate_MapperWebApiWorkflow 
	'Abuse', 
	'PostAbuseCloud', 
	1, 
	'Aruba.Workflow.Cloud',
	'Aruba.Workflow.Cloud.WFInsertAbuseCloud'

go

exec USP_AddOrUpdate_MapperWebApiWorkflow 
	'Abuse', 
	'PutAbuseCloud', 
	1, 
	'Aruba.Workflow.Cloud',
	'Aruba.Workflow.Cloud.WFUpdateAbuseCloud'

go

exec USP_AddOrUpdate_MapperWebApiWorkflow 
	'Abuse', 
	'PutAbuseCloud_IP', 
	1, 
	'Aruba.Workflow.Cloud',
	'Aruba.Workflow.Cloud.WFUpdateAbuseCloudIP'

go
exec USP_AddOrUpdate_MapperWebApiWorkflow 
	'Abuse', 
	'PutAbuseCloud_Note', 
	1, 
	'Aruba.Workflow.Cloud',
	'Aruba.Workflow.Cloud.WFUpdateAbuseCloudNota'

go

exec USP_AddOrUpdate_MapperWebApiWorkflow 
	'Abuse', 
	'PostAbuseCloud_Note', 
	1, 
	'Aruba.Workflow.Cloud',
	'Aruba.Workflow.Cloud.WFAddAbuseCloudNote'

go

exec USP_AddOrUpdate_MapperWebApiWorkflow 
	'Abuse', 
	'PostAbuseCloud_IP', 
	1, 
	'Aruba.Workflow.Cloud',
	'Aruba.Workflow.Cloud.WFAddAbuseCloudIP'

go

exec USP_AddOrUpdate_MapperWebApiWorkflow 
	'Abuse', 
	'DeleteAbuseCloud_IP', 
	1, 
	'Aruba.Workflow.Cloud',
	'Aruba.Workflow.Cloud.WFDelAbuseCloudIP'

go

exec USP_AddOrUpdate_MapperWebApiWorkflow 
	'Abuse', 
	'DeleteAbuseCloud_Note', 
	1, 
	'Aruba.Workflow.Cloud',
	'Aruba.Workflow.Cloud.WFDelAbuseCloudNote'

go

exec USP_AddOrUpdate_MapperWebApiWorkflow 
	'Abuse', 
	'DeleteAbuseCloud', 
	1, 
	'Aruba.Workflow.Cloud',
	'Aruba.Workflow.Cloud.WFDelAbuseCloud'

go

exec USP_AddOrUpdate_MapperWebApiWorkflow 
	'Abuse', 
	'SetUserSuspended', 
	1, 
	'Aruba.Workflow.Cloud',
	'Aruba.Workflow.Cloud.WFAbuseSuspendUser'

go

exec USP_AddOrUpdate_MapperWebApiWorkflow 
	'Abuse', 
	'SendAbuseDetailMail', 
	1, 
	'Aruba.Workflow.Cloud',
	'Aruba.Workflow.Cloud.WFSendAbuseDetailMail'

go

exec USP_AddOrUpdate_MapperWebApiWorkflow 
	'Abuse', 
	'SetCloseGracefully', 
	1, 
	'Aruba.Workflow.Cloud',
	'Aruba.Workflow.Cloud.WFSetCloseGracefully'

go

exec USP_AddOrUpdate_MapperWebApiWorkflow 
	'Abuse', 
	'SetCloseNegative', 
	1, 
	'Aruba.Workflow.Cloud',
	'Aruba.Workflow.Cloud.WFSetCloseNegative'

go

exec USP_AddOrUpdate_MapperWebApiWorkflow 
	'Abuse', 
	'PostAskMeRequest', 
	1, 
	'Aruba.Workflow.Cloud',
	'Aruba.Workflow.Cloud.WFAbuseCloudPostSupportRequest'

go

exec USP_AddOrUpdate_MapperWebApiWorkflow 
	'Abuse', 
	'PostAskmeComment', 
	1, 
	'Aruba.Workflow.Cloud',
	'Aruba.Workflow.Cloud.WFAbuseCloudPostAskmeComment'

go

commit
go