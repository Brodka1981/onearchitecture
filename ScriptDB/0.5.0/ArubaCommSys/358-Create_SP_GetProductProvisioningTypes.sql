SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetProductProvisioningTypes')
    DROP PROCEDURE dbo.[GetProductProvisioningTypes]
GO

CREATE PROCEDURE [dbo].[GetProductProvisioningTypes]
	@ProductCode NVARCHAR(50)
AS
BEGIN
	DECLARE @ProductID INT
	SELECT @ProductID = ProductID
	FROM dbo.COMM_Products
	WHERE ProductCode = @ProductCode;

	SELECT PrevisioningTypeID
	FROM dbo.COMM_ProductsPrevisioningTypes
	WHERE ProductID = @ProductID
END



GO
COMMIT
GO
