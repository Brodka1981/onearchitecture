USE [ArubaDelivery]
GO

/****** Object:  StoredProcedure [dbo].[CreateSslCertificateInstallService]    Script Date: 03/01/2017 16:35:00 ******/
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
	@IdArticolo int = null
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
		IdArticolo	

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
		@IdArticolo
	)
END

GO


