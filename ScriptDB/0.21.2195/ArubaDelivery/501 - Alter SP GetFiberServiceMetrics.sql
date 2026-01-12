USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceMetrics')
    DROP PROCEDURE [dbo].[GetFiberServiceMetrics]
GO

CREATE PROCEDURE [dbo].[GetFiberServiceMetrics]
(
    @ProviderId INT = NULL,
    @ServiceId INT = NULL,
    @ResourceId VARCHAR(50) = NULL,
    @OrderCodeOLO VARCHAR(50) = NULL,
    @ProviderActivationCompleteStartDate DATETIME = NULL,
    @ProviderActivationCompleteEndDate DATETIME = NULL,
    @IsProviderActivationWithinSla BIT = NULL,
    @IsArubaActivationWithinSla BIT = NULL,
    @AreaCode VARCHAR(50) = NULL
)
AS
BEGIN

    SELECT
        FSM.ServiceId,
        FSPROV.FiberServiceProviderId,
        FS.OFResourceId AS ResourceId,
        FSWO.OrderCodeOLO,
        S.CreatedOnUtc AS ArubaOrderDate,
        FSM.ArubaActivationRequestDate,
        FSM.ArubaActivationCompleteDate,
        FSM.ProviderActivationRequestDate,
        FSM.ProviderActivationCompleteDate,
        FSM.AgreedActivationCompleteDate,
        FSM.ProviderActivationDurationDays,
        FSM.ArubaActivationDurationDays,
        FSM.ProviderActivationDelayDays,
        FSM.ArubaActivationDelayDays,
        FSM.IsProviderActivationWithinSla,
        FSM.IsArubaActivationWithinSla,
        FSM.IsPerformanceMeasurable,
        FSM.ActivationDurationDays,
        FSM.ProviderPerformance,
        FSM.NetPerformance,
        FSM.ProviderSuspensionDays,
        FSM.OloSuspensionDays,
        FSM.OloDacDelayDays,
        FSP.AreaCode

    FROM FiberServiceMetrics FSM
    JOIN FiberServices FS ON FSM.ServiceId = FS.ServiceId
    JOIN [Services] S ON S.ServiceID = FS.ServiceId
    JOIN FiberServiceProfiles FSP ON FS.ProfileId = FSP.FiberServiceProfileId
    JOIN FiberServiceConnectionTypes FSCT ON FSP.FiberServiceConnectionTypeId =  FSCT.FiberServiceConnectionTypeId
    JOIN FiberServiceProviders FSPROV ON FSCT.FiberServiceProviderId = FSPROV.FiberServiceProviderId
    JOIN FiberServiceWorkOrders FSWO ON FSM.ServiceId = FSWO.FiberServiceId AND FSWO.FiberServiceWorkOrderStatusId = 9

    WHERE 1 = 1
        AND (@ProviderId IS NULL OR FSPROV.FiberServiceProviderId = @ProviderId)
        AND (@ServiceId IS NULL OR FS.ServiceId = @ServiceId)
        AND (@ResourceId IS NULL OR FS.OFResourceId = @ResourceId)
        AND (@OrderCodeOLO IS NULL OR FSWO.OrderCodeOLO = @OrderCodeOLO)
        AND (@ProviderActivationCompleteStartDate IS NULL OR CAST(FSM.ProviderActivationCompleteDate AS DATE) >= CAST(@ProviderActivationCompleteStartDate AS DATE))
        AND (@ProviderActivationCompleteEndDate IS NULL OR CAST(FSM.ProviderActivationCompleteDate AS DATE) <= CAST(@ProviderActivationCompleteEndDate AS DATE))
        AND (@IsProviderActivationWithinSla IS NULL OR FSM.IsProviderActivationWithinSla = @IsProviderActivationWithinSla)
        AND (@IsArubaActivationWithinSla IS NULL OR FSM.IsArubaActivationWithinSla = @IsArubaActivationWithinSla)
        AND (@AreaCode IS NULL OR FSP.AreaCode = @AreaCode)

    ORDER BY S.CreatedOnUtc DESC

END