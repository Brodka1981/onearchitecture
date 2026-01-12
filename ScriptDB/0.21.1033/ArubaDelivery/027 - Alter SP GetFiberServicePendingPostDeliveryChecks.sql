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

    SELECT 
		FS.ServiceId,
        FS.OFResourceId
    FROM FiberServices FS
	JOIN ConnectivityServiceStatuses ConnStatus ON ConnStatus.ConnectivityServiceStatusId = FS.ConnectivityServiceStatusId
    WHERE ConnStatus.[Name] = 'Active'
		AND FS.IsPostDeliveryCheckPerformed = 0 
		AND FS.PostDeliveryCheckOnUtc IS NOT NULL 
		AND FS.PostDeliveryCheckOnUtc <= GETUTCDATE()
    ORDER BY FS.PostDeliveryCheckOnUtc

END
