USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceRevertedSddToSuspend')
    DROP PROCEDURE [dbo].[GetFiberServiceRevertedSddToSuspend]
GO

CREATE PROCEDURE [dbo].[GetFiberServiceRevertedSddToSuspend]
(
    @SuspensionThresholdDate DATETIME
)
AS
BEGIN

    SELECT
        FSRSO.FiberServiceId AS ServiceId,
        FSRSO.OrderId,
        S.ExpiresOnUtc AS ExpirationDate,
        FS.IsAutoSuspensionEnabled
    FROM FiberServiceRevertedSddOrders FSRSO
    JOIN FiberServices FS ON FS.ServiceId = FSRSO.FiberServiceId
    JOIN ConnectivityServiceStatuses CSS ON CSS.ConnectivityServiceStatusId = FS.ConnectivityServiceStatusId
    JOIN [Services] S ON S.ServiceID = FSRSO.FiberServiceId
    WHERE
        FSRSO.IsResolved = 0
        AND S.ActivatedOnUtc IS NOT NULL
        AND CSS.[Name] NOT IN ('Suspended', 'Deactivated')
        AND CAST(FSRSO.SuspensionDate AS DATE) <= @SuspensionThresholdDate

END