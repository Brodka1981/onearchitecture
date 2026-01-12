USE [ArubaCommSys]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

BEGIN TRAN
if  not exists (SELECT * from [dbo].[COMM_Products] where ProductCode = 'SD1MONFREE')   begin
	INSERT INTO [dbo].[COMM_Products]
		   ([ProductCode]
		   ,[Name]
		   ,[VatRateID]
		   ,[SellerSubjectID]
		   ,[ProductCategoryID]
		   ,[DisplayName])
	 VALUES
		   ('SD1MONFREE'
		   ,'Sconto SD 12 mesi + 1 gratis'
		   ,1
		   ,1
		   ,(SELECT ProductCategoryId FROM [ArubaCommSys].[dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'DED-SRV')
		   ,'Sconto SD 12 mesi + 1 gratis')
	END
	
DECLARE		@productID INT
SELECT @productID = ProductID from COMM_Products WHERE ProductCode = 'SD1MONFREE'

if  not exists (SELECT * from [dbo].[COMM_ProductTechnorailSingleMappings] where TechnorailID = 4808)   begin
	INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings]
           ([MappingTypeID]
           ,[ProductID]
           ,[TechnorailID]
           ,[IDVarianteArticolo_Technorail])
     VALUES
           (1
           ,@productID
           ,4808
           ,NULL)
END

--update name
update [dbo].[COMM_Products] set Name = 'Sconto per promo 12+1' where [ProductCode] = 'SD1MONFREE'

COMMIT TRAN
