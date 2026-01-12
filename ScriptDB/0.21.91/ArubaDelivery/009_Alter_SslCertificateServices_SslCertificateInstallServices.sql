USE [ArubaDelivery]
GO

IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'dbo' AND  TABLE_NAME = 'SslCertificateServices')
BEGIN
    IF NOT EXISTS(SELECT * FROM sys.columns WHERE Name = N'Note' and Object_ID = Object_ID(N'SslCertificateServices'))
	BEGIN
		ALTER TABLE SslCertificateServices
		ADD Note varchar(MAX) NULL
	END
END
GO

IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'dbo' AND  TABLE_NAME = 'SslCertificateInstallServices')
BEGIN
    IF NOT EXISTS(SELECT * FROM sys.columns WHERE Name = N'Note' and Object_ID = Object_ID(N'SslCertificateInstallServices'))
	BEGIN
		ALTER TABLE SslCertificateInstallServices
		ADD Note varchar(MAX) NULL
	END
END
GO