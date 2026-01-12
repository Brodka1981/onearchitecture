USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceRouterReturnChanged')
    DROP PROCEDURE [dbo].[SetFiberServiceRouterReturnChanged]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceRouterReturnChanged]
(
    @RouterReturnId INT,
    @ChangeNumber INT,
    @Result INT OUTPUT
)
AS
BEGIN

    UPDATE FiberServiceRouterReturns
    SET @Result = ChangeNumber = ChangeNumber + 1
    WHERE RouterReturnId = @RouterReturnId AND ChangeNumber = @ChangeNumber

END