SET XACT_ABORT ON
BEGIN TRAN

IF NOT EXISTS (SELECT * FROM [dbo].[COMM_ProductTechnorailSingleMappingTypes] WHERE [MappingTypeID] = 1)
	INSERT [dbo].[COMM_ProductTechnorailSingleMappingTypes] ([MappingTypeID], [Description]) VALUES (1, 'Product to Article')
    
IF NOT EXISTS (SELECT * FROM [dbo].[COMM_ProductTechnorailSingleMappingTypes] WHERE [MappingTypeID] = 2)
	INSERT [dbo].[COMM_ProductTechnorailSingleMappingTypes] ([MappingTypeID], [Description]) VALUES (2, 'Product to DedicatedServerOrderElementType')
    
IF NOT EXISTS (SELECT * FROM [dbo].[COMM_ProductTechnorailSingleMappingTypes] WHERE [MappingTypeID] = 3)
	INSERT [dbo].[COMM_ProductTechnorailSingleMappingTypes] ([MappingTypeID], [Description]) VALUES (3, 'Service class to Article for Dedicated Server')
    
IF NOT EXISTS (SELECT * FROM [dbo].[COMM_ProductTechnorailSingleMappingTypes] WHERE [MappingTypeID] = 4)
	INSERT [dbo].[COMM_ProductTechnorailSingleMappingTypes] ([MappingTypeID], [Description]) VALUES (4, 'Service class to Article for Managed Server')
    
IF NOT EXISTS (SELECT * FROM [dbo].[COMM_ProductTechnorailSingleMappingTypes] WHERE [MappingTypeID] = 5)
	INSERT [dbo].[COMM_ProductTechnorailSingleMappingTypes] ([MappingTypeID], [Description]) VALUES (5, 'Service class to Article for WebMatrix')

COMMIT
GO