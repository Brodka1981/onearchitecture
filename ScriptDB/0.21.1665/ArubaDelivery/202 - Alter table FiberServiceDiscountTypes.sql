USE [ArubaDelivery]
GO


-- FiberServiceDiscountTypes

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceDiscountTypes') AND [name] = 'IsVoucher')
BEGIN
    ALTER TABLE FiberServiceDiscountTypes ADD IsVoucher BIT NOT NULL DEFAULT 0
END

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceDiscountTypes') AND [name] = 'DiscountVoucherCampaignId')
BEGIN
    ALTER TABLE FiberServiceDiscountTypes ADD DiscountVoucherCampaignId INT NULL
END


IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE parent_object_id = OBJECT_ID(N'FiberServiceDiscountTypes') AND [name] = 'FK_FiberServiceDiscountTypes_FiberServiceDiscountVoucherCampaigns')
BEGIN
    ALTER TABLE FiberServiceDiscountTypes WITH CHECK ADD CONSTRAINT FK_FiberServiceDiscountTypes_FiberServiceDiscountVoucherCampaigns FOREIGN KEY(DiscountVoucherCampaignId)
    REFERENCES FiberServiceDiscountVoucherCampaigns (DiscountVoucherCampaignId)

    ALTER TABLE FiberServiceDiscountTypes CHECK CONSTRAINT FK_FiberServiceDiscountTypes_FiberServiceDiscountVoucherCampaigns
END