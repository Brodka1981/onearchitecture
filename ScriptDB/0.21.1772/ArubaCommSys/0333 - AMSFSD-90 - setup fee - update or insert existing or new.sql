
DECLARE @now date = CAST(CONVERT(VARCHAR,GETUTCDATE(),102) AS DATETIME)
DECLARE @BrandId INT = (SELECT BrandId FROM COMM_Brands WHERE BrandCode = 'ARUBA')
DECLARE @PricelistId INT = (select PriceListID from COMM_PriceLists where PriceListCode = 'DCSERVICE_22D')
DECLARE @PricingTypeID INT = 2 
DECLARE @ProductDiscountId int = (select ProductId from COMM_Products where ProductCode = 'COSTO_ATTIVAZIONE_DCSERVICE')
DECLARE @DiscountCode VARCHAR(50) 
DECLARE @Description  VARCHAR(250) 
DECLARE @ProductId INT 
DECLARE @Discount decimal(18,2)
DECLARE @FromDuration INT = 1
DECLARE @ToDuration INT = 5


print '------------------------------------------------------'
print 'creating temp table'
print '------------------------------------------------------'

DECLARE @TblSetupFeeDiscount TABLE (
	TDiscountCode varchar(50), 
	TDescription nvarchar(250), 
	TProductId int,
	TDiscount decimal(18,2)
	)

	INSERT INTO @TblSetupFeeDiscount
	VALUES 	
		('SETUPFEE_PRI101_22D', 	'Costo di attivazione "Setup Fee" per PROFESSIONAL  PR - I101', 	(select ProductID from COMM_Products where ProductCode = 'PRI101_22D') ,   -99.90 ),
		('SETUPFEE_PRI102_22D', 	'Costo di attivazione "Setup Fee" per PROFESSIONAL  PR - I102', 	(select ProductID from COMM_Products where ProductCode = 'PRI102_22D') ,   -99.90 ),		
		('SETUPFEE_PRA1031_22D', 	'Costo di attivazione "Setup Fee" per PROFESSIONAL  PR - A103.1', 	(select ProductID from COMM_Products where ProductCode = 'PRA1031_22D') ,   -99.90 ),
		('SETUPFEE_PRA1032_22D', 	'Costo di attivazione "Setup Fee" per PROFESSIONAL  PR - A103.2', 	(select ProductID from COMM_Products where ProductCode = 'PRA1032_22D') ,   -99.90 ),
		('SETUPFEE_STI101_22D', 	'Costo di attivazione "Setup Fee" per STORAGE  ST - I101', 			(select ProductID from COMM_Products where ProductCode = 'STI101_22D') ,   -44.90 ),
		('SETUPFEE_STI102_22D', 	'Costo di attivazione "Setup Fee" per STORAGE  ST - I102', 			(select ProductID from COMM_Products where ProductCode = 'STI102_22D') ,   -99.90 ),
		('SETUPFEE_AVI101_22D', 	'Costo di attivazione "Setup Fee" per ADVANCED  AV - I101', 		(select ProductID from COMM_Products where ProductCode = 'AVI101_22D') ,   -44.90 ),
		('SETUPFEE_AVI102_22D', 	'Costo di attivazione "Setup Fee" per ADVANCED  AV - I102', 		(select ProductID from COMM_Products where ProductCode = 'AVI102_22D') ,   -44.90 ),
		('SETUPFEE_AVI103_22D', 	'Costo di attivazione "Setup Fee" per ADVANCED  AV - I103', 		(select ProductID from COMM_Products where ProductCode = 'AVI103_22D') ,   -99.90 ),
		('SETUPFEE_AVI104_22D', 	'Costo di attivazione "Setup Fee" per ADVANCED  AV - I104', 		(select ProductID from COMM_Products where ProductCode = 'AVI104_22D') ,   -44.90 ),
		('SETUPFEE_AVA105_22D', 	'Costo di attivazione "Setup Fee" per ADVANCED  AV - I105', 		(select ProductID from COMM_Products where ProductCode = 'AVA105_22D') ,   -44.90 ),
		('SETUPFEE_AVA106_22D', 	'Costo di attivazione "Setup Fee" per ADVANCED  AV - I106', 		(select ProductID from COMM_Products where ProductCode = 'AVA106_22D') ,   -44.90 ),
		('SETUPFEE_AVA107_22D', 	'Costo di attivazione "Setup Fee" per ADVANCED  AV - I107', 		(select ProductID from COMM_Products where ProductCode = 'AVA107_22D') ,   -99.90 ),
		('SETUPFEE_AVI1021_22D', 	'Costo di attivazione "Setup Fee" per ADVANCED  AV - I102.1', 		(select ProductID from COMM_Products where ProductCode = 'AVI1021_22D') ,   -44.90 ),
		('SETUPFEE_AVA1061_22D', 	'Costo di attivazione "Setup Fee" per ADVANCED  AV - A106.1', 		(select ProductID from COMM_Products where ProductCode = 'AVA1061_22D') ,   -44.90 ),
		('SETUPFEE_AVA1071_22D', 	'Costo di attivazione "Setup Fee" per ADVANCED  AV - A107.1', 		(select ProductID from COMM_Products where ProductCode = 'AVA1071_22D') ,   -99.90 ),
		('SETUPFEE_PRI1021_22D', 	'Costo di attivazione "Setup Fee" per PROFESSIONAL  PR - I102.1', 	(select ProductID from COMM_Products where ProductCode = 'PRI1021_22D') ,   -99.90 ),
		('SETUPFEE_PRA1033_22D', 	'Costo di attivazione "Setup Fee" per PROFESSIONAL  PR - A103.3', 	(select ProductID from COMM_Products where ProductCode = 'PRA1033_22D') ,   -99.90 ),
		('SETUPFEE_STI1021_22D', 	'Costo di attivazione "Setup Fee" per STORAGE  ST - I102.1', 		(select ProductID from COMM_Products where ProductCode = 'STI1021_22D') ,   -99.90 )


BEGIN TRANSACTION

print '------------------------------------------------------'
print 'updating existing discount rows'
print '------------------------------------------------------'


UPDATE COMM_Discounts SET ValidityBeginUtc = @now, Discount = A.TDiscount 
FROM (SELECT TDiscountCode, TDiscount FROM @TblSetupFeeDiscount) A
WHERE DiscountCode = A.TDiscountCode and PriceListID = @PricelistId and BrandId = @BrandId


print '------------------------------------------------------'
print 'inserting new discount rows'
print '------------------------------------------------------'


INSERT INTO COMM_Discounts (
            DiscountCode,
            DiscountDescription,
            BrandID,
            PriceListID,
            ProductID,
            PricingTypeID,
			FromDuration,
			ToDuration,
            Discount,
            BehaviourType,
            ProductIdDiscount,
            ApplyDuration,
            ApplyQuantity,
            ValidityBeginUtc
            )
SELECT A.TDiscountCode, A.TDescription, @BrandId, @PricelistId, A.TProductId, @PricingTypeID, @FromDuration, @ToDuration, A.TDiscount, 1, @ProductDiscountId, 1, 1, @now 
FROM @TblSetupFeeDiscount A
WHERE NOT EXISTS (SELECT 1 FROM COMM_Discounts WHERE DiscountCode = A.TDiscountCode and PriceListID = @PricelistId)


COMMIT






