USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'FiberServiceAdditionalServices')
BEGIN

	CREATE TABLE FiberServiceAdditionalServices(
		FiberServiceAdditionalServiceId INT IDENTITY(1,1) NOT NULL,
		FiberServiceId INT NOT NULL,
		AdditionalServiceTypeId INT NOT NULL,
		ServiceStatusId INT NOT NULL,
		ActivatedOnUtc DATETIME NULL,
		DeactivatedOnUtc DATETIME NULL,
		DeactivationScheduledOnUtc DATETIME NULL,
		PendingWorkOrderId INT NULL,
		FirstBilledOnUtc DATETIME NULL,
		LastBilledOnUtc DATETIME NULL,
		BillingAdjustmentOrderItemId INT NULL
	CONSTRAINT [PK_FiberServiceAdditionalServices] PRIMARY KEY CLUSTERED (FiberServiceAdditionalServiceId ASC))

END

IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE parent_object_id = OBJECT_ID(N'FiberServiceAdditionalServices') AND [name] = 'FK_FiberServiceAdditionalServices_FiberServices')
BEGIN
	ALTER TABLE FiberServiceAdditionalServices WITH CHECK ADD CONSTRAINT FK_FiberServiceAdditionalServices_FiberServices FOREIGN KEY(FiberServiceId)
	REFERENCES FiberServices(ServiceId)

	ALTER TABLE FiberServiceAdditionalServices CHECK CONSTRAINT FK_FiberServiceAdditionalServices_FiberServices
END

IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE parent_object_id = OBJECT_ID(N'FiberServiceAdditionalServices') AND [name] = 'FK_FiberServiceAdditionalServices_FiberServiceAdditionalServiceTypes')
BEGIN
	ALTER TABLE FiberServiceAdditionalServices WITH CHECK ADD CONSTRAINT FK_FiberServiceAdditionalServices_FiberServiceAdditionalServiceTypes FOREIGN KEY(AdditionalServiceTypeId)
	REFERENCES FiberServiceAdditionalServiceTypes(FiberServiceAdditionalServiceTypeId)

	ALTER TABLE FiberServiceAdditionalServices CHECK CONSTRAINT FK_FiberServiceAdditionalServices_FiberServiceAdditionalServiceTypes
END

IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE parent_object_id = OBJECT_ID(N'FiberServiceAdditionalServices') AND [name] = 'FK_FiberServiceAdditionalServices_ServiceStatuses')
BEGIN
	ALTER TABLE FiberServiceAdditionalServices WITH CHECK ADD CONSTRAINT FK_FiberServiceAdditionalServices_ServiceStatuses FOREIGN KEY(ServiceStatusId)
	REFERENCES ServiceStatuses(ServiceStatusId)

	ALTER TABLE FiberServiceAdditionalServices CHECK CONSTRAINT FK_FiberServiceAdditionalServices_ServiceStatuses
END

IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE parent_object_id = OBJECT_ID(N'FiberServiceAdditionalServices') AND [name] = 'FK_FiberServiceAdditionalServices_PendingWorkOrders')
BEGIN
	ALTER TABLE FiberServiceAdditionalServices WITH CHECK ADD CONSTRAINT FK_FiberServiceAdditionalServices_PendingWorkOrders FOREIGN KEY(PendingWorkOrderId)
	REFERENCES FiberServiceWorkOrders(FiberServiceWorkOrderId)

	ALTER TABLE FiberServiceAdditionalServices CHECK CONSTRAINT FK_FiberServiceAdditionalServices_PendingWorkOrders
END

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'FiberServiceAdditionalServices') AND [name]='IX_FiberServiceAdditionalServices_FiberServiceId')
BEGIN
	CREATE NONCLUSTERED INDEX IX_FiberServiceAdditionalServices_FiberServiceId ON FiberServiceAdditionalServices(FiberServiceId);
END
