SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'HistorizeSslCertificateService')
	DROP PROCEDURE dbo.HistorizeSslCertificateService
GO

CREATE PROCEDURE [dbo].HistorizeSslCertificateService
	@ServiceID INT,
	@HistoryOnUtc datetime,
	@HistoryBy varchar(128)
AS
BEGIN

	begin tran	
	
		INSERT INTO [dbo].SslCertificateServicesHistory(ServiceID, DomainName, SslCertificateServiceStatusID, GeneratingOnUtc, GeneratingBy, GeneratedOnUtc, CSR_ID, CA_Certificate_ID, RevokingOnUtc, RevokingBy, RevokedOnUtc, SuspendingOnUtc, SuspendingBy, SuspendedOnUtc, ReactivatingOnUtc, ReactivatingBy, ReactivatedOnUtc, HistoryOnUtc, HistoryBy)
		select ServiceID, DomainName, SslCertificateServiceStatusID, GeneratingOnUtc, GeneratingBy, GeneratedOnUtc, CSR_ID, CA_Certificate_ID, RevokingOnUtc, RevokingBy, RevokedOnUtc, SuspendingOnUtc, SuspendingBy, SuspendedOnUtc, ReactivatingOnUtc, ReactivatingBy, ReactivatedOnUtc, @HistoryOnUtc, @HistoryBy
		from [dbo].SslCertificateServices
		where ServiceID = @ServiceID
	
	
		delete 
		from [dbo].SslCertificateServices
		where ServiceID = @ServiceID
		
	commit tran
	
END

GO
COMMIT