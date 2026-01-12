USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberXboxGamePassVoucherProcessingReady')
    DROP PROCEDURE [dbo].[SetFiberXboxGamePassVoucherProcessingReady]
GO

CREATE PROCEDURE [dbo].[SetFiberXboxGamePassVoucherProcessingReady]
(
    @VoucherId INT,
    @ReadyFromUtc DATETIME,
    @VoucherStatusId INT
)
AS
BEGIN

    UPDATE FiberXboxGamePassVouchers
    SET ProcessingReadyFromUtc = @ReadyFromUtc,
        VoucherStatusId = @VoucherStatusId
    WHERE VoucherId = @VoucherId AND ProcessingReadyFromUtc IS NULL

END