USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceFirstOrderPaymentRemindersToProcess')
    DROP PROCEDURE [dbo].[GetFiberServiceFirstOrderPaymentRemindersToProcess]
GO

CREATE PROCEDURE [dbo].[GetFiberServiceFirstOrderPaymentRemindersToProcess]
(
    @ReminderCode VARCHAR(255),
    @CreatedAfterUtc DATETIME,
    @CreatedBeforeUtc DATETIME
)
AS
BEGIN
  
    SELECT 
        FS.ServiceId,
        O.OrderId,
        O.CreatedOnUtc
    FROM FiberServices FS
    JOIN ConnectivityServiceStatuses CSS ON CSS.ConnectivityServiceStatusId = FS.ConnectivityServiceStatusId
    JOIN FiberServiceOrderAdditionalInfo O ON O.FiberServiceOrderAdditionalInfoId = FS.FirstOrderAdditionalInfoId
    LEFT JOIN FiberServiceReminders R ON R.FiberServiceId = FS.ServiceId AND R.ReminderCode = @ReminderCode
    WHERE CSS.[Name] IN ('WaitingForPayment')
		AND O.OrderId IS NOT NULL
        AND O.IsPaid = 0
        AND (@CreatedAfterUtc IS NULL OR CAST(O.CreatedOnUtc AS DATE) > CAST(@CreatedAfterUtc AS DATE)) AND CAST(O.CreatedOnUtc AS DATE) < CAST(@CreatedBeforeUtc AS DATE)
        AND R.ProcessedOnUtc IS NULL
    
END