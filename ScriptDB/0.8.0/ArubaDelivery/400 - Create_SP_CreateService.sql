SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'CreateService')
	DROP PROCEDURE dbo.[CreateService]
GO

CREATE PROCEDURE [dbo].[CreateService]
	@CompanyID INT,
	@CustomerID INT,
	@ParentServiceID INT,
	@ProvisioningTypeID INT,
	@ClassOfServiceID INT,
	@Quantity INT,
	@OrderID  INT,
	@ServiceID INT OUTPUT	
AS
BEGIN
	INSERT INTO [dbo].[Services] (CompanyID,CustomerID, ParentServiceID, ProvisioningTypeID,ActivatedOnUtc,ExpiresOnUtc,DeactivatedOnUtc,ClassOfServiceID, ServiceStatusID, Quantity, OrderID)
	VALUES (@CompanyID, @CustomerID, @ParentServiceID, @ProvisioningTypeID, null, null, null, @ClassOfServiceID, 1, @Quantity, @OrderID)

	SET @ServiceID = SCOPE_IDENTITY()
END

GO
COMMIT