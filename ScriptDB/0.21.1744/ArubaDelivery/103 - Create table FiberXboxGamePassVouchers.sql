USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'FiberXboxGamePassVouchers')
BEGIN

    CREATE TABLE FiberXboxGamePassVouchers
    (
        VoucherId INT IDENTITY(1,1) NOT NULL,
        FiberServiceId INT NOT NULL,
        OrderId INT NOT NULL,
        RequestedOnUtc DATETIME NOT NULL,
        VoucherStatusId INT NOT NULL,
        SerialNumber NVARCHAR(100),
        PinCode NVARCHAR(255),
        GeneratedOnUtc DATETIME,
        RevokedOnUtc DATETIME,
        IsProcessed BIT NOT NULL DEFAULT(0),
        IsProcessing BIT NOT NULL DEFAULT(0),
        ProcessingStatusId INT,
        ProcessingStartedOnUtc DATETIME,
        ProcessingJobId INT,
        IsAborted BIT NOT NULL DEFAULT(0),
        GenerationTransactionId NVARCHAR(40),
        ReversalTransactionId NVARCHAR(40),
        ProcessingAttempt INT NOT NULL DEFAULT(0),
        GenerationAttempt INT NOT NULL DEFAULT(0),
        ReversalAttempt INT NOT NULL DEFAULT(0),
        ProcessingReadyFromUtc DATETIME,
        ProcessingLockedUntilUtc DATETIME
    CONSTRAINT PK_FiberXboxGamePassVouchers PRIMARY KEY CLUSTERED (VoucherId ASC)
    )

END


IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE parent_object_id = OBJECT_ID(N'FiberXboxGamePassVouchers') AND [name] = 'FK_FiberXboxGamePassVouchers_FiberServices')
BEGIN
    ALTER TABLE FiberXboxGamePassVouchers WITH CHECK ADD CONSTRAINT FK_FiberXboxGamePassVouchers_FiberServices FOREIGN KEY(FiberServiceId)
    REFERENCES FiberServices (ServiceId)

    ALTER TABLE FiberXboxGamePassVouchers CHECK CONSTRAINT FK_FiberXboxGamePassVouchers_FiberServices
END

IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE parent_object_id = OBJECT_ID(N'FiberXboxGamePassVouchers') AND [name] = 'FK_FiberXboxGamePassVouchers_FiberXboxGamePassVoucherStatuses')
BEGIN
    ALTER TABLE FiberXboxGamePassVouchers WITH CHECK ADD CONSTRAINT FK_FiberXboxGamePassVouchers_FiberXboxGamePassVoucherStatuses FOREIGN KEY(VoucherStatusId)
    REFERENCES FiberXboxGamePassVoucherStatuses (VoucherStatusId)

    ALTER TABLE FiberXboxGamePassVouchers CHECK CONSTRAINT FK_FiberXboxGamePassVouchers_FiberXboxGamePassVoucherStatuses
END

IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE parent_object_id = OBJECT_ID(N'FiberXboxGamePassVouchers') AND [name] = 'FK_FiberXboxGamePassVouchers_FiberXboxGamePassVoucherProcessingStatuses')
BEGIN
    ALTER TABLE FiberXboxGamePassVouchers WITH CHECK ADD CONSTRAINT FK_FiberXboxGamePassVouchers_FiberXboxGamePassVoucherProcessingStatuses FOREIGN KEY(ProcessingStatusId)
    REFERENCES FiberXboxGamePassVoucherProcessingStatuses (ProcessingStatusId)

    ALTER TABLE FiberXboxGamePassVouchers CHECK CONSTRAINT FK_FiberXboxGamePassVouchers_FiberXboxGamePassVoucherProcessingStatuses
END


IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'FiberXboxGamePassVouchers') AND [name] = 'IX_FiberXboxGamePassVouchers_OnePendingAtTime')
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX IX_FiberXboxGamePassVouchers_OnePendingAtTime ON FiberXboxGamePassVouchers(FiberServiceId) WHERE IsProcessed = 0;
END