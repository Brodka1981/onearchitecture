USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'CreateServiceForSubConservation')
	DROP PROCEDURE [dbo].[CreateServiceForSubConservation]
GO

CREATE PROCEDURE [dbo].[CreateServiceForSubConservation]
	@CompanyID INT,
	@CustomerID INT,
	@ParentServiceID INT,
	@ProvisioningTypeID INT,
	@ClassOfServiceID INT,
	@Quantity INT,
	@OrderID  INT,
	@ServiceStatusID int,
	@ExpiresOnUtc DATE,
	@LoginID  INT = NULL,
	@Login  VARCHAR(50) = NULL,	
	@ServiceID INT OUTPUT
AS
BEGIN
	INSERT INTO Services (CompanyID,CustomerID, ParentServiceID, ProvisioningTypeID,ActivatedOnUtc,ExpiresOnUtc,DeactivatedOnUtc,ClassOfServiceID, ServiceStatusID, Quantity, OrderID , LoginID, Login, CreatedOnUtc)
	VALUES (@CompanyID, @CustomerID, @ParentServiceID, @ProvisioningTypeID, null, @ExpiresOnUtc, null, @ClassOfServiceID, @ServiceStatusID, @Quantity, @OrderID , @LoginID, @Login, GETUTCDATE())

	SET @ServiceID = SCOPE_IDENTITY()
END


GO


