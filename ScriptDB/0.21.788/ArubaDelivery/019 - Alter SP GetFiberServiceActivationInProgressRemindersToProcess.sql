USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceActivationInProgressRemindersToProcess')
    DROP PROCEDURE [dbo].[GetFiberServiceActivationInProgressRemindersToProcess]
GO

CREATE PROCEDURE [dbo].[GetFiberServiceActivationInProgressRemindersToProcess]
(
    @ReminderCode VARCHAR(255),
    @RequestSentAfterUtc DATETIME,
    @RequestSentBeforeUtc DATETIME,
	@AreaCodes VARCHAR(MAX) = NULL
)
AS
BEGIN

    SELECT 
        FS.ServiceId,
        FSWO.OrderId,
        FSWO.OrderCodeOLO
    FROM FiberServices FS
	JOIN FiberServiceWorkOrders FSWO ON FSWO.FiberServiceId = FS.ServiceId
	JOIN FiberServiceWorkOrderStatuses FSWOStatuses ON FSWOStatuses.FiberServiceWorkOrderStatusId = FSWO.FiberServiceWorkOrderStatusId
	JOIN FiberServiceOperations FSO ON FSO.FiberServiceWorkOrderId = FSWO.FiberServiceWorkOrderId
	JOIN FiberServiceEventTypes FSETypes ON FSETypes.FiberServiceEventTypeId = FSO.FiberServiceEventTypeId
	JOIN FiberServiceProfiles FSProfiles ON FSProfiles.FiberServiceProfileId = FS.ProfileId
	JOIN FiberServiceActivationTypes FSActTypes ON FSActTypes.FiberServiceActivationTypeId = FS.FiberServiceActivationTypeId
    LEFT JOIN FiberServiceReminders R ON R.FiberServiceId = FS.ServiceId AND R.ReminderCode = @ReminderCode AND R.ReminderContext = FSWO.OrderCodeOLO
    WHERE FSActTypes.IsNewDelivery = 1
		AND FSWOStatuses.[Name] IN ('ActivationStarted', 'ActivationAcquired', 'ActivationAcquireSuspended', 'ActivationAccepted', 'ActivationAcceptSuspended')
		AND FSWO.EndDateUtc IS NULL
		AND FSETypes.[Name] = 'ActivationRequestSent'
		AND R.ProcessedOnUtc IS NULL
		AND (@AreaCodes IS NULL OR FSProfiles.AreaCode IN (SELECT CAST(Item AS VARCHAR(50)) FROM dbo.fn_SplitString(@AreaCodes, ',')))
	GROUP BY FS.ServiceId, FSWO.OrderId, FSWO.OrderCodeOLO
	HAVING (@RequestSentAfterUtc IS NULL OR CAST(MAX(FSO.RequestDateUtc) AS DATE) > CAST(@RequestSentAfterUtc AS DATE)) AND CAST(MAX(FSO.RequestDateUtc) AS DATE) < CAST(@RequestSentBeforeUtc AS DATE)

END