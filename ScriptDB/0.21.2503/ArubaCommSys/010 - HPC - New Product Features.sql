Use ArubaCommSys
GO

DECLARE @Server int

Insert into COMM_ProductFeatures(ProductID, ProductFeatureCode, Name, Value, UnitOfMeasurementID)
SELECT P.ProductID, 'MIN_QTY_BUNDLE_HPC', 'Qta minima per bundle', '4', 10 From COMM_Products P where P.ProductCode in(
		'HPCPRA1041_22D'
		,'HPCPRA1051_22D'
		,'HPCAIA1101_22D'
		,'HPCPRI202_22D'
		)
And NOT Exists (select 1 from COMM_ProductFeatures where ProductID = P.ProductID and ProductFeatureCode = 'MIN_QTY_BUNDLE_HPC')

Insert into COMM_ProductFeatures(ProductID, ProductFeatureCode, Name, Value, UnitOfMeasurementID)
SELECT P.ProductID, 'MAX_QTY_BUNDLE_HPC', 'Qta massima per bundle', '30', 10 From COMM_Products P where P.ProductCode in(
		'HPCPRA1041_22D'
		,'HPCPRA1051_22D'
		,'HPCAIA1101_22D'
		,'HPCPRI202_22D'
		)
And NOT Exists (select 1 from COMM_ProductFeatures where ProductID = P.ProductID and ProductFeatureCode = 'MAX_QTY_BUNDLE_HPC')

Insert into COMM_ProductFeatures(ProductID, ProductFeatureCode, Name, Value, UnitOfMeasurementID)
SELECT P.ProductID, 'MIN_QTY_BUNDLE_HPC', 'Qta minima per bundle', '1', 10 From COMM_Products P where P.ProductCode in(
		'FW7_22D'
		)
And NOT Exists (select 1 from COMM_ProductFeatures where ProductID = P.ProductID and ProductFeatureCode = 'MIN_QTY_BUNDLE_HPC')

Insert into COMM_ProductFeatures(ProductID, ProductFeatureCode, Name, Value, UnitOfMeasurementID)
SELECT P.ProductID, 'MAX_QTY_BUNDLE_HPC', 'Qta massima per bundle', '1', 10 From COMM_Products P where P.ProductCode in(
		'FW7_22D'
		)
And NOT Exists (select 1 from COMM_ProductFeatures where ProductID = P.ProductID and ProductFeatureCode = 'MAX_QTY_BUNDLE_HPC')

Insert into COMM_ProductFeatures(ProductID, ProductFeatureCode, Name, Value, UnitOfMeasurementID)
SELECT P.ProductID, 'MIN_QTY_BUNDLE_HPC', 'Qta minima per bundle', '1', 10 From COMM_Products P where P.ProductCode in(
		'HPCINFRA_22D'
		)
And NOT Exists (select 1 from COMM_ProductFeatures where ProductID = P.ProductID and ProductFeatureCode = 'MIN_QTY_BUNDLE_HPC')

Insert into COMM_ProductFeatures(ProductID, ProductFeatureCode, Name, Value, UnitOfMeasurementID)
SELECT P.ProductID, 'MAX_QTY_BUNDLE_HPC', 'Qta massima per bundle', '1', 10 From COMM_Products P where P.ProductCode in(
		'HPCINFRA_22D'
		)
And NOT Exists (select 1 from COMM_ProductFeatures where ProductID = P.ProductID and ProductFeatureCode = 'MAX_QTY_BUNDLE_HPC')

GO

