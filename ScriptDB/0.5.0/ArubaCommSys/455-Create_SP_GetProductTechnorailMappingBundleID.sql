SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetProductTechnorailMappingBundleID')
    DROP PROCEDURE dbo.[GetProductTechnorailMappingBundleID]
GO

CREATE PROCEDURE [dbo].[GetProductTechnorailMappingBundleID]
	@ServerTypeProductCode VARCHAR(64),
	@ServiceClassProductCode VARCHAR(64),
	@BandwidthProductCode VARCHAR(64)
AS
BEGIN
	SELECT BundleID
	FROM [dbo].[COMM_ProductTechnorailBundleMappings] AS m
        JOIN [dbo].[COMM_Products] AS p1 ON p1.ProductID = m.ServiceClassProductID
        JOIN [dbo].[COMM_Products] AS p2 ON p2.ProductID = m.ServerTypeProductID
        JOIN [dbo].[COMM_Products] AS p3 ON p3.ProductID = m.BandwidthProductID
	WHERE p2.ProductCode = @ServerTypeProductCode 
		AND p1.ProductCode = @ServiceClassProductCode 
		AND p3.ProductCode = @BandwidthProductCode
END



GO
COMMIT
GO
