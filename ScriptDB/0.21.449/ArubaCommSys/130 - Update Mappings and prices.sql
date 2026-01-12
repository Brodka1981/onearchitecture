USE [ArubaCommSys]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


UPDATE [ArubaCommSys].[dbo].[COMM_ProductTechnorailSingleMappings]
SET TechnorailID = 4790
where productID = (SELECT ProductID FROM COMM_PRODUCTS WHERE ProductCode = 'OS2_19A')
AND MappingTypeID = 1