USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- FiberServices

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServices') AND [name] = 'ActivationBillingTypeId')
BEGIN
	ALTER TABLE FiberServices ADD ActivationBillingTypeId INT NULL	

	ALTER TABLE FiberServices WITH CHECK ADD CONSTRAINT FK_FiberServices_FiberServiceActivationBillingTypes FOREIGN KEY(ActivationBillingTypeId)
	REFERENCES FiberServiceActivationBillingTypes(FiberServiceActivationBillingTypeId)

	ALTER TABLE FiberServices CHECK CONSTRAINT FK_FiberServices_FiberServiceActivationBillingTypes
END

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServices') AND [name] = 'PendingRenewOrderId')
BEGIN
	ALTER TABLE FiberServices ADD PendingRenewOrderId INT NULL
END