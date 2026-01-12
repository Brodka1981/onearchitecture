USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE type = 'P' AND name = 'GetFiberServiceToExtendContract')
    DROP PROCEDURE dbo.GetFiberServiceToExtendContract
GO

CREATE PROCEDURE dbo.GetFiberServiceToExtendContract
AS
BEGIN

    SELECT
		FS.ServiceId,
		FS.ContractEndDate,
		TY.DefaultContractDurationMonths

	FROM FiberServices FS
	JOIN FiberServiceTypes TY ON FS.FiberServiceType = TY.Id

	WHERE FS.ConnectivityServiceStatusId IN (5, 6)
        AND CAST(FS.ContractEndDate AS DATE) < CAST(GETDATE() AS DATE)
END
GO
