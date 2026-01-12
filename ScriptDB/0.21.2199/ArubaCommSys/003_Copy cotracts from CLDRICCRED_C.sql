USE ArubaCommSys

SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRAN;

    -- Declare variables for source and target filters
    DECLARE @ChargeCreditCategorytCode  VARCHAR(50) = 'CLDRICCRED_C';
    DECLARE @ArubaSubjectCode         VARCHAR(50) = 'ARUBA';
    DECLARE @CloudStartProductCategoryCode   VARCHAR(50) = 'CLDSTART_C';
    DECLARE @CloudStartProductCategoryID INT;
    
    SELECT TOP 1 @CloudStartProductCategoryID = pc.ProductCategoryID 
    FROM ArubaCommSys.dbo.COMM_ProductCategories pc
    WHERE pc.ProductCategoryCode = @CloudStartProductCategoryCode
    
    IF NOT EXISTS (SELECT TOP 1 1 FROM ArubaCommSys.dbo.LEGL_ProductContracts p WHERE p.ProductCategoryID = @CloudStartProductCategoryID)
    BEGIN
        INSERT INTO ArubaCommSys.dbo.LEGL_ProductContracts
               (ContractID, ProductID, ProductCategoryID, RelativeIndex, IsMandatory, IsPreselected, IsLinkOnly, AvailableOptions)
        SELECT lpc.ContractID, lpc.ProductID, @CloudStartProductCategoryID, lpc.RelativeIndex, lpc.IsMandatory, lpc.IsPreselected, lpc.IsLinkOnly, lpc.AvailableOptions
        FROM ArubaCommSys.dbo.LEGL_ProductContracts lpc
             INNER JOIN ArubaCommSys.dbo.COMM_ProductCategories cpc ON lpc.ProductCategoryID = cpc.ProductCategoryID
        WHERE cpc.ProductCategoryCode = @ChargeCreditCategorytCode
    END
    COMMIT TRAN;
    PRINT 'Product contracts duplicated successfully.';
END TRY
BEGIN CATCH
    PRINT 'Error occurred: ' + ERROR_MESSAGE();
    IF @@TRANCOUNT > 0
        ROLLBACK TRAN;
END CATCH;