USE [ArubaDelivery]
GO


IF EXISTS(select * from sys.objects where name = 'DF_SslCertificateToRevoke_ExpiredService')
BEGIN
	PRINT 'Elimino CONSTRAINT DF_SslCertificateToRevoke_ExpiredService'
	ALTER TABLE [dbo].[SslCertificateToRevoke] DROP CONSTRAINT [DF_SslCertificateToRevoke_ExpiredService]
END

PRINT 'Modifico SslCertificateToRevoke ExpiredService column type'
ALTER TABLE SslCertificateToRevoke
ALTER COLUMN ExpiredService BIT NOT NULL;


IF EXISTS(select * from sys.objects where name = 'DF__SslCertif__SkipE__4277DAAA')
BEGIN
	PRINT 'Elimino CONSTRAINT DF__SslCertif__SkipE__4277DAAA'
	ALTER TABLE [dbo].[SslCertificateToRevoke] DROP CONSTRAINT [DF__SslCertif__SkipE__4277DAAA]
END

PRINT 'Modifico SslCertificateToRevoke SkipEmailNotification column type'
ALTER TABLE SslCertificateToRevoke
ALTER COLUMN SkipEmailNotification BIT NOT NULL;