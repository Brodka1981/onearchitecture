USE [ArubaDelivery]
GO


IF NOT EXISTS(SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_2022_PROMODECEMBER2024')
BEGIN
    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName, IsVoucher, DiscountVoucherCampaignId, MaxOneTimeAmount, IsCustomApply, IsApplyHidden)
    VALUES (122, 'December 2024 promo for Fibra Aruba', 'FIBER_2022_PROMODECEMBER2024', 6, 1, 'Dicembre 2024', 0, NULL, NULL, 0, 0)
END 

IF NOT EXISTS(SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_2022_WA_PROMODECEMBER2024')
BEGIN
    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName, IsVoucher, DiscountVoucherCampaignId, MaxOneTimeAmount, IsCustomApply, IsApplyHidden)
    VALUES (123, 'December 2024 promo for Fibra Aruba Aree Bianche', 'FIBER_2022_WA_PROMODECEMBER2024', 6, 1, 'Dicembre 2024', 0, NULL, NULL, 0, 0)
END

IF NOT EXISTS(SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_2022_ALL_PROMODECEMBER2024')
BEGIN
    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName, IsVoucher, DiscountVoucherCampaignId, MaxOneTimeAmount, IsCustomApply, IsApplyHidden)
    VALUES (124, 'December 2024 promo for Fibra All In', 'FIBER_2022_ALL_PROMODECEMBER2024', 6, 1, 'Dicembre 2024', 0, NULL, NULL, 0, 0)
END

IF NOT EXISTS(SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_2022_ALL_WA_PROMODECEMBER2024')
BEGIN
    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName, IsVoucher, DiscountVoucherCampaignId, MaxOneTimeAmount, IsCustomApply, IsApplyHidden)
    VALUES (125, 'December 2024 promo for Fibra All In Aree Bianche', 'FIBER_2022_ALL_WA_PROMODECEMBER2024', 6, 1, 'Dicembre 2024', 0, NULL, NULL, 0, 0)
END

IF NOT EXISTS(SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_FTTC_PROMODECEMBER2024')
BEGIN
    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName, IsVoucher, DiscountVoucherCampaignId, MaxOneTimeAmount, IsCustomApply, IsApplyHidden)
    VALUES (126, 'December 2024 promo for FTTC Aruba', 'FIBER_FTTC_PROMODECEMBER2024', 6, 1, 'Dicembre 2024', 0, NULL, NULL, 0, 0)
END

IF NOT EXISTS(SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_FTTC_ALL_PROMODECEMBER2024')
BEGIN
    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName, IsVoucher, DiscountVoucherCampaignId, MaxOneTimeAmount, IsCustomApply, IsApplyHidden)
    VALUES (127, 'December 2024 promo for FTTC All In', 'FIBER_FTTC_ALL_PROMODECEMBER2024', 6, 1, 'Dicembre 2024', 0, NULL, NULL, 0, 0)
END