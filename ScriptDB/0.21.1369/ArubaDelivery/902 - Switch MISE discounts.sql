USE ArubaDelivery
GO

SET XACT_ABORT ON
GO

BEGIN TRANSACTION 

UPDATE FiberServiceAppliedDiscounts
SET DiscountCode = 'FIBER_MISE_ALL_GOV'
WHERE DiscountCode IN ('FIBER_MISE_ALL_GOV_OF', 'FIBER_MISE_ALL_GOV_FW')

UPDATE FiberServiceAppliedDiscounts
SET DiscountCode = 'FIBER_MISE_XL_GOV'
WHERE DiscountCode IN ('FIBER_MISE_XL_GOV_OF')

DELETE FROM FiberServiceAppliedDiscounts WHERE DiscountCode = 'FIBER_MISE_ALL_ARU_FW'

COMMIT

-- check:
-- SELECT DiscountCode, COUNT(1) 
-- FROM FiberServiceAppliedDiscounts 
-- GROUP BY DiscountCode
-- ORDER BY DiscountCode
