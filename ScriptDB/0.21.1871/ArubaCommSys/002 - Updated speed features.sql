USE ArubaCommSys
GO

SET XACT_ABORT ON
GO


BEGIN TRANSACTION

INSERT INTO COMM_ProductFeatures (ProductId, ProductFeatureCode, [Name], [Value], UnitOfMeasurementID)
SELECT ProductID, 'FIBER_SPEED_DOWN_OPT_OF_FTTH_I1G_XGSPON', [Name], [Value], UnitOfMeasurementID FROM COMM_ProductFeatures WHERE ProductFeatureCode = 'FIBER_SPEED_DOWN_OPT_OF_FTTH_XGSPON'

UPDATE COMM_ProductFeatures SET ProductFeatureCode = 'FIBER_SPEED_DOWN_OPT_OF_FTTH_AB_XGSPON' WHERE ProductFeatureCode = 'FIBER_SPEED_DOWN_OPT_OF_FTTH_XGSPON'
UPDATE COMM_ProductFeatures SET ProductFeatureCode = 'FIBER_SPEED_UP_OPT_OF_FTTH_AB_XGSPON' WHERE ProductFeatureCode = 'FIBER_SPEED_UP_OPT_OF_FTTH_XGSPON'

INSERT INTO COMM_ProductFeatures (ProductId, ProductFeatureCode, [Name], [Value], UnitOfMeasurementID)
SELECT ProductID, 'FIBER_SPEED_UP_OPT_OF_FTTH_AB_XGSPON', [Name], [Value], UnitOfMeasurementID FROM COMM_ProductFeatures WHERE ProductFeatureCode = 'FIBER_SPEED_UP_OPT' AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022')

UPDATE COMM_ProductFeatures SET ProductFeatureCode = 'FIBER_SPEED_UP_OPT_OF_FTTH_AB' WHERE ProductFeatureCode = 'FIBER_SPEED_UP_OPT' AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022')

INSERT INTO COMM_ProductFeatures (ProductId, ProductFeatureCode, [Name], [Value], UnitOfMeasurementID)
SELECT ProductID, 'FIBER_SPEED_UP_OPT_OF_FTTH_AB_XGSPON', [Name], [Value], UnitOfMeasurementID FROM COMM_ProductFeatures WHERE ProductFeatureCode = 'FIBER_SPEED_UP_OPT' AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL')

UPDATE COMM_ProductFeatures SET ProductFeatureCode = 'FIBER_SPEED_UP_OPT_OF_FTTH_AB' WHERE ProductFeatureCode = 'FIBER_SPEED_UP_OPT' AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL')

COMMIT


IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL') AND ProductFeatureCode = 'FIBER_SPEED_UP_STD_OF_FTTH_I1G')
BEGIN
      INSERT INTO COMM_ProductFeatures (
            ProductID,
            ProductFeatureCode,
            [Name],
            [Value],
            UnitOfMeasurementID
      )
      VALUES (
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL'),
            'FIBER_SPEED_UP_STD_OF_FTTH_I1G',
            'Maximum standard upload speed description',
            '1000',
            30
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL') AND ProductFeatureCode = 'FIBER_SPEED_UP_STD_OF_FTTH_I1G_XGSPON')
BEGIN
      INSERT INTO COMM_ProductFeatures (
            ProductID,
            ProductFeatureCode,
            [Name],
            [Value],
            UnitOfMeasurementID
      )
      VALUES (
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL'),
            'FIBER_SPEED_UP_STD_OF_FTTH_I1G_XGSPON',
            'Maximum standard upload speed description',
            '1000',
            30
      )
END
