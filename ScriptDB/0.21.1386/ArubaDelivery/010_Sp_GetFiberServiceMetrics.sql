USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceMetrics')
    DROP PROCEDURE [dbo].GetFiberServiceMetrics
GO

CREATE PROCEDURE [dbo].[GetFiberServiceMetrics]
(
    @ProviderId INT = NULL,
    @ServiceId INT = NULL,
    @ResourceId VARCHAR(50) = NULL,
    @OrderCodeOLO VARCHAR(50) = NULL,
    @ArubaOrderDateStart DATETIME = NULL,
    @ArubaOrderDateEnd DATETIME = NULL,
    @ProviderActivationDelayDays INT = NULL,
    @ArubaActivationDelayDays INT = NULL,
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
        AND (@ArubaOrderDateStart IS NULL OR CAST(S.CreatedOnUtc AS DATE) >= CAST(@ArubaOrderDateStart AS DATE))
        AND (@ArubaOrderDateEnd IS NULL OR CAST(S.CreatedOnUtc AS DATE) <= CAST(@ArubaOrderDateEnd AS DATE))
        AND (@ProviderActivationDelayDays IS NULL OR FSM.ProviderActivationDelayDays = @ProviderActivationDelayDays)
        AND (@ArubaActivationDelayDays IS NULL OR FSM.ArubaActivationDelayDays = @ArubaActivationDelayDays)
        AND (@AreaCode IS NULL OR FSP.AreaCode = @AreaCode)

    ORDER BY S.CreatedOnUtc DESC

END
GO
