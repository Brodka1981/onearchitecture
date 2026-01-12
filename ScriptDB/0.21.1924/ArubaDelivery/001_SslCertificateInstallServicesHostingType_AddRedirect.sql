USE [ArubaDelivery]
GO

IF NOT EXISTS (Select 1 from [dbo].[SslCertificateInstallServicesHostingType] Where SslCertificateInstallServicesHostingTypeID = 8 And Name = 'Redirect')
	Insert into [dbo].[SslCertificateInstallServicesHostingType] Values(8, 'Redirect')
