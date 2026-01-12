USE [ArubaDelivery]
GO
IF COL_LENGTH('dbo.SslCertificateServices', 'Certificate_Policy') IS NULL
BEGIN
ALTER TABLE dbo.SslCertificateServices ADD
	Certificate_Policy varchar(50) NULL
END
GO

IF COL_LENGTH('dbo.SslCertificateServicesHistory', 'Certificate_Policy') IS NULL
BEGIN
ALTER TABLE dbo.SslCertificateServicesHistory ADD
	Certificate_Policy varchar(50) NULL
END
GO