USE [ArubaDelivery]
GO

/****** Object:  StoredProcedure [dbo].[CreateService]    Script Date: 03/02/2017 16:39:10 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


ALTER PROCEDURE CreateService
	@CompanyID INT,
	@CustomerID INT,
	@ParentServiceID INT,
	@ProvisioningTypeID INT,
	@ClassOfServiceID INT,
	@Quantity INT,
	@OrderID  INT,
	@LoginID  INT = NULL,
	@Login  VARCHAR(50) = NULL,
	@ServiceID INT OUTPUT
AS
BEGIN
	INSERT INTO Services (CompanyID,CustomerID, ParentServiceID, ProvisioningTypeID,ActivatedOnUtc,ExpiresOnUtc,DeactivatedOnUtc,ClassOfServiceID, ServiceStatusID, Quantity, OrderID , LoginID, Login, CreatedOnUtc)
	VALUES (@CompanyID, @CustomerID, @ParentServiceID, @ProvisioningTypeID, null, null, null, @ClassOfServiceID, 1, @Quantity, @OrderID , @LoginID, @Login, GETUTCDATE())

	SET @ServiceID = SCOPE_IDENTITY()
END


GO


