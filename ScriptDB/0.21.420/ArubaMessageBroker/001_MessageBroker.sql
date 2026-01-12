set XACT_ABORT on
BEGIN TRANSACTION
go

use ArubaMessageBroker
go

exec USP_AddOrUpdate_MapperWebApiWorkflow 
	'SubConservation', 
	'UpdateSubConservationServiceStatus', 
	1, 
	'Aruba.Workflow.ESecurity',
	'Aruba.Workflow.ESecurity.SubConservation.WFUpdateSubConservationServiceStatus'

go
commit