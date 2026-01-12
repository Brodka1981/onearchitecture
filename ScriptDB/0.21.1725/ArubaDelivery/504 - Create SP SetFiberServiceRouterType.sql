USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceRouterType')
    DROP PROCEDURE [dbo].[SetFiberServiceRouterType]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceRouterType]
(
    @ServiceId INT,
    @RouterTypeId INT
)
AS
BEGIN

    UPDATE FiberServices
    SET RouterTypeId = @RouterTypeId
    WHERE ServiceId = @ServiceId

END