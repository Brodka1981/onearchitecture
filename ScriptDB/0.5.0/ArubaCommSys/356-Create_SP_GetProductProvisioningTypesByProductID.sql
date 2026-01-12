SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetProductProvisioningTypesByProductID')
    DROP PROCEDURE dbo.[GetProductProvisioningTypesByProductID]
GO

CREATE PROCEDURE [dbo].[GetProductProvisioningTypesByProductID]
	@ProductID INT
AS
BEGIN
	SELECT *
	FROM [dbo].[COMM_ProductsPrevisioningTypes]
	WHERE [ProductID] = @ProductID
END



GO
COMMIT
GO
