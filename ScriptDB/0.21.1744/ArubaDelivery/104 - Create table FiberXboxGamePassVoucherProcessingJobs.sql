USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'FiberXboxGamePassVoucherProcessingJobs')
BEGIN

    CREATE TABLE FiberXboxGamePassVoucherProcessingJobs
    (
        ProcessingJobId INT IDENTITY(1,1) NOT NULL,
        VoucherId INT NOT NULL,
        EnqueuedMessageId INT,
        ProcessingMessageId INT,
        CreatedOnUtc DATETIME NOT NULL,
        StartedOnUtc DATETIME,
        FinishedOnUtc DATETIME,
        UpdatedOnUtc DATETIME,
        ProcessingAttempt INT,
        InitialProcessingStatusId INT,
        ResultProcessingStatusId INT,
        GenerationTransactionId NVARCHAR(40),
        GenerationAttempt INT,
        ReversalTransactionId NVARCHAR(40),
        ReversalAttempt INT,
        IsStale BIT NOT NULL DEFAULT(0),
        IsCompleted BIT NOT NULL DEFAULT(0),
        ApiCommLog NVARCHAR(MAX),
        ErrorLog NVARCHAR(MAX)
    CONSTRAINT PK_FiberXboxGamePassVoucherProcessingJobs PRIMARY KEY CLUSTERED (ProcessingJobId ASC)
    )

END


IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE parent_object_id = OBJECT_ID(N'FiberXboxGamePassVoucherProcessingJobs') AND [name] = 'FK_FiberXboxGamePassVoucherProcessingJobs_FiberXboxGamePassVouchers')
BEGIN
    ALTER TABLE FiberXboxGamePassVoucherProcessingJobs WITH CHECK ADD CONSTRAINT FK_FiberXboxGamePassVoucherProcessingJobs_FiberXboxGamePassVouchers FOREIGN KEY(VoucherId)
    REFERENCES FiberXboxGamePassVouchers (VoucherId)

    ALTER TABLE FiberXboxGamePassVoucherProcessingJobs CHECK CONSTRAINT FK_FiberXboxGamePassVoucherProcessingJobs_FiberXboxGamePassVouchers
END

IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE parent_object_id = OBJECT_ID(N'FiberXboxGamePassVoucherProcessingJobs') AND [name] = 'FK_FiberXboxGamePassVoucherProcessingJobs_InitialProcessingStatus')
BEGIN
    ALTER TABLE FiberXboxGamePassVoucherProcessingJobs WITH CHECK ADD CONSTRAINT FK_FiberXboxGamePassVoucherProcessingJobs_InitialProcessingStatus FOREIGN KEY(InitialProcessingStatusId)
    REFERENCES FiberXboxGamePassVoucherProcessingStatuses (ProcessingStatusId)

    ALTER TABLE FiberXboxGamePassVoucherProcessingJobs CHECK CONSTRAINT FK_FiberXboxGamePassVoucherProcessingJobs_InitialProcessingStatus
END

IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE parent_object_id = OBJECT_ID(N'FiberXboxGamePassVoucherProcessingJobs') AND [name] = 'FK_FiberXboxGamePassVoucherProcessingJobs_ResultProcessingStatus')
BEGIN
    ALTER TABLE FiberXboxGamePassVoucherProcessingJobs WITH CHECK ADD CONSTRAINT FK_FiberXboxGamePassVoucherProcessingJobs_ResultProcessingStatus FOREIGN KEY(ResultProcessingStatusId)
    REFERENCES FiberXboxGamePassVoucherProcessingStatuses (ProcessingStatusId)

    ALTER TABLE FiberXboxGamePassVoucherProcessingJobs CHECK CONSTRAINT FK_FiberXboxGamePassVoucherProcessingJobs_ResultProcessingStatus
END