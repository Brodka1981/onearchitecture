SET XACT_ABORT ON
BEGIN TRANSACTION
GO

USE ArubaRegistry
GO

DECLARE 
@FullControl int = (select PermissionID from Permissions where Description = 'FullControl'),
@WriteCustomer int = (select PermissionID from Permissions where Description = 'WriteCustomer')

EXEC AddOperation 'SslCertificate', 'PostSslCertificateInstallationConversion', @FullControl, @WriteCustomer

GO

COMMIT
