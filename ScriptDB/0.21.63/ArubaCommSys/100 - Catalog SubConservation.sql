use ArubaCommSys

------------------------- Configurations --------------------------------
declare @BrandCode varchar(50) = 'Aruba'
declare @CompanyCode varchar(50) = 'ARUBA'
declare @VatRateId int = 1
declare @CurrencyCode varchar(50) = 'EUR'
declare @PeriodTypeCode varchar(50) = 'anno/i'
declare @PriceListCode varchar(50) = 'SUB-CONSERVATION-2016'

declare @Root_ProductCategoryCode varchar(50) = 'E-SECURITY'
declare @Root_ProductCategoryDes varchar(50) = 'E-Security'

declare @ProductCategoryCode varchar(50) = 'SUB-CONSERVATION'
declare @ProductCategoryDes varchar(50) = 'Conservazione Sostitutiva'

declare @Root_ProductCode varchar(50) = 'SUB-CONSERVATION'
declare @Root_ProductDes varchar(50) = 'Conservazione Sostitutiva'
declare @Root_ProductPrice decimal(18,2) = 0 --first purchase
declare @Root_ProductTechnorailID int = 3865 --(bundle article)  

declare @ProductDocClassCodeNV varchar(50) = 'DOC-CLASS-NV'
declare @ProductDocClassDesNV varchar(50) = 'Classe Documentale Configurazione Base'
declare @ProductDocClassPriceNV decimal(18,2) = 0  --activation
declare @ProductDocClassNVTechnorailID int = 3864  

declare @ProductStorageGBCodeNV varchar(50) = 'STORAGE-GB-NV'
declare @ProductStorageGBDesNV varchar(50) = 'GB di archiviazione Configurazione Base'
declare @ProductStorageGBPriceNV decimal(18,2) = 25 --first purchase
declare @ProductStorageGBNVTechnorailID int = 3863  

declare @ProductNUserCodeNV varchar(50) = 'SUB-CONSERVATION_N_USER-NV'
declare @ProductNUserDesNV varchar(50) = 'Numeri utenti Conservazione Sostitutiva Configurazione Base'
declare @ProductNUserPriceNV decimal(18,2) = 0  --activation
--declare @ProductNUserNVTechnorailID int = 3864  

declare @ProductNArchiveCodeNV varchar(50) = 'SUB-CONSERVATION_N_ARCHIVE-NV'
declare @ProductNArchiveDesNV varchar(50) = 'N archivi Conservazione Sostitutiva Configurazione Base'
declare @ProductNArchivePriceNV decimal(18,2) = 0 --first purchase
--declare @ProductNArchiveNVTechnorailID int = 3863  

declare @ProductDocClassCode varchar(50) = 'DOC-CLASS'
declare @ProductDocClassDes varchar(50) = 'Classe Documentale Aggiuntiva'
declare @ProductDocClassPrice decimal(18,2) = 5  --activation
declare @ProductDocClassTechnorailID int = 3864 

declare @ProductStorageGBCode varchar(50) = 'STORAGE-GB'
declare @ProductStorageGBDes varchar(50) = 'GB di archiviazione Aggiuntiva'
declare @ProductStorageGBPrice decimal(18,2) = 25 --first purchase
declare @ProductStorageGBTechnorailID int = 3863 

declare @ProductRootTechnorailID int = 3862 


------------------------- Configurations --------------------------------


---------------------------- Company ------------------------------------
DECLARE @CompanyID INT;
SELECT @CompanyID = [SubjectId] FROM [ArubaCommSys].[dbo].[CUST_Subjects] where SubjectCode = @CompanyCode

----------------------------- Brand -------------------------------------
DECLARE @BrandID INT;
SELECT @BrandID = BrandId FROM [dbo].[COMM_Brands] WHERE Name = @BrandCode AND OwnerSubjectID = @CompanyID

---------------------------- Currency -----------------------------------
DECLARE @CurrencyID INT;
SELECT @CurrencyID = CurrencyID FROM [dbo].[COMM_Currencies] WHERE CurrencyCode = @CurrencyCode

---------------------------- PeriodType -----------------------------------
DECLARE @PeriodTypeId INT;
SELECT @PeriodTypeId = PeriodtypeId FROM [dbo].COMM_PeriodTypes WHERE Description = @PeriodTypeCode

--------------------------- Categories ----------------------------------
DECLARE @Root_ProductCategoryId INT;
select @Root_ProductCategoryId = ProductCategoryId from COMM_ProductCategories where ProductCategoryCode = @Root_ProductCategoryCode

-- Root Category
if @Root_ProductCategoryId is null
begin
	
	INSERT INTO [dbo].[COMM_ProductCategories] 
		([ProductCategoryCode], [Name], [ParentCategoryID], [SellerSubjectID]) 
	VALUES
		(@Root_ProductCategoryCode, @Root_ProductCategoryDes, NULL, @CompanyID)

	SET @Root_ProductCategoryId = SCOPE_IDENTITY()

end

--Product CategoryCode
DECLARE @ProductCategoryId INT;
select @ProductCategoryId = ProductCategoryId from COMM_ProductCategories where ProductCategoryCode = @ProductCategoryCode

if @ProductCategoryId is null
begin
	
	INSERT INTO [dbo].[COMM_ProductCategories] 
		([ProductCategoryCode], [Name], [ParentCategoryID], [SellerSubjectID]) 
	VALUES
		(@ProductCategoryCode, @ProductCategoryDes, @Root_ProductCategoryId, @CompanyID)

	SET @ProductCategoryId = SCOPE_IDENTITY()

end


--------------------------- Products ----------------------------------
--Root product
declare @Root_ProductId int
select @Root_ProductId = ProductId from COMM_Products where ProductCode = @Root_ProductCode

if @Root_ProductId is null 
begin

	INSERT INTO [dbo].[COMM_Products] 
		([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES 
		(@Root_ProductCode, @Root_ProductDes, @VatRateId, @CompanyID, @ProductCategoryId, @Root_ProductDes)
	
	SET @Root_ProductId = SCOPE_IDENTITY()

end

--Doc Class NV
declare @ProductDocClassNVId int
select @ProductDocClassNVId = ProductId from COMM_Products where ProductCode = @ProductDocClassCodeNV

if @ProductDocClassNVId is null 
begin

	INSERT INTO [dbo].[COMM_Products] 
		([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES 
		(@ProductDocClassCodeNV, @ProductDocClassDesNV, @VatRateId, @CompanyID, @ProductCategoryId, @ProductDocClassDesNV)
	
	SET @ProductDocClassNVId = SCOPE_IDENTITY()

end

--GB Storage NV
declare @ProductStorageGBNVId int
select @ProductStorageGBNVId = ProductId from COMM_Products where ProductCode = @ProductStorageGBCodeNV

if @ProductStorageGBNVId is null 
begin

	INSERT INTO [dbo].[COMM_Products] 
		([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES 
		(@ProductStorageGBCodeNV, @ProductStorageGBDesNV, @VatRateId, @CompanyID, @ProductCategoryId, @ProductStorageGBDesNV)
	
	SET @ProductStorageGBNVId = SCOPE_IDENTITY()

end


--N User NV
declare @ProductNUserNVId int
select @ProductNUserNVId = ProductId from COMM_Products where ProductCode = @ProductNUserCodeNV

if @ProductNUserNVId is null 
begin

	INSERT INTO [dbo].[COMM_Products] 
		([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES 
		(@ProductNUserCodeNV, @ProductNUserDesNV, @VatRateId, @CompanyID, @ProductCategoryId, @ProductNUserDesNV)
	
	SET @ProductNUserNVId = SCOPE_IDENTITY()

end

--N Archive NV
declare @ProductNArchiveNVId int
select @ProductNArchiveNVId = ProductId from COMM_Products where ProductCode = @ProductNArchiveCodeNV

if @ProductNArchiveNVId is null 
begin

	INSERT INTO [dbo].[COMM_Products] 
		([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES 
		(@ProductNArchiveCodeNV, @ProductNArchiveDesNV, @VatRateId, @CompanyID, @ProductCategoryId, @ProductNArchiveDesNV)
	
	SET @ProductNArchiveNVId = SCOPE_IDENTITY()

end


--Doc Class
declare @ProductDocClassId int
select @ProductDocClassId = ProductId from COMM_Products where ProductCode = @ProductDocClassCode

if @ProductDocClassId is null 
begin

	INSERT INTO [dbo].[COMM_Products] 
		([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES 
		(@ProductDocClassCode, @ProductDocClassDes, @VatRateId, @CompanyID, @ProductCategoryId, @ProductDocClassDes)
	
	SET @ProductDocClassId = SCOPE_IDENTITY()

end

--GB Storage 
declare @ProductStorageGBId int
select @ProductStorageGBId = ProductId from COMM_Products where ProductCode = @ProductStorageGBCode

if @ProductStorageGBId is null 
begin

	INSERT INTO [dbo].[COMM_Products] 
		([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES 
		(@ProductStorageGBCode, @ProductStorageGBDes, @VatRateId, @CompanyID, @ProductCategoryId, @ProductStorageGBDes)
	
	SET @ProductStorageGBId = SCOPE_IDENTITY()

end





--------------------------- PriceList ----------------------------------
declare @PriceListId int
select @PriceListId = PriceListId from COMM_PriceLists where PriceListCode = @PriceListCode

if @PriceListId is null
begin
	
	INSERT INTO [dbo].[COMM_PriceLists] 
		([PriceListCode], [Name], [CurrencyID], [BrandID], [CompanyID], [CreatedOnUtc], [CreatedBy], [ValidityBeginUtc], [ProductCategoryID]) 
	VALUES 
		(@PriceListCode, @PriceListCode, @CurrencyID , @BrandID, @CompanyID, GETUTCDATE(), 'system', GETDATE(), @ProductCategoryId)

	SET @PriceListId = SCOPE_IDENTITY()

end

------------------------ PriceListElements ----------------------------------

--Root Product
declare @Root_Product_PriceListElementId int
select @Root_Product_PriceListElementId = PriceListElementId from COMM_PriceListElements where PriceListId = @PriceListId and ProductId = @Root_ProductId and PricingTypeID = 2 

if @Root_Product_PriceListElementId is null
begin
	INSERT INTO [dbo].[COMM_PriceListElements] 
		([Price], [MaxDurationPeriods], [DurationPeriods], [PeriodTypeID], [PricingTypeID], [ProductID], [StatusID], [PriceListID], [CreatedOnUtc], [CreatedBy], [ModifyOnUtc], [ModifiedBy], [ModifierCallback]) 
	VALUES
		(@Root_ProductPrice, 1, 1, @PeriodTypeId, 2, @Root_ProductId , 1, @PriceListID, GETUTCDATE(), 'import', NULL, NULL, NULL)
end
else
begin
	update COMM_PriceListElements
	   set Price = @Root_ProductPrice
	 where PriceListElementId = @Root_Product_PriceListElementId
end

--Documental Class Product (only activation) NV
declare @ProductDocClassNV_PriceListElementId int
select @ProductDocClassNV_PriceListElementId = PriceListElementId from COMM_PriceListElements where PriceListId = @PriceListId and ProductId = @ProductDocClassNVId and PricingTypeID = 1 

if @ProductDocClassNV_PriceListElementId is null
begin
	INSERT INTO [dbo].[COMM_PriceListElements] 
		([Price], [MaxDurationPeriods], [DurationPeriods], [PeriodTypeID], [PricingTypeID], [ProductID], [StatusID], [PriceListID], [CreatedOnUtc], [CreatedBy], [ModifyOnUtc], [ModifiedBy], [ModifierCallback]) 
	VALUES
		(@ProductDocClassPriceNV, 1, 1, @PeriodTypeId, 1, @ProductDocClassNVId , 1, @PriceListID, GETUTCDATE(), 'import', NULL, NULL, NULL)
end
else
begin
	update COMM_PriceListElements
	   set Price = @ProductDocClassPriceNV
	 where PriceListElementId = @ProductDocClassNV_PriceListElementId
end

--GB Storage Product (only first purchase) NV
declare @ProductStorageGBNV_PriceListElementId int
select @ProductStorageGBNV_PriceListElementId = PriceListElementId from COMM_PriceListElements where PriceListId = @PriceListId and ProductId = @ProductStorageGBNVId and PricingTypeID = 2 

if @ProductStorageGBNV_PriceListElementId is null
begin
	INSERT INTO [dbo].[COMM_PriceListElements] 
		([Price], [MaxDurationPeriods], [DurationPeriods], [PeriodTypeID], [PricingTypeID], [ProductID], [StatusID], [PriceListID], [CreatedOnUtc], [CreatedBy], [ModifyOnUtc], [ModifiedBy], [ModifierCallback]) 
	VALUES
		(@ProductStorageGBPriceNV, 1, 1, @PeriodTypeId, 2, @ProductStorageGBNVId , 1, @PriceListID, GETUTCDATE(), 'import', NULL, NULL, NULL)
end
else
begin
	update COMM_PriceListElements
	   set Price = @ProductStorageGBPriceNV
	 where PriceListElementId = @ProductStorageGBNV_PriceListElementId
end

--N User Product (only first purchase) NV
declare @ProductNUserNV_PriceListElementId int
select @ProductNUserNV_PriceListElementId = PriceListElementId from COMM_PriceListElements where PriceListId = @PriceListId and ProductId = @ProductNUserNVId and PricingTypeID = 2 

if @ProductNUserNV_PriceListElementId is null
begin
	INSERT INTO [dbo].[COMM_PriceListElements] 
		([Price], [MaxDurationPeriods], [DurationPeriods], [PeriodTypeID], [PricingTypeID], [ProductID], [StatusID], [PriceListID], [CreatedOnUtc], [CreatedBy], [ModifyOnUtc], [ModifiedBy], [ModifierCallback]) 
	VALUES
		(@ProductNUserPriceNV, 1, 1, @PeriodTypeId, 2, @ProductNUserNVId , 1, @PriceListID, GETUTCDATE(), 'import', NULL, NULL, NULL)
end
else
begin
	update COMM_PriceListElements
	   set Price = @ProductNUserPriceNV
	 where PriceListElementId = @ProductNUserNV_PriceListElementId
end

--N Archive Product (only first purchase) NV
declare @ProductNArchiveNV_PriceListElementId int
select @ProductNArchiveNV_PriceListElementId = PriceListElementId from COMM_PriceListElements where PriceListId = @PriceListId and ProductId = @ProductNArchiveNVId and PricingTypeID = 2 

if @ProductNArchiveNV_PriceListElementId is null
begin
	INSERT INTO [dbo].[COMM_PriceListElements] 
		([Price], [MaxDurationPeriods], [DurationPeriods], [PeriodTypeID], [PricingTypeID], [ProductID], [StatusID], [PriceListID], [CreatedOnUtc], [CreatedBy], [ModifyOnUtc], [ModifiedBy], [ModifierCallback]) 
	VALUES
		(@ProductNArchivePriceNV, 1, 1, @PeriodTypeId, 2, @ProductNArchiveNVId , 1, @PriceListID, GETUTCDATE(), 'import', NULL, NULL, NULL)
end
else
begin
	update COMM_PriceListElements
	   set Price = @ProductNArchivePriceNV
	 where PriceListElementId = @ProductNArchiveNV_PriceListElementId
end



--Documental Class Product (only activation)
declare @ProductDocClass_PriceListElementId int
select @ProductDocClass_PriceListElementId = PriceListElementId from COMM_PriceListElements where PriceListId = @PriceListId and ProductId = @ProductDocClassId and PricingTypeID = 1 

if @ProductDocClass_PriceListElementId is null
begin
	INSERT INTO [dbo].[COMM_PriceListElements] 
		([Price], [MaxDurationPeriods], [DurationPeriods], [PeriodTypeID], [PricingTypeID], [ProductID], [StatusID], [PriceListID], [CreatedOnUtc], [CreatedBy], [ModifyOnUtc], [ModifiedBy], [ModifierCallback]) 
	VALUES
		(@ProductDocClassPrice, 1, 1, @PeriodTypeId, 1, @ProductDocClassId , 1, @PriceListID, GETUTCDATE(), 'import', NULL, NULL, NULL)
end
else
begin
	update COMM_PriceListElements
	   set Price = @ProductDocClassPrice
	 where PriceListElementId = @ProductDocClass_PriceListElementId
end

--GB Storage Product (only first purchase)
declare @ProductStorageGB_PriceListElementId int
select @ProductStorageGB_PriceListElementId = PriceListElementId from COMM_PriceListElements where PriceListId = @PriceListId and ProductId = @ProductStorageGBId and PricingTypeID = 2 

if @ProductStorageGB_PriceListElementId is null
begin
	INSERT INTO [dbo].[COMM_PriceListElements] 
		([Price], [MaxDurationPeriods], [DurationPeriods], [PeriodTypeID], [PricingTypeID], [ProductID], [StatusID], [PriceListID], [CreatedOnUtc], [CreatedBy], [ModifyOnUtc], [ModifiedBy], [ModifierCallback]) 
	VALUES
		(@ProductStorageGBPrice, 1, 1, @PeriodTypeId, 2, @ProductStorageGBId , 1, @PriceListID, GETUTCDATE(), 'import', NULL, NULL, NULL)
end
else
begin
	update COMM_PriceListElements
	   set Price = @ProductStorageGBPrice
	 where PriceListElementId = @ProductStorageGB_PriceListElementId
end


------------------------ CatalogRules ----------------------------------

--root
if not exists (SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_CatalogRules] WHERE CatalogRuleTypeID = 1 AND ProductAID = @Root_ProductId)
begin

	INSERT INTO [dbo].[COMM_CatalogRules] 
		([ProductAID], [ProductBID], [CatalogRuleTypeID], [BrandID], [ProductCategoryAID], [ProductCategoryBID], [MinQuantity], [MaxQuantity], [ApplicabilityVerifier]) 
	VALUES
		(@Root_ProductId , NULL, 1, @BrandID, NULL, NULL, NULL, NULL, NULL)

end

--DocClass NV
if not exists (SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_CatalogRules] WHERE CatalogRuleTypeID = 2 AND ProductAID = @Root_ProductId AND ProductBID = @ProductDocClassNVId)
begin

	INSERT INTO [dbo].[COMM_CatalogRules] 
		([ProductAID], [ProductBID], [CatalogRuleTypeID], [BrandID], [ProductCategoryAID], [ProductCategoryBID], [MinQuantity], [MaxQuantity], [ApplicabilityVerifier]) 
	VALUES
		(@Root_ProductId , @ProductDocClassNVId, 2, @BrandID, NULL, NULL, 2, 2, NULL)

end

--GB Storage NV
if not exists (SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_CatalogRules] WHERE CatalogRuleTypeID = 2 AND ProductAID = @Root_ProductId AND ProductBID = @ProductStorageGBNVId)
begin

	INSERT INTO [dbo].[COMM_CatalogRules] 
		([ProductAID], [ProductBID], [CatalogRuleTypeID], [BrandID], [ProductCategoryAID], [ProductCategoryBID], [MinQuantity], [MaxQuantity], [ApplicabilityVerifier]) 
	VALUES
		(@Root_ProductId , @ProductStorageGBNVId, 2, @BrandID, NULL, NULL, 1, 1, NULL)

end

--N User NV
if not exists (SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_CatalogRules] WHERE CatalogRuleTypeID = 2 AND ProductAID = @Root_ProductId AND ProductBID = @ProductNUserNVId)
begin

	INSERT INTO [dbo].[COMM_CatalogRules] 
		([ProductAID], [ProductBID], [CatalogRuleTypeID], [BrandID], [ProductCategoryAID], [ProductCategoryBID], [MinQuantity], [MaxQuantity], [ApplicabilityVerifier]) 
	VALUES
		(@Root_ProductId , @ProductNUserNVId, 2, @BrandID, NULL, NULL, 3, 3, NULL)

end

--N Archive NV
if not exists (SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_CatalogRules] WHERE CatalogRuleTypeID = 2 AND ProductAID = @Root_ProductId AND ProductBID = @ProductNArchiveNVId)
begin

	INSERT INTO [dbo].[COMM_CatalogRules] 
		([ProductAID], [ProductBID], [CatalogRuleTypeID], [BrandID], [ProductCategoryAID], [ProductCategoryBID], [MinQuantity], [MaxQuantity], [ApplicabilityVerifier]) 
	VALUES
		(@Root_ProductId , @ProductNArchiveNVId, 2, @BrandID, NULL, NULL, 1, 1, NULL)

end


--DocClass
if not exists (SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_CatalogRules] WHERE CatalogRuleTypeID = 2 AND ProductAID = @Root_ProductId AND ProductBID = @ProductDocClassId)
begin

	INSERT INTO [dbo].[COMM_CatalogRules] 
		([ProductAID], [ProductBID], [CatalogRuleTypeID], [BrandID], [ProductCategoryAID], [ProductCategoryBID], [MinQuantity], [MaxQuantity], [ApplicabilityVerifier]) 
	VALUES
		(@Root_ProductId , @ProductDocClassId, 2, @BrandID, NULL, NULL, 0, 11, NULL)

end

--GB Storage
if not exists (SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_CatalogRules] WHERE CatalogRuleTypeID = 2 AND ProductAID = @Root_ProductId AND ProductBID = @ProductStorageGBId)
begin

	INSERT INTO [dbo].[COMM_CatalogRules] 
		([ProductAID], [ProductBID], [CatalogRuleTypeID], [BrandID], [ProductCategoryAID], [ProductCategoryBID], [MinQuantity], [MaxQuantity], [ApplicabilityVerifier]) 
	VALUES
		(@Root_ProductId , @ProductStorageGBId, 2, @BrandID, NULL, NULL, 0, 99, NULL)

end

------------------------ Base Configurations -------------------------------
declare @BaseConfigurationID int

--master
SELECT @BaseConfigurationID = [BaseConfigurationID]      
  FROM [ArubaCommSys].[dbo].[COMM_BaseConfigurations]
  where [BrandID] = @BrandId
    and [CategoryID] = @ProductCategoryId
	and [MainProductCode] = @Root_ProductCode

if @BaseConfigurationID is null
begin

	INSERT INTO [dbo].[COMM_BaseConfigurations] 
		([BrandID], [CategoryID], [Name], [DisplayName], [MainProductCode]) 
	VALUES (@BrandID, @ProductCategoryId , @Root_ProductDes , @Root_ProductDes, @Root_ProductCode)

	SET @BaseConfigurationID = SCOPE_IDENTITY()
end

--detail of products

--doc class
if not exists (SELECT 1 FROM [COMM_BaseConfigurationsProducts] where [BaseConfigurationID] = @BaseConfigurationID and [ProductID] = @ProductDocClassNVId)
begin

	INSERT INTO [dbo].[COMM_BaseConfigurationsProducts] 
		([BaseConfigurationID], [ProductID], [Quantity]) 
	VALUES 
		(@BaseConfigurationID, @ProductDocClassNVId, 2)

end

--gb storage
if not exists (SELECT 1 FROM [COMM_BaseConfigurationsProducts] where [BaseConfigurationID] = @BaseConfigurationID and [ProductID] = @ProductStorageGBNVId)
begin

	INSERT INTO [dbo].[COMM_BaseConfigurationsProducts] 
		([BaseConfigurationID], [ProductID], [Quantity]) 
	VALUES 
		(@BaseConfigurationID, @ProductStorageGBNVId, 1)

end

--n user
if not exists (SELECT 1 FROM [COMM_BaseConfigurationsProducts] where [BaseConfigurationID] = @BaseConfigurationID and [ProductID] = @ProductNUserNVId)
begin

	INSERT INTO [dbo].[COMM_BaseConfigurationsProducts] 
		([BaseConfigurationID], [ProductID], [Quantity]) 
	VALUES 
		(@BaseConfigurationID, @ProductNUserNVId, 3)

end

--n user
if not exists (SELECT 1 FROM [COMM_BaseConfigurationsProducts] where [BaseConfigurationID] = @BaseConfigurationID and [ProductID] = @ProductNArchiveNVId)
begin

	INSERT INTO [dbo].[COMM_BaseConfigurationsProducts] 
		([BaseConfigurationID], [ProductID], [Quantity]) 
	VALUES 
		(@BaseConfigurationID, @ProductNArchiveNVId, 1)

end

--mapping category
if not exists (SELECT 1 FROM [COMM_ProductCategoryTechnorailSingleMappings] where ProductCategoryID = @ProductCategoryId and TechnorailID = @ProductRootTechnorailID)
begin
	insert into [COMM_ProductCategoryTechnorailSingleMappings]
		(MappingTypeID,ProductCategoryID,TechnorailID)
	values 
		(1,@ProductCategoryId,@ProductRootTechnorailID)
end

--mapping articles

--RootArticle
if not exists (SELECT 1 FROM [COMM_ProductTechnorailSingleMappings] where MappingtypeID = 1 and ProductID = @Root_ProductID and TechnorailID = @Root_ProductTechnorailID)
begin

	insert into COMM_ProductTechnorailSingleMappings
		(MappingTypeID,ProductID,TechnorailID)
	values
		(1,@Root_ProductID,@Root_ProductTechnorailID)

end



--DocClassNV
if not exists (SELECT 1 FROM [COMM_ProductTechnorailSingleMappings] where MappingtypeID = 1 and ProductID = @ProductDocClassNVId and TechnorailID = @ProductDocClassNVTechnorailId)
begin

	insert into COMM_ProductTechnorailSingleMappings
		(MappingTypeID,ProductID,TechnorailID)
	values
		(1,@ProductDocClassNVId,@ProductDocClassNVTechnorailId)

end

--StorageGBNV
if not exists (SELECT 1 FROM [COMM_ProductTechnorailSingleMappings] where MappingtypeID = 1 and ProductID = @ProductStorageGBNVId and TechnorailID = @ProductStorageGBNVTechnorailId)
begin

	insert into COMM_ProductTechnorailSingleMappings
		(MappingTypeID,ProductID,TechnorailID)
	values
		(1,@ProductStorageGBNVId,@ProductStorageGBNVTechnorailId)

end

--DocClass
if not exists (SELECT 1 FROM [COMM_ProductTechnorailSingleMappings] where MappingtypeID = 1 and ProductID = @ProductDocClassId and TechnorailID = @ProductDocClassTechnorailId)
begin

	insert into COMM_ProductTechnorailSingleMappings
		(MappingTypeID,ProductID,TechnorailID)
	values
		(1,@ProductDocClassId,@ProductDocClassTechnorailId)

end

--StorageGB
if not exists (SELECT 1 FROM [COMM_ProductTechnorailSingleMappings] where MappingtypeID = 1 and ProductID = @ProductStorageGBId and TechnorailID = @ProductStorageGBTechnorailId)
begin

	insert into COMM_ProductTechnorailSingleMappings
		(MappingTypeID,ProductID,TechnorailID)
	values
		(1,@ProductStorageGBId,@ProductStorageGBTechnorailId)

end