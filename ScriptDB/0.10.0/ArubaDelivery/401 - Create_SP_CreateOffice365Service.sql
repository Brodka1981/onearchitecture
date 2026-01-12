USE [ArubaDelivery]
GO

/****** Object:  StoredProcedure [dbo].[CreateSslCertificateService]    Script Date: 03/26/2015 15:16:03 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'CreateOffice365Service')
	DROP PROCEDURE dbo.[CreateOffice365Service]
GO

CREATE PROCEDURE [dbo].[CreateOffice365Service]
	@ServiceID INT,
	@CompanyName VARCHAR(100),
	@FirstName VARCHAR(50),
	@LastName VARCHAR(50),
	@Address1 VARCHAR(100),
	@Address2 VARCHAR(100),
	@Country VARCHAR(100),
	@City VARCHAR(50),
	@Province VARCHAR(10),
	@ZipCode VARCHAR(20),
	@Phone VARCHAR(20),
	@PrimaryDomainName VARCHAR(100),
	@EmailAddress VARCHAR(255),	
	@CreatedOnUtc datetime,
	@CreatedBy VARCHAR(64),	
	@Duration int,
	@UserID int,
	@UserNameMicrosoft VARCHAR(150)
AS
BEGIN
	INSERT INTO [dbo].[Office365Services]
	(
		ServiceID,
		CompanyName,
		FirstName,
		LastName,
		Address1,
		Address2,
		Country,
		City,
		Province,
		ZipCode,
		Phone,
		PrimaryDomainName,
		EmailAddress,		
		CreatedOnUtc,
		CreatedBy,		
		Duration,
		UserID,
		UserNameMicrosoft
	 )
	VALUES 
	(
		@ServiceID, 
		@CompanyName,
		@FirstName,
		@LastName,
		@Address1,
		@Address2,
		@Country,
		@City,
		@Province,
		@ZipCode,
		@Phone,
		@PrimaryDomainName,
		@EmailAddress,
		@CreatedOnUtc,
		@CreatedBy,		
		@Duration,
		@UserID,
		@UserNameMicrosoft
	)
END

GO


