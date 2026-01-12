USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'AddFiberServiceTypeChangeLog')
    DROP PROCEDURE [dbo].[AddFiberServiceTypeChangeLog]
GO

CREATE PROCEDURE [dbo].[AddFiberServiceTypeChangeLog]
(
    @ServiceId INT,
    @SourceServiceTypeId INT,
    @DestinationServiceTypeId INT,
    @ChangedOnUtc DATETIME,
    @ChangedBy NVARCHAR(255)
)
AS
BEGIN

    INSERT INTO FiberServiceTypeChangeLog (
        FiberServiceId,
        SourceServiceTypeId,
        DestinationServiceTypeId,
        ChangedOnUtc,
        ChangedBy
    )
    VALUES (
        @ServiceId,
        @SourceServiceTypeId,
        @DestinationServiceTypeId,
        @ChangedOnUtc,
        @ChangedBy
    )

END