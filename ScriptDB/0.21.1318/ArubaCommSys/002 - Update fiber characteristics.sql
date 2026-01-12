USE ArubaCommSys
GO

BEGIN TRANSACTION

DECLARE @featureCode VARCHAR(100) = 'FIBER_CHARACTERISTICS'
DECLARE @featureDesc VARCHAR(100) = 'Flags representing custom characteristicts of product'

DECLARE @stdCode VARCHAR(100) = 'FIBER_STD'
DECLARE @allInCode VARCHAR(100) = 'FIBER_ALLIN'
DECLARE @proCode VARCHAR(100) = 'FIBER_PRO'
DECLARE @miseCode VARCHAR(100) = 'FIBER_MISE'


DELETE FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL') AND ProductFeatureCode = 'SALES_AREA'


-- Fiber products (STD) 
IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022') AND ProductFeatureCode = @featureCode)
    INSERT INTO COMM_ProductFeatures(ProductID, ProductFeatureCode, [Value], [Name], UnitOfMeasurementID) VALUES ((SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022'), @featureCode, @stdCode, @featureDesc, 10)

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_WHITEAREA') AND ProductFeatureCode = @featureCode)
    INSERT INTO COMM_ProductFeatures(ProductID, ProductFeatureCode, [Value], [Name], UnitOfMeasurementID) VALUES ((SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_WHITEAREA'), @featureCode, @stdCode, @featureDesc, 10)

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC') AND ProductFeatureCode = @featureCode)
    INSERT INTO COMM_ProductFeatures(ProductID, ProductFeatureCode, [Value], [Name], UnitOfMeasurementID) VALUES ((SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC'), @featureCode, @stdCode, @featureDesc, 10)


-- Fiber products (ALL) 
IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL') AND ProductFeatureCode = @featureCode)
    INSERT INTO COMM_ProductFeatures(ProductID, ProductFeatureCode, [Value], [Name], UnitOfMeasurementID) VALUES ((SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL'), @featureCode, @allInCode, @featureDesc, 10)

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL_WHITEAREA') AND ProductFeatureCode = @featureCode)
    INSERT INTO COMM_ProductFeatures(ProductID, ProductFeatureCode, [Value], [Name], UnitOfMeasurementID) VALUES ((SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL_WHITEAREA'), @featureCode, @allInCode, @featureDesc, 10)

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_ALL') AND ProductFeatureCode = @featureCode)
    INSERT INTO COMM_ProductFeatures(ProductID, ProductFeatureCode, [Value], [Name], UnitOfMeasurementID) VALUES ((SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_ALL'), @featureCode, @allInCode, @featureDesc, 10)


-- Fiber products (PRO)
IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO') AND ProductFeatureCode = @featureCode)
    INSERT INTO COMM_ProductFeatures(ProductID, ProductFeatureCode, [Value], [Name], UnitOfMeasurementID) VALUES ((SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO'), @featureCode, @proCode, @featureDesc, 10)

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_PRO') AND ProductFeatureCode = @featureCode)
    INSERT INTO COMM_ProductFeatures(ProductID, ProductFeatureCode, [Value], [Name], UnitOfMeasurementID) VALUES ((SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_PRO'), @featureCode, @proCode, @featureDesc, 10)


-- Fiber products (MISE)
IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL') AND ProductFeatureCode = @featureCode)
    INSERT INTO COMM_ProductFeatures(ProductID, ProductFeatureCode, [Value], [Name], UnitOfMeasurementID) VALUES ((SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL'), @featureCode, @miseCode, @featureDesc, 10)

COMMIT
