USE [ArubaDelivery]
GO


/****** Object:  StoredProcedure [dbo].[AddExpiredSslDomainsToRevoke]    Script Date: 24/03/2021 11:51:01 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

ALTER procedure AddExpiredSslDomainsToRevoke
(
	@ServiceId INT,
	@DomainName NVARCHAR(255),
	@Status INT,
	@SkipEmailNotification BIT
)
AS
	Set NOCOUNT On
	 
	IF NOT EXISTS (SELECT 1 FROM SslCertificateToRevoke WHERE DomainName = @DomainName AND ServiceId = @ServiceId)
	BEGIN
		INSERT INTO SslCertificateToRevoke(ServiceId,DomainName,RequestInsertOnUtc,SslCertificateServiceStatusID,ExpiredService,SkipEmailNotification)
		VALUES (@ServiceId
		   ,@DomainName
		   ,GETUTCDATE()
		   ,@Status
		   ,0
		   ,@SkipEmailNotification)
	END
