USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceDocumentUploadRemindersToProcess')
    DROP PROCEDURE [dbo].[GetFiberServiceDocumentUploadRemindersToProcess]
GO

CREATE PROCEDURE [dbo].[GetFiberServiceDocumentUploadRemindersToProcess]
(
    @ReminderCode VARCHAR(255),
    @PaidAfterUtc DATETIME,
    @PaidBeforeUtc DATETIME
)
AS
BEGIN
  
    SELECT 
        FS.ServiceId,
        S.OrderID AS OrderId,
        FS.ActivationOrderConfirmedOnUtc
    FROM FiberServices FS
	JOIN [Services] S ON S.ServiceID = FS.ServiceId
    JOIN ConnectivityServiceStatuses CSS ON CSS.ConnectivityServiceStatusId = FS.ConnectivityServiceStatusId
    LEFT JOIN FiberServiceReminders R ON R.FiberServiceId = FS.ServiceId AND R.ReminderCode = @ReminderCode
    WHERE CSS.[Name] IN ('WaitingForIdentityDocument','IdentityDocumentValidationFailed')
		AND FS.ActivationOrderConfirmedOnUtc IS NOT NULL
        AND (@PaidAfterUtc IS NULL OR CAST(FS.ActivationOrderConfirmedOnUtc AS DATE) > CAST(@PaidAfterUtc AS DATE)) AND CAST(FS.ActivationOrderConfirmedOnUtc AS DATE) < CAST(@PaidBeforeUtc AS DATE)
        AND R.ProcessedOnUtc IS NULL
    
END