USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'FiberYoloProvisioningJobs')
BEGIN

    CREATE TABLE FiberYoloProvisioningJobs
    (
        JobId INT IDENTITY(1,1) NOT NULL,
        ProcessingDate DATETIME NOT NULL,
        LastExecutedOnUtc DATETIME NOT NULL,
        LastCompletedOnUtc DATETIME NULL,
        BatchCreatedOnUtc DATETIME NULL,
        HomeAssistanceRemoteFilesCount INT NULL,
        CyberSecurityRemoteFilesCount INT NULL
    CONSTRAINT PK_FiberYoloProvisioningJobs PRIMARY KEY CLUSTERED (JobId ASC)
    )

END


IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'FiberYoloProvisioningJobs') AND [name] = 'IX_FiberYoloProvisioningJobs_ProcessingDate')
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX IX_FiberYoloProvisioningJobs_ProcessingDate ON FiberYoloProvisioningJobs(ProcessingDate);
END