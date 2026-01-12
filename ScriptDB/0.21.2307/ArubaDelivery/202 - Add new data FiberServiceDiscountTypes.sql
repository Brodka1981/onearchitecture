USE [ArubaDelivery]
GO


IF NOT EXISTS (SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_BASE_DISABILITIESBILLING')
BEGIN
    INSERT INTO FiberServiceDiscountTypes (FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName, IsVoucher, DiscountVoucherCampaignId, MaxOneTimeAmount, IsCustomApply, IsApplyHidden, IsBundle)
    VALUES (160, 'Custom billing rates for people with disabilities (Fibra Aruba)', 'FIBER_BASE_DISABILITIESBILLING', NULL, 1, 'Agevolazioni per disabilità', 0, NULL, NULL, 1, 0, 0)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_EXT_DISABILITIESBILLING')
BEGIN
    INSERT INTO FiberServiceDiscountTypes (FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName, IsVoucher, DiscountVoucherCampaignId, MaxOneTimeAmount, IsCustomApply, IsApplyHidden, IsBundle)
    VALUES (161, 'Custom billing rates for people with disabilities (Fibra Aruba Extra)', 'FIBER_EXT_DISABILITIESBILLING', NULL, 1, 'Agevolazioni per disabilità', 0, NULL, NULL, 1, 0, 0)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_2022_DISABILITIESBILLING')
BEGIN
    INSERT INTO FiberServiceDiscountTypes (FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName, IsVoucher, DiscountVoucherCampaignId, MaxOneTimeAmount, IsCustomApply, IsApplyHidden, IsBundle)
    VALUES (162, 'Custom billing rates for people with disabilities (Fibra Aruba)', 'FIBER_2022_DISABILITIESBILLING', NULL, 1, 'Agevolazioni per disabilità', 0, NULL, NULL, 1, 0, 0)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_2022_ALL_DISABILITIESBILLING')
BEGIN
    INSERT INTO FiberServiceDiscountTypes (FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName, IsVoucher, DiscountVoucherCampaignId, MaxOneTimeAmount, IsCustomApply, IsApplyHidden, IsBundle)
    VALUES (163, 'Custom billing rates for people with disabilities (Fibra Aruba All-in)', 'FIBER_2022_ALL_DISABILITIESBILLING', NULL, 1, 'Agevolazioni per disabilità', 0, NULL, NULL, 1, 0, 0)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_2022_WHITEAREA_DISABILITIESBILLING')
BEGIN
    INSERT INTO FiberServiceDiscountTypes (FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName, IsVoucher, DiscountVoucherCampaignId, MaxOneTimeAmount, IsCustomApply, IsApplyHidden, IsBundle)
    VALUES (164, 'Custom billing rates for people with disabilities (Fibra Aruba Aree Bianche)', 'FIBER_2022_WHITEAREA_DISABILITIESBILLING', NULL, 1, 'Agevolazioni per disabilità', 0, NULL, NULL, 1, 0, 0)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_2022_ALL_WHITEAREA_DISABILITIESBILLING')
BEGIN
    INSERT INTO FiberServiceDiscountTypes (FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName, IsVoucher, DiscountVoucherCampaignId, MaxOneTimeAmount, IsCustomApply, IsApplyHidden, IsBundle)
    VALUES (165, 'Custom billing rates for people with disabilities (Fibra Aruba All-in Aree Bianche)', 'FIBER_2022_ALL_WHITEAREA_DISABILITIESBILLING', NULL, 1, 'Agevolazioni per disabilità', 0, NULL, NULL, 1, 0, 0)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_PRO_DISABILITIESBILLING')
BEGIN
    INSERT INTO FiberServiceDiscountTypes (FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName, IsVoucher, DiscountVoucherCampaignId, MaxOneTimeAmount, IsCustomApply, IsApplyHidden, IsBundle)
    VALUES (166, 'Custom billing rates for people with disabilities (Fibra Aruba PRO)', 'FIBER_PRO_DISABILITIESBILLING', NULL, 1, 'Agevolazioni per disabilità', 0, NULL, NULL, 1, 0, 0)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_2024_PRO_DISABILITIESBILLING')
BEGIN
    INSERT INTO FiberServiceDiscountTypes (FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName, IsVoucher, DiscountVoucherCampaignId, MaxOneTimeAmount, IsCustomApply, IsApplyHidden, IsBundle)
    VALUES (167, 'Custom billing rates for people with disabilities (Fibra Aruba PRO)', 'FIBER_2024_PRO_DISABILITIESBILLING', NULL, 1, 'Agevolazioni per disabilità', 0, NULL, NULL, 1, 0, 0)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_FTTC_DISABILITIESBILLING')
BEGIN
    INSERT INTO FiberServiceDiscountTypes (FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName, IsVoucher, DiscountVoucherCampaignId, MaxOneTimeAmount, IsCustomApply, IsApplyHidden, IsBundle)
    VALUES (168, 'Custom billing rates for people with disabilities (FTTC Aruba)', 'FIBER_FTTC_DISABILITIESBILLING', NULL, 1, 'Agevolazioni per disabilità', 0, NULL, NULL, 1, 0, 0)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_FTTC_ALL_DISABILITIESBILLING')
BEGIN
    INSERT INTO FiberServiceDiscountTypes (FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName, IsVoucher, DiscountVoucherCampaignId, MaxOneTimeAmount, IsCustomApply, IsApplyHidden, IsBundle)
    VALUES (169, 'Custom billing rates for people with disabilities (FTTC Aruba All-in)', 'FIBER_FTTC_ALL_DISABILITIESBILLING', NULL, 1, 'Agevolazioni per disabilità', 0, NULL, NULL, 1, 0, 0)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_FTTC_PRO_DISABILITIESBILLING')
BEGIN
    INSERT INTO FiberServiceDiscountTypes (FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName, IsVoucher, DiscountVoucherCampaignId, MaxOneTimeAmount, IsCustomApply, IsApplyHidden, IsBundle)
    VALUES (170, 'Custom billing rates for people with disabilities (FTTC Aruba PRO)', 'FIBER_FTTC_PRO_DISABILITIESBILLING', NULL, 1, 'Agevolazioni per disabilità', 0, NULL, NULL, 1, 0, 0)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_FTTC_2024_PRO_DISABILITIESBILLING')
BEGIN
    INSERT INTO FiberServiceDiscountTypes (FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName, IsVoucher, DiscountVoucherCampaignId, MaxOneTimeAmount, IsCustomApply, IsApplyHidden, IsBundle)
    VALUES (171, 'Custom billing rates for people with disabilities (FTTC Aruba PRO)', 'FIBER_FTTC_2024_PRO_DISABILITIESBILLING', NULL, 1, 'Agevolazioni per disabilità', 0, NULL, NULL, 1, 0, 0)
END
