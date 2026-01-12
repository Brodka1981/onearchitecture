USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'FiberServiceSvlansProvisioning')
BEGIN

	CREATE TABLE FiberServiceSvlansProvisioning(
		Pop VARCHAR(10) NULL,
		Kit VARCHAR(10) NULL,
		Svlan INT NULL,
		Uvlan INT NULL,
		DeliveryPop VARCHAR(10) NULL,
		ProvisioningRequestCode VARCHAR(50) NOT NULL,
		ProvisioningOrderCode VARCHAR(50) NOT NULL,
		ProvisioningRequestType VARCHAR(50) NOT NULL,
		ProvisioningStatus VARCHAR(20) NOT NULL,
		ProvisioningRequestedOn DATETIME NOT NULL,
		ProvisioningCompletedOn DATETIME NULL,
		ImportedOnUtc DATETIME NOT NULL,
		ImportedFilename VARCHAR(MAX) NOT NULL,
	CONSTRAINT [PK_FiberServiceSvlansProvisioning] PRIMARY KEY (ProvisioningOrderCode))

END