SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'HistorizeSslCertificateInstallService')
	DROP PROCEDURE dbo.HistorizeSslCertificateInstallService
GO

CREATE PROCEDURE [dbo].HistorizeSslCertificateInstallService
	@ServiceID INT,
	@HistoryOnUtc datetime,
	@HistoryBy varchar(128)
AS
BEGIN
	begin tran	
		
		INSERT INTO [dbo].SslCertificateInstallServicesHistory(ServiceID, DomainName, SslCertificateInstallServiceHostingTypeID, SslCertificateInstallServiceStatusID, ProvisioningOnUtc, ProvisioningBy, ProvisionedOnUtc, UnprovisioningOnUtc, UnprovisioningBy, UnprovisionedOnUtc, HistoryOnUtc, HistoryBy)
		select ServiceID, DomainName, SslCertificateInstallServiceHostingTypeID, SslCertificateInstallServiceStatusID, ProvisioningOnUtc, ProvisioningBy, ProvisionedOnUtc, UnprovisioningOnUtc, UnprovisioningBy, UnprovisionedOnUtc, @HistoryOnUtc, @HistoryBy
		from [dbo].SslCertificateInstallServices
		where ServiceID = @ServiceID
				
		delete 
		from [dbo].SslCertificateInstallServices
		where ServiceID = @ServiceID
		
	commit tran
	
END

GO
COMMIT