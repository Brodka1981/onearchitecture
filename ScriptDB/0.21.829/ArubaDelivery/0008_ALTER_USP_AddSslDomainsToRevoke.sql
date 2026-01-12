USE [ArubaDelivery]
GO


/****** Object:  StoredProcedure [dbo].[AddSslDomainsToRevoke]    Script Date: 24/03/2021 11:51:01 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

ALTER procedure AddSslDomainsToRevoke
(
	@DomainName NVARCHAR(255),
	@Status INT,
	@ExpiredService BIT,
	@SkipEmailNotification BIT,
	@Notes NVARCHAR(MAX),
	@UserIns NVARCHAR(MAX)
)
AS
	SET NOCOUNT ON

	DECLARE @MaxSSLServiceID INT	   
	SET @MaxSSLServiceID = (SELECT Max(ServiceId) FROM SslCertificateServices WHERE DomainName = @DomainName AND SslCertificateServiceStatusID IN (2, 5, 18))
	 	
	INSERT INTO SslCertificateToRevoke(ServiceId,ServiceId_Uninstalling,DomainName,DomainToUninstall,RequestInsertOnUtc,SslCertificateServiceStatusID,ExpiredService,SkipEmailNotification,Notes,UserIns)
	SELECT
		b.ServiceId,
		c.ServiceId, 
		@DomainName,
		c.DomainName,
		GETUTCDATE(),
		@Status,
		@ExpiredService,
		@SkipEmailNotification,
		@Notes,
		@UserIns
	FROM SslCertificateServices b
	INNER JOIN Services serv on serv.ParentServiceId = b.ServiceId
	INNER JOIN SslCertificateInstallServices c on serv.ServiceId = c.ServiceId	
	WHERE b.SslCertificateServiceStatusID IN (2, 5, 18)
	AND b.ServiceId = @MaxSSLServiceID
	AND c.ServiceId not in (
		SELECT ServiceId_Uninstalling
		FROM SslCertificateToRevoke 
		WHERE DomainToUninstall = c.DomainName
	)


