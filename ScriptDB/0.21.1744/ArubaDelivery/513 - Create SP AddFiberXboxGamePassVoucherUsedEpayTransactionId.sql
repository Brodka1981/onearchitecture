USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'AddFiberXboxGamePassVoucherUsedEpayTransactionId')
    DROP PROCEDURE [dbo].[AddFiberXboxGamePassVoucherUsedEpayTransactionId]
GO

CREATE PROCEDURE [dbo].[AddFiberXboxGamePassVoucherUsedEpayTransactionId]
(
    @EpayTransactionId VARCHAR(40)
)
AS
BEGIN

    INSERT INTO FiberXboxGamePassVoucherUsedEpayTransactionIds (
        EpayTransactionId
    )
    VALUES (
        @EpayTransactionId
    )

END