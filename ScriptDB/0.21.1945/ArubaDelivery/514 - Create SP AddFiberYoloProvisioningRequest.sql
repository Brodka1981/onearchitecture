USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'AddFiberYoloProvisioningRequest')
    DROP PROCEDURE [dbo].[AddFiberYoloProvisioningRequest]
GO

CREATE PROCEDURE [dbo].[AddFiberYoloProvisioningRequest]
(
    @AdditionalServiceId INT,
    @WorkOrderId INT,
    @ServiceNumber VARCHAR(50),
    @ActionTypeId INT,
    @ActionDate DATETIME,
    @ProcessingDate DATETIME,
    @BatchId VARCHAR(50)
)
AS
BEGIN

    INSERT INTO FiberYoloProvisioningRequests (
        AdditionalServiceId,
        WorkOrderId,
        ServiceNumber,
        ActionTypeId,
        ActionDate,
        ProcessingDate,
        BatchId
    )
    VALUES (
        @AdditionalServiceId,
        @WorkOrderId,
        @ServiceNumber,
        @ActionTypeId,
        @ActionDate,
        @ProcessingDate,
        @BatchId
    )

END