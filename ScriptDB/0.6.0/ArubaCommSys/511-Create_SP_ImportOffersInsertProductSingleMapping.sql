SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'ImportOffersInsertProductSingleMapping')
    DROP PROCEDURE dbo.[ImportOffersInsertProductSingleMapping]
GO

CREATE PROCEDURE [dbo].[ImportOffersInsertProductSingleMapping] 
	@MappingTypeId INT,
	@TechnorailId INT,
	@ProductsServerCode VARCHAR(50)
AS
BEGIN
	DECLARE @ProductsServerId INT
	SELECT @ProductsServerId = ProductID FROM dbo.COMM_Products WHERE ProductCode = @ProductsServerCode

	IF (@ProductsServerId IS NOT NULL)
	BEGIN
		IF NOT EXISTS(SELECT * FROM dbo.COMM_ProductTechnorailSingleMappings WHERE MappingTypeID = @MappingTypeId AND ProductID = @ProductsServerId)
			INSERT INTO dbo.COMM_ProductTechnorailSingleMappings (MappingTypeID, ProductID, TechnorailID)
			VALUES (@MappingTypeId, @ProductsServerId, @TechnorailId)
		ELSE
			UPDATE dbo.COMM_ProductTechnorailSingleMappings
			SET TechnorailID = @TechnorailId
			WHERE MappingTypeID = @MappingTypeId AND ProductID = @ProductsServerId
	END
END
go

commit
go
