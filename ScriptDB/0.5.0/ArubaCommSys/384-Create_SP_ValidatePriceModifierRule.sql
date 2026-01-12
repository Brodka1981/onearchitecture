SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'ValidatePriceModifierRule')
    DROP PROCEDURE dbo.[ValidatePriceModifierRule]
GO



CREATE PROCEDURE [dbo].[ValidatePriceModifierRule]

	@CheckCode varchar(250),
	@BrandCode varchar(50),
	@PriceListCode varchar(50),
	@ProductCode varchar(50),
	@CategoryCode varchar(50),
	@ParentProductCode varchar(50),
	@ParentCategoryCode varchar(50),
	@PricingTypeID int
AS
BEGIN
	SET NOCOUNT ON
	
	declare  @CompanyId int
	declare  @PriceListID     int
	declare  @ProductID     int
	declare  @CategoryID       int
	declare  @ParentProductID  int
	declare  @ParentCategoryID int
	declare  @BrandId int

	select @BrandId = BrandId from COMM_Brands where BrandCode = @BrandCode
	select @CompanyId = OwnerSubjectID from COMM_Brands where BrandID = @BrandId
	select @PriceListID = PriceListID from COMM_PriceLists where PriceListCode = @PriceListCode and BrandID = @BrandId
	select @ProductID = ProductID from COMM_Products where  ProductCode = @ProductCode  and SellerSubjectID = @CompanyId
	select @CategoryID = ProductCategoryID from COMM_ProductCategories where ProductCategoryCode = @CategoryCode  and SellerSubjectID = @CompanyId
	select @ParentProductID = ProductID from COMM_Products where ProductCode = @ParentProductCode  and SellerSubjectID = @CompanyId
	select @ParentCategoryID = ProductCategoryID from COMM_ProductCategories where ProductCategoryCode = @ParentCategoryCode  and SellerSubjectID = @CompanyId

	if(@CheckCode is not null and @BrandId is not null)
	begin

		if(@CheckCode = 'UNIQUE_PRODUCTCODE')
		begin
			select PriceModifierRuleID from COMM_PriceModifierRules where BrandId = @BrandId and ProductID = @ProductId 
		end

		if(@CheckCode = 'UNIQUE_PRODUCTCODE_PRICINGTYPEID')
		begin
			select PriceModifierRuleID from COMM_PriceModifierRules where BrandId = @BrandId and ProductID = @ProductId and PricingTypeId = @PricingTypeID
		end

		if(@CheckCode = 'UNIQUE_PRODUCTCODE_PARENTPRODUCTCODE')
		begin
			select PriceModifierRuleID from COMM_PriceModifierRules where BrandId = @BrandId and ProductID = @ProductId and  ParentProductID= @ParentProductID
		end

		if(@CheckCode = 'UNIQUE_PRODUCTCODE_PARENTPRODUCTCATEGORY')
		begin
			select PriceModifierRuleID from COMM_PriceModifierRules where BrandId = @BrandId and ProductID = @ProductId and  ParentCategoryID= @ParentCategoryID
		end

		if(@CheckCode = 'UNIQUE_PRODUCTCODE_PARENTPRODUCTCODE_PARENTPRODUCTCATEGORY')
		begin
			select PriceModifierRuleID from COMM_PriceModifierRules where BrandId = @BrandId and ProductID = @ProductId  and  ParentProductID= @ParentProductID and  ParentCategoryID= @ParentCategoryID
		end

	end


END



GO
COMMIT
GO
