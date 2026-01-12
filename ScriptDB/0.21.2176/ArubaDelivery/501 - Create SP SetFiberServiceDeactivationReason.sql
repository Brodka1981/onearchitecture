USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceDeactivationReason')
    DROP PROCEDURE [dbo].[SetFiberServiceDeactivationReason]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceDeactivationReason]
    @ServiceId INT,
    @DeactivationReasonId INT
AS
BEGIN

    UPDATE FiberServices
    SET DeactivationReasonId = @DeactivationReasonId
    WHERE ServiceId = @ServiceId

END