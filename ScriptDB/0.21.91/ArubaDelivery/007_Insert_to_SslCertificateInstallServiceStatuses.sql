USE [ArubaDelivery]
GO

IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'dbo' AND  TABLE_NAME = 'SslCertificateInstallServiceStatuses')
BEGIN
    IF NOT EXISTS (SELECT * FROM [dbo].[SslCertificateInstallServiceStatuses] WHERE SslCertificateInstallServiceStatusID = 5)
	BEGIN
		INSERT INTO [dbo].[SslCertificateInstallServiceStatuses] ([SslCertificateInstallServiceStatusID], [Name]) VALUES (5, 'ProvisioningError')
	END
END

IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'dbo' AND  TABLE_NAME = 'SslCertificateInstallServiceStatuses')
BEGIN
    IF NOT EXISTS (SELECT * FROM [dbo].[SslCertificateInstallServiceStatuses] WHERE SslCertificateInstallServiceStatusID = 6)
	BEGIN
		INSERT INTO [dbo].[SslCertificateInstallServiceStatuses] ([SslCertificateInstallServiceStatusID], [Name]) VALUES (6, 'UnprovisioningError')
	END
END