USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceReferralApplied')
    DROP PROCEDURE [dbo].[SetFiberServiceReferralApplied]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceReferralApplied]
(
    @ReferralId INT,
    @DiscountedAmount DECIMAL(18,2),
    @IsFinalized BIT,
    @FinalizedOnUtc DATETIME
)
AS
BEGIN

    UPDATE FiberServiceReferrals
    SET DiscountedAmount = @DiscountedAmount,
        IsFinalized = @IsFinalized,
        FinalizedOnUtc = @FinalizedOnUtc
    WHERE ReferralId = @ReferralId

END