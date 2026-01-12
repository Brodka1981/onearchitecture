SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetAllProductFeatures')
    DROP PROCEDURE dbo.[GetAllProductFeatures]
GO

CREATE PROCEDURE [dbo].[GetAllProductFeatures]
AS
BEGIN
	SELECT
		F.[ProductFeatureID],
		F.[ProductID],
		F.[ProductVariantID],
		UPPER(F.[ProductFeatureCode]) AS ProductFeatureCode,
		F.[Name] AS ProductFeatureName,
		F.[Value] AS ProductFeatureValue,
		U.[Abbreviation] AS UnitAbbreviation,
		U.[EnglishName] AS UnitName
	FROM
		dbo.COMM_ProductFeatures AS F
		JOIN dbo.COMM_UnitsOfMeasurement AS U ON F.UnitOfMeasurementID = U.UnitOfMeasurementID
END




GO
COMMIT
GO
