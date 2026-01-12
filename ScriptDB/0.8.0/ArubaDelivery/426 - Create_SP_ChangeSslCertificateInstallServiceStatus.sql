SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'ChangeSslCertificateInstallServiceStatus')
	DROP PROCEDURE dbo.ChangeSslCertificateInstallServiceStatus
GO

CREATE PROCEDURE [dbo].ChangeSslCertificateInstallServiceStatus
	@ServiceID INT,
	@SslCertificateInstallServiceStatusID int,
	@OnUtc datetime,
	@By varchar(128)
AS
BEGIN

	UPDATe [dbo].SslCertificateInstallServices 
	set ProvisioningOnUtc = (case @SslCertificateInstallServiceStatusID when  1 then @OnUtc else ProvisioningOnUtc end),
	ProvisioningBy = (case @SslCertificateInstallServiceStatusID when  1 then @By else ProvisioningBy end),
	ProvisionedOnUtc = (case @SslCertificateInstallServiceStatusID when  2 then @OnUtc else ProvisionedOnUtc end),
	UnprovisioningOnUtc = (case @SslCertificateInstallServiceStatusID when  3 then @OnUtc else UnprovisioningOnUtc end),
	UnprovisioningBy = (case @SslCertificateInstallServiceStatusID when  3 then @By else UnprovisioningBy end),
	UnprovisionedOnUtc = (case @SslCertificateInstallServiceStatusID when  4 then @OnUtc else UnprovisionedOnUtc end),
	SslCertificateInstallServiceStatusID = @SslCertificateInstallServiceStatusID
	where ServiceID = @ServiceID
END

GO
COMMIT