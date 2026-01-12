USE [ArubaDelivery]
GO


DECLARE @campaignId INT = (SELECT DiscountVoucherCampaignId FROM FiberServiceDiscountVoucherCampaigns WHERE CampaignCode = 'Fibra in Comune')

IF NOT EXISTS (SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_2022_VC_FIBRAINCOMUNE')
BEGIN
    INSERT INTO FiberServiceDiscountTypes (FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName, IsVoucher, DiscountVoucherCampaignId, MaxOneTimeAmount, IsCustomApply, IsApplyHidden, IsBundle)
    VALUES (172, 'Fake discount used to track orders placed during the "Fibra in Comune" campaign (Fibra Aruba)', 'FIBER_2022_VC_FIBRAINCOMUNE', 1, 0, NULL, 1, @campaignId, NULL, 0, 1, 0)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_2022_ALL_VC_FIBRAINCOMUNE')
BEGIN
    INSERT INTO FiberServiceDiscountTypes (FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName, IsVoucher, DiscountVoucherCampaignId, MaxOneTimeAmount, IsCustomApply, IsApplyHidden, IsBundle)
    VALUES (173, 'Fake discount used to track orders placed during the "Fibra in Comune" campaign (Fibra Aruba All-in)', 'FIBER_2022_ALL_VC_FIBRAINCOMUNE', 1, 0, NULL, 1, @campaignId, NULL, 0, 1, 0)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_2022_WHITEAREA_VC_FIBRAINCOMUNE')
BEGIN
    INSERT INTO FiberServiceDiscountTypes (FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName, IsVoucher, DiscountVoucherCampaignId, MaxOneTimeAmount, IsCustomApply, IsApplyHidden, IsBundle)
    VALUES (174, 'Fake discount used to track orders placed during the "Fibra in Comune" campaign (Fibra Aruba Aree Bianche)', 'FIBER_2022_WHITEAREA_VC_FIBRAINCOMUNE', 1, 0, NULL, 1, @campaignId, NULL, 0, 1, 0)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_2022_ALL_WHITEAREA_VC_FIBRAINCOMUNE')
BEGIN
    INSERT INTO FiberServiceDiscountTypes (FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName, IsVoucher, DiscountVoucherCampaignId, MaxOneTimeAmount, IsCustomApply, IsApplyHidden, IsBundle)
    VALUES (175, 'Fake discount used to track orders placed during the "Fibra in Comune" campaign (Fibra Aruba All-in Aree Bianche)', 'FIBER_2022_ALL_WHITEAREA_VC_FIBRAINCOMUNE', 1, 0, NULL, 1, @campaignId, NULL, 0, 1, 0)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_2024_PRO_VC_FIBRAINCOMUNE')
BEGIN
    INSERT INTO FiberServiceDiscountTypes (FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName, IsVoucher, DiscountVoucherCampaignId, MaxOneTimeAmount, IsCustomApply, IsApplyHidden, IsBundle)
    VALUES (176, 'Fake discount used to track orders placed during the "Fibra in Comune" campaign (Fibra Aruba PRO)', 'FIBER_2024_PRO_VC_FIBRAINCOMUNE', 1, 0, NULL, 1, @campaignId, NULL, 0, 1, 0)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_FTTC_VC_FIBRAINCOMUNE')
BEGIN
    INSERT INTO FiberServiceDiscountTypes (FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName, IsVoucher, DiscountVoucherCampaignId, MaxOneTimeAmount, IsCustomApply, IsApplyHidden, IsBundle)
    VALUES (177, 'Fake discount used to track orders placed during the "Fibra in Comune" campaign (FTTC Aruba)', 'FIBER_FTTC_VC_FIBRAINCOMUNE', 1, 0, NULL, 1, @campaignId, NULL, 0, 1, 0)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_FTTC_ALL_VC_FIBRAINCOMUNE')
BEGIN
    INSERT INTO FiberServiceDiscountTypes (FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName, IsVoucher, DiscountVoucherCampaignId, MaxOneTimeAmount, IsCustomApply, IsApplyHidden, IsBundle)
    VALUES (178, 'Fake discount used to track orders placed during the "Fibra in Comune" campaign (FTTC Aruba All-in)', 'FIBER_FTTC_ALL_VC_FIBRAINCOMUNE', 1, 0, NULL, 1, @campaignId, NULL, 0, 1, 0)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_FTTC_2024_PRO_VC_FIBRAINCOMUNE')
BEGIN
    INSERT INTO FiberServiceDiscountTypes (FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName, IsVoucher, DiscountVoucherCampaignId, MaxOneTimeAmount, IsCustomApply, IsApplyHidden, IsBundle)
    VALUES (179, 'Fake discount used to track orders placed during the "Fibra in Comune" campaign (FTTC Aruba PRO)', 'FIBER_FTTC_2024_PRO_VC_FIBRAINCOMUNE', 1, 0, NULL, 1, @campaignId, NULL, 0, 1, 0)
END
