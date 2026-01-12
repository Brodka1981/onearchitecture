USE [ArubaCommSys]
GO


SET XACT_ABORT ON
GO

BEGIN TRANSACTION


---------------------------------------------------------------------------------------------------
-- COMM_Products
---------------------------------------------------------------------------------------------------

IF NOT EXISTS (SELECT 1 FROM COMM_Products WHERE ProductCode = 'FIBER_PACPAL')
BEGIN

    INSERT INTO COMM_Products (
        ProductCode,
        [Name],
        VatRateID,
        SellerSubjectID,
        ProductCategoryID,
        DisplayName
    )
    VALUES (
        'FIBER_PACPAL',
        'Fibra Connessione PAC/PAL',
        1,
        (SELECT SubjectId FROM CUST_Subjects WHERE SubjectCode = 'ARUBA'),
        (SELECT ProductCategoryId FROM COMM_ProductCategories WHERE ProductCategoryCode = 'FIBER'),
        'Fibra Connessione PAC/PAL'
    )

END


---------------------------------------------------------------------------------------------------
-- COMM_ProductTechnorailSingleMappings
---------------------------------------------------------------------------------------------------

IF NOT EXISTS (SELECT 1 FROM COMM_ProductTechnorailSingleMappings WHERE MappingTypeID = 1 AND ProductID = (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PACPAL'))
BEGIN

    INSERT INTO COMM_ProductTechnorailSingleMappings (
        MappingTypeID,
        ProductID,
        TechnorailID
    )
    VALUES (
        1,
        (SELECT ProductID FROM COMM_Products WHERE ProductCode = 'FIBER_PACPAL'),
        7557
    )

END


COMMIT
