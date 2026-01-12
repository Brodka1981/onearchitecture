SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'UpdatePriceModifierRule')
    DROP PROCEDURE dbo.[UpdatePriceModifierRule]
GO



CREATE PROCEDURE [dbo].[UpdatePriceModifierRule]
	@PriceModifierRuleID int,
	@BrandCode varchar(50),
	@CustomerCode varchar(64),
	@PriceListCode varchar(50),
	@ProductCode varchar(50),
	@CategoryCode varchar(50),
	@ParentProductCode varchar(50),
	@ParentCategoryCode varchar(50),
	@ProvisioningParameterName nvarchar(50),
	@ProvisioningParameterValueExpression nvarchar(50),
	@PricingTypeID int,
	@DiscountRate decimal(18,2),
	@Price decimal(18,2)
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
	declare	 @CustomerId int

	select @BrandId = BrandId from COMM_Brands where BrandCode = @BrandCode
	select @CustomerId = SubjectId from CUST_Subjects where SubjectCode = @CustomerCode
	select @CompanyId = OwnerSubjectID from COMM_Brands where BrandID = @BrandId
	select @PriceListID = PriceListID from COMM_PriceLists where PriceListCode = @PriceListCode and BrandID = @BrandId
	select @ProductID = ProductID from COMM_Products where  ProductCode = @ProductCode  and SellerSubjectID = @CompanyId
	select @CategoryID = ProductCategoryID from COMM_ProductCategories where ProductCategoryCode = @CategoryCode  and SellerSubjectID = @CompanyId
	select @ParentProductID = ProductID from COMM_Products where ProductCode = @ParentProductCode  and SellerSubjectID = @CompanyId
	select @ParentCategoryID = ProductCategoryID from COMM_ProductCategories where ProductCategoryCode = @ParentCategoryCode  and SellerSubjectID = @CompanyId
	
	UPDATE [dbo].[COMM_PriceModifierRules]
	   SET [BrandID] = @BrandID
		  ,[CustomerID] = @CustomerID
		  ,[PriceListID] = @PriceListID
		  ,[ProductID] = @ProductID
		  ,[CategoryID] = @CategoryID
		  ,[ParentProductID] = @ParentProductID
		  ,[ParentCategoryID] = @ParentCategoryID
		  ,[ProvisioningParameterName] = @ProvisioningParameterName
		  ,[ProvisioningParameterValueExpression] = @ProvisioningParameterValueExpression
		  ,[PricingTypeID] = @PricingTypeID
		  ,[DiscountRate] = @DiscountRate
		  ,[Price] = @Price
	 WHERE PriceModifierRuleID=@PriceModifierRuleID


END



GO
COMMIT
GO
