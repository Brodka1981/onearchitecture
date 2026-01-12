USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'FiberXboxGamePassVoucherUsedEpayTransactionIds')
BEGIN

    CREATE TABLE FiberXboxGamePassVoucherUsedEpayTransactionIds
    (
        UsedTransactionId INT IDENTITY(1,1) NOT NULL,
        EpayTransactionId VARCHAR(40) NOT NULL
    CONSTRAINT PK_FiberXboxGamePassVoucherUsedEpayTransactionIds PRIMARY KEY CLUSTERED (UsedTransactionId ASC)
    )

END


IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'FiberXboxGamePassVoucherUsedEpayTransactionIds') AND [name] = 'IX_FiberXboxGamePassVouchers_EpayTransactionId')
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX IX_FiberXboxGamePassVouchers_EpayTransactionId ON FiberXboxGamePassVoucherUsedEpayTransactionIds(EpayTransactionId)
END