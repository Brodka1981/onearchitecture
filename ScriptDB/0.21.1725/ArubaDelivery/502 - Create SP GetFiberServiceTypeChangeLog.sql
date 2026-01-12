USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceTypeChangeLog')
    DROP PROCEDURE [dbo].[GetFiberServiceTypeChangeLog]
GO

CREATE PROCEDURE [dbo].[GetFiberServiceTypeChangeLog]
(
    @ServiceId INT
)
AS
BEGIN

    SELECT
        FiberServiceId AS ServiceId,
        SourceServiceTypeId,
        DestinationServiceTypeId,
        ChangedOnUtc
    FROM FiberServiceTypeChangeLog
    WHERE FiberServiceId = @ServiceId

END