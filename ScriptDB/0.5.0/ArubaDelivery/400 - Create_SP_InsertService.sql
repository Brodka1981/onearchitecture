SET XACT_ABORT ON
BEGIN TRAN

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'InsertService')
	DROP PROCEDURE dbo.[InsertService]
GO

CREATE PROCEDURE [dbo].[InsertService]
	@CompanyID INT,
	@CustomerID INT,
	@ProvisioningTypeID INT,
	@ActivatedOnUtc DATETIME = NULL,
	@ExpiresOnUtc DATETIME = NULL,
	@DeactivatedOnUtc DATETIME = NULL,
	@ClassOfServiceID INT,
	@Quantity INT,
	@ServiceID INT OUTPUT
AS
BEGIN
	INSERT INTO [dbo].[Services] (CompanyID,CustomerID,ProvisioningTypeID,ActivatedOnUtc,ExpiresOnUtc,DeactivatedOnUtc,ClassOfServiceID,Quantity)
	VALUES (@CompanyID, @CustomerID, @ProvisioningTypeID, @ActivatedOnUtc, @ExpiresOnUtc, @DeactivatedOnUtc, @ClassOfServiceID, @Quantity)

	SET @ServiceID = SCOPE_IDENTITY()
END

GO
COMMIT