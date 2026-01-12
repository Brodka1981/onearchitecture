USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'FiberServiceRenewJobsFailed')
BEGIN

	CREATE TABLE FiberServiceRenewJobsFailed
	(
		FiberServiceRenewJobId INT NULL,
		FiberServiceId INT NULL,
		BatchWorkflowMessageId INT NULL,
		BatchStartedOnUtc DATETIME NULL,
		BatchExpiresOnUtc DATETIME NULL,
		JobType VARCHAR(100) NULL,
		JobWorkflowMessageId INT NULL,
		JobStartedOnUtc DATETIME NULL,
		OrderId INT NULL,
		IsSuccess BIT NULL,
		JobEnqueuedMessageId INT NULL,
		BatchProcessingDetails NVARCHAR(MAX) NULL,
		UpdatedOnUtc DATETIME NULL
	)

END
