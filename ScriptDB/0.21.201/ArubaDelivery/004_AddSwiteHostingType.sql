USE [ArubaDelivery]
GO

DECLARE @HostingTypeDescription VARCHAR(50) = 'Swite'

IF NOT EXISTS (SELECT * FROM SslCertificateInstallServicesHostingType WHERE Name = @HostingTypeDescription)
   BEGIN
       INSERT INTO SslCertificateInstallServicesHostingType (SslCertificateInstallServicesHostingTypeID, Name) VALUES (5, @HostingTypeDescription)
   END
GO


