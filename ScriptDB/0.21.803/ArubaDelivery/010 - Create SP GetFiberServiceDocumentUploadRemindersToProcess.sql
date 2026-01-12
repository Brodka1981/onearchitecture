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
        O.OrderId,
        O.PaidOnUtc
    FROM FiberServices FS
    JOIN ConnectivityServiceStatuses CSS ON CSS.ConnectivityServiceStatusId = FS.ConnectivityServiceStatusId
    JOIN FiberServiceOrderAdditionalInfo O ON O.FiberServiceOrderAdditionalInfoId = FS.FirstOrderAdditionalInfoId
    LEFT JOIN FiberServiceReminders R ON R.FiberServiceId = FS.ServiceId AND R.ReminderCode = @ReminderCode
    WHERE CSS.[Name] IN ('WaitingForIdentityDocument','IdentityDocumentValidationFailed')
		AND O.OrderId IS NOT NULL AND O.PaidOnUtc IS NOT NULL
        AND O.IsPaid = 1
        AND (@PaidAfterUtc IS NULL OR CAST(O.PaidOnUtc AS DATE) > CAST(@PaidAfterUtc AS DATE)) AND CAST(O.PaidOnUtc AS DATE) < CAST(@PaidBeforeUtc AS DATE)
        AND R.ProcessedOnUtc IS NULL
    
END