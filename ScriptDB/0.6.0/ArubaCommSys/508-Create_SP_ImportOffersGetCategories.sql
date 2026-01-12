SET XACT_ABORT ON
BEGIN TRAN

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'ImportOffersGetCategories')
    DROP PROCEDURE dbo.[ImportOffersGetCategories]
GO

CREATE PROCEDURE [dbo].[ImportOffersGetCategories]
AS
BEGIN
	IF NOT EXISTS(SELECT * FROM dbo.COMM_ProductCategories WHERE ProductCategoryCode = 'OFFERTE' AND SellerSubjectID = 1)
		INSERT INTO dbo.COMM_ProductCategories (ProductCategoryCode, Name, ParentCategoryID, SellerSubjectID)
		VALUES ('OFFERTE', 'Offerte', (SELECT ProductCategoryID FROM dbo.COMM_ProductCategories WHERE ProductCategoryCode = 'DED-SRV' AND SellerSubjectID = 1), 1)

	SELECT ProductCategoryCode, ProductCategoryID 
	FROM dbo.COMM_ProductCategories 
	WHERE ProductCategoryCode IN('OFFERTE', 'HWNV', 'RAMNV', 'CPUNV', 'HDDNV', 'RAIDNV', 'POWNV')
END

GO
COMMIT