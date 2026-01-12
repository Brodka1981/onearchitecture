USE ArubaDelivery
GO

SET XACT_ABORT ON
GO

DECLARE @mastercardCampaignId INT = (SELECT DiscountVoucherCampaignId FROM FiberServiceDiscountVoucherCampaigns WHERE CampaignCode = 'Mastercard15x12')
DECLARE @lottomaticaCampaignId INT = (SELECT DiscountVoucherCampaignId FROM FiberServiceDiscountVoucherCampaigns WHERE CampaignCode = 'Lottomatica20x6')


BEGIN TRANSACTION


IF NOT EXISTS (SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_PRO_VC_MASTERCARD15X12')
BEGIN
    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName, IsVoucher, DiscountVoucherCampaignId)
    VALUES (60, 'Voucher Mastercard 15%x12m for Fibra Aruba PRO', 'FIBER_PRO_VC_MASTERCARD15X12', 12, 1, 'Voucher Mastercard 15%x12m', 1, @mastercardCampaignId)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_FTTC_PRO_VC_MASTERCARD15X12')
BEGIN
    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName, IsVoucher, DiscountVoucherCampaignId)
    VALUES (61, 'Voucher Mastercard 15%x12m for FTTC Aruba PRO', 'FIBER_FTTC_PRO_VC_MASTERCARD15X12', 12, 1, 'Voucher Mastercard 15%x12m', 1, @mastercardCampaignId)
END



IF NOT EXISTS (SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_2022_VC_LOTTOMATICA20X6')
BEGIN
    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName, IsVoucher, DiscountVoucherCampaignId)
    VALUES (62, 'Voucher Lottomatica 20%x6m for Fibra Aruba', 'FIBER_2022_VC_LOTTOMATICA20X6', 6, 1, 'Voucher Lottomatica 20%x6m', 1, @lottomaticaCampaignId)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_2022_WA_VC_LOTTOMATICA20X6')
BEGIN
    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName, IsVoucher, DiscountVoucherCampaignId)
    VALUES (63, 'Voucher Lottomatica 20%x6m for Fibra Aruba Aree Bianche', 'FIBER_2022_WA_VC_LOTTOMATICA20X6', 6, 1, 'Voucher Lottomatica 20%x6m', 1, @lottomaticaCampaignId)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_2022_ALL_VC_LOTTOMATICA20X6')
BEGIN
    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName, IsVoucher, DiscountVoucherCampaignId)
    VALUES (64, 'Voucher Lottomatica 20%x6m for Fibra Aruba All-in', 'FIBER_2022_ALL_VC_LOTTOMATICA20X6', 6, 1, 'Voucher Lottomatica 20%x6m', 1, @lottomaticaCampaignId)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_2022_ALL_WA_VC_LOTTOMATICA20X6')
BEGIN
    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName, IsVoucher, DiscountVoucherCampaignId)
    VALUES (65, 'Voucher Lottomatica 20%x6m for Fibra Aruba All-in Aree Bianche', 'FIBER_2022_ALL_WA_VC_LOTTOMATICA20X6', 6, 1, 'Voucher Lottomatica 20%x6m', 1, @lottomaticaCampaignId)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_PRO_VC_LOTTOMATICA20X6')
BEGIN
    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName, IsVoucher, DiscountVoucherCampaignId)
    VALUES (66, 'Voucher Lottomatica 20%x6m for Fibra Aruba PRO', 'FIBER_PRO_VC_LOTTOMATICA20X6', 6, 1, 'Voucher Lottomatica 20%x6m', 1, @lottomaticaCampaignId)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_FTTC_VC_LOTTOMATICA20X6')
BEGIN
    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName, IsVoucher, DiscountVoucherCampaignId)
    VALUES (67, 'Voucher Lottomatica 20%x6m for FTTC Aruba', 'FIBER_FTTC_VC_LOTTOMATICA20X6', 6, 1, 'Voucher Lottomatica 20%x6m', 1, @lottomaticaCampaignId)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_FTTC_ALL_VC_LOTTOMATICA20X6')
BEGIN
    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName, IsVoucher, DiscountVoucherCampaignId)
    VALUES (68, 'Voucher Lottomatica 20%x6m for FTTC Aruba All-in', 'FIBER_FTTC_ALL_VC_LOTTOMATICA20X6', 6, 1, 'Voucher Lottomatica 20%x6m', 1, @lottomaticaCampaignId)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_FTTC_PRO_VC_LOTTOMATICA20X6')
BEGIN
    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName, IsVoucher, DiscountVoucherCampaignId)
    VALUES (69, 'Voucher Lottomatica 20%x6m for FTTC Aruba PRO', 'FIBER_FTTC_PRO_VC_LOTTOMATICA20X6', 6, 1, 'Voucher Lottomatica 20%x6m', 1, @lottomaticaCampaignId)
END


COMMIT
