USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServicePendingDismissions')
    DROP PROCEDURE [dbo].[GetFiberServicePendingDismissions]
GO

CREATE PROCEDURE [dbo].[GetFiberServicePendingDismissions]
AS
BEGIN

    SELECT
        ServiceId,
        OFResourceId,
        AutoSuspensionRequested,
        AutoDeactivationRequested,
        IsDeactivationPending
    FROM FiberServices
    WHERE AutoSuspensionRequested = 1 OR AutoDeactivationRequested = 1 OR IsDeactivationPending = 1

END