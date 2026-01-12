USE [ArubaDelivery]
GO

DECLARE @HostingTypeDescription VARCHAR(50) = 'Epages'

IF NOT EXISTS (SELECT * FROM SslCertificateInstallServicesHostingType WHERE Name = @HostingTypeDescription)
   BEGIN
       INSERT INTO SslCertificateInstallServicesHostingType (SslCertificateInstallServicesHostingTypeID, Name) VALUES (6, @HostingTypeDescription)
   END
GO


