SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'CreateSslCertificateService')
	DROP PROCEDURE dbo.[CreateSslCertificateService]
GO

CREATE PROCEDURE [dbo].[CreateSslCertificateService]
	@ServiceID INT,
	@DomainName VARCHAR(512),
	@GeneratingBy VARCHAR(128),
	@GeneratingOnUtc datetime
AS
BEGIN
	INSERT INTO [dbo].[SslCertificateServices]
	(
		ServiceID,
		DomainName,
		SslCertificateServiceStatusID,
		GeneratingBy,
		GeneratingOnUtc
	 )
	VALUES 
	(
		@ServiceID, 
		@DomainName,
		1,
		@GeneratingBy,
		@GeneratingOnUtc
	)
END
GO
COMMIT