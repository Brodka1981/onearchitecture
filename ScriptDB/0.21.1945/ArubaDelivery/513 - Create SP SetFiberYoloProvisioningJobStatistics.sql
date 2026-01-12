USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberYoloProvisioningJobStatistics')
    DROP PROCEDURE [dbo].[SetFiberYoloProvisioningJobStatistics]
GO

CREATE PROCEDURE [dbo].[SetFiberYoloProvisioningJobStatistics]
(
    @JobId INT,
    @CyberSecurityRemoteFilesCount INT,
    @HomeAssistanceRemoteFilesCount INT
)
AS
BEGIN

    UPDATE FiberYoloProvisioningJobs
    SET 
        CyberSecurityRemoteFilesCount = @CyberSecurityRemoteFilesCount,
        HomeAssistanceRemoteFilesCount = @HomeAssistanceRemoteFilesCount
    WHERE JobId = @JobId

END