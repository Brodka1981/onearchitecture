USE ArubaDelivery
GO

IF NOT EXISTS(SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_MISE_ALL_GOV')
BEGIN
    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName)
    VALUES (31, 'Government monthly contribution for Fibra Aruba PRO MISE', 'FIBER_MISE_ALL_GOV', 18, 0, NULL)
END

IF NOT EXISTS(SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_MISE_XL_GOV')
BEGIN
    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName)
    VALUES (32, 'Government monthly contribution for Fibra Aruba PRO XL MISE', 'FIBER_MISE_XL_GOV', 36, 0, NULL)
END
