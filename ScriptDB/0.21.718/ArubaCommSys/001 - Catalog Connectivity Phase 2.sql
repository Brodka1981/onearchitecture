use ArubaCommSys

begin tran

--Categories
declare @ConnectivityFiberCategoryCode varchar(50) = 'FIBER'

declare @ConnectivityFiberSupportCategoryCode varchar(50) = 'FIBER_SUPPORT'
declare @ConnectivityFiberSupportCategoryName varchar(50) = 'Assistenza Fibra'

declare @ConnectivityFiberRouterCategoryCode varchar(50) = 'FIBER_ROUTER'
declare @ConnectivityFiberRouterCategoryName varchar(50) = 'Router Fibra'

declare @ConnectivityFiberActivationCategoryCode varchar(50) = 'FIBER_ACTIVATION'
declare @ConnectivityFiberActivationCategoryName varchar(50) = 'Attivazione Fibra'

declare @ConnectivityFiberExtraCostsCategoryCode varchar(50) = 'FIBER_EXTRA_COSTS'
declare @ConnectivityFiberExtraCostsCategoryName varchar(50) = 'Costo extra Fibra'

declare @ConnectivityFiberPrincipalProductTechnorailId int = 4862


--Products
declare @ConnectivityFiberBaseProductCode varchar(50) = 'FIBER_BASE'
declare @ConnectivityFiberBaseProductName varchar(128) = 'Fibra Aruba'
declare @ConnectivityFiberBaseProductDisplayName varchar(128) = 'Fibra Aruba 1000 Mb/s in download e 300 Mb/s in upload'
declare @ConnectivityFiberBaseProductPrice decimal(18,2) = 23.35
declare @ConnectivityFiberBaseProductTechnorailId int = 4863
DECLARE @ConnectivityFiberBaseProductAvailabilityArea NVARCHAR(128) = 'AB;CD'

declare @ConnectivityFiberSuperProductCode varchar(50) = 'FIBER_SUPER'
declare @ConnectivityFiberSuperProductName varchar(128) = 'Super Fibra Aruba'
declare @ConnectivityFiberSuperProductDisplayName varchar(128) = 'Super Fibra Aruba 1000 Mb/s in download e 500 Mb/s in upload'
declare @ConnectivityFiberSuperProductPrice decimal(18,2) = 64.34
declare @ConnectivityFiberSuperProductTechnorailId int = 4864
DECLARE @ConnectivityFiberSuperProductAvailabilityArea NVARCHAR(128) = 'AB'

declare @ConnectivityFiberSupportBaseProductCode varchar(50) = 'FIBER_SUPPORT_BASE'
declare @ConnectivityFiberSupportBaseProductName varchar(128) = 'Assistenza'
declare @ConnectivityFiberSupportBaseProductDisplayName varchar(128) = 'Assistenza'
declare @ConnectivityFiberSupportBaseProductPrice decimal(18,2) = 0
declare @ConnectivityFiberSupportBaseProductTechnorailId int = 5161

declare @ConnectivityFiberSupportPlusProductCode varchar(50) = 'FIBER_SUPPORT_PLUS'
declare @ConnectivityFiberSupportPlusProductName varchar(128) = 'Assistenza Plus'
declare @ConnectivityFiberSupportPlusProductDisplayName varchar(128) = 'Assistenza Plus'
declare @ConnectivityFiberSupportPlusProductPrice decimal(18,2) = 0
declare @ConnectivityFiberSupportPlusProductTechnorailId int = 5162

declare @ConnectivityFiberRouterProductCode varchar(50) = 'FIBER_ROUTER_FRITZ_7530'
declare @ConnectivityFiberRouterProductName varchar(128) = 'Router FritzBox 7530'
declare @ConnectivityFiberRouterProductDisplayName varchar(128) = 'Router FritzBox 7530'
declare @ConnectivityFiberRouterProductPrice decimal(18,2) = 0
declare @ConnectivityFiberRouterProductTechnorailId int = 5163

declare @ConnectivityFiberActivationABProductCode varchar(50) = 'FIBER_ACTIVATION_BASE'
declare @ConnectivityFiberActivationABProductName varchar(128) = 'Attivazione'
declare @ConnectivityFiberActivationABProductDisplayName varchar(128) = 'Attivazione'
declare @ConnectivityFiberActivationABProductPrice decimal(18,2) = 0
declare @ConnectivityFiberActivationABProductTechnorailId int = 5190

declare @ConnectivityFiberActivationCDProductCode varchar(50) = 'FIBER_ACTIVATION_WHITEAREA'
declare @ConnectivityFiberActivationCDProductName varchar(128) = 'Attivazione in aree bianche'
declare @ConnectivityFiberActivationCDProductDisplayName varchar(128) = 'Attivazione in aree bianche'
declare @ConnectivityFiberActivationCDProductPrice decimal(18,2) = 98.36
declare @ConnectivityFiberActivationCDProductTechnorailId int = 5191

declare @ConnectivityFiberCustomInstallationProductCode varchar(50) = 'FIBER_EXTRA_CUSTOMINSTALL'
declare @ConnectivityFiberCustomInstallationProductName varchar(128) = 'Installazione personalizzata'
declare @ConnectivityFiberCustomInstallationProductDisplayName varchar(128) = 'Installazione personalizzata'
declare @ConnectivityFiberCustomInstallationProductPrice decimal(18,2) = 57.37
declare @ConnectivityFiberCustomInstallationProductTechnorailId int = 5194

declare @ConnectivityFiberExtraDacChangeProductCode varchar(50) = 'FIBER_EXTRA_DACCHANGE'

--PriceList
declare @ConnectivityPriceListCode varchar(50) = 'CONNECTIVITY_20A'
declare @ConnectivityPriceListName varchar(50) = 'CONNECTIVITY PriceList 2020'


--Variabiles
declare @CompanyId int
declare @ConnectivityMasterCategoryId int
declare @ConnectivityFiberCategoryId int
declare @ConnectivityFiberSupportCategoryId int
declare @ConnectivityFiberRouterCategoryId int
declare @ConnectivityFiberActivationCategoryId int
declare @ConnectivityFiberExtraCostsCategoryId int
declare @ConnectivityFiberBaseProductId int
declare @ConnectivityFiberSuperProductId int
declare @ConnectivityFiberSupportBaseProductId int
declare @ConnectivityFiberSupportPlusProductId int
declare @ConnectivityFiberRouterProductId int
declare @ConnectivityFiberActivationABProductId int
declare @ConnectivityFiberActivationCDProductId int
declare @ConnectivityFiberCustomInstallationProductId int
declare @ConnectivityFiberExtraDacChangeProductId int
declare @ConnectivityPriceListId int
declare @VatRateId int = 1
declare @CurrencyId int
declare @BrandId int
declare @PeriodTypeID int

--Base datas
SELECT @CompanyId = SubjectId FROM CUST_Subjects where SubjectCode = 'ARUBA'
select @ConnectivityFiberCategoryId = ProductCategoryId from COMM_ProductCategories where ProductCategoryCode = @ConnectivityFiberCategoryCode
SELECT @CompanyId = SubjectId FROM CUST_Subjects where SubjectCode = 'ARUBA'
SELECT @BrandId = BrandId FROM COMM_Brands where BrandCode = 'ARUBA'
SELECT @CurrencyId = CurrencyID FROM COMM_Currencies where CurrencyCode = 'EUR'
select @PeriodTypeID = PeriodTypeID from COMM_PeriodTypes where Description = 'mese/i'
select @ConnectivityMasterCategoryId = ProductCategoryId from COMM_ProductCategories where ProductCategoryCode = 'CONNECTIVITY'
select @ConnectivityFiberCategoryId = ProductCategoryId from COMM_ProductCategories where ProductCategoryCode = 'FIBER'


--Fiber support category
select @ConnectivityFiberSupportCategoryId = ProductCategoryId from COMM_ProductCategories where ProductCategoryCode = @ConnectivityFiberSupportCategoryCode
if @ConnectivityFiberSupportCategoryId is null
begin
	
	INSERT INTO [dbo].[COMM_ProductCategories]
           ([ProductCategoryCode]
           ,[Name]
           ,[ParentCategoryID]
           ,[SellerSubjectID])
     VALUES
           (@ConnectivityFiberSupportCategoryCode,
            @ConnectivityFiberSupportCategoryName,
            @ConnectivityFiberCategoryId,
            @CompanyId)

	set @ConnectivityFiberSupportCategoryId = SCOPE_IDENTITY()
end

--Fiber router category
select @ConnectivityFiberRouterCategoryId = ProductCategoryId from COMM_ProductCategories where ProductCategoryCode = @ConnectivityFiberRouterCategoryCode
if @ConnectivityFiberRouterCategoryId is null
begin
	
	INSERT INTO [dbo].[COMM_ProductCategories]
           ([ProductCategoryCode]
           ,[Name]
           ,[ParentCategoryID]
           ,[SellerSubjectID])
     VALUES
           (@ConnectivityFiberRouterCategoryCode,
            @ConnectivityFiberRouterCategoryName,
            @ConnectivityFiberCategoryId,
            @CompanyId)

	set @ConnectivityFiberRouterCategoryId = SCOPE_IDENTITY()
end

--Fiber activation category
select @ConnectivityFiberActivationCategoryId = ProductCategoryId from COMM_ProductCategories where ProductCategoryCode = @ConnectivityFiberActivationCategoryCode
if @ConnectivityFiberActivationCategoryId is null
begin
	
	INSERT INTO [dbo].[COMM_ProductCategories]
           ([ProductCategoryCode]
           ,[Name]
           ,[ParentCategoryID]
           ,[SellerSubjectID])
     VALUES
           (@ConnectivityFiberActivationCategoryCode,
            @ConnectivityFiberActivationCategoryName,
            @ConnectivityFiberCategoryId,
            @CompanyId)

	set @ConnectivityFiberActivationCategoryId = SCOPE_IDENTITY()
end

--Fiber extra costs category
select @ConnectivityFiberExtraCostsCategoryId = ProductCategoryId from COMM_ProductCategories where ProductCategoryCode = @ConnectivityFiberExtraCostsCategoryCode
if @ConnectivityFiberExtraCostsCategoryId is null
begin
	
	INSERT INTO [dbo].[COMM_ProductCategories]
           ([ProductCategoryCode]
           ,[Name]
           ,[ParentCategoryID]
           ,[SellerSubjectID])
     VALUES
           (@ConnectivityFiberExtraCostsCategoryCode,
            @ConnectivityFiberExtraCostsCategoryName,
            @ConnectivityFiberCategoryId,
            @CompanyId)

	set @ConnectivityFiberExtraCostsCategoryId = SCOPE_IDENTITY()
end


--Update ProductCode
update COMM_Products 
   set ProductCode = @ConnectivityFiberSuperProductCode
 where ProductCode = 'FIBER_PRO'

--Rename Products Fiber
update COMM_Products 
   set [Name] = @ConnectivityFiberBaseProductName,
       DisplayName = @ConnectivityFiberBaseProductDisplayName
 where ProductCode = @ConnectivityFiberBaseProductCode

update COMM_Products 
   set [Name] = @ConnectivityFiberSuperProductName,
       DisplayName = @ConnectivityFiberSuperProductDisplayName
 where ProductCode = @ConnectivityFiberSuperProductCode


 -- Take Product Ids
 select @ConnectivityFiberBaseProductId = ProductId from COMM_Products where ProductCode = @ConnectivityFiberBaseProductCode
 select @ConnectivityFiberSuperProductId = ProductId from COMM_Products where ProductCode = @ConnectivityFiberSuperProductCode

 -- Create new products
 -- Support Base
select @ConnectivityFiberSupportBaseProductId = ProductId from COMM_Products where ProductCode = @ConnectivityFiberSupportBaseProductCode
if @ConnectivityFiberSupportBaseProductId is null
begin	

	INSERT INTO [dbo].[COMM_Products]
           ([ProductCode]
           ,[Name]
           ,[VatRateID]
           ,[SellerSubjectID]
           ,[ProductCategoryID]
           ,[DisplayName])
     VALUES
           (@ConnectivityFiberSupportBaseProductCode,
            @ConnectivityFiberSupportBaseProductName,
            @VatRateId,
            @CompanyId,
            @ConnectivityFiberSupportCategoryId,
            @ConnectivityFiberSupportBaseProductDisplayName)

	set @ConnectivityFiberSupportBaseProductId = SCOPE_IDENTITY()
end 
else
begin

      UPDATE [dbo].[COMM_Products]
      SET [Name] = @ConnectivityFiberSupportBaseProductName,
          [DisplayName] = @ConnectivityFiberSupportBaseProductDisplayName
      WHERE [ProductId] = @ConnectivityFiberSupportBaseProductId

end

-- Support Plus
select @ConnectivityFiberSupportPlusProductId = ProductId from COMM_Products where ProductCode = @ConnectivityFiberSupportPlusProductCode
if @ConnectivityFiberSupportPlusProductId is null
begin	

	INSERT INTO [dbo].[COMM_Products]
           ([ProductCode]
           ,[Name]
           ,[VatRateID]
           ,[SellerSubjectID]
           ,[ProductCategoryID]
           ,[DisplayName])
     VALUES
           (@ConnectivityFiberSupportPlusProductCode,
            @ConnectivityFiberSupportPlusProductName,
            @VatRateId,
            @CompanyId,
            @ConnectivityFiberSupportCategoryId,
            @ConnectivityFiberSupportPlusProductDisplayName)

	set @ConnectivityFiberSupportPlusProductId = SCOPE_IDENTITY()
end 
else
begin

      UPDATE [dbo].[COMM_Products]
      SET [Name] = @ConnectivityFiberSupportPlusProductName,
          [DisplayName] = @ConnectivityFiberSupportPlusProductDisplayName
      WHERE [ProductId] = @ConnectivityFiberSupportPlusProductId

end

-- Router
select @ConnectivityFiberRouterProductId = ProductId from COMM_Products where ProductCode = @ConnectivityFiberRouterProductCode
if @ConnectivityFiberRouterProductId is null
begin	

	INSERT INTO [dbo].[COMM_Products]
           ([ProductCode]
           ,[Name]
           ,[VatRateID]
           ,[SellerSubjectID]
           ,[ProductCategoryID]
           ,[DisplayName])
     VALUES
           (@ConnectivityFiberRouterProductCode,
            @ConnectivityFiberRouterProductName,
            @VatRateId,
            @CompanyId,
            @ConnectivityFiberRouterCategoryId,
            @ConnectivityFiberRouterProductDisplayName)

	set @ConnectivityFiberRouterProductId = SCOPE_IDENTITY()
end 
else
begin

      UPDATE [dbo].[COMM_Products]
      SET [Name] = @ConnectivityFiberRouterProductName,
          [DisplayName] = @ConnectivityFiberRouterProductDisplayName
      WHERE [ProductId] = @ConnectivityFiberRouterProductId

end

-- Activation AB
select @ConnectivityFiberActivationABProductId = ProductId from COMM_Products where ProductCode = @ConnectivityFiberActivationABProductCode
if @ConnectivityFiberActivationABProductId is null
begin	

	INSERT INTO [dbo].[COMM_Products]
           ([ProductCode]
           ,[Name]
           ,[VatRateID]
           ,[SellerSubjectID]
           ,[ProductCategoryID]
           ,[DisplayName])
     VALUES
           (@ConnectivityFiberActivationABProductCode,
            @ConnectivityFiberActivationABProductName,
            @VatRateId,
            @CompanyId,
            @ConnectivityFiberActivationCategoryId,
            @ConnectivityFiberActivationABProductDisplayName)

	set @ConnectivityFiberActivationABProductId = SCOPE_IDENTITY()
end 
else
begin

      UPDATE [dbo].[COMM_Products]
      SET [Name] = @ConnectivityFiberActivationABProductName,
          [DisplayName] = @ConnectivityFiberActivationABProductDisplayName
      WHERE [ProductId] = @ConnectivityFiberActivationABProductId

end

-- Activation CD
select @ConnectivityFiberActivationCDProductId = ProductId from COMM_Products where ProductCode = @ConnectivityFiberActivationCDProductCode
if @ConnectivityFiberActivationCDProductId is null
begin	

	INSERT INTO [dbo].[COMM_Products]
           ([ProductCode]
           ,[Name]
           ,[VatRateID]
           ,[SellerSubjectID]
           ,[ProductCategoryID]
           ,[DisplayName])
     VALUES
           (@ConnectivityFiberActivationCDProductCode,
            @ConnectivityFiberActivationCDProductName,
            @VatRateId,
            @CompanyId,
            @ConnectivityFiberActivationCategoryId,
            @ConnectivityFiberActivationCDProductDisplayName)

	set @ConnectivityFiberActivationCDProductId = SCOPE_IDENTITY()
end 
else
begin

      UPDATE [dbo].[COMM_Products]
      SET [Name] = @ConnectivityFiberActivationCDProductName,
          [DisplayName] = @ConnectivityFiberActivationCDProductDisplayName
      WHERE [ProductId] = @ConnectivityFiberActivationCDProductId

end

-- Custom installation
select @ConnectivityFiberCustomInstallationProductId = ProductId from COMM_Products where ProductCode = @ConnectivityFiberCustomInstallationProductCode
if @ConnectivityFiberCustomInstallationProductId is null
begin	

	INSERT INTO [dbo].[COMM_Products]
           ([ProductCode]
           ,[Name]
           ,[VatRateID]
           ,[SellerSubjectID]
           ,[ProductCategoryID]
           ,[DisplayName])
     VALUES
           (@ConnectivityFiberCustomInstallationProductCode,
            @ConnectivityFiberCustomInstallationProductName,
            @VatRateId,
            @CompanyId,
            @ConnectivityFiberExtraCostsCategoryId,
            @ConnectivityFiberCustomInstallationProductDisplayName)

	set @ConnectivityFiberCustomInstallationProductId = SCOPE_IDENTITY()
end 
else
begin

      UPDATE [dbo].[COMM_Products]
      SET [Name] = @ConnectivityFiberCustomInstallationProductName,
          [DisplayName] = @ConnectivityFiberCustomInstallationProductDisplayName
      WHERE [ProductId] = @ConnectivityFiberCustomInstallationProductId

end


--PriceList
select @ConnectivityPriceListId = PriceListID from COMM_PriceLists where PriceListCode = @ConnectivityPriceListCode
if @ConnectivityPriceListId is null
begin	

	INSERT INTO [dbo].[COMM_PriceLists]
           ([PriceListCode]
           ,[Name]
           ,[CurrencyID]
           ,[BrandID]
           ,[CompanyID]
           ,[CreatedOnUtc]
           ,[CreatedBy]
           ,[ModifyOnUtc]
           ,[ModifiedBy]
           ,[ValidityBeginUtc]
           ,[ProductCategoryID])
     VALUES
           (@ConnectivityPriceListCode,
            @ConnectivityPriceListName,
            @CurrencyId,
            @BrandId,
            @CompanyId,
            GETUTCDATE(),
            'system',
            null,
            null,
            GETUTCDATE(),
            @ConnectivityMasterCategoryId)

	set @ConnectivityPriceListId = SCOPE_IDENTITY()
end 



--PriceListElements

--FIBER BASE

--Fiber Base pricingType 2
declare @ConnectivityFiberBasePriceListElementId int = null
select @ConnectivityFiberBasePriceListElementId = PriceListElementID from COMM_PriceListElements where PriceListId = @ConnectivityPriceListId and ProductID = @ConnectivityFiberBaseProductId and PricingTypeID = 2
if @ConnectivityFiberBasePriceListElementId is null
begin	

	INSERT INTO [dbo].[COMM_PriceListElements]
           ([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID]
           ,[CreatedOnUtc],[CreatedBy],[ModifyOnUtc],[ModifiedBy],[ModifierCallback],[ValidityBeginUtc],[ValidityEndUtc])
     VALUES
           (@ConnectivityFiberBaseProductPrice,12,1,@PeriodTypeID,2,@ConnectivityFiberBaseProductId,1,@ConnectivityPriceListId,
            GETUTCDATE(),'system',null,null,null,null,null)	
end 
else
begin

	update [dbo].[COMM_PriceListElements]
	   set Price = @ConnectivityFiberBaseProductPrice
	 where PriceListElementID = @ConnectivityFiberBasePriceListElementId

end

--Fiber Base pricingType 3
declare @ConnectivityFiberBaseRenewPriceListElementId int = null
select @ConnectivityFiberBaseRenewPriceListElementId = PriceListElementID from COMM_PriceListElements where PriceListId = @ConnectivityPriceListId and ProductID = @ConnectivityFiberBaseProductId and PricingTypeID = 3
if @ConnectivityFiberBaseRenewPriceListElementId is null
begin	

	INSERT INTO [dbo].[COMM_PriceListElements]
           ([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID]
           ,[CreatedOnUtc],[CreatedBy],[ModifyOnUtc],[ModifiedBy],[ModifierCallback],[ValidityBeginUtc],[ValidityEndUtc])
     VALUES
           (@ConnectivityFiberBaseProductPrice,12,1,@PeriodTypeID,3,@ConnectivityFiberBaseProductId,1,@ConnectivityPriceListId,
            GETUTCDATE(),'system',null,null,null,null,null)	
end 
else
begin

	update [dbo].[COMM_PriceListElements]
	   set Price = @ConnectivityFiberBaseProductPrice
	 where PriceListElementID = @ConnectivityFiberBaseRenewPriceListElementId

end



--FIBER SUPER

--Fiber Super pricingType 2
declare @ConnectivityFiberSuperPriceListElementId int = null
select @ConnectivityFiberSuperPriceListElementId = PriceListElementID from COMM_PriceListElements where PriceListId = @ConnectivityPriceListId and ProductID = @ConnectivityFiberSuperProductId and PricingTypeID = 2
if @ConnectivityFiberSuperPriceListElementId is null
begin	

	INSERT INTO [dbo].[COMM_PriceListElements]
           ([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID]
           ,[CreatedOnUtc],[CreatedBy],[ModifyOnUtc],[ModifiedBy],[ModifierCallback],[ValidityBeginUtc],[ValidityEndUtc])
     VALUES
           (@ConnectivityFiberSuperProductPrice,12,1,@PeriodTypeID,2,@ConnectivityFiberSuperProductId,1,@ConnectivityPriceListId,
            GETUTCDATE(),'system',null,null,null,null,null)	
end 
else
begin

	update [dbo].[COMM_PriceListElements]
	   set Price = @ConnectivityFiberSuperProductPrice
	 where PriceListElementID = @ConnectivityFiberSuperPriceListElementId

end

--Fiber Super pricingType 3
declare @ConnectivityFiberSuperRenewPriceListElementId int = null
select @ConnectivityFiberSuperRenewPriceListElementId = PriceListElementID from COMM_PriceListElements where PriceListId = @ConnectivityPriceListId and ProductID = @ConnectivityFiberSuperProductId and PricingTypeID = 3
if @ConnectivityFiberSuperRenewPriceListElementId is null
begin	

	INSERT INTO [dbo].[COMM_PriceListElements]
           ([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID]
           ,[CreatedOnUtc],[CreatedBy],[ModifyOnUtc],[ModifiedBy],[ModifierCallback],[ValidityBeginUtc],[ValidityEndUtc])
     VALUES
           (@ConnectivityFiberSuperProductPrice,12,1,@PeriodTypeID,3,@ConnectivityFiberSuperProductId,1,@ConnectivityPriceListId,
            GETUTCDATE(),'system',null,null,null,null,null)	
end 
else
begin

	update [dbo].[COMM_PriceListElements]
	   set Price = @ConnectivityFiberSuperProductPrice
	 where PriceListElementID = @ConnectivityFiberSuperRenewPriceListElementId

end


--Support Base
--Fiber Support Base pricingType 1
declare @ConnectivityFiberSupportBasePriceListElementId int = null
select @ConnectivityFiberSupportBasePriceListElementId = PriceListElementID from COMM_PriceListElements where PriceListId = @ConnectivityPriceListId and ProductID = @ConnectivityFiberSupportBaseProductId and PricingTypeID = 1
if @ConnectivityFiberSupportBasePriceListElementId is null
begin	

	INSERT INTO [dbo].[COMM_PriceListElements]
           ([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID]
           ,[CreatedOnUtc],[CreatedBy],[ModifyOnUtc],[ModifiedBy],[ModifierCallback],[ValidityBeginUtc],[ValidityEndUtc])
     VALUES
           (@ConnectivityFiberSupportBaseProductPrice,12,1,@PeriodTypeID,1,@ConnectivityFiberSupportBaseProductId,1,@ConnectivityPriceListId,
            GETUTCDATE(),'system',null,null,null,null,null)	
end 
else
begin

	update [dbo].[COMM_PriceListElements]
	   set Price = @ConnectivityFiberSupportBaseProductPrice
	 where PriceListElementID = @ConnectivityFiberSupportBasePriceListElementId

end

--Fiber Support Base pricingType 2
DELETE FROM [dbo].[COMM_PriceListElements] WHERE PriceListId = @ConnectivityPriceListId AND ProductID = @ConnectivityFiberSupportBaseProductId AND PricingTypeID = 2

--Fiber Support Base pricingType 3
DELETE FROM [dbo].[COMM_PriceListElements] WHERE PriceListId = @ConnectivityPriceListId AND ProductID = @ConnectivityFiberSupportBaseProductId AND PricingTypeID = 3


--Support Plus
--Fiber Support Plus pricingType 1
declare @ConnectivityFiberSupportPlusPriceListElementId int = null
select @ConnectivityFiberSupportPlusPriceListElementId = PriceListElementID from COMM_PriceListElements where PriceListId = @ConnectivityPriceListId and ProductID = @ConnectivityFiberSupportPlusProductId and PricingTypeID = 1
if @ConnectivityFiberSupportPlusPriceListElementId is null
begin	

	INSERT INTO [dbo].[COMM_PriceListElements]
           ([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID]
           ,[CreatedOnUtc],[CreatedBy],[ModifyOnUtc],[ModifiedBy],[ModifierCallback],[ValidityBeginUtc],[ValidityEndUtc])
     VALUES
           (@ConnectivityFiberSupportPlusProductPrice,12,1,@PeriodTypeID,1,@ConnectivityFiberSupportPlusProductId,1,@ConnectivityPriceListId,
            GETUTCDATE(),'system',null,null,null,null,null)	
end 
else
begin

	update [dbo].[COMM_PriceListElements]
	   set Price = @ConnectivityFiberSupportPlusProductPrice
	 where PriceListElementID = @ConnectivityFiberSupportPlusPriceListElementId

end

--Fiber Support Plus pricingType 2
DELETE FROM [dbo].[COMM_PriceListElements] WHERE PriceListId = @ConnectivityPriceListId AND ProductID = @ConnectivityFiberSupportPlusProductId AND PricingTypeID = 2

--Fiber Support Plus pricingType 3
DELETE FROM [dbo].[COMM_PriceListElements] WHERE PriceListId = @ConnectivityPriceListId AND ProductID = @ConnectivityFiberSupportPlusProductId AND PricingTypeID = 3


--Router
--Fiber Router pricingType 1
declare @ConnectivityFiberRouterPriceListElementId int = null
select @ConnectivityFiberRouterPriceListElementId = PriceListElementID from COMM_PriceListElements where PriceListId = @ConnectivityPriceListId and ProductID = @ConnectivityFiberRouterProductId and PricingTypeID = 1
if @ConnectivityFiberRouterPriceListElementId is null
begin	

	INSERT INTO [dbo].[COMM_PriceListElements]
           ([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID]
           ,[CreatedOnUtc],[CreatedBy],[ModifyOnUtc],[ModifiedBy],[ModifierCallback],[ValidityBeginUtc],[ValidityEndUtc])
     VALUES
           (@ConnectivityFiberRouterProductPrice,12,1,@PeriodTypeID,1,@ConnectivityFiberRouterProductId,1,@ConnectivityPriceListId,
            GETUTCDATE(),'system',null,null,null,null,null)	
end 
else
begin

	update [dbo].[COMM_PriceListElements]
	   set Price = @ConnectivityFiberRouterProductPrice
	 where PriceListElementID = @ConnectivityFiberRouterPriceListElementId

end

--Fiber Router pricingType 2
DELETE FROM [dbo].[COMM_PriceListElements] WHERE PriceListId = @ConnectivityPriceListId AND ProductID = @ConnectivityFiberRouterProductId AND PricingTypeID = 2

--Fiber Router pricingType 3
DELETE FROM [dbo].[COMM_PriceListElements] WHERE PriceListId = @ConnectivityPriceListId AND ProductID = @ConnectivityFiberRouterProductId AND PricingTypeID = 3



--Activation
--Fiber Activation AB pricingType 1
declare @ConnectivityFiberActivationABPriceListElementId int = null
select @ConnectivityFiberActivationABPriceListElementId = PriceListElementID from COMM_PriceListElements where PriceListId = @ConnectivityPriceListId and ProductID = @ConnectivityFiberActivationABProductId and PricingTypeID = 1
if @ConnectivityFiberActivationABPriceListElementId is null
begin	

	INSERT INTO [dbo].[COMM_PriceListElements]
           ([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID]
           ,[CreatedOnUtc],[CreatedBy],[ModifyOnUtc],[ModifiedBy],[ModifierCallback],[ValidityBeginUtc],[ValidityEndUtc])
     VALUES
           (@ConnectivityFiberActivationABProductPrice,12,1,@PeriodTypeID,1,@ConnectivityFiberActivationABProductId,1,@ConnectivityPriceListId,
            GETUTCDATE(),'system',null,null,null,null,null)	
end 
else
begin

	update [dbo].[COMM_PriceListElements]
	   set Price = @ConnectivityFiberActivationABProductPrice
	 where PriceListElementID = @ConnectivityFiberActivationABPriceListElementId

end

--Fiber Activation CD pricingType 1
declare @ConnectivityFiberActivationCDPriceListElementId int = null
select @ConnectivityFiberActivationCDPriceListElementId = PriceListElementID from COMM_PriceListElements where PriceListId = @ConnectivityPriceListId and ProductID = @ConnectivityFiberActivationCDProductId and PricingTypeID = 1
if @ConnectivityFiberActivationCDPriceListElementId is null
begin	

	INSERT INTO [dbo].[COMM_PriceListElements]
           ([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID]
           ,[CreatedOnUtc],[CreatedBy],[ModifyOnUtc],[ModifiedBy],[ModifierCallback],[ValidityBeginUtc],[ValidityEndUtc])
     VALUES
           (@ConnectivityFiberActivationCDProductPrice,12,1,@PeriodTypeID,1,@ConnectivityFiberActivationCDProductId,1,@ConnectivityPriceListId,
            GETUTCDATE(),'system',null,null,null,null,null)	
end 
else
begin

	update [dbo].[COMM_PriceListElements]
	   set Price = @ConnectivityFiberActivationCDProductPrice
	 where PriceListElementID = @ConnectivityFiberActivationCDPriceListElementId

end


--Extra costs
--Fiber Custom Installation pricingType 1
declare @ConnectivityFiberCustomInstallationPriceListElementId int = null
select @ConnectivityFiberCustomInstallationPriceListElementId = PriceListElementID from COMM_PriceListElements where PriceListId = @ConnectivityPriceListId and ProductID = @ConnectivityFiberCustomInstallationProductId and PricingTypeID = 1
if @ConnectivityFiberCustomInstallationPriceListElementId is null
begin	

	INSERT INTO [dbo].[COMM_PriceListElements]
           ([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID]
           ,[CreatedOnUtc],[CreatedBy],[ModifyOnUtc],[ModifiedBy],[ModifierCallback],[ValidityBeginUtc],[ValidityEndUtc])
     VALUES
           (@ConnectivityFiberCustomInstallationProductPrice,12,1,@PeriodTypeID,1,@ConnectivityFiberCustomInstallationProductId,1,@ConnectivityPriceListId,
            GETUTCDATE(),'system',null,null,null,null,null)	
end 
else
begin

	update [dbo].[COMM_PriceListElements]
	   set Price = @ConnectivityFiberCustomInstallationProductPrice
	 where PriceListElementID = @ConnectivityFiberCustomInstallationPriceListElementId

end



if @ConnectivityFiberSupportBaseProductTechnorailId > 0
begin

	if not exists (SELECT 1 FROM COMM_ProductTechnorailSingleMappings where ProductID = @ConnectivityFiberSupportBaseProductId)
	begin

		INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings]
			   ([MappingTypeID]
			   ,[ProductID]
			   ,[TechnorailID]
			   ,[IDVarianteArticolo_Technorail])
		 VALUES
			   (1,
				@ConnectivityFiberSupportBaseProductId,
				@ConnectivityFiberSupportBaseProductTechnorailId,
				null)
	end
	else
	begin
	
		update COMM_ProductTechnorailSingleMappings
		   set TechnorailID = @ConnectivityFiberSupportBaseProductTechnorailId
		 where ProductID = @ConnectivityFiberSupportBaseProductId
		   and MappingTypeID = 1
	end

end

if @ConnectivityFiberSupportPlusProductTechnorailId > 0
begin

	if not exists (SELECT 1 FROM COMM_ProductTechnorailSingleMappings where ProductID = @ConnectivityFiberSupportPlusProductId)
	begin

		INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings]
			   ([MappingTypeID]
			   ,[ProductID]
			   ,[TechnorailID]
			   ,[IDVarianteArticolo_Technorail])
		 VALUES
			   (1,
				@ConnectivityFiberSupportPlusProductId,
				@ConnectivityFiberSupportPlusProductTechnorailId,
				null)
	end
	else
	begin
	
		update COMM_ProductTechnorailSingleMappings
		   set TechnorailID = @ConnectivityFiberSupportPlusProductTechnorailId
		 where ProductID = @ConnectivityFiberSupportPlusProductId
		   and MappingTypeID = 1
	end

end


if @ConnectivityFiberRouterProductTechnorailId > 0
begin

	if not exists (SELECT 1 FROM COMM_ProductTechnorailSingleMappings where ProductID = @ConnectivityFiberRouterProductId)
	begin

		INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings]
			   ([MappingTypeID]
			   ,[ProductID]
			   ,[TechnorailID]
			   ,[IDVarianteArticolo_Technorail])
		 VALUES
			   (1,
				@ConnectivityFiberRouterProductId,
				@ConnectivityFiberRouterProductTechnorailId,
				null)
	end
	else
	begin
	
		update COMM_ProductTechnorailSingleMappings
		   set TechnorailID = @ConnectivityFiberRouterProductTechnorailId
		 where ProductID = @ConnectivityFiberRouterProductId
		   and MappingTypeID = 1
	end

end


if @ConnectivityFiberActivationABProductTechnorailId > 0
begin

	if not exists (SELECT 1 FROM COMM_ProductTechnorailSingleMappings where ProductID = @ConnectivityFiberActivationABProductId)
	begin

		INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings]
			   ([MappingTypeID]
			   ,[ProductID]
			   ,[TechnorailID]
			   ,[IDVarianteArticolo_Technorail])
		 VALUES
			   (1,
				@ConnectivityFiberActivationABProductId,
				@ConnectivityFiberActivationABProductTechnorailId,
				null)
	end
	else
	begin
	
		update COMM_ProductTechnorailSingleMappings
		   set TechnorailID = @ConnectivityFiberActivationABProductTechnorailId
		 where ProductID = @ConnectivityFiberActivationABProductId
		   and MappingTypeID = 1
	end

end

if @ConnectivityFiberActivationCDProductTechnorailId > 0
begin

	if not exists (SELECT 1 FROM COMM_ProductTechnorailSingleMappings where ProductID = @ConnectivityFiberActivationCDProductId)
	begin

		INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings]
			   ([MappingTypeID]
			   ,[ProductID]
			   ,[TechnorailID]
			   ,[IDVarianteArticolo_Technorail])
		 VALUES
			   (1,
				@ConnectivityFiberActivationCDProductId,
				@ConnectivityFiberActivationCDProductTechnorailId,
				null)
	end
	else
	begin
	
		update COMM_ProductTechnorailSingleMappings
		   set TechnorailID = @ConnectivityFiberActivationCDProductTechnorailId
		 where ProductID = @ConnectivityFiberActivationCDProductId
		   and MappingTypeID = 1
	end

end

if @ConnectivityFiberCustomInstallationProductTechnorailId > 0
begin

	if not exists (SELECT 1 FROM COMM_ProductTechnorailSingleMappings where ProductID = @ConnectivityFiberCustomInstallationProductId)
	begin

		INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings]
			   ([MappingTypeID]
			   ,[ProductID]
			   ,[TechnorailID]
			   ,[IDVarianteArticolo_Technorail])
		 VALUES
			   (1,
				@ConnectivityFiberCustomInstallationProductId,
				@ConnectivityFiberCustomInstallationProductTechnorailId,
				null)
	end
	else
	begin
	
		update COMM_ProductTechnorailSingleMappings
		   set TechnorailID = @ConnectivityFiberCustomInstallationProductTechnorailId
		 where ProductID = @ConnectivityFiberCustomInstallationProductId
		   and MappingTypeID = 1
	end

end


--PriceModifiers
DELETE FROM [dbo].[COMM_PriceModifierRules] WHERE BrandID = @BrandId AND PriceListID = @ConnectivityPriceListId AND ProductID = @ConnectivityFiberSupportPlusProductId AND ParentProductId = @ConnectivityFiberSuperProductId AND PricingTypeID = 2
DELETE FROM [dbo].[COMM_PriceModifierRules] WHERE BrandID = @BrandId AND PriceListID = @ConnectivityPriceListId AND ProductID = @ConnectivityFiberSupportPlusProductId AND ParentProductId = @ConnectivityFiberSuperProductId AND PricingTypeID = 3



--Base configurations Fiber Base
declare @BaseConfigurationFiberBaseId int 
select @BaseConfigurationFiberBaseId = BaseConfigurationId from COMM_BaseConfigurations where BrandID = @BrandId and CategoryID = @ConnectivityFiberCategoryId and MainProductCode = @ConnectivityFiberBaseProductCode
if @BaseConfigurationFiberBaseId is null
begin
	
	INSERT INTO [dbo].[COMM_BaseConfigurations]
           ([BrandID]
           ,[CategoryID]
           ,[Name]
           ,[DisplayName]
           ,[MainProductCode])
     VALUES
           (@BrandId
           ,@ConnectivityFiberCategoryId
           ,'Fibra Aruba'
           ,'Fibra Aruba'
           ,@ConnectivityFiberBaseProductCode)

	set @BaseConfigurationFiberBaseId = SCOPE_IDENTITY()

	INSERT INTO [dbo].[COMM_BaseConfigurationsProducts]
           ([BaseConfigurationID]
           ,[ProductID]
           ,[Quantity])
     VALUES
           (@BaseConfigurationFiberBaseId
           ,@ConnectivityFiberBaseProductId
           ,1)

	INSERT INTO [dbo].[COMM_BaseConfigurationsProducts]
           ([BaseConfigurationID]
           ,[ProductID]
           ,[Quantity])
     VALUES
           (@BaseConfigurationFiberBaseId
           ,@ConnectivityFiberSupportBaseProductId
           ,1)

	INSERT INTO [dbo].[COMM_BaseConfigurationsProducts]
           ([BaseConfigurationID]
           ,[ProductID]
           ,[Quantity])
     VALUES
           (@BaseConfigurationFiberBaseId
           ,@ConnectivityFiberRouterProductId
           ,1)

end

--Base configurations Fiber Super
declare @BaseConfigurationFiberSuperId int 
select @BaseConfigurationFiberSuperId = BaseConfigurationId from COMM_BaseConfigurations where BrandID = @BrandId and CategoryID = @ConnectivityFiberCategoryId and MainProductCode = @ConnectivityFiberSuperProductCode
if @BaseConfigurationFiberSuperId is null
begin
	
	INSERT INTO [dbo].[COMM_BaseConfigurations]
           ([BrandID]
           ,[CategoryID]
           ,[Name]
           ,[DisplayName]
           ,[MainProductCode])
     VALUES
           (@BrandId
           ,@ConnectivityFiberCategoryId
           ,'Super Fibra Aruba'
           ,'Super Fibra Aruba'
           ,@ConnectivityFiberSuperProductCode)

	set @BaseConfigurationFiberSuperId = SCOPE_IDENTITY()

	INSERT INTO [dbo].[COMM_BaseConfigurationsProducts]
           ([BaseConfigurationID]
           ,[ProductID]
           ,[Quantity])
     VALUES
           (@BaseConfigurationFiberSuperId
           ,@ConnectivityFiberSuperProductId
           ,1)

	INSERT INTO [dbo].[COMM_BaseConfigurationsProducts]
           ([BaseConfigurationID]
           ,[ProductID]
           ,[Quantity])
     VALUES
           (@BaseConfigurationFiberSuperId
           ,@ConnectivityFiberSupportPlusProductId
           ,1)

	INSERT INTO [dbo].[COMM_BaseConfigurationsProducts]
           ([BaseConfigurationID]
           ,[ProductID]
           ,[Quantity])
     VALUES
           (@BaseConfigurationFiberSuperId
           ,@ConnectivityFiberRouterProductId
           ,1)

end


-- Availability areas
DECLARE @AvailabilityAreaProductFeatureCode VARCHAR(50) = 'AVAILABILITY_AREA'
DECLARE @AvailabilityAreaProductFeatureName NVARCHAR(128) = 'Area where service is available'

-- Fiber Base availability
DECLARE @AvailabilityAreaProductFeatureFiberBaseId INT 
SELECT @AvailabilityAreaProductFeatureFiberBaseId = ProductFeatureID FROM COMM_ProductFeatures WHERE ProductID = @ConnectivityFiberBaseProductId AND ProductFeatureCode = @AvailabilityAreaProductFeatureCode
IF @AvailabilityAreaProductFeatureFiberBaseId IS NULL
BEGIN
      INSERT INTO COMM_ProductFeatures(ProductID, ProductFeatureCode, [Name], [Value], UnitOfMeasurementID)
      VALUES (@ConnectivityFiberBaseProductId, @AvailabilityAreaProductFeatureCode, @AvailabilityAreaProductFeatureName, @ConnectivityFiberBaseProductAvailabilityArea, 10)
END
ELSE
BEGIN
      UPDATE COMM_ProductFeatures
      SET [Value] = @ConnectivityFiberBaseProductAvailabilityArea
      WHERE ProductFeatureID = @AvailabilityAreaProductFeatureFiberBaseId
END

-- Fiber Super availability
DECLARE @AvailabilityAreaProductFeatureFiberSuperId INT 
SELECT @AvailabilityAreaProductFeatureFiberSuperId = ProductFeatureID FROM COMM_ProductFeatures WHERE ProductID = @ConnectivityFiberSuperProductId AND ProductFeatureCode = @AvailabilityAreaProductFeatureCode
IF @AvailabilityAreaProductFeatureFiberSuperId IS NULL
BEGIN
      INSERT INTO COMM_ProductFeatures(ProductID, ProductFeatureCode, [Name], [Value], UnitOfMeasurementID)
      VALUES (@ConnectivityFiberSuperProductId, @AvailabilityAreaProductFeatureCode, @AvailabilityAreaProductFeatureName, @ConnectivityFiberSuperProductAvailabilityArea, 10)
END
ELSE
BEGIN
      UPDATE COMM_ProductFeatures
      SET [Value] = @ConnectivityFiberSuperProductAvailabilityArea
      WHERE ProductFeatureID = @AvailabilityAreaProductFeatureFiberSuperId
END

-- Activation AB availability
DECLARE @AvailabilityAreaProductFeatureActivationABId INT 
SELECT @AvailabilityAreaProductFeatureActivationABId = ProductFeatureID FROM COMM_ProductFeatures WHERE ProductID = @ConnectivityFiberActivationABProductId AND ProductFeatureCode = @AvailabilityAreaProductFeatureCode
IF @AvailabilityAreaProductFeatureActivationABId IS NULL
BEGIN
      INSERT INTO COMM_ProductFeatures(ProductID, ProductFeatureCode, [Name], [Value], UnitOfMeasurementID)
      VALUES (@ConnectivityFiberActivationABProductId, @AvailabilityAreaProductFeatureCode, @AvailabilityAreaProductFeatureName, 'AB', 10)
END

-- Activation CD availability
DECLARE @AvailabilityAreaProductFeatureActivationCDId INT 
SELECT @AvailabilityAreaProductFeatureActivationCDId = ProductFeatureID FROM COMM_ProductFeatures WHERE ProductID = @ConnectivityFiberActivationCDProductId AND ProductFeatureCode = @AvailabilityAreaProductFeatureCode
IF @AvailabilityAreaProductFeatureActivationCDId IS NULL
BEGIN
      INSERT INTO COMM_ProductFeatures(ProductID, ProductFeatureCode, [Name], [Value], UnitOfMeasurementID)
      VALUES (@ConnectivityFiberActivationCDProductId, @AvailabilityAreaProductFeatureCode, @AvailabilityAreaProductFeatureName, 'CD', 10)
END



-- Catalog rules

-- set Fiber Base as root product
IF NOT EXISTS(SELECT 1 FROM COMM_CatalogRules WHERE ProductAID = @ConnectivityFiberBaseProductId AND CatalogRuleTypeID = 1)
BEGIN
	INSERT INTO COMM_CatalogRules(ProductAID, CatalogRuleTypeID, BrandID)
	VALUES (@ConnectivityFiberBaseProductId, 1, 2)
END

-- set Fiber Super as root product
IF NOT EXISTS(SELECT 1 FROM COMM_CatalogRules WHERE ProductAID = @ConnectivityFiberSuperProductId AND CatalogRuleTypeID = 1)
BEGIN
	INSERT INTO COMM_CatalogRules(ProductAID, CatalogRuleTypeID, BrandID)
	VALUES (@ConnectivityFiberSuperProductId, 1, 2)
END

-- set Fiber Activation category as an addon for Fiber
IF NOT EXISTS(SELECT 1 FROM COMM_CatalogRules WHERE ProductCategoryAID = @ConnectivityFiberActivationCategoryId AND ProductCategoryBID = @ConnectivityFiberCategoryId AND CatalogRuleTypeID = 2)
BEGIN
	INSERT INTO COMM_CatalogRules(ProductCategoryAID, ProductCategoryBID, CatalogRuleTypeID, BrandID, MinQuantity, MaxQuantity)
	VALUES (@ConnectivityFiberActivationCategoryId, @ConnectivityFiberCategoryId, 2, 2, 1, 1)
END

-- set Fiber Support category as an addon for Fiber
IF NOT EXISTS(SELECT 1 FROM COMM_CatalogRules WHERE ProductCategoryAID = @ConnectivityFiberSupportCategoryId AND ProductCategoryBID = @ConnectivityFiberCategoryId AND CatalogRuleTypeID = 2)
BEGIN
	INSERT INTO COMM_CatalogRules(ProductCategoryAID, ProductCategoryBID, CatalogRuleTypeID, BrandID, MinQuantity, MaxQuantity)
	VALUES (@ConnectivityFiberSupportCategoryId, @ConnectivityFiberCategoryId, 2, 2, 1, 1)
END

-- set Fiber Router category as an addon for Fiber
IF NOT EXISTS(SELECT 1 FROM COMM_CatalogRules WHERE ProductCategoryAID = @ConnectivityFiberRouterCategoryId AND ProductCategoryBID = @ConnectivityFiberCategoryId AND CatalogRuleTypeID = 2)
BEGIN
	INSERT INTO COMM_CatalogRules(ProductCategoryAID, ProductCategoryBID, CatalogRuleTypeID, BrandID, MinQuantity, MaxQuantity)
	VALUES (@ConnectivityFiberRouterCategoryId, @ConnectivityFiberCategoryId, 2, 2, 0, 1)
END

-- set Activation CD as incompatible with Fiber Super
IF NOT EXISTS(SELECT 1 FROM COMM_CatalogRules WHERE ProductAID = @ConnectivityFiberActivationCDProductId AND ProductBID = @ConnectivityFiberSuperProductId AND CatalogRuleTypeID = 3)
BEGIN
	INSERT INTO COMM_CatalogRules(ProductAID, ProductBID, CatalogRuleTypeID, BrandID)
	VALUES (@ConnectivityFiberActivationCDProductId, @ConnectivityFiberSuperProductId, 3, 2)
END

-- set Support Base as incompatible with Fiber Super
IF NOT EXISTS(SELECT 1 FROM COMM_CatalogRules WHERE ProductAID = @ConnectivityFiberSupportBaseProductId AND ProductBID = @ConnectivityFiberSuperProductId AND CatalogRuleTypeID = 3)
BEGIN
	INSERT INTO COMM_CatalogRules(ProductAID, ProductBID, CatalogRuleTypeID, BrandID)
	VALUES (@ConnectivityFiberSupportBaseProductId, @ConnectivityFiberSuperProductId, 3, 2)
END

-- set Support Plus as incompatible with Fiber Base
IF NOT EXISTS(SELECT 1 FROM COMM_CatalogRules WHERE ProductAID = @ConnectivityFiberSupportPlusProductId AND ProductBID = @ConnectivityFiberBaseProductId AND CatalogRuleTypeID = 3)
BEGIN
	INSERT INTO COMM_CatalogRules(ProductAID, ProductBID, CatalogRuleTypeID, BrandID)
	VALUES (@ConnectivityFiberSupportPlusProductId, @ConnectivityFiberBaseProductId, 3, 2)
END

-- Extra DAC change
select @ConnectivityFiberExtraDacChangeProductId = ProductId from COMM_Products where ProductCode = @ConnectivityFiberExtraDacChangeProductCode
if @ConnectivityFiberExtraDacChangeProductId is NOT null
begin	

      DELETE FROM [dbo].[COMM_PriceListElements] WHERE ProductId = @ConnectivityFiberExtraDacChangeProductId

      DELETE FROM [dbo].[COMM_Products] WHERE ProductId = @ConnectivityFiberExtraDacChangeProductId

end 

commit
