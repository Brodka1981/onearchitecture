USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'FiberServiceAppliedExtraCosts')
BEGIN

	CREATE TABLE FiberServiceAppliedExtraCosts(
		FiberServiceId INT NOT NULL,
		FiberServiceExtraCostTypeId INT NOT NULL,
		AppliedDuration INT NULL
	CONSTRAINT [PK_FiberServiceAppliedExtraCosts] PRIMARY KEY CLUSTERED (FiberServiceId, FiberServiceExtraCostTypeId))

END