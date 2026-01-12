USE ArubaCommSys
GO

SET XACT_ABORT ON
GO

BEGIN TRANSACTION


-- ProductFeatureCode = FIBER_PROVIDER

DELETE FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000') AND ProductFeatureCode = 'FIBER_PROVIDER'


-- ProductFeatureCode = FIBER_TECHNOLOGY_VARIANT_CLUSTERED

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD2500_UP1000') AND ProductFeatureCode = 'FIBER_TECHNOLOGY_VARIANT_CLUSTERED')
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
            'FIBER_TECHNOLOGY_VARIANT_CLUSTERED',
            'Cluster technology variant for which product is available',
            'FW_FTTH;OF_FTTH_I1G;OF_FTTH_I1G_XGSPON',
            10
      )
END


-- ProductFeatureCode = FIBER_CLUSTERAREA

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022') AND ProductFeatureCode = 'FIBER_CLUSTERAREA')
BEGIN
      INSERT INTO COMM_ProductFeatures (
            ProductID,
            ProductFeatureCode,
            [Name],
            [Value],
            UnitOfMeasurementID
      )
      VALUES (
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022'),
            'FIBER_CLUSTERAREA',
            'Cluster area for which service is available',
            'AB;I1G',
            10
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL') AND ProductFeatureCode = 'FIBER_CLUSTERAREA')
BEGIN
      INSERT INTO COMM_ProductFeatures (
            ProductID,
            ProductFeatureCode,
            [Name],
            [Value],
            UnitOfMeasurementID
      )
      VALUES (
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL'),
            'FIBER_CLUSTERAREA',
            'Cluster area for which service is available',
            'AB;I1G',
            10
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_ADB_AX3600') AND ProductFeatureCode = 'FIBER_CLUSTERAREA')
BEGIN
      INSERT INTO COMM_ProductFeatures (
            ProductID,
            ProductFeatureCode,
            [Name],
            [Value],
            UnitOfMeasurementID
      )
      VALUES (
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ROUTER_ADB_AX3600'),
            'FIBER_CLUSTERAREA',
            'Cluster area for which service is available',
            'AB;I1G',
            10
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_ADDON_DOWNLOAD10G_UP2500') AND ProductFeatureCode = 'FIBER_CLUSTERAREA')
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
            'FIBER_CLUSTERAREA',
            'Cluster area for which service is available',
            'AB;I1G',
            10
      )
END

COMMIT