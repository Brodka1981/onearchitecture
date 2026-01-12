USE ArubaCommSys
GO

DECLARE @PriceListName NVARCHAR(50) = 'SPID-2017',
        @DvoIdentificationProductCode NVARCHAR(50) = 'SPID_IDENTIFICATION_DEVISU_ONLINE',
        @CustomModifier NVARCHAR(300) = 'Aruba.Common.Extensions.EsecurityCustomPriceListModifiers.SpidUpsellingDVOOrderModifier',
        @PRICELISTID INT = NULL,
        @PRODUCTID INT = NULL,
        @OldPrice DECIMAL(18,2) = 15.00,
        @NewPrice DECIMAL(18,2) = 20.00;

BEGIN TRY
    BEGIN TRANSACTION;

    -- Recupero degli ID
    SELECT @PRICELISTID = [PriceListID] 
    FROM [dbo].[COMM_PriceLists] 
    WHERE [PriceListCode] = @PriceListName;

    SELECT @PRODUCTID = [ProductID] 
    FROM COMM_Products 
    WHERE ProductCode = @DvoIdentificationProductCode;

    -- Aggiorno il prezzo solo se il valore attuale corrisponde a @OldPrice
    UPDATE [ArubaCommSys].[dbo].[COMM_PriceModifierRules]
    SET Price = @NewPrice
    WHERE ProductID = @PRODUCTID
      AND PriceListID = @PRICELISTID
      AND CustomModifier = @CustomModifier
      AND Price = @OldPrice;

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;
END CATCH;
