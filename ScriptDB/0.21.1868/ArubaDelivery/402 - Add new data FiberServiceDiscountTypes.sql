USE [ArubaDelivery]
GO


DECLARE @campaignId INT = (SELECT DiscountVoucherCampaignId FROM FiberServiceDiscountVoucherCampaigns WHERE CampaignCode = 'Referral_PortaUnAmico')


-- Referred discounts

IF NOT EXISTS (SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_2022_REFERRAL_P1A')
BEGIN
    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName, IsVoucher, DiscountVoucherCampaignId, IsCustomApply, IsApplyHidden)
    VALUES (84, 'Referred person discount (Porta un amico) for Fibra Aruba', 'FIBER_2022_REFERRAL_P1A', 1, 0, NULL, 1, @campaignId, 0, 1)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_2022_WA_REFERRAL_P1A')
BEGIN
    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName, IsVoucher, DiscountVoucherCampaignId, IsCustomApply, IsApplyHidden)
    VALUES (85, 'Referred person discount (Porta un amico) for Fibra Aruba Aree Bianche', 'FIBER_2022_WA_REFERRAL_P1A', 1, 0, NULL, 1, @campaignId, 0, 1)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_2022_ALL_REFERRAL_P1A')
BEGIN
    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName, IsVoucher, DiscountVoucherCampaignId, IsCustomApply, IsApplyHidden)
    VALUES (86, 'Referred person discount (Porta un amico) for Fibra Aruba All-in', 'FIBER_2022_ALL_REFERRAL_P1A', 1, 0, NULL, 1, @campaignId, 0, 1)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_2022_ALL_WA_REFERRAL_P1A')
BEGIN
    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName, IsVoucher, DiscountVoucherCampaignId, IsCustomApply, IsApplyHidden)
    VALUES (87, 'Referred person discount (Porta un amico) for Fibra Aruba All-in Aree Bianche', 'FIBER_2022_ALL_WA_REFERRAL_P1A', 1, 0, NULL, 1, @campaignId, 0, 1)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_PRO_REFERRAL_P1A')
BEGIN
    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName, IsVoucher, DiscountVoucherCampaignId, IsCustomApply, IsApplyHidden)
    VALUES (88, 'Referred person discount (Porta un amico) for Fibra Aruba PRO', 'FIBER_PRO_REFERRAL_P1A', 1, 0, NULL, 1, @campaignId, 0, 1)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_FTTC_REFERRAL_P1A')
BEGIN
    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName, IsVoucher, DiscountVoucherCampaignId, IsCustomApply, IsApplyHidden)
    VALUES (89, 'Referred person discount (Porta un amico) for FTTC Aruba', 'FIBER_FTTC_REFERRAL_P1A', 1, 0, NULL, 1, @campaignId, 0, 1)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_FTTC_ALL_REFERRAL_P1A')
BEGIN
    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName, IsVoucher, DiscountVoucherCampaignId, IsCustomApply, IsApplyHidden)
    VALUES (90, 'Referred person discount (Porta un amico) for FTTC Aruba All-in', 'FIBER_FTTC_ALL_REFERRAL_P1A', 1, 0, NULL, 1, @campaignId, 0, 1)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_FTTC_PRO_REFERRAL_P1A')
BEGIN
    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName, IsVoucher, DiscountVoucherCampaignId, IsCustomApply, IsApplyHidden)
    VALUES (91, 'Referred person discount (Porta un amico) for FTTC Aruba PRO', 'FIBER_FTTC_PRO_REFERRAL_P1A', 1, 0, NULL, 1, @campaignId, 0, 1)
END


-- Referrer discounts

IF NOT EXISTS (SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_2022_REFERRAL_P1A_REWARD')
BEGIN
    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName, IsVoucher, DiscountVoucherCampaignId, MaxOneTimeAmount, IsCustomApply, IsApplyHidden)
    VALUES (92, 'Referring person discount (Porta un amico) for Fibra Aruba', 'FIBER_2022_REFERRAL_P1A_REWARD', 1, 0, NULL, 0, @campaignId, 12.30, 1, 1)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_2022_WA_REFERRAL_P1A_REWARD')
BEGIN
    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName, IsVoucher, DiscountVoucherCampaignId, MaxOneTimeAmount, IsCustomApply, IsApplyHidden)
    VALUES (93, 'Referring person discount (Porta un amico) for Fibra Aruba Aree Bianche', 'FIBER_2022_WA_REFERRAL_P1A_REWARD', 1, 0, NULL, 0, @campaignId, 12.30, 1, 1)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_2022_ALL_REFERRAL_P1A_REWARD')
BEGIN
    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName, IsVoucher, DiscountVoucherCampaignId, MaxOneTimeAmount, IsCustomApply, IsApplyHidden)
    VALUES (94, 'Referring person discount (Porta un amico) for Fibra Aruba All-in', 'FIBER_2022_ALL_REFERRAL_P1A_REWARD', 1, 0, NULL, 0, @campaignId, 12.30, 1, 1)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_2022_ALL_WA_REFERRAL_P1A_REWARD')
BEGIN
    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName, IsVoucher, DiscountVoucherCampaignId, MaxOneTimeAmount, IsCustomApply, IsApplyHidden)
    VALUES (95, 'Referring person discount (Porta un amico) for Fibra Aruba All-in Aree Bianche', 'FIBER_2022_ALL_WA_REFERRAL_P1A_REWARD', 1, 0, NULL, 0, @campaignId, 12.30, 1, 1)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_PRO_REFERRAL_P1A_REWARD')
BEGIN
    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName, IsVoucher, DiscountVoucherCampaignId, MaxOneTimeAmount, IsCustomApply, IsApplyHidden)
    VALUES (96, 'Referring person discount (Porta un amico) for Fibra Aruba PRO', 'FIBER_PRO_REFERRAL_P1A_REWARD', 1, 0, NULL, 0, @campaignId, 12.30, 1, 1)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_FTTC_REFERRAL_P1A_REWARD')
BEGIN
    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName, IsVoucher, DiscountVoucherCampaignId, MaxOneTimeAmount, IsCustomApply, IsApplyHidden)
    VALUES (97, 'Referring person discount (Porta un amico) for FTTC Aruba', 'FIBER_FTTC_REFERRAL_P1A_REWARD', 1, 0, NULL, 0, @campaignId, 12.30, 1, 1)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_FTTC_ALL_REFERRAL_P1A_REWARD')
BEGIN
    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName, IsVoucher, DiscountVoucherCampaignId, MaxOneTimeAmount, IsCustomApply, IsApplyHidden)
    VALUES (98, 'Referring person discount (Porta un amico) for FTTC Aruba All-in', 'FIBER_FTTC_ALL_REFERRAL_P1A_REWARD', 1, 0, NULL, 0, @campaignId, 12.30, 1, 1)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_FTTC_PRO_REFERRAL_P1A_REWARD')
BEGIN
    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName, IsVoucher, DiscountVoucherCampaignId, MaxOneTimeAmount, IsCustomApply, IsApplyHidden)
    VALUES (99, 'Referring person discount (Porta un amico) for FTTC Aruba PRO', 'FIBER_FTTC_PRO_REFERRAL_P1A_REWARD', 1, 0, NULL, 0, @campaignId, 12.30, 1, 1)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_MISE_ALL_REFERRAL_P1A_REWARD')
BEGIN
    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName, IsVoucher, DiscountVoucherCampaignId, MaxOneTimeAmount, IsCustomApply, IsApplyHidden)
    VALUES (100, 'Referring person discount (Porta un amico) for Fibra Aruba PRO MISE', 'FIBER_MISE_ALL_REFERRAL_P1A_REWARD', 1, 0, NULL, 0, @campaignId, 12.30, 1, 1)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_MISE_XL_REFERRAL_P1A_REWARD')
BEGIN
    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName, IsVoucher, DiscountVoucherCampaignId, MaxOneTimeAmount, IsCustomApply, IsApplyHidden)
    VALUES (101, 'Referring person discount (Porta un amico) for Fibra Aruba PRO XL MISE', 'FIBER_MISE_XL_REFERRAL_P1A_REWARD', 1, 0, NULL, 0, @campaignId, 12.30, 1, 1)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_BASE_REFERRAL_P1A_REWARD')
BEGIN
    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName, IsVoucher, DiscountVoucherCampaignId, MaxOneTimeAmount, IsCustomApply, IsApplyHidden)
    VALUES (102, 'Referring person discount (Porta un amico) for Fibra Aruba (old)', 'FIBER_BASE_REFERRAL_P1A_REWARD', 1, 0, NULL, 0, @campaignId, 12.30, 1, 1)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_EXTRA_REFERRAL_P1A_REWARD')
BEGIN
    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName, IsVoucher, DiscountVoucherCampaignId, MaxOneTimeAmount, IsCustomApply, IsApplyHidden)
    VALUES (103, 'Referring person discount (Porta un amico) for Fibra Aruba Extra', 'FIBER_EXTRA_REFERRAL_P1A_REWARD', 1, 0, NULL, 0, @campaignId, 12.30, 1, 1)
END