USE [ArubaDelivery]
GO


-- FiberXboxGamePassVouchers

IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE parent_object_id = OBJECT_ID(N'FiberXboxGamePassVouchers') AND [name] = 'FK_FiberXboxGamePassVouchers_FiberXboxGamePassVoucherProcessingJobs')
BEGIN
    ALTER TABLE FiberXboxGamePassVouchers WITH CHECK ADD CONSTRAINT FK_FiberXboxGamePassVouchers_FiberXboxGamePassVoucherProcessingJobs FOREIGN KEY(ProcessingJobId)
    REFERENCES FiberXboxGamePassVoucherProcessingJobs (ProcessingJobId)

    ALTER TABLE FiberXboxGamePassVouchers CHECK CONSTRAINT FK_FiberXboxGamePassVouchers_FiberXboxGamePassVoucherProcessingJobs
END