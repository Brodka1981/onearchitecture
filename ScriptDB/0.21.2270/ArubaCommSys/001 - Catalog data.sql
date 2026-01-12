USE [ArubaCommSys]
GO

SET XACT_ABORT ON
GO


BEGIN TRANSACTION

---------------------------------------------------------------------------------------------------
-- COMM_ProductFeatures
---------------------------------------------------------------------------------------------------

-- FIBER_ADDON_UPLOAD500

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_UPLOAD500') AND ProductFeatureCode = 'FIBER_SPEED_UP')
BEGIN
      INSERT INTO COMM_ProductFeatures (
            ProductID,
            ProductFeatureCode,
            [Name],
            [Value],
            UnitOfMeasurementID
      )
      VALUES (
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_UPLOAD500'),
            'FIBER_SPEED_UP',
            'Upload speed description',
            '500',
            30
      )
END


-- FIBER_ADDON_UPLOAD1000

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_UPLOAD1000') AND ProductFeatureCode = 'FIBER_SPEED_UP')
BEGIN
      INSERT INTO COMM_ProductFeatures (
            ProductID,
            ProductFeatureCode,
            [Name],
            [Value],
            UnitOfMeasurementID
      )
      VALUES (
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_UPLOAD1000'),
            'FIBER_SPEED_UP',
            'Upload speed description',
            '1000',
            30
      )
END


-- FIBER_ADDON_DOWNLOAD10G_UP2500

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD10G_UP2500') AND ProductFeatureCode = 'FIBER_SPEED_DOWN')
BEGIN
      INSERT INTO COMM_ProductFeatures (
            ProductID,
            ProductFeatureCode,
            [Name],
            [Value],
            UnitOfMeasurementID
      )
      VALUES (
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD10G_UP2500'),
            'FIBER_SPEED_DOWN',
            'Download speed description',
            '10000',
            30
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD10G_UP2500') AND ProductFeatureCode = 'FIBER_SPEED_UP')
BEGIN
      INSERT INTO COMM_ProductFeatures (
            ProductID,
            ProductFeatureCode,
            [Name],
            [Value],
            UnitOfMeasurementID
      )
      VALUES (
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD10G_UP2500'),
            'FIBER_SPEED_UP',
            'Upload speed description',
            '2500',
            30
      )
END


-- FIBER_ADDON_DOWNLOAD2500_UP1000

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000') AND ProductFeatureCode = 'FIBER_SPEED_DOWN')
BEGIN
      INSERT INTO COMM_ProductFeatures (
            ProductID,
            ProductFeatureCode,
            [Name],
            [Value],
            UnitOfMeasurementID
      )
      VALUES (
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000'),
            'FIBER_SPEED_DOWN',
            'Download speed description',
            '2500',
            30
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000') AND ProductFeatureCode = 'FIBER_SPEED_UP')
BEGIN
      INSERT INTO COMM_ProductFeatures (
            ProductID,
            ProductFeatureCode,
            [Name],
            [Value],
            UnitOfMeasurementID
      )
      VALUES (
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000'),
            'FIBER_SPEED_UP',
            'Upload speed description',
            '1000',
            30
      )
END


-- FIBER_ADDON_DOWNLOAD2500_UP1000_WHITEAREA

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000_WHITEAREA') AND ProductFeatureCode = 'FIBER_SPEED_DOWN')
BEGIN
      INSERT INTO COMM_ProductFeatures (
            ProductID,
            ProductFeatureCode,
            [Name],
            [Value],
            UnitOfMeasurementID
      )
      VALUES (
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000_WHITEAREA'),
            'FIBER_SPEED_DOWN',
            'Download speed description',
            '2500',
            30
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000_WHITEAREA') AND ProductFeatureCode = 'FIBER_SPEED_UP')
BEGIN
      INSERT INTO COMM_ProductFeatures (
            ProductID,
            ProductFeatureCode,
            [Name],
            [Value],
            UnitOfMeasurementID
      )
      VALUES (
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000_WHITEAREA'),
            'FIBER_SPEED_UP',
            'Upload speed description',
            '1000',
            30
      )
END


COMMIT
