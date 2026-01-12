USE [ArubaDelivery]
GO

/****** Object:  StoredProcedure [dbo].[CreateSslCertificateService]    Script Date: 13/11/2017 15:10:13 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[CreateSslCertificateService]') AND type in (N'P', N'PC'))
BEGIN
EXEC dbo.sp_executesql @statement = N'CREATE PROCEDURE [dbo].[CreateSslCertificateService] AS' 
END
GO


ALTER PROCEDURE [dbo].[CreateSslCertificateService]
	@ServiceID INT,
	@DomainName VARCHAR(512),
	@GeneratingBy VARCHAR(128),
	@GeneratingOnUtc datetime,
	@UserIpAddress varchar(15),
	@Name varchar(100),
	@Surname varchar(255),
	@CodiceFiscale varchar(20),
	@PartitaIva varchar(50),
	@Email varchar(100),
	@SslCertificateServiceStatusID int = 1
AS
BEGIN
	INSERT INTO [dbo].[SslCertificateServices]
	(
		ServiceID,
		DomainName,
		SslCertificateServiceStatusID,
		GeneratingBy,
		GeneratingOnUtc,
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
		@SslCertificateServiceStatusID,
		@GeneratingBy,
		@GeneratingOnUtc,
		@UserIpAddress,
		@Name,
		@Surname,
		@CodiceFiscale,
		@PartitaIva,
		@Email
	)
END
GO


