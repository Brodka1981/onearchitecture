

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
@OperatorPermission	    int =23
	

exec AddOperation 'SslCertificate', 'GetSslCertificateGeneratedOnDomain', @FullControl, @ReadCustomer, @WriteCustomer
exec AddOperation 'SslCertificate', 'GetSslCertificateStatusReport', @FullControl, @ReadCustomer, @WriteCustomer
exec AddOperation 'SslCertificate', 'GetSslCertificateInstalledReport', @FullControl, @ReadCustomer, @WriteCustomer
exec AddOperation 'SslCertificate', 'GetSslCertificateNotes', @FullControl, @ReadCustomer, @WriteCustomer
exec AddOperation 'SslCertificate', 'PostSslCertificateServiceNote', @FullControl, @ReadCustomer, @WriteCustomer

go

commit
go
