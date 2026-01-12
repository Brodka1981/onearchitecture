SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'CreateOffice365Service')
	DROP PROCEDURE CreateOffice365Service
GO

CREATE PROCEDURE CreateOffice365Service
	@ServiceID 					INT OUTPUT,
	@ParentServiceID 			INT,
	@CompanyID 					INT,
	@CustomerID 				INT,
	@ProvisioningTypeID 		INT,
	@ArticleID 					INT,
	@Quantity 					INT,
	@ServiceStatusID 			INT,
	@OrderID 					INT,
	@PrimaryDomainName 			VARCHAR(100),
	@CreatedOnUtc 				datetime,
	@CreatedBy 					VARCHAR(64),
	@Duration 					INT,
	@LoginID 					INT,
	@Login 						VARCHAR(50) = NULL,
	@UserNameMicrosoft 			VARCHAR(150),
	@PartnerCenterCustomerId 	VARCHAR(100),
	@CustomerAdminUserName 		VARCHAR(100)
AS
BEGIN

	Declare @ClassOfServiceID INT
	Select @ClassOfServiceID = (Select Top 1 ClassOfServiceId
								From ClassOfServiceMappings
								Where CompanyId = @CompanyID and TechnorailArticleId = @ArticleID)

	INSERT INTO Services (ParentServiceID,CompanyID,CustomerID,ProvisioningTypeID,ClassOfServiceID,Quantity, ServiceStatusID,OrderID, LoginID, Login)
	VALUES (@ParentServiceID,
        @CompanyID,
        @CustomerID,
        @ProvisioningTypeID,
        @ClassOfServiceID,
        @Quantity,
        @ServiceStatusID,
        @OrderID,
        @LoginID,
        @Login)
		
	SET @ServiceID = SCOPE_IDENTITY()

	INSERT INTO Office365Services
	(
		ServiceID,
		PrimaryDomainName,
		CreatedOnUtc,
		CreatedBy,		
		Duration,
		UserNameMicrosoft,
		PartnerCenterCustomerId,
		CustomerAdminUserName
	)
	VALUES 
	(
		@ServiceID, 
		@PrimaryDomainName,
		@CreatedOnUtc,
		@CreatedBy,		
		@Duration,
		@UserNameMicrosoft,
		@PartnerCenterCustomerId,
		@CustomerAdminUserName
	)
	
END
GO

COMMIT
GO