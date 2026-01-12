USE [ArubaDelivery]
GO


IF NOT EXISTS(SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_2022_PROMOSUMMER2025')
BEGIN
    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName, IsVoucher, DiscountVoucherCampaignId, MaxOneTimeAmount, IsCustomApply, IsApplyHidden, IsBundle)
    VALUES (150, 'Summer 2025 promo for Fibra Aruba', 'FIBER_2022_PROMOSUMMER2025', 6, 1, 'Estate 2025', 0, NULL, NULL, 0, 0, 0)
END 

IF NOT EXISTS(SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_2022_WA_PROMOSUMMER2025')
BEGIN
    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName, IsVoucher, DiscountVoucherCampaignId, MaxOneTimeAmount, IsCustomApply, IsApplyHidden, IsBundle)
    VALUES (151, 'Summer 2025 promo for Fibra Aruba Aree Bianche', 'FIBER_2022_WA_PROMOSUMMER2025', 6, 1, 'Estate 2025', 0, NULL, NULL, 0, 0, 0)
END

IF NOT EXISTS(SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_FTTC_PROMOSUMMER2025')
BEGIN
    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName, IsVoucher, DiscountVoucherCampaignId, MaxOneTimeAmount, IsCustomApply, IsApplyHidden, IsBundle)
    VALUES (152, 'Summer 2025 promo for FTTC Aruba', 'FIBER_FTTC_PROMOSUMMER2025', 6, 1, 'Estate 2025', 0, NULL, NULL, 0, 0, 0)
END

IF NOT EXISTS(SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_2022_ALL_PROMOSUMMER2025')
BEGIN
    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName, IsVoucher, DiscountVoucherCampaignId, MaxOneTimeAmount, IsCustomApply, IsApplyHidden, IsBundle)
    VALUES (153, 'Summer 2025 promo for Fibra All In', 'FIBER_2022_ALL_PROMOSUMMER2025', 6, 1, 'Estate 2025', 0, NULL, NULL, 0, 0, 0)
END

IF NOT EXISTS(SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_2022_ALL_WA_PROMOSUMMER2025')
BEGIN
    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName, IsVoucher, DiscountVoucherCampaignId, MaxOneTimeAmount, IsCustomApply, IsApplyHidden, IsBundle)
    VALUES (154, 'Summer 2025 promo for Fibra All In Aree Bianche', 'FIBER_2022_ALL_WA_PROMOSUMMER2025', 6, 1, 'Estate 2025', 0, NULL, NULL, 0, 0, 0)
END

IF NOT EXISTS(SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_FTTC_ALL_PROMOSUMMER2025')
BEGIN
    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName, IsVoucher, DiscountVoucherCampaignId, MaxOneTimeAmount, IsCustomApply, IsApplyHidden, IsBundle)
    VALUES (155, 'Summer 2025 promo for FTTC All In', 'FIBER_FTTC_ALL_PROMOSUMMER2025', 6, 1, 'Estate 2025', 0, NULL, NULL, 0, 0, 0)
END

IF NOT EXISTS(SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_DOWN2500_STD_PROMOSUMMER2025')
BEGIN
    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName, IsVoucher, DiscountVoucherCampaignId, MaxOneTimeAmount, IsCustomApply, IsApplyHidden, IsBundle)
    VALUES (156, '2,5Gbps free forever summer 2025 promo for Fibra Aruba', 'FIBER_DOWN2500_STD_PROMOSUMMER2025', NULL, 1, 'Opzione 2,5Gbps incluso', 0, NULL, NULL, 0, 0, 1)
END 

IF NOT EXISTS(SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_DOWN2500_STD_WA_PROMOSUMMER2025')
BEGIN
    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName, IsVoucher, DiscountVoucherCampaignId, MaxOneTimeAmount, IsCustomApply, IsApplyHidden, IsBundle)
    VALUES (157, '2,5Gbps free forever summer 2025 promo for Fibra Aruba Aree Bianche', 'FIBER_DOWN2500_STD_WA_PROMOSUMMER2025', NULL, 1, 'Opzione 2,5Gbps incluso', 0, NULL, NULL, 0, 0, 1)
END

IF NOT EXISTS(SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_DOWN2500_ALL_PROMOSUMMER2025')
BEGIN
    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName, IsVoucher, DiscountVoucherCampaignId, MaxOneTimeAmount, IsCustomApply, IsApplyHidden, IsBundle)
    VALUES (158, '2,5Gbps free forever summer 2025 promo for Fibra All In', 'FIBER_DOWN2500_ALL_PROMOSUMMER2025', NULL, 1, 'Opzione 2,5Gbps incluso', 0, NULL, NULL, 0, 0, 1)
END

IF NOT EXISTS(SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_DOWN2500_ALL_WA_PROMOSUMMER2025')
BEGIN
    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName, IsVoucher, DiscountVoucherCampaignId, MaxOneTimeAmount, IsCustomApply, IsApplyHidden, IsBundle)
    VALUES (159, '2,5Gbps free forever summer 2025 promo for Fibra All In Aree Bianche', 'FIBER_DOWN2500_ALL_WA_PROMOSUMMER2025', NULL, 1, 'Opzione 2,5Gbps incluso', 0, NULL, NULL, 0, 0, 1)
END
