set XACT_ABORT on
BEGIN TRANSACTION
go

use ArubaMessageBroker
go

exec USP_AddOrUpdate_MapperWebApiWorkflow 
	'SslCertificate', 
	'PostSslCertificateRenewBulk', 
	1, 
	'Aruba.Workflow.ArubaWF.Delivery',
	'Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.WFRenewSslCertificateBulk'
go


commit