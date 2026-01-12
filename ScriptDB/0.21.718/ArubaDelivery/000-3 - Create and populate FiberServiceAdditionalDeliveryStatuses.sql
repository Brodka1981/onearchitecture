USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'FiberServiceAdditionalDeliveryStatuses')
BEGIN

	CREATE TABLE FiberServiceAdditionalDeliveryStatuses(
		FiberServiceAdditionalDeliveryStatusId INT NOT NULL,
		[Name] NVARCHAR(50) NOT NULL,
		[Description] NVARCHAR(150) NOT NULL,
	CONSTRAINT [PK_FiberServiceAdditionalDeliveryStatuses] PRIMARY KEY (FiberServiceAdditionalDeliveryStatusId ASC))

END

IF NOT EXISTS (SELECT 1 FROM FiberServiceAdditionalDeliveryStatuses WHERE [Name] = 'ServiceNotEffective')
	INSERT INTO FiberServiceAdditionalDeliveryStatuses(FiberServiceAdditionalDeliveryStatusId, [Name], [Description])
	VALUES (1, 'ServiceNotEffective', 'Service not performed/not active')

IF NOT EXISTS (SELECT 1 FROM FiberServiceAdditionalDeliveryStatuses WHERE [Name] = 'ServiceEffective')
	INSERT INTO FiberServiceAdditionalDeliveryStatuses(FiberServiceAdditionalDeliveryStatusId, [Name], [Description])
	VALUES (2, 'ServiceEffective', 'Service performed/active')

IF NOT EXISTS (SELECT 1 FROM FiberServiceAdditionalDeliveryStatuses WHERE [Name] = 'DeviceNotDelivered')
	INSERT INTO FiberServiceAdditionalDeliveryStatuses(FiberServiceAdditionalDeliveryStatusId, [Name], [Description])
	VALUES (3, 'DeviceNotDelivered', 'Device not delivered (delivery only)')

IF NOT EXISTS (SELECT 1 FROM FiberServiceAdditionalDeliveryStatuses WHERE [Name] = 'DeviceDelivered')
	INSERT INTO FiberServiceAdditionalDeliveryStatuses(FiberServiceAdditionalDeliveryStatusId, [Name], [Description])
	VALUES (4, 'DeviceDelivered', 'Device delivered (delivery only)')

IF NOT EXISTS (SELECT 1 FROM FiberServiceAdditionalDeliveryStatuses WHERE [Name] = 'DeviceNotInstalled')
	INSERT INTO FiberServiceAdditionalDeliveryStatuses(FiberServiceAdditionalDeliveryStatusId, [Name], [Description])
	VALUES (5, 'DeviceNotInstalled', 'Device not installed (install only)')

IF NOT EXISTS (SELECT 1 FROM FiberServiceAdditionalDeliveryStatuses WHERE [Name] = 'DeviceInstalled')
	INSERT INTO FiberServiceAdditionalDeliveryStatuses(FiberServiceAdditionalDeliveryStatusId, [Name], [Description])
	VALUES (6, 'DeviceInstalled', 'Device installed  (install only)')

IF NOT EXISTS (SELECT 1 FROM FiberServiceAdditionalDeliveryStatuses WHERE [Name] = 'DeviceDeliveredNotInstalled')
	INSERT INTO FiberServiceAdditionalDeliveryStatuses(FiberServiceAdditionalDeliveryStatusId, [Name], [Description])
	VALUES (7, 'DeviceDeliveredNotInstalled', 'Device delivered and not installed (delivery and install)')

IF NOT EXISTS (SELECT 1 FROM FiberServiceAdditionalDeliveryStatuses WHERE [Name] = 'DeviceDeliveredInstalled')
	INSERT INTO FiberServiceAdditionalDeliveryStatuses(FiberServiceAdditionalDeliveryStatusId, [Name], [Description])
	VALUES (8, 'DeviceDeliveredInstalled', 'Device delivered and installed (delivery and install)')
