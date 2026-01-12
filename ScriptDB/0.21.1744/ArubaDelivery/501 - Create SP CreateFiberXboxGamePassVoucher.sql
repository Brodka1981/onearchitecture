USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'CreateFiberXboxGamePassVoucher')
    DROP PROCEDURE [dbo].[CreateFiberXboxGamePassVoucher]
GO

CREATE PROCEDURE [dbo].[CreateFiberXboxGamePassVoucher]
(
    @ServiceId INT,
    @OrderId INT,
    @RequestedOnUtc DATETIME,
    @VoucherStatusId INT
)
AS
BEGIN

    INSERT INTO FiberXboxGamePassVouchers (
        FiberServiceId,
        OrderId,
        RequestedOnUtc,
        VoucherStatusId
    )
    VALUES (
        @ServiceId,
        @OrderId,
        @RequestedOnUtc,
        @VoucherStatusId
    )

END