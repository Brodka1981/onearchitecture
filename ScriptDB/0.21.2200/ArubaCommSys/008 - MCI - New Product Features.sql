Use ArubaCommSys
GO

DECLARE @Server int

Insert into COMM_ProductFeatures(ProductID, ProductFeatureCode, Name, Value, UnitOfMeasurementID)
SELECT P.ProductID, 'DISABLE_OS_DISK', 'Flag di disabilitazione scelta disco di installazione OS', 'true', 10 From COMM_Products P where P.ProductCode in(
		'MCIPRA104_22D'
		,'MCIPRA105_22D'
		,'MCIPRA10316C_22D'
		,'MCIAIA110_22D'
		)
And NOT Exists (select 1 from COMM_ProductFeatures where ProductID = P.ProductID and ProductFeatureCode = 'DISABLE_OS_DISK')


Insert into COMM_ProductFeatures(ProductID, ProductFeatureCode, Name, Value, UnitOfMeasurementID)
SELECT P.ProductID, 'DISABLE_RAID', 'Flag di disabilitazione RAID', 'true', 10 From COMM_Products P where P.ProductCode in(
		'MCIPRA104_22D'
		,'MCIPRA105_22D'
		,'MCIPRA10316C_22D'
		,'MCIAIA110_22D'
		)
And NOT Exists (select 1 from COMM_ProductFeatures where ProductID = P.ProductID and ProductFeatureCode = 'DISABLE_RAID')

Insert into COMM_ProductFeatures(ProductID, ProductFeatureCode, Name, Value, UnitOfMeasurementID)
SELECT P.ProductID, 'MIN_QTY_BUNDLE_MCI', 'Qta minima per bundle', '3', 10 From COMM_Products P where P.ProductCode in(
		'MCIPRA104_22D'
		,'MCIPRA105_22D'
		,'MCIPRA10316C_22D'
		,'MCIAIA110_22D'
		)
And NOT Exists (select 1 from COMM_ProductFeatures where ProductID = P.ProductID and ProductFeatureCode = 'MIN_QTY_BUNDLE_MCI')

Insert into COMM_ProductFeatures(ProductID, ProductFeatureCode, Name, Value, UnitOfMeasurementID)
SELECT P.ProductID, 'MAX_QTY_BUNDLE_MCI', 'Qta massima per bundle', '5', 10 From COMM_Products P where P.ProductCode in(
		'MCIPRA104_22D'
		,'MCIPRA105_22D'
		,'MCIPRA10316C_22D'
		,'MCIAIA110_22D'
		)
And NOT Exists (select 1 from COMM_ProductFeatures where ProductID = P.ProductID and ProductFeatureCode = 'MAX_QTY_BUNDLE_MCI')

Insert into COMM_ProductFeatures(ProductID, ProductFeatureCode, Name, Value, UnitOfMeasurementID)
SELECT P.ProductID, 'MIN_QTY_BUNDLE_MCI', 'Qta minima per bundle', '1', 10 From COMM_Products P where P.ProductCode in(
		'FW3_22D'
		,'FW4_22D'
		,'FW5_22D'
		,'FW6_22D'
		)
And NOT Exists (select 1 from COMM_ProductFeatures where ProductID = P.ProductID and ProductFeatureCode = 'MIN_QTY_BUNDLE_MCI')

Insert into COMM_ProductFeatures(ProductID, ProductFeatureCode, Name, Value, UnitOfMeasurementID)
SELECT P.ProductID, 'MAX_QTY_BUNDLE_MCI', 'Qta massima per bundle', '1', 10 From COMM_Products P where P.ProductCode in(
		'FW3_22D'
		,'FW4_22D'
		,'FW5_22D'
		,'FW6_22D'
		)
And NOT Exists (select 1 from COMM_ProductFeatures where ProductID = P.ProductID and ProductFeatureCode = 'MAX_QTY_BUNDLE_MCI')


Insert into COMM_ProductFeatures(ProductID, ProductFeatureCode, Name, Value, UnitOfMeasurementID)
SELECT P.ProductID, 'FIXED_MODE', 'Modalita fissa per Firewall', 'NAT', 10 From COMM_Products P where P.ProductCode in(
		'FW3_22D'
		,'FW4_22D'
		,'FW5_22D'
		,'FW6_22D'
		)
And NOT Exists (select 1 from COMM_ProductFeatures where ProductID = P.ProductID and ProductFeatureCode = 'FIXED_MODE')

Select @Server = ProductId from COMM_Products where ProductCode = 'MCIPRA104_22D'

IF NOT EXISTS (select 1 from COMM_ProductFeatures where ProductID = @Server and ProductFeatureCode = 'RECOMMENDED_RAM')
BEGIN
	Insert into COMM_ProductFeatures(ProductID, ProductFeatureCode, Name, Value, UnitOfMeasurementID) VALUES
	(@Server, 'RECOMMENDED_RAM', 'RAM Consigliata', 'MR34_22D', 10)
END

Select @Server = ProductId from COMM_Products where ProductCode = 'MCIPRA105_22D'

IF NOT EXISTS (select 1 from COMM_ProductFeatures where ProductID = @Server and ProductFeatureCode = 'RECOMMENDED_RAM')
BEGIN
	Insert into COMM_ProductFeatures(ProductID, ProductFeatureCode, Name, Value, UnitOfMeasurementID) VALUES
	(@Server, 'RECOMMENDED_RAM', 'RAM Consigliata', 'MR44_22D', 10)
END

Select @Server = ProductId from COMM_Products where ProductCode = 'MCIPRA10316C_22D'

IF NOT EXISTS (select 1 from COMM_ProductFeatures where ProductID = @Server and ProductFeatureCode = 'RECOMMENDED_RAM')
BEGIN
	Insert into COMM_ProductFeatures(ProductID, ProductFeatureCode, Name, Value, UnitOfMeasurementID) VALUES
	(@Server, 'RECOMMENDED_RAM', 'RAM Consigliata', 'MR47_22D', 10)
END

Select @Server = ProductId from COMM_Products where ProductCode = 'MCIAIA110_22D'

IF NOT EXISTS (select 1 from COMM_ProductFeatures where ProductID = @Server and ProductFeatureCode = 'RECOMMENDED_RAM')
BEGIN
	Insert into COMM_ProductFeatures(ProductID, ProductFeatureCode, Name, Value, UnitOfMeasurementID) VALUES
	(@Server, 'RECOMMENDED_RAM', 'RAM Consigliata', 'MR44_22D', 10)
END

GO

