USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceMetricDates')
    DROP PROCEDURE [dbo].[GetFiberServiceMetricDates]
GO

CREATE PROCEDURE [dbo].[GetFiberServiceMetricDates]
(
    @ServiceId INT 
)
AS
BEGIN

    DECLARE @changedValidationStatusDocumentLogEventTypeId INT = (SELECT ServiceCustomerDocumentLogEventTypeId FROM ServiceCustomerDocumentLogEventTypes WHERE [Name] = 'ChangedValidationStatus')
    DECLARE @changedMISEStatusDocumentLogEventTypeId INT = (SELECT ServiceCustomerDocumentLogEventTypeId FROM ServiceCustomerDocumentLogEventTypes WHERE [Name] = 'ChangedMISEStatus')

    SELECT
        FS.ServiceId,
        MIN(SCDL.EventDateOnUtc) AS CustomerDocumentFirstUploadOnUtc
    FROM FiberServices FS
    LEFT JOIN ServiceCustomerDocumentLogs SCDL ON SCDL.ServiceCustomerDocumentId = FS.ServiceCustomerDocumentId
    WHERE FS.ServiceId = @ServiceId
        AND SCDL.ServiceCustomerDocumentLogEventTypeId IN (@changedValidationStatusDocumentLogEventTypeId, @changedMISEStatusDocumentLogEventTypeId)
        AND SCDL.[Description] LIKE '%Waiting%'
	GROUP BY FS.ServiceId

END
