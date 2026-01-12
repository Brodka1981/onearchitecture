USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberXboxGamePassVoucherManualProcessing')
    DROP PROCEDURE [dbo].[SetFiberXboxGamePassVoucherManualProcessing]
GO

CREATE PROCEDURE [dbo].[SetFiberXboxGamePassVoucherManualProcessing]
(
    @VoucherId INT,
    @ProcessingJobId INT
)
AS
BEGIN

    UPDATE FiberXboxGamePassVouchers
    SET ProcessingJobId = @ProcessingJobId
    WHERE VoucherId = @VoucherId AND IsProcessing = 0

END