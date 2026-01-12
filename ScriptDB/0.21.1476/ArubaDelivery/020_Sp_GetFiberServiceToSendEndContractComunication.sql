USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE type = 'P' AND name = 'GetFiberServiceToSendEndContractCommunications')
    DROP PROCEDURE dbo.GetFiberServiceToSendEndContractCommunications
GO

CREATE PROCEDURE dbo.GetFiberServiceToSendEndContractCommunications
AS
BEGIN

	SELECT
		FS.ServiceId,
		FS.OFResourceId,
		FS.ContractEndDate,
		TY.Description AS FiberServiceTypeDescription,
		TY.DefaultContractDurationMonths,
		FD.DiscountCode,
		FD.EndDate AS DiscountEndDate,
		CASE WHEN FD.EndDate > GETDATE() THEN 1 ELSE 0 END AS IsMiseVoucherActive

	FROM FiberServices FS
	JOIN FiberServiceTypes TY ON FS.FiberServiceType = TY.Id
	LEFT JOIN FiberServiceAppliedDiscounts FD ON FD.FiberServiceId = FS.ServiceId AND FD.DiscountCode IN ('FIBER_MISE_ALL_GOV', 'FIBER_MISE_XL_GOV')
	LEFT JOIN ServiceNotifications FSD ON FSD.ServiceId = FS.ServiceId AND FSD.NotificationKey = CONVERT(VARCHAR, FS.ContractEndDate, 112) AND FSD.ServiceNotificationTypeId = 1 --EndContract

	WHERE FS.ConnectivityServiceStatusId IN (5, 6)
	    AND CAST(DATEADD(DAY, -70, FS.ContractEndDate) AS DATE) <= CAST(GETDATE() AS DATE)
	    AND FSD.NotificationId IS NULL

END
GO
