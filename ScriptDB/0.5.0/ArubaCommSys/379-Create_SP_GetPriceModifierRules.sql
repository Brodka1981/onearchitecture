SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetPriceModifierRules')
    DROP PROCEDURE dbo.[GetPriceModifierRules]
GO


CREATE procedure [dbo].[GetPriceModifierRules]
	
	@PriceListCode nvarchar(50),
    @BrandCode varchar(64),
	@ProductOrProvisioningParameterTextFilter nvarchar(200) = NULL,
	@CurrentPage int,
	@PageSize int,
	@SortBy varchar(50) = null,
	@SortMode varchar(50) = null,
	@TotRec INT = NULL OUTPUT
AS
	
Begin	

	declare @PriceListID int

	select @PriceListID = COMM_PriceLists.PriceListID from [dbo].COMM_PriceLists 
	inner join COMM_Brands on [dbo].COMM_PriceLists.BrandID  = COMM_Brands.BrandID
	where [dbo].COMM_PriceLists.PriceListCode =  @PriceListCode 
	and COMM_Brands.BrandCode =  @BrandCode

	SELECT A.*
	  FROM (
		Select COMM_PriceModifierRules.*, COMM_PricingTypes.Description PricingTypesDescription,
		COMM_Products.ProductCode, COMM_Products.Name ProductName,
		COMM_Products_Parent.ProductCode ParentProductCode, COMM_Products_Parent.Name ParentProductName,
		COMM_ProductCategories.ProductCategoryCode CategoryCode, COMM_ProductCategories.Name CategoryName,
		COMM_ProductCategories_Parent.ProductCategoryCode ParentCategoryCode, COMM_ProductCategories_Parent.Name ParentCategoryName,
		
		ROW_NUMBER() OVER ( ORDER BY
						CASE  WHEN (IsNull(@SortBy, '') = '') THEN COMM_PriceModifierRules.PriceModifierRuleID END ASC,
						
						CASE  WHEN @SortBy='ParentProductName' and @SortMode='asc' THEN COMM_Products_Parent.Name END ASC,
					    CASE  WHEN @SortBy='ParentProductName' and @SortMode='desc' THEN COMM_Products_Parent.Name END DESC,
						
						CASE  WHEN @SortBy='ProductName' and @SortMode='asc' THEN COMM_Products.Name END ASC,
					    CASE  WHEN @SortBy='ProductName' and @SortMode='desc' THEN COMM_Products.Name END DESC,
						
						CASE  WHEN @SortBy='Amount' and @SortMode='asc' THEN COMM_PriceModifierRules.Price END ASC,
					    CASE  WHEN @SortBy='Amount' and @SortMode='desc' THEN COMM_PriceModifierRules.Price END DESC,
						
						CASE  WHEN @SortBy='ProvisioningParameterName' and @SortMode='asc' THEN COMM_PriceModifierRules.ProvisioningParameterName END ASC,
					    CASE  WHEN @SortBy='ProvisioningParameterName' and @SortMode='desc' THEN COMM_PriceModifierRules.ProvisioningParameterName END DESC,
						
						CASE  WHEN @SortBy='ProvisioningParameterValueExpression' and @SortMode='asc' THEN COMM_PriceModifierRules.ProvisioningParameterValueExpression END ASC,
					    CASE  WHEN @SortBy='ProvisioningParameterValueExpression' and @SortMode='desc' THEN COMM_PriceModifierRules.ProvisioningParameterValueExpression END DESC
						
				        ) AS RowNum
		
		
		FROM COMM_PriceModifierRules
		inner join COMM_PricingTypes on COMM_PriceModifierRules.PricingTypeID = COMM_PricingTypes.PricingTypeID
		left join COMM_Products on COMM_PriceModifierRules.ProductID = COMM_Products.ProductID
		left join COMM_Products COMM_Products_Parent on COMM_PriceModifierRules.ParentProductID = COMM_Products_Parent.ProductID
		left join COMM_ProductCategories on COMM_PriceModifierRules.CategoryID = COMM_ProductCategories.ProductCategoryID
		left join COMM_ProductCategories COMM_ProductCategories_Parent on COMM_PriceModifierRules.ParentCategoryID = COMM_ProductCategories_Parent.ProductCategoryID
		Where  COMM_PriceModifierRules.PriceListID = @PriceListID
		and (@ProductOrProvisioningParameterTextFilter is null or COMM_PriceModifierRules.ProvisioningParameterValueExpression like  '%' + @ProductOrProvisioningParameterTextFilter + '%' or COMM_Products.Name like '%' + @ProductOrProvisioningParameterTextFilter + '%')) A
		WHERE (@CurrentPage is null or (RowNum>=((@CurrentPage-1)*@PageSize)+1))
	   AND (@CurrentPage is null or (RowNum<=((@CurrentPage)*@PageSize)))
		
		
	Select @TotRec = COUNT(*)
	FROM COMM_PriceModifierRules
	left join COMM_Products on COMM_PriceModifierRules.ProductID = COMM_Products.ProductID
	Where  COMM_PriceModifierRules.PriceListID = @PriceListID
	and (@ProductOrProvisioningParameterTextFilter is null or COMM_PriceModifierRules.ProvisioningParameterValueExpression like  '%' + @ProductOrProvisioningParameterTextFilter + '%' or COMM_Products.Name like '%' + @ProductOrProvisioningParameterTextFilter + '%')
	
end





GO
COMMIT
GO
