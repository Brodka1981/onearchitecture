SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'SetOffice365MicrosoftData')
   EXEC('CREATE PROCEDURE SetOffice365MicrosoftData AS BEGIN SET NOCOUNT ON; END')
GO

ALTER PROCEDURE SetOffice365MicrosoftData
	@ServiceID INT,
	@UserNameMicrosoft VARCHAR(150),
	@PartnerCenterCustomerId NVARCHAR(100),
	@ArubaAdminPartnerCenterCustomerUserId NVARCHAR(100),
	@ArubaAdminUserName NVARCHAR(100),
	@CustomerAdminPartnerCenterCustomerUserId NVARCHAR(100),
	@CustomerAdminUserName NVARCHAR(100),
	@SubscriptionId	NVARCHAR(100)
AS
BEGIN
	
	UPDATE Office365Services
	SET UserNameMicrosoft = @UserNameMicrosoft,
	PartnerCenterCustomerId = @PartnerCenterCustomerId,
	ArubaAdminPartnerCenterCustomerUserId = @ArubaAdminPartnerCenterCustomerUserId,
	ArubaAdminUserName = @ArubaAdminUserName,
	CustomerAdminPartnerCenterCustomerUserId = @CustomerAdminPartnerCenterCustomerUserId,
	CustomerAdminUserName = @CustomerAdminUserName,
	SubscriptionId = @SubscriptionId
	WHERE ServiceID = @ServiceID
	
END

GO

COMMIT
GO