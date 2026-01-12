USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceVoucherUnprocessed')
    DROP PROCEDURE [dbo].[GetFiberServiceVoucherUnprocessed]
GO

CREATE PROCEDURE [dbo].[GetFiberServiceVoucherUnprocessed]
(
    @VoucherTypeId INT = NULL,
    @IncludeNotActivated BIT = 0
)
AS
BEGIN

    SELECT
        FSV.FiberServiceVoucherId,
        FSV.ServiceId,
        FSV.Code,
        FSV.CreatedOnUtc,
        FSV.UpdatedOnUtc,
        FSV.Processed,
        FSV.NumberOfAttempts,
        S.OrderID,
        FSV.FiberServiceVoucherTypeId
    FROM FiberServiceVoucher FSV
    JOIN [Services] S ON S.ServiceId = FSV.ServiceId
    JOIN FiberServices FS ON FS.ServiceId = S.ServiceID
    JOIN FiberServiceTypes FST ON FST.Id = FS.FiberServiceType
    WHERE FSV.Processed = 0
        AND (@VoucherTypeId IS NULL OR FSV.FiberServiceVoucherTypeId = @VoucherTypeId)
        AND (@IncludeNotActivated = 1 OR S.ActivatedOnUtc IS NOT NULL AND (FST.IsMise = 0 OR FS.IsMiseProcessFinalized = 1))

END