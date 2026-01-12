Use ArubaCommSys
GO

DECLARE @oldOS int
DECLARE @newOS int
DECLARE @BrandId int
DECLARE @OldPriceListId int
DECLARE @newPricelist int
DECLARE @Modifier varchar(256)

select @BrandId = BrandId from COMM_Brands where BrandCode = 'Aruba'

select @OldPriceListId = PricelistId from COMM_PriceLists where PriceListCode = 'DCSERVICE_22D'
select @oldOS = ProductID from COMM_Products where ProductCode = 'OSW14_22D'
select @Modifier = CustomModifier from COMM_PriceModifierRules where PriceListID = @OldPriceListId and  ProductID = @oldOS

select @newPricelist = PricelistId from COMM_PriceLists where PriceListCode = 'CLOUDDCS_CONSIP25'

select @newOS = ProductID from COMM_Products where ProductCode = 'OSW1_C25'

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where ProductID = @newOS and PriceListID = @newPricelist)
BEGIN
	INSERT INTO COMM_PriceModifierRules(BrandID, PriceListID, ProductID, PricingTypeID, Price, CustomModifier)
	VALUES(@BrandId, @newPricelist, @newOS, 2, 0.00, @Modifier)
END

select @newOS = ProductID from COMM_Products where ProductCode = 'OSW2_C25'

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where ProductID = @newOS and PriceListID = @newPricelist)
BEGIN
	INSERT INTO COMM_PriceModifierRules(BrandID, PriceListID, ProductID, PricingTypeID, Price, CustomModifier)
	VALUES(@BrandId, @newPricelist, @newOS, 2, 0.00, @Modifier)
END

select @newOS = ProductID from COMM_Products where ProductCode = 'OSW3_C25'

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where ProductID = @newOS and PriceListID = @newPricelist)
BEGIN
	INSERT INTO COMM_PriceModifierRules(BrandID, PriceListID, ProductID, PricingTypeID, Price, CustomModifier)
	VALUES(@BrandId, @newPricelist, @newOS, 2, 0.00, @Modifier)
END

select @newOS = ProductID from COMM_Products where ProductCode = 'OSW4_C25'

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where ProductID = @newOS and PriceListID = @newPricelist)
BEGIN
	INSERT INTO COMM_PriceModifierRules(BrandID, PriceListID, ProductID, PricingTypeID, Price, CustomModifier)
	VALUES(@BrandId, @newPricelist, @newOS, 2, 0.00, @Modifier)
END

select @newOS = ProductID from COMM_Products where ProductCode = 'OSW5_C25'

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where ProductID = @newOS and PriceListID = @newPricelist)
BEGIN
	INSERT INTO COMM_PriceModifierRules(BrandID, PriceListID, ProductID, PricingTypeID, Price, CustomModifier)
	VALUES(@BrandId, @newPricelist, @newOS, 2, 0.00, @Modifier)
END

select @newOS = ProductID from COMM_Products where ProductCode = 'OSW6_C25'

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where ProductID = @newOS and PriceListID = @newPricelist)
BEGIN
	INSERT INTO COMM_PriceModifierRules(BrandID, PriceListID, ProductID, PricingTypeID, Price, CustomModifier)
	VALUES(@BrandId, @newPricelist, @newOS, 2, 0.00, @Modifier)
END

select @newOS = ProductID from COMM_Products where ProductCode = 'OSW7_C25'

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where ProductID = @newOS and PriceListID = @newPricelist)
BEGIN
	INSERT INTO COMM_PriceModifierRules(BrandID, PriceListID, ProductID, PricingTypeID, Price, CustomModifier)
	VALUES(@BrandId, @newPricelist, @newOS, 2, 0.00, @Modifier)
END

select @newOS = ProductID from COMM_Products where ProductCode = 'OSW8_C25'

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where ProductID = @newOS and PriceListID = @newPricelist)
BEGIN
	INSERT INTO COMM_PriceModifierRules(BrandID, PriceListID, ProductID, PricingTypeID, Price, CustomModifier)
	VALUES(@BrandId, @newPricelist, @newOS, 2, 0.00, @Modifier)
END

select @newOS = ProductID from COMM_Products where ProductCode = 'OSW9_C25'

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where ProductID = @newOS and PriceListID = @newPricelist)
BEGIN
	INSERT INTO COMM_PriceModifierRules(BrandID, PriceListID, ProductID, PricingTypeID, Price, CustomModifier)
	VALUES(@BrandId, @newPricelist, @newOS, 2, 0.00, @Modifier)
END

select @newOS = ProductID from COMM_Products where ProductCode = 'OSW10_C25'

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where ProductID = @newOS and PriceListID = @newPricelist)
BEGIN
	INSERT INTO COMM_PriceModifierRules(BrandID, PriceListID, ProductID, PricingTypeID, Price, CustomModifier)
	VALUES(@BrandId, @newPricelist, @newOS, 2, 0.00, @Modifier)
END

GO
