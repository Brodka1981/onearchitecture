USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


CREATE OR ALTER PROCEDURE [dbo].[SetFiberServiceVoucherCode]
(
 @FiberServiceVoucherId INT,
 @Code NVARCHAR(250)
)
AS
BEGIN
    UPDATE FiberServiceVoucher
     SET Code = @Code, UpdatedOnUtc = GETUTCDATE()
     WHERE FiberServiceVoucherId = @FiberServiceVoucherId
END
GO


