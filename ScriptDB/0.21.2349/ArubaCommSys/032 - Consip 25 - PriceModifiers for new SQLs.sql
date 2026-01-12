Use ArubaCommSys
GO

DECLARE @oldSQL int
DECLARE @newSQL int
DECLARE @BrandId int
DECLARE @OldPriceListId int
DECLARE @newPricelist int
DECLARE @Modifier varchar(256)

select @BrandId = BrandId from COMM_Brands where BrandCode = 'Aruba'

select @OldPriceListId = PricelistId from COMM_PriceLists where PriceListCode = 'DCSERVICE_22D'
select @oldSQL = ProductID from COMM_Products where ProductCode = 'DB6_19A'
select @Modifier = CustomModifier from COMM_PriceModifierRules where PriceListID = @OldPriceListId and  ProductID = @oldSQL

select @newPricelist = PricelistId from COMM_PriceLists where PriceListCode = 'CLOUDDCS_CONSIP25'

select @newSQL = ProductID from COMM_Products where ProductCode = 'DB1_C25'

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where ProductID = @newSQL and PriceListID = @newPricelist)
BEGIN
	INSERT INTO COMM_PriceModifierRules(BrandID, PriceListID, ProductID, PricingTypeID, Price, CustomModifier)
	VALUES(@BrandId, @newPricelist, @newSQL, 2, 0.00, @Modifier)
END

select @newSQL = ProductID from COMM_Products where ProductCode = 'DB2_C25'

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where ProductID = @newSQL and PriceListID = @newPricelist)
BEGIN
	INSERT INTO COMM_PriceModifierRules(BrandID, PriceListID, ProductID, PricingTypeID, Price, CustomModifier)
	VALUES(@BrandId, @newPricelist, @newSQL, 2, 0.00, @Modifier)
END

select @newSQL = ProductID from COMM_Products where ProductCode = 'DB3_C25'

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where ProductID = @newSQL and PriceListID = @newPricelist)
BEGIN
	INSERT INTO COMM_PriceModifierRules(BrandID, PriceListID, ProductID, PricingTypeID, Price, CustomModifier)
	VALUES(@BrandId, @newPricelist, @newSQL, 2, 0.00, @Modifier)
END

select @newSQL = ProductID from COMM_Products where ProductCode = 'DB4_C25'

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where ProductID = @newSQL and PriceListID = @newPricelist)
BEGIN
	INSERT INTO COMM_PriceModifierRules(BrandID, PriceListID, ProductID, PricingTypeID, Price, CustomModifier)
	VALUES(@BrandId, @newPricelist, @newSQL, 2, 0.00, @Modifier)
END

select @newSQL = ProductID from COMM_Products where ProductCode = 'DB5_C25'

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where ProductID = @newSQL and PriceListID = @newPricelist)
BEGIN
	INSERT INTO COMM_PriceModifierRules(BrandID, PriceListID, ProductID, PricingTypeID, Price, CustomModifier)
	VALUES(@BrandId, @newPricelist, @newSQL, 2, 0.00, @Modifier)
END

select @newSQL = ProductID from COMM_Products where ProductCode = 'DB6_C25'

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where ProductID = @newSQL and PriceListID = @newPricelist)
BEGIN
	INSERT INTO COMM_PriceModifierRules(BrandID, PriceListID, ProductID, PricingTypeID, Price, CustomModifier)
	VALUES(@BrandId, @newPricelist, @newSQL, 2, 0.00, @Modifier)
END

select @newSQL = ProductID from COMM_Products where ProductCode = 'DB7_C25'

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where ProductID = @newSQL and PriceListID = @newPricelist)
BEGIN
	INSERT INTO COMM_PriceModifierRules(BrandID, PriceListID, ProductID, PricingTypeID, Price, CustomModifier)
	VALUES(@BrandId, @newPricelist, @newSQL, 2, 0.00, @Modifier)
END

select @newSQL = ProductID from COMM_Products where ProductCode = 'DB8_C25'

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where ProductID = @newSQL and PriceListID = @newPricelist)
BEGIN
	INSERT INTO COMM_PriceModifierRules(BrandID, PriceListID, ProductID, PricingTypeID, Price, CustomModifier)
	VALUES(@BrandId, @newPricelist, @newSQL, 2, 0.00, @Modifier)
END

select @newSQL = ProductID from COMM_Products where ProductCode = 'DB9_C25'

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where ProductID = @newSQL and PriceListID = @newPricelist)
BEGIN
	INSERT INTO COMM_PriceModifierRules(BrandID, PriceListID, ProductID, PricingTypeID, Price, CustomModifier)
	VALUES(@BrandId, @newPricelist, @newSQL, 2, 0.00, @Modifier)
END

select @newSQL = ProductID from COMM_Products where ProductCode = 'DB10_C25'

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where ProductID = @newSQL and PriceListID = @newPricelist)
BEGIN
	INSERT INTO COMM_PriceModifierRules(BrandID, PriceListID, ProductID, PricingTypeID, Price, CustomModifier)
	VALUES(@BrandId, @newPricelist, @newSQL, 2, 0.00, @Modifier)
END

select @newSQL = ProductID from COMM_Products where ProductCode = 'DB11_C25'

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where ProductID = @newSQL and PriceListID = @newPricelist)
BEGIN
	INSERT INTO COMM_PriceModifierRules(BrandID, PriceListID, ProductID, PricingTypeID, Price, CustomModifier)
	VALUES(@BrandId, @newPricelist, @newSQL, 2, 0.00, @Modifier)
END

select @newSQL = ProductID from COMM_Products where ProductCode = 'DB12_C25'

IF NOT EXISTS(select 1 from COMM_PriceModifierRules where ProductID = @newSQL and PriceListID = @newPricelist)
BEGIN
	INSERT INTO COMM_PriceModifierRules(BrandID, PriceListID, ProductID, PricingTypeID, Price, CustomModifier)
	VALUES(@BrandId, @newPricelist, @newSQL, 2, 0.00, @Modifier)
END

GO
