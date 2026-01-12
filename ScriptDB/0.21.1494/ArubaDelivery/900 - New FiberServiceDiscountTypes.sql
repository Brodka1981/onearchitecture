USE ArubaDelivery
GO

IF NOT EXISTS(SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_ADDON_DOWNLOAD10G_UP2500_LAUNCH')
BEGIN
    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName)
    VALUES (45, 'Launch promo for Opzione 10/2.5 Gbps', 'FIBER_ADDON_DOWNLOAD10G_UP2500_LAUNCH', NULL, 1, 'Opzione 10Gbps launch')
END 
