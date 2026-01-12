USE [ArubaDelivery]
GO
/****** Object:  StoredProcedure [dbo].[CreateOffice365Service]    Script Date: 22/12/2016 10:10:32 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

ALTER PROCEDURE CreateOffice365Service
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
	@CustomerAdminUserName 		VARCHAR(100),
	@DomainConfigurationTypeID	INT
AS
BEGIN

	Declare @ClassOfServiceID INT
	Select @ClassOfServiceID = (Select Top 1 ClassOfServiceId
								From ClassOfServiceMappings
								Where CompanyId = @CompanyID and TechnorailArticleId = @ArticleID)

	INSERT INTO Services (ParentServiceID,CompanyID,CustomerID,ProvisioningTypeID,ClassOfServiceID,Quantity, ServiceStatusID,OrderID, LoginID, Login, CreatedOnUtc)
	VALUES (@ParentServiceID,
        @CompanyID,
        @CustomerID,
        @ProvisioningTypeID,
        @ClassOfServiceID,
        @Quantity,
        @ServiceStatusID,
        @OrderID,
        @LoginID,
        @Login,
		@CreatedOnUtc)
		
	SET @ServiceID = SCOPE_IDENTITY()

	INSERT INTO Office365Services
	(
		ServiceID,
		PrimaryDomainName,
		CreatedBy,		
		Duration,
		UserNameMicrosoft,
		PartnerCenterCustomerId,
		CustomerAdminUserName,
		DomainConfigurationTypeID
	)
	VALUES 
	(
		@ServiceID, 
		@PrimaryDomainName,
		@CreatedBy,		
		@Duration,
		@UserNameMicrosoft,
		@PartnerCenterCustomerId,
		@CustomerAdminUserName,
		@DomainConfigurationTypeID
	)
	
END
