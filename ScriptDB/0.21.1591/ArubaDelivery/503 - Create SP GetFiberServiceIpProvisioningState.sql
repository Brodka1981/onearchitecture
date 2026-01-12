USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceIpProvisioningState')
	DROP PROCEDURE [dbo].[GetFiberServiceIpProvisioningState]
GO

CREATE PROCEDURE [dbo].[GetFiberServiceIpProvisioningState]
(
	@ServiceId INT
)
AS
BEGIN

	SELECT
		FSIpv4AS.ServiceStatusId AS StaticIpv4ServiceStatusId,
		FS.StaticIpv4AdditionalServiceId,
		FSIpv6AS.ServiceStatusId AS StaticIpv6ServiceStatusId,
		FS.StaticIpv6AdditionalServiceId,
		FS.IsCgnatEnabled,
		FS.CgnatPendingWorkOrderId,
		FSWO.FiberServiceWorkOrderStatusId AS CgnatPendingWorkOrderStatusId
	FROM FiberServices FS
	LEFT JOIN FiberServiceWorkOrders FSWO ON FSWO.FiberServiceWorkOrderId = FS.CgnatPendingWorkOrderId
	LEFT JOIN FiberServiceAdditionalServices FSIpv4AS ON FSIpv4AS.FiberServiceAdditionalServiceId = FS.StaticIpv4AdditionalServiceId
	LEFT JOIN FiberServiceAdditionalServices FSIpv6AS ON FSIpv6AS.FiberServiceAdditionalServiceId = FS.StaticIpv6AdditionalServiceId
	WHERE FS.ServiceId = @ServiceId

END