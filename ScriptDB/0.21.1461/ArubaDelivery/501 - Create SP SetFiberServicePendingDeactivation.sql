USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServicePendingDeactivation')
    DROP PROCEDURE [dbo].[SetFiberServicePendingDeactivation]
GO

CREATE PROCEDURE [dbo].[SetFiberServicePendingDeactivation]
(
    @ServiceId INT,
    @IsDeactivationPending BIT
)
AS
BEGIN

    UPDATE FiberServices
    SET IsDeactivationPending = @IsDeactivationPending
    WHERE ServiceId = @ServiceId

END