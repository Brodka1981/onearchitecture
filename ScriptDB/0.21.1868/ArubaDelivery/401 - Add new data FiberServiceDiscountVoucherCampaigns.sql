USE [ArubaDelivery]
GO


IF NOT EXISTS (SELECT 1 FROM FiberServiceDiscountVoucherCampaigns WHERE DiscountVoucherCampaignId = 5)
BEGIN
    INSERT INTO FiberServiceDiscountVoucherCampaigns(DiscountVoucherCampaignId, CampaignCode, [Description], Affiliated, DiscountContext, VoucherCodePrefix, IsGeneric, IsReferral)
    VALUES (5, 'Referral_PortaUnAmico', 'Porta un amico', 'Customer', 'REFERRAL_P1A', 'P1A-', 0, 1)
END