SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'ChangeSslCertificateServiceStatus')
 DROP PROCEDURE dbo.ChangeSslCertificateServiceStatus
GO

CREATE PROCEDURE [dbo].[ChangeSslCertificateServiceStatus]
	@ServiceID INT,
	@CSR_ID INT,
	@CA_Certificate_ID varchar(128),
	@Certificate_SerialNumber varchar(50),
	@SslCertificateServiceStatusID int,	
	@OnUtc datetime,
	@By varchar(128)
AS
BEGIN

	UPDATe [dbo].[SslCertificateServices] 
	set CSR_ID = (case @SslCertificateServiceStatusID when  2 then @CSR_ID else CSR_ID end),
	CA_Certificate_ID =(case @SslCertificateServiceStatusID when  2 then @CA_Certificate_ID else CA_Certificate_ID end),
	GeneratedOnUtc = (case @SslCertificateServiceStatusID when  2 then @OnUtc else GeneratedOnUtc end),
	RevokingOnUtc = (case @SslCertificateServiceStatusID when  5 then @OnUtc else RevokingOnUtc end),
	RevokingBy = (case @SslCertificateServiceStatusID when  5 then @By else RevokingBy end),
	RevokedOnUtc = (case @SslCertificateServiceStatusID when  6 then @OnUtc else RevokedOnUtc end),
	SuspendingOnUtc = (case @SslCertificateServiceStatusID when  7 then @OnUtc else SuspendingOnUtc end),
	SuspendingBy = (case @SslCertificateServiceStatusID when  7 then @By else SuspendingBy end),
	SuspendedOnUtc = (case @SslCertificateServiceStatusID when  8 then @OnUtc else SuspendedOnUtc end),
	ReactivatingOnUtc = (case @SslCertificateServiceStatusID when  9 then @OnUtc else ReactivatingOnUtc end),
	ReactivatingBy = (case @SslCertificateServiceStatusID when  9 then @By else ReactivatingBy end),
	ReactivatedOnUtc = (case @SslCertificateServiceStatusID when  10 then @OnUtc else ReactivatedOnUtc end),
	SslCertificateServiceStatusID = @SslCertificateServiceStatusID	
	where ServiceID = @ServiceID
 
END
GO

COMMIT
GO