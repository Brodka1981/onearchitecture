USE ArubaCommSys
GO

SET XACT_ABORT ON
GO

BEGIN TRANSACTION


DECLARE @UnitOfMeasurementID INT = (SELECT UnitOfMeasurementID FROM COMM_UnitsOfMeasurement WHERE Abbreviation = 'MBS')


-- ProductCode = FIBER_2022

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022') AND ProductFeatureCode = 'FIBER_SPEED_DOWN_STD')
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
            'FIBER_SPEED_DOWN_STD',
            'Maximum standard download speed description',
            '1000',
            @UnitOfMeasurementID
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022') AND ProductFeatureCode = 'FIBER_SPEED_DOWN_OPT')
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
            'FIBER_SPEED_DOWN_OPT',
            'Maximum available download speed description',
            '2500',
            @UnitOfMeasurementID
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022') AND ProductFeatureCode = 'FIBER_SPEED_UP_STD')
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
            'FIBER_SPEED_UP_STD',
            'Maximum standard upload speed description',
            '300',
            @UnitOfMeasurementID
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022') AND ProductFeatureCode = 'FIBER_SPEED_UP_OPT_OF')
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
            'FIBER_SPEED_UP_OPT_OF',
            'Maximum available upload speed description',
            '500',
            @UnitOfMeasurementID
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022') AND ProductFeatureCode = 'FIBER_SPEED_UP_OPT_FW')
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
            'FIBER_SPEED_UP_OPT_FW',
            'Maximum available upload speed description',
            '1000',
            @UnitOfMeasurementID
      )
END



-- ProductCode = FIBER_2022_WHITEAREA

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_WHITEAREA') AND ProductFeatureCode = 'FIBER_SPEED_DOWN_STD')
BEGIN
      INSERT INTO COMM_ProductFeatures (
            ProductID,
            ProductFeatureCode,
            [Name],
            [Value],
            UnitOfMeasurementID
      )
      VALUES (
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_WHITEAREA'),
            'FIBER_SPEED_DOWN_STD',
            'Maximum standard download speed description',
            '1000',
            @UnitOfMeasurementID
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_WHITEAREA') AND ProductFeatureCode = 'FIBER_SPEED_DOWN_OPT')
BEGIN
      INSERT INTO COMM_ProductFeatures (
            ProductID,
            ProductFeatureCode,
            [Name],
            [Value],
            UnitOfMeasurementID
      )
      VALUES (
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_WHITEAREA'),
            'FIBER_SPEED_DOWN_OPT',
            'Maximum available download speed description',
            '2500',
            @UnitOfMeasurementID
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_WHITEAREA') AND ProductFeatureCode = 'FIBER_SPEED_UP_STD')
BEGIN
      INSERT INTO COMM_ProductFeatures (
            ProductID,
            ProductFeatureCode,
            [Name],
            [Value],
            UnitOfMeasurementID
      )
      VALUES (
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_WHITEAREA'),
            'FIBER_SPEED_UP_STD',
            'Maximum standard upload speed description',
            '500',
            @UnitOfMeasurementID
      )
END



-- ProductCode = FIBER_2022_ALL

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL') AND ProductFeatureCode = 'FIBER_SPEED_DOWN_STD')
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
            'FIBER_SPEED_DOWN_STD',
            'Maximum standard download speed description',
            '1000',
            @UnitOfMeasurementID
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL') AND ProductFeatureCode = 'FIBER_SPEED_DOWN_OPT')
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
            'FIBER_SPEED_DOWN_OPT',
            'Maximum available download speed description',
            '2500',
            @UnitOfMeasurementID
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL') AND ProductFeatureCode = 'FIBER_SPEED_UP_STD')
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
            'FIBER_SPEED_UP_STD',
            'Maximum standard upload speed description',
            '300',
            @UnitOfMeasurementID
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL') AND ProductFeatureCode = 'FIBER_SPEED_UP_OPT_OF')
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
            'FIBER_SPEED_UP_OPT_OF',
            'Maximum available upload speed description',
            '500',
            @UnitOfMeasurementID
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL') AND ProductFeatureCode = 'FIBER_SPEED_UP_OPT_FW')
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
            'FIBER_SPEED_UP_OPT_FW',
            'Maximum available upload speed description',
            '1000',
            @UnitOfMeasurementID
      )
END



-- ProductCode = FIBER_2022_ALL_WHITEAREA

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL_WHITEAREA') AND ProductFeatureCode = 'FIBER_SPEED_DOWN_STD')
BEGIN
      INSERT INTO COMM_ProductFeatures (
            ProductID,
            ProductFeatureCode,
            [Name],
            [Value],
            UnitOfMeasurementID
      )
      VALUES (
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL_WHITEAREA'),
            'FIBER_SPEED_DOWN_STD',
            'Maximum standard download speed description',
            '1000',
            @UnitOfMeasurementID
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL_WHITEAREA') AND ProductFeatureCode = 'FIBER_SPEED_DOWN_OPT')
BEGIN
      INSERT INTO COMM_ProductFeatures (
            ProductID,
            ProductFeatureCode,
            [Name],
            [Value],
            UnitOfMeasurementID
      )
      VALUES (
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL_WHITEAREA'),
            'FIBER_SPEED_DOWN_OPT',
            'Maximum available download speed description',
            '2500',
            @UnitOfMeasurementID
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL_WHITEAREA') AND ProductFeatureCode = 'FIBER_SPEED_UP_STD')
BEGIN
      INSERT INTO COMM_ProductFeatures (
            ProductID,
            ProductFeatureCode,
            [Name],
            [Value],
            UnitOfMeasurementID
      )
      VALUES (
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_2022_ALL_WHITEAREA'),
            'FIBER_SPEED_UP_STD',
            'Maximum standard upload speed description',
            '500',
            @UnitOfMeasurementID
      )
END



-- ProductCode = FIBER_MISE_ALL

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL') AND ProductFeatureCode = 'FIBER_SPEED_DOWN_STD')
BEGIN
      INSERT INTO COMM_ProductFeatures (
            ProductID,
            ProductFeatureCode,
            [Name],
            [Value],
            UnitOfMeasurementID
      )
      VALUES (
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL'),
            'FIBER_SPEED_DOWN_STD',
            'Maximum standard download speed description',
            '1000',
            @UnitOfMeasurementID
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL') AND ProductFeatureCode = 'FIBER_SPEED_DOWN_OPT')
BEGIN
      INSERT INTO COMM_ProductFeatures (
            ProductID,
            ProductFeatureCode,
            [Name],
            [Value],
            UnitOfMeasurementID
      )
      VALUES (
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL'),
            'FIBER_SPEED_DOWN_OPT',
            'Maximum available download speed description',
            '2500',
            @UnitOfMeasurementID
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL') AND ProductFeatureCode = 'FIBER_SPEED_UP_STD_OF_AB')
BEGIN
      INSERT INTO COMM_ProductFeatures (
            ProductID,
            ProductFeatureCode,
            [Name],
            [Value],
            UnitOfMeasurementID
      )
      VALUES (
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL'),
            'FIBER_SPEED_UP_STD_OF_AB',
            'Maximum standard upload speed description',
            '300',
            @UnitOfMeasurementID
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL') AND ProductFeatureCode = 'FIBER_SPEED_UP_STD_OF_CD')
BEGIN
      INSERT INTO COMM_ProductFeatures (
            ProductID,
            ProductFeatureCode,
            [Name],
            [Value],
            UnitOfMeasurementID
      )
      VALUES (
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL'),
            'FIBER_SPEED_UP_STD_OF_CD',
            'Maximum standard upload speed description',
            '500',
            @UnitOfMeasurementID
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL') AND ProductFeatureCode = 'FIBER_SPEED_UP_STD_FW')
BEGIN
      INSERT INTO COMM_ProductFeatures (
            ProductID,
            ProductFeatureCode,
            [Name],
            [Value],
            UnitOfMeasurementID
      )
      VALUES (
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL'),
            'FIBER_SPEED_UP_STD_FW',
            'Maximum standard upload speed description',
            '300',
            @UnitOfMeasurementID
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL') AND ProductFeatureCode = 'FIBER_SPEED_UP_OPT_OF_AB')
BEGIN
      INSERT INTO COMM_ProductFeatures (
            ProductID,
            ProductFeatureCode,
            [Name],
            [Value],
            UnitOfMeasurementID
      )
      VALUES (
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL'),
            'FIBER_SPEED_UP_OPT_OF_AB',
            'Maximum available upload speed description',
            '500',
            @UnitOfMeasurementID
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL') AND ProductFeatureCode = 'FIBER_SPEED_UP_OPT_FW')
BEGIN
      INSERT INTO COMM_ProductFeatures (
            ProductID,
            ProductFeatureCode,
            [Name],
            [Value],
            UnitOfMeasurementID
      )
      VALUES (
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_ALL'),
            'FIBER_SPEED_UP_OPT_FW',
            'Maximum available upload speed description',
            '1000',
            @UnitOfMeasurementID
      )
END



-- ProductCode = FIBER_MISE_XL

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL') AND ProductFeatureCode = 'FIBER_SPEED_DOWN_STD')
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
            'FIBER_SPEED_DOWN_STD',
            'Maximum standard download speed description',
            '2500',
            @UnitOfMeasurementID
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL') AND ProductFeatureCode = 'FIBER_SPEED_UP_STD_OF')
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
            'FIBER_SPEED_UP_STD_OF',
            'Maximum standard upload speed description',
            '500',
            @UnitOfMeasurementID
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_MISE_XL') AND ProductFeatureCode = 'FIBER_SPEED_UP_STD_FW')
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
            'FIBER_SPEED_UP_STD_FW',
            'Maximum standard upload speed description',
            '1000',
            @UnitOfMeasurementID
      )
END



-- ProductCode = FIBER_PRO

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO') AND ProductFeatureCode = 'FIBER_SPEED_DOWN_STD')
BEGIN
      INSERT INTO COMM_ProductFeatures (
            ProductID,
            ProductFeatureCode,
            [Name],
            [Value],
            UnitOfMeasurementID
      )
      VALUES (
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO'),
            'FIBER_SPEED_DOWN_STD',
            'Maximum standard download speed description',
            '1000',
            @UnitOfMeasurementID
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO') AND ProductFeatureCode = 'FIBER_SPEED_DOWN_OPT')
BEGIN
      INSERT INTO COMM_ProductFeatures (
            ProductID,
            ProductFeatureCode,
            [Name],
            [Value],
            UnitOfMeasurementID
      )
      VALUES (
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO'),
            'FIBER_SPEED_DOWN_OPT',
            'Maximum available download speed description',
            '2500',
            @UnitOfMeasurementID
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO') AND ProductFeatureCode = 'FIBER_SPEED_UP_STD_OF_AB')
BEGIN
      INSERT INTO COMM_ProductFeatures (
            ProductID,
            ProductFeatureCode,
            [Name],
            [Value],
            UnitOfMeasurementID
      )
      VALUES (
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO'),
            'FIBER_SPEED_UP_STD_OF_AB',
            'Maximum standard upload speed description',
            '300',
            @UnitOfMeasurementID
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO') AND ProductFeatureCode = 'FIBER_SPEED_UP_STD_OF_CD')
BEGIN
      INSERT INTO COMM_ProductFeatures (
            ProductID,
            ProductFeatureCode,
            [Name],
            [Value],
            UnitOfMeasurementID
      )
      VALUES (
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO'),
            'FIBER_SPEED_UP_STD_OF_CD',
            'Maximum standard upload speed description',
            '500',
            @UnitOfMeasurementID
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO') AND ProductFeatureCode = 'FIBER_SPEED_UP_STD_FW')
BEGIN
      INSERT INTO COMM_ProductFeatures (
            ProductID,
            ProductFeatureCode,
            [Name],
            [Value],
            UnitOfMeasurementID
      )
      VALUES (
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO'),
            'FIBER_SPEED_UP_STD_FW',
            'Maximum standard upload speed description',
            '300',
            @UnitOfMeasurementID
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO') AND ProductFeatureCode = 'FIBER_SPEED_UP_OPT_OF_AB')
BEGIN
      INSERT INTO COMM_ProductFeatures (
            ProductID,
            ProductFeatureCode,
            [Name],
            [Value],
            UnitOfMeasurementID
      )
      VALUES (
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO'),
            'FIBER_SPEED_UP_OPT_OF_AB',
            'Maximum available upload speed description',
            '500',
            @UnitOfMeasurementID
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO') AND ProductFeatureCode = 'FIBER_SPEED_UP_OPT_FW')
BEGIN
      INSERT INTO COMM_ProductFeatures (
            ProductID,
            ProductFeatureCode,
            [Name],
            [Value],
            UnitOfMeasurementID
      )
      VALUES (
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PRO'),
            'FIBER_SPEED_UP_OPT_FW',
            'Maximum available upload speed description',
            '1000',
            @UnitOfMeasurementID
      )
END



-- ProductCode = FIBER_FTTC

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC') AND ProductFeatureCode = 'FIBER_SPEED_DOWN_STD_FW_FTTS_VDSL')
BEGIN
      INSERT INTO COMM_ProductFeatures (
            ProductID,
            ProductFeatureCode,
            [Name],
            [Value],
            UnitOfMeasurementID
      )
      VALUES (
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC'),
            'FIBER_SPEED_DOWN_STD_FW_FTTS_VDSL',
            'Maximum standard download speed description',
            '100',
            @UnitOfMeasurementID
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC') AND ProductFeatureCode = 'FIBER_SPEED_DOWN_STD_FW_FTTS_EVDSL')
BEGIN
      INSERT INTO COMM_ProductFeatures (
            ProductID,
            ProductFeatureCode,
            [Name],
            [Value],
            UnitOfMeasurementID
      )
      VALUES (
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC'),
            'FIBER_SPEED_DOWN_STD_FW_FTTS_EVDSL',
            'Maximum standard download speed description',
            '200',
            @UnitOfMeasurementID
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC') AND ProductFeatureCode = 'FIBER_SPEED_DOWN_STD_FW_VULA_VDSL')
BEGIN
      INSERT INTO COMM_ProductFeatures (
            ProductID,
            ProductFeatureCode,
            [Name],
            [Value],
            UnitOfMeasurementID
      )
      VALUES (
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC'),
            'FIBER_SPEED_DOWN_STD_FW_VULA_VDSL',
            'Maximum standard download speed description',
            '100',
            @UnitOfMeasurementID
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC') AND ProductFeatureCode = 'FIBER_SPEED_DOWN_STD_FW_VULA_EVDSL')
BEGIN
      INSERT INTO COMM_ProductFeatures (
            ProductID,
            ProductFeatureCode,
            [Name],
            [Value],
            UnitOfMeasurementID
      )
      VALUES (
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC'),
            'FIBER_SPEED_DOWN_STD_FW_VULA_EVDSL',
            'Maximum standard download speed description',
            '200',
            @UnitOfMeasurementID
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC') AND ProductFeatureCode = 'FIBER_SPEED_UP_STD_FW_FTTS_VDSL')
BEGIN
      INSERT INTO COMM_ProductFeatures (
            ProductID,
            ProductFeatureCode,
            [Name],
            [Value],
            UnitOfMeasurementID
      )
      VALUES (
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC'),
            'FIBER_SPEED_UP_STD_FW_FTTS_VDSL',
            'Maximum standard upload speed description',
            '30',
            @UnitOfMeasurementID
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC') AND ProductFeatureCode = 'FIBER_SPEED_UP_STD_FW_FTTS_EVDSL')
BEGIN
      INSERT INTO COMM_ProductFeatures (
            ProductID,
            ProductFeatureCode,
            [Name],
            [Value],
            UnitOfMeasurementID
      )
      VALUES (
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC'),
            'FIBER_SPEED_UP_STD_FW_FTTS_EVDSL',
            'Maximum standard upload speed description',
            '30',
            @UnitOfMeasurementID
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC') AND ProductFeatureCode = 'FIBER_SPEED_UP_STD_FW_VULA_VDSL')
BEGIN
      INSERT INTO COMM_ProductFeatures (
            ProductID,
            ProductFeatureCode,
            [Name],
            [Value],
            UnitOfMeasurementID
      )
      VALUES (
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC'),
            'FIBER_SPEED_UP_STD_FW_VULA_VDSL',
            'Maximum standard upload speed description',
            '20',
            @UnitOfMeasurementID
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC') AND ProductFeatureCode = 'FIBER_SPEED_UP_STD_FW_VULA_EVDSL')
BEGIN
      INSERT INTO COMM_ProductFeatures (
            ProductID,
            ProductFeatureCode,
            [Name],
            [Value],
            UnitOfMeasurementID
      )
      VALUES (
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC'),
            'FIBER_SPEED_UP_STD_FW_VULA_EVDSL',
            'Maximum standard upload speed description',
            '20',
            @UnitOfMeasurementID
      )
END



-- ProductCode = FIBER_FTTC_ALL

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_ALL') AND ProductFeatureCode = 'FIBER_SPEED_DOWN_STD_FW_FTTS_VDSL')
BEGIN
      INSERT INTO COMM_ProductFeatures (
            ProductID,
            ProductFeatureCode,
            [Name],
            [Value],
            UnitOfMeasurementID
      )
      VALUES (
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_ALL'),
            'FIBER_SPEED_DOWN_STD_FW_FTTS_VDSL',
            'Maximum standard download speed description',
            '100',
            @UnitOfMeasurementID
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_ALL') AND ProductFeatureCode = 'FIBER_SPEED_DOWN_STD_FW_FTTS_EVDSL')
BEGIN
      INSERT INTO COMM_ProductFeatures (
            ProductID,
            ProductFeatureCode,
            [Name],
            [Value],
            UnitOfMeasurementID
      )
      VALUES (
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_ALL'),
            'FIBER_SPEED_DOWN_STD_FW_FTTS_EVDSL',
            'Maximum standard download speed description',
            '200',
            @UnitOfMeasurementID
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_ALL') AND ProductFeatureCode = 'FIBER_SPEED_DOWN_STD_FW_VULA_VDSL')
BEGIN
      INSERT INTO COMM_ProductFeatures (
            ProductID,
            ProductFeatureCode,
            [Name],
            [Value],
            UnitOfMeasurementID
      )
      VALUES (
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_ALL'),
            'FIBER_SPEED_DOWN_STD_FW_VULA_VDSL',
            'Maximum standard download speed description',
            '100',
            @UnitOfMeasurementID
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_ALL') AND ProductFeatureCode = 'FIBER_SPEED_DOWN_STD_FW_VULA_EVDSL')
BEGIN
      INSERT INTO COMM_ProductFeatures (
            ProductID,
            ProductFeatureCode,
            [Name],
            [Value],
            UnitOfMeasurementID
      )
      VALUES (
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_ALL'),
            'FIBER_SPEED_DOWN_STD_FW_VULA_EVDSL',
            'Maximum standard download speed description',
            '200',
            @UnitOfMeasurementID
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_ALL') AND ProductFeatureCode = 'FIBER_SPEED_UP_STD_FW_FTTS_VDSL')
BEGIN
      INSERT INTO COMM_ProductFeatures (
            ProductID,
            ProductFeatureCode,
            [Name],
            [Value],
            UnitOfMeasurementID
      )
      VALUES (
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_ALL'),
            'FIBER_SPEED_UP_STD_FW_FTTS_VDSL',
            'Maximum standard upload speed description',
            '30',
            @UnitOfMeasurementID
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_ALL') AND ProductFeatureCode = 'FIBER_SPEED_UP_STD_FW_FTTS_EVDSL')
BEGIN
      INSERT INTO COMM_ProductFeatures (
            ProductID,
            ProductFeatureCode,
            [Name],
            [Value],
            UnitOfMeasurementID
      )
      VALUES (
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_ALL'),
            'FIBER_SPEED_UP_STD_FW_FTTS_EVDSL',
            'Maximum standard upload speed description',
            '30',
            @UnitOfMeasurementID
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_ALL') AND ProductFeatureCode = 'FIBER_SPEED_UP_STD_FW_VULA_VDSL')
BEGIN
      INSERT INTO COMM_ProductFeatures (
            ProductID,
            ProductFeatureCode,
            [Name],
            [Value],
            UnitOfMeasurementID
      )
      VALUES (
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_ALL'),
            'FIBER_SPEED_UP_STD_FW_VULA_VDSL',
            'Maximum standard upload speed description',
            '20',
            @UnitOfMeasurementID
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_ALL') AND ProductFeatureCode = 'FIBER_SPEED_UP_STD_FW_VULA_EVDSL')
BEGIN
      INSERT INTO COMM_ProductFeatures (
            ProductID,
            ProductFeatureCode,
            [Name],
            [Value],
            UnitOfMeasurementID
      )
      VALUES (
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_ALL'),
            'FIBER_SPEED_UP_STD_FW_VULA_EVDSL',
            'Maximum standard upload speed description',
            '20',
            @UnitOfMeasurementID
      )
END



-- ProductCode = FIBER_FTTC_PRO

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_PRO') AND ProductFeatureCode = 'FIBER_SPEED_DOWN_STD_FW_FTTS_VDSL')
BEGIN
      INSERT INTO COMM_ProductFeatures (
            ProductID,
            ProductFeatureCode,
            [Name],
            [Value],
            UnitOfMeasurementID
      )
      VALUES (
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_PRO'),
            'FIBER_SPEED_DOWN_STD_FW_FTTS_VDSL',
            'Maximum standard download speed description',
            '100',
            @UnitOfMeasurementID
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_PRO') AND ProductFeatureCode = 'FIBER_SPEED_DOWN_STD_FW_FTTS_EVDSL')
BEGIN
      INSERT INTO COMM_ProductFeatures (
            ProductID,
            ProductFeatureCode,
            [Name],
            [Value],
            UnitOfMeasurementID
      )
      VALUES (
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_PRO'),
            'FIBER_SPEED_DOWN_STD_FW_FTTS_EVDSL',
            'Maximum standard download speed description',
            '200',
            @UnitOfMeasurementID
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_PRO') AND ProductFeatureCode = 'FIBER_SPEED_DOWN_STD_FW_VULA_VDSL')
BEGIN
      INSERT INTO COMM_ProductFeatures (
            ProductID,
            ProductFeatureCode,
            [Name],
            [Value],
            UnitOfMeasurementID
      )
      VALUES (
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_PRO'),
            'FIBER_SPEED_DOWN_STD_FW_VULA_VDSL',
            'Maximum standard download speed description',
            '100',
            @UnitOfMeasurementID
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_PRO') AND ProductFeatureCode = 'FIBER_SPEED_DOWN_STD_FW_VULA_EVDSL')
BEGIN
      INSERT INTO COMM_ProductFeatures (
            ProductID,
            ProductFeatureCode,
            [Name],
            [Value],
            UnitOfMeasurementID
      )
      VALUES (
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_PRO'),
            'FIBER_SPEED_DOWN_STD_FW_VULA_EVDSL',
            'Maximum standard download speed description',
            '200',
            @UnitOfMeasurementID
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_PRO') AND ProductFeatureCode = 'FIBER_SPEED_UP_STD_FW_FTTS_VDSL')
BEGIN
      INSERT INTO COMM_ProductFeatures (
            ProductID,
            ProductFeatureCode,
            [Name],
            [Value],
            UnitOfMeasurementID
      )
      VALUES (
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_PRO'),
            'FIBER_SPEED_UP_STD_FW_FTTS_VDSL',
            'Maximum standard upload speed description',
            '30',
            @UnitOfMeasurementID
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_PRO') AND ProductFeatureCode = 'FIBER_SPEED_UP_STD_FW_FTTS_EVDSL')
BEGIN
      INSERT INTO COMM_ProductFeatures (
            ProductID,
            ProductFeatureCode,
            [Name],
            [Value],
            UnitOfMeasurementID
      )
      VALUES (
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_PRO'),
            'FIBER_SPEED_UP_STD_FW_FTTS_EVDSL',
            'Maximum standard upload speed description',
            '30',
            @UnitOfMeasurementID
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_PRO') AND ProductFeatureCode = 'FIBER_SPEED_UP_STD_FW_VULA_VDSL')
BEGIN
      INSERT INTO COMM_ProductFeatures (
            ProductID,
            ProductFeatureCode,
            [Name],
            [Value],
            UnitOfMeasurementID
      )
      VALUES (
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_PRO'),
            'FIBER_SPEED_UP_STD_FW_VULA_VDSL',
            'Maximum standard upload speed description',
            '20',
            @UnitOfMeasurementID
      )
END

IF NOT EXISTS (SELECT 1 FROM COMM_ProductFeatures WHERE ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_PRO') AND ProductFeatureCode = 'FIBER_SPEED_UP_STD_FW_VULA_EVDSL')
BEGIN
      INSERT INTO COMM_ProductFeatures (
            ProductID,
            ProductFeatureCode,
            [Name],
            [Value],
            UnitOfMeasurementID
      )
      VALUES (
            (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_FTTC_PRO'),
            'FIBER_SPEED_UP_STD_FW_VULA_EVDSL',
            'Maximum standard upload speed description',
            '20',
            @UnitOfMeasurementID
      )
END


COMMIT