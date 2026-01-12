set XACT_ABORT on
BEGIN TRANSACTION
go

use ArubaRegistry
go

declare 
@FullControl			int =1,
@Common					int =2,
@WriteAuthentication	int =3,
@ReadGeneric			int =4,
@ReadContract			int =5,
@WriteContract			int =6,
@ReadCustomer			int =7,
@WriteCustomer			int =8,
@InsertCustomer			int =9,
@CustomerHints			int =10,
@ReadNotification		int =11,
@WriteNotification		int =12,
@Payment				int =13,
@ReadProduct			int =14,
@WriteProduct			int =15,
@WriteOrder				int =16,
@ReadOrder				int =17,
@ReadServiceContract	int =18,
@ReadDedicatedServer	int =19,
@Pec					int =20,
@ReadTermsConditions	int =21,
@WriteTermsConditions	int =22,
@OperatorPermission	int =23
	

exec AddOperation 'SslCertificate', 'GetSslCertificateService', @FullControl,@ReadCustomer, @WriteCustomer
exec AddOperation 'SslCertificate', 'GetSslCertificateInstallServices', @FullControl , @ReadCustomer, @WriteCustomer
exec AddOperation 'SslCertificate', 'GetSslCertificateServicesWithItemSearch', @FullControl 
exec AddOperation 'SslCertificate', 'GetSslCertificateServicesByDomainName', @FullControl,@ReadCustomer, @WriteCustomer
exec AddOperation 'SslCertificate', 'GetSslMonthlyReport', @FullControl,@ReadCustomer, @WriteCustomer

exec AddOperation 'SslCertificate', 'PostSslCertificateGeneration', @FullControl,@ReadCustomer, @WriteCustomer
exec AddOperation 'SslCertificate', 'PostSslCertificateInstallation', @FullControl,@ReadCustomer, @WriteCustomer
exec AddOperation 'SslCertificate', 'PostSslCertificateUninstallation', @FullControl,@ReadCustomer, @WriteCustomer
exec AddOperation 'SslCertificate', 'PostSslCertificateRevocation', @FullControl
exec AddOperation 'SslCertificate', 'PostSslCertificateSuspension', @FullControl
exec AddOperation 'SslCertificate', 'PostSslCertificateReactivation', @FullControl

go

commit
go