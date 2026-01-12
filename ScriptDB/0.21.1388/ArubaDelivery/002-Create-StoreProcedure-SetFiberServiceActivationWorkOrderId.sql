USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceActivationWorkOrderId')
    DROP PROCEDURE [dbo].[SetFiberServiceActivationWorkOrderId]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceActivationWorkOrderId]
(
    @ServiceId INT,
    @ActivationWorkOrderId INT
)
AS
BEGIN

    UPDATE FiberServices
    SET ActivationWorkOrderId = @ActivationWorkOrderId
    WHERE ServiceId = @ServiceId
 
END