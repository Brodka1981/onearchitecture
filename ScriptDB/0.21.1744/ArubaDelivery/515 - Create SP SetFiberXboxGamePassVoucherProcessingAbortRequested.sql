USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberXboxGamePassVoucherProcessingAbortRequested')
    DROP PROCEDURE [dbo].[SetFiberXboxGamePassVoucherProcessingAbortRequested]
GO

CREATE PROCEDURE [dbo].[SetFiberXboxGamePassVoucherProcessingAbortRequested]
(
    @VoucherId INT,
    @IsAborted BIT
)
AS
BEGIN

    UPDATE FiberXboxGamePassVouchers
    SET IsAborted = @IsAborted
    WHERE VoucherId = @VoucherId AND IsProcessed = 0

END