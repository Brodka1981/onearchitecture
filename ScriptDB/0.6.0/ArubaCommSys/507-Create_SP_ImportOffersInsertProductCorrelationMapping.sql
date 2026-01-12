SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'ImportOffersInsertProductCorrelationMapping')
    DROP PROCEDURE dbo.[ImportOffersInsertProductCorrelationMapping]
GO

CREATE PROCEDURE ImportOffersInsertProductCorrelationMapping 
@MappingTypeId INT,
@TechnorailId INT,
@ProductsServerCode VARCHAR(50),
@ServiceCategoryId INT,
@BandwithCategoryId INT
AS

BEGIN

DECLARE @ProductsServerId INT
SELECT @ProductsServerId = ProductID FROM dbo.COMM_Products WHERE ProductCode = @ProductsServerCode



 INSERT INTO dbo.COMM_ProductTechnorailCorrelationMappings 
(MappingTypeID, ServerTypeProductID, ServiceClassProductID, ProductID, TechnorailID)
SELECT @MappingTypeId, serviceProducts.ProductID, @ProductsServerId, bandwithProducts.ProductID, @TechnorailId 
	FROM COMM_Products serviceProducts
	CROSS JOIN COMM_Products bandwithProducts
	LEFT OUTER JOIN COMM_ProductTechnorailCorrelationMappings m ON
					m.MappingTypeID = 1 AND m.ServiceClassProductID = @ProductsServerId 
					AND m.ServerTypeProductID = serviceProducts.ProductID
					AND m.ProductID = bandwithProducts.ProductID 
	WHERE serviceProducts.ProductCategoryID = @ServiceCategoryId AND
		  bandwithProducts.ProductCategoryID = @BandwithCategoryId AND
		  m.MappingTypeID IS NULL AND
		  @ProductsServerId IS NOT NULL
		  
END
go

commit
go
