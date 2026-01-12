USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


CREATE OR ALTER PROCEDURE [dbo].[SetFiberServiceVoucherProcessed]
(
 @FiberServiceVoucherId INT,
 @Processed BIT,
 @NumberOfAttempts INT
)
AS
BEGIN
    UPDATE FiberServiceVoucher
     SET Processed = @Processed, NumberOfAttempts = @NumberOfAttempts, UpdatedOnUtc = GETUTCDATE()
     WHERE FiberServiceVoucherId = @FiberServiceVoucherId
END
GO


