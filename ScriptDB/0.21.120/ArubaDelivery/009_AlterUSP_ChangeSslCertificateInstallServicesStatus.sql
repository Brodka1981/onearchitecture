USE [ArubaDelivery]
GO

/****** Object:  StoredProcedure [dbo].[ChangeSslCertificateInstallServiceStatus]    Script Date: 18.01.2017 17:31:47 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ChangeSslCertificateInstallServiceStatus]') AND type in (N'P', N'PC'))
BEGIN
EXEC dbo.sp_executesql @statement = N'CREATE PROCEDURE [dbo].[ChangeSslCertificateInstallServiceStatus] AS' 
END
GO

ALTER PROCEDURE [dbo].[ChangeSslCertificateInstallServiceStatus]
	@ServiceID INT,
	@SslCertificateInstallServiceStatusID int,
	@OnUtc datetime,
	@By varchar(128),
	@IdDominio int,
	@IdDominioTerzoLivello int,
	@IdArticolo int,
	@UserIpAddress varchar(15),
	@Name varchar(100),
	@Surname varchar(255),
	@CodiceFiscale varchar(20),
	@PartitaIva varchar(50),
	@Email varchar(100)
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
           ,HistoryBy
		   ,IdDominio
		   ,IdDominioTerzoLivello
		   ,IdArticolo
		   ,UserIpAddress
		   ,Name
		   ,Surname
		   ,CodiceFiscale
		   ,PartitaIva
		   ,Email)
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
           ,@By
		   ,IdDominio
		   ,IdDominioTerzoLivello
		   ,IdArticolo
		   ,UserIpAddress
		   ,Name
		   ,Surname
		   ,CodiceFiscale
		   ,PartitaIva
		   ,Email FROM SslCertificateInstallServices WHERE ServiceID = @ServiceID

	UPDATE SslCertificateInstallServices 
	SET ProvisioningOnUtc = (case @SslCertificateInstallServiceStatusID when 1 then @OnUtc else ProvisioningOnUtc end),
	ProvisioningBy = (case @SslCertificateInstallServiceStatusID when 1 then @By else ProvisioningBy end),
	IdDominio = (case @SslCertificateInstallServiceStatusID when 1 then @IdDominio else IdDominio end),
	IdDominioTerzoLivello = (case @SslCertificateInstallServiceStatusID when 1 then @IdDominioTerzoLivello else IdDominioTerzoLivello end),
	IdArticolo = (case @SslCertificateInstallServiceStatusID when 1 then @IdArticolo else IdArticolo end),
	ProvisionedOnUtc = (case @SslCertificateInstallServiceStatusID when 2 then @OnUtc else ProvisionedOnUtc end),
	UnprovisioningOnUtc = (case @SslCertificateInstallServiceStatusID when 3 then @OnUtc else UnprovisioningOnUtc end),
	UnprovisioningBy = (case @SslCertificateInstallServiceStatusID when 3 then @By else UnprovisioningBy end),
	UnprovisionedOnUtc = (case @SslCertificateInstallServiceStatusID when 4 then @OnUtc else UnprovisionedOnUtc end),
	UserIpAddress = (case @SslCertificateInstallServiceStatusID when 1 then @UserIpAddress when 3 then @UserIpAddress else UserIpAddress end),
	Name = (case @SslCertificateInstallServiceStatusID when 1 then @Name when 3 then @Name else Name end),
	Surname = (case @SslCertificateInstallServiceStatusID when 1 then @Surname when 3 then @Surname else Surname end),
	CodiceFiscale = (case @SslCertificateInstallServiceStatusID when 1 then @CodiceFiscale when 3 then @CodiceFiscale else CodiceFiscale end),
	PartitaIva = (case @SslCertificateInstallServiceStatusID when 1 then @PartitaIva when 3 then @PartitaIva else PartitaIva end),
	Email = (case @SslCertificateInstallServiceStatusID when 1 then @Email when 3 then @Email else Email end),
	SslCertificateInstallServiceStatusID = @SslCertificateInstallServiceStatusID
	WHERE ServiceID = @ServiceID
END

GO


