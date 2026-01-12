use ArubaCommSys

begin tran
------------------------- Configurations --------------------------------
declare @BrandCode varchar(50) = 'Aruba'
declare @CompanyCode varchar(50) = 'ARUBA'
declare @VatRateId int = 1
declare @CurrencyCode varchar(50) = 'EUR'
declare @PeriodTypeCode varchar(50) = 'anno/i'
declare @PriceListCode varchar(50) = 'SPID-2017'

--------------------------------- Wipe OLD PRODUCTS ------------------------------------
--wipe products
declare @ProductCode varchar(50)
declare @ProductId int 
declare @ProductCategoryCode varchar(50)
declare @ProductCategoryId int 

------------------------- Features --------------------------------
declare @DefaultDurationFeatureCode varchar(50) = 'FIRST_PURCHASE_DEFAULT_DURATION'

set @ProductCode = 'SPID_OTP_MOBILE_INDIVIDUAL'
set @ProductId = 0
select @ProductId = ProductId from COMM_Products where ProductCode = @ProductCode
if @ProductId>0 
begin
	delete COMM_CatalogRules where ProductAID = @ProductId or ProductBID = @ProductId
	delete COMM_PriceListElements where ProductID = @ProductId
	delete COMM_ProductTechnorailSingleMappings where ProductID = @ProductId
	delete COMM_Products where ProductID = @ProductId
end

set @ProductCode = 'SPID_OTP_MOBILE_LEGAL'
set @ProductId = 0
select @ProductId = ProductId from COMM_Products where ProductCode = @ProductCode
if @ProductId>0 
begin
	delete COMM_CatalogRules where ProductAID = @ProductId or ProductBID = @ProductId
	delete COMM_PriceListElements where ProductID = @ProductId
	delete COMM_ProductTechnorailSingleMappings where ProductID = @ProductId
	delete COMM_Products where ProductID = @ProductId
end

set @ProductCode = 'SPID_IDENTITY_ONLINE'
set @ProductId = 0
select @ProductId = ProductId from COMM_Products where ProductCode = @ProductCode
if @ProductId>0 
begin
	delete COMM_CatalogRules where ProductAID = @ProductId or ProductBID = @ProductId
	delete COMM_PriceListElements where ProductID = @ProductId
	delete COMM_ProductTechnorailSingleMappings where ProductID = @ProductId
	delete COMM_Products where ProductID = @ProductId
end

set @ProductCode = 'SPID_IDENTITY'
set @ProductId = 0
select @ProductId = ProductId from COMM_Products where ProductCode = @ProductCode
if @ProductId>0 
begin
	delete COMM_CatalogRules where ProductAID = @ProductId or ProductBID = @ProductId
	delete COMM_PriceListElements where ProductID = @ProductId
	delete COMM_ProductTechnorailSingleMappings where ProductID = @ProductId
	delete COMM_Products where ProductID = @ProductId
end

set @ProductCode = 'SPID_DEVISU_ONLINE'
set @ProductId = 0
select @ProductId = ProductId from COMM_Products where ProductCode = @ProductCode
if @ProductId>0 
begin
	delete COMM_CatalogRules where ProductAID = @ProductId or ProductBID = @ProductId
	delete COMM_PriceListElements where ProductID = @ProductId
	delete COMM_ProductTechnorailSingleMappings where ProductID = @ProductId
	delete COMM_Products where ProductID = @ProductId
end


--wipe Category
set @ProductCategoryCode = 'SPID_IDENTITY'
set @ProductCategoryId = 0
select @ProductCategoryId = ProductCategoryId from COMM_ProductCategories where ProductCategoryCode = @ProductCategoryCode
if @ProductCategoryId>0 
begin
	delete COMM_CatalogRules where ProductCategoryAID = @ProductCategoryId or ProductCategoryBID = @ProductCategoryId		
	
	delete COMM_CatalogRules where ProductAID in (select ProductId from COMM_Products where ProductCategoryId = @ProductCategoryId)
	delete COMM_CatalogRules where ProductBID in (select ProductId from COMM_Products where ProductCategoryId = @ProductCategoryId)
	delete COMM_PriceListElements where ProductID in (select ProductId from COMM_Products where ProductCategoryId = @ProductCategoryId)
	delete COMM_ProductTechnorailSingleMappings where ProductID in (select ProductId from COMM_Products where ProductCategoryId = @ProductCategoryId)
	delete COMM_Products where ProductID in (select ProductId from COMM_Products where ProductCategoryId = @ProductCategoryId)
		
	delete COMM_ProductCategories where ProductCategoryID = @ProductCategoryId
end

--wipe PriceList
declare @OldPriceListCode varchar(50) = 'SPID-2016'
declare @OldPriceListId int 
select @OldPriceListId = PriceListId from COMM_PriceLists where PriceListCode = @OldPriceListCode
if @OldPriceListId is not null
begin
	delete COMM_PriceListElements where PriceListID = @OldPriceListId
	delete COMM_PriceLists where PriceListID = @OldPriceListId
end

--------------------------------- Wipe OLD PRODUCTS ------------------------------------




--------------------------------- NEW PRODUCTS ------------------------------------

--Root
declare @Root_ProductCategoryCode varchar(50) = 'SPID'
declare @Root_ProductCategoryDes varchar(50) = 'Spid'
declare @Root_ProductCategoryTechnorailID int = 3879

declare @Root_ProductPFCode varchar(50) = 'SPID_IDENTITY_INDIVIDUAL'
declare @Root_ProductPFDes varchar(50) = 'Spid Identity Individual Person'
declare @Root_ProductPFPrice decimal(18,2) = 0 --first purchase
declare @Root_ProductPFTechnorailID int = 3880 

declare @Root_ProductPGCode varchar(50) = 'SPID_IDENTITY_LEGAL'
declare @Root_ProductPGDes varchar(50) = 'Spid Identity Legal Person'
declare @Root_ProductPGPrice decimal(18,2) = 35.00 --first purchase
declare @Root_ProductPGTechnorailID int = 3881

--Otp
declare @ProductCategoryOTPCode varchar(50) = 'SPID_OTP'
declare @ProductCategoryOTPDes varchar(50) = 'Spid OTP'

declare @ProductCategoryOTPMobileCode varchar(50) = 'SPID_OTP_MOBILE'
declare @ProductCategoryOTPMobileDes varchar(50) = 'Spid OTP Mobile'

declare @ProductOtpMobileCode varchar(50) = 'SPID_OTP_MOBILE'
declare @ProductOtpMobileDes varchar(50) = 'Spid Otp Mobile'
declare @ProductOtpMobilePrice decimal(18,2) = 0 --first purchase
declare @ProductOtpMobileTechnorailID int = 4043 

declare @ProductCategoryOTPPhysicalCode varchar(50) = 'SPID_OTP_PHYSICAL'
declare @ProductCategoryOTPPhysicalDes varchar(50) = 'Spid OTP physical'

declare @ProductOTPDisplayCode varchar(50) = 'SPID_OTP_DISPLAY'
declare @ProductOTPDisplayDes varchar(50) = 'Spid OTP con display'
declare @ProductOTPDisplayPrice decimal(18,2) = 10.00 --first purchase
declare @ProductOTPDisplayTechnorailID int = 3882

declare @ProductOTPUSBCode varchar(50) = 'SPID_OTP_USB'
declare @ProductOTPUSBDes varchar(50) = 'Spid OTP con USB'
declare @ProductOTPUSBPrice decimal(18,2) = 15.00 --first purchase
declare @ProductOTPUSBTechnorailID int = 3883

declare @ProductOTPDisplayCardCode varchar(50) = 'SPID_OTP_DISPLAY_CARD'
declare @ProductOTPDisplayCardDes varchar(50) = 'Spid OTP display card'
declare @ProductOTPDisplayCardPrice decimal(18,2) = 10.00 --first purchase
declare @ProductOTPDisplayCardTechnorailID int = 3884

--Shipping Costs
declare @ProductShippingCostCode varchar(50) = 'SPID_SHIPPING_COST'
declare @ProductShippingCostDes varchar(50) = 'Spid shipping cost'
declare @ProductShippingCostPrice decimal(18,2) = 10 --first purchase
declare @ProductShippingCostTechnorailID int = 4044

--Recognition
declare @ProductCategoryIdentificationCode varchar(50) = 'SPID_IDENTIFICATION'
declare @ProductCategoryIdentificationDes varchar(50) = 'Spid Identification'

declare @ProductDeVisuOnlineCode varchar(50) = 'SPID_IDENTIFICATION_DEVISU_ONLINE'
declare @ProductDeVisuOnlineDes varchar(50) = 'Spid devisu online'
declare @ProductDeVisuOnlinePrice decimal(18,2) = 14.90 --activation
declare @ProductDeVisuOnlineTechnorailID int = 3885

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

-- OTP Category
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

-- OTP MOBILE Category
DECLARE @ProductCategoryOTPMobileId INT;
select @ProductCategoryOTPMobileId = ProductCategoryId from COMM_ProductCategories where ProductCategoryCode = @ProductCategoryOTPMobileCode

if @ProductCategoryOTPMobileId is null
begin
	
	INSERT INTO [dbo].[COMM_ProductCategories] 
		([ProductCategoryCode], [Name], [ParentCategoryID], [SellerSubjectID]) 
	VALUES
		(@ProductCategoryOTPMobileCode, @ProductCategoryOTPMobileDes, @ProductCategoryOTPId, @CompanyID)

	SET @ProductCategoryOTPMobileId = SCOPE_IDENTITY()

end

-- OTP PHISICAL Category
DECLARE @ProductCategoryOTPPhysicalId INT;
select @ProductCategoryOTPPhysicalId = ProductCategoryId from COMM_ProductCategories where ProductCategoryCode = @ProductCategoryOTPPhysicalCode

if @ProductCategoryOTPPhysicalId is null
begin
	
	INSERT INTO [dbo].[COMM_ProductCategories] 
		([ProductCategoryCode], [Name], [ParentCategoryID], [SellerSubjectID]) 
	VALUES
		(@ProductCategoryOTPPhysicalCode, @ProductCategoryOTPPhysicalDes, @ProductCategoryOTPId, @CompanyID)

	SET @ProductCategoryOTPPhysicalId = SCOPE_IDENTITY()

end

-- IDENTIFICATION Category
DECLARE @ProductCategoryIdentificationId INT;
select @ProductCategoryIdentificationId = ProductCategoryId from COMM_ProductCategories where ProductCategoryCode = @ProductCategoryIdentificationCode

if @ProductCategoryIdentificationId is null
begin
	
	INSERT INTO [dbo].[COMM_ProductCategories] 
		([ProductCategoryCode], [Name], [ParentCategoryID], [SellerSubjectID]) 
	VALUES
		(@ProductCategoryIdentificationCode, @ProductCategoryIdentificationDes, @Root_ProductCategoryId, @CompanyID)

	SET @ProductCategoryIdentificationId = SCOPE_IDENTITY()

end

--------------------------- Products ----------------------------------

--Root product identity individual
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
else
begin
	UPDATE [dbo].[COMM_Products] 
	set [ProductCategoryID] = @Root_ProductCategoryId
	where ProductID = @Root_ProductPFId
end


--Root product identity legal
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
else
begin
	UPDATE [dbo].[COMM_Products] 
	set [ProductCategoryID] = @Root_ProductCategoryId
	where ProductID = @Root_ProductPGId
end


--product otp mobile
declare @ProductOtpMobileId int
select @ProductOtpMobileId = ProductId from COMM_Products where ProductCode = @ProductOtpMobileCode

if @ProductOtpMobileId is null 
begin

	INSERT INTO [dbo].[COMM_Products] 
		([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES 
		(@ProductOtpMobileCode, @ProductOtpMobileDes, @VatRateId, @CompanyID, @ProductCategoryOTPMobileId, @ProductOtpMobileDes)
	
	SET @ProductOtpMobileId = SCOPE_IDENTITY()

end
else
begin
	UPDATE [dbo].[COMM_Products] 
	set [ProductCategoryID] = @ProductCategoryOTPMobileId
	where ProductID = @ProductOtpMobileId
end




--OTP display
declare @ProductOTPDisplayId int
select @ProductOTPDisplayId = ProductId from COMM_Products where ProductCode = @ProductOTPDisplayCode

if @ProductOTPDisplayId is null 
begin

	INSERT INTO [dbo].[COMM_Products] 
		([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES 
		(@ProductOTPDisplayCode, @ProductOTPDisplayDes, @VatRateId, @CompanyID, @ProductCategoryOTPPhysicalId, @ProductOTPDisplayDes)
	
	SET @ProductOTPDisplayId = SCOPE_IDENTITY()

end
else
begin
	UPDATE [dbo].[COMM_Products] 
	set [ProductCategoryID] = @ProductCategoryOTPPhysicalId
	where ProductID = @ProductOTPDisplayId
end

--OTP USB
declare @ProductOTPUSBId int
select @ProductOTPUSBId = ProductId from COMM_Products where ProductCode = @ProductOTPUSBCode

if @ProductOTPUSBId is null 
begin

	INSERT INTO [dbo].[COMM_Products] 
		([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES 
		(@ProductOTPUSBCode, @ProductOTPUSBDes, @VatRateId, @CompanyID, @ProductCategoryOTPPhysicalId, @ProductOTPUSBDes)
	
	SET @ProductOTPUSBId = SCOPE_IDENTITY()

end
else
begin
	UPDATE [dbo].[COMM_Products] 
	set [ProductCategoryID] = @ProductCategoryOTPPhysicalId
	where ProductID = @ProductOTPUSBId
end

--OTP DisplayCard
declare @ProductOTPDisplayCardId int
select @ProductOTPDisplayCardId = ProductId from COMM_Products where ProductCode = @ProductOTPDisplayCardCode

if @ProductOTPDisplayCardId is null 
begin

	INSERT INTO [dbo].[COMM_Products] 
		([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES 
		(@ProductOTPDisplayCardCode, @ProductOTPDisplayCardDes, @VatRateId, @CompanyID, @ProductCategoryOTPPhysicalId, @ProductOTPDisplayCardDes)
	
	SET @ProductOTPDisplayCardId = SCOPE_IDENTITY()

end
else
begin
	UPDATE [dbo].[COMM_Products] 
	set [ProductCategoryID] = @ProductCategoryOTPPhysicalId
	where ProductID = @ProductOTPDisplayCardId
end

--Shipping Cost
declare @ProductShippingCostId int
select @ProductShippingCostId = ProductId from COMM_Products where ProductCode = @ProductShippingCostCode

if @ProductShippingCostId is null 
begin

	INSERT INTO [dbo].[COMM_Products] 
		([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES 
		(@ProductShippingCostCode, @ProductShippingCostDes, @VatRateId, @CompanyID, @Root_ProductCategoryId, @ProductShippingCostDes)
	
	SET @ProductShippingCostId = SCOPE_IDENTITY()

end

--OTP DeVisu Online

declare @ProductDeVisuOnlineId int
select @ProductDeVisuOnlineId = ProductId from COMM_Products where ProductCode = @ProductDeVisuOnlineCode

if @ProductDeVisuOnlineId is null 
begin

	INSERT INTO [dbo].[COMM_Products] 
		([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) 
	VALUES 
		(@ProductDeVisuOnlineCode, @ProductDeVisuOnlineDes, @VatRateId, @CompanyID, @ProductCategoryIdentificationId, @ProductDeVisuOnlineDes)
	
	SET @ProductDeVisuOnlineId = SCOPE_IDENTITY()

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

--Identity PF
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

--Identity PG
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

--Otp Mobile
declare @ProductOtpMobile_PriceListElementId int
select @ProductOtpMobile_PriceListElementId = PriceListElementId from COMM_PriceListElements where PriceListId = @PriceListId and ProductId = @ProductOtpMobileId and PricingTypeID = 2 

if @ProductOtpMobile_PriceListElementId is null
begin
	INSERT INTO [dbo].[COMM_PriceListElements] 
		([Price], [MaxDurationPeriods], [DurationPeriods], [PeriodTypeID], [PricingTypeID], [ProductID], [StatusID], [PriceListID], [CreatedOnUtc], [CreatedBy], [ModifyOnUtc], [ModifiedBy], [ModifierCallback]) 
	VALUES
		(@ProductOtpMobilePrice, 1, 1, @PeriodTypeId, 2, @ProductOtpMobileId , 1, @PriceListID, GETUTCDATE(), 'import', NULL, NULL, NULL)
end
else
begin
	update COMM_PriceListElements
	   set Price = @ProductOtpMobilePrice
	 where PriceListElementId = @ProductOtpMobile_PriceListElementId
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

--Shipping Cost Product 
declare @ProductShippingCost_PriceListElementId int
select @ProductShippingCost_PriceListElementId = PriceListElementId from COMM_PriceListElements where PriceListId = @PriceListId and ProductId = @ProductShippingCostId and PricingTypeID = 1 

if @ProductShippingCost_PriceListElementId is null
begin
	INSERT INTO [dbo].[COMM_PriceListElements] 
		([Price], [MaxDurationPeriods], [DurationPeriods], [PeriodTypeID], [PricingTypeID], [ProductID], [StatusID], [PriceListID], [CreatedOnUtc], [CreatedBy], [ModifyOnUtc], [ModifiedBy], [ModifierCallback]) 
	VALUES
		(@ProductShippingCostPrice, 1, 1, @PeriodTypeId, 1, @ProductShippingCostId , 1, @PriceListID, GETUTCDATE(), 'import', NULL, NULL, NULL)
end
else
begin
	update COMM_PriceListElements
	   set Price = @ProductShippingCostPrice,
	       [PricingTypeID] = 1
	 where PriceListElementId = @ProductShippingCost_PriceListElementId
end


--OTP Identity Online DEVISU
declare @ProductIdentityOnline_PriceListElementId int
select @ProductIdentityOnline_PriceListElementId = PriceListElementId from COMM_PriceListElements where PriceListId = @PriceListId and ProductId = @ProductDeVisuOnlineId and PricingTypeID = 1 

if @ProductIdentityOnline_PriceListElementId is null
begin
	INSERT INTO [dbo].[COMM_PriceListElements] 
		([Price], [MaxDurationPeriods], [DurationPeriods], [PeriodTypeID], [PricingTypeID], [ProductID], [StatusID], [PriceListID], [CreatedOnUtc], [CreatedBy], [ModifyOnUtc], [ModifiedBy], [ModifierCallback]) 
	VALUES
		(@ProductDeVisuOnlinePrice, 1, 1, @PeriodTypeId, 1, @ProductDeVisuOnlineId , 1, @PriceListID, GETUTCDATE(), 'import', NULL, NULL, NULL)
end
else
begin
	update COMM_PriceListElements
	   set Price = @ProductDeVisuOnlinePrice
	 where PriceListElementId = @ProductIdentityOnline_PriceListElementId
end


------------------------ CatalogRules ----------------------------------

declare @ProductAId int
declare @ProductBId int
declare @ProductCategoryAId int
declare @ProductCategoryBId int
declare @RuleType int
declare @MinQuantity int
declare @MaxQuantity int

--root products

--PF
set @ProductAId = @Root_ProductPFId
set @ProductBId = null
set @ProductCategoryAId = null
set @ProductCategoryBId = null
set @RuleType = 1
set @MinQuantity = null
set @MaxQuantity = null

if not exists (SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_CatalogRules] 
				WHERE CatalogRuleTypeID = @RuleType 
				AND (@ProductAId is null or ProductAID = @ProductAId)
				AND (@ProductBId is null or ProductBID = @ProductBId)
				AND (@ProductCategoryAId is null or ProductCategoryAID = @ProductCategoryAId)
				AND (@ProductCategoryBId is null or ProductCategoryBID = @ProductCategoryBId)
			  )
begin

	INSERT INTO [dbo].[COMM_CatalogRules] 
		([ProductAID], [ProductBID], [CatalogRuleTypeID], [BrandID], [ProductCategoryAID], [ProductCategoryBID], [MinQuantity], [MaxQuantity], [ApplicabilityVerifier]) 
	VALUES
		(@ProductAId , @ProductBId, @RuleType, @BrandID, @ProductCategoryAId, @ProductCategoryBId, @MinQuantity, @MaxQuantity, NULL)

end

--PG
set @ProductAId = @Root_ProductPGId
set @ProductBId = null
set @ProductCategoryAId = null
set @ProductCategoryBId = null
set @RuleType = 1
set @MinQuantity = null
set @MaxQuantity = null

if not exists (SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_CatalogRules] 
				WHERE CatalogRuleTypeID = @RuleType 
				AND (@ProductAId is null or ProductAID = @ProductAId)
				AND (@ProductBId is null or ProductBID = @ProductBId)
				AND (@ProductCategoryAId is null or ProductCategoryAID = @ProductCategoryAId)
				AND (@ProductCategoryBId is null or ProductCategoryBID = @ProductCategoryBId)
			  )
begin

	INSERT INTO [dbo].[COMM_CatalogRules] 
		([ProductAID], [ProductBID], [CatalogRuleTypeID], [BrandID], [ProductCategoryAID], [ProductCategoryBID], [MinQuantity], [MaxQuantity], [ApplicabilityVerifier]) 
	VALUES
		(@ProductAId , @ProductBId, @RuleType, @BrandID, @ProductCategoryAId, @ProductCategoryBId, @MinQuantity, @MaxQuantity, NULL)

end

--Addon
--PF -> OTP Mobile
set @ProductAId = @Root_ProductPFId
set @ProductBId = @ProductOTPMobileId
set @ProductCategoryAId = null
set @ProductCategoryBId = null
set @RuleType = 2
set @MinQuantity = 1
set @MaxQuantity = 1

if not exists (SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_CatalogRules] 
				WHERE CatalogRuleTypeID = @RuleType 
				AND (@ProductAId is null or ProductAID = @ProductAId)
				AND (@ProductBId is null or ProductBID = @ProductBId)
				AND (@ProductCategoryAId is null or ProductCategoryAID = @ProductCategoryAId)
				AND (@ProductCategoryBId is null or ProductCategoryBID = @ProductCategoryBId)
			  )
begin

	INSERT INTO [dbo].[COMM_CatalogRules] 
		([ProductAID], [ProductBID], [CatalogRuleTypeID], [BrandID], [ProductCategoryAID], [ProductCategoryBID], [MinQuantity], [MaxQuantity], [ApplicabilityVerifier]) 
	VALUES
		(@ProductAId , @ProductBId, @RuleType, @BrandID, @ProductCategoryAId, @ProductCategoryBId, @MinQuantity, @MaxQuantity, NULL)

end

--PF -> OTP Display
set @ProductAId = @Root_ProductPFId
set @ProductBId = @ProductOTPDisplayId
set @ProductCategoryAId = null
set @ProductCategoryBId = null
set @RuleType = 2
set @MinQuantity = 0
set @MaxQuantity = 10

if not exists (SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_CatalogRules] 
				WHERE CatalogRuleTypeID = @RuleType 
				AND (@ProductAId is null or ProductAID = @ProductAId)
				AND (@ProductBId is null or ProductBID = @ProductBId)
				AND (@ProductCategoryAId is null or ProductCategoryAID = @ProductCategoryAId)
				AND (@ProductCategoryBId is null or ProductCategoryBID = @ProductCategoryBId)
			  )
begin

	INSERT INTO [dbo].[COMM_CatalogRules] 
		([ProductAID], [ProductBID], [CatalogRuleTypeID], [BrandID], [ProductCategoryAID], [ProductCategoryBID], [MinQuantity], [MaxQuantity], [ApplicabilityVerifier]) 
	VALUES
		(@ProductAId , @ProductBId, @RuleType, @BrandID, @ProductCategoryAId, @ProductCategoryBId, @MinQuantity, @MaxQuantity, NULL)

end

--PF -> OTP USB
set @ProductAId = @Root_ProductPFId
set @ProductBId = @ProductOTPUSBId
set @ProductCategoryAId = null
set @ProductCategoryBId = null
set @RuleType = 2
set @MinQuantity = 0
set @MaxQuantity = 10

if not exists (SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_CatalogRules] 
				WHERE CatalogRuleTypeID = @RuleType 
				AND (@ProductAId is null or ProductAID = @ProductAId)
				AND (@ProductBId is null or ProductBID = @ProductBId)
				AND (@ProductCategoryAId is null or ProductCategoryAID = @ProductCategoryAId)
				AND (@ProductCategoryBId is null or ProductCategoryBID = @ProductCategoryBId)
			  )
begin

	INSERT INTO [dbo].[COMM_CatalogRules] 
		([ProductAID], [ProductBID], [CatalogRuleTypeID], [BrandID], [ProductCategoryAID], [ProductCategoryBID], [MinQuantity], [MaxQuantity], [ApplicabilityVerifier]) 
	VALUES
		(@ProductAId , @ProductBId, @RuleType, @BrandID, @ProductCategoryAId, @ProductCategoryBId, @MinQuantity, @MaxQuantity, NULL)

end

--PF -> OTP DisplayCard
set @ProductAId = @Root_ProductPFId
set @ProductBId = @ProductOTPDisplayCardId
set @ProductCategoryAId = null
set @ProductCategoryBId = null
set @RuleType = 2
set @MinQuantity = 0
set @MaxQuantity = 10

if not exists (SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_CatalogRules] 
				WHERE CatalogRuleTypeID = @RuleType 
				AND (@ProductAId is null or ProductAID = @ProductAId)
				AND (@ProductBId is null or ProductBID = @ProductBId)
				AND (@ProductCategoryAId is null or ProductCategoryAID = @ProductCategoryAId)
				AND (@ProductCategoryBId is null or ProductCategoryBID = @ProductCategoryBId)
			  )
begin

	INSERT INTO [dbo].[COMM_CatalogRules] 
		([ProductAID], [ProductBID], [CatalogRuleTypeID], [BrandID], [ProductCategoryAID], [ProductCategoryBID], [MinQuantity], [MaxQuantity], [ApplicabilityVerifier]) 
	VALUES
		(@ProductAId , @ProductBId, @RuleType, @BrandID, @ProductCategoryAId, @ProductCategoryBId, @MinQuantity, @MaxQuantity, NULL)

end



--PG -> OTP Mobile
set @ProductAId = @Root_ProductPGId
set @ProductBId = @ProductOTPMobileId
set @ProductCategoryAId = null
set @ProductCategoryBId = null
set @RuleType = 2
set @MinQuantity = 1
set @MaxQuantity = 1

if not exists (SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_CatalogRules] 
				WHERE CatalogRuleTypeID = @RuleType 
				AND (@ProductAId is null or ProductAID = @ProductAId)
				AND (@ProductBId is null or ProductBID = @ProductBId)
				AND (@ProductCategoryAId is null or ProductCategoryAID = @ProductCategoryAId)
				AND (@ProductCategoryBId is null or ProductCategoryBID = @ProductCategoryBId)
			  )
begin

	INSERT INTO [dbo].[COMM_CatalogRules] 
		([ProductAID], [ProductBID], [CatalogRuleTypeID], [BrandID], [ProductCategoryAID], [ProductCategoryBID], [MinQuantity], [MaxQuantity], [ApplicabilityVerifier]) 
	VALUES
		(@ProductAId , @ProductBId, @RuleType, @BrandID, @ProductCategoryAId, @ProductCategoryBId, @MinQuantity, @MaxQuantity, NULL)

end

--PF -> OTP Display
set @ProductAId = @Root_ProductPGId
set @ProductBId = @ProductOTPDisplayId
set @ProductCategoryAId = null
set @ProductCategoryBId = null
set @RuleType = 2
set @MinQuantity = 0
set @MaxQuantity = 10

if not exists (SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_CatalogRules] 
				WHERE CatalogRuleTypeID = @RuleType 
				AND (@ProductAId is null or ProductAID = @ProductAId)
				AND (@ProductBId is null or ProductBID = @ProductBId)
				AND (@ProductCategoryAId is null or ProductCategoryAID = @ProductCategoryAId)
				AND (@ProductCategoryBId is null or ProductCategoryBID = @ProductCategoryBId)
			  )
begin

	INSERT INTO [dbo].[COMM_CatalogRules] 
		([ProductAID], [ProductBID], [CatalogRuleTypeID], [BrandID], [ProductCategoryAID], [ProductCategoryBID], [MinQuantity], [MaxQuantity], [ApplicabilityVerifier]) 
	VALUES
		(@ProductAId , @ProductBId, @RuleType, @BrandID, @ProductCategoryAId, @ProductCategoryBId, @MinQuantity, @MaxQuantity, NULL)

end

--PF -> OTP USB
set @ProductAId = @Root_ProductPGId
set @ProductBId = @ProductOTPUSBId
set @ProductCategoryAId = null
set @ProductCategoryBId = null
set @RuleType = 2
set @MinQuantity = 0
set @MaxQuantity = 10

if not exists (SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_CatalogRules] 
				WHERE CatalogRuleTypeID = @RuleType 
				AND (@ProductAId is null or ProductAID = @ProductAId)
				AND (@ProductBId is null or ProductBID = @ProductBId)
				AND (@ProductCategoryAId is null or ProductCategoryAID = @ProductCategoryAId)
				AND (@ProductCategoryBId is null or ProductCategoryBID = @ProductCategoryBId)
			  )
begin

	INSERT INTO [dbo].[COMM_CatalogRules] 
		([ProductAID], [ProductBID], [CatalogRuleTypeID], [BrandID], [ProductCategoryAID], [ProductCategoryBID], [MinQuantity], [MaxQuantity], [ApplicabilityVerifier]) 
	VALUES
		(@ProductAId , @ProductBId, @RuleType, @BrandID, @ProductCategoryAId, @ProductCategoryBId, @MinQuantity, @MaxQuantity, NULL)

end

--PF -> OTP DisplayCard
set @ProductAId = @Root_ProductPGId
set @ProductBId = @ProductOTPDisplayCardId
set @ProductCategoryAId = null
set @ProductCategoryBId = null
set @RuleType = 2
set @MinQuantity = 0
set @MaxQuantity = 10

if not exists (SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_CatalogRules] 
				WHERE CatalogRuleTypeID = @RuleType 
				AND (@ProductAId is null or ProductAID = @ProductAId)
				AND (@ProductBId is null or ProductBID = @ProductBId)
				AND (@ProductCategoryAId is null or ProductCategoryAID = @ProductCategoryAId)
				AND (@ProductCategoryBId is null or ProductCategoryBID = @ProductCategoryBId)
			  )
begin

	INSERT INTO [dbo].[COMM_CatalogRules] 
		([ProductAID], [ProductBID], [CatalogRuleTypeID], [BrandID], [ProductCategoryAID], [ProductCategoryBID], [MinQuantity], [MaxQuantity], [ApplicabilityVerifier]) 
	VALUES
		(@ProductAId , @ProductBId, @RuleType, @BrandID, @ProductCategoryAId, @ProductCategoryBId, @MinQuantity, @MaxQuantity, NULL)

end


--Identification
set @ProductAId = null
set @ProductBId = null
set @ProductCategoryAId = @Root_ProductCategoryId
set @ProductCategoryBId = @ProductCategoryIdentificationId
set @RuleType = 2
set @MinQuantity = 0
set @MaxQuantity = 1

if not exists (SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_CatalogRules] 
				WHERE CatalogRuleTypeID = @RuleType 
				AND (@ProductAId is null or ProductAID = @ProductAId)
				AND (@ProductBId is null or ProductBID = @ProductBId)
				AND (@ProductCategoryAId is null or ProductCategoryAID = @ProductCategoryAId)
				AND (@ProductCategoryBId is null or ProductCategoryBID = @ProductCategoryBId)
			  )
begin

	INSERT INTO [dbo].[COMM_CatalogRules] 
		([ProductAID], [ProductBID], [CatalogRuleTypeID], [BrandID], [ProductCategoryAID], [ProductCategoryBID], [MinQuantity], [MaxQuantity], [ApplicabilityVerifier]) 
	VALUES
		(@ProductAId , @ProductBId, @RuleType, @BrandID, @ProductCategoryAId, @ProductCategoryBId, @MinQuantity, @MaxQuantity, NULL)

end

--Shipping Costs
set @ProductAId = null
set @ProductBId = @ProductShippingCostId
set @ProductCategoryAId = @ProductCategoryOTPPhysicalId
set @ProductCategoryBId = null
set @RuleType = 2
set @MinQuantity = 1
set @MaxQuantity = 1

if not exists (SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_CatalogRules] 
				WHERE CatalogRuleTypeID = @RuleType 
				AND (@ProductAId is null or ProductAID = @ProductAId)
				AND (@ProductBId is null or ProductBID = @ProductBId)
				AND (@ProductCategoryAId is null or ProductCategoryAID = @ProductCategoryAId)
				AND (@ProductCategoryBId is null or ProductCategoryBID = @ProductCategoryBId)
			  )
begin

	INSERT INTO [dbo].[COMM_CatalogRules] 
		([ProductAID], [ProductBID], [CatalogRuleTypeID], [BrandID], [ProductCategoryAID], [ProductCategoryBID], [MinQuantity], [MaxQuantity], [ApplicabilityVerifier]) 
	VALUES
		(@ProductAId , @ProductBId, @RuleType, @BrandID, @ProductCategoryAId, @ProductCategoryBId, @MinQuantity, @MaxQuantity, NULL)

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
if @ProductOTPMobileTechnorailID>0 and not exists (SELECT 1 FROM [COMM_ProductTechnorailSingleMappings] where MappingtypeID = 1 and ProductID = @ProductOTPMobileId and TechnorailID = @ProductOTPMobileTechnorailID)
begin

	insert into COMM_ProductTechnorailSingleMappings
		(MappingTypeID,ProductID,TechnorailID)
	values
		(1,@ProductOTPMobileId,@ProductOTPMobileTechnorailID)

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

--@ProductDeVisuOnlineId
if @ProductDeVisuOnlineTechnorailID>0 and not exists (SELECT 1 FROM [COMM_ProductTechnorailSingleMappings] where MappingtypeID = 1 and ProductID = @ProductDeVisuOnlineId and TechnorailID = @ProductDeVisuOnlineTechnorailID)
begin

	insert into COMM_ProductTechnorailSingleMappings
		(MappingTypeID,ProductID,TechnorailID)
	values
		(1,@ProductDeVisuOnlineId,@ProductDeVisuOnlineTechnorailID)

end

--@ProductShippingCostId
if @ProductShippingCostTechnorailID>0 and not exists (SELECT 1 FROM [COMM_ProductTechnorailSingleMappings] where MappingtypeID = 1 and ProductID = @ProductShippingCostId and TechnorailID = @ProductShippingCostTechnorailID)
begin

	insert into COMM_ProductTechnorailSingleMappings
		(MappingTypeID,ProductID,TechnorailID)
	values
		(1,@ProductShippingCostId,@ProductShippingCostTechnorailID)

end

--Features
--Root product identity legal
select @Root_ProductPGId = ProductId from COMM_Products where ProductCode = @Root_ProductPGCode

if not exists (SELECT 1 FROM [COMM_ProductFeatures] where ProductID = @Root_ProductPGId and ProductFeatureCode = @DefaultDurationFeatureCode and ProductVariantID is null)
begin
	insert into COMM_ProductFeatures
		(ProductID,ProductVariantID,ProductFeatureCode, Name, [Value], [UnitOfMeasurementID])
	values
		(@Root_ProductPGId,null,@DefaultDurationFeatureCode,'default duration spid legal', 1, 10)

end

--Root product identity individual

select @Root_ProductPFId = ProductId from COMM_Products where ProductCode = @Root_ProductPFCode

if not exists (SELECT 1 FROM [COMM_ProductFeatures] where ProductID = @Root_ProductPFId and ProductFeatureCode = @DefaultDurationFeatureCode and ProductVariantID is null)
begin
	insert into COMM_ProductFeatures
		(ProductID,ProductVariantID,ProductFeatureCode, Name, [Value], [UnitOfMeasurementID])
	values
		(@Root_ProductPFId,null,@DefaultDurationFeatureCode,'default duration spid individual', 2, 10)
end

commit 