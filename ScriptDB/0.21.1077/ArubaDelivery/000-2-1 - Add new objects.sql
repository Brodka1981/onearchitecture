USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- FiberServices

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServices') AND [name] = 'ActivationOrderConfirmedOnUtc')
BEGIN
	ALTER TABLE FiberServices ADD ActivationOrderConfirmedOnUtc DATETIME NULL
END