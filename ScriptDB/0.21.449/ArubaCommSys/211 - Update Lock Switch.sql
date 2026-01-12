USE [ArubaCommSys]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

BEGIN TRAN

	DECLARE @ProductId INT
	DECLARE @OffertaId INT
	
	SELECT @ProductId = ProductId
	  FROM [ArubaCommSys].[dbo].[COMM_Products]
	  where productcode = 'SW1_19A'
	  
	select @OffertaId = ProductCategoryID from [dbo].[COMM_ProductCategories] where [ProductCategoryCode] = 'OFFERTE'
	 
	UPDATE [COMM_CatalogRules] SET Locked = 1 WHERE ProductAId = @ProductId AND ProductCategoryBID = @OffertaId

COMMIT TRAN