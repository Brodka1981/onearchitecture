USE [ArubaDelivery]
GO

IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'dbo' AND  TABLE_NAME = 'SslCertificateServiceStatuses')
BEGIN
    IF NOT EXISTS (SELECT * FROM [dbo].[SslCertificateServiceStatuses] WHERE SslCertificateServiceStatusID = 14)
	BEGIN
		INSERT INTO [dbo].[SslCertificateServiceStatuses] ([SslCertificateServiceStatusID], [Name]) VALUES (14, 'GeneratingError')
	END
END

IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'dbo' AND  TABLE_NAME = 'SslCertificateServiceStatuses')
BEGIN
    IF NOT EXISTS (SELECT * FROM [dbo].[SslCertificateServiceStatuses] WHERE SslCertificateServiceStatusID = 15)
	BEGIN
		INSERT INTO [dbo].[SslCertificateServiceStatuses] ([SslCertificateServiceStatusID], [Name]) VALUES (15, 'RevokingError')
	END
END

IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'dbo' AND  TABLE_NAME = 'SslCertificateServiceStatuses')
BEGIN
    IF NOT EXISTS (SELECT * FROM [dbo].[SslCertificateServiceStatuses] WHERE SslCertificateServiceStatusID = 16)
	BEGIN
		INSERT INTO [dbo].[SslCertificateServiceStatuses] ([SslCertificateServiceStatusID], [Name]) VALUES (16, 'GeneratingErrorBlackList')
	END
END