USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'FiberServiceRenewJobs')
BEGIN

	CREATE TABLE FiberServiceRenewJobs
	(
		FiberServiceRenewJobId INT IDENTITY(1,1) NOT NULL,
		FiberServiceId INT NOT NULL,
		BatchWorkflowMessageId INT NULL,
		BatchStartedOnUtc DATETIME NOT NULL,
		BatchExpiresOnUtc DATETIME NOT NULL,
		JobType VARCHAR(100) NULL,
		JobWorkflowMessageId INT NULL,
		JobStartedOnUtc DATETIME NULL,
		OrderId INT NULL,
		IsSuccess BIT NULL
	CONSTRAINT PK_FiberServiceRenewJobs PRIMARY KEY CLUSTERED (FiberServiceRenewJobId ASC)
	)

END

IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE parent_object_id = OBJECT_ID(N'FiberServiceRenewJobs') AND [name] = 'FK_FiberServiceRenewJobs_FiberServices')
BEGIN
	ALTER TABLE FiberServiceRenewJobs  WITH CHECK ADD CONSTRAINT FK_FiberServiceRenewJobs_FiberServices FOREIGN KEY(FiberServiceId)
	REFERENCES FiberServices (ServiceId)

	ALTER TABLE FiberServiceRenewJobs CHECK CONSTRAINT FK_FiberServiceRenewJobs_FiberServices
END

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'FiberServiceRenewJobs') AND [name] = 'IX_FiberServiceRenewJobs_FiberServiceId')
BEGIN
	CREATE UNIQUE NONCLUSTERED INDEX IX_FiberServiceRenewJobs_FiberServiceId ON FiberServiceRenewJobs(FiberServiceId);
END
