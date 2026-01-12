USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServicePendingPostDeliveryChecks')
	DROP PROCEDURE [dbo].[GetFiberServicePendingPostDeliveryChecks]
GO

CREATE PROCEDURE [dbo].[GetFiberServicePendingPostDeliveryChecks]
AS
BEGIN

    SELECT ServiceId,
        OFResourceId
    FROM FiberServices
    WHERE IsPostDeliveryCheckPerformed = 0 AND PostDeliveryCheckOnUtc IS NOT NULL AND PostDeliveryCheckOnUtc <= GETUTCDATE()
    ORDER BY PostDeliveryCheckOnUtc

END