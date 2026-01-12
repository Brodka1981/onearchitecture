USE [ArubaDelivery]
GO

/****** Object:  StoredProcedure [dbo].[ChangeSslCertificateInstallServiceStatus]    Script Date: 03/11/2016 14:35:49 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


ALTER PROCEDURE ChangeSslCertificateInstallServiceStatus
	@ServiceID INT,
	@SslCertificateInstallServiceStatusID int,
	@OnUtc datetime,
	@By varchar(128)
AS
BEGIN

	--HISTORIZE
	INSERT INTO SslCertificateInstallServicesHistory
           (ServiceID
           ,DomainName
           ,SslCertificateInstallServiceHostingTypeID
           ,SslCertificateInstallServiceStatusID
           ,ProvisioningOnUtc
           ,ProvisioningBy
           ,ProvisionedOnUtc
           ,UnprovisioningOnUtc
           ,UnprovisioningBy
           ,UnprovisionedOnUtc
           ,HistoryOnUtc
           ,HistoryBy)
     SELECT ServiceID
           ,DomainName
           ,SslCertificateInstallServiceHostingTypeID
           ,SslCertificateInstallServiceStatusID
           ,ProvisioningOnUtc
           ,ProvisioningBy
           ,ProvisionedOnUtc
           ,UnprovisioningOnUtc
           ,UnprovisioningBy
           ,UnprovisionedOnUtc
           ,@OnUtc
           ,@By FROM SslCertificateInstallServices WHERE ServiceID = @ServiceID

	UPDATE SslCertificateInstallServices 
	SET ProvisioningOnUtc = (case @SslCertificateInstallServiceStatusID when 1 then @OnUtc else ProvisioningOnUtc end),
	ProvisioningBy = (case @SslCertificateInstallServiceStatusID when 1 then @By else ProvisioningBy end),
	ProvisionedOnUtc = (case @SslCertificateInstallServiceStatusID when 2 then @OnUtc else ProvisionedOnUtc end),
	UnprovisioningOnUtc = (case @SslCertificateInstallServiceStatusID when 3 then @OnUtc else UnprovisioningOnUtc end),
	UnprovisioningBy = (case @SslCertificateInstallServiceStatusID when 3 then @By else UnprovisioningBy end),
	UnprovisionedOnUtc = (case @SslCertificateInstallServiceStatusID when 4 then @OnUtc else UnprovisionedOnUtc end),
	SslCertificateInstallServiceStatusID = @SslCertificateInstallServiceStatusID
	WHERE ServiceID = @ServiceID
END

GO