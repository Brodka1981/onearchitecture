USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceAutoSuspensionRequest')
    DROP PROCEDURE [dbo].[SetFiberServiceAutoSuspensionRequest]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceAutoSuspensionRequest]
(
    @ServiceId INT,
    @AutoSuspensionRequest BIT,
    @SuspensionReasonId INT	= NULL
)
AS
BEGIN

    UPDATE FiberServices
    SET AutoSuspensionRequested = @AutoSuspensionRequest,
        SuspensionReasonId = @SuspensionReasonId
    WHERE ServiceId = @ServiceId

END