USE ArubaDelivery
GO

IF NOT EXISTS(SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_2022_PROMOMARCH2023')
BEGIN
    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName)
    VALUES (33, 'March 2023 promo for Fibra Aruba 2022', 'FIBER_2022_PROMOMARCH2023', 6, 1, 'Marzo 2023')
END

IF NOT EXISTS(SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_2022_WA_PROMOMARCH2023')
BEGIN
    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName)
    VALUES (34, 'March 2023 promo for Fibra Aruba 2022 Aree Bianche', 'FIBER_2022_WA_PROMOMARCH2023', 6, 1, 'Marzo 2023')
END

IF NOT EXISTS(SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_2022_ALL_PROMOMARCH2023')
BEGIN
    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName)
    VALUES (35, 'March 2023 promo for Fibra All In', 'FIBER_2022_ALL_PROMOMARCH2023', 6, 1, 'Marzo 2023')
END

IF NOT EXISTS(SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_2022_ALL_WA_PROMOMARCH2023')
BEGIN
    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName)
    VALUES (36, 'March 2023 promo for Fibra All In Aree Bianche', 'FIBER_2022_ALL_WA_PROMOMARCH2023', 6, 1, 'Marzo 2023')
END

IF NOT EXISTS(SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_FTTC_PROMOMARCH2023')
BEGIN
    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName)
    VALUES (37, 'March 2023 promo for FTTC Aruba', 'FIBER_FTTC_PROMOMARCH2023', 6, 1, 'Marzo 2023')
END

IF NOT EXISTS(SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_FTTC_ALL_PROMOMARCH2023')
BEGIN
    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName)
    VALUES (38, 'March 2023 promo for FTTC All In', 'FIBER_FTTC_ALL_PROMOMARCH2023', 6, 1, 'Marzo 2023')
END
