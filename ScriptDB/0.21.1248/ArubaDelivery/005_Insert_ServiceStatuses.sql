USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT * FROM dbo.ServiceStatuses WHERE [Name] = 'UserCreation')
BEGIN

	INSERT INTO dbo.ServiceStatuses(ServiceStatusId, [Name]) VALUES
		(25, 'UserCreation')
END

IF NOT EXISTS (SELECT * FROM dbo.ServiceStatuses WHERE name = 'ProvisioningReady')
BEGIN

	INSERT INTO dbo.ServiceStatuses(ServiceStatusId, [Name]) VALUES
		(26, 'ProvisioningReady')
END
GO
