SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetProductCategoryBrandOrderIndex')
    DROP PROCEDURE dbo.[GetProductCategoryBrandOrderIndex]
GO

CREATE procedure [dbo].[GetProductCategoryBrandOrderIndex]
	@BrandCode varchar(64)
as
Begin	

	select ProductCategoryID, [Index] 
	from COMM_ProductCategoryBrandOrderIndex
	     inner join COMM_Brands on COMM_Brands.BrandId=COMM_ProductCategoryBrandOrderIndex.BrandID
	Where UPPER(BrandCode) = UPPER(@BrandCode)

End




GO
COMMIT
GO
