USE [ArubaCommSys]
GO
/****** Object:  StoredProcedure [dbo].[USP_MyDatacenter_GetCustomerModules]    Script Date: 12/6/2022 2:51:19 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'GetAllMyDatacenterBaseConfigurations')
    DROP PROCEDURE [dbo].[GetAllMyDatacenterBaseConfigurations]
GO
CREATE PROCEDURE [dbo].[GetAllMyDatacenterBaseConfigurations] 	 
AS
BEGIN
	SET FMTONLY OFF

	select mapping.TechnorailID TechnorailArticleId,
		   pServer.ProductId ServerHardwareProductId, max(pServer.ProductCode) ServerHardwareProductCode, 
	       pAddon.ProductId ServerAddonProductId,max(pAddon.ProductCode) ServerAddonProductCode,max(pAddon.Name) ServerAddonName,max(catPAddon.ProductCategoryCode) ServerAddonProductCategoryCode,
	       min(pl.ValidityBeginUtc) StartDate
	from COMM_BaseConfigurations bc
		inner join COMM_BaseConfigurationsProducts bcp on bc.BaseConfigurationID = bcp.BaseConfigurationID
		inner join COMM_Products pAddon on  pAddon.ProductID = bcp.ProductID
		inner join COMM_Products pServer on pServer.ProductCode = bc.MainProductCode
		inner join COMM_ProductCategories catServer on catServer.ProductCategoryID = pServer.ProductCategoryID
		inner join COMM_ProductCategories catPServer on catPServer.ProductCategoryID = catServer.ParentCategoryID
		inner join COMM_ProductTechnorailSingleMappings mapping on mapping.ProductID = pServer.ProductId and mapping.MappingTypeID = 1
		inner join COMM_ProductCategories catPAddon on catPAddon.ProductCategoryID = pAddon.ProductCategoryID
		inner join COMM_PriceListElements ple on ple.ProductId=pAddon.ProductID
		inner join COMM_PriceLists pl on pl.PriceListId=ple.PriceListId
	where catPServer.ProductCategoryCode IN ('SERVER','DED-SRV')
	group by mapping.TechnorailID,pServer.ProductId,pAddon.ProductId

END
