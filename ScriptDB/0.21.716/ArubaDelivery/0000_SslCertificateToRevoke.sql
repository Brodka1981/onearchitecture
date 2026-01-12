USE [ArubaDelivery]
GO
IF COL_LENGTH('dbo.SslCertificateToRevoke', 'CurrentAttempt') IS NULL
BEGIN
ALTER TABLE dbo.SslCertificateToRevoke ADD
	CurrentAttempt int null
END
GO
