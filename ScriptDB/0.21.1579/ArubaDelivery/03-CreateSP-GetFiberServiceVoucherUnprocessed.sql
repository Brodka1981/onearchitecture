USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


CREATE OR ALTER PROCEDURE [dbo].[GetFiberServiceVoucherUnprocessed]
AS
BEGIN
    SELECT FSV.FiberServiceVoucherId, FSV.ServiceId, FSV.Code, FSV.CreatedOnUtc, FSV.UpdatedOnUtc, FSV.Processed, FSV.NumberOfAttempts, S.OrderID FROM FiberServiceVoucher FSV
    JOIN Services S ON S.ServiceId = FSV.ServiceId
	JOIN FiberServices FS ON FS.ServiceId = S.ServiceID
	JOIN FIberServiceTypes FST ON FST.Id = FS.FiberServiceType
    WHERE FSV.Processed = 0
	AND S.ActivatedOnUtc IS NOT NULL
	AND (FST.IsMise = 0 OR FS.IsMiseProcessFinalized = 1)
END
GO


