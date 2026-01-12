USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServicePendingMiseFinalizations')
    DROP PROCEDURE [dbo].[GetFiberServicePendingMiseFinalizations]
GO

CREATE PROCEDURE [dbo].[GetFiberServicePendingMiseFinalizations]
(
    @DocumentUploadReminderCode VARCHAR(255),
    @PaymentReminderCode VARCHAR(255)
)
AS
BEGIN
 
    SELECT 
        FS.ServiceId,
        S.OrderID,
        SCD.ServiceCustomerDocumentId,
        SCD.ServiceCustomerDocumentStatusId,
        SCD.ServiceCustomerDocumentMISEStatusId,
		RS.Active AS ServiceCustomerDocumentActive,
        DocReminder.ProcessedOnUtc AS DocumentUploadReminderLastSentOnUtc,
		DocReminder.ReminderContext AS DocumentUploadReminderLastIterationId,
        PayReminder.ProcessedOnUtc AS PaymentReminderLastSentOnUtc,
		PayReminder.ReminderContext AS PaymentReminderLastIterationId
    FROM FiberServices FS
    JOIN [Services] S ON S.ServiceID = FS.ServiceId
    JOIN FiberServiceTypes FST ON FST.Id = FS.FiberServiceType
    JOIN ServiceCustomerDocuments SCD ON SCD.ServiceCustomerDocumentId = FS.ServiceCustomerDocumentId
	LEFT JOIN ServiceCustomerDocumentRelatedServices RS ON RS.ServiceCustomerDocumentId = FS.ServiceCustomerDocumentId AND RS.ServiceId = FS.ServiceId AND RS.ServiceTypeId = 38
    LEFT JOIN FiberServiceReminders DocReminder ON DocReminder.FiberServiceId = FS.ServiceId AND DocReminder.ReminderCode = @DocumentUploadReminderCode
    LEFT JOIN FiberServiceReminders PayReminder ON PayReminder.FiberServiceId = FS.ServiceId AND PayReminder.ReminderCode = @PaymentReminderCode
    WHERE FS.IsMiseProcessFinalized = 0 AND FST.IsMise = 1
		AND SCD.ServiceCustomerDocumentMISEStatusId IN (6, 7) -- Waiting for last documents & Process completed
 
END