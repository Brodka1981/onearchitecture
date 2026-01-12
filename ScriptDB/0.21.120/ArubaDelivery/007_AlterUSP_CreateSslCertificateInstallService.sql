USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[CreateSslCertificateInstallService]') AND type in (N'P', N'PC'))
BEGIN
EXEC dbo.sp_executesql @statement = N'CREATE PROCEDURE [dbo].[CreateSslCertificateInstallService] AS' 
END
GO


ALTER PROCEDURE [dbo].[CreateSslCertificateInstallService]
	@ServiceID INT,
	@DomainName varchar(256),
	@SslCertificateInstallServiceHostingTypeID INT,
	@ProvisioningBy varchar(128),
	@ProvisioningOnUtc datetime,
	@IdDominio int = null,
	@IdDominioTerzoLivello int = null,
	@IdArticolo int = null,
	@UserIpAddress varchar(15),
	@Name varchar(100),
	@Surname varchar(255),
	@CodiceFiscale varchar(20),
	@PartitaIva varchar(50),
	@Email varchar(100)
AS
BEGIN
	INSERT INTO [dbo].SslCertificateInstallServices
	(
		ServiceID,
		DomainName,
		SslCertificateInstallServiceHostingTypeID,
		SslCertificateInstallServiceStatusID,
		ProvisioningBy,
		ProvisioningOnUtc,
		IdDominio,
		IdDominioTerzoLivello,
		IdArticolo,
		UserIpAddress,
		Name,
		Surname,
		CodiceFiscale,
		PartitaIva,
		Email
	)
	VALUES 
	(
		@ServiceID,
		@DomainName,
		@SslCertificateInstallServiceHostingTypeID,
		1,
		@ProvisioningBy,
		@ProvisioningOnUtc,
		@IdDominio,
		@IdDominioTerzoLivello,
		@IdArticolo,
		@UserIpAddress,
		@Name,
		@Surname,
		@CodiceFiscale,
		@PartitaIva,
		@Email
	)
END

GO


