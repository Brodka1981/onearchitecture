SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'SetSslCertificateServiceNotRenew')
	DROP PROCEDURE SetSslCertificateServiceNotRenew
GO

CREATE PROCEDURE SetSslCertificateServiceNotRenew
	@ServiceID int
AS
BEGIN

	 UPDATE SslCertificateServices
	 SET SslCertificateServices.NotRenew = 1
	 WHERE SslCertificateServices.ServiceID = @ServiceID
	
END

GO
COMMIT