USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberYoloProvisioningRequestProcessingBatch')
    DROP PROCEDURE [dbo].[SetFiberYoloProvisioningRequestProcessingBatch]
GO

CREATE PROCEDURE [dbo].[SetFiberYoloProvisioningRequestProcessingBatch]
(
    @RequestId INT,
    @ProcessingDate DATETIME,
    @BatchId VARCHAR(50)
)
AS
BEGIN

    UPDATE FiberYoloProvisioningRequests
    SET ProcessingDate = @ProcessingDate,
        BatchId = @BatchId
    WHERE RequestId = @RequestId

END