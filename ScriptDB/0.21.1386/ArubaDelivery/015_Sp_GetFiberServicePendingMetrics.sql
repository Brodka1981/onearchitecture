USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServicePendingMetrics')
    DROP PROCEDURE [dbo].GetFiberServicePendingMetrics
GO

CREATE PROCEDURE [dbo].[GetFiberServicePendingMetrics]
AS
BEGIN

    SELECT
		FSM.ServiceId,
        FSM.ArubaActivationRequestDate,
        FSM.ArubaActivationCompleteDate,
        FSM.ProviderActivationCompleteDate,
        FSM.AgreedActivationCompleteDate,
        FSM.ProviderActivationDurationDays,
        FSM.ArubaActivationDurationDays,
        FSM.ProviderActivationDelayDays,
        FSM.ArubaActivationDelayDays,
        FSM.LastUpdateDateUtc,
        FSM.IsFinalized,
        FSM.Errors

    FROM FiberServiceMetrics FSM

    WHERE 1 = 1
        AND FSM.IsFinalized = 0
        AND (FSM.LastUpdateDateUtc IS NULL OR DATEDIFF(HOUR, FSM.LastUpdateDateUtc, GETUTCDATE()) > 24)

END
GO
