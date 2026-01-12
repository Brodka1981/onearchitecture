USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'FiberServiceReferrals')
BEGIN

    CREATE TABLE FiberServiceReferrals
    (
        ReferralId INT IDENTITY(1,1) NOT NULL,
        ReferrerServiceId INT NOT NULL,
        ReferredServiceId INT NOT NULL,
        VoucherCampaignId INT NOT NULL,
        PriceListCode VARCHAR(50) NOT NULL,
        IsEffective BIT NOT NULL DEFAULT(0),
        EffectiveOnUtc DATETIME NULL,
        IsFinalized BIT NOT NULL DEFAULT(0),
        FinalizedOnUtc DATETIME NULL,
        DiscountedAmount DECIMAL(18,2) NOT NULL DEFAULT(0)
    CONSTRAINT PK_FiberServiceReferrals PRIMARY KEY CLUSTERED (ReferralId ASC)
    )

END


IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE parent_object_id = OBJECT_ID(N'FiberServiceReferrals') AND [name] = 'FK_FiberServiceReferrals_ReferrerService')
BEGIN
    ALTER TABLE FiberServiceReferrals WITH CHECK ADD CONSTRAINT FK_FiberServiceReferrals_ReferrerService FOREIGN KEY(ReferrerServiceId)
    REFERENCES FiberServices (ServiceId)

    ALTER TABLE FiberServiceReferrals CHECK CONSTRAINT FK_FiberServiceReferrals_ReferrerService
END

IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE parent_object_id = OBJECT_ID(N'FiberServiceReferrals') AND [name] = 'FK_FiberServiceReferrals_ReferredService')
BEGIN
    ALTER TABLE FiberServiceReferrals WITH CHECK ADD CONSTRAINT FK_FiberServiceReferrals_ReferredService FOREIGN KEY(ReferredServiceId)
    REFERENCES FiberServices (ServiceId)

    ALTER TABLE FiberServiceReferrals CHECK CONSTRAINT FK_FiberServiceReferrals_ReferredService
END

IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE parent_object_id = OBJECT_ID(N'FiberServiceReferrals') AND [name] = 'FK_FiberServiceReferrals_FiberServiceDiscountVoucherCampaigns')
BEGIN
    ALTER TABLE FiberServiceReferrals WITH CHECK ADD CONSTRAINT FK_FiberServiceReferrals_FiberServiceDiscountVoucherCampaigns FOREIGN KEY(VoucherCampaignId)
    REFERENCES FiberServiceDiscountVoucherCampaigns (DiscountVoucherCampaignId)

    ALTER TABLE FiberServiceReferrals CHECK CONSTRAINT FK_FiberServiceReferrals_FiberServiceDiscountVoucherCampaigns
END


IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'FiberServiceReferrals') AND [name] = 'IX_FiberServiceReferrals_ReferredServiceId')
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX IX_FiberServiceReferrals_ReferredServiceId ON FiberServiceReferrals(ReferredServiceId);
END

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'FiberServiceReferrals') AND [name] = 'IX_FiberServiceReferrals_ReferrerServiceId_ReferredServiceId')
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX IX_FiberServiceReferrals_ReferrerServiceId_ReferredServiceId ON FiberServiceReferrals(ReferrerServiceId, ReferredServiceId);
END