
-- azzeramento della setup fee per i server A108 e A109 fino al 07/07/2024 compreso
-- si imposta il ValidityBeginUtc = al giorno 08/07/2024

USE [ArubaCommSys]
GO

DECLARE @beginSetupFee date = '2024-07-08';
DECLARE @PricelistId INT = (select PriceListID from COMM_PriceLists where PriceListCode = 'DCSERVICE_22D')
UPDATE COMM_Discounts SET ValidityBeginUtc = @beginSetupFee
WHERE DiscountCode in ('SETUPFEE_AIA108_22D','SETUPFEE_AIA109_22D') and PriceListID = @PricelistId

