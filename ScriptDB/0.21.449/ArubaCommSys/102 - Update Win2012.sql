USE [ArubaCommSys]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

BEGIN TRAN

	DECLARE @ProductId INT

	SELECT @ProductId = ProductId
	  FROM [ArubaCommSys].[dbo].[COMM_Products]
	  where productcode = 'OSW1_19A'
	 
	UPDATE [COMM_PriceListElements] SET Price = 24.0 WHERE ProductId = @ProductId
	
	SELECT @ProductId = ProductId
	  FROM [ArubaCommSys].[dbo].[COMM_Products]
	  where productcode = 'OSW2_19A'
	 
	UPDATE [COMM_PriceListElements] SET Price = 144.0 WHERE ProductId = @ProductId

COMMIT TRAN