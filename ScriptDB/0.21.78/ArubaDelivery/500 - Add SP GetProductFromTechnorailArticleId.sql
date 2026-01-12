SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaCommSys]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetProductFromTechnorailArticleId')
	DROP PROCEDURE [dbo].[GetProductFromTechnorailArticleId]
GO

CREATE PROCEDURE [dbo].[GetProductFromTechnorailArticleId]
	@TechnorailArticleID INT
AS
BEGIN

	DECLARE @ProductId INT;

	SELECT @ProductId = ProductID
	  FROM COMM_ProductTechnorailSingleMappings
	 WHERE MappingTypeID = 1 AND TechnorailID = @TechnorailArticleID

	SELECT p.ProductCode, 
		   p.Name, 
		   p.DisplayName, 
		   pc.ProductCategoryCode
	  FROM COMM_Products p INNER JOIN COMM_ProductCategories pc ON (p.ProductCategoryID = pc.ProductCategoryID)
	 WHERE ProductID = @ProductId 	   

END
GO

COMMIT TRAN
