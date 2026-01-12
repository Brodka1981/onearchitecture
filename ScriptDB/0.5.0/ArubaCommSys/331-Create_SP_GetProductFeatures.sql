SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetProductFeatures')
    DROP PROCEDURE dbo.[GetProductFeatures]
GO

CREATE PROCEDURE [dbo].[GetProductFeatures]
	@ProductCode NVARCHAR(50)
AS
BEGIN
	DECLARE @ProductID INT
	SELECT @ProductID = ProductID
	FROM dbo.COMM_Products
	WHERE ProductCode = @ProductCode;

	SELECT
		F.ProductFeatureID,
		F.ProductID,
		F.UnitOfMeasurementID,
		U.Abbreviation,
		U.EnglishName,
		F.Name,
		F.Value
	FROM
		dbo.COMM_ProductFeatures AS F
		LEFT JOIN dbo.COMM_UnitsOfMeasurement AS U ON F.UnitOfMeasurementID = U.UnitOfMeasurementID
	WHERE
		F.ProductID = @ProductID
END




GO
COMMIT
GO
