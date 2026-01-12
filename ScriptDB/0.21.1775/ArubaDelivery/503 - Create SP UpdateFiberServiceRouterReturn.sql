USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'UpdateFiberServiceRouterReturn')
    DROP PROCEDURE [dbo].[UpdateFiberServiceRouterReturn]
GO

CREATE PROCEDURE [dbo].[UpdateFiberServiceRouterReturn]
(
    @RouterReturnId INT,
    @PickupCode NVARCHAR(50),
    @PickupScheduledOnUtc DATETIME,
    @ReturnedOnUtc DATETIME,
    @OrderId INT,
    @IsCustomerUnreachable BIT
)
AS
BEGIN

    UPDATE FiberServiceRouterReturns
    SET PickupCode = @PickupCode,
        PickupScheduledOnUtc = @PickupScheduledOnUtc,
        ReturnedOnUtc = @ReturnedOnUtc,
        OrderId = @OrderId,
        IsCustomerUnreachable = @IsCustomerUnreachable
    WHERE RouterReturnId = @RouterReturnId

END