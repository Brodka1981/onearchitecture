USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceRouterReturnId')
    DROP PROCEDURE [dbo].[SetFiberServiceRouterReturnId]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceRouterReturnId]
(
    @ServiceId INT,
    @RouterReturnId INT
)
AS
BEGIN

    UPDATE FiberServices
    SET RouterReturnId = @RouterReturnId
    WHERE ServiceId = @ServiceId

END