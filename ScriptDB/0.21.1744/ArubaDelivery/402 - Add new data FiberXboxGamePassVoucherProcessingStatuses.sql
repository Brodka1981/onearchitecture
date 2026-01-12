USE [ArubaDelivery]
GO


IF NOT EXISTS (SELECT 1 FROM FiberXboxGamePassVoucherProcessingStatuses WHERE ProcessingStatusId = 1)
BEGIN
    INSERT INTO FiberXboxGamePassVoucherProcessingStatuses (ProcessingStatusId, [Name])
    VALUES (1, 'ToGenerate')
END

IF NOT EXISTS (SELECT 1 FROM FiberXboxGamePassVoucherProcessingStatuses WHERE ProcessingStatusId = 2)
BEGIN
    INSERT INTO FiberXboxGamePassVoucherProcessingStatuses (ProcessingStatusId, [Name])
    VALUES (2, 'Generating')
END

IF NOT EXISTS (SELECT 1 FROM FiberXboxGamePassVoucherProcessingStatuses WHERE ProcessingStatusId = 3)
BEGIN
    INSERT INTO FiberXboxGamePassVoucherProcessingStatuses (ProcessingStatusId, [Name])
    VALUES (3, 'GenerationFailed')
END

IF NOT EXISTS (SELECT 1 FROM FiberXboxGamePassVoucherProcessingStatuses WHERE ProcessingStatusId = 4)
BEGIN
    INSERT INTO FiberXboxGamePassVoucherProcessingStatuses (ProcessingStatusId, [Name])
    VALUES (4, 'Generated')
END

IF NOT EXISTS (SELECT 1 FROM FiberXboxGamePassVoucherProcessingStatuses WHERE ProcessingStatusId = 5)
BEGIN
    INSERT INTO FiberXboxGamePassVoucherProcessingStatuses (ProcessingStatusId, [Name])
    VALUES (5, 'ToReverse')
END

IF NOT EXISTS (SELECT 1 FROM FiberXboxGamePassVoucherProcessingStatuses WHERE ProcessingStatusId = 6)
BEGIN
    INSERT INTO FiberXboxGamePassVoucherProcessingStatuses (ProcessingStatusId, [Name])
    VALUES (6, 'Reversing')
END

IF NOT EXISTS (SELECT 1 FROM FiberXboxGamePassVoucherProcessingStatuses WHERE ProcessingStatusId = 7)
BEGIN
    INSERT INTO FiberXboxGamePassVoucherProcessingStatuses (ProcessingStatusId, [Name])
    VALUES (7, 'ReversalFailed')
END

IF NOT EXISTS (SELECT 1 FROM FiberXboxGamePassVoucherProcessingStatuses WHERE ProcessingStatusId = 8)
BEGIN
    INSERT INTO FiberXboxGamePassVoucherProcessingStatuses (ProcessingStatusId, [Name])
    VALUES (8, 'Reversed')
END

IF NOT EXISTS (SELECT 1 FROM FiberXboxGamePassVoucherProcessingStatuses WHERE ProcessingStatusId = 9)
BEGIN
    INSERT INTO FiberXboxGamePassVoucherProcessingStatuses (ProcessingStatusId, [Name])
    VALUES (9, 'Completed')
END

IF NOT EXISTS (SELECT 1 FROM FiberXboxGamePassVoucherProcessingStatuses WHERE ProcessingStatusId = 10)
BEGIN
    INSERT INTO FiberXboxGamePassVoucherProcessingStatuses (ProcessingStatusId, [Name])
    VALUES (10, 'Aborted')
END