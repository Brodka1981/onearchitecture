USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceRevertedSddToResume')
    DROP PROCEDURE [dbo].[GetFiberServiceRevertedSddToResume]
GO

CREATE PROCEDURE [dbo].[GetFiberServiceRevertedSddToResume]
AS
BEGIN

    SELECT
        FSRSO.FiberServiceId
    FROM FiberServiceRevertedSddOrders FSRSO
    JOIN FiberServices FS ON FS.ServiceId = FSRSO.FiberServiceId
    JOIN ConnectivityServiceStatuses CSS ON CSS.ConnectivityServiceStatusId = FS.ConnectivityServiceStatusId
    JOIN FiberServiceSuspensionReasons FSSR ON FSSR.FiberServiceSuspensionReasonId = FS.SuspensionReasonId
    WHERE
        CSS.[Name] = 'Suspended'
        AND FSSR.[Name] = 'RevertedSddPayment'
    GROUP BY FSRSO.FiberServiceId
    HAVING MIN(CAST(FSRSO.IsResolved AS INT)) = 1

END