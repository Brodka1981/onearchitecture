USE ArubaCommSys

SET XACT_ABORT ON
GO

BEGIN TRANSACTION

DECLARE @SourcePriceListCode VARCHAR(50) = 'CONNECTIVITY_22A';
DECLARE @SourcePriceListId INT = (SELECT PriceListID FROM dbo.COMM_PriceLists WHERE PriceListCode = @SourcePriceListCode);

DECLARE @DestinationPriceListCode VARCHAR(50) = 'CONNECTIVITY_23A';
DECLARE @DestinationPriceListId INT = (SELECT PriceListID FROM dbo.COMM_PriceLists WHERE PriceListCode = @DestinationPriceListCode);

DECLARE @ProductCode VARCHAR(50) = 'FIBER_EXTRA_IAVINSTALL';
DECLARE @ProductId INT = (SELECT ProductID FROM dbo.COMM_Products WHERE ProductCode = @ProductCode);

INSERT INTO dbo.COMM_PriceListElements (
    Price,
    MaxDurationPeriods,
    DurationPeriods,
    PeriodTypeID,
    PricingTypeID,
    ProductID,
    StatusID,
    PriceListID,
    CreatedOnUtc,
    CreatedBy,
    ModifyOnUtc,
    ModifiedBy,
    ModifierCallback,
    ValidityBeginUtc,
    ValidityEndUtc
)
SELECT
    PLE_Src.Price,
    PLE_Src.MaxDurationPeriods,
    PLE_Src.DurationPeriods,
    PLE_Src.PeriodTypeID,
    PLE_Src.PricingTypeID,
    PLE_Src.ProductID,
    PLE_Src.StatusID,
    @DestinationPriceListId,
    GETUTCDATE(),
    'system',
    NULL,
    NULL,
    PLE_Src.ModifierCallback,
    PLE_Src.ValidityBeginUtc,
    PLE_Src.ValidityEndUtc
FROM dbo.COMM_PriceListElements PLE_Src
LEFT JOIN dbo.COMM_PriceListElements PLE_Dst ON PLE_Dst.PriceListID = @DestinationPriceListId AND PLE_Dst.ProductID = PLE_Src.ProductID AND PLE_Dst.PricingTypeID = PLE_Src.PricingTypeID
WHERE PLE_Src.PriceListID = @SourcePriceListId
    AND PLE_Dst.PriceListElementID IS NULL
    AND PLE_Src.ProductID = @ProductId

UPDATE dbo.COMM_PriceListElements
    SET Price = 40.97
    WHERE PriceListId = @DestinationPriceListId AND ProductId = @ProductId

SELECT PL.*
    FROM dbo.COMM_PriceLists PL
    JOIN dbo.COMM_PriceListElements PLE on PL.PriceListID = PLE.PriceListID
    JOIN dbo.COMM_Products P on PLE.ProductID = P.ProductID
    JOIN dbo.COMM_ProductTechnorailSingleMappings PTSM on P.ProductID = PTSM.ProductID
    WHERE 1=1
        --AND PL.PriceListCode='CONNECTIVITY_22B'
        --AND PLE.ProductID=2311
        --AND P.ProductCode='FIB_IAV_IN'
        AND PTSM.TechnorailID=5256

COMMIT TRANSACTION
