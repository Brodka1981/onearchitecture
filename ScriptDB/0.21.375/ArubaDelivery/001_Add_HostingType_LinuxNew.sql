USE [ArubaDelivery]
GO

IF NOT EXISTS (SELECT * FROM SslCertificateInstallServicesHostingType where Name = 'LinuxNew')
BEGIN
	INSERT INTO SslCertificateInstallServicesHostingType ([SslCertificateInstallServicesHostingTypeID], [Name])
	VALUES (3,'LinuxNew')
END
GO

