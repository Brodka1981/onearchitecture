USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceMetricDates')
    DROP PROCEDURE [dbo].GetFiberServiceMetricDates
GO

CREATE PROCEDURE [dbo].[GetFiberServiceMetricDates]
(
    @ServiceId INT 
)
AS
BEGIN
    
    SET NOCOUNT ON;

    DECLARE @ArubaActivationRequestDate DATETIME = NULL,
        @ArubaActivationCompleteDate DATETIME = NULL,
        @ProviderActivationRequestDate DATETIME = NULL,
        @ProviderActivationCompleteDate DATETIME = NULL,
        @ScheduledActivationDate DATETIME = NULL,
        @ActivationWorkOrderId INT = NULL;

    -- DDA - Data Decorrenza Aruba
    SELECT @ArubaActivationRequestDate = MIN(SCDL.EventDateOnUtc)
        FROM FiberServices FS
        JOIN ServiceCustomerDocumentLogs SCDL ON SCDL.ServiceCustomerDocumentId = FS.ServiceCustomerDocumentId
        WHERE FS.ServiceId = @ServiceId
            AND SCDL.ServiceCustomerDocumentLogEventTypeId IN (5, 9) --
            AND SCDL.[Description] LIKE '%Waiting%' COLLATE Latin1_General_CI_AI

    -- DCA - Data Completamento Aruba
    SELECT @ArubaActivationCompleteDate = s.ActivatedOnUtc
        FROM FiberServices FS
        JOIN Services S ON S.ServiceID = FS.ServiceId
        WHERE FS.ServiceId = @ServiceId

    -- DDP - Data Decorrenza Provider / DCP - Data Completamento Provider
    SELECT @ProviderActivationRequestDate = FSWO.StartDateUtc, @ProviderActivationCompleteDate = FSWO.CompletionDateUtc,
            @ActivationWorkOrderId = FSWO.FiberServiceWorkOrderId
        FROM FiberServices FS
        JOIN FiberServiceWorkOrders FSWO ON FSWO.FiberServiceId = FS.ServiceId
        WHERE FS.ServiceId = @ServiceId
            AND FSWO.FiberServiceWorkOrderStatusId = 9

    -- DAC - Data Attesa Consegna
    SELECT @ScheduledActivationDate = ActivationAppointmentDate
        FROM FiberServices FS
        WHERE FS.ServiceId = @ServiceId

    SELECT
        @ArubaActivationRequestDate AS ArubaActivationRequestDate,
        @ArubaActivationCompleteDate AS ArubaActivationCompleteDate,
        @ProviderActivationRequestDate AS ProviderActivationRequestDate,
        @ProviderActivationCompleteDate AS ProviderActivationCompleteDate,
        @ScheduledActivationDate AS ScheduledActivationDate,
        @ActivationWorkOrderId AS ActivationWorkOrderId

END
GO
