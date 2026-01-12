SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'InsertPriceModifierRule')
    DROP PROCEDURE dbo.[InsertPriceModifierRule]
GO



CREATE PROCEDURE [dbo].[InsertPriceModifierRule]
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



	INSERT INTO [dbo].[COMM_PriceModifierRules]
			   ([BrandID]
			   ,[CustomerID]
			   ,[PriceListID]
			   ,[ProductID]
			   ,[CategoryID]
			   ,[ParentProductID]
			   ,[ParentCategoryID]
			   ,[ProvisioningParameterName]
			   ,[ProvisioningParameterValueExpression]
			   ,[PricingTypeID]
			   ,[DiscountRate]
			   ,[Price])
		 VALUES
			   (@BrandID
			   ,@CustomerID
			   ,@PriceListID
			   ,@ProductID
			   ,@CategoryID
			   ,@ParentProductID
			   ,@ParentCategoryID
			   ,@ProvisioningParameterName
			   ,@ProvisioningParameterValueExpression
			   ,@PricingTypeID
			   ,@DiscountRate
			   ,@Price)

END



GO
COMMIT
GO
