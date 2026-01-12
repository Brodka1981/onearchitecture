USE [ArubaDelivery]
GO

/****** Object:  StoredProcedure [dbo].[ChangeSslCertificateServiceStatus]    Script Date: 13/11/2017 15:11:03 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ChangeSslCertificateServiceStatus]') AND type in (N'P', N'PC'))
BEGIN
EXEC dbo.sp_executesql @statement = N'CREATE PROCEDURE [dbo].[ChangeSslCertificateServiceStatus] AS' 
END
GO


ALTER PROCEDURE [dbo].[ChangeSslCertificateServiceStatus]
	@ServiceID INT,
	@CSR_ID INT,
	@CA_Certificate_ID varchar(128),
	@Certificate_SerialNumber varchar(50),
	@SslCertificateServiceStatusID int,	
	@OnUtc datetime,
	@By varchar(128),
	@UserIpAddress varchar(15),
	@Name varchar(100),
	@Surname varchar(255),
	@CodiceFiscale varchar(20),
	@PartitaIva varchar(50),
	@Email varchar(100)
AS
BEGIN

	-- HISTORIZE
	INSERT INTO SslCertificateServicesHistory
           (ServiceID
           ,DomainName
           ,SslCertificateServiceStatusID
           ,GeneratingOnUtc
           ,GeneratingBy
           ,GeneratedOnUtc
           ,CSR_ID
           ,CA_Certificate_ID
           ,RevokingOnUtc
           ,RevokingBy
           ,RevokedOnUtc
           ,SuspendingOnUtc
           ,SuspendingBy
           ,SuspendedOnUtc
           ,ReactivatingOnUtc
           ,ReactivatingBy
           ,ReactivatedOnUtc
           ,HistoryOnUtc
           ,HistoryBy
           ,NotRenew
           ,Certificate_SerialNumber
		   ,UserIpAddress
		   ,Name
		   ,Surname
		   ,CodiceFiscale
		   ,PartitaIva
		   ,Email)
     SELECT ServiceID
           ,DomainName
           ,SslCertificateServiceStatusID
           ,GeneratingOnUtc
           ,GeneratingBy
           ,GeneratedOnUtc
           ,CSR_ID
           ,CA_Certificate_ID
           ,RevokingOnUtc
           ,RevokingBy
           ,RevokedOnUtc
           ,SuspendingOnUtc
           ,SuspendingBy
           ,SuspendedOnUtc
           ,ReactivatingOnUtc
           ,ReactivatingBy
           ,ReactivatedOnUtc
           ,@OnUtc
           ,@By
           ,NotRenew
           ,Certificate_SerialNumber
		   ,UserIpAddress
		   ,Name
		   ,Surname
		   ,CodiceFiscale
		   ,PartitaIva
		   ,Email FROM SslCertificateServices WHERE ServiceID = @ServiceID
		   
	
	UPDATe SslCertificateServices
	SET CSR_ID = (case @SslCertificateServiceStatusID when 2 then @CSR_ID when 18 then @CSR_ID else CSR_ID end),
	CA_Certificate_ID =(case @SslCertificateServiceStatusID when 2 then @CA_Certificate_ID when 18 then @CA_Certificate_ID  else CA_Certificate_ID end),
	Certificate_SerialNumber =(case @SslCertificateServiceStatusID when 2 then @Certificate_SerialNumber when 18 then @Certificate_SerialNumber else Certificate_SerialNumber end),
	GeneratedOnUtc = (case @SslCertificateServiceStatusID when 2 then @OnUtc when 18 then @OnUtc else GeneratedOnUtc end),
	RevokingOnUtc = (case @SslCertificateServiceStatusID when 5 then @OnUtc else RevokingOnUtc end),
	RevokingBy = (case @SslCertificateServiceStatusID when 5 then @By else RevokingBy end),
	UserIpAddress = (case @SslCertificateServiceStatusID when 5 then @UserIpAddress else UserIpAddress end),
	Name = (case @SslCertificateServiceStatusID when 5 then @Name else Name end),
	Surname = (case @SslCertificateServiceStatusID when 5 then @Surname else Surname end),
	CodiceFiscale = (case @SslCertificateServiceStatusID when 5 then @CodiceFiscale else CodiceFiscale end),
	PartitaIva = (case @SslCertificateServiceStatusID when 5 then @PartitaIva else PartitaIva end),
	Email = (case @SslCertificateServiceStatusID when 5 then @Email else Email end),
	RevokedOnUtc = (case @SslCertificateServiceStatusID when 6 then @OnUtc else RevokedOnUtc end),
	SuspendingOnUtc = (case @SslCertificateServiceStatusID when 7 then @OnUtc else SuspendingOnUtc end),
	SuspendingBy = (case @SslCertificateServiceStatusID when 7 then @By else SuspendingBy end),
	SuspendedOnUtc = (case @SslCertificateServiceStatusID when 8 then @OnUtc else SuspendedOnUtc end),
	ReactivatingOnUtc = (case @SslCertificateServiceStatusID when 9 then @OnUtc else ReactivatingOnUtc end),
	ReactivatingBy = (case @SslCertificateServiceStatusID when 9 then @By else ReactivatingBy end),
	ReactivatedOnUtc = (case @SslCertificateServiceStatusID when 10 then @OnUtc else ReactivatedOnUtc end),
	SslCertificateServiceStatusID = @SslCertificateServiceStatusID	
	WHERE ServiceID = @ServiceID
	
END
GO


