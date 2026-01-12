use ArubaCommSys

------------------------- Configurations --------------------------------
declare @BrandCode varchar(50) = 'Aruba'
declare @CompanyCode varchar(50) = 'ARUBA'
declare @VatRateId int = 1
declare @CurrencyCode varchar(50) = 'EUR'
declare @PeriodTypeCode varchar(50) = 'anno/i'
declare @PriceListCode varchar(50) = 'SPID-2016'

--Root
declare @Root_ProductCategoryCode varchar(50) = 'SPID'
declare @Root_ProductCategoryDes varchar(50) = 'Spid'
declare @Root_ProductCategoryTechnorailID int = 3879

declare @Root_ProductPFCode varchar(50) = 'SPID_OTP_MOBILE_INDIVIDUAL'
declare @Root_ProductPFDes varchar(50) = 'Spid OTP mobile persona fisica'
declare @Root_ProductPFPrice decimal(18,2) = 0 --first purchase
declare @Root_ProductPFTechnorailID int = 3880 

declare @Root_ProductPGCode varchar(50) = 'SPID_OTP_MOBILE_LEGAL'
declare @Root_ProductPGDes varchar(50) = 'Spid OTP mobile persona giuridica'
declare @Root_ProductPGPrice decimal(18,2) = 21.60 --first purchase
declare @Root_ProductPGTechnorailID int = 3881

--Otp
declare @ProductCategoryOTPCode varchar(50) = 'SPID_OTP'
declare @ProductCategoryOTPDes varchar(50) = 'Spid OTP'

declare @ProductOTPDisplayCode varchar(50) = 'SPID_OTP_DISPLAY'
declare @ProductOTPDisplayDes varchar(50) = 'Spid OTP con display'
declare @ProductOTPDisplayPrice decimal(18,2) = 21.60 --first purchase
declare @ProductOTPDisplayTechnorailID int = 3882

declare @ProductOTPUSBCode varchar(50) = 'SPID_OTP_USB'
declare @ProductOTPUSBDes varchar(50) = 'Spid OTP con USB'
declare @ProductOTPUSBPrice decimal(18,2) = 21.60 --first purchase
declare @ProductOTPUSBTechnorailID int = 3883

declare @ProductOTPDisplayCardCode varchar(50) = 'SPID_OTP_DISPLAY_CARD'
declare @ProductOTPDisplayCardDes varchar(50) = 'Spid OTP display card'
declare @ProductOTPDisplayCardPrice decimal(18,2) = 21.60 --first purchase
declare @ProductOTPDisplayCardTechnorailID int = 3884

--Identity
declare @ProductCategoryIdentityCode varchar(50) = 'SPID_IDENTITY'
declare @ProductCategoryIdentityDes varchar(50) = 'Spid Identity'

declare @ProductIdentityOnlineCode varchar(50) = 'SPID_IDENTITY_ONLINE'
declare @ProductIdentityOnlineDes varchar(50) = 'Spid Identity online'
declare @ProductIdentityOnlinePrice decimal(18,2) = 10 --activation
declare @ProductIdentityOnlineTechnorailID int = 3885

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

DECLARE @ESecurity_ProductCategoryId INT;
select @ESecurity_ProductCategoryId = ProductCategoryId from COMM_ProductCategories where ProductCategoryCode = 'E-SECURITY'


DECLARE @Root_ProductCategoryId INT;
select @Root_ProductCategoryId = ProductCategoryId from COMM_ProductCategories where ProductCategoryCode = @Root_ProductCategoryCode

-- Root Category
if @Root_ProductCategoryId is null
begin
	
	INSERT INTO [dbo].[COMM_ProductCategories] 
		([ProductCategoryCode], [Name], [ParentCategoryID], [SellerSubjectID]) 
	VALUES
		(@Root_ProductCategoryCode, @Root_ProductCategoryDes, @ESecurity_ProductCategoryId, @CompanyID)

	SET @Root_ProductCategoryId = SCOPE_IDENTITY()

end

--OTP category
DECLARE @ProductCategoryOTPId INT;
select @ProductCategoryOTPId = ProductCategoryId from COMM_ProductCategories where ProductCategoryCode = @ProductCategoryOTPCode

if @ProductCategoryOTPId is null
begin
	
	INSERT INTO [dbo].[COMM_ProductCategories] 
		([ProductCategoryCode], [Name], [ParentCategoryID], [SellerSubjectID]) 
	VALUES
		(@ProductCategoryOTPCode, @ProductCategoryOTPDes, @Root_ProductCategoryId, @CompanyID)

	SET @ProductCategoryOTPId = SCOPE_IDENTITY()

end

--Identity category
DECLARE @ProductCategoryIdentityId INT;
select @ProductCategoryIdentityId = ProductCategoryId from COMM_ProductCategories where ProductCategoryCode = @ProductCategoryIdentityCode

if @ProductCategoryIdentityId is null
begin
	
	INSERT INTO [dbo].[COMM_ProductCategories] 
		([ProductCategoryCode], [Name], [ParentCategoryID], [SellerSubjectID]) 
	VALUES
		(@ProductCategoryIdentityCode,@ProductCategoryIdentityDes, @Root_ProductCategoryId, @CompanyID)

	SET @ProductCategoryIdentityId = SCOPE_IDENTITY()

end


--------------------------- Products ----------------------------------
--Root product individual
declare @Root_ProductPFId int
select @Root_ProductPFId = ProductId from COMM_Products where ProductCode = @Root_ProductPFCode

if @Root_ProductPFId is null 
begin

	INSERT INTO [dbo].[COMM_Products] 
		([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES 
		(@Root_ProductPFCode, @Root_ProductPFDes, @VatRateId, @CompanyID, @Root_ProductCategoryId, @Root_ProductPFDes)
	
	SET @Root_ProductPFId = SCOPE_IDENTITY()

end

--Root product legal
declare @Root_ProductPGId int
select @Root_ProductPGId = ProductId from COMM_Products where ProductCode = @Root_ProductPGCode

if @Root_ProductPGId is null 
begin

	INSERT INTO [dbo].[COMM_Products] 
		([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES 
		(@Root_ProductPGCode, @Root_ProductPGDes, @VatRateId, @CompanyID, @Root_ProductCategoryId, @Root_ProductPGDes)
	
	SET @Root_ProductPGId = SCOPE_IDENTITY()

end

--OTP display
declare @ProductOTPDisplayId int
select @ProductOTPDisplayId = ProductId from COMM_Products where ProductCode = @ProductOTPDisplayCode

if @ProductOTPDisplayId is null 
begin

	INSERT INTO [dbo].[COMM_Products] 
		([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES 
		(@ProductOTPDisplayCode, @ProductOTPDisplayDes, @VatRateId, @CompanyID, @ProductCategoryOTPId, @ProductOTPDisplayDes)
	
	SET @ProductOTPDisplayId = SCOPE_IDENTITY()

end

--OTP USB
declare @ProductOTPUSBId int
select @ProductOTPUSBId = ProductId from COMM_Products where ProductCode = @ProductOTPUSBCode

if @ProductOTPUSBId is null 
begin

	INSERT INTO [dbo].[COMM_Products] 
		([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES 
		(@ProductOTPUSBCode, @ProductOTPUSBDes, @VatRateId, @CompanyID, @ProductCategoryOTPId, @ProductOTPUSBDes)
	
	SET @ProductOTPUSBId = SCOPE_IDENTITY()

end

--OTP DisplayCard
declare @ProductOTPDisplayCardId int
select @ProductOTPDisplayCardId = ProductId from COMM_Products where ProductCode = @ProductOTPDisplayCardCode

if @ProductOTPDisplayCardId is null 
begin

	INSERT INTO [dbo].[COMM_Products] 
		([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES 
		(@ProductOTPDisplayCardCode, @ProductOTPDisplayCardDes, @VatRateId, @CompanyID, @ProductCategoryOTPId, @ProductOTPDisplayCardDes)
	
	SET @ProductOTPDisplayCardId = SCOPE_IDENTITY()

end

--OTP Identity Online
declare @ProductIdentityOnlineId int
select @ProductIdentityOnlineId = ProductId from COMM_Products where ProductCode = @ProductIdentityOnlineCode

if @ProductIdentityOnlineId is null 
begin

	INSERT INTO [dbo].[COMM_Products] 
		([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES 
		(@ProductIdentityOnlineCode, @ProductIdentityOnlineDes, @VatRateId, @CompanyID, @ProductCategoryIdentityId, @ProductIdentityOnlineDes)
	
	SET @ProductIdentityOnlineId = SCOPE_IDENTITY()

end

--------------------------- PriceList ----------------------------------
declare @PriceListId int
select @PriceListId = PriceListId from COMM_PriceLists where PriceListCode = @PriceListCode

if @PriceListId is null
begin
	
	INSERT INTO [dbo].[COMM_PriceLists] 
		([PriceListCode], [Name], [CurrencyID], [BrandID], [CompanyID], [CreatedOnUtc], [CreatedBy], [ValidityBeginUtc], [ProductCategoryID]) 
	VALUES 
		(@PriceListCode, @PriceListCode, @CurrencyID , @BrandID, @CompanyID, GETUTCDATE(), 'system', GETDATE(), @Root_ProductCategoryId)

	SET @PriceListId = SCOPE_IDENTITY()

end

------------------------ PriceListElements ----------------------------------

--Root Product PF
declare @Root_ProductPF_PriceListElementId int
select @Root_ProductPF_PriceListElementId = PriceListElementId from COMM_PriceListElements where PriceListId = @PriceListId and ProductId = @Root_ProductPFId and PricingTypeID = 2 

if @Root_ProductPF_PriceListElementId is null
begin
	INSERT INTO [dbo].[COMM_PriceListElements] 
		([Price], [MaxDurationPeriods], [DurationPeriods], [PeriodTypeID], [PricingTypeID], [ProductID], [StatusID], [PriceListID], [CreatedOnUtc], [CreatedBy], [ModifyOnUtc], [ModifiedBy], [ModifierCallback]) 
	VALUES
		(@Root_ProductPFPrice, 1, 1, @PeriodTypeId, 2, @Root_ProductPFId , 1, @PriceListID, GETUTCDATE(), 'import', NULL, NULL, NULL)
end
else
begin
	update COMM_PriceListElements
	   set Price = @Root_ProductPFPrice
	 where PriceListElementId = @Root_ProductPF_PriceListElementId
end

--Root Product PG
declare @Root_ProductPG_PriceListElementId int
select @Root_ProductPG_PriceListElementId = PriceListElementId from COMM_PriceListElements where PriceListId = @PriceListId and ProductId = @Root_ProductPGId and PricingTypeID = 2 

if @Root_ProductPG_PriceListElementId is null
begin
	INSERT INTO [dbo].[COMM_PriceListElements] 
		([Price], [MaxDurationPeriods], [DurationPeriods], [PeriodTypeID], [PricingTypeID], [ProductID], [StatusID], [PriceListID], [CreatedOnUtc], [CreatedBy], [ModifyOnUtc], [ModifiedBy], [ModifierCallback]) 
	VALUES
		(@Root_ProductPGPrice, 1, 1, @PeriodTypeId, 2, @Root_ProductPGId , 1, @PriceListID, GETUTCDATE(), 'import', NULL, NULL, NULL)
end
else
begin
	update COMM_PriceListElements
	   set Price = @Root_ProductPGPrice
	 where PriceListElementId = @Root_ProductPG_PriceListElementId
end

--OTP Display Product 
declare @ProductOTPDisplay_PriceListElementId int
select @ProductOTPDisplay_PriceListElementId = PriceListElementId from COMM_PriceListElements where PriceListId = @PriceListId and ProductId = @ProductOTPDisplayId and PricingTypeID = 2 

if @ProductOTPDisplay_PriceListElementId is null
begin
	INSERT INTO [dbo].[COMM_PriceListElements] 
		([Price], [MaxDurationPeriods], [DurationPeriods], [PeriodTypeID], [PricingTypeID], [ProductID], [StatusID], [PriceListID], [CreatedOnUtc], [CreatedBy], [ModifyOnUtc], [ModifiedBy], [ModifierCallback]) 
	VALUES
		(@ProductOTPDisplayPrice, 1, 1, @PeriodTypeId, 2, @ProductOTPDisplayId , 1, @PriceListID, GETUTCDATE(), 'import', NULL, NULL, NULL)
end
else
begin
	update COMM_PriceListElements
	   set Price = @ProductOTPDisplayPrice
	 where PriceListElementId = @ProductOTPDisplay_PriceListElementId
end

--OTP USB Product 
declare @ProductOTPUSB_PriceListElementId int
select @ProductOTPUSB_PriceListElementId = PriceListElementId from COMM_PriceListElements where PriceListId = @PriceListId and ProductId = @ProductOTPUSBId and PricingTypeID = 2 

if @ProductOTPUSB_PriceListElementId is null
begin
	INSERT INTO [dbo].[COMM_PriceListElements] 
		([Price], [MaxDurationPeriods], [DurationPeriods], [PeriodTypeID], [PricingTypeID], [ProductID], [StatusID], [PriceListID], [CreatedOnUtc], [CreatedBy], [ModifyOnUtc], [ModifiedBy], [ModifierCallback]) 
	VALUES
		(@ProductOTPUSBPrice, 1, 1, @PeriodTypeId, 2, @ProductOTPUSBId , 1, @PriceListID, GETUTCDATE(), 'import', NULL, NULL, NULL)
end
else
begin
	update COMM_PriceListElements
	   set Price = @ProductOTPUSBPrice
	 where PriceListElementId = @ProductOTPUSB_PriceListElementId
end

--OTP Display Card Product 
declare @ProductOTPDisplayCard_PriceListElementId int
select @ProductOTPDisplayCard_PriceListElementId = PriceListElementId from COMM_PriceListElements where PriceListId = @PriceListId and ProductId = @ProductOTPDisplayCardId and PricingTypeID = 2 

if @ProductOTPDisplayCard_PriceListElementId is null
begin
	INSERT INTO [dbo].[COMM_PriceListElements] 
		([Price], [MaxDurationPeriods], [DurationPeriods], [PeriodTypeID], [PricingTypeID], [ProductID], [StatusID], [PriceListID], [CreatedOnUtc], [CreatedBy], [ModifyOnUtc], [ModifiedBy], [ModifierCallback]) 
	VALUES
		(@ProductOTPDisplayCardPrice, 1, 1, @PeriodTypeId, 2, @ProductOTPDisplayCardId , 1, @PriceListID, GETUTCDATE(), 'import', NULL, NULL, NULL)
end
else
begin
	update COMM_PriceListElements
	   set Price = @ProductOTPDisplayCardPrice
	 where PriceListElementId = @ProductOTPDisplayCard_PriceListElementId
end

--IdentityOnline

--OTP Display Card Product 
declare @ProductIdentityOnline_PriceListElementId int
select @ProductIdentityOnline_PriceListElementId = PriceListElementId from COMM_PriceListElements where PriceListId = @PriceListId and ProductId = @ProductIdentityOnlineId and PricingTypeID = 1 

if @ProductIdentityOnline_PriceListElementId is null
begin
	INSERT INTO [dbo].[COMM_PriceListElements] 
		([Price], [MaxDurationPeriods], [DurationPeriods], [PeriodTypeID], [PricingTypeID], [ProductID], [StatusID], [PriceListID], [CreatedOnUtc], [CreatedBy], [ModifyOnUtc], [ModifiedBy], [ModifierCallback]) 
	VALUES
		(@ProductIdentityOnlinePrice, 1, 1, @PeriodTypeId, 1, @ProductIdentityOnlineId , 1, @PriceListID, GETUTCDATE(), 'import', NULL, NULL, NULL)
end
else
begin
	update COMM_PriceListElements
	   set Price = @ProductIdentityOnlinePrice
	 where PriceListElementId = @ProductIdentityOnline_PriceListElementId
end


------------------------ CatalogRules ----------------------------------

--root
if not exists (SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_CatalogRules] WHERE CatalogRuleTypeID = 1 AND ProductAID = @Root_ProductPFId)
begin

	INSERT INTO [dbo].[COMM_CatalogRules] 
		([ProductAID], [ProductBID], [CatalogRuleTypeID], [BrandID], [ProductCategoryAID], [ProductCategoryBID], [MinQuantity], [MaxQuantity], [ApplicabilityVerifier]) 
	VALUES
		(@Root_ProductPFId , NULL, 1, @BrandID, NULL, NULL, NULL, NULL, NULL)

end

if not exists (SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_CatalogRules] WHERE CatalogRuleTypeID = 1 AND ProductAID = @Root_ProductPGId)
begin

	INSERT INTO [dbo].[COMM_CatalogRules] 
		([ProductAID], [ProductBID], [CatalogRuleTypeID], [BrandID], [ProductCategoryAID], [ProductCategoryBID], [MinQuantity], [MaxQuantity], [ApplicabilityVerifier]) 
	VALUES
		(@Root_ProductPGId , NULL, 1, @BrandID, NULL, NULL, NULL, NULL, NULL)

end

--addons
--on PF
if not exists (SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_CatalogRules] WHERE CatalogRuleTypeID = 2 AND ProductAID = @Root_ProductPFId AND ProductBID = @ProductOTPDisplayId)
begin

	INSERT INTO [dbo].[COMM_CatalogRules] 
		([ProductAID], [ProductBID], [CatalogRuleTypeID], [BrandID], [ProductCategoryAID], [ProductCategoryBID], [MinQuantity], [MaxQuantity], [ApplicabilityVerifier]) 
	VALUES
		(@Root_ProductPFId , @ProductOTPDisplayId, 2, @BrandID, NULL, NULL, 0, 10, NULL)

end
if not exists (SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_CatalogRules] WHERE CatalogRuleTypeID = 2 AND ProductAID = @Root_ProductPFId AND ProductBID = @ProductOTPUSBId)
begin

	INSERT INTO [dbo].[COMM_CatalogRules] 
		([ProductAID], [ProductBID], [CatalogRuleTypeID], [BrandID], [ProductCategoryAID], [ProductCategoryBID], [MinQuantity], [MaxQuantity], [ApplicabilityVerifier]) 
	VALUES
		(@Root_ProductPFId , @ProductOTPUSBId, 2, @BrandID, NULL, NULL, 0, 10, NULL)

end
if not exists (SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_CatalogRules] WHERE CatalogRuleTypeID = 2 AND ProductAID = @Root_ProductPFId AND ProductBID = @ProductOTPDisplayCardId)
begin

	INSERT INTO [dbo].[COMM_CatalogRules] 
		([ProductAID], [ProductBID], [CatalogRuleTypeID], [BrandID], [ProductCategoryAID], [ProductCategoryBID], [MinQuantity], [MaxQuantity], [ApplicabilityVerifier]) 
	VALUES
		(@Root_ProductPFId , @ProductOTPDisplayCardId, 2, @BrandID, NULL, NULL, 0, 10, NULL)

end
if not exists (SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_CatalogRules] WHERE CatalogRuleTypeID = 2 AND ProductAID = @Root_ProductPFId AND ProductBID = @ProductIdentityOnlineId)
begin

	INSERT INTO [dbo].[COMM_CatalogRules] 
		([ProductAID], [ProductBID], [CatalogRuleTypeID], [BrandID], [ProductCategoryAID], [ProductCategoryBID], [MinQuantity], [MaxQuantity], [ApplicabilityVerifier]) 
	VALUES
		(@Root_ProductPFId , @ProductIdentityOnlineId, 2, @BrandID, NULL, NULL, 0, 1, NULL)

end

--on PG
if not exists (SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_CatalogRules] WHERE CatalogRuleTypeID = 2 AND ProductAID = @Root_ProductPGId AND ProductBID = @ProductOTPDisplayId)
begin

	INSERT INTO [dbo].[COMM_CatalogRules] 
		([ProductAID], [ProductBID], [CatalogRuleTypeID], [BrandID], [ProductCategoryAID], [ProductCategoryBID], [MinQuantity], [MaxQuantity], [ApplicabilityVerifier]) 
	VALUES
		(@Root_ProductPGId , @ProductOTPDisplayId, 2, @BrandID, NULL, NULL, 0, 10, NULL)

end
if not exists (SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_CatalogRules] WHERE CatalogRuleTypeID = 2 AND ProductAID = @Root_ProductPGId AND ProductBID = @ProductOTPUSBId)
begin

	INSERT INTO [dbo].[COMM_CatalogRules] 
		([ProductAID], [ProductBID], [CatalogRuleTypeID], [BrandID], [ProductCategoryAID], [ProductCategoryBID], [MinQuantity], [MaxQuantity], [ApplicabilityVerifier]) 
	VALUES
		(@Root_ProductPGId , @ProductOTPUSBId, 2, @BrandID, NULL, NULL, 0, 10, NULL)

end
if not exists (SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_CatalogRules] WHERE CatalogRuleTypeID = 2 AND ProductAID = @Root_ProductPGId AND ProductBID = @ProductOTPDisplayCardId)
begin

	INSERT INTO [dbo].[COMM_CatalogRules] 
		([ProductAID], [ProductBID], [CatalogRuleTypeID], [BrandID], [ProductCategoryAID], [ProductCategoryBID], [MinQuantity], [MaxQuantity], [ApplicabilityVerifier]) 
	VALUES
		(@Root_ProductPGId , @ProductOTPDisplayCardId, 2, @BrandID, NULL, NULL, 0, 10, NULL)

end
if not exists (SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_CatalogRules] WHERE CatalogRuleTypeID = 2 AND ProductAID = @Root_ProductPGId AND ProductBID = @ProductIdentityOnlineId)
begin

	INSERT INTO [dbo].[COMM_CatalogRules] 
		([ProductAID], [ProductBID], [CatalogRuleTypeID], [BrandID], [ProductCategoryAID], [ProductCategoryBID], [MinQuantity], [MaxQuantity], [ApplicabilityVerifier]) 
	VALUES
		(@Root_ProductPGId , @ProductIdentityOnlineId, 2, @BrandID, NULL, NULL, 0, 1, NULL)

end



--mapping category
if not exists (SELECT 1 FROM [COMM_ProductCategoryTechnorailSingleMappings] where ProductCategoryID = @Root_ProductCategoryId and TechnorailID = @Root_ProductCategoryTechnorailID)
begin
	insert into [COMM_ProductCategoryTechnorailSingleMappings]
		(MappingTypeID,ProductCategoryID,TechnorailID)
	values 
		(1,@Root_ProductCategoryId,@Root_ProductCategoryTechnorailID)
end

--mapping articles

--RootArticle PF
if @Root_ProductPFTechnorailID>0 and not exists (SELECT 1 FROM [COMM_ProductTechnorailSingleMappings] where MappingtypeID = 1 and ProductID = @Root_ProductPFId and TechnorailID = @Root_ProductPFTechnorailID)
begin

	insert into COMM_ProductTechnorailSingleMappings
		(MappingTypeID,ProductID,TechnorailID)
	values
		(1,@Root_ProductPFId,@Root_ProductPFTechnorailID)

end

--RootArticle PG
if @Root_ProductPGTechnorailID>0 and not exists (SELECT 1 FROM [COMM_ProductTechnorailSingleMappings] where MappingtypeID = 1 and ProductID = @Root_ProductPGId and TechnorailID = @Root_ProductPGTechnorailID)
begin

	insert into COMM_ProductTechnorailSingleMappings
		(MappingTypeID,ProductID,TechnorailID)
	values
		(1,@Root_ProductPGId,@Root_ProductPGTechnorailID)

end

--@ProductOTPDisplayId
if @ProductOTPDisplayTechnorailID>0 and not exists (SELECT 1 FROM [COMM_ProductTechnorailSingleMappings] where MappingtypeID = 1 and ProductID = @ProductOTPDisplayId and TechnorailID = @ProductOTPDisplayTechnorailID)
begin

	insert into COMM_ProductTechnorailSingleMappings
		(MappingTypeID,ProductID,TechnorailID)
	values
		(1,@ProductOTPDisplayId,@ProductOTPDisplayTechnorailID)

end

--@ProductOTPUSBId
if @ProductOTPUSBTechnorailID>0 and not exists (SELECT 1 FROM [COMM_ProductTechnorailSingleMappings] where MappingtypeID = 1 and ProductID = @ProductOTPUSBId and TechnorailID = @ProductOTPUSBTechnorailID)
begin

	insert into COMM_ProductTechnorailSingleMappings
		(MappingTypeID,ProductID,TechnorailID)
	values
		(1,@ProductOTPUSBId,@ProductOTPUSBTechnorailID)

end

--@ProductOTPDisplayCardId
if @ProductOTPDisplayCardTechnorailID>0 and not exists (SELECT 1 FROM [COMM_ProductTechnorailSingleMappings] where MappingtypeID = 1 and ProductID = @ProductOTPDisplayCardId and TechnorailID = @ProductOTPDisplayCardTechnorailID)
begin

	insert into COMM_ProductTechnorailSingleMappings
		(MappingTypeID,ProductID,TechnorailID)
	values
		(1,@ProductOTPDisplayCardId,@ProductOTPDisplayCardTechnorailID)

end

--@ProductIdentityOnlineId
if @ProductIdentityOnlineTechnorailID>0 and not exists (SELECT 1 FROM [COMM_ProductTechnorailSingleMappings] where MappingtypeID = 1 and ProductID = @ProductIdentityOnlineId and TechnorailID = @ProductIdentityOnlineTechnorailID)
begin

	insert into COMM_ProductTechnorailSingleMappings
		(MappingTypeID,ProductID,TechnorailID)
	values
		(1,@ProductIdentityOnlineId,@ProductIdentityOnlineTechnorailID)

end

