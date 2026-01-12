SET XACT_ABORT ON
BEGIN TRANSACTION
GO

USE ArubaRegistry
GO

DECLARE 
@FullControl int = (select PermissionID from Permissions where Description = 'FullControl')

EXEC AddOperation 'SslCertificate', 'PostSslCertificatesRenewBulkFromFileAsync', @FullControl

GO

COMMIT
