USE ArubaDelivery
GO

DECLARE @campaignId INT = (SELECT DiscountVoucherCampaignId FROM FiberServiceDiscountVoucherCampaigns WHERE CampaignCode = 'FIBRA1EURO')

IF NOT EXISTS(SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_2022_VC_FIBRA1EURO')
BEGIN
    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName, IsVoucher, DiscountVoucherCampaignId)
    VALUES (52, 'Voucher 1 Euro for Fibra Aruba', 'FIBER_2022_VC_FIBRA1EURO', 1, 1, 'Voucher Fibra 1 Euro', 1, @campaignId)
END

IF NOT EXISTS(SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_2022_WA_VC_FIBRA1EURO')
BEGIN
    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName, IsVoucher, DiscountVoucherCampaignId)
    VALUES (53, 'Voucher 1 Euro for Fibra Aruba Aree Bianche', 'FIBER_2022_WA_VC_FIBRA1EURO', 1, 1, 'Voucher Fibra 1 Euro', 1, @campaignId)
END

IF NOT EXISTS(SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_2022_ALL_VC_FIBRA1EURO')
BEGIN
    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName, IsVoucher, DiscountVoucherCampaignId)
    VALUES (54, 'Voucher 1 Euro for Fibra Aruba All-in', 'FIBER_2022_ALL_VC_FIBRA1EURO', 1, 1, 'Voucher Fibra 1 Euro', 1, @campaignId)
END

IF NOT EXISTS(SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_2022_ALL_WA_VC_FIBRA1EURO')
BEGIN
    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName, IsVoucher, DiscountVoucherCampaignId)
    VALUES (55, 'Voucher 1 Euro for Fibra Aruba All-in Aree Bianche', 'FIBER_2022_ALL_WA_VC_FIBRA1EURO', 1, 1, 'Voucher Fibra 1 Euro', 1, @campaignId)
END

IF NOT EXISTS(SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_PRO_VC_FIBRA1EURO')
BEGIN
    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName, IsVoucher, DiscountVoucherCampaignId)
    VALUES (56, 'Voucher 1 Euro for Fibra Aruba PRO', 'FIBER_PRO_VC_FIBRA1EURO', 1, 1, 'Voucher Fibra 1 Euro', 1, @campaignId)
END

IF NOT EXISTS(SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_FTTC_VC_FIBRA1EURO')
BEGIN
    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName, IsVoucher, DiscountVoucherCampaignId)
    VALUES (57, 'Voucher 1 Euro for FTTC Aruba', 'FIBER_FTTC_VC_FIBRA1EURO', 1, 1, 'Voucher Fibra 1 Euro', 1, @campaignId)
END

IF NOT EXISTS(SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_FTTC_ALL_VC_FIBRA1EURO')
BEGIN
    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName, IsVoucher, DiscountVoucherCampaignId)
    VALUES (58, 'Voucher 1 Euro for FTTC Aruba All-in', 'FIBER_FTTC_ALL_VC_FIBRA1EURO', 1, 1, 'Voucher Fibra 1 Euro', 1, @campaignId)
END

IF NOT EXISTS(SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_FTTC_PRO_VC_FIBRA1EURO')
BEGIN
    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName, IsVoucher, DiscountVoucherCampaignId)
    VALUES (59, 'Voucher 1 Euro for FTTC Aruba PRO', 'FIBER_FTTC_PRO_VC_FIBRA1EURO', 1, 1, 'Voucher Fibra 1 Euro', 1, @campaignId)
END