USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServicePendingMetrics')
    DROP PROCEDURE [dbo].[GetFiberServicePendingMetrics]
GO

CREATE PROCEDURE [dbo].[GetFiberServicePendingMetrics]
AS
BEGIN

    SELECT
        ServiceId,
        ArubaActivationRequestDate,
        ArubaActivationCompleteDate,
        ProviderActivationCompleteDate,
        AgreedActivationCompleteDate,
        ProviderActivationDurationDays,
        ArubaActivationDurationDays,
        ProviderActivationDelayDays,
        ArubaActivationDelayDays,
        LastUpdateDateUtc,
        IsFinalized,
        Errors
    FROM FiberServiceMetrics
    WHERE IsFinalized = 0

END
