SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetCatalogRules')
    DROP PROCEDURE dbo.[GetCatalogRules]
GO

CREATE PROCEDURE [dbo].[GetCatalogRules]	        
	@BrandCode varchar(64)
AS
	
Begin	
   declare @BrandID as int
	select @BrandID = max(BrandID)
	  from COMM_Brands  
	 where BrandCode=@BrandCode	   
	 
	select [CatalogRuleID],[ProductAID],[ProductBID],[CatalogRuleTypeID],[BrandID],[ProductCategoryAID],[ProductCategoryBID],[MinQuantity],[MaxQuantity]
	  from COMM_CatalogRules
	 where CatalogRuleTypeID in (1,2,3)
	   and BrandID = @BrandID
end

GO
COMMIT
GO