USE [ArubaDelivery]
GO


IF NOT EXISTS (SELECT 1 FROM FiberXboxGamePassVoucherStatuses WHERE VoucherStatusId = 1)
BEGIN
    INSERT INTO FiberXboxGamePassVoucherStatuses (VoucherStatusId, [Name])
    VALUES (1, 'WaitingForParentService')
END

IF NOT EXISTS (SELECT 1 FROM FiberXboxGamePassVoucherStatuses WHERE VoucherStatusId = 2)
BEGIN
    INSERT INTO FiberXboxGamePassVoucherStatuses (VoucherStatusId, [Name])
    VALUES (2, 'WaitingForPayment')
END

IF NOT EXISTS (SELECT 1 FROM FiberXboxGamePassVoucherStatuses WHERE VoucherStatusId = 3)
BEGIN
    INSERT INTO FiberXboxGamePassVoucherStatuses (VoucherStatusId, [Name])
    VALUES (3, 'Generating')
END

IF NOT EXISTS (SELECT 1 FROM FiberXboxGamePassVoucherStatuses WHERE VoucherStatusId = 4)
BEGIN
    INSERT INTO FiberXboxGamePassVoucherStatuses (VoucherStatusId, [Name])
    VALUES (4, 'Generated')
END

IF NOT EXISTS (SELECT 1 FROM FiberXboxGamePassVoucherStatuses WHERE VoucherStatusId = 5)
BEGIN
    INSERT INTO FiberXboxGamePassVoucherStatuses (VoucherStatusId, [Name])
    VALUES (5, 'Revoked')
END