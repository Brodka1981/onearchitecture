SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'CreateSslCertificateInstallService')
	DROP PROCEDURE dbo.CreateSslCertificateInstallService
GO

CREATE PROCEDURE [dbo].[CreateSslCertificateInstallService]
	@ServiceID INT,
	@DomainName varchar(256),
	@SslCertificateInstallServiceHostingTypeID INT,
	@ProvisioningBy varchar(128),
	@ProvisioningOnUtc datetime
AS
BEGIN
	INSERT INTO [dbo].SslCertificateInstallServices
	(
		ServiceID,
		DomainName,
		SslCertificateInstallServiceHostingTypeID,
		SslCertificateInstallServiceStatusID,
		ProvisioningBy,
		ProvisioningOnUtc	
	)
	VALUES 
	(
		@ServiceID,
		@DomainName,
		@SslCertificateInstallServiceHostingTypeID,
		1,
		@ProvisioningBy,
		@ProvisioningOnUtc
	)
END

GO
COMMIT