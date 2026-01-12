use ArubaCommSys

--Configuration Var
declare @ProductMasterTechnorailId int = 1643

declare @RootProductCategoryCode varchar(50) = 'CLOUD'
declare @RootProductCategoryName varchar(50) = 'Cloud Computing'

declare @CreditProductCategoryCode varchar(50) = 'CLDRICCRED_C'
declare @CreditProductCategoryName varchar(50) = 'Ricarica Credito'
declare @CreditProductCode varchar(50) = 'CLDRICCRED'
declare @CreditProductName varchar(50) = 'Ricarica Credito'
declare @CreditProductTechnorailId int = 1644

declare @DiscountProductCategoryCode varchar(50) = 'CLC_DISCOUNT'
declare @DiscountProductCategoryName varchar(50) = 'Cloud discount'
declare @DiscountProductCode varchar(50) = 'CLC_DISCOUNT'
declare @DiscountProductName varchar(50) = 'Cloud Discount'
declare @DiscountProductTechnorailId int = 1708 

declare @PriceListCode varchar(50) = 'CLOUD'
declare @Price decimal(18,2) = 0
declare @VatRateId int = 1

declare @CompanyId int 
select @CompanyId = SubjectId from CUST_Subjects where SubjectTypeId = 2 and SubjectCode='ARUBA'

declare @BrandId int = null
SELECT @BrandId = BrandId FROM [dbo].[COMM_Brands] where BrandCode = 'Aruba'

declare @PeriodTypeId int = null
SELECT @PeriodTypeId = PeriodTypeId FROM [dbo].[COMM_PeriodTypes] where Description = 'mese/i'

declare @CurrencyId int 
select @CurrencyId = CurrencyId from COMM_Currencies where currencyCode = 'EUR'

declare @PricingtypeId int = 2




--Inernal var
declare @RootProductCategoryId int = null
declare @CreditProductCategoryId int = null
declare @DiscountProductCategoryId int = null

declare @CreditProductId int = null
declare @ProductDiscountId int = null

declare @PricelistId int = null


--Insert root Category CLOUD
if not exists (SELECT * FROM [dbo].[COMM_ProductCategories] where ProductCategoryCode=@RootProductCategoryCode)
begin
	insert into [dbo].[COMM_ProductCategories]
		([ProductCategoryCode],[Name],[ParentCategoryID],[SellerSubjectID])
	values 
		(@RootProductCategoryCode,@RootProductCategoryName,null,@CompanyId)

	SET @RootProductCategoryId = SCOPE_IDENTITY()
END
else
begin
	SELECT @RootProductCategoryId = ProductCategoryId 
	  FROM [dbo].[COMM_ProductCategories] 
	 where ProductCategoryCode=@RootProductCategoryCode
end	

--Insert Credit Category CLOUD
if not exists (SELECT * FROM [dbo].[COMM_ProductCategories] where ProductCategoryCode=@CreditProductCategoryCode)
begin
	insert into [dbo].[COMM_ProductCategories]
		([ProductCategoryCode],[Name],[ParentCategoryID],[SellerSubjectID])
	values 
		(@CreditProductCategoryCode,@CreditProductCategoryName,@RootProductCategoryId,@CompanyId)

	SET @CreditProductCategoryId = SCOPE_IDENTITY()
END
else
begin
	SELECT @CreditProductCategoryId = ProductCategoryId 
	  FROM [dbo].[COMM_ProductCategories] 
	 where ProductCategoryCode=@CreditProductCategoryCode
end	

--Insert Discount Category CLOUD
if not exists (SELECT * FROM [dbo].[COMM_ProductCategories] where ProductCategoryCode=@DiscountProductCategoryCode)
begin
	insert into [dbo].[COMM_ProductCategories]
		([ProductCategoryCode],[Name],[ParentCategoryID],[SellerSubjectID])
	values 
		(@DiscountProductCategoryCode,@DiscountProductCategoryName,@RootProductCategoryId,@CompanyId)

	SET @DiscountProductCategoryId = SCOPE_IDENTITY()
END
else
begin
	SELECT @DiscountProductCategoryId = ProductCategoryId 
	  FROM [dbo].[COMM_ProductCategories] 
	 where ProductCategoryCode=@DiscountProductCategoryCode
end	



--Insert Product Credit
if not exists (SELECT * FROM [dbo].[COMM_Products] where ProductCode=@CreditProductCode)
begin
	insert into [dbo].[COMM_Products]
		([ProductCode],[Name],[VatRateID],[SellerSubjectID],[ProductCategoryID],[DisplayName])
	values 
		(@CreditProductCode,@CreditProductName,@VatRateId,@CompanyId,@CreditProductCategoryId,@CreditProductName)
	
	SET @CreditProductId = SCOPE_IDENTITY()
end
else
begin
	SELECT @CreditProductId = ProductId 
	  FROM [dbo].[COMM_Products] 
	 where ProductCode=@CreditProductCode
end


--Insert Product Discount
if not exists (SELECT * FROM [dbo].[COMM_Products] where ProductCode=@DiscountProductCode)
begin
	insert into [dbo].[COMM_Products]
		([ProductCode],[Name],[VatRateID],[SellerSubjectID],[ProductCategoryID],[DisplayName])
	values 
		(@DiscountProductCode,@DiscountProductName,@VatRateId,@CompanyId,@DiscountProductCategoryId,@DiscountProductName)
	
	SET @ProductDiscountId = SCOPE_IDENTITY()
end
else
begin
	SELECT @ProductDiscountId = ProductId 
	  FROM [dbo].[COMM_Products] 
	 where ProductCode=@DiscountProductCode
end


--PriceList
if not exists (SELECT * FROM [dbo].[COMM_PriceLists] where PriceListCode=@PriceListCode)
begin
	insert into [dbo].[COMM_PriceLists]
		([PriceListCode],[Name],[CurrencyID],[BrandID],[CompanyID],[CreatedOnUtc],[CreatedBy]
		,[ModifyOnUtc],[ModifiedBy],[ValidityBeginUtc],[ProductCategoryID])
	values 
		(@PriceListCode,@PriceListCode,@CurrencyId,@BrandId,@CompanyId, GETUTCDATE(),'system'
		,null,null,GETDATE(),@RootProductCategoryId)

	SET @PricelistId = SCOPE_IDENTITY()
end
else
begin
	SELECT @PricelistId = PriceListID 
	  FROM [dbo].[COMM_PriceLists] 
	 where PriceListCode=@PriceListCode
end

--PriceListelement Product
if not exists (SELECT * FROM [dbo].[COMM_PriceListElements] where PriceListId=@PriceListId and ProductID=@CreditProductId)
begin
	insert into [dbo].[COMM_PriceListElements]
		([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID]
        ,[PriceListID],[CreatedOnUtc],[CreatedBy],[ModifyOnUtc],[ModifiedBy],[ModifierCallback]
		,[ValidityBeginUtc],[ValidityEndUtc])
	values 
		(@Price,12,1,@PeriodTypeId,@PricingtypeId, @CreditProductId,1
		,@PriceListId,GETUTCDATE(),'system',null,null,null,
		GETDATE(),null)
end

--Mapping Product
if not exists (SELECT * FROM [dbo].[COMM_ProductTechnorailSingleMappings] where ProductId = @CreditProductId)
begin
	insert into [dbo].[COMM_ProductTechnorailSingleMappings]
		([MappingTypeId],[ProductID],[TechnorailID])
	values 
		(1,@CreditProductId,@CreditProductTechnorailId)
end

--Mapping Product Discount
if not exists (SELECT * FROM [dbo].[COMM_ProductTechnorailSingleMappings] where ProductId = @ProductDiscountId)
begin
	insert into [dbo].[COMM_ProductTechnorailSingleMappings]
		([MappingTypeId],[ProductID],[TechnorailID])
	values 
		(1,@ProductDiscountId,@DiscountProductTechnorailId)
end

--Mapping Master Category Product
if not exists (SELECT * FROM [dbo].[COMM_ProductCategoryTechnorailSingleMappings] where [ProductCategoryID] = @RootProductCategoryId)
begin
	insert into [dbo].[COMM_ProductCategoryTechnorailSingleMappings]
		([MappingTypeId],[ProductCategoryID],[TechnorailID])
	values 
		(1,@RootProductCategoryId,@ProductMasterTechnorailId)
end

