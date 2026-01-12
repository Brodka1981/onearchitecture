use ArubaCommSys 
begin tran

IF NOT EXISTS(SELECT 1
		FROM [dbo].[COMM_ProductCategoryTechnorailSingleMappingTypes] 
	       WHERE MappingTypeID = 1)
	         
	INSERT INTO [dbo].[COMM_ProductCategoryTechnorailSingleMappingTypes] ([MappingTypeID],[Description]) 
	VALUES (1,'Mapping Category to Technorail Principal Order ArticleId')
	

commit