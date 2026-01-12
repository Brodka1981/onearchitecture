USE [ArubaCommSys]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_BaseConfigurationsProducts] WHERE BaseConfigurationID = (SELECT BaseConfigurationID FROM [dbo].[COMM_BaseConfigurations] WHERE MainProductCode = 'PRO5_8_19A') AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CPNV14_19A' AND SellerSubjectID = 1)) BEGIN
	DELETE FROM [dbo].[COMM_BaseConfigurationsProducts] 
	WHERE BaseConfigurationID = (SELECT BaseConfigurationID FROM [dbo].[COMM_BaseConfigurations] WHERE MainProductCode = 'PRO5_8_19A')
	AND ProductID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CPNV14_19A' AND SellerSubjectID = 1)
END

IF EXISTS (SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_CatalogRules] WHERE ProductAID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CPNV14_19A' AND SellerSubjectID = 1) AND ProductBID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'PRO5_8_19A' AND SellerSubjectID = 1)) BEGIN
	DELETE FROM [dbo].[COMM_CatalogRules]
	WHERE ProductAID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'CPNV14_19A' AND SellerSubjectID = 1)
	AND ProductBID = (SELECT ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'PRO5_8_19A' AND SellerSubjectID = 1)
END