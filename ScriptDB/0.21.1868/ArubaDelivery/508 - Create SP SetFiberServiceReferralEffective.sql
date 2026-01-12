USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceReferralEffective')
    DROP PROCEDURE [dbo].[SetFiberServiceReferralEffective]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceReferralEffective]
(
    @ReferralId INT,
    @IsEffective BIT,
    @EffectiveOnUtc DATETIME
)
AS
BEGIN

    UPDATE FiberServiceReferrals
    SET IsEffective = @IsEffective,
        EffectiveOnUtc = @EffectiveOnUtc
    WHERE ReferralId = @ReferralId

END